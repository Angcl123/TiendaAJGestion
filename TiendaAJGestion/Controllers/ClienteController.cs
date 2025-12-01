using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using TiendaAJGestion.Data;
using TiendaAJGestion.Models;

namespace TiendaAJGestion.Controllers
{
    public class ClienteController : Controller
    {
        private readonly AppDBContext _context;
        public ClienteController(AppDBContext appDbContext)
        {
            _context = appDbContext;
        }

        [HttpGet]
        public async Task<IActionResult> Lista()
        {
            var clientes = await _context.Clientes.ToListAsync();
            return View(clientes);
        }

        [Authorize(Roles = "Dueño, Empleado")]
        [HttpGet]
        public IActionResult Nuevo()
        {
            return View();
        }
        [Authorize(Roles = "Dueño, Empleado")]
        [HttpPost]
        public async Task<IActionResult> Nuevo(Cliente cliente)
        {
            // Validar campos vacíos con espacios
            if (string.IsNullOrWhiteSpace(cliente.Nombre))
            {
                ModelState.AddModelError("Nombre", "El nombre es olbigatorio.");
                return View(cliente);
            }

            if (string.IsNullOrWhiteSpace(cliente.Direccion))
            {
                ModelState.AddModelError("Direccion", "La dirección es olbigatorio.");
                return View(cliente);
            }

            if (cliente.DNI == 0)
            {
                ModelState.AddModelError("DNI", "El DNI es obligatorio.");
                return View(cliente);
            }

            if (cliente.Telefono == 0)
            {
                ModelState.AddModelError("Telefono", "El teléfono es obligatorio.");
                return View(cliente);
            }

            // Validación de duplicado por nombre
            if (await _context.Clientes.AnyAsync(u => u.Nombre == cliente.Nombre))
            {
                ModelState.AddModelError("Nombre", "El Cliente ya está registrado");
                return View(cliente);
            }

            // Validación de duplicado por DNI
            if (await _context.Clientes.AnyAsync(u => u.DNI == cliente.DNI))
            {
                ModelState.AddModelError("DNI", "El DNI ya está registrado en otro cliente");
                return View(cliente);
            }

            // Validación de duplicado por Telefono
            if (await _context.Clientes.AnyAsync(u => u.Telefono == cliente.Telefono))
            {
                ModelState.AddModelError("Telefono", "El Telefono ya está registrado en otro cliente");
                return View(cliente);
            }

            // Validar DNI para que tenga exactamente 8 dígitos
            string dni = cliente.DNI.ToString();

            if (!Regex.IsMatch(dni, @"^\d{8}$"))
            {
                ModelState.AddModelError("DNI", "El DNI debe tener exactamente 8 dígitos.");
                return View(cliente);
            }

            // Validar telefono que empiece con 9 y que tenga exactamente con 9 dígitos
            string telefono = cliente.Telefono.ToString();

            if (!Regex.IsMatch(telefono, @"^9\d{8}$"))
            {
                ModelState.AddModelError("Telefono", "El número de celular debe tener exactamente 9 dígitos y comenzar con 9.");
                return View(cliente);
            }

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();

            TempData["Exito"] = "Cliente registrado exitosamente";
            return RedirectToAction("Lista");
        }
        [Authorize(Roles = "Dueño, Empleado")]
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var clientes = await _context.Clientes.FindAsync(id);
            if (clientes == null) return NotFound();
            return View(clientes);
        }
        [Authorize(Roles = "Dueño, Empleado")]
        [HttpPost]
        public async Task<IActionResult> Editar(Cliente cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente.Nombre))
            {
                ModelState.AddModelError("Nombre", "El nombre es olbigatorio");
                return View(cliente);
            }

            if (string.IsNullOrWhiteSpace(cliente.Direccion))
            {
                ModelState.AddModelError("Direccion", "La dirección es olbigatorio");
                return View(cliente);
            }

            if (cliente.DNI == 0)
            {
                ModelState.AddModelError("DNI", "El DNI es obligatorio.");
                return View(cliente);
            }

            if (cliente.Telefono == 0)
            {
                ModelState.AddModelError("Telefono", "El teléfono es obligatorio.");
                return View(cliente);
            }

            if (await _context.Clientes.AnyAsync(u => u.Nombre == cliente.Nombre && u.Id != cliente.Id))
            {
                ModelState.AddModelError("Nombre", "El Cliente ya está registrado");
                return View(cliente);
            }

            if (await _context.Clientes.AnyAsync(u => u.DNI == cliente.DNI && u.Id != cliente.Id))
            {
                ModelState.AddModelError("DNI", "El DNI ya está registrado en otro cliente");
                return View(cliente);
            }

            if (await _context.Clientes.AnyAsync(u => u.Telefono == cliente.Telefono && u.Id != cliente.Id))
            {
                ModelState.AddModelError("Telefono", "El Teléfono ya está registrado en otro cliente");
                return View(cliente);
            }

            string dni = cliente.DNI.ToString();

            if (!Regex.IsMatch(dni, @"^\d{8}$"))
            {
                ModelState.AddModelError("DNI", "El DNI debe tener exactamente 8 dígitos.");
                return View(cliente);
            }

            string telefono = cliente.Telefono.ToString();

            if (!Regex.IsMatch(telefono, @"^9\d{8}$"))
            {
                ModelState.AddModelError("Telefono", "El número de celular debe tener exactamente 9 dígitos y comenzar con 9.");
                return View(cliente);
            }

            _context.Clientes.Update(cliente);
            await _context.SaveChangesAsync();

            TempData["Exito"] = "Cliente actualizado exitosamente";
            return RedirectToAction(nameof(Lista));
        }

        [Authorize(Roles = "Dueño")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null)
            {
                return NotFound();
            }

            bool tieneVentas = await _context.Ventas.AnyAsync(v => v.ClienteId == id);
            if (tieneVentas)
            {
                TempData["Error"] = $"No se puede eliminar al cliente '{cliente.Nombre}' porque tiene ventas registradas.";
                return RedirectToAction(nameof(Lista));
            }

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();

            TempData["Exito"] = "Cliente eliminado exitosamente";
            return RedirectToAction(nameof(Lista));
        }

        // MÉTODO PARA EL MODAL DE VENTAS
        [HttpPost]
        public async Task<IActionResult> CrearAjax([FromBody] Cliente cliente)
        {
            // Validar campos vacíos con espacios
            if (string.IsNullOrWhiteSpace(cliente.Nombre))
            {
                return Json(new { success = false, message = "El nombre es obligatorio." });
            }
            if (string.IsNullOrWhiteSpace(cliente.Direccion))
            {
                return Json(new { success = false, message = "La dirección es obligatoria." });
            }
            if (cliente.DNI == 0)
            {
                return Json(new { success = false, message = "El DNI es obligatorio." });
            }
            if (cliente.Telefono == 0)
            {
                return Json(new { success = false, message = "El teléfono es obligatorio." });
            }

            // Validar DNI duplicado
            bool dniYaExiste = await _context.Clientes.AnyAsync(c => c.DNI == cliente.DNI);
            if (dniYaExiste)
            {
                return Json(new { success = false, message = "El DNI ya está registrado en otro cliente." });
            }

            // Validación de duplicado por nombre
            if (await _context.Clientes.AnyAsync(u => u.Nombre == cliente.Nombre))
            {
                return Json(new { success = false, message = "El Cliente ya está registrado." });
            }

            // Validación de duplicado por Telefono
            if (await _context.Clientes.AnyAsync(u => u.Telefono == cliente.Telefono))
            {
                return Json(new { success = false, message = "El Teléfono ya está registrado en otro cliente." });
            }

            // Validar DNI para que tenga exactamente 8 dígitos
            string dni = cliente.DNI.ToString();
            if (!Regex.IsMatch(dni, @"^\d{8}$"))
            {
                return Json(new { success = false, message = "El DNI debe tener exactamente 8 dígitos." });
            }

            // Validar telefono que empiece con 9 y que tenga exactamente 9 dígitos
            string telefono = cliente.Telefono.ToString();
            if (!Regex.IsMatch(telefono, @"^9\d{8}$"))
            {
                return Json(new { success = false, message = "El número de celular debe tener exactamente 9 dígitos y comenzar con 9." });
            }

            // Guardar el cliente
            try
            {
                _context.Clientes.Add(cliente);
                await _context.SaveChangesAsync();

                // Devuelve respuesta JSON de éxito
                return Json(new
                {
                    success = true,
                    id = cliente.Id,
                    text = $"{cliente.Nombre} ({cliente.DNI})"
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al guardar: " + ex.Message });
            }
        }
    }
}
