using Tramos.Panel.Components;
using Tramos.Panel.Servicios;

var builder = WebApplication.CreateBuilder(args);

// Primera mitad del modo Interactive Server: los servicios que mantienen el circuito.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Los tramos de la página viven en memoria, sin API ni base (el panel todavía no pide datos).
// Scoped en Blazor Server quiere decir «uno por circuito»: cada pestaña tiene su propia lista.
builder.Services.AddScoped<TramosEnMemoria>();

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
// Segunda mitad: el punto de conexión por donde el navegador abre el circuito.
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
