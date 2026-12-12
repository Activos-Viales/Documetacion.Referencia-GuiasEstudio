using Tramos.Application.AltaDeBacheo;
using Tramos.Domain;

namespace Tramos.Application.Tests;

/// <summary>
/// El alta del bacheo sin base ni pantalla: los criterios de la historia HC-5 del caso, con el tramo RN99990020
/// (del km 0 al 12,5) del conjunto de ejemplo. La regla se prueba aquí, en el centro; el panel sólo la muestra.
/// </summary>
public class AltaDeBacheoHandlerTests
{
    private FakeTramoRepository _tramos = null!;
    private FakeBacheoRepository _bacheos = null!;
    private FakeUnidadDeTrabajo _unidadDeTrabajo = null!;
    private AltaDeBacheoHandler _handler = null!;

    [SetUp]
    public void PrepararSinBase()
    {
        _tramos = new FakeTramoRepository();
        _tramos.Guardados.Add(Tramo.Crear(CodigoDeTramo.Crear("RN99990020"), Superficie.Pavimentada, 0m, 12.5m));
        _bacheos = new FakeBacheoRepository();
        _unidadDeTrabajo = new FakeUnidadDeTrabajo();
        _handler = new AltaDeBacheoHandler(_tramos, _bacheos, _unidadDeTrabajo);
    }

    [Test]
    public async Task El_alta_valida_guarda_el_bacheo_detectado_en_su_tramo_y_confirma_una_vez()
    {
        var id = await _handler.Handle(new AltaDeBacheoCommand("RN99990020", 3.25m, 1.80m));

        Assert.That(_bacheos.Guardados, Has.Count.EqualTo(1));
        Assert.That(_bacheos.Guardados[0].Id, Is.EqualTo(id));
        Assert.That(_bacheos.Guardados[0].TramoId, Is.EqualTo(_tramos.Guardados[0].Id));
        Assert.That(_bacheos.Guardados[0].Estado, Is.EqualTo(EstadoDeBacheo.Detectado));
        Assert.That(_unidadDeTrabajo.Confirmaciones, Is.EqualTo(1));
    }

    [Test]
    public async Task El_codigo_del_tramo_se_lee_sin_espacios_y_en_mayusculas()
    {
        await _handler.Handle(new AltaDeBacheoCommand("  rn99990020 ", 3.25m, 1.80m));

        Assert.That(_bacheos.Guardados, Has.Count.EqualTo(1));
    }

    [TestCase("RN99990099", "No existe el tramo RN99990099.")]
    [TestCase("RX12", "El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).")]
    public void Un_tramo_que_no_existe_o_mal_escrito_se_rechaza_nombrando_el_tramo_y_no_se_guarda(string tramo, string mensaje)
    {
        var ex = Assert.ThrowsAsync<DomainException>(() => _handler.Handle(new AltaDeBacheoCommand(tramo, 3.25m, 1.80m)));
        TestContext.Out.WriteLine($"{tramo} -> {ex!.Dato}: {ex.Message}");

        Assert.That(ex.Message, Is.EqualTo(mensaje));
        Assert.That(ex.Dato, Is.EqualTo("Tramo"));
        Assert.That(_bacheos.Guardados, Is.Empty);
        Assert.That(_unidadDeTrabajo.Confirmaciones, Is.Zero);
    }

    [TestCase(13.0, 1.80, "ProgresivaKm")]
    [TestCase(3.25, 0.0, "AreaM2")]
    [TestCase(3.25, 1.234, "AreaM2")]
    public void Una_regla_del_bacheo_rota_no_guarda_ni_confirma(decimal progresivaKm, decimal areaM2, string dato)
    {
        var ex = Assert.ThrowsAsync<DomainException>(() =>
            _handler.Handle(new AltaDeBacheoCommand("RN99990020", progresivaKm, areaM2)));
        TestContext.Out.WriteLine($"km {progresivaKm}, {areaM2} m² -> {ex!.Dato}: {ex.Message}");

        Assert.That(ex.Dato, Is.EqualTo(dato));
        Assert.That(_bacheos.Guardados, Is.Empty);
        Assert.That(_unidadDeTrabajo.Confirmaciones, Is.Zero);
    }
}
