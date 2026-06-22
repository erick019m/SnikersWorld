using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ejemplolic.Data;
using ejemplolic.Models;

namespace ejemplolic.Controllers
{
    public class ClienteController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClienteController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int? GetUsuarioId()
        {
            var idStr = HttpContext.Session.GetString("UsuarioId");
            return string.IsNullOrEmpty(idStr) ? null : int.Parse(idStr);
        }

        private IActionResult AccesoDenegado()
        {
            return RedirectToAction("Login", "Account");
        }

        // ==========================================
        // CATÁLOGO DE PRODUCTOS
        // ==========================================
        public async Task<IActionResult> Index()
        {
            var usuarioId = GetUsuarioId();
            if (usuarioId == null) return AccesoDenegado();

            var productos = await _context.Productos
                .Where(p => p.Cantidad > 0)
                .ToListAsync();

            return View(productos);
        }

        // ==========================================
        // AGREGAR AL CARRITO
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AgregarAlCarrito(int productoId, int cantidad)
        {
            var usuarioId = GetUsuarioId();
            if (usuarioId == null) return AccesoDenegado();

            if (cantidad < 1) cantidad = 1;

            var producto = await _context.Productos.FindAsync(productoId);
            if (producto == null || producto.Cantidad < cantidad)
            {
                TempData["Error"] = "Producto no disponible o stock insuficiente.";
                return RedirectToAction(nameof(Index));
            }

            // Si ya existe en el carrito, sumar cantidad
            var itemExistente = await _context.CarritoItems
                .FirstOrDefaultAsync(c => c.UsuarioId == usuarioId && c.ProductoId == productoId);

            if (itemExistente != null)
            {
                itemExistente.Cantidad += cantidad;
                _context.Update(itemExistente);
            }
            else
            {
                var item = new Carrito
                {
                    UsuarioId  = usuarioId.Value,
                    ProductoId = productoId,
                    Cantidad   = cantidad
                };
                _context.CarritoItems.Add(item);
            }

            await _context.SaveChangesAsync();
            TempData["Exito"] = $"'{producto.Nombre}' agregado al carrito.";
            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // VER CARRITO
        // ==========================================
        public async Task<IActionResult> Carrito()
        {
            var usuarioId = GetUsuarioId();
            if (usuarioId == null) return AccesoDenegado();

            var items = await _context.CarritoItems
                .Include(c => c.Producto)
                .Where(c => c.UsuarioId == usuarioId)
                .ToListAsync();

            ViewBag.Total = items.Sum(i => i.Cantidad * (i.Producto?.Precio ?? 0));
            return View(items);
        }

        // ==========================================
        // ELIMINAR ITEM DEL CARRITO
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarItem(int idCarrito)
        {
            var usuarioId = GetUsuarioId();
            if (usuarioId == null) return AccesoDenegado();

            var item = await _context.CarritoItems
                .FirstOrDefaultAsync(c => c.IdCarrito == idCarrito && c.UsuarioId == usuarioId);

            if (item != null)
            {
                _context.CarritoItems.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Carrito));
        }

        // ==========================================
        // CONFIRMAR COMPRA (GET)
        // ==========================================
        public async Task<IActionResult> Confirmar()
        {
            var usuarioId = GetUsuarioId();
            if (usuarioId == null) return AccesoDenegado();

            var items = await _context.CarritoItems
                .Include(c => c.Producto)
                .Where(c => c.UsuarioId == usuarioId)
                .ToListAsync();

            if (!items.Any())
            {
                TempData["Error"] = "Tu carrito está vacío.";
                return RedirectToAction(nameof(Carrito));
            }

            ViewBag.Total = items.Sum(i => i.Cantidad * (i.Producto?.Precio ?? 0));
            return View(items);
        }

        // ==========================================
        // PROCESAR COMPRA (POST)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcesarCompra(string contacto)
        {
            var usuarioId = GetUsuarioId();
            if (usuarioId == null) return AccesoDenegado();

            var items = await _context.CarritoItems
                .Include(c => c.Producto)
                .Where(c => c.UsuarioId == usuarioId)
                .ToListAsync();

            if (!items.Any())
            {
                TempData["Error"] = "Tu carrito está vacío.";
                return RedirectToAction(nameof(Carrito));
            }

            // Verificar stock
            foreach (var item in items)
            {
                if (item.Producto == null || item.Producto.Cantidad < item.Cantidad)
                {
                    TempData["Error"] = $"Stock insuficiente para '{item.Producto?.Nombre}'.";
                    return RedirectToAction(nameof(Carrito));
                }
            }

            // Crear pedido
            var pedido = new Pedido
            {
                UsuarioId     = usuarioId.Value,
                TotalProducto = items.Sum(i => i.Cantidad),
                MontoTotal    = items.Sum(i => i.Cantidad * (i.Producto?.Precio ?? 0)),
                Contacto      = contacto ?? "Sin contacto",
                IdTransaccion = Guid.NewGuid().ToString("N")[..12].ToUpper(),
                FechaPedido   = DateTime.Now
            };
            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();

            // Crear detalles y descontar stock
            foreach (var item in items)
            {
                _context.DetallePedidos.Add(new DetallePedido
                {
                    PedidoId       = pedido.IdPedido,
                    ProductoId     = item.ProductoId,
                    Cantidad       = item.Cantidad,
                    PrecioUnitario = item.Producto!.Precio
                });
                item.Producto.Cantidad -= item.Cantidad;
                _context.Update(item.Producto);
            }

            // Vaciar carrito
            _context.CarritoItems.RemoveRange(items);
            await _context.SaveChangesAsync();

            TempData["Exito"]   = $"¡Compra realizada con éxito! ID: {pedido.IdTransaccion}";
            TempData["PedidoId"] = pedido.IdPedido.ToString();
            return RedirectToAction(nameof(MisPedidos));
        }

        // ==========================================
        // MIS PEDIDOS
        // ==========================================
        public async Task<IActionResult> MisPedidos()
        {
            var usuarioId = GetUsuarioId();
            if (usuarioId == null) return AccesoDenegado();

            var pedidos = await _context.Pedidos
                .Include(p => p.Detalles)
                    .ThenInclude(d => d.Producto)
                .Where(p => p.UsuarioId == usuarioId)
                .OrderByDescending(p => p.FechaPedido)
                .ToListAsync();

            return View(pedidos);
        }
    }
}