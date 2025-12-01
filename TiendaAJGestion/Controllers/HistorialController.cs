using ClosedXML.Excel;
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
    public class HistorialController : Controller
    {
        private readonly AppDBContext _context;

        public HistorialController(AppDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Lista(DateTime? fechaInicio, DateTime? fechaFin, string? cliente, string? producto)
        {
            var query = GetVentasFiltradas(fechaInicio, fechaFin, cliente, producto);
            var historial = await query.ToListAsync();

            ViewBag.TodosLosClientes = await _context.Clientes.OrderBy(c => c.Nombre).Select(c => c.Nombre).ToListAsync();
            ViewBag.TodosLosProductos = await _context.Productos.OrderBy(p => p.Nombre).Select(p => p.Nombre).ToListAsync();

            return View(historial);
        }
        [HttpGet]
        public async Task<IActionResult> ExportarPdf(DateTime? fechaInicio, DateTime? fechaFin, string? cliente, string? producto)
        {
            var query = GetVentasFiltradas(fechaInicio, fechaFin, cliente, producto);
            var historial = await query.ToListAsync();

            using (var ms = new MemoryStream())
            {
                var doc = new Document();
                PdfWriter.GetInstance(doc, ms);
                doc.Open();

                doc.Add(new Paragraph("Historial de Ventas - Tienda de Abarrotes AJ"));
                doc.Add(new Paragraph($"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}"));
                doc.Add(new Paragraph("\n"));

                foreach (var venta in historial)
                {
                    doc.Add(new Paragraph(
                        $"{venta.Fecha:dd/MM/yyyy HH:mm} - Cliente: {venta.Cliente?.Nombre} - Usuario: {venta.Usuario?.Nombre} - Total: S/.{venta.Total:0.00}"
                    ));
                }

                doc.Close();
                return File(ms.ToArray(), "application/pdf", "HistorialVentas.pdf");
            }
        }

        [HttpGet]
        public async Task<IActionResult> ExportarExcel(DateTime? fechaInicio, DateTime? fechaFin, string? cliente, string? producto)
        {
            var query = GetVentasFiltradas(fechaInicio, fechaFin, cliente, producto);
            var historial = await query.ToListAsync();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("HistorialVentas");
                worksheet.Cell(1, 1).Value = "Fecha";
                worksheet.Cell(1, 2).Value = "Cliente";
                worksheet.Cell(1, 3).Value = "Usuario";
                worksheet.Cell(1, 4).Value = "Producto";
                worksheet.Cell(1, 5).Value = "Cantidad";
                worksheet.Cell(1, 6).Value = "Precio Unitario";
                worksheet.Cell(1, 7).Value = "Total Venta";

                int fila = 2;
                foreach (var venta in historial)
                {
                    foreach (var detalle in venta.Detalles)
                    {
                        worksheet.Cell(fila, 1).Value = venta.Fecha.ToString("dd/MM/yyyy HH:mm");
                        worksheet.Cell(fila, 2).Value = venta.Cliente?.Nombre;
                        worksheet.Cell(fila, 3).Value = venta.Usuario?.Nombre;
                        worksheet.Cell(fila, 4).Value = detalle.Producto?.Nombre;
                        worksheet.Cell(fila, 5).Value = detalle.Cantidad;
                        worksheet.Cell(fila, 6).Value = detalle.Producto?.Precio ?? 0;
                        worksheet.Cell(fila, 7).Value = venta.Total;
                        fila++;
                    }
                }

                using (var ms = new MemoryStream())
                {
                    workbook.SaveAs(ms);
                    return File(ms.ToArray(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "HistorialVentas.xlsx");
                }
            }
        }

        private IQueryable<Venta> GetVentasFiltradas(DateTime? fechaInicio, DateTime? fechaFin, string? cliente, string? producto)
        {
            // Prepara la consulta base
            var query = _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Usuario)
                .Include(v => v.Detalles)
                    .ThenInclude(d => d.Producto)
                .AsQueryable();

            // Aplica los filtros
            if (fechaInicio.HasValue)
                query = query.Where(v => v.Fecha.Date >= fechaInicio.Value.Date);

            if (fechaFin.HasValue)
                query = query.Where(v => v.Fecha.Date <= fechaFin.Value.Date);

            if (!string.IsNullOrEmpty(cliente))
                query = query.Where(v => v.Cliente.Nombre.Contains(cliente));

            // 2. HU_08 - CP3: Añade el nuevo filtro por nombre de producto
            if (!string.IsNullOrEmpty(producto))
                query = query.Where(v => v.Detalles.Any(d => d.Producto.Nombre.Contains(producto)));

            // Devuelve la consulta ordenada, lista para ser ejecutada
            return query.OrderByDescending(v => v.Fecha);
        }

    }
}
