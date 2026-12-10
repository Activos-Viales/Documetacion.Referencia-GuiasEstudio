using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Tramos.Application;
using Tramos.Application.AltaDeBacheo;
using Tramos.Application.AltaDeTramo;
using Tramos.Application.BajaDeTramo;
using Tramos.Application.Lectura;
using Tramos.Application.ModificacionDeBacheo;
using Tramos.Application.ModificacionDeTramo;
using Tramos.Contracts.Cuentas;
using Tramos.Infrastructure;
using Tramos.Infrastructure.Id3;
using Tramos.WebAPI.Cuentas;
using Tramos.WebAPI.OpenApi;

// El Program.cs de ID-3: el de ID-1 en I5 (src/ID-1.Tramos.WebAPI/Program.cs), que se lee allí con sus comentarios,
// más las líneas marcadas «ID-3». Un Program.cs no se puede compilar por su ruta y además extenderlo: por eso éste es
// el único archivo de la API que repite el de ID-1.

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IAutorActual, AutorDeLaSesion>();
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("Tramos"));

// ID-3 · La baja lógica (U-N2.5): «dar de baja» marca el tramo en vez de borrarlo, con el autor de la sesión.
builder.Services.AddBajaLogica();
// ID-3 · La capa publicada (U-N9.3), con OTRA cadena: la de la cuenta de consulta, que sólo lee.
builder.Services.AddCapaPublicada(builder.Configuration.GetConnectionString("Capa"));

builder.Services.AddControllers(opciones => opciones.Conventions.Add(new PoliticasDeLaMatriz()));
builder.Services.AddProblemDetails();

builder.Services.AddScoped<AltaDeTramoHandler>();
builder.Services.AddScoped<ObtenerTramoPorIdHandler>();
builder.Services.AddScoped<ModificarTramoHandler>();
builder.Services.AddScoped<DarDeBajaTramoHandler>();
builder.Services.AddScoped<AltaDeBacheoHandler>();
builder.Services.AddScoped<ModificarBacheoHandler>();

var proteccion = builder.Services.AddDataProtection().SetApplicationName(Sesion.Aplicacion);
var directorioDeClaves = builder.Configuration["Sesion:DirectorioDeClaves"];
if (!string.IsNullOrEmpty(directorioDeClaves))
    proteccion.PersistKeysToFileSystem(new DirectoryInfo(directorioDeClaves));

builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddIdentityCookies();
builder.Services.AddIdentityCore<IdentityUser>()
    .AddRoles<IdentityRole>()
    .AddSignInManager()
    .AddAlmacenDeCuentas();
builder.Services.ConfigureApplicationCookie(opciones =>
{
    opciones.Cookie.Name = Sesion.Cookie;
    opciones.Cookie.HttpOnly = true;
    opciones.Cookie.SameSite = SameSiteMode.Lax;
    opciones.ExpireTimeSpan = TimeSpan.FromHours(8);
    opciones.SlidingExpiration = true;
    opciones.Events.OnRedirectToLogin = contexto =>
    {
        contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };
    opciones.Events.OnRedirectToAccessDenied = contexto =>
    {
        contexto.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});

builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
    .AddPolicy(Politicas.Lectura, politica => politica.RequireRole(Politicas.QuienesLeen))
    .AddPolicy(Politicas.AltaYModificacion, politica => politica.RequireRole(Politicas.QuienesCargan));

builder.Services.AddOpenApi(opciones =>
{
    opciones.AddDocumentTransformer<EsquemaDeCookie>();
    opciones.AddOperationTransformer<SeguridadDeCadaOperacion>();
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
    app.MapOpenApi().AllowAnonymous();

app.MapGet("/capas", () => new[]
{
    Tramos.Domain.Capa.Nombre,
    Tramos.Application.Capa.Nombre,
    Tramos.Infrastructure.Capa.Nombre,
    Tramos.Contracts.Capa.Nombre,
}).AllowAnonymous().ExcludeFromDescription();

app.MapControllers();

await PrimerAdministrador.CrearSiFaltaAsync(app.Services, app.Configuration);
if (app.Environment.IsDevelopment())
    await CuentasDeEjemplo.CrearSiFaltanAsync(app.Services, app.Configuration);

app.Run();
