using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using TiendaAJGestion.Data;
using TiendaAJGestion.Models;

namespace TiendaAJGestion.Controllers
{
    public class DatosController : Controller
    {
        private readonly AppDBContext _context;
        public DatosController(AppDBContext appDBContext)
        {
            _context = appDBContext;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var datosTienda = await _context.DatosTienda.FirstOrDefaultAsync();
            return View(datosTienda);
        }

        [Authorize(Roles = "Dueño")]
        [HttpGet]
        public async Task<IActionResult> Editar()
        {
            var datosTienda = await _context.DatosTienda.FirstOrDefaultAsync();
            if (datosTienda == null) return NotFound();

            return View(datosTienda);
        }

        [Authorize(Roles = "Dueño")]
        [HttpPost]
        public async Task<IActionResult> Editar(DatosTienda datosTienda)
        {
            // Validar campos vacíos con espacios
            if (string.IsNullOrWhiteSpace(datosTienda.Nombre))
            {
                ModelState.AddModelError("Nombre", "El nombre es obligatorio.");
                return View(datosTienda);
            }

            if (string.IsNullOrWhiteSpace(datosTienda.Direccion))
            {
                ModelState.AddModelError("Direccion", "La dirección es obligatorio.");
                return View(datosTienda);
            }

            if (string.IsNullOrWhiteSpace(datosTienda.RUC))
            {
                ModelState.AddModelError("RUC", "El RUC es obligatorio.");
                return View(datosTienda);
            }

            if (datosTienda.Telefono == 0)
            {
                ModelState.AddModelError("Telefono", "El teléfono es obligatorio.");
                return View(datosTienda);
            }

            // Validar que el RUC tenga exactamente 11 dígitos numéricos
            if (!Regex.IsMatch(datosTienda.RUC ?? "", @"^\d{11}$"))
            {
                ModelState.AddModelError("RUC", "El RUC debe tener exactamente 11 dígitos numéricos.");
                return View(datosTienda);
            }

            // Validar telefono que empiece con 9 y que tenga exactamente con 9 dígitos
            string telefono = datosTienda.Telefono.ToString();
            if (!Regex.IsMatch(telefono, @"^9\d{8}$"))
            {
                ModelState.AddModelError("Telefono", "El número de celular debe tener exactamente 9 dígitos y comenzar con 9.");
                return View(datosTienda);
            }

            _context.DatosTienda.Update(datosTienda);
            await _context.SaveChangesAsync();

            TempData["Exito"] = "Datos actualizados exitosamente";
            return RedirectToAction(nameof(Index));
        }
    }
}
