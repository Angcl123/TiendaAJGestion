using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaAJGestion.Controllers;
using TiendaAJGestion.Data;
using TiendaAJGestion.Models;

namespace TiendaAJGestion.Tests
{
    [TestClass]
    public class ProductoControllerTests //Actualizar Stock
    {
        private AppDBContext _context;
        private ProductoController _controller;

        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDBContext>()
                .UseInMemoryDatabase(databaseName: "ProductoTestDB_" + System.Guid.NewGuid().ToString())
                .Options;

            _context = new AppDBContext(options);

            _context.Productos.Add(new Producto
            {
                Id = 1,
                Nombre = "Arroz Costeño",
                Precio = 3.50m,
                Stock = 50, // Stock inicial es 50
                ProveedorId = 1
            });
            _context.SaveChanges();

            _controller = new ProductoController(_context);
        }

        [TestMethod]
        public async Task EditarProducto_ConStockNuevo_DebeActualizarStockEnBD()
        {
            var productoEditado = new Producto
            {
                Id = 1,
                Nombre = "Arroz Costeño (Editado)",
                Precio = 4.00m,
                Stock = 100, // Nuevo valor de stock
                ProveedorId = 1
            };


            // Llama al método 'Editar' con un solo argumento
            var resultado = await _controller.Editar(productoEditado);

            // Verifica que nos redirige a la lista
            Assert.IsInstanceOfType(resultado, typeof(RedirectToActionResult));

            // Verifica que el stock en la base de datos se actualizó
            var productoEnBD = await _context.Productos.FindAsync(1);
            Assert.AreEqual(100, productoEnBD.Stock, "El stock en la base de datos no se actualizó al nuevo valor.");
        }
    }
}
