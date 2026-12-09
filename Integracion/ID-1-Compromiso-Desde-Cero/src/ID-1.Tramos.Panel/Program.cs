using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Tramos.Contracts.Cuentas;
using Tramos.Panel.Api;
using Tramos.Panel.Components;
using Tramos.Panel.Cuentas;

// El Program.cs del panel de ID-1 en I4: el de I3 (el panel de EJ-N4.20 con los clientes del bacheo) más la sesión
// del panel de EJ-N4.12, sin cambiarle nada: la misma cookie que emite la API, leída con el mismo anillo de claves,
// las mismas dos políticas, el ingreso y la salida, y la cookie de quien pide reenviada en cada pedido a la API.
// Lo único propio: los tres clientes de I3 también llevan el reenvío, y el cliente del ingreso usa la misma
// dirección que ellos («Api:BaseUrl»).

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// La sesión es la cookie que emite la API (EJ-N4.12). El panel la lee con el mismo esquema, nombre de cookie, nombre
// de aplicación y directorio de claves (Sesion__DirectorioDeClaves): en el sistema, el volumen que comparte con la API.
var proteccion = builder.Services.AddDataProtection().SetApplicationName(Sesion.Aplicacion);
var directorioDeClaves = builder.Configuration["Sesion:DirectorioDeClaves"];
if (!string.IsNullOrEmpty(directorioDeClaves))
    proteccion.PersistKeysToFileSystem(new DirectoryInfo(directorioDeClaves));

builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddCookie(IdentityConstants.ApplicationScheme, opciones =>
    {
        opciones.Cookie.Name = Sesion.Cookie;
        opciones.LoginPath = "/ingreso";              // sin sesión, a ingresar
        opciones.AccessDeniedPath = "/sin-permiso";   // con sesión y sin el nivel: el estado «sin permiso»
    });

// Todo el panel pide sesión, salvo lo que se marca público (el ingreso y las hojas). Las políticas son las de la API;
// no protegen los datos: eso lo hace la API, que vuelve a decidir en cada pedido.
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
    .AddPolicy(Politicas.Lectura, politica => politica.RequireRole(Politicas.QuienesLeen))
    .AddPolicy(Politicas.AltaYModificacion, politica => politica.RequireRole(Politicas.QuienesCargan));
builder.Services.AddCascadingAuthenticationState();

// La API, por HTTP, en «Api:BaseUrl» (en el sistema, el servicio «api»). Cada cliente lleva la cookie de quien pide
// (ReenvioDeLaSesion) y no guarda cookies propias (UseCookies = false): si las guardara, la sesión de una persona
// viajaría en los pedidos de otra, porque el manejador se comparte.
Uri Api() => new(builder.Configuration["Api:BaseUrl"]
    ?? throw new InvalidOperationException("Falta la dirección de la API («Api:BaseUrl»)."));
static SocketsHttpHandler SinCookiesPropias() => new() { UseCookies = false };

builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<ReenvioDeLaSesion>();
builder.Services.AddHttpClient(ApiDeTramos.Nombre, http => http.BaseAddress = Api())          // el ingreso (EJ-N4.12)
    .ConfigurePrimaryHttpMessageHandler(SinCookiesPropias).AddHttpMessageHandler<ReenvioDeLaSesion>();
builder.Services.AddHttpClient<ClienteDeTramos>(http => http.BaseAddress = Api())             // la porción A (EJ-N4.20)
    .ConfigurePrimaryHttpMessageHandler(SinCookiesPropias).AddHttpMessageHandler<ReenvioDeLaSesion>();
builder.Services.AddHttpClient<ClienteDeBacheos>(http => http.BaseAddress = Api())            // el alta del bacheo (EJ-N4.11)
    .ConfigurePrimaryHttpMessageHandler(SinCookiesPropias).AddHttpMessageHandler<ReenvioDeLaSesion>();
builder.Services.AddHttpClient<ModificacionDeBacheos>(http => http.BaseAddress = Api())       // la modificación (HC-6)
    .ConfigurePrimaryHttpMessageHandler(SinCookiesPropias).AddHttpMessageHandler<ReenvioDeLaSesion>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets().AllowAnonymous();   // las hojas y los guiones: la página de ingreso también los usa
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
app.MapearSesion();                       // /cuenta/ingreso y /cuenta/salida (EJ-N4.12)

app.Run();
