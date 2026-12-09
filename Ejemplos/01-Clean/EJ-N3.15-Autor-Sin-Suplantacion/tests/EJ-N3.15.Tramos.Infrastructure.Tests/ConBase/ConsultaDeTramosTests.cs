using Microsoft.EntityFrameworkCore;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;
using Tramos.Infrastructure.Persistence.Consultas;
using Tramos.Infrastructure.Persistence.Repositories;
using Tramos.Infrastructure.Persistence.Trazabilidad;

namespace Tramos.Infrastructure.Tests.ConBase;

/// <summary>
/// Las dos formas de leer un tramo para la API, con el SQL que manda cada una: la consulta por Id carga la entidad
/// (y después Application la copia a mano en el modelo de lectura); la lista de una ruta proyecta en la consulta y
/// ninguna entidad llega a existir.
///
/// Piden una base: llevan la categoría «Base» y leen la conexión de la variable ConnectionStrings__TramosPruebas.
/// Sin la variable, quedan ignoradas, no fallan.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class ConsultaDeTramosTests
{
    private string _conexion = "";
    private readonly RegistroDeSql _sql = new();
    private Guid _idDelPrimero;

    [OneTimeSetUp]
    public void LeerLaConexion()
    {
        _conexion = Environment.GetEnvironmentVariable(BaseMigradaTests.Variable) ?? "";
        if (_conexion == "")
            Assert.Ignore($"Sin base: falta la variable {BaseMigradaTests.Variable}.");
    }

    private TramosDbContext Nuevo() =>
        new(new DbContextOptionsBuilder<TramosDbContext>()
            .UseNpgsql(_conexion)
            .LogTo(_sql.Filtro, _sql.Registrar)
            .AddInterceptors(new AutorInterceptor(new AutorFijo("ana.carga")))
            .Options);

    /// <summary>La base migrada, con el conjunto de ejemplo del caso (zonas, rutas y los dos tramos de RN9999).</summary>
    [SetUp]
    public async Task BaseDelConjuntoDeEjemplo()
    {
        _sql.Mostrar = false;
        await using var db = Nuevo();
        await db.Database.EnsureDeletedAsync();
        await db.Database.MigrateAsync();
        db.Zonas.AddRange(Zona.Crear(1, "Zona Norte"), Zona.Crear(2, "Zona Sur"));
        db.Rutas.AddRange(
            Ruta.Crear("RN9999", "Ruta de ejemplo", 1),
            Ruta.Crear("RN9998", "Ruta del puerto", 1),
            Ruta.Crear("RH0001", "Ruta del sur", 2));
        var repositorio = new TramoRepository(db);
        var primero = Tramo.Crear(CodigoDeTramo.Crear("RN99990020"), Superficie.Pavimentada, 0m, 12.5m);
        await repositorio.AddAsync(primero);
        await repositorio.AddAsync(Tramo.Crear(CodigoDeTramo.Crear("RN99990030"), Superficie.NoPavimentada, 12.5m, 20m));
        await db.SaveChangesAsync();
        _idDelPrimero = primero.Id;
        _sql.Mostrar = true;
        _sql.Limpiar();
    }

    [Test]
    public async Task Por_id_se_carga_la_entidad_con_todas_sus_columnas_y_el_contexto_la_sigue()
    {
        await using var db = Nuevo();
        var tramo = await new TramoRepository(db).GetByIdAsync(_idDelPrimero);

        TestContext.Out.WriteLine($"Entidades que sigue el contexto: {db.ChangeTracker.Entries().Count()}");
        Assert.That(tramo, Is.Not.Null);
        Assert.That(ColumnasLeidas(_sql.Comandos.Single()), Does.Contain("\"RutaCodigo\""));
        Assert.That(db.ChangeTracker.Entries().Count(), Is.EqualTo(1));
    }

    [Test]
    public async Task La_lista_de_una_ruta_proyecta_solo_las_columnas_del_modelo_de_lectura_y_no_sigue_nada()
    {
        await using var db = Nuevo();
        var tramos = await new ConsultaDeTramos(db).DeLaRutaAsync("RN9999");

        foreach (var tramo in tramos)
            TestContext.Out.WriteLine($"  {tramo}");
        TestContext.Out.WriteLine($"Entidades que sigue el contexto: {db.ChangeTracker.Entries().Count()}");
        Assert.That(tramos.Select(t => t.Codigo), Is.EqualTo(new[] { "RN99990020", "RN99990030" }));
        Assert.That(ColumnasLeidas(_sql.Comandos.Single()), Does.Not.Contain("\"RutaCodigo\""));
        Assert.That(db.ChangeTracker.Entries().Count(), Is.Zero);
    }

    /// <summary>Lo que va entre SELECT y FROM: las columnas que la consulta le pide a la base.</summary>
    private static string ColumnasLeidas(string sql) =>
        sql[sql.IndexOf("SELECT", StringComparison.Ordinal)..sql.IndexOf("FROM", StringComparison.Ordinal)];
}
