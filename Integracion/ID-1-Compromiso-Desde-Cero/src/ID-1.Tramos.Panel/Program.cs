using Tramos.Panel.Api;
using Tramos.Panel.Components;

// El Program.cs del panel de EJ-N4.20 con el cliente del bacheo de EJ-N4.11 y el de la modificación (HC-6).

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// La API, por HTTP. El panel referencia sólo Contracts: las reglas viven del otro lado. Los tres clientes usan la
// misma dirección («Api:BaseUrl»), que se lee al crear cada cliente, como en EJ-N4.20; en el sistema, la del servicio
// «api» (compose.yaml).
Uri Api() => new(builder.Configuration["Api:BaseUrl"]
    ?? throw new InvalidOperationException("Falta la dirección de la API («Api:BaseUrl»)."));
builder.Services.AddHttpClient<ClienteDeTramos>(http => http.BaseAddress = Api());         // la porción A (EJ-N4.20)
builder.Services.AddHttpClient<ClienteDeBacheos>(http => http.BaseAddress = Api());        // el alta del bacheo (EJ-N4.11)
builder.Services.AddHttpClient<ModificacionDeBacheos>(http => http.BaseAddress = Api());   // la modificación (HC-6)

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
