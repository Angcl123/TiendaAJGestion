using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaAJGestion.Data;
using TiendaAJGestion.Models;

namespace TiendaAJGestion.Controllers
{
    [Authorize(Roles = "Dueño, Empleado")]
    public class VentaController : Controller
    {
        private readonly AppDBContext _context;
        public VentaController(AppDBContext appDbContext)
        {
            _context = appDbContext;
        }

        [HttpGet]
        public async Task<IActionResult> Lista()
        {

            var lista = await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Detalles)
                    .ThenInclude(d => d.Producto)
                .OrderByDescending(v => v.Fecha)
                .ToListAsync();

            return View(lista);
        }

        [HttpGet]
        public async Task<IActionResult> RegistroVenta()
        {
            ViewBag.Productos = await _context.Productos.Where(p => p.Stock > 0).ToListAsync();
            ViewBag.Clientes = await _context.Clientes.ToListAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> RegistroVenta(int clienteId, List<int> productoIds, List<int> cantidades)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    if (clienteId == 0) ModelState.AddModelError(string.Empty, "Debe seleccionar un cliente.");

                    if (productoIds == null || cantidades == null || productoIds.Count != cantidades.Count)
                    {
                        ModelState.AddModelError(string.Empty, "Datos inválidos para registrar la venta. Verifica que hayas seleccionado los productos y cantidades correctamente.");
                        ViewBag.Productos = _context.Productos.ToList();
                        ViewBag.Clientes = _context.Clientes.ToList();
                        return View();
                    }

                    if (!ModelState.IsValid)
                    {
                        ViewBag.Productos = await _context.Productos.Where(p => p.Stock > 0).ToListAsync();
                        ViewBag.Clientes = await _context.Clientes.ToListAsync();
                        return View();
                    }

                    Venta nuevaVenta = new Venta
                    {
                        Fecha = DateTime.Now,
                        ClienteId = clienteId,
                        Total = 0,
                        Detalles = new List<DetalleVenta>()
                    };

                    int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");
                    if (usuarioId == null)
                    {
                        // Esto detendrá la operación y activará el 'catch'
                        throw new Exception("No se pudo identificar al usuario que registra la venta.");
                    }
                    nuevaVenta.UsuarioId = usuarioId.Value;

                    for (int i = 0; i < productoIds.Count; i++)
                    {
                        if (productoIds[i] == 0 || cantidades[i] == 0) continue;

                        int prodId = productoIds[i];
                        int cantidad = cantidades[i];

                        var producto = await _context.Productos.FindAsync(prodId);
                        if (producto == null)
                        {
                            ModelState.AddModelError($"productoIds[{i}]", $"El producto con ID {prodId} no existe.");
                            continue;
                        }

                        if (producto.Stock < cantidad)
                        {
                            ModelState.AddModelError(string.Empty, $"Stock insuficiente para el producto '{producto.Nombre}'.");
                            throw new Exception("Stock insuficiente.");
                        }

                        producto.Stock -= cantidad;
                        var detalle = new DetalleVenta
                        {
                            ProductoId = prodId,
                            Cantidad = cantidad,
                            Total = producto.Precio * cantidad // Guardar el subtotal
                        };

                        nuevaVenta.Total += producto.Precio * cantidad;
                        nuevaVenta.Detalles.Add(detalle);
                    }

                    if (nuevaVenta.Detalles.Count == 0)
                    {
                        ModelState.AddModelError(string.Empty, "Debe agregar al menos un producto a la venta.");
                        throw new Exception("No hay productos.");
                    }

                    await _context.Ventas.AddAsync(nuevaVenta);
                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(); // Revierte todo si algo falló
                                                       // Recarga los datos para la vista y muestra el error

                    if (!ModelState.IsValid)
                    {
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Ocurrió un error inesperado al registrar la venta.");
                    }

                    ViewBag.Productos = await _context.Productos.Where(p => p.Stock > 0).ToListAsync();
                    ViewBag.Clientes = await _context.Clientes.ToListAsync();
                    return View();
                }
            }

            TempData["Exito"] = "Venta registrada exitosamente.";
            return RedirectToAction("Lista");
        }
        [Authorize(Roles = "Dueño")]
        [HttpPost]
        public async Task<IActionResult> EliminarVenta(int id)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var venta = await _context.Ventas
                        .Include(v => v.Detalles) // Trae los detalles asociados
                        .FirstOrDefaultAsync(v => v.Id == id);

                    if (venta == null)
                    {
                        return NotFound();
                    }

                    // Devolver el stock de los productos
                    foreach (var detalle in venta.Detalles)
                    {
                        var producto = await _context.Productos.FindAsync(detalle.ProductoId);
                        if (producto != null)
                        {
                            producto.Stock += detalle.Cantidad; // Devuelve el stock
                        }
                    }

                    // Elimina los detalles primero
                    _context.DetallesVenta.RemoveRange(venta.Detalles);

                    // Luego elimina la venta
                    _context.Ventas.Remove(venta);

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                }
                catch
                {
                    await transaction.RollbackAsync();
                    TempData["Error"] = "Ocurrió un error al eliminar la venta.";
                    return RedirectToAction("Lista");
                }
            }

            TempData["Exito"] = "Venta eliminada exitosamente y stock restaurado.";
            return RedirectToAction("Lista");
        }

        [HttpGet]
        public async Task<IActionResult> Boleta(int id)
        {
            var venta = await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Detalles).ThenInclude(d => d.Producto)
                .Include(v => v.Usuario)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (venta == null) return NotFound();

            return View(venta);
        }

        [HttpGet]
        public async Task<IActionResult> GenerarBoletaPDF(int id)
        {
            var venta = await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Usuario)
                .Include(v => v.Detalles).ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (venta == null) return NotFound();
            var datosTienda = await _context.DatosTienda.FirstOrDefaultAsync();

            using (var ms = new MemoryStream())
            {
                var doc = new Document();
                PdfWriter.GetInstance(doc, ms);
                doc.Open();

                if (datosTienda != null)
                {
                    doc.Add(new Paragraph(datosTienda.Nombre));
                    doc.Add(new Paragraph("RUC: " + datosTienda.RUC));
                    doc.Add(new Paragraph("Dirección: " + datosTienda.Direccion));
                    doc.Add(new Paragraph("Teléfono: " + datosTienda.Telefono));
                }

                doc.Add(new Paragraph(" "));

                // Datos de la venta
                doc.Add(new Paragraph($"Fecha: {venta.Fecha:dd/MM/yyyy HH:mm}"));
                doc.Add(new Paragraph($"Cliente: {venta.Cliente?.Nombre}"));
                doc.Add(new Paragraph($"Registrado por: {venta.Usuario?.Nombre}"));
                doc.Add(new Paragraph(" "));

                // Tabla de productos
                PdfPTable table = new PdfPTable(4);
                table.AddCell("Producto");
                table.AddCell("Cantidad");
                table.AddCell("Precio Unitario");
                table.AddCell("Total");

                foreach (var d in venta.Detalles)
                {
                    table.AddCell(d.Producto?.Nombre);
                    table.AddCell(d.Cantidad.ToString());
                    table.AddCell($"S/. {d.Producto?.Precio.ToString("0.00")}");
                    table.AddCell($"S/. {(d.Cantidad * d.Producto.Precio).ToString("0.00")}");
                }

                doc.Add(table);

                doc.Add(new Paragraph(" "));
                doc.Add(new Paragraph($"TOTAL: S/. {venta.Total.ToString("0.00")}"));

                doc.Close();

                return File(ms.ToArray(), "application/pdf", $"boleta_venta_{venta.Id}.pdf");
            }
        }
    }
}
