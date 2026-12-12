using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Anexo.Mapeos;

/// <summary>Lo que repiten las filas: imprimir el SQL de una consulta, guardar esperando un rechazo y leer la base directo.</summary>
public static class Ayuda
{
    /// <summary>El SQL que EF arma para una consulta, sin ejecutarla (ToQueryString).</summary>
    public static void Consulta<T>(string titulo, IQueryable<T> consulta)
    {
        Console.WriteLine($"   SQL de {titulo}:");
        foreach (var linea in consulta.ToQueryString().Split('\n'))
            Console.WriteLine($"     {linea.TrimEnd()}");
    }

    /// <summary>Guarda e imprime qué pasó: si lo guardó, o qué rechazó la base y con qué restricción.</summary>
    public static async Task GuardarAsync(DbContext db)
    {
        try
        {
            var filas = await db.SaveChangesAsync();
            Console.WriteLine($"   guardado: {filas} filas");
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException pg)
        {
            Console.WriteLine($"   rechazado por la base: {ex.GetType().Name} → {pg.GetType().Name} {pg.SqlState}"
                + (pg.ConstraintName is null ? "" : $", restricción {pg.ConstraintName}"));
            Console.WriteLine($"   {pg.MessageText}");
        }
    }

    /// <summary>Un valor leído con SQL directo, sin EF: lo que ve cualquiera que abra la tabla.</summary>
    public static async Task<string> EscalarAsync(DbContext db, string sql)
    {
        var conexion = db.Database.GetDbConnection();
        await db.Database.OpenConnectionAsync();
        try
        {
            await using var comando = conexion.CreateCommand();
            comando.CommandText = sql;
            return (await comando.ExecuteScalarAsync())?.ToString() ?? "NULL";
        }
        finally
        {
            await db.Database.CloseConnectionAsync();
        }
    }

    /// <summary>Filas de una consulta SQL directa, con parámetros por nombre.</summary>
    public static async Task<List<string[]>> FilasAsync(DbConnection conexion, string sql, params (string Nombre, object Valor)[] parametros)
    {
        await using var comando = conexion.CreateCommand();
        comando.CommandText = sql;
        foreach (var (nombre, valor) in parametros)
        {
            var p = comando.CreateParameter();
            p.ParameterName = nombre;
            p.Value = valor;
            comando.Parameters.Add(p);
        }
        var resultado = new List<string[]>();
        await using var lector = await comando.ExecuteReaderAsync();
        while (await lector.ReadAsync())
        {
            var fila = new string[lector.FieldCount];
            for (var i = 0; i < lector.FieldCount; i++)
                fila[i] = lector.IsDBNull(i) ? "NULL" : lector.GetValue(i).ToString() ?? "";
            resultado.Add(fila);
        }
        return resultado;
    }
}
