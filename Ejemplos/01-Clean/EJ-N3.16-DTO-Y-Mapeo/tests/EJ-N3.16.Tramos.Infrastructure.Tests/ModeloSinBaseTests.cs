using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;
using Tramos.Infrastructure.Persistence.Configurations;

namespace Tramos.Infrastructure.Tests;

/// <summary>
/// Lee el modelo que sale de las cuatro configuraciones, sin proveedor y sin base. Se arma con un
/// ModelBuilder vacío (sin las convenciones de EF): lo que aparece es sólo lo que se configuró.
/// </summary>
public class ModeloSinBaseTests
{
    private IModel _modelo = null!;

    [OneTimeSetUp]
    public void ArmarElModelo()
    {
        var builder = new ModelBuilder();
        builder.ApplyConfigurationsFromAssembly(typeof(TramosDbContext).Assembly);
        _modelo = builder.FinalizeModel();
    }

    [Test]
    public void El_modelo_completo_como_lo_describe_EF()
    {
        var descripcion = _modelo.ToDebugString();
        TestContext.Out.WriteLine(descripcion);
        Assert.That(descripcion, Does.StartWith("Model:"));
    }

    private IEntityType Entidad<T>() => _modelo.FindEntityType(typeof(T))!;

    [Test]
    public void Salen_cuatro_entidades_del_diccionario()
    {
        var nombres = _modelo.GetEntityTypes().Select(e => e.ClrType.Name).Order();
        Assert.That(nombres, Is.EqualTo(new[] { "Bacheo", "Ruta", "Tramo", "Zona" }));
    }

    [Test]
    public void El_bacheo_pertenece_a_un_tramo_por_su_clave_foranea_y_navega_hasta_el()
    {
        var fk = Entidad<Bacheo>().GetForeignKeys().Single();
        Assert.That(fk.PrincipalEntityType.ClrType, Is.EqualTo(typeof(Tramo)));
        Assert.That(fk.Properties.Single().Name, Is.EqualTo(nameof(Bacheo.TramoId)));
        Assert.That(fk.IsRequired, Is.True, "un bacheo sin tramo no existe");
        Assert.That(fk.DeleteBehavior, Is.EqualTo(DeleteBehavior.Restrict));

        // La navegación está de un solo lado: el bacheo conoce su tramo, y el tramo no tiene lista de bacheos.
        Assert.That(fk.DependentToPrincipal!.Name, Is.EqualTo(nameof(Bacheo.Tramo)));
        Assert.That(fk.PrincipalToDependent, Is.Null);
    }

    [Test]
    public void Cada_entidad_tiene_su_clave()
    {
        Assert.That(Entidad<Zona>().FindPrimaryKey()!.Properties.Select(p => p.Name), Is.EqualTo(new[] { "Id" }));
        Assert.That(Entidad<Ruta>().FindPrimaryKey()!.Properties.Select(p => p.Name), Is.EqualTo(new[] { "Codigo" }));
        Assert.That(Entidad<Tramo>().FindPrimaryKey()!.Properties.Select(p => p.Name), Is.EqualTo(new[] { "Id" }));
    }

    [Test]
    public void La_ruta_pertenece_a_una_zona_y_la_zona_es_obligatoria()
    {
        var fk = Entidad<Ruta>().GetForeignKeys().Single();
        Assert.That(fk.PrincipalEntityType.ClrType, Is.EqualTo(typeof(Zona)));
        Assert.That(fk.Properties.Single().Name, Is.EqualTo("ZonaId"));
        Assert.That(fk.IsRequired, Is.True);
        Assert.That(fk.DeleteBehavior, Is.EqualTo(DeleteBehavior.Restrict));
    }

    [Test]
    public void El_tramo_pertenece_a_una_ruta_por_una_propiedad_que_la_clase_no_tiene()
    {
        var fk = Entidad<Tramo>().GetForeignKeys().Single();
        var propiedad = fk.Properties.Single();
        Assert.That(fk.PrincipalEntityType.ClrType, Is.EqualTo(typeof(Ruta)));
        Assert.That(propiedad.Name, Is.EqualTo(TramoConfiguration.RutaCodigo));
        Assert.That(propiedad.IsShadowProperty(), Is.True);
        Assert.That(typeof(Tramo).GetProperty(TramoConfiguration.RutaCodigo), Is.Null);
        Assert.That(fk.IsRequired, Is.False, "un tramo incompleto todavía no tiene ruta");
    }

    [Test]
    public void El_codigo_del_tramo_es_unico_admite_nulo_y_se_guarda_como_texto_de_10()
    {
        var codigo = Entidad<Tramo>().FindProperty(nameof(Tramo.Codigo))!;
        Assert.That(Entidad<Tramo>().GetIndexes().Single(i => i.Properties.Contains(codigo)).IsUnique, Is.True);
        Assert.That(codigo.IsNullable, Is.True);
        Assert.That(codigo.GetMaxLength(), Is.EqualTo(10));
        Assert.That(codigo.GetValueConverter()!.ProviderClrType, Is.EqualTo(typeof(string)));
    }

    [Test]
    public void El_numero_de_zona_y_el_codigo_de_ruta_no_los_genera_la_base()
    {
        Assert.That(Entidad<Zona>().FindProperty(nameof(Zona.Id))!.ValueGenerated, Is.EqualTo(ValueGenerated.Never));
        Assert.That(Entidad<Ruta>().FindProperty(nameof(Ruta.Codigo))!.ValueGenerated, Is.EqualTo(ValueGenerated.Never));
        Assert.That(Entidad<Ruta>().FindProperty(nameof(Ruta.Codigo))!.GetMaxLength(), Is.EqualTo(6));
        Assert.That(Entidad<Ruta>().FindProperty(nameof(Ruta.Nombre))!.GetMaxLength(), Is.EqualTo(100));
    }

    [Test]
    public void El_nombre_de_la_zona_es_obligatorio_y_unico()
    {
        var nombre = Entidad<Zona>().FindProperty(nameof(Zona.Nombre))!;
        Assert.That(nombre.IsNullable, Is.False);
        Assert.That(nombre.GetMaxLength(), Is.EqualTo(60));
        Assert.That(Entidad<Zona>().GetIndexes().Single().IsUnique, Is.True);
    }

    [Test]
    public void Zona_ruta_y_tramo_estan_en_Domain_y_Domain_no_referencia_EF_Core()
    {
        var dominio = typeof(Tramo).Assembly;
        Assert.That(typeof(Zona).Assembly, Is.SameAs(dominio));
        Assert.That(typeof(Ruta).Assembly, Is.SameAs(dominio));

        var referencias = dominio.GetReferencedAssemblies().Select(a => a.Name!).ToList();
        TestContext.Out.WriteLine($"{dominio.GetName().Name} referencia: {string.Join(", ", referencias)}");
        Assert.That(referencias, Has.None.StartsWith("Microsoft.EntityFrameworkCore"));
    }

    [Test]
    public void Sin_proveedor_el_contexto_no_arma_su_modelo()
    {
        var opciones = new DbContextOptionsBuilder<TramosDbContext>().Options;
        using var contexto = new TramosDbContext(opciones);

        var error = Assert.Throws<InvalidOperationException>(() => _ = contexto.Model);
        TestContext.Out.WriteLine(error!.Message);
        Assert.That(error.Message, Does.StartWith("No database provider has been configured"));
    }
}
