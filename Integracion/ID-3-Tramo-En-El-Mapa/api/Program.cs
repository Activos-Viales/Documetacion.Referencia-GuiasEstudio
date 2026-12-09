// EJ-N9.I · La API del tramo en el mapa. Lee la capa publicada (la vista capa_tramos de EJ-N9.5) con la cuenta de
// consulta y la entrega como GeoJSON, escrita por CapaGeoJson (EJ-N9.6). No decide qué se publica: eso lo decide la
// base (sin bajas, con la regla de la provincia). Un tramo sin dibujo no entra en la capa: se avisa en un encabezado.
using NetTopologySuite.Geometries;
using Npgsql;
using Tramos.Capa;

var builder = WebApplication.CreateBuilder(args);
var cadena = builder.Configuration.GetConnectionString("Capa")
    ?? throw new InvalidOperationException("Falta la cadena de conexión «Capa» (variable ConnectionStrings__Capa).");
var fuente = new NpgsqlDataSourceBuilder(cadena);
fuente.UseNetTopologySuite();               // "Geometria" llega como LineString de NetTopologySuite, con SRID 4326
builder.Services.AddSingleton(fuente.Build());

var app = builder.Build();

app.MapGet("/api/capa", async (NpgsqlDataSource db, HttpResponse respuesta, CancellationToken ct) =>
{
    var tramos = new List<TramoPublicado>();
    var sinDibujo = new List<string>();
    await using var orden = db.CreateCommand("""
        SELECT "Id", "Codigo", "Superficie", "Incompleto", "LargoDelDibujoM", "Geometria"
        FROM capa_tramos
        ORDER BY "Codigo" NULLS LAST, "Id"
        """);
    await using var fila = await orden.ExecuteReaderAsync(ct);
    while (await fila.ReadAsync(ct))
    {
        var id = fila.GetGuid(0);
        var codigo = fila.IsDBNull(1) ? null : fila.GetString(1);
        if (fila.IsDBNull(5))
        {
            sinDibujo.Add(codigo ?? id.ToString());
            continue;
        }
        tramos.Add(new TramoPublicado(
            id, codigo,
            fila.IsDBNull(2) ? null : fila.GetString(2),
            fila.GetBoolean(3),
            (double)fila.GetDecimal(4),
            fila.GetFieldValue<LineString>(5)));
    }
    // En la base del caso el bacheo todavía no tiene geometría: la capa sale sólo con tramos.
    respuesta.Headers["X-Tramos-Sin-Dibujo"] = sinDibujo.Count == 0 ? "ninguno" : string.Join(",", sinDibujo);
    return Results.Text(CapaGeoJson.Serializar(tramos, []), CapaGeoJson.TipoDeMedio);
});

app.Run();
