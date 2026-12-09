namespace Tramos.Domain.Tests;

/// <summary>
/// Las reglas del bacheo, con los ejemplos válidos e inválidos del diccionario de datos v1 (fila «Bacheo»):
/// el tramo del conjunto de ejemplo, RN99990020, va del km 0 al 12,5.
/// </summary>
public class BacheoTests
{
    private static Tramo TramoDeEjemplo() =>
        Tramo.Crear(CodigoDeTramo.Crear("RN99990020"), Superficie.Pavimentada, 0m, 12.5m);

    [Test]
    public void El_bacheo_del_conjunto_de_ejemplo_nace_detectado_y_colgado_de_su_tramo()
    {
        var tramo = TramoDeEjemplo();

        var bacheo = Bacheo.Crear(tramo, 3.25m, 1.80m);

        Assert.That(bacheo.Id, Is.Not.EqualTo(Guid.Empty));
        Assert.That(bacheo.TramoId, Is.EqualTo(tramo.Id));
        Assert.That(bacheo.Tramo, Is.SameAs(tramo));
        Assert.That(bacheo.Estado, Is.EqualTo(EstadoDeBacheo.Detectado));
    }

    [TestCase(0.0)]   // el origen del tramo: incluido
    [TestCase(12.5)]  // el destino del tramo: incluido
    public void Los_bordes_del_tramo_valen(decimal progresivaKm)
    {
        Assert.DoesNotThrow(() => Bacheo.Crear(TramoDeEjemplo(), progresivaKm, 1.80m));
    }

    [TestCase(13.0)]
    [TestCase(-0.001)]
    public void Un_bacheo_fuera_del_tramo_se_rechaza(decimal progresivaKm)
    {
        Assert.Throws<DomainException>(() => Bacheo.Crear(TramoDeEjemplo(), progresivaKm, 1.80m));
    }

    [TestCase(0.0)]
    [TestCase(-1.0)]
    public void Un_area_que_no_es_mayor_que_cero_se_rechaza_al_crear_y_al_corregir(decimal areaM2)
    {
        Assert.Throws<DomainException>(() => Bacheo.Crear(TramoDeEjemplo(), 3.25m, areaM2));

        var bacheo = Bacheo.Crear(TramoDeEjemplo(), 3.25m, 1.80m);
        Assert.Throws<DomainException>(() => bacheo.CorregirArea(areaM2));
        Assert.That(bacheo.AreaM2, Is.EqualTo(1.80m));
    }

    [Test]
    public void Corregir_el_area_cambia_el_area()
    {
        var bacheo = Bacheo.Crear(TramoDeEjemplo(), 3.25m, 1.80m);

        bacheo.CorregirArea(2.10m);

        Assert.That(bacheo.AreaM2, Is.EqualTo(2.10m));
    }

    [Test]
    public void Un_bacheo_detectado_pasa_a_reparado_y_uno_reparado_no_se_marca_otra_vez()
    {
        var bacheo = Bacheo.Crear(TramoDeEjemplo(), 3.25m, 1.80m);

        bacheo.MarcarReparado();
        Assert.That(bacheo.Estado, Is.EqualTo(EstadoDeBacheo.Reparado));

        Assert.Throws<DomainException>(() => bacheo.MarcarReparado());
    }
}
