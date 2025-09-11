using CitMed.Data;
using CitMed.Helpers;
using CitMed.Models;
using Microsoft.EntityFrameworkCore;              // ? AGREGAR este using
            // ? AGREGAR este using

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// ? AGREGAR estas 2 líneas aquí ?
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    //Verifica si existe el usuario administrador
    var admin = db.Empleados.FirstOrDefault(e => e.Correo == "admin@citmed.local");
    if (admin == null)
    {
        admin = new CitMed.Models.Empleado
        {
            Nombres = "Administrador",
            Apellidos = "General",
            Genero = "M",
            FechaNacimiento = new DateTime(1980, 1, 1),
            DUI = "00000000-7",
            NIT = "0000-00000-000-0",
            Correo = "admin@citamed.local",
            Direccion = "Oficina Central",
            Estado = Empleado.EstadoEmpleado.Activo,
            FechaCreacion = DateTime.Now,
        };
        db.Empleados.Add(admin);
        db.SaveChanges();

        //Generar el hash y la salt
        var (hash, salt) = PasswordHelper.HashPassword("MiPassword123");

        var credencial = new Credencial
        {
            IdEmpleado = admin.id_empleado,
            PasswordHash = hash,
            PasswordSalt = salt,
            FechaUltimoCambio = DateTime.Now,
            IntentosFallidos = 0,
            RequiereCambioPassword = false,

        };
        db.Credenciales.Add(credencial);
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();