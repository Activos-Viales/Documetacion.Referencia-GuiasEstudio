using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Tramos.Contracts.Cuentas;
using Tramos.Panel.Adaptadores;
using Tramos.Panel.Api;
using Tramos.Panel.Components;
using Tramos.Panel.Cuentas;
using Tramos.Panel.Mapa;

// El Program.cs del panel de ID-3: el de ID-1 en I5 (src/ID-1.Tramos.Panel/Program.cs), que se lee allí con sus
// comentarios, más las líneas marcadas «ID-3».

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var proteccion = builder.Services.AddDataProtection().SetApplicationName(Sesion.Aplicacion);
var directorioDeClaves = builder.Configuration["Sesion:DirectorioDeClaves"];
if (!string.IsNullOrEmpty(directorioDeClaves))
    proteccion.PersistKeysToFileSystem(new DirectoryInfo(directorioDeClaves));

builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddCookie(IdentityConstants.ApplicationScheme, opciones =>
    {
        opciones.Cookie.Name = Sesion.Cookie;
        opciones.LoginPath = "/ingreso";
        opciones.AccessDeniedPath = "/sin-permiso";
    });
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
    .AddPolicy(Politicas.Lectura, politica => politica.RequireRole(Politicas.QuienesLeen))
    .AddPolicy(Politicas.AltaYModificacion, politica => politica.RequireRole(Politicas.QuienesCargan));
builder.Services.AddCascadingAuthenticationState();

Uri Api() => new(builder.Configuration["Api:BaseUrl"]
    ?? throw new InvalidOperationException("Falta la dirección de la API («Api:BaseUrl»)."));
static SocketsHttpHandler SinCookiesPropias() => new() { UseCookies = false };

builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<ReenvioDeLaSesion>();
builder.Services.AddHttpClient(ApiDeTramos.Nombre, http => http.BaseAddress = Api())
    .ConfigurePrimaryHttpMessageHandler(SinCookiesPropias).AddHttpMessageHandler<ReenvioDeLaSesion>();
builder.Services.AddHttpClient<ClienteDeTramos>(http => http.BaseAddress = Api())
    .ConfigurePrimaryHttpMessageHandler(SinCookiesPropias).AddHttpMessageHandler<ReenvioDeLaSesion>();
builder.Services.AddHttpClient<ClienteDeBacheos>(http => http.BaseAddress = Api())
    .ConfigurePrimaryHttpMessageHandler(SinCookiesPropias).AddHttpMessageHandler<ReenvioDeLaSesion>();
builder.Services.AddHttpClient<ModificacionDeBacheos>(http => http.BaseAddress = Api())
    .ConfigurePrimaryHttpMessageHandler(SinCookiesPropias).AddHttpMessageHandler<ReenvioDeLaSesion>();

// ID-3 · La capa publicada, con la misma sesión que los demás clientes.
builder.Services.AddHttpClient<ClienteDeLaCapa>(http => http.BaseAddress = Api())
    .ConfigurePrimaryHttpMessageHandler(SinCookiesPropias).AddHttpMessageHandler<ReenvioDeLaSesion>();
// ID-3 · El mapa (EJ-N9.7): la única línea que nombra al adaptador. Cambiar de librería es cambiar esta línea: las páginas no cambian.
builder.Services.AddMapa<MapaConCapa>();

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

app.MapStaticAssets().AllowAnonymous();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
app.MapearSesion();

app.Run();
