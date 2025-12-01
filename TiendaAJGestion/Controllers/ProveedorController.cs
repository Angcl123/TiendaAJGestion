using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using TiendaAJGestion.Data;
using TiendaAJGestion.Models;

namespace TiendaAJGestion.Controllers
{
    public class ProveedorController : Controller
    {
        private readonly AppDBContext _context;
        public ProveedorController(AppDBContext appDbContext)
        {
            _context = appDbContext;
        }

        [HttpGet]
        public async Task<IActionResult> Lista()
        {
            var proveedores = await _context.Proveedores.ToListAsync();
            return View(proveedores);
        }
        [Authorize(Roles = "Dueño, Empleado")]
        [HttpGet]
        public IActionResult Nuevo()
        {
            return View();
        }
        [Authorize(Roles = "Dueño, Empleado")]
        [HttpPost]
        public async Task<IActionResult> Nuevo(Proveedor proveedor)
        {
            // Validar campos vacíos con espacios
            if (string.IsNullOrWhiteSpace(proveedor.Nombre))
            {
                ModelState.AddModelError("Nombre", "El nombre es obligatorio.");
                return View(proveedor);
            }

            if (string.IsNullOrWhiteSpace(proveedor.Direccion))
            {
                ModelState.AddModelError("Direccion", "La dirección es olbigatorio");
                return View(proveedor);
            }

            if (string.IsNullOrWhiteSpace(proveedor.RUC))
            {
                ModelState.AddModelError("RUC", "El RUC es obligatorio.");
                return View(proveedor);
            }

            if (proveedor.Telefono == 0)
            {
                ModelState.AddModelError("Telefono", "El teléfono es obligatorio.");
                return View(proveedor);
            }

            // Validación de duplicado por nombre
            if (await _context.Proveedores.AnyAsync(u => u.Nombre == proveedor.Nombre))
            {
                ModelState.AddModelError("Nombre", "El Proveedor ya está registrado");
                return View(proveedor);
            }

            // Validación de duplicado por RUC
            if (await _context.Proveedores.AnyAsync(u => u.RUC == proveedor.RUC))
            {
                ModelState.AddModelError("RUC", "El RUC ya está registrado en otro proveedor");
                return View(proveedor);
            }

            // Validar RUC para que tenga exactamente 11 dígitos
            if (!Regex.IsMatch(proveedor.RUC ?? "", @"^\d{11}$"))
            {
                ModelState.AddModelError("RUC", "El RUC debe tener exactamente 11 dígitos.");
                return View(proveedor);
            }

            // Validación de duplicado por Telefono
            if (await _context.Proveedores.AnyAsync(u => u.Telefono == proveedor.Telefono))
            {
                ModelState.AddModelError("Telefono", "El Telefono ya está registrado en otro proveedor");
                return View(proveedor);
            }


            _context.Proveedores.Add(proveedor);
            await _context.SaveChangesAsync();

            TempData["Exito"] = "Proveedor registrado exitosamente";
            return RedirectToAction(nameof(Lista));
        }

        [Authorize(Roles = "Dueño, Empleado")]
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var proveedor = await _context.Proveedores.FindAsync(id);
            if (proveedor == null) return NotFound();
            return View(proveedor);
        }
        [Authorize(Roles = "Dueño, Empleado")]
        [HttpPost]
        public async Task<IActionResult> Editar(Proveedor proveedor)
        {
            if (string.IsNullOrWhiteSpace(proveedor.Nombre))
            {
                ModelState.AddModelError("Nombre", "El nombre es olbigatorio.");
                return View(proveedor);
            }

            if (string.IsNullOrWhiteSpace(proveedor.Direccion))
            {
                ModelState.AddModelError("Direccion", "La dirección es olbigatorio.");
                return View(proveedor);
            }

            if (string.IsNullOrWhiteSpace(proveedor.RUC))
            {
                ModelState.AddModelError("RUC", "El RUC es obligatorio.");
                return View(proveedor);
            }

            if (proveedor.Telefono == 0)
            {
                ModelState.AddModelError("Telefono", "El teléfono es obligatorio.");
                return View(proveedor);
            }

            if (await _context.Proveedores.AnyAsync(u => u.Nombre == proveedor.Nombre && u.Id != proveedor.Id))
            {
                ModelState.AddModelError("Nombre", "El Proveedor ya está registrado");
                return View(proveedor);
            }

            if (await _context.Proveedores.AnyAsync(u => u.RUC == proveedor.RUC && u.Id != proveedor.Id))
            {
                ModelState.AddModelError("RUC", "El RUC ya está registrado en otro proveedor");
                return View(proveedor);
            }

            if (!Regex.IsMatch(proveedor.RUC ?? "", @"^\d{11}$"))
            {
                ModelState.AddModelError("RUC", "El RUC debe tener exactamente 11 dígitos numéricos.");
                return View(proveedor);
            }

            if (await _context.Proveedores.AnyAsync(u => u.Telefono == proveedor.Telefono && u.Id != proveedor.Id))
            {
                ModelState.AddModelError("Telefono", "El Telefono ya está registrado en otro proveedor");
                return View(proveedor);
            }

            _context.Proveedores.Update(proveedor);
            await _context.SaveChangesAsync();

            TempData["Exito"] = "Proveedor actualizado exitosamente";
            return RedirectToAction(nameof(Lista));
        }

        [Authorize(Roles = "Dueño")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var proveedor = await _context.Proveedores
                    .Include(p => p.Productos)
                    .FirstOrDefaultAsync(e => e.Id == id); if (proveedor == null)
            {
                return NotFound();
            }

            bool tieneProductos = await _context.Productos.AnyAsync(p => p.ProveedorId == id);
            if (tieneProductos)
            {
                TempData["Error"] = "No se puede eliminar el proveedor porque tiene productos registrados.";
                return RedirectToAction(nameof(Lista));
            }

            _context.Proveedores.Remove(proveedor);
            await _context.SaveChangesAsync();

            TempData["Exito"] = "Proveedor eliminado exitosamente";
            return RedirectToAction(nameof(Lista));
        }
    }
}
