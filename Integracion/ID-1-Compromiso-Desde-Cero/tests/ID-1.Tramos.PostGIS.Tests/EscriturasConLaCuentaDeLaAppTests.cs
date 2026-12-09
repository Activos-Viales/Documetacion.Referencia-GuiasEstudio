using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tramos.Application;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;
using Tramos.Infrastructure.Persistence.Repositories;
using Tramos.Infrastructure.Persistence.Trazabilidad;

namespace Tramos.PostGIS.Tests;

/// <summary>
/// Lo que sólo la base sabe de la fecha y del autor (HC-8), en las cuatro escrituras del compromiso, contra PostGIS real
/// y con la cuenta de la aplicación. Escriben como la API (el contexto de EF Core con el interceptor del autor) y leen
/// la fila con SQL. Cada prueba usa su propio tramo de la ruta RH0001 (ILUSTRATIVO).
/// </summary>
[Category("CuentaDeLaApp")]
public class EscriturasConLaCuentaDeLaAppTests
{
    public const string Variable = "ConnectionStrings__TramosCuentaDeLaApp";
    private string _conexion = "";

    [OneTimeSetUp]
    public void Conexion()
    {
        _conexion = Environment.GetEnvironmentVariable(Variable) ?? "";
        if (_conexion == "")
            Assert.Ignore($"Sin base: falta la variable {Variable}.");
    }

    private sealed class AutorFijo(string nombre) : IAutorActual
    {
        public string NombreDeCuenta { get; } = nombre;
    }

    private TramosDbContext Contexto(string autor) =>
        new(new DbContextOptionsBuilder<TramosDbContext>()
            .UseNpgsql(_conexion)
            .AddInterceptors(new AutorInterceptor(new AutorFijo(autor)))
            .Options);

    private async Task<NpgsqlConnection> AbrirAsync()
    {
        var c = new NpgsqlConnection(_conexion);
        await c.OpenAsync();
        return c;
    }

    private async Task<T> EscalarAsync<T>(string sql, params (string, object)[] parametros)
    {
        await using var c = await AbrirAsync();
        await using var cmd = new NpgsqlCommand(sql, c);
        foreach (var (n, v) in parametros)
            cmd.Parameters.AddWithValue(n, v);
        return (T)(await cmd.ExecuteScalarAsync())!;
    }

    private async Task<(string AutorDelAlta, DateTimeOffset FechaDeAlta, string AutorDeLaModificacion, DateTimeOffset FechaDeModificacion)>
        FilaAsync(string tabla, Guid id)
    {
        await using var c = await AbrirAsync();
        await using var cmd = new NpgsqlCommand(
            $"""SELECT "AutorDelAlta", "FechaDeAlta", "AutorDeLaModificacion", "FechaDeModificacion" FROM "{tabla}" WHERE "Id" = @id""", c);
        cmd.Parameters.AddWithValue("id", id);
        await using var f = await cmd.ExecuteReaderAsync();
        Assert.That(await f.ReadAsync(), Is.True, $"no hay fila {id} en {tabla}");
        var fila = (f.GetString(0), f.GetFieldValue<DateTimeOffset>(1), f.GetString(2), f.GetFieldValue<DateTimeOffset>(3));
        TestContext.Out.WriteLine($"{tabla} {id}: alta {fila.Item1} {fila.Item2:O}; modificación {fila.Item3} {fila.Item4:O}");
        return fila;
    }

    private async Task<Guid> TramoAsync(string autor, string codigo, decimal origen, decimal destino)
    {
        await using var db = Contexto(autor);
        var tramo = Tramo.Crear(CodigoDeTramo.Crear(codigo), Superficie.Pavimentada, origen, destino);
        await new TramoRepository(db).AddAsync(tramo);   // completa la ruta del tramo desde su código
        await db.SaveChangesAsync();
        return tramo.Id;
    }

    [Test]
    public async Task La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion()
    {
        var cuenta = await EscalarAsync<string>("SELECT current_user");
        var superusuario = await EscalarAsync<bool>("SELECT rolsuper FROM pg_roles WHERE rolname = current_user");
        var enElRol = await EscalarAsync<bool>("SELECT pg_has_role(current_user, 'tramos_aplicacion', 'MEMBER')");
        TestContext.Out.WriteLine($"cuenta {cuenta}; superusuario {superusuario}; en tramos_aplicacion {enElRol}");
        Assert.Multiple(() =>
        {
            Assert.That(cuenta, Is.EqualTo("tramos_app"));
            Assert.That(superusuario, Is.False);
            Assert.That(enElRol, Is.True);
        });
    }

    [Test]
    public async Task El_alta_y_la_modificacion_del_tramo_guardan_el_autor_de_cada_una_y_la_fecha_de_la_base()
    {
        var id = await TramoAsync("ana.carga", "RH00010010", 0m, 5m);
        var alta = await FilaAsync("Tramos", id);

        await using (var db = Contexto("beto.carga"))
        {
            var tramo = await db.Tramos.SingleAsync(t => t.Id == id);
            tramo.Modificar(Superficie.NoPavimentada, 0m, 5m);
            await db.SaveChangesAsync();
        }
        var mod = await FilaAsync("Tramos", id);

        Assert.Multiple(() =>
        {
            Assert.That(alta.AutorDelAlta, Is.EqualTo("ana.carga"));
            Assert.That(mod.AutorDelAlta, Is.EqualTo("ana.carga"), "la modificación no reescribe el autor del alta");
            Assert.That(mod.FechaDeAlta, Is.EqualTo(alta.FechaDeAlta), "ni su fecha");
            Assert.That(mod.AutorDeLaModificacion, Is.EqualTo("beto.carga"));
            Assert.That(mod.FechaDeModificacion, Is.GreaterThan(alta.FechaDeModificacion));
        });
    }

    [Test]
    public async Task El_alta_y_la_modificacion_del_bacheo_guardan_el_autor_de_cada_una_y_la_fecha_de_la_base()
    {
        var tramoId = await TramoAsync("ana.carga", "RH00010020", 5m, 10m);
        Guid id;
        await using (var db = Contexto("ana.carga"))
        {
            var bacheo = Bacheo.Crear(await db.Tramos.SingleAsync(t => t.Id == tramoId), 7.5m, 1.20m);
            db.Bacheos.Add(bacheo);
            await db.SaveChangesAsync();
            id = bacheo.Id;
        }
        var alta = await FilaAsync("Bacheos", id);

        await using (var db = Contexto("beto.carga"))
        {
            (await db.Bacheos.SingleAsync(b => b.Id == id)).CorregirArea(2.40m);
            await db.SaveChangesAsync();
        }
        var mod = await FilaAsync("Bacheos", id);

        Assert.Multiple(() =>
        {
            Assert.That(alta.AutorDelAlta, Is.EqualTo("ana.carga"));
            Assert.That(alta.AutorDeLaModificacion, Is.EqualTo("ana.carga"));
            Assert.That(mod.AutorDelAlta, Is.EqualTo("ana.carga"), "la modificación no reescribe el autor del alta");
            Assert.That(mod.FechaDeAlta, Is.EqualTo(alta.FechaDeAlta));
            Assert.That(mod.AutorDeLaModificacion, Is.EqualTo("beto.carga"));
            Assert.That(mod.FechaDeModificacion, Is.GreaterThan(alta.FechaDeModificacion));
        });
    }

    [Test]
    public async Task La_fecha_que_manda_quien_escribe_no_cuenta_en_el_bacheo_la_pone_la_base()
    {
        var tramoId = await TramoAsync("ana.carga", "RH00010030", 10m, 15m);
        var id = Guid.NewGuid();
        await using (var c = await AbrirAsync())
        await using (var cmd = new NpgsqlCommand("""
            INSERT INTO "Bacheos" ("Id", "TramoId", "ProgresivaKm", "AreaM2", "Estado", "AutorDelAlta", "AutorDeLaModificacion",
                                   "FechaDeAlta", "FechaDeModificacion")
            VALUES (@id, @tramo, 12, 0.5, 1, 'ana.carga', 'ana.carga', '2000-01-01T00:00:00Z', '2000-01-01T00:00:00Z')
            """, c))
        {
            cmd.Parameters.AddWithValue("id", id);
            cmd.Parameters.AddWithValue("tramo", tramoId);
            await cmd.ExecuteNonQueryAsync();
        }
        var fila = await FilaAsync("Bacheos", id);
        Assert.That(fila.FechaDeAlta.Year, Is.GreaterThan(2000));
        Assert.That(fila.FechaDeModificacion.Year, Is.GreaterThan(2000));
    }

    [Test]
    public async Task Sin_autor_no_se_escribe_un_bacheo()
    {
        // Sin interceptor (sin identidad), el bacheo llega sin autor, y la base lo rechaza: la columna es obligatoria y
        // el disparador confía en la cuenta de la aplicación (23502, not_null_violation).
        var tramoId = await TramoAsync("ana.carga", "RH00010040", 15m, 20m);
        await using var db = new TramosDbContext(new DbContextOptionsBuilder<TramosDbContext>().UseNpgsql(_conexion).Options);
        db.Bacheos.Add(Bacheo.Crear(await db.Tramos.SingleAsync(t => t.Id == tramoId), 17m, 0.8m));
        var error = Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        TestContext.Out.WriteLine(error!.InnerException?.Message);
        Assert.That((error.InnerException as PostgresException)?.SqlState, Is.EqualTo("23502"));
    }

    [TestCase("""DELETE FROM "Bacheos" """, TestName = "No_borra_bacheos")]
    [TestCase("""DELETE FROM "Tramos" WHERE "Codigo" = 'RH00010010'""", TestName = "No_borra_tramos")]
    [TestCase("""ALTER TABLE "Bacheos" DISABLE TRIGGER "TR_Bacheos_Trazabilidad" """, TestName = "No_apaga_el_disparador_del_bacheo")]
    public async Task La_cuenta_de_la_app_no_puede(string orden)
    {
        await using var c = await AbrirAsync();
        await using var tx = await c.BeginTransactionAsync();
        await using var cmd = new NpgsqlCommand(orden, c, tx);
        var error = Assert.ThrowsAsync<PostgresException>(() => cmd.ExecuteNonQueryAsync());
        TestContext.Out.WriteLine($"{orden.Trim()} → {error!.SqlState} {error.MessageText}");
        Assert.That(error.SqlState, Is.EqualTo("42501"));
        await tx.RollbackAsync();
    }
}
