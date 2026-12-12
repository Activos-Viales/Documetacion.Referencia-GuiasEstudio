// EJ-N1.22: el arranque correcto. Las tres fallas del ejemplo se provocan cambiando una sola línea
// de este archivo (ver README.md): las marcan los comentarios «Falla 1», «Falla 2» y «Falla 3».
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);

// Primera mitad: registrar.
string[] rutas = builder.Configuration.GetSection("Rutas:Conocidas").Get<string[]>() ?? [];
builder.Services.AddSingleton(new RutasConocidas(rutas));
builder.Services.AddSingleton<TramosEnMemoria>();          // Falla 1: sin esta línea
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<UsuarioActual>();               // una por pedido: quién lo hizo
builder.Services.AddScoped<AltaDeTramo>();                 // Falla 2: AddSingleton en vez de AddScoped
builder.Services.AddScoped<ConsultaDeTramos>();

builder.Services.AddAuthentication(EncabezadoDeUsuario.Esquema)
    .AddScheme<AuthenticationSchemeOptions, EncabezadoDeUsuario>(EncabezadoDeUsuario.Esquema, null);
builder.Services.AddAuthorization();

var app = builder.Build();

// Segunda mitad: el pipeline. El orden importa: primero quién sos, después qué podés.
app.UseAuthentication();                                   // Falla 3: estas dos líneas,
app.UseAuthorization();                                    //          en el orden inverso

app.MapPost("/tramos", (AltaDeTramoRequest pedido, AltaDeTramo alta) => alta.Ejecutar(pedido) switch
{
    { Tramo: { } tramo } => Results.Created($"/tramos/{tramo.Codigo}", tramo),
    var rechazo => Results.UnprocessableEntity(new { error = rechazo.Error }),
}).RequireAuthorization();

app.MapGet("/tramos", (ConsultaDeTramos consulta) => consulta.Todos());

app.Run();
