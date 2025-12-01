using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaAJGestion.Controllers;
using TiendaAJGestion.Data;
using TiendaAJGestion.Models;

namespace TiendaAJGestion.Tests
{
    [TestClass]
    public class ClienteControllerTests     //Validar DNI Duplicado
    {
        private AppDBContext _context;
        private ClienteController _controller;

        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDBContext>()
                .UseInMemoryDatabase(databaseName: "ClienteTestDB" + System.Guid.NewGuid().ToString()) // Usar un nombre único
                .Options;

            _context = new AppDBContext(options);

            _context.Clientes.Add(new Cliente
            {
                Id = 1,
                Nombre = "Cliente Existente",
                DNI = 77778888,
                Telefono = 987654321,
                Direccion = "Jr. Falso 123"
            });
            _context.SaveChanges();

            _controller = new ClienteController(_context);
        }

        [TestMethod]
        public async Task CrearCliente_ConDniDuplicado_DebeDevolverErrorEnModelo()
        {
            var clienteDuplicado = new Cliente
            {
                Nombre = "Cliente Nuevo",
                DNI = 77778888, // DNI duplicado
                Telefono = 911223344,
                Direccion = "Av. Siempre Viva 456"
            };

            var resultado = await _controller.Nuevo(clienteDuplicado);

            // Verificar que el resultado sea una Vista
            Assert.IsInstanceOfType(resultado, typeof(ViewResult), "El controlador deberia devolver una Vista (ViewResult) al fallar la validación.");

            // Verificar que el modelo devuelto tenga el error
            var vistaResultado = (ViewResult)resultado;
            Assert.IsFalse(vistaResultado.ViewData.ModelState.IsValid, "El ModelState debería ser inválido.");
        }
    }
}
