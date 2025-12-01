using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaAJGestion.Data;
using TiendaAJGestion.Models;

namespace TiendaAJGestion.Controllers
{
    [Authorize(Roles = "Dueño")]
    public class DashboardController : Controller
    {
        private readonly AppDBContext _context;

        public DashboardController(AppDBContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string periodo = "diario", string ordenarPor = "cantidad")
        {
            var hoy = DateTime.Today;
            ViewBag.TotalHoy = await _context.Ventas.Where(v => v.Fecha.Date == hoy).SumAsync(v => (decimal?)v.Total) ?? 0;
            ViewBag.TotalMes = await _context.Ventas.Where(v => v.Fecha.Month == hoy.Month && v.Fecha.Year == hoy.Year).SumAsync(v => (decimal?)v.Total) ?? 0;

            var ultimos7 = await _context.Ventas
                .Where(v => v.Fecha.Date >= hoy.AddDays(-6) && v.Fecha.Date <= hoy)
                .GroupBy(v => v.Fecha.Date)
                .Select(g => new { Fecha = g.Key, Total = g.Sum(v => v.Total) })
                .OrderBy(g => g.Fecha)
                .ToListAsync();

            ViewBag.Fechas = ultimos7.Select(x => x.Fecha.ToString("dd/MM")).ToArray();
            ViewBag.Valores = ultimos7.Select(x => x.Total).ToArray();

            (DateTime fechaInicio, _) = GetDateRange(periodo);

            // 1. Prepara la consulta base filtrando por el periodo seleccionado
            var queryBase = _context.DetallesVenta
                .Where(d => d.Venta.Fecha.Date >= fechaInicio.Date && d.Venta.Fecha.Date <= hoy.Date);

            // 2. Agrupa por producto y calcula totales
            var rankingQuery = queryBase
                .Include(d => d.Producto)
                .GroupBy(d => new { d.Producto.Id, d.Producto.Nombre })
                .Select(g => new
                {
                    g.Key.Nombre,
                    TotalCantidad = g.Sum(d => d.Cantidad),
                    TotalMonto = g.Sum(d => d.Cantidad * d.Producto.Precio)
                });

            // 3. Ordena según el parámetro 
            if (ordenarPor.ToLower() == "monto")
            {
                rankingQuery = rankingQuery.OrderByDescending(x => x.TotalMonto);
            }
            else
            {
                rankingQuery = rankingQuery.OrderByDescending(x => x.TotalCantidad);
            }

            // 4. Obtiene el Top 5 y lo envía a la vista
            var rankingProductos = await rankingQuery.Take(5).ToListAsync();
            ViewBag.RankingProductos = rankingProductos;

            // 5. Envía los parámetros actuales a la vista 
            ViewBag.PeriodoActual = periodo;
            ViewBag.OrdenActual = ordenarPor;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Reporte(string periodo)
        {
            (DateTime fechaInicio, DateTime fechaFin) = GetDateRange(periodo);

            var ventas = await GetVentasPorPeriodo(fechaInicio, fechaFin).ToListAsync();

            ViewBag.Periodo = periodo.ToUpper();
            ViewBag.FechaInicio = fechaInicio;
            ViewBag.FechaFin = fechaFin;
            ViewBag.TotalVentasPeriodo = ventas.Sum(v => v.Total);

            return View("Reporte", ventas);
        }

        [HttpGet]
        public async Task<IActionResult> ExportarReporteExcel(string periodo)
        {
            (DateTime fechaInicio, DateTime fechaFin) = GetDateRange(periodo);
            var ventas = await GetVentasPorPeriodo(fechaInicio, fechaFin).ToListAsync();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add($"Reporte_{periodo}");
                using (var ms = new MemoryStream())
                {
                    workbook.SaveAs(ms);
                    return File(ms.ToArray(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        $"ReporteVentas_{periodo}_{DateTime.Now:yyyyMMdd}.xlsx");
                }
            }
        }

        private IQueryable<Venta> GetVentasPorPeriodo(DateTime fechaInicio, DateTime fechaFin)
        {
            return _context.Ventas
                .Where(v => v.Fecha.Date >= fechaInicio.Date && v.Fecha.Date <= fechaFin.Date)
                .Include(v => v.Cliente)
                .Include(v => v.Usuario)
                .Include(v => v.Detalles)
                    .ThenInclude(d => d.Producto)
                .OrderBy(v => v.Fecha);
        }

        private (DateTime, DateTime) GetDateRange(string periodo)
        {
            DateTime hoy = DateTime.Today;
            switch (periodo.ToLower())
            {
                case "diario":
                    return (hoy, hoy);
                case "semanal":
                    return (hoy.AddDays(-6), hoy); // Últimos 7 días incluyendo hoy
                case "mensual":
                    return (new DateTime(hoy.Year, hoy.Month, 1), hoy); // Desde el inicio del mes hasta hoy
                default:
                    return (hoy, hoy); // Reporte diario
            }
        }
    }
}
