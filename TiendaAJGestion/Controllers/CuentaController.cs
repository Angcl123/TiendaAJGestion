using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TiendaAJGestion.Data;
using TiendaAJGestion.Models;

namespace TiendaAJGestion.Controllers
{
    public class CuentaController : Controller
    {

        private readonly AppDBContext _appDbContext;
        private readonly PasswordHasher<Usuario> _passwordHasher;
        public CuentaController(AppDBContext appDbContext)
        {
            _appDbContext = appDbContext;
            _passwordHasher = new PasswordHasher<Usuario>();
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(string correo, string contraseña)
        {
			// Si el correo O la contraseña están vacíos, no podemos continuar.
			if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(contraseña))
			{
				ViewData["Mensaje"] = "Credenciales inválidas.";
				return View();
			}

			var usuario = await _appDbContext.Usuarios.Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Correo == correo);

            if (usuario == null || _passwordHasher.VerifyHashedPassword(usuario, usuario.Contraseña, contraseña) == PasswordVerificationResult.Failed)
            {
                ViewData["Mensaje"] = "Credenciales inválidas.";
                return View();
            }

            var claim = new List<Claim>
    {
        new Claim(ClaimTypes.Name, usuario.Nombre),
        new Claim(ClaimTypes.Email, usuario.Correo),
        new Claim(ClaimTypes.Role, usuario.Rol.Nombre)
    };

            var claimsIdentity = new ClaimsIdentity(
                claim,
                CookieAuthenticationDefaults.AuthenticationScheme,
                ClaimTypes.Name, // <-- Le decimos cuál es el Claim de Nombre
                ClaimTypes.Role   // <-- Le decimos cuál es el Claim de Rol
            );

            var claimPrincipal = new ClaimsPrincipal(claimsIdentity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimPrincipal);

            HttpContext.Session.SetInt32("UsuarioId", usuario.Id);

            if (usuario.Rol.Nombre == "Dueño" || usuario.Rol.Nombre == "Empleado")
            {
                return RedirectToAction("Lista", "Venta");
            }
            else
            {
                return RedirectToAction("Login");
            }
        }
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
        public IActionResult Denegado()
        {
            return View();
        }
    }
}
