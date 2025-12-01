using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaAJGestion.Data;
using TiendaAJGestion.Models;
using TiendaAJGestion.ViewModel;


namespace TiendaAJGestion.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly AppDBContext _context;
        private readonly PasswordHasher<Usuario> _passwordHasher;

        public UsuarioController(AppDBContext appDBcontext)
        {
            _context = appDBcontext;
            _passwordHasher = new PasswordHasher<Usuario>();
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var usuarios = await _context.Usuarios.Include(u => u.Rol).ToListAsync();

            return View(usuarios);
        }
        [Authorize(Roles = "Dueño")]
        [HttpGet]
        public async Task<IActionResult> Nuevo()
        {
            ViewBag.Roles = await _context.Roles.ToListAsync();
            return View();
        }
        [Authorize(Roles = "Dueño")]
        [HttpPost]
        public async Task<IActionResult> Nuevo(LoginVM loginVM)
        {
            if (await _context.Usuarios.AnyAsync(u => u.Nombre == loginVM.Nombre))
            {
                ModelState.AddModelError("Nombre", "El nombre ya está registrado.");
            }

            if (await _context.Usuarios.AnyAsync(u => u.Correo == loginVM.Correo))
            {
                ModelState.AddModelError("Correo", "El correo ya está registrado.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Roles = await _context.Roles.ToListAsync();
                return View(loginVM);
            }

            var usuario = new Usuario
            {
                Nombre = loginVM.Nombre,
                Correo = loginVM.Correo,
                RolId = loginVM.RolID
            };

            var hasher = new PasswordHasher<Usuario>();
            usuario.Contraseña = hasher.HashPassword(usuario, loginVM.Contraseña);

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            TempData["Exito"] = "Usuario registrado exitosamente";
            return RedirectToAction("Index");
        }
        [Authorize(Roles = "Dueño")]
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();

            var vm = new LoginVM
            {
                Nombre = usuario.Nombre,
                Correo = usuario.Correo,
                RolID = usuario.RolId
            };

            ViewBag.Roles = await _context.Roles.ToListAsync();
            ViewBag.UsuarioId = usuario.Id;

            return View(vm);

        }
        [Authorize(Roles = "Dueño")]
        [HttpPost]
        public async Task<IActionResult> Editar(int id, LoginVM loginVM)
        {
            var usuarioDb = await _context.Usuarios.FindAsync(id);
            if (usuarioDb == null) return NotFound();

            if (await _context.Usuarios.AnyAsync(u => u.Nombre == loginVM.Nombre && u.Id != id))
            {
                ModelState.AddModelError("Nombre", "El nombre ya está registrado en otro usuario.");
            }

            if (await _context.Usuarios.AnyAsync(u => u.Correo == loginVM.Correo && u.Id != id))
            {
                ModelState.AddModelError("Correo", "El correo ya está registrado en otro usuario.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Roles = await _context.Roles.ToListAsync();
                ViewBag.UsuarioId = id;
                return View(loginVM);
            }

            usuarioDb.Nombre = loginVM.Nombre;
            usuarioDb.Correo = loginVM.Correo;
            usuarioDb.RolId = loginVM.RolID;

            if (!string.IsNullOrWhiteSpace(loginVM.Contraseña))
            {
                var hasher = new PasswordHasher<Usuario>();
                usuarioDb.Contraseña = hasher.HashPassword(usuarioDb, loginVM.Contraseña);
            }

            await _context.SaveChangesAsync();

            TempData["Exito"] = "Usuario actualizado correctamente";
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Dueño")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(e => e.Id == id);
            if (usuario == null)
            {
                return NotFound();
            }

            bool tieneVentas = await _context.Ventas.AnyAsync(v => v.UsuarioId == id);
            if (tieneVentas)
            {
                TempData["Error"] = $"No se puede eliminar al usuario '{usuario.Nombre}' porque tiene ventas registradas.";
                return RedirectToAction(nameof(Index));
            }

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();

            TempData["Exito"] = "Usuario eliminado correctamente";
            return RedirectToAction(nameof(Index));
        }
    }
}
