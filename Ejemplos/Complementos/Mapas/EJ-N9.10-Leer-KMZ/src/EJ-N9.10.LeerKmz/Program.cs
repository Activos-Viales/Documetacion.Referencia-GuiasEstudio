// EJ-N9.10 · Prueba exploratoria: leer un KMZ y cargar su línea en un tramo de prueba que no tiene geometría.
// Uso: dotnet run --project src/EJ-N9.10.LeerKmz -- <archivo.kmz> <código del tramo>
// La conexión sale de la variable ConnectionStrings__Tramos (nunca de un archivo del repo).
using LeerKmz;
using Npgsql;

if (args.Length != 2)
{
    Console.Error.WriteLine("uso: LeerKmz <archivo.kmz> <código del tramo>");
    return 1;
}
var (ruta, codigo) = (args[0], args[1]);
var conexion = Environment.GetEnvironmentVariable("ConnectionStrings__Tramos")
    ?? throw new InvalidOperationException("falta la variable ConnectionStrings__Tramos");

IReadOnlyList<LineaLeida> lineas;
await using (var archivo = File.OpenRead(ruta))
    lineas = LectorKmz.LeerLineas(archivo);

Console.WriteLine($"1. lectura: {Path.GetFileName(ruta)} trae {lineas.Count} línea(s)");
foreach (var l in lineas)
    Console.WriteLine($"   «{l.Nombre}»: {l.Linea.NumPoints} puntos, SRID {l.Linea.SRID}, traía altura: {l.TraiaAltura}, " +
                      $"largo en grados (NetTopologySuite): {l.Linea.Length:0.000000}");

var elegida = lineas.FirstOrDefault(l => l.Nombre == codigo);
if (elegida is null)
{
    Console.WriteLine($"2. asociación: ninguna línea se llama «{codigo}»");
    return 2;
}
Console.WriteLine($"2. asociación: la línea «{elegida.Nombre}» va al tramo {codigo}");

await using var datos = NpgsqlDataSource.Create(conexion);
try
{
    var resultado = await new ImportadorDeGeometria(datos).ImportarAsync(codigo, elegida.Linea);
    Console.WriteLine($"3. carga: {resultado}");

    await using var ver = datos.CreateCommand(
        "SELECT current_user, codigo, ST_AsText(geometria), round(ST_Length(geometria::geography)::numeric, 1), " +
        "modificado_por, to_char(modificado_el AT TIME ZONE 'UTC', 'YYYY-MM-DD HH24:MI:SS') FROM tramo WHERE codigo = @codigo");
    ver.Parameters.AddWithValue("codigo", codigo);
    await using var fila = await ver.ExecuteReaderAsync();
    if (await fila.ReadAsync())
        Console.WriteLine($"4. en la base (cuenta {fila.GetString(0)}): {fila.GetString(1)} · {fila.GetValue(2)} · " +
                          $"{fila.GetValue(3)} m · autor {fila.GetString(4)} · {fila.GetString(5)} UTC");
    return resultado == ResultadoDeImportacion.Cargada ? 0 : 3;
}
catch (PostgresException e)
{
    Console.WriteLine($"3. carga: rechazada por la base, {e.SqlState}: {e.MessageText}");
    return 4;
}
