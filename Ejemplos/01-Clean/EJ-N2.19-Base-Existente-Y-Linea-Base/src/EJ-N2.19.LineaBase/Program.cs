using LineaBase.Datos;
using Microsoft.EntityFrameworkCore;
using Npgsql;

// La cadena de conexión sale del entorno, nunca del código (el scaffold corrió con --no-onconfiguring).
var cadena = Environment.GetEnvironmentVariable("ConnectionStrings__Tramos")
    ?? throw new InvalidOperationException("Falta la variable de entorno ConnectionStrings__Tramos.");

// «sql <archivo>»: manda un archivo .sql entero a la base. Hace las veces de psql, que la imagen del SDK no trae.
if (args is ["sql", var archivo])
{
    await using var conexion = new NpgsqlConnection(cadena);
    await conexion.OpenAsync();
    await using var orden = new NpgsqlCommand(await File.ReadAllTextAsync(archivo), conexion);
    await orden.ExecuteNonQueryAsync();
    Console.WriteLine($"Aplicado: {Path.GetFileName(archivo)}");
    return;
}

// Sin argumentos: los tramos, con el contexto que escribió el scaffold.
var opciones = new DbContextOptionsBuilder<TramosContext>().UseNpgsql(cadena).Options;
await using var db = new TramosContext(opciones);
foreach (var tramo in await db.Tramos.AsNoTracking().OrderBy(t => t.Codigo).ToListAsync())
    Console.WriteLine(tramo.Etiqueta);
