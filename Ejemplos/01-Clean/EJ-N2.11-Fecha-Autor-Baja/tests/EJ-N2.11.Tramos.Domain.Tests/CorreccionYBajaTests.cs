namespace Tramos.Domain.Tests;

// La corrección (HC-4) y la baja lógica del tramo. Datos del conjunto de ejemplo del caso (ILUSTRATIVO).
public class CorreccionYBajaTests
{
    private static Tramo Rn99990020() =>
        Tramo.Crear(CodigoDeTramo.Crear("RN99990020"), Superficie.Pavimentada, 0m, 12.5m);

    [Test]
    public void Corregir_cambia_la_superficie_y_las_progresivas()
    {
        var tramo = Rn99990020();

        tramo.Corregir(Superficie.NoPavimentada, 0m, 13m);

        Assert.That(tramo.Superficie, Is.EqualTo(Superficie.NoPavimentada));
        Assert.That(tramo.LongitudKm, Is.EqualTo(13m));
    }

    [Test]
    public void Corregir_con_el_destino_antes_del_origen_se_rechaza_y_el_tramo_no_cambia()
    {
        var tramo = Rn99990020();

        Assert.Throws<DomainException>(() => tramo.Corregir(Superficie.NoPavimentada, 12.5m, 3m));

        Assert.That(tramo.Superficie, Is.EqualTo(Superficie.Pavimentada));
        Assert.That(tramo.ProgresivaDestinoKm, Is.EqualTo(12.5m));
    }

    [Test]
    public void Un_tramo_nace_activo_y_DarDeBaja_lo_marca_sin_borrar_sus_datos()
    {
        var tramo = Rn99990020();
        Assert.That(tramo.DadoDeBaja, Is.False);

        tramo.DarDeBaja();

        Assert.That(tramo.DadoDeBaja, Is.True);
        Assert.That(tramo.Codigo!.Valor, Is.EqualTo("RN99990020"));
    }

    [Test]
    public void Un_tramo_dado_de_baja_no_se_da_de_baja_otra_vez_ni_se_corrige()
    {
        var tramo = Rn99990020();
        tramo.DarDeBaja();

        var otraBaja = Assert.Throws<DomainException>(() => tramo.DarDeBaja());
        var correccion = Assert.Throws<DomainException>(() => tramo.Corregir(Superficie.NoPavimentada, 0m, 13m));

        Assert.That(otraBaja!.Message, Is.EqualTo("El tramo ya está dado de baja."));
        Assert.That(correccion!.Message, Is.EqualTo("Un tramo dado de baja no se corrige."));
    }
}
