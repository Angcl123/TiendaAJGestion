using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaAJGestion.Data;
using TiendaAJGestion.Models;

namespace TiendaAJGestion.Controllers
{
    public class ProductoController : Controller
    {
        private readonly AppDBContext _context;
        public ProductoController(AppDBContext appDBContext)
        {
            _context = appDBContext;
        }

        [HttpGet]
        public async Task<IActionResult> Lista()
        {
            List<Producto> lista = await _context.Productos
                .Include(a => a.Proveedor)
                .ToListAsync();

            return View(lista);
        }
        [Authorize(Roles = "Dueño, Empleado")]
        [HttpGet]
        public async Task<IActionResult> Nuevo()
        {
            ViewBag.Proveedores = await _context.Proveedores.ToListAsync();
            return View();
        }
        [Authorize(Roles = "Dueño, Empleado")]
        [HttpPost]
        public async Task<IActionResult> Nuevo(Producto producto)
        {
            // Validar campos vacíos con espacios
            if (string.IsNullOrWhiteSpace(producto.Nombre))
            {
                ModelState.AddModelError("Nombre", "El nombre es obligatorio.");
                ViewBag.Proveedores = await _context.Proveedores.ToListAsync();
                return View(producto);
            }

            // Validación de duplicado por nombre
            if (await _context.Productos.AnyAsync(p => p.Nombre == producto.Nombre))
            {
                ModelState.AddModelError("Nombre", "El Producto ya está registrado");
                ViewBag.Proveedores = await _context.Proveedores.ToListAsync();
                return View(producto);
            }

            // Validar campo vacio
            if (producto.Precio == 0)
            {
                ModelState.AddModelError("Precio", "El Precio no puede ser 0.");
                ViewBag.Proveedores = await _context.Proveedores.ToListAsync();
                return View(producto);
            }

            // Validar Precio mayor a 0
            if (producto.Precio <= 0)
            {
                ModelState.AddModelError("Precio", "El precio debe ser mayor a 0.");
                ViewBag.Proveedores = await _context.Proveedores.ToListAsync();
                return View(producto);
            }

            // Validar stock >= 0
            if (producto.Stock < 0)
            {
                ModelState.AddModelError("Stock", "El stock no puede ser negativo.");
                ViewBag.Proveedores = await _context.Proveedores.ToListAsync();
                return View(producto);
            }

            // Validación de proveedor no existe
            if (!await _context.Proveedores.AnyAsync(c => c.Id == producto.ProveedorId))
            {
                ModelState.AddModelError("ProveedorId", "El Proveedor seleccionado no existe");
                ViewBag.Proveedores = await _context.Proveedores.ToListAsync();
                return View(producto);
            }

            if (producto.ProveedorId == 0)
            {
                ModelState.AddModelError("ProveedorId", "Debe seleccionar un proveedor.");
                ViewBag.Proveedores = await _context.Proveedores.ToListAsync(); // Recarga la lista para el formulario
                return View(producto);
            }

            await _context.Productos.AddAsync(producto);
            await _context.SaveChangesAsync();

            TempData["Exito"] = "Producto registrado exitosamente";
            return RedirectToAction(nameof(Lista));
        }
        [Authorize(Roles = "Dueño, Empleado")]
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            Producto producto = await _context.Productos.FirstAsync(e => e.Id == id);
            ViewBag.Proveedores = await _context.Proveedores.ToListAsync();
            return View(producto);

        }
        [Authorize(Roles = "Dueño, Empleado")]
        [HttpPost]
        public async Task<IActionResult> Editar(Producto producto)
        {
            if (string.IsNullOrWhiteSpace(producto.Nombre))
            {
                ModelState.AddModelError("Nombre", "El nombre es obligatorio.");
                ViewBag.Proveedores = await _context.Proveedores.ToListAsync();
                return View(producto);
            }

            if (await _context.Productos.AnyAsync(p => p.Nombre == producto.Nombre && p.Id != producto.Id))
            {
                ModelState.AddModelError("Nombre", "El Producto ya está registrado");
                ViewBag.Proveedores = await _context.Proveedores.ToListAsync();
                return View(producto);
            }

            if (producto.Precio == 0)
            {
                ModelState.AddModelError("Precio", "El Precio no puede ser 0");
                ViewBag.Proveedores = await _context.Proveedores.ToListAsync();
                return View(producto);
            }

            if (producto.Precio <= 0)
            {
                ModelState.AddModelError("Precio", "El precio debe ser mayor a 0.");
                ViewBag.Proveedores = await _context.Proveedores.ToListAsync();
                return View(producto);
            }

            if (producto.Stock < 0)
            {
                ModelState.AddModelError("Stock", "El stock no puede ser negativo.");
                ViewBag.Proveedores = await _context.Proveedores.ToListAsync();
                return View(producto);
            }

            if (!await _context.Proveedores.AnyAsync(p => p.Id == producto.ProveedorId))
            {
                ModelState.AddModelError("ProveedorId", "El Proveedor seleccionado no existe");
                ViewBag.Proveedores = await _context.Proveedores.ToListAsync();
                return View(producto);
            }

            if (producto.ProveedorId == 0)
            {
                ModelState.AddModelError("ProveedorId", "Debe seleccionar un proveedor.");
                ViewBag.Proveedores = await _context.Proveedores.ToListAsync(); // Recarga la lista para el formulario
                return View(producto);
            }

            _context.Productos.Update(producto);
            await _context.SaveChangesAsync();

            TempData["Exito"] = "Producto actualizado exitosamente";
            return RedirectToAction(nameof(Lista));
        }

        [Authorize(Roles = "Dueño")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var producto = await _context.Productos.FirstOrDefaultAsync(e => e.Id == id);
            if (producto == null)
            {
                return NotFound();
            }

            bool haSidoVendido = await _context.DetallesVenta.AnyAsync(d => d.ProductoId == id);
            if (haSidoVendido)
            {
                TempData["Error"] = $"No se puede eliminar el producto '{producto.Nombre}' porque ya tiene ventas registradas.";
                return RedirectToAction(nameof(Lista));
            }

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();

            TempData["Exito"] = "Producto eliminado exitosamente";
            return RedirectToAction(nameof(Lista));
        }
    }
}
