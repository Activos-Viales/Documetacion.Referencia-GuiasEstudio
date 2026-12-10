using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;
using Tramos.Infrastructure.Persistence.Trazabilidad;

namespace Tramos.Infrastructure.Tests.Migracion;

/// <summary>
/// Propio de ID-1, sin base: las migraciones del caso y el modelo. Desde I4, la trazabilidad en el tramo y en el
/// bacheo; desde I5 (hasta I4 se llamaba MigracionesDeI4Tests), el catálogo v1 con sus filas y sus claves foráneas.
/// Inicial y Bacheos son las de EJ-N4.20; Trazabilidad, la de EJ-N3.15 (el tramo); TrazabilidadDelBacheo y
/// CatalogoV1, las de ID-1.
/// </summary>
public class MigracionesDeI5Tests
{
    private static TramosDbContext Contexto() =>
        new(new DbContextOptionsBuilder<TramosDbContext>()
            .UseNpgsql("Host=sin-base;Database=sin-base")   // no se conecta: sólo arma el modelo
            .Options);

    [Test]
    public void Las_migraciones_son_Inicial_Bacheos_Trazabilidad_TrazabilidadDelBacheo_y_CatalogoV1_en_ese_orden()
    {
        using var db = Contexto();
        var migraciones = db.Database.GetMigrations().ToList();
        TestContext.Out.WriteLine(string.Join(Environment.NewLine, migraciones));

        Assert.That(migraciones, Has.Count.EqualTo(5));
        Assert.That(migraciones[0], Does.EndWith("_Inicial"));
        Assert.That(migraciones[1], Does.EndWith("_Bacheos"));
        Assert.That(migraciones[2], Does.EndWith("_Trazabilidad"));
        Assert.That(migraciones[3], Does.EndWith("_TrazabilidadDelBacheo"));
        Assert.That(migraciones[4], Does.EndWith("_CatalogoV1"));
    }

    [Test]
    public void La_semilla_del_catalogo_v1_viaja_en_el_modelo_con_los_valores_del_caso()
    {
        // U-N2.4 (EJ-N2.I): las filas del catálogo están en el modelo (HasData) y, por eso, en la migración CatalogoV1.
        // Las filas sembradas son un dato de diseño: el modelo de tiempo de ejecución no las guarda.
        using var db = Contexto();
        var modelo = db.GetService<IDesignTimeModel>().Model;
        string Filas(string tabla) => string.Join(", ", modelo.GetEntityTypes()
            .Single(e => e.GetTableName() == tabla).GetSeedData()
            .Select(f => $"{Convert.ToInt32(f["Codigo"])} {f["Nombre"]}"));
        var superficies = Filas("Superficies");
        var estados = Filas("EstadosDeBacheo");
        var tipos = Filas("TiposDeActivo");
        TestContext.Out.WriteLine($"Superficies: {superficies}");
        TestContext.Out.WriteLine($"EstadosDeBacheo: {estados}");
        TestContext.Out.WriteLine($"TiposDeActivo: {tipos}");

        Assert.Multiple(() =>
        {
            Assert.That(superficies, Is.EqualTo("1 Pavimentada, 2 NoPavimentada"));
            Assert.That(estados, Is.EqualTo("1 Detectado, 2 Reparado"));
            Assert.That(tipos, Does.StartWith("1 Bacheo o daño de pavimento, 2 Señal horizontal"));
            Assert.That(tipos, Does.EndWith("6 Defensa"));
        });
    }

    [TestCase(typeof(Tramo), "Superficie", "Superficies")]
    [TestCase(typeof(Bacheo), "Estado", "EstadosDeBacheo")]
    public void El_valor_del_catalogo_es_una_clave_foranea_a_su_tabla(Type entidad, string columna, string tabla)
    {
        using var db = Contexto();
        var claves = db.Model.FindEntityType(entidad)!.GetForeignKeys()
            .Where(k => k.Properties.Count == 1 && k.Properties[0].Name == columna).ToList();
        TestContext.Out.WriteLine(string.Join(Environment.NewLine,
            claves.Select(k => $"{entidad.Name}.{columna} → {k.PrincipalEntityType.GetTableName()} ({k.DeleteBehavior})")));

        Assert.That(claves, Has.Count.EqualTo(1));
        Assert.That(claves[0].PrincipalEntityType.GetTableName(), Is.EqualTo(tabla));
        Assert.That(claves[0].DeleteBehavior, Is.EqualTo(DeleteBehavior.Restrict));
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
