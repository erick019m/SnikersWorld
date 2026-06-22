using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ejemplolic.Data;
using ejemplolic.Models;

namespace ejemplolic.Controllers
{
    public class CajeroController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CajeroController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool EsCajeroOAdmin()
        {
            var rol = HttpContext.Session.GetString("UsuarioRol");
            return rol == "1" || rol == "2";
        }

        private IActionResult AccesoDenegado()
        {
            return RedirectToAction("Login", "Account");
        }

        // ==========================================
        // DASHBOARD CAJERO
        // ==========================================
        public async Task<IActionResult> Index()
        {
            if (!EsCajeroOAdmin()) return AccesoDenegado();

            ViewBag.TotalProductos = await _context.Productos.CountAsync();
            ViewBag.TotalPedidos   = await _context.Pedidos.CountAsync();
            ViewBag.VentasHoy      = await _context.Pedidos
                .CountAsync(p => p.FechaPedido.Date == DateTime.Today);
            ViewBag.IngresoHoy     = await _context.Pedidos
                .Where(p => p.FechaPedido.Date == DateTime.Today)
                .SumAsync(p => (decimal?)p.MontoTotal) ?? 0;

            return View();
        }

        // ==========================================
        // INVENTARIO (solo lectura + editar stock)
        // ==========================================
        public async Task<IActionResult> Inventario()
        {
            if (!EsCajeroOAdmin()) return AccesoDenegado();
            var productos = await _context.Productos.ToListAsync();
            return View(productos);
        }

        public async Task<IActionResult> EditarStock(int id)
        {
            return RedirectToAction(nameof(Inventario));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarStock(int id, Producto producto)
        {
            return RedirectToAction(nameof(Inventario));
        }

        // ==========================================
        // VENTAS / PEDIDOS
        // ==========================================
        public async Task<IActionResult> Ventas()
        {
            if (!EsCajeroOAdmin()) return AccesoDenegado();

            var pedidos = await _context.Pedidos
                .Include(p => p.Usuario)
                .Include(p => p.Detalles)
                    .ThenInclude(d => d.Producto)
                .OrderByDescending(p => p.FechaPedido)
                .ToListAsync();
            return View(pedidos);
        }

        public async Task<IActionResult> DetallePedido(int id)
        {
            if (!EsCajeroOAdmin()) return AccesoDenegado();

            var pedido = await _context.Pedidos
                .Include(p => p.Usuario)
                .Include(p => p.Detalles)
                    .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(p => p.IdPedido == id);

            if (pedido == null) return NotFound();
            return View(pedido);
        }
        public async Task<IActionResult> NuevaVenta()
{
    if (!EsCajeroOAdmin())
        return AccesoDenegado();

    var productos = await _context.Productos
        .Where(p => p.Cantidad > 0)
        .ToListAsync();

    return View(productos);
}
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> RegistrarVenta(
    int productoId,
    int cantidad)
{
    if (!EsCajeroOAdmin())
        return AccesoDenegado();

    var producto = await _context.Productos.FindAsync(productoId);

    if (producto == null)
        return RedirectToAction(nameof(NuevaVenta));

    if (producto.Cantidad < cantidad)
    {
        TempData["Error"] = "Stock insuficiente";
        return RedirectToAction(nameof(NuevaVenta));
    }

    var pedido = new Pedido
    {
        UsuarioId = 1,
        TotalProducto = cantidad,
        MontoTotal = producto.Precio * cantidad,
        Contacto = "Venta mostrador",
        IdTransaccion = Guid.NewGuid().ToString("N")[..12],
        FechaPedido = DateTime.Now
    };

    _context.Pedidos.Add(pedido);
    await _context.SaveChangesAsync();

    _context.DetallePedidos.Add(
        new DetallePedido
        {
            PedidoId = pedido.IdPedido,
            ProductoId = producto.Id,
            Cantidad = cantidad,
            PrecioUnitario = producto.Precio
        });

    producto.Cantidad -= cantidad;

    await _context.SaveChangesAsync();

    TempData["Exito"] = "Venta registrada correctamente";

    return RedirectToAction(nameof(Ventas));
}
    }
}