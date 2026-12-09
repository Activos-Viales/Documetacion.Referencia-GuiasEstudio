using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;
using Tramos.Infrastructure.Persistence.Trazabilidad;

namespace Tramos.Infrastructure.Tests.Migracion;

/// <summary>
/// Propio de ID-1 (I4), sin base: las migraciones del caso y el modelo con la trazabilidad en el tramo y en el bacheo.
/// Inicial y Bacheos son las de EJ-N4.20; Trazabilidad, la de EJ-N3.15 (el tramo); TrazabilidadDelBacheo, la de ID-1.
/// </summary>
public class MigracionesDeI4Tests
{
    private static TramosDbContext Contexto() =>
        new(new DbContextOptionsBuilder<TramosDbContext>()
            .UseNpgsql("Host=sin-base;Database=sin-base")   // no se conecta: sólo arma el modelo
            .Options);

    [Test]
    public void Las_migraciones_son_Inicial_Bacheos_Trazabilidad_y_TrazabilidadDelBacheo_en_ese_orden()
    {
        using var db = Contexto();
        var migraciones = db.Database.GetMigrations().ToList();
        TestContext.Out.WriteLine(string.Join(Environment.NewLine, migraciones));

        Assert.That(migraciones, Has.Count.EqualTo(4));
        Assert.That(migraciones[0], Does.EndWith("_Inicial"));
        Assert.That(migraciones[1], Does.EndWith("_Bacheos"));
        Assert.That(migraciones[2], Does.EndWith("_Trazabilidad"));
        Assert.That(migraciones[3], Does.EndWith("_TrazabilidadDelBacheo"));
    }

    [TestCase(typeof(Tramo))]
    [TestCase(typeof(Bacheo))]
    public void El_modelo_tiene_las_cuatro_columnas_de_la_trazabilidad_en_la_sombra(Type entidad)
    {
        using var db = Contexto();
        var tipo = db.Model.FindEntityType(entidad)!;
        foreach (var columna in new[] { ColumnasDeTrazabilidad.FechaDeAlta, ColumnasDeTrazabilidad.AutorDelAlta,
                     ColumnasDeTrazabilidad.FechaDeModificacion, ColumnasDeTrazabilidad.AutorDeLaModificacion })
        {
            var propiedad = tipo.FindProperty(columna);
            TestContext.Out.WriteLine($"{entidad.Name}.{columna}: {(propiedad is null ? "no está" : propiedad.IsShadowProperty() ? "en la sombra" : "en la clase")}");
            Assert.That(propiedad, Is.Not.Null, columna);
            Assert.That(propiedad!.IsShadowProperty(), Is.True, columna);
        }
    }

    [Test]
    public void El_modelo_no_tiene_cambios_sin_migracion()
    {
        // Si el modelo y la última instantánea difieren, falta una migración (dotnet ef migrations has-pending-model-changes).
        using var db = Contexto();
        Assert.That(db.Database.HasPendingModelChanges(), Is.False);
    }
}
