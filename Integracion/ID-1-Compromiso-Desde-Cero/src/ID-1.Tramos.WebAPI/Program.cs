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
using Tramos.WebAPI.Cuentas;
using Tramos.WebAPI.OpenApi;

// El Program.cs de ID-1 en I4: el de I3 (EJ-N4.20 con el bacheo de EJ-N4.11 y su modificación) más la porción C de
// EJ-N3.15 (el ingreso con la cookie, los niveles como políticas y el autor de la sesión), sin cambiarle nada. Lo
// único propio de I4 es cómo llegan las políticas a los controladores: por la convención PoliticasDeLaMatriz.

// Primera mitad: registrar en el contenedor lo que la aplicación usa.
var builder = WebApplication.CreateBuilder(args);

// Quién escribe: el autor de cada alta y de cada modificación, del tramo y del bacheo, sale de la persona de la
// sesión, nunca del cuerpo del pedido (EJ-N3.15). Va antes de AddInfrastructure, que sólo registra SinAutor si nadie
// registró un autor.
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IAutorActual, AutorDeLaSesion>();

// La base: la cadena de conexión «Tramos» sale de la configuración (en el sistema, de la variable de entorno
// ConnectionStrings__Tramos; nunca del repositorio). Program.cs no nombra el motor: lo elige AddInfrastructure.
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("Tramos"));

// Los controladores, con su validación y con la matriz nivel × operación puesta en cada acción del caso.
builder.Services.AddControllers(opciones => opciones.Conventions.Add(new PoliticasDeLaMatriz()));
builder.Services.AddProblemDetails();              // los errores, en formato ProblemDetails

// La porción A, el tramo (EJ-N4.20).
builder.Services.AddScoped<AltaDeTramoHandler>();
builder.Services.AddScoped<ObtenerTramoPorIdHandler>();
builder.Services.AddScoped<ModificarTramoHandler>();
builder.Services.AddScoped<DarDeBajaTramoHandler>();

// La porción B, el bacheo: el alta (EJ-N4.11) y la modificación (HC-6).
builder.Services.AddScoped<AltaDeBacheoHandler>();
builder.Services.AddScoped<ModificarBacheoHandler>();

// La porción C (EJ-N3.15). El anillo de claves con que se cifra la cookie: la API y el panel usan el mismo nombre de
// aplicación y el mismo directorio (Sesion__DirectorioDeClaves). En el sistema, un volumen que comparten los dos
// servicios (compose.yaml); sin él, cada contenedor tendría sus claves y el panel no podría leer la cookie.
var proteccion = builder.Services.AddDataProtection().SetApplicationName(Sesion.Aplicacion);
var directorioDeClaves = builder.Configuration["Sesion:DirectorioDeClaves"];
if (!string.IsNullOrEmpty(directorioDeClaves))
    proteccion.PersistKeysToFileSystem(new DirectoryInfo(directorioDeClaves));

// Quién llama: ASP.NET Core Identity guarda las cuentas y verifica la clave; la sesión viaja en una cookie.
builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddIdentityCookies();
builder.Services.AddIdentityCore<IdentityUser>()
    .AddRoles<IdentityRole>()      // los niveles, como roles: al ingresar, el rol de la cuenta viaja en la cookie
    .AddSignInManager()            // el ingreso: verifica la clave, cuenta los intentos y emite la cookie
    .AddAlmacenDeCuentas();        // dónde están las cuentas (y sus roles): lo decide Infrastructure
builder.Services.ConfigureApplicationCookie(opciones =>
{
    opciones.Cookie.Name = Sesion.Cookie;
    opciones.Cookie.HttpOnly = true;
    opciones.Cookie.SameSite = SameSiteMode.Lax;
    opciones.ExpireTimeSpan = TimeSpan.FromHours(8);
    opciones.SlidingExpiration = true;
    // Una API no redirige a una página de ingreso: responde 401 (no sé quién sos) o 403 (sé quién sos, y no podés).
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

// Las dos políticas, una por columna de la matriz: «Lectura» (niveles 1, 2 y 4) y «AltaYModificacion» (2 y 4). La
// política de respaldo pide sesión en todo endpoint que nadie marcó.
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
    .AddPolicy(Politicas.Lectura, politica => politica.RequireRole(Politicas.QuienesLeen))
    .AddPolicy(Politicas.AltaYModificacion, politica => politica.RequireRole(Politicas.QuienesCargan));

// El documento OpenAPI declara el esquema de la cookie y, en cada operación que la pide, el requisito y su 401.
builder.Services.AddOpenApi(opciones =>
{
    opciones.AddDocumentTransformer<EsquemaDeCookie>();
    opciones.AddOperationTransformer<SeguridadDeCadaOperacion>();
});

// Segunda mitad: armar el pipeline que recorre cada pedido.
var app = builder.Build();

app.UseExceptionHandler();   // una excepción que nadie capturó sale como 500, en ProblemDetails y sin detalles internos
app.UseStatusCodePages();    // un 401, un 404 o un 405 sin cuerpo también sale en ProblemDetails

app.UseAuthentication();     // lee la cookie, si viene: arma quién es, con su rol
app.UseAuthorization();      // sin usuario identificado, 401; identificado y sin el rol que pide la política, 403

if (app.Environment.IsDevelopment())
    app.MapOpenApi().AllowAnonymous();

// Las capas que la WebAPI alcanza por sus referencias: pública y fuera del documento.
app.MapGet("/capas", () => new[]
{
    Tramos.Domain.Capa.Nombre,
    Tramos.Application.Capa.Nombre,
    Tramos.Infrastructure.Capa.Nombre,
    Tramos.Contracts.Capa.Nombre,
}).AllowAnonymous().ExcludeFromDescription();

app.MapControllers();        // sin esta línea, ningún controlador recibe pedidos

// El primer arranque: si no hay cuentas y la configuración trae AdministradorInicial, se crea esa cuenta (nivel 4).
await PrimerAdministrador.CrearSiFaltaAsync(app.Services, app.Configuration);

// Sólo en desarrollo, y sólo si la configuración trae CuentasDeEjemplo:Clave: «consulta» (nivel 1) y «carga»
// (nivel 2), para probar la matriz. En el sistema, las suma pruebas/cuentas-de-prueba.yaml.
if (app.Environment.IsDevelopment())
    await CuentasDeEjemplo.CrearSiFaltanAsync(app.Services, app.Configuration);

app.Run();
