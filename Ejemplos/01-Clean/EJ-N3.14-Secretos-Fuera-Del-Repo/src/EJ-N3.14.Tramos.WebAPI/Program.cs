using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Tramos.Application.AltaDeTramo;
using Tramos.Application.Lectura;
using Tramos.Contracts.Cuentas;
using Tramos.Infrastructure;
using Tramos.WebAPI.Configuracion;
using Tramos.WebAPI.Cuentas;
using Tramos.WebAPI.OpenApi;

// Primera mitad: registrar en el contenedor lo que la aplicación usa.
var builder = WebApplication.CreateBuilder(args);

// La base: la cadena de conexión «Tramos» sale de la configuración, nunca del repositorio. Program.cs no nombra el
// motor: lo elige AddInfrastructure.
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("Tramos"));

// La cadena lleva la contraseña de la base: es un secreto. En desarrollo la guarda Secret Manager (dotnet user-secrets,
// en la carpeta del usuario y fuera del proyecto); en un contenedor o en el servidor llega por la variable de entorno
// ConnectionStrings__Tramos. Si no llegó por ningún lado, la API no arranca y dice qué falta (ValidateOnStart), en
// lugar de fallar en el primer pedido que toque la base.
builder.Services.AddOptions<OpcionesDeLaBase>()
    .BindConfiguration(OpcionesDeLaBase.Seccion)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddControllers();                 // los controladores, con su validación
builder.Services.AddProblemDetails();              // los errores, en formato ProblemDetails
builder.Services.AddScoped<AltaDeTramoHandler>();  // el caso de uso del alta, tal cual
builder.Services.AddScoped<ObtenerTramoPorIdHandler>(); // la consulta por Id, que devuelve el modelo de lectura

// El anillo de claves con que se cifra la cookie. Para que el panel lea la cookie que emite esta API, las dos usan el
// mismo nombre de aplicación y el mismo directorio de claves (Sesion__DirectorioDeClaves, fuera del repositorio:
// quien tiene las claves puede fabricar una sesión). Sin directorio, las claves van al lugar que ASP.NET Core elige
// según el entorno (con HOME, la carpeta .aspnet/DataProtection-Keys del usuario; si no hay ninguno, sólo la memoria
// del proceso), y en un contenedor se pierden con él: las sesiones dejan de valer.
var proteccion = builder.Services.AddDataProtection().SetApplicationName(Sesion.Aplicacion);
var directorioDeClaves = builder.Configuration["Sesion:DirectorioDeClaves"];
if (!string.IsNullOrEmpty(directorioDeClaves))
    proteccion.PersistKeysToFileSystem(new DirectoryInfo(directorioDeClaves));

// Quién llama: el sistema de identidad de la plataforma (ASP.NET Core Identity) guarda las cuentas y verifica la
// clave; la sesión viaja en una cookie con el esquema Identity.Application.
builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddIdentityCookies();
builder.Services.AddIdentityCore<IdentityUser>()
    .AddSignInManager()            // el ingreso: verifica la clave, cuenta los intentos y emite la cookie
    .AddAlmacenDeCuentas();        // dónde están las cuentas: lo decide Infrastructure
builder.Services.ConfigureApplicationCookie(opciones =>
{
    opciones.Cookie.Name = Sesion.Cookie;
    opciones.Cookie.HttpOnly = true;               // el JavaScript de la página no la puede leer
    opciones.Cookie.SameSite = SameSiteMode.Lax;   // desde otro sitio viaja sólo al navegar con GET, nunca en su POST
    opciones.ExpireTimeSpan = TimeSpan.FromHours(8);
    opciones.SlidingExpiration = true;

    // Una API no manda a nadie a una página de ingreso: responde con el código y nada más. Desde .NET 10, en los
    // controladores con [ApiController] el manejador de la cookie ya responde 401 y 403 en lugar de redirigir, pero
    // deja un encabezado Location hacia /Account/Login, una página que esta API no tiene. Con estas dos líneas sale
    // sólo el código, y en todos los endpoints.
    opciones.Events.OnRedirectToLogin = contexto =>
    {
        contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;   // no sé quién sos
        return Task.CompletedTask;
    };
    opciones.Events.OnRedirectToAccessDenied = contexto =>
    {
        contexto.Response.StatusCode = StatusCodes.Status403Forbidden;      // sé quién sos, y no podés
        return Task.CompletedTask;
    };
});

// Toda operación pide sesión salvo la que se marca pública a propósito (AllowAnonymous). Es la fila «Sin
// identificar → 401» de la matriz nivel × operación del caso. Los niveles 1 y 2 (403) todavía no están.
builder.Services.AddAuthorization(opciones =>
    opciones.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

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

app.UseAuthentication();     // lee la cookie, si viene
app.UseAuthorization();      // decide: sin usuario identificado, 401

// El documento, sólo en desarrollo y público a propósito: quien llama lo lee antes de tener sesión.
if (app.Environment.IsDevelopment())
    app.MapOpenApi().AllowAnonymous();

// Las capas que la WebAPI alcanza por sus referencias. No es una operación del caso: queda pública y fuera del
// documento, como en los pasos anteriores.
app.MapGet("/capas", () => new[]
{
    Tramos.Domain.Capa.Nombre,
    Tramos.Application.Capa.Nombre,
    Tramos.Infrastructure.Capa.Nombre,
    Tramos.Contracts.Capa.Nombre,
}).AllowAnonymous().ExcludeFromDescription();

app.MapControllers();        // sin esta línea, ningún controlador recibe pedidos

// El primer arranque: si no hay cuentas y la configuración trae AdministradorInicial, se crea esa cuenta.
await PrimerAdministrador.CrearSiFaltaAsync(app.Services, app.Configuration);

app.Run();
