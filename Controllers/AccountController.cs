using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ejemplolic.Data;
using ejemplolic.Models;

namespace ejemplolic.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // REGISTRO
        // ==========================================
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                var existe = _context.Usuarios.Any(u => u.Email == usuario.Email);
                if (existe)
                {
                    ModelState.AddModelError("Email", "El correo electrónico ya está registrado.");
                    return View(usuario);
                }

                usuario.IdRol = 3; // Cliente por defecto
                usuario.FechaRegistro = DateTime.Now;
                _context.Usuarios.Add(usuario);
                _context.SaveChanges();
                return RedirectToAction("Login");
            }
            return View(usuario);
        }

        // ==========================================
        // LOGIN
        // ==========================================
        [HttpGet]
        public IActionResult Login()
        {
            // Si ya está logueado, redirigir a su panel
            var usuarioId = HttpContext.Session.GetString("UsuarioId");
            if (!string.IsNullOrEmpty(usuarioId))
                return RedirectByRole(int.Parse(HttpContext.Session.GetString("UsuarioRol") ?? "3"));

            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Por favor, llene todos los campos.";
                return View();
            }

            var usuario = _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefault(u => u.Email == email && u.Password == password);

            if (usuario != null)
            {
                HttpContext.Session.SetString("UsuarioId",     usuario.Id.ToString());
                HttpContext.Session.SetString("UsuarioNombre", usuario.Nombre);
                HttpContext.Session.SetString("UsuarioRol",    usuario.IdRol.ToString());
                HttpContext.Session.SetString("UsuarioRolNombre", usuario.Rol?.Descripcion ?? "Cliente");

                return RedirectByRole(usuario.IdRol);
            }

            ViewBag.Error = "Correo o contraseña incorrectos.";
            return View();
        }

        private IActionResult RedirectByRole(int idRol)
        {
            return idRol switch
            {
                1 => RedirectToAction("Index", "Admin"),   // Administrador
                2 => RedirectToAction("Index", "Cajero"),  // Cajero
                _ => RedirectToAction("Index", "Cliente")  // Cliente
            };
        }

        // ==========================================
        // LOGOUT
        // ==========================================
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}