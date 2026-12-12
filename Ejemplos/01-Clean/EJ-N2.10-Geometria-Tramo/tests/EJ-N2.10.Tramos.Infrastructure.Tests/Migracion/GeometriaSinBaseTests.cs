using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;

namespace Tramos.Infrastructure.Tests.Migracion;

/// <summary>
/// La geometría en el modelo, sin base: qué columna declara el modelo para la línea del tramo, qué le pide a la
/// base (la extensión PostGIS) y qué pasa si el proveedor no sabe de geometría (falla provocada).
/// </summary>
public class GeometriaSinBaseTests
{
    private const string SinConexion = "Host=localhost;Database=sin_conexion";

    [Test]
    public void Con_UseNetTopologySuite_la_linea_es_una_columna_geometry_LineString_4326_y_el_modelo_pide_PostGIS()
    {
        using var db = new TramosDbContext(new DbContextOptionsBuilder<TramosDbContext>()
            .UseNpgsql(SinConexion, npgsql => npgsql.UseNetTopologySuite())
            .Options);
        var modelo = db.GetService<IDesignTimeModel>().Model;
        var geometria = modelo.FindEntityType(typeof(Tramo))!.FindProperty(nameof(Tramo.Geometria))!;
        var extensiones = modelo.GetAnnotations()
            .Where(a => a.Name.StartsWith("Npgsql:PostgresExtension:"))
            .Select(a => a.Name)
            .ToList();

        TestContext.Out.WriteLine($"Tramo.Geometria: tipo .NET {geometria.ClrType.Name}, columna «{geometria.GetColumnName()}» " +
                                  $"{geometria.GetColumnType()}, admite nulo: {geometria.IsNullable}");
        TestContext.Out.WriteLine($"Extensiones que el modelo le pide a la base: {string.Join(", ", extensiones)}");

        Assert.That(geometria.GetColumnType(), Is.EqualTo("geometry(LineString, 4326)"));
        Assert.That(extensiones, Has.Some.EndsWith("postgis"));
    }

    [Test]
    public void Falla_sin_UseNetTopologySuite_el_proveedor_no_sabe_guardar_una_LineString()
    {
        // El mismo contexto, con el proveedor de PostgreSQL pero sin el complemento de geometría.
        using var db = new TramosDbContext(new DbContextOptionsBuilder<TramosDbContext>()
            .UseNpgsql(SinConexion)
            .Options);

        var error = Assert.Throws<InvalidOperationException>(() => _ = db.Model);

        TestContext.Out.WriteLine($"{error!.GetType().Name}: {error.Message}");
        Assert.That(error.Message, Does.Contain("Geometria"));
    }
}
