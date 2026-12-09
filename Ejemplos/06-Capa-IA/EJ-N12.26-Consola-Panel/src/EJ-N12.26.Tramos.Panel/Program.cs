using Consola;
using Tramos.Panel.Datos;
using Tramos.Panel.Api;
using Tramos.Panel.Components;
using Tramos.Proveedores;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// La API, por HTTP y en el mismo equipo (loopback). El panel referencia sólo Contracts: las reglas viven del otro lado.
builder.Services.AddHttpClient<ClienteDeTramos>(http =>
    http.BaseAddress = new Uri(builder.Configuration["Api:BaseUrl"]
        ?? throw new InvalidOperationException("Falta la dirección de la API («Api:BaseUrl»).")));

// La consola conversacional (EJ-N12.26). Sin modelo: las respuestas son las del guion (RespuestasFijas) y la redacción
// con IA está apagada, salvo que la configuración pida la redacción guionada (sin red), para ver «Redactando».
// Con modelo, aquí se registra un Redactor sobre el adaptador del proveedor (EJ-N12.25): la consola no cambia.
var opcionesDeLaConsola = builder.Configuration.GetSection("Consola").Get<OpcionesDeLaConsola>() ?? new();
var redaccion = builder.Configuration["Consola:Redaccion"];
builder.Services.AddSingleton(opcionesDeLaConsola);
builder.Services.AddSingleton(ConsolaDelPanel.Catalogo);
builder.Services.AddSingleton(ConsolaDelPanel.Pantallas);
builder.Services.AddSingleton<IRespondedor>(new RespuestasFijas(RespuestasFijas.GuionDeDemostracion(TimeSpan.FromMinutes(2))));
if (redaccion == "guionada")
    builder.Services.AddSingleton(new Redactor(new ChatGuionado(ChatGuionado.GuionDeDemostracion, TimeSpan.FromMilliseconds(700))));
else if (redaccion == "modelo")
{
    // Con modelo: el cliente de chat sale de la raíz de IA de EJ-N12.25 (IA__Proveedor, IA__Endpoint, IA__Modelo…).
    // La consola y el Redactor no cambian: sólo conocen IChatClient.
    var ia = builder.Configuration.GetSection(OpcionesDeProveedor.Seccion).Get<OpcionesDeProveedor>()
        ?? throw new InvalidOperationException("Con «Consola:Redaccion=modelo», falta la sección «IA» (IA__Proveedor, IA__Endpoint, IA__Modelo).");
    builder.Services.AddSingleton(new Redactor(RaizDeIA.CrearCliente(ia)));
}
else
    opcionesDeLaConsola.MotivoIaApagada ??= "no hay un modelo configurado.";
builder.Services.AddScoped(sp => new ConversacionDeLaConsola(
    sp.GetRequiredService<IRespondedor>(), sp.GetRequiredService<CatalogoDeDestinos>(),
    sp.GetRequiredService<OpcionesDeLaConsola>(), sp.GetService<Redactor>()));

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

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
