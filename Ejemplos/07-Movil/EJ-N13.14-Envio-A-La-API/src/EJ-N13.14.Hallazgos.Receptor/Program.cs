using System.Text.Json;
using System.Text.RegularExpressions;
using Hallazgos.Receptor.Envios;
using Hallazgos.Receptor.Fotos;
using Hallazgos.Receptor.Identidad;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

// El receptor de la app: las rutas que la app de UICascaron llama cuando tiene red
// (POST acciones/{accion}, POST respuestas, PUT respuestas/{clave}/fotos/{id} y GET referencias/{conjunto}), con el autor tomado del token
// y la clave de idempotencia de cada envío.
var builder = WebApplication.CreateBuilder(args);

// 1. Quién manda el pedido: el token Bearer. El emisor, la audiencia y la clave que lo firma salen de la
//    configuración, sección Authentication:Schemes:Bearer (en desarrollo, los que deja «dotnet user-jwts»).
//    MapInboundClaims = false: el claim «sub» llega como «sub», sin traducirse a un nombre largo de .NET.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opciones => opciones.MapInboundClaims = false);
builder.Services.AddAuthorization();

// 2. Dónde queda cada envío: una base SQLite con un índice único sobre la clave (EnviosDbContext).
builder.Services.AddDbContext<EnviosDbContext>((servicios, opciones) =>
    opciones.UseSqlite(servicios.GetRequiredService<IConfiguration>().GetConnectionString("Envios")));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<RegistroDeEnvios>();
builder.Services.AddSingleton<FotosRecibidas>();

var app = builder.Build();

// La base se crea al arrancar, sin migraciones: el ejemplo enseña la clave, no el esquema (las migraciones son de la guía 1).
using (var alcance = app.Services.CreateScope())
    alcance.ServiceProvider.GetRequiredService<EnviosDbContext>().Database.EnsureCreated();

app.UseAuthentication();
app.UseAuthorization();

// Libre: para saber si el servidor responde (la app distingue «hay red» de «hay servidor»).
app.MapGet("/salud", () => Results.Ok(new { estado = "ok" }));

// Todo lo demás pide un token válido: sin token, 401.
var receptor = app.MapGroup("").RequireAuthorization();

// Una acción de la app (en el teléfono, una fila «accion:hallazgos.alta» del outbox).
receptor.MapPost("/acciones/{accion}", async (string accion, EnvioDeAccion envio, HttpContext http,
        RegistroDeEnvios registro, CancellationToken ct) =>
    envio.Accion != accion
        ? Problema(400, "la acción del cuerpo no coincide con la ruta")
        : await Registrar(http, registro, $"acciones/{accion}", envio.ClaveIdempotencia, envio, ct));

// La respuesta a un formulario del framework (fila «respuestas.crear»).
receptor.MapPost("/respuestas", (EnvioDeRespuesta envio, HttpContext http, RegistroDeEnvios registro,
        CancellationToken ct) =>
    Registrar(http, registro, "respuestas", envio.ClaveIdempotencia, envio, ct));

// La foto de una respuesta, aparte del cuerpo y después de él (Fotos/RecepcionDeFotos.cs): 415, 413 y 422.
RecepcionDeFotos.Mapear(receptor);

// Un conjunto de datos de referencia: { version, datos }, desde referencias/{conjunto}.json.
receptor.MapGet("/referencias/{conjunto}", (string conjunto, IWebHostEnvironment entorno) =>
{
    if (!Regex.IsMatch(conjunto, "^[a-z0-9][a-z0-9._-]{0,63}$"))
        return Problema(400, "id de conjunto inválido");
    var archivo = Path.Combine(entorno.ContentRootPath, "referencias", conjunto + ".json");
    return File.Exists(archivo)
        ? Results.Text(File.ReadAllText(archivo), "application/json")
        : Problema(404, $"no hay conjunto «{conjunto}»");
});

// Lo que llegó de quien pregunta, y nada de otro: para ver cuántos registros dejó un envío doble.
receptor.MapGet("/envios", async (HttpContext http, EnviosDbContext db, CancellationToken ct) =>
{
    var autor = AutorDelToken.De(http.User);
    var envios = await db.Envios.AsNoTracking()
        .Where(e => e.Autor == autor)
        .OrderBy(e => e.Id)
        .ToListAsync(ct);
    return Results.Ok(envios.Select(e => Recibo.De(e, "guardado")));
});

app.Run();

// Lo común de las dos rutas que escriben: la clave, el autor y lo que dice el registro.
static async Task<IResult> Registrar<T>(HttpContext http, RegistroDeEnvios registro, string ruta,
    string? clave, T envio, CancellationToken ct)
{
    if (string.IsNullOrWhiteSpace(clave))
        return Problema(400, "falta claveIdempotencia");
    var encabezado = http.Request.Headers["Idempotency-Key"].ToString();
    if (encabezado.Length > 0 && encabezado != clave)
        return Problema(400, "Idempotency-Key no coincide con claveIdempotencia");

    var autor = AutorDelToken.De(http.User);                          // del token, nunca del cuerpo
    var cuerpo = JsonSerializer.Serialize(envio, JsonSerializerOptions.Web);
    var (resultado, guardado) = await registro.RegistrarAsync(clave, ruta, autor, cuerpo, ct);

    return resultado switch
    {
        ResultadoDelRegistro.Nuevo => Results.Json(Recibo.De(guardado, "nuevo"), statusCode: 201),
        ResultadoDelRegistro.Repetido => Results.Json(Recibo.De(guardado, "repetido"), statusCode: 200),
        ResultadoDelRegistro.DeOtraIdentidad => Problema(403, "la clave pertenece a otra identidad"),
        _ => Problema(409, "la clave ya se usó con otro envío")
    };
}

static IResult Problema(int status, string detalle) => Results.Problem(detail: detalle, statusCode: status);

// Para que las pruebas levanten este programa con WebApplicationFactory<Program>.
public partial class Program;
