using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ejemplolic.Data;
using ejemplolic.Models;

namespace ejemplolic.Controllers
{
public class AdminController : Controller
{
private readonly ApplicationDbContext _context;


    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    private bool EsAdmin()
    {
        var rol = HttpContext.Session.GetString("UsuarioRol");
        return rol == "1";
    }

    private IActionResult AccesoDenegado()
    {
        return RedirectToAction("Login", "Account");
    }

    // ==========================================
    // DASHBOARD
    // ==========================================
    public IActionResult Index()
    {
        if (!EsAdmin())
            return AccesoDenegado();

        return RedirectToAction(nameof(Inventario));
    }

    // ==========================================
    // GESTIÓN DE USUARIOS
    // ==========================================
    public async Task<IActionResult> Usuarios()
    {
        if (!EsAdmin())
            return AccesoDenegado();

        var usuarios = await _context.Usuarios
            .Include(u => u.Rol)
            .ToListAsync();

        return View(usuarios);
    }

    public async Task<IActionResult> EditarUsuario(int id)
    {
        if (!EsAdmin())
            return AccesoDenegado();

        var usuario = await _context.Usuarios.FindAsync(id);

        if (usuario == null)
            return NotFound();

        ViewBag.Roles = await _context.Roles.ToListAsync();

        return View(usuario);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditarUsuario(int id, Usuario usuario)
    {
        if (!EsAdmin())
            return AccesoDenegado();

        if (id != usuario.Id)
            return NotFound();

        if (ModelState.IsValid)
        {
            _context.Update(usuario);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Usuarios));
        }

        ViewBag.Roles = await _context.Roles.ToListAsync();

        return View(usuario);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarUsuario(int id)
    {
        if (!EsAdmin())
            return AccesoDenegado();

        var usuario = await _context.Usuarios.FindAsync(id);

        if (usuario != null)
        {
            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Usuarios));
    }

    // ==========================================
    // INVENTARIO
    // ==========================================
    public async Task<IActionResult> Inventario()
    {
        if (!EsAdmin())
            return AccesoDenegado();

        var productos = await _context.Productos.ToListAsync();

        return View(productos);
    }

    public IActionResult CrearProducto()
    {
        if (!EsAdmin())
            return AccesoDenegado();

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearProducto(Producto producto)
    {
        if (!EsAdmin())
            return AccesoDenegado();

        producto.FechaRegistro = DateTime.Now;

        if (ModelState.IsValid)
        {
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Inventario));
        }

        return View(producto);
    }

    public async Task<IActionResult> EditarProducto(int id)
    {
        if (!EsAdmin())
            return AccesoDenegado();

        var producto = await _context.Productos.FindAsync(id);

        if (producto == null)
            return NotFound();

        return View(producto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditarProducto(int id, Producto producto)
    {
        if (!EsAdmin())
            return AccesoDenegado();

        if (id != producto.Id)
            return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(producto);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Productos.Any(e => e.Id == producto.Id))
                    return NotFound();

                throw;
            }

            return RedirectToAction(nameof(Inventario));
        }

        return View(producto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarProducto(int id)
    {
        if (!EsAdmin())
            return AccesoDenegado();

        var producto = await _context.Productos.FindAsync(id);

        if (producto != null)
        {
            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Inventario));
    }

    // ==========================================
    // VENTAS
    // ==========================================
    public async Task<IActionResult> Ventas()
    {
        if (!EsAdmin())
            return AccesoDenegado();

        var pedidos = await _context.Pedidos
            .Include(p => p.Usuario)
            .Include(p => p.Detalles)
            .ThenInclude(d => d.Producto)
            .OrderByDescending(p => p.FechaPedido)
            .ToListAsync();

        return View(pedidos);
    }
}


}
