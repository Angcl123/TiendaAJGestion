using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaAJGestion.Controllers;
using TiendaAJGestion.Data;
using TiendaAJGestion.Models;

namespace TiendaAJGestion.Tests
{
    [TestClass]
    public class CuentaControllerTests // Credenciales inválidas
    {
        private AppDBContext _context;
        private CuentaController _controller;
        private PasswordHasher<Usuario> _passwordHasher;

        [TestInitialize]
        public void Setup()
        {
            // Configura la Base de Datos en Memoria
            var options = new DbContextOptionsBuilder<AppDBContext>()
                .UseInMemoryDatabase(databaseName: "CuentaTestDB_" + System.Guid.NewGuid().ToString())
                .Options;

            _context = new AppDBContext(options);
            _passwordHasher = new PasswordHasher<Usuario>();

            // Crea un Rol de prueba
            _context.Roles.Add(new Rol { Id = 1, Nombre = "Dueño" });

            // Crea un Usuario de prueba con contraseña hasheada
            var usuarioTest = new Usuario
            {
                Id = 1,
                Nombre = "Usuario Prueba",
                Correo = "dueño@test.com",
                RolId = 1,
                Contraseña = _passwordHasher.HashPassword(null, "PasswordValido123")
            };
            _context.Usuarios.Add(usuarioTest);
            _context.SaveChanges();

            // Crea el controlador
            _controller = new CuentaController(_context);

            // Simula el HttpContext
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };
            _controller.HttpContext.Session = new FakeSession();
        }

        [TestMethod]
        public async Task Login_ConPasswordIncorrecto_DevuelveMensajeInvalido()
        {
            string correoValido = "dueño@test.com";
            string passwordIncorrecto = "Password_INCORRECTO_999";

            // Ejecuta el método Login del controlador
            var resultado = await _controller.Login(correoValido, passwordIncorrecto);

            // Verifica que devuelva una Vista
            Assert.IsInstanceOfType(resultado, typeof(ViewResult), "El controlador deberia devolver una Vista al fallar el login.");

            var vistaResultado = (ViewResult)resultado;

            // Verifica que el mensaje de error sea el genérico y correcto
            Assert.AreEqual("Credenciales inválidas.", vistaResultado.ViewData["Mensaje"], "El mensaje de error no es el esperado.");
        }
    }
}
