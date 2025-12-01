using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TiendaAJGestion.Data;
using TiendaAJGestion.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSession();

builder.Services.AddDbContext<AppDBContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("CadenaSQL"));
});

// Configurar autenticación con cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Cuenta/Login";
        options.AccessDeniedPath = "/Cuenta/Denegado";
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.UseSession();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDBContext>();

    // Semilla de roles si no existen
    if (!context.Roles.Any())
    {
        var rolDueño = new Rol { Nombre = "Dueño" };
        var rolEmpleado = new Rol { Nombre = "Empleado" };

        context.Roles.AddRange(rolDueño, rolEmpleado);
        context.SaveChanges();

        var hasher = new PasswordHasher<Usuario>();

        // Crear usuario con el rol Dueño
        var usuario = new Usuario
        {
            Nombre = "Angel Rodriguez",
            Correo = "amijaelcr@gmail.com",
            RolId = rolDueño.Id
        };

        usuario.Contraseña = hasher.HashPassword(usuario, "123");
        context.Usuarios.Add(usuario);
    }

    // Crear configuración de tienda si no existe
    if (!context.DatosTienda.Any())
    {
        context.DatosTienda.Add(new DatosTienda
        {
            RUC = "71347267888",
            Nombre = "Tienda de Abarrotes AJ",
            Direccion = "Cajamarca - Jr El Inca",
            Telefono = 956456234
        });
    }

    context.SaveChanges();
}

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Cuenta}/{action=Login}/{id?}");

app.Run();
