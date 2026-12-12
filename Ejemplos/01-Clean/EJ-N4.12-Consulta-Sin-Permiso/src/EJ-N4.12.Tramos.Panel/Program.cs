using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Tramos.Contracts.Cuentas;
using Tramos.Panel.Components;
using Tramos.Panel.Cuentas;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// La sesión es la cookie que emite la API. El panel la lee con el mismo esquema, el mismo nombre de cookie, el mismo
// nombre de aplicación y el mismo directorio de claves (Sesion__DirectorioDeClaves, fuera del repositorio).
var proteccion = builder.Services.AddDataProtection().SetApplicationName(Sesion.Aplicacion);
var directorioDeClaves = builder.Configuration["Sesion:DirectorioDeClaves"];
if (!string.IsNullOrEmpty(directorioDeClaves))
    proteccion.PersistKeysToFileSystem(new DirectoryInfo(directorioDeClaves));

builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddCookie(IdentityConstants.ApplicationScheme, opciones =>
    {
        opciones.Cookie.Name = Sesion.Cookie;
        opciones.LoginPath = "/ingreso";          // sin sesión, el panel manda a la persona a ingresar
        opciones.AccessDeniedPath = "/sin-permiso"; // con sesión y sin el nivel que pide la página: el estado «sin permiso»
    });

// Todo el panel pide sesión, salvo lo que se marca público a propósito: la página de ingreso y las hojas de estilo.
// Las dos políticas son las de la API, con los mismos roles (Contracts): el panel las usa para decidir qué dibuja y
// qué página abre a cada nivel. No protegen los datos: eso lo hace la API, que vuelve a decidir en cada pedido.
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
    .AddPolicy(Politicas.Lectura, politica => politica.RequireRole(Politicas.QuienesLeen))
    .AddPolicy(Politicas.AltaYModificacion, politica => politica.RequireRole(Politicas.QuienesCargan));
builder.Services.AddCascadingAuthenticationState();   // los componentes saben quién ingresó

// La API, por loopback, con la cookie de quien pide. UseCookies = false: el cliente no guarda cookies propias.
// Si las guardara, la cookie de una persona viajaría en los pedidos de otra, porque el manejador se comparte.
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<ReenvioDeLaSesion>();
builder.Services.AddHttpClient(ApiDeTramos.Nombre, cliente =>
        cliente.BaseAddress = new Uri(builder.Configuration["Api:Direccion"]
            ?? throw new InvalidOperationException("Falta la dirección de la API (Api:Direccion).")))
    .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler { UseCookies = false })
    .AddHttpMessageHandler<ReenvioDeLaSesion>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets().AllowAnonymous();   // las hojas y los scripts: la página de ingreso también los usa
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
app.MapearSesion();

app.Run();
