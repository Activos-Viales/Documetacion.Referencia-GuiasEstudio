using Npgsql;

namespace Contraste.Base;

/// <summary>
/// Crea el esquema, siembra los datos de partida antes de cada caso y captura la base después.
/// Los datos son los del conjunto de ejemplo del caso de estudio (zona 1, ruta RN9999, tramo RN99990020),
/// más un tramo sin código, como los que llegan desde QGIS. ILUSTRATIVOS.
/// </summary>
public static class Datos
{
    /// <summary>El tramo incompleto: de 12,5 a 20 km de la RN9999, sin código. Id fijo para leer la captura.</summary>
    public static readonly Guid TramoIncompleto = Guid.Parse("00000000-0000-0000-0000-000000000040");
    private static readonly Guid TramoConCodigo = Guid.Parse("00000000-0000-0000-0000-000000000020");

    public static async Task CrearEsquemaAsync(NpgsqlDataSource fuente)
    {
        var sql = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Base", "esquema.sql"));
        await using var orden = fuente.CreateCommand(sql);
        await orden.ExecuteNonQueryAsync();
    }

    public static async Task SembrarAsync(NpgsqlDataSource fuente)
    {
        await using var orden = fuente.CreateCommand($"""
            TRUNCATE "Bacheos", "Tramos", "Rutas", "Zonas";
            INSERT INTO "Zonas" VALUES (1, 'Zona Norte');
            INSERT INTO "Rutas" VALUES ('RN9999', 'Ruta de ejemplo', 1);
            INSERT INTO "Tramos" VALUES ('{TramoConCodigo}', 'RN99990020', 1, 0, 12.5, 'RN9999');
            INSERT INTO "Tramos" VALUES ('{TramoIncompleto}', NULL, 1, 12.5, 20, NULL);
            """);
        await orden.ExecuteNonQueryAsync();
    }

    /// <summary>Lo que quedó en la base: los bacheos y el tramo que se quería completar.</summary>
    public static async Task CapturarAsync(NpgsqlDataSource fuente)
    {
        Console.WriteLine("    Captura de la base:");
        await using (var orden = fuente.CreateCommand(
            """SELECT "ProgresivaKm", "AreaM2", "Estado" FROM "Bacheos" ORDER BY "ProgresivaKm" """))
        await using (var fila = await orden.ExecuteReaderAsync())
        {
            var hay = false;
            while (await fila.ReadAsync())
            {
                hay = true;
                Console.WriteLine($"      Bacheos: ProgresivaKm={fila.GetDecimal(0)}  AreaM2={fila.GetDecimal(1)}  Estado={fila.GetInt32(2)}");
            }
            if (!hay)
                Console.WriteLine("      Bacheos: (ninguna fila)");
        }
        await using (var orden = fuente.CreateCommand(
            $"""SELECT "Codigo", "RutaCodigo" FROM "Tramos" WHERE "Id" = '{TramoIncompleto}' """))
        await using (var fila = await orden.ExecuteReaderAsync())
        {
            await fila.ReadAsync();
            var codigo = fila.IsDBNull(0) ? "NULL" : fila.GetString(0);
            var ruta = fila.IsDBNull(1) ? "NULL" : fila.GetString(1);
            var estado = fila.IsDBNull(0) ? "incompleto" : "completo";
            Console.WriteLine($"      Tramo de 12,5 a 20 km: Codigo={codigo}  RutaCodigo={ruta}  ({estado})");
        }
    }
}
