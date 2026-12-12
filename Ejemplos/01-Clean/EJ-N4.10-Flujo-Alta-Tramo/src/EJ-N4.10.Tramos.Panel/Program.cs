using Tramos.Panel.Alta;
using Tramos.Panel.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// El panel le habla a la API de tramos por HTTP, sólo con el contrato (Panel → Contracts). La dirección sale de la
// configuración, «Api:Tramos» (en appsettings.json, la de la API en esta máquina; se cambia con la variable de
// entorno Api__Tramos). Diez segundos sin respuesta cuentan como «el servicio no responde».
builder.Services.AddHttpClient<ClienteDeTramos>(cliente =>
{
    cliente.BaseAddress = new Uri(builder.Configuration["Api:Tramos"]
        ?? throw new InvalidOperationException("Falta la dirección de la API de tramos (Api:Tramos)."));
    cliente.Timeout = TimeSpan.FromSeconds(10);
});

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
