using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using BumburysRestaurant.Models;

var builder = WebApplication.CreateBuilder(args);

// Conexión a SQL Server
builder.Services.AddDbContext<BumburysRestaurantDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("BumburysConnection")));

// Servicios MVC
builder.Services.AddControllersWithViews();

// Configuración de Autenticación por Cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccesoDenegado";
        options.ExpireTimeSpan = TimeSpan.FromHours(4);
        options.SlidingExpiration = true;
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();

/* ============================================================================
   CREDENCIALES DE ACCESO AL SISTEMA - BUMBURY'S RESTAURANT
   ============================================================================
   Rol             | Usuario       | Contraseña   | Vista / Panel Principal
   ----------------|---------------|--------------|-----------------------------
   Administrador   | admin         | admin123     | /Home/Index (Dashboard)
   Recepción       | recepcion     | recepcion123 | /Recepcion/PanelRecepcion
   Mesero          | mesero        | mesero123    | /Recepcion/PanelMesero
   Cajero          | cajero        | cajero123    | /Pagos/PanelCaja
   Cocina          | cocina        | cocina123    | /Cocina/Index
   ============================================================================ */