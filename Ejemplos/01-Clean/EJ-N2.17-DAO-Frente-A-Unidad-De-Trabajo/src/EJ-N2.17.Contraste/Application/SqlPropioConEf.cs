using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Text.RegularExpressions;
using Contraste.Base;
using Contraste.Domain;
using Contraste.Infrastructure.Ef;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;
using NpgsqlTypes;

namespace Contraste.Application;

/// <summary>
/// SQL propio desde EF Core: el CALL dentro de la transacción del contexto (D-EF y su control D-EF-1), la
/// parametrización (INY), los tres métodos (SqlQuery, FromSql, ExecuteSql), la función mapeada y el INOUT.
/// Cada variante termina en una o más comprobaciones: «Comprobación: bien» o «Comprobación: EN ROJO».
/// </summary>
public class SqlPropioConEf(string cadena, NpgsqlDataSource fuente)
{
    /// <summary>El otro bacheo de D-EF, el que escribe EF antes del CALL.</summary>
    private const decimal KmDelOtroBacheo = 13.0m;
    private const decimal AreaDelOtroBacheo = 0.90m;

    /// <summary>Cuántas comprobaciones quedaron en rojo en la corrida.</summary>
    public static int EnRojo { get; private set; }

    private static void Comprobar(bool bien, string queSeComprueba)
    {
        if (!bien)
            EnRojo++;
        Console.WriteLine($"    Comprobación: {(bien ? "bien" : "EN ROJO")} · {queSeComprueba}");
    }

    /// <summary>D-EF · Un bacheo con Add y SaveChangesAsync, y el CALL, dentro de una transacción del contexto.</summary>
    public Task CallEnUnaTransaccionAsync(Guid tramoId, decimal progresivaKm, decimal areaM2, string codigo) =>
        SaveChangesYCallAsync(tramoId, progresivaKm, areaM2, codigo, conTransaccion: true);

    /// <summary>D-EF-1 · El control: lo mismo sin la transacción. El CALL solo ya es atómico (variante D).</summary>
    public Task CallSinTransaccionAsync(Guid tramoId, decimal progresivaKm, decimal areaM2, string codigo) =>
        SaveChangesYCallAsync(tramoId, progresivaKm, areaM2, codigo, conTransaccion: false);

    private async Task SaveChangesYCallAsync(Guid tramoId, decimal progresivaKm, decimal areaM2, string codigo,
                                             bool conTransaccion)
    {
        await using var contexto = new ContrasteDbContext(cadena);
        IDbContextTransaction? transaccion = null;
        if (conTransaccion)
        {
            Bitacora.Servicio("BeginTransactionAsync");
            transaccion = await contexto.Database.BeginTransactionAsync();
        }
        var tramo = await contexto.Tramos.FindAsync(tramoId) ?? throw new DomainException("El tramo no existe.");
        var otro = Bacheo.Crear(tramo, KmDelOtroBacheo, AreaDelOtroBacheo);
        try
        {
            contexto.Bacheos.Add(otro);
            Bitacora.Servicio($"Add del bacheo del km {KmDelOtroBacheo} y SaveChangesAsync");
            await contexto.SaveChangesAsync();

            // El texto interpolado: cada {…} viaja como parámetro, no como texto del SQL.
            Bitacora.Servicio("ExecuteSqlAsync: CALL registrar_bacheo_y_completar_tramo(…)");
            await contexto.Database.ExecuteSqlAsync(
                $"CALL registrar_bacheo_y_completar_tramo({Guid.NewGuid()}, {tramoId}, {progresivaKm}, {areaM2}, {codigo})");

            if (transaccion is not null)
            {
                Bitacora.Servicio("CommitAsync");
                await transaccion.CommitAsync();
            }
            Bitacora.Servicio($"El tramo seguido por el contexto: Codigo={tramo.Codigo ?? "NULL"} (el CALL no pasa por él)");
            await contexto.Entry(tramo).ReloadAsync();
            Bitacora.Servicio($"Después de ReloadAsync: Codigo={tramo.Codigo ?? "NULL"}");
        }
        catch
        {
            Bitacora.Servicio($"El bacheo del km {KmDelOtroBacheo}, para el contexto: {contexto.Entry(otro).State}");
            contexto.ChangeTracker.Clear();
            Bitacora.Servicio($"Después de ChangeTracker.Clear: {contexto.Entry(otro).State}");
            throw;
        }
        finally
        {
            if (transaccion is not null)
                await transaccion.DisposeAsync();
        }
    }

    /// <summary>Lo que se espera en la base después de D-EF (con transacción) o de D-EF-1 (sin ella).</summary>
    public async Task ComprobarCallAsync(bool conTransaccion, bool codigoLibre)
    {
        await using var contexto = new ContrasteDbContext(cadena, _ => { });
        var bacheos = await contexto.Bacheos.CountAsync();
        var tramo = await contexto.Tramos.AsNoTracking().SingleAsync(t => t.Id == Datos.TramoIncompleto);
        if (codigoLibre)
            Comprobar(bacheos == 2 && tramo.Codigo is not null, "quedan las tres escrituras: dos bacheos y el tramo completo");
        else if (conTransaccion)
            Comprobar(bacheos == 0 && tramo.Codigo is null, "no queda nada: la transacción del contexto alcanzó al CALL");
        else
            Comprobar(bacheos == 1 && tramo.Codigo is null, $"queda el bacheo del km {KmDelOtroBacheo}, a medias: sin transacción común");
    }

    /// <summary>Los datos de las lecturas: dos bacheos en el tramo incompleto. Con SQL parametrizado, por el DAO.</summary>
    public async Task SembrarBacheosAsync()
    {
        foreach (var (km, area) in new[] { (KmDelOtroBacheo, AreaDelOtroBacheo), (15.0m, 1.80m) })
        {
            await using var orden = fuente.CreateCommand(
                """INSERT INTO "Bacheos" VALUES ($1, $2, $3, $4, 1)""");
            orden.Parameters.AddWithValue(Guid.NewGuid());
            orden.Parameters.AddWithValue(Datos.TramoIncompleto);
            orden.Parameters.AddWithValue(km);
            orden.Parameters.AddWithValue(area);
            await orden.ExecuteNonQueryAsync();
        }
    }

    /// <summary>INY · Un valor de afuera, por FromSql interpolado y por FromSqlRaw armado con +.</summary>
    public async Task InyeccionAsync(Guid tramoId)
    {
        var registro = new List<string>();
        await using var contexto = new ContrasteDbContext(cadena, linea => { Bitacora.Ef(linea); registro.Add(linea); });
        const string valor = "x' OR '1'='1";

        Bitacora.Servicio($"FromSql interpolado, con el código {valor}");
        var interpolado = await contexto.Tramos
            .FromSql($"""SELECT * FROM "Tramos" WHERE "Codigo" = {valor}""")
            .AsNoTracking().ToListAsync();
        var enviado = registro.Last(l => l.Contains("Executed DbCommand"));
        Bitacora.Servicio($"Filas: {interpolado.Count}");
        Comprobar(interpolado.Count == 0 && Regex.IsMatch(enviado, @"""Codigo"" = (@p0|\$1)") && !enviado.Contains(valor),
                  "el SQL enviado lleva un parámetro y no el valor; 0 filas");

        Bitacora.Servicio("FromSqlRaw con el texto armado con +, el mismo código (la falla provocada)");
        var armado = await contexto.Tramos
            .FromSqlRaw("""SELECT * FROM "Tramos" WHERE "Codigo" = '""" + valor + "'")
            .AsNoTracking().ToListAsync();
        Bitacora.Servicio($"Filas: {armado.Count} de {await contexto.Tramos.CountAsync()}: el valor entró al SQL como condición");
    }

    /// <summary>Q · SqlQuery con un tipo escalar: la columna se llama Value.</summary>
    public async Task EscalarConSqlQueryAsync(Guid tramoId)
    {
        await using var contexto = new ContrasteDbContext(cadena);
        Bitacora.Servicio("SqlQuery<decimal>: SELECT area_bacheada_m2(…) AS \"Value\"");
        var area = await contexto.Database
            .SqlQuery<decimal>($"""SELECT area_bacheada_m2({tramoId}) AS "Value" """)
            .SingleAsync();
        var conLinq = await SumaConLinqAsync(contexto, tramoId);
        Bitacora.Servicio($"Área bacheada: {area} m²; la suma con LINQ: {conLinq} m²");
        Comprobar(area == conLinq, "la función y LINQ dan la misma área");
    }

    /// <summary>F-1 · La función tabular sobre la entidad sin clave, con un Where que EF compone encima.</summary>
    public async Task TabularConFromSqlAsync(Guid tramoId)
    {
        var registro = new List<string>();
        await using var contexto = new ContrasteDbContext(cadena, linea => { Bitacora.Ef(linea); registro.Add(linea); });
        Bitacora.Servicio("FromSql: SELECT * FROM bacheos_de_tramo(…), y encima Where(AreaM2 > 1)");
        var filas = await contexto.BacheosDeTramo
            .FromSql($"SELECT * FROM bacheos_de_tramo({tramoId})")
            .Where(b => b.AreaM2 > 1m)
            .OrderBy(b => b.ProgresivaKm)
            .ToListAsync();
        var enviado = registro.Last(l => l.Contains("Executed DbCommand"));
        foreach (var b in filas)
            Bitacora.Servicio($"Fila: ProgresivaKm={b.ProgresivaKm}  AreaM2={b.AreaM2}  Estado={b.Estado}");
        Bitacora.Servicio($"Entradas que sigue el contexto: {contexto.ChangeTracker.Entries().Count()}");
        var conLinq = await contexto.Bacheos.CountAsync(b => b.TramoId == tramoId && b.AreaM2 > 1m);
        Comprobar(filas.Count == conLinq && enviado.Contains("bacheos_de_tramo(") && enviado.Contains("WHERE"),
                  "el Where va en el SQL, sobre la función, y da las filas de LINQ");
    }

    /// <summary>F-2 · La función escalar mapeada con HasDbFunction, dentro de un Select.</summary>
    public async Task EscalarConHasDbFunctionAsync(Guid tramoId)
    {
        var registro = new List<string>();
        await using var contexto = new ContrasteDbContext(cadena, linea => { Bitacora.Ef(linea); registro.Add(linea); });
        Bitacora.Servicio("Select con ContrasteDbContext.AreaBacheadaM2(t.Id)");
        var fila = await contexto.Tramos
            .Where(t => t.Id == tramoId)
            .Select(t => new { t.ProgresivaOrigenKm, Area = ContrasteDbContext.AreaBacheadaM2(t.Id) })
            .SingleAsync();
        var enviado = registro.Last(l => l.Contains("Executed DbCommand"));
        var conLinq = await SumaConLinqAsync(contexto, tramoId);
        Bitacora.Servicio($"Tramo desde el km {fila.ProgresivaOrigenKm}: {fila.Area} m²; la suma con LINQ: {conLinq} m²");
        Comprobar(fila.Area == conLinq && enviado.Contains("area_bacheada_m2("),
                  "el SQL llama a la función y da la suma de LINQ");
    }

    /// <summary>
    /// P-OUT · El parámetro INOUT, en orden fijo: (1) la fila que devuelve el CALL, con SqlQuery; (2) si no corre,
    /// un NpgsqlParameter InputOutput en ExecuteSqlRaw; (3) si ninguna corre, queda SIN VERIFICAR.
    /// </summary>
    public async Task ParametroInOutAsync(Guid tramoId)
    {
        await using var contexto = new ContrasteDbContext(cadena);
        int? cantidad = null;
        try
        {
            Bitacora.Servicio("(1) SqlQuery<CantidadDeBacheos>: CALL contar_bacheos_de_tramo(…, NULL), y ToListAsync sin componer");
            var filas = await contexto.Database
                .SqlQuery<CantidadDeBacheos>($"CALL contar_bacheos_de_tramo({tramoId}, NULL)")
                .ToListAsync();
            cantidad = filas.Single().Cantidad;
            Bitacora.Servicio($"(1) corre: el CALL devolvió una fila, cantidad={cantidad}");
        }
        catch (Exception e1)
        {
            Bitacora.Servicio($"(1) no corre: {e1.GetType().Name}: {e1.Message}");
            try
            {
                var salida = new NpgsqlParameter("cantidad", NpgsqlDbType.Integer)
                    { Direction = ParameterDirection.InputOutput, Value = DBNull.Value };
                Bitacora.Servicio("(2) ExecuteSqlRaw con un NpgsqlParameter InputOutput");
                await contexto.Database.ExecuteSqlRawAsync(
                    "CALL contar_bacheos_de_tramo(@tramo, @cantidad)", new NpgsqlParameter("tramo", tramoId), salida);
                cantidad = salida.Value as int?;
                Bitacora.Servicio($"(2) corre: cantidad={cantidad?.ToString() ?? "NULL"}");
            }
            catch (Exception e2)
            {
                Bitacora.Servicio($"(2) no corre: {e2.GetType().Name}: {e2.Message}. (3) SIN VERIFICAR.");
            }
        }
        var conLinq = await contexto.Bacheos.CountAsync(b => b.TramoId == tramoId);
        Comprobar(cantidad == conLinq, $"el INOUT trae la cantidad de LINQ ({conLinq})");
    }

    private static Task<decimal> SumaConLinqAsync(ContrasteDbContext contexto, Guid tramoId) =>
        contexto.Bacheos.Where(b => b.TramoId == tramoId).SumAsync(b => b.AreaM2);

    /// <summary>La fila del CALL: una columna por parámetro de salida, con su nombre.</summary>
    public class CantidadDeBacheos
    {
        [Column("cantidad")]
        public int Cantidad { get; set; }
    }
}
