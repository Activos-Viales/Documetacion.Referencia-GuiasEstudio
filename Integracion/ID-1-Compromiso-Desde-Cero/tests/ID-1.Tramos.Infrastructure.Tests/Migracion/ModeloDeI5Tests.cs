using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;

namespace Tramos.Infrastructure.Tests.Migracion;

/// <summary>
/// Propio de ID-1 (I5), sin base: el modelo del compromiso con el catálogo v1. Reemplaza en ID-1 a ModeloSinBaseTests
/// de EJ-N4.20, que describe un modelo de cuatro entidades con una clave foránea cada una: aquí son siete (las cuatro
/// del diccionario y las tres tablas del catálogo), y el tramo y el bacheo tienen, además, la clave a su catálogo.
/// Las claves de antes se buscan por su entidad principal, no como la única.
/// </summary>
public class ModeloDeI5Tests
{
    private static IModel Modelo()
    {
        using var db = new TramosDbContext(new DbContextOptionsBuilder<TramosDbContext>()
            .UseNpgsql("Host=sin-base;Database=sin-base").Options);   // no se conecta: sólo arma el modelo
        return db.Model;
    }

    private static IForeignKey Clave(IModel modelo, Type dependiente, Type principal) =>
        modelo.FindEntityType(dependiente)!.GetForeignKeys().Single(k => k.PrincipalEntityType.ClrType == principal);

    [Test]
    public void Salen_las_cuatro_entidades_del_diccionario_y_las_tres_tablas_del_catalogo()
    {
        var tablas = Modelo().GetEntityTypes().Select(e => e.GetTableName()).Order().ToList();
        TestContext.Out.WriteLine(string.Join(", ", tablas));
        Assert.That(tablas, Is.EqualTo(new[] { "Bacheos", "EstadosDeBacheo", "Rutas", "Superficies", "TiposDeActivo", "Tramos", "Zonas" }));
    }

    [Test]
    public void Las_claves_de_antes_siguen_igual_la_ruta_a_su_zona_el_tramo_a_su_ruta_y_el_bacheo_a_su_tramo()
    {
        var modelo = Modelo();
        var rutaZona = Clave(modelo, typeof(Ruta), typeof(Zona));
        var tramoRuta = Clave(modelo, typeof(Tramo), typeof(Ruta));
        var bacheoTramo = Clave(modelo, typeof(Bacheo), typeof(Tramo));
        Assert.Multiple(() =>
        {
            Assert.That(rutaZona.IsRequired && rutaZona.DeleteBehavior == DeleteBehavior.Restrict, Is.True, "ruta → zona");
            Assert.That(tramoRuta.Properties.Single().IsShadowProperty(), Is.True, "tramo → ruta, por una propiedad en la sombra");
            Assert.That(tramoRuta.IsRequired, Is.False, "un tramo incompleto todavía no tiene ruta");
            Assert.That(bacheoTramo.Properties.Single().Name, Is.EqualTo(nameof(Bacheo.TramoId)));
            Assert.That(bacheoTramo.IsRequired && bacheoTramo.DeleteBehavior == DeleteBehavior.Restrict, Is.True, "bacheo → tramo");
        });
    }

    [Test]
    public void El_tramo_y_el_bacheo_tienen_dos_claves_la_de_antes_y_la_de_su_catalogo()
    {
        var modelo = Modelo();
        var delTramo = modelo.FindEntityType(typeof(Tramo))!.GetForeignKeys().Select(k => k.PrincipalEntityType.GetTableName()).Order();
        var delBacheo = modelo.FindEntityType(typeof(Bacheo))!.GetForeignKeys().Select(k => k.PrincipalEntityType.GetTableName()).Order();
        Assert.That(delTramo, Is.EqualTo(new[] { "Rutas", "Superficies" }));
        Assert.That(delBacheo, Is.EqualTo(new[] { "EstadosDeBacheo", "Tramos" }));
    }
}
