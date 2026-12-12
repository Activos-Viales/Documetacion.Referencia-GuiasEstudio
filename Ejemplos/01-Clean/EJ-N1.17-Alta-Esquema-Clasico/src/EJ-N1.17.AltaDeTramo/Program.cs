using AltaDeTramo.Data;
using AltaDeTramo.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddDbContext<TramosContext>(o => o.UseNpgsql(builder.Configuration.GetConnectionString("Tramos")));
builder.Services.AddScoped<TramoService>();

var app = builder.Build();

app.MapRazorPages();

app.Run();
