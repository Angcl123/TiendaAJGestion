using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaAJGestion.Controllers;
using TiendaAJGestion.Data;
using TiendaAJGestion.Models;

namespace TiendaAJGestion.Tests
{
    [TestClass]
    public class ProveedorControllerTests // RUC duplicado
    {
        private AppDBContext _context;
        private ProveedorController _controller;

        [TestInitialize]
        public void Setup()
        {
            // Configura la Base de Datos en Memoria
            var options = new DbContextOptionsBuilder<AppDBContext>()
                .UseInMemoryDatabase(databaseName: "ProveedorTestDB_" + System.Guid.NewGuid().ToString())
                .Options;

            _context = new AppDBContext(options);

            // Inserta un proveedor de prueba
            _context.Proveedores.Add(new Proveedor
            {
                Id = 1,
                Nombre = "Proveedor Existente",
                RUC = "12345678901", // RUC que ya existe
                Telefono = 999888777,
                Direccion = "Av. Falsa 123"
            });
            _context.SaveChanges();

            // Crea el controlador
            _controller = new ProveedorController(_context);
        }

        [TestMethod]
        public async Task CrearProveedor_ConRucDuplicado_DebeDevolverErrorEnModelo()
        {
            // Crea un proveedor nuevo con el MISMO RUC
            var proveedorDuplicado = new Proveedor
            {
                Nombre = "Proveedor Nuevo",
                RUC = "12345678901", // RUC duplicado
                Telefono = 911223344,
                Direccion = "Av. Siempre Viva 456"
            };

            var resultado = await _controller.Nuevo(proveedorDuplicado);

            // Verifica que devuelva la Vista
            Assert.IsInstanceOfType(resultado, typeof(ViewResult), "El controlador deberia devolver una Vista (ViewResult) al fallar la validación.");

            // Verifica que el modelo devuelto tenga el error
            var vistaResultado = (ViewResult)resultado;
            Assert.IsFalse(vistaResultado.ViewData.ModelState.IsValid, "El ModelState debería ser inválido porque el RUC está duplicado.");
        }
    }
}
