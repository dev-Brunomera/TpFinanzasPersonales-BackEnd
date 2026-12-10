using System.Globalization;
using FinanzasPersonales.Data;
using FinanzasPersonales.Mappers;
using FinanzasPersonales.Repositories;
using FinanzasPersonales.Services;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ================== 1) REGISTRO DE SERVICIOS (Inyección de Dependencias) ==================

// MVC: controladores con vistas
builder.Services.AddControllersWithViews();

// Entity Framework Core con SQL Server (LocalDB). La cadena de conexión está en appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositorios: "cuando alguien pida ICategoriaRepository, dale un CategoriaRepository"
// AddScoped = se crea una instancia nueva por cada petición HTTP
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<IGastoRepository, GastoRepository>();

// Servicios (lógica de negocio)
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IGastoService, GastoService>();

// AutoMapper: registramos el perfil con las conversiones Entidad <-> DTO
builder.Services.AddAutoMapper(config => config.AddProfile<MappingProfile>());

var app = builder.Build();

// ================== 2) BASE DE DATOS ==================
// Aplica las migraciones pendientes al iniciar (crea la BD si no existe).
// Es lo mismo que correr "Update-Database" en la Consola del Administrador de Paquetes.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.Migrate();
}

// ================== 3) PIPELINE (middlewares) ==================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Usamos cultura "en-US" para que los decimales se escriban con PUNTO (ej: 1500.50).
// Así no hay problemas entre el navegador, la validación y el servidor.
// Para MOSTRAR los montos en formato argentino cada vista usa la cultura "es-AR"
var cultura = new CultureInfo("en-US");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(cultura),
    SupportedCultures = new List<CultureInfo> { cultura },
    SupportedUICultures = new List<CultureInfo> { cultura }
});

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// Ruta por defecto: /{controlador}/{acción}/{id opcional}
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
