using Tramos.Panel.Components;
using Tramos.Panel.Servicios;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// El panel sólo habla con la API (constitución III): el token de la sesión viaja en cada pedido (R-12).
builder.Services.AddScoped<SesionDelPanel>();
builder.Services.AddHttpClient<ClienteDeTramos>(cliente =>
    cliente.BaseAddress = new Uri(builder.Configuration["Api:UrlBase"]
        ?? throw new InvalidOperationException("Falta la configuración Api:UrlBase con la dirección de la API.")));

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
