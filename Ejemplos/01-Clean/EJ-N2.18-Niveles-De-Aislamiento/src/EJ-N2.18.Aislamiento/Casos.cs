using System.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Aislamiento;

/// <summary>
/// Los casos del ejemplo. Cada uno siembra los mismos datos, abre dos sesiones (A y B) y alterna sus pasos en un
/// orden fijo, escrito en el código: no hay hilos ni esperas, así que la corrida se repite igual cada vez.
/// </summary>
public class Casos(string cadena)
{
    const string Codigo = "RN99990020";
    const decimal CupoM2 = 10m;      // el cupo de bacheo del tramo en la jornada (regla ILUSTRATIVA del ejemplo)
    const decimal PedidoM2 = 4m;     // lo que pide registrar cada sesión

    AislamientoDbContext Sesion(string nombre) => new(cadena, nombre);

    /// <summary>
    /// Crea las tablas si la base está vacía (EnsureCreated: el ejemplo no usa migraciones). Si ya existen, no hace
    /// nada: cada caso vacía las tablas y siembra de nuevo.
    /// </summary>
    public async Task CrearEsquemaAsync()
    {
        await using var ctx = Sesion("esquema");
        await ctx.Database.EnsureCreatedAsync();
    }

    /// <summary>Vacía las tablas y siembra un tramo «Regular» con un bacheo de 4 m² ya registrado.</summary>
    async Task<Guid> SembrarAsync()
    {
        await using var ctx = Sesion("siembra");
        await ctx.Bacheos.ExecuteDeleteAsync();
        await ctx.Tramos.ExecuteDeleteAsync();
        var tramo = new Tramo { Id = Guid.NewGuid(), Codigo = Codigo, Estado = "Regular" };
        ctx.Tramos.Add(tramo);
        ctx.Bacheos.Add(new Bacheo { Id = Guid.NewGuid(), TramoId = tramo.Id, AreaM2 = 4m });
        await ctx.SaveChangesAsync();
        Console.WriteLine($"  Datos: el tramo {Codigo} en estado «Regular», con 4 m² de bacheo ya registrados; cupo {CupoM2} m².");
        return tramo.Id;
    }

    /// <summary>El nivel que la base dice tener dentro de la transacción abierta (no el que pidió EF).</summary>
    static async Task<string> NivelEnLaBaseAsync(AislamientoDbContext ctx) =>
        (await ctx.Database
            .SqlQueryRaw<string>("SELECT current_setting('transaction_isolation') AS \"Value\"")
            .ToListAsync())[0];

    // ------------------------------------------------------------------------------------------------------------
    // Lectura: A lee el estado del tramo dos veces; entre las dos lecturas, B lo cambia y confirma.
    // ------------------------------------------------------------------------------------------------------------
    public async Task LecturaAsync(IsolationLevel nivel)
    {
        await SembrarAsync();
        await using var a = Sesion("A");
        await using var b = Sesion("B");

        await using var tx = await a.Database.BeginTransactionAsync(nivel);
        Console.WriteLine($"  A abre su transacción; la base dice: transaction_isolation = {await NivelEnLaBaseAsync(a)}");

        // AsNoTracking: con esta proyección a string no cambia nada, porque una proyección sin entidades no se sigue.
        // Leer el Tramo entero con seguimiento sí devolvería el objeto que el contexto ya sigue, con los valores
        // de la primera lectura, y escondería lo que hace la base.
        var primera = await a.Tramos.AsNoTracking().Where(t => t.Codigo == Codigo).Select(t => t.Estado).SingleAsync();
        Console.WriteLine($"  A lee el estado: {primera}");

        var tramo = await b.Tramos.SingleAsync(t => t.Codigo == Codigo);
        tramo.Estado = "Malo";
        await b.SaveChangesAsync();
        Console.WriteLine("  B cambia el estado a «Malo» con un SaveChangesAsync, sin transacción propia: la base lo confirma al terminar la orden");

        var segunda = await a.Tramos.AsNoTracking().Where(t => t.Codigo == Codigo).Select(t => t.Estado).SingleAsync();
        Console.WriteLine($"  A vuelve a leer, en la misma transacción: {segunda}");
        Console.WriteLine(primera == segunda
            ? "  => A leyó lo mismo las dos veces: no ve lo que B confirmó después de que A empezó"
            : "  => lectura no repetible: la misma consulta, en la misma transacción, dio otro resultado");

        await tx.CommitAsync();
        var despues = await a.Tramos.AsNoTracking().Where(t => t.Codigo == Codigo).Select(t => t.Estado).SingleAsync();
        Console.WriteLine($"  A confirma; una lectura nueva, fuera de la transacción, ve: {despues}");
    }

    // ------------------------------------------------------------------------------------------------------------
    // Cupo: A y B leen cuánto bacheo tiene el tramo, ven que entran 4 m² más, y cada una registra los suyos.
    // Ninguna escribe la fila que lee la otra: no hay bloqueo de filas que las separe.
    // ------------------------------------------------------------------------------------------------------------
    public async Task CupoAsync(IsolationLevel nivel)
    {
        var tramoId = await SembrarAsync();
        var fallo = await IntentoAsync(tramoId, nivel, "B");
        if (fallo is not null)
        {
            Console.WriteLine($"  B atrapa el {fallo} y vuelve a empezar: contexto nuevo, transacción nueva, lectura nueva");
            await using var b2 = Sesion("B, 2.º intento");
            await using var tx = await b2.Database.BeginTransactionAsync(nivel);
            var suma = await b2.Bacheos.Where(x => x.TramoId == tramoId).SumAsync(x => x.AreaM2);
            Console.WriteLine($"  B (2.º intento) lee: {suma} m² registrados; {suma} + {PedidoM2} = {suma + PedidoM2}");
            if (suma + PedidoM2 > CupoM2)
            {
                Console.WriteLine($"  B (2.º intento) no registra: se pasaría del cupo de {CupoM2} m²");
                await tx.RollbackAsync();
            }
            else
            {
                b2.Bacheos.Add(new Bacheo { Id = Guid.NewGuid(), TramoId = tramoId, AreaM2 = PedidoM2 });
                await b2.SaveChangesAsync();
                await tx.CommitAsync();
            }
        }

        await using var control = Sesion("control");
        var total = await control.Bacheos.Where(x => x.TramoId == tramoId).SumAsync(x => x.AreaM2);
        var filas = await control.Bacheos.CountAsync(x => x.TramoId == tramoId);
        Console.WriteLine($"  Quedó en la base: {filas} bacheos, {total} m² (cupo {CupoM2} m²)"
                          + (total > CupoM2 ? " => SE PASÓ DEL CUPO" : " => dentro del cupo"));
    }

    /// <summary>
    /// Los pasos de A y B, en este orden: A lee, B lee, A escribe, B escribe, A confirma, B confirma.
    /// Devuelve la descripción del fallo de serialización de B, o null si B confirmó.
    /// </summary>
    async Task<string?> IntentoAsync(Guid tramoId, IsolationLevel nivel, string nombreB)
    {
        await using var a = Sesion("A");
        await using var b = Sesion(nombreB);
        await using var txA = await a.Database.BeginTransactionAsync(nivel);
        await using var txB = await b.Database.BeginTransactionAsync(nivel);
        Console.WriteLine($"  A y B abren sus transacciones; la base dice: A = {await NivelEnLaBaseAsync(a)}, B = {await NivelEnLaBaseAsync(b)}");

        var sumaA = await a.Bacheos.Where(x => x.TramoId == tramoId).SumAsync(x => x.AreaM2);
        Console.WriteLine($"  A lee: {sumaA} m² registrados; {sumaA} + {PedidoM2} = {sumaA + PedidoM2}: {Entra(sumaA)}");
        var sumaB = await b.Bacheos.Where(x => x.TramoId == tramoId).SumAsync(x => x.AreaM2);
        Console.WriteLine($"  B lee: {sumaB} m² registrados; {sumaB} + {PedidoM2} = {sumaB + PedidoM2}: {Entra(sumaB)}");

        a.Bacheos.Add(new Bacheo { Id = Guid.NewGuid(), TramoId = tramoId, AreaM2 = PedidoM2 });
        await a.SaveChangesAsync();
        Console.WriteLine($"  A registra {PedidoM2} m² (SaveChangesAsync)");

        string? fallo = await PasoAsync("B registra 4 m² (SaveChangesAsync)", async () =>
        {
            b.Bacheos.Add(new Bacheo { Id = Guid.NewGuid(), TramoId = tramoId, AreaM2 = PedidoM2 });
            await b.SaveChangesAsync();
        });

        await txA.CommitAsync();
        Console.WriteLine("  A confirma");

        fallo ??= await PasoAsync("B confirma", () => txB.CommitAsync());
        return fallo;
    }

    static string Entra(decimal suma) => suma + PedidoM2 <= CupoM2 ? $"entra en el cupo de {CupoM2} m²" : "no entra";

    /// <summary>Corre un paso de B; si la base lo rechaza con 40001, lo muestra y devuelve el fallo.</summary>
    static async Task<string?> PasoAsync(string descripcion, Func<Task> paso)
    {
        try
        {
            await paso();
            Console.WriteLine($"  {descripcion}");
            return null;
        }
        catch (Exception ex) when (FalloDeSerializacion(ex) is { } pg)
        {
            Console.WriteLine($"  {descripcion}: FALLA ({ex.GetType().Name})");
            Console.WriteLine($"    SQLSTATE {pg.SqlState}: {pg.MessageText}");
            if (pg.Detail is not null) Console.WriteLine($"    Detalle: {pg.Detail}");
            if (pg.Hint is not null) Console.WriteLine($"    Sugerencia: {pg.Hint}");
            return $"SQLSTATE {pg.SqlState}";
        }
    }

    /// <summary>El PostgresException con SQLSTATE 40001 (serialization_failure), suelto o envuelto por EF.</summary>
    static PostgresException? FalloDeSerializacion(Exception? ex)
    {
        for (; ex is not null; ex = ex.InnerException)
            if (ex is PostgresException { SqlState: PostgresErrorCodes.SerializationFailure } pg)
                return pg;
        return null;
    }
}
