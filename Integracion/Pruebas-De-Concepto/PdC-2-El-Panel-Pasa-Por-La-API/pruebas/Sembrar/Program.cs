using Npgsql;

// Sembrar: corre un archivo .sql contra la base que nombra ConnectionStrings__Tramos. Lo usa probar.sh porque el
// contenedor del SDK no trae psql. La cadena sale de la variable de entorno, no de un argumento: así la clave no
// aparece en la orden.
if (args.Length != 1)
{
    Console.Error.WriteLine("Uso: dotnet Sembrar.dll <archivo.sql>   (la base: ConnectionStrings__Tramos)");
    return 2;
}

var cadena = Environment.GetEnvironmentVariable("ConnectionStrings__Tramos")
    ?? throw new InvalidOperationException("Falta la variable de entorno ConnectionStrings__Tramos.");

await using var conexion = new NpgsqlConnection(cadena);
await conexion.OpenAsync();
await using var orden = new NpgsqlCommand(await File.ReadAllTextAsync(args[0]), conexion);
var filas = await orden.ExecuteNonQueryAsync();
Console.WriteLine($"{Path.GetFileName(args[0])}: {filas} filas insertadas");
return 0;
