using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaAJGestion.Controllers;
using TiendaAJGestion.Data;
using TiendaAJGestion.Models;

namespace TiendaAJGestion.Tests
{
    [TestClass]
    public class VentaControllerTests
    {
        private AppDBContext _context;
        private VentaController _controller;

        [TestInitialize]
        public void Setup()
        {
            // Base de datos temporal en memoria
            var options = new DbContextOptionsBuilder<AppDBContext>()
                .UseInMemoryDatabase(databaseName: "VentaTestDB")
                .EnableSensitiveDataLogging()
                .Options;

            _context = new AppDBContext(options);

            // Crear entidades necesarias
            var rol = new Rol
            {
                Id = 1,
                Nombre = "Vendedor"
            };

            var datosTienda = new DatosTienda
            {
                Id = 1,
                RUC = "71347267",
                Nombre = "Tienda de Abarrotes AJ",
                Direccion = "Cajamarca - Jr El Inca",
                Telefono = 956456234
            };

            var usuario = new Usuario
            {
                Id = 1,
                Nombre = "Vendedor1",
                Correo = "vendedor@tiendaaj.com",
                Contraseña = "123456",
                RolId = 1,
                DatosTiendaId = 1
            };

            var proveedor = new Proveedor
            {
                Id = 1,
                Nombre = "Proveedor S.A.C.",
                RUC = "20123456789",
                Telefono = 987654321,
                Direccion = "Av. Principal 123"
            };

            var cliente = new Cliente
            {
                Id = 1,
                Nombre = "Juan Pérez",
                DNI = 74561234,
                Telefono = 987654321,
                Direccion = "Jr. El Inca 456"
            };

            var producto = new Producto
            {
                Id = 1,
                Nombre = "Arroz Costeño 1kg",
                Precio = 5,
                Stock = 10,
                ProveedorId = 1
            };

            // Guardar entidades en la BD en memoria
            _context.Roles.Add(rol);
            _context.DatosTienda.Add(datosTienda);
            _context.Usuarios.Add(usuario);
            _context.Proveedores.Add(proveedor);
            _context.Clientes.Add(cliente);
            _context.Productos.Add(producto);
            _context.SaveChanges();

            // Crear el controlador
            _controller = new VentaController(_context);
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            // Simular sesión
            _controller.HttpContext.Session = new FakeSession();
            _controller.HttpContext.Session.SetInt32("UsuarioId", 1);
        }

        [TestMethod]
        public void RegistrarVenta_DeberiaRegistrarVentaYActualizarStock()
        {
            int clienteId = 1;
            var productoIds = new List<int> { 1 };
            var cantidades = new List<int> { 2 };

            var result = _controller.RegistroVenta(clienteId, productoIds, cantidades);

            var ventaRegistrada = _context.Ventas
                .Include(v => v.Detalles)
                .FirstOrDefault();

            Assert.IsNotNull(ventaRegistrada, "❌ La venta no se registró correctamente.");
            Assert.AreEqual(1, ventaRegistrada.Detalles.Count, "❌ La venta debería tener 1 detalle.");
            Assert.AreEqual(10, ventaRegistrada.Total, "❌ El total de la venta debería ser 10 (2 x 5).");
            Assert.AreEqual(8, _context.Productos.First().Stock, "❌ El stock debería haberse reducido a 8.");
            Assert.IsInstanceOfType(result, typeof(RedirectToActionResult), "❌ Debería redirigir a la acción Lista.");
        }
    }

    public class FakeSession : ISession
    {
        private readonly Dictionary<string, byte[]> _sessionStorage = new();

        public IEnumerable<string> Keys => _sessionStorage.Keys;
        public string Id => Guid.NewGuid().ToString();
        public bool IsAvailable => true;

        public void Clear() => _sessionStorage.Clear();
        public Task CommitAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task LoadAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

        public void Remove(string key) => _sessionStorage.Remove(key);
        public void Set(string key, byte[] value) => _sessionStorage[key] = value;
        public bool TryGetValue(string key, out byte[] value) => _sessionStorage.TryGetValue(key, out value);
    }
}
