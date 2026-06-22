using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ejemplolic.Data;
using ejemplolic.Models;

namespace ejemplolic.Controllers
{
    public class ProductosViewController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductosViewController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. LISTADO DE PRODUCTOS (INDEX)
        public async Task<IActionResult> Index()
        {
            // Verificación de seguridad básica por sesión
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UsuarioId")))
            {
                return RedirectToAction("Login", "Account");
            }

            var productos = await _context.Productos.ToListAsync();
            return View(productos);
        }

        // 2. VISTA CREAR (GET)
        public IActionResult Create()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UsuarioId")))
                return RedirectToAction("Login", "Account");

            return View();
        }

        // 3. PROCESAR CREAR (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        // 3. PROCESAR CREAR (POST)
[HttpPost]

public async Task<IActionResult> Create(Producto producto)
{
    // 🚀 REACCIÓN: Le aseguramos la fecha actual antes de que valide el modelo
    producto.FechaRegistro = DateTime.Now;

    if (ModelState.IsValid)
    {
        _context.Add(producto);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    return View(producto);
}

        // 4. VISTA EDITAR (GET)
        public async Task<IActionResult> Edit(int? id)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UsuarioId")))
                return RedirectToAction("Login", "Account");

            if (id == null) return NotFound();

            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) return NotFound();

            return View(producto);
        }

        // 5. PROCESAR EDITAR (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Producto producto)
        {
            if (id != producto.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(producto);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Productos.Any(e => e.Id == producto.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(producto);
        }

        // 6. PROCESAR ELIMINAR (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto != null)
            {
                _context.Productos.Remove(producto);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}