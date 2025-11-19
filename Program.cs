// --- Agregamos TODOS los 'using' necesarios ---
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using IndumentariaBD_MVC.Models;

// ----------------------------------------------------
// FASE 1: Configuración de Servicios (Builder)
// ----------------------------------------------------
var builder = WebApplication.CreateBuilder(args);

// 1. Configuración de la Conexión EF Core (Base de Datos)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<IndumentariaContext>(options =>
    options.UseSqlServer(connectionString)
);

// 2. Configurar la autenticación por Cookies (para la sesión)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Seguridad/Login"; // Ruta a la que se redirige si no está logueado
        options.AccessDeniedPath = "/Home/AccesoDenegado"; // Ruta para acceso denegado
    });

// 3. Agregar los servicios necesarios para la estructura MVC
builder.Services.AddControllersWithViews();


// ----------------------------------------------------
// FASE 2: Configuración del Pipeline (Middleware - app)
// ----------------------------------------------------
var app = builder.Build();
// --- INICIO DE BLOQUE DE INICIALIZACIÓN DE DATOS ---
using (var scope = app.Services.CreateScope())
{
var services = scope.ServiceProvider;
try
{
var context = services.GetRequiredService<IndumentariaContext>();
// Llamamos a nuestra clase DbInitializer
DbInitializer.Initialize(context);
}
catch (Exception ex)
{
var logger = services.GetRequiredService<ILogger<Program>>();
logger.LogError(ex, "Ocurrió un error al inicializar la base de datos.");
}
}
// --- FIN DE BLOQUE DE INICIALIZACIÓN ---

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
    // ...

    // Configure the HTTP request pipeline.
    if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Permite cargar archivos CSS, JS, imágenes

app.UseRouting(); // 1. Determina dónde ir (Controlador/Acción)

// 2. Seguridad: Autenticación y Autorización
app.UseAuthentication(); // ¿Quién eres? (Lee la cookie de sesión)
app.UseAuthorization(); // ¿Qué puedes hacer? (Verifica el rol)

// 3. Mapeo del controlador predeterminado
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Seguridad}/{action=Login}/{id?}");

app.Run();