using Tramos.Application.ModificacionDeBacheo;
using Tramos.Domain;

namespace Tramos.Application.Tests;

/// <summary>
/// La modificación del bacheo sin base ni pantalla: los tres criterios de la historia HC-6 del caso, con el bacheo del
/// conjunto de ejemplo (RN99990020, km 3,25, 1,80 m², detectado), más las precisiones del área (diccionario, 7,2).
/// Lo que se mira en cada rechazo: que el dominio lo diga, que no se confirme nada y que el bacheo quede como estaba.
/// </summary>
public class ModificarBacheoHandlerTests
{
    private FakeBacheoRepository _bacheos = null!;
    private FakeUnidadDeTrabajo _unidadDeTrabajo = null!;
    private ModificarBacheoHandler _handler = null!;
    private Bacheo _bacheo = null!;

    [SetUp]
    public void PrepararSinBase()
    {
        var tramo = Tramo.Crear(CodigoDeTramo.Crear("RN99990020"), Superficie.Pavimentada, 0m, 12.5m);
        _bacheo = Bacheo.Crear(tramo, 3.25m, 1.80m);
        _bacheos = new FakeBacheoRepository();
        _bacheos.Guardados.Add(_bacheo);
        _unidadDeTrabajo = new FakeUnidadDeTrabajo();
        _handler = new ModificarBacheoHandler(_bacheos, _unidadDeTrabajo);
    }

    [Test]
    public async Task Corregir_el_area_a_2_10_la_cambia_y_confirma_una_vez()
    {
        var existe = await _handler.Handle(new CorregirAreaDeBacheoCommand(_bacheo.Id, 2.10m));

        Assert.That(existe, Is.True);
        Assert.That(_bacheo.AreaM2, Is.EqualTo(2.10m));
        Assert.That(_bacheo.Estado, Is.EqualTo(EstadoDeBacheo.Detectado), "corregir el área no toca el estado");
        Assert.That(_unidadDeTrabajo.Confirmaciones, Is.EqualTo(1));
    }

    [Test]
    public async Task Marcar_reparado_un_bacheo_detectado_lo_pasa_a_reparado()
    {
        var existe = await _handler.Handle(new MarcarBacheoReparadoCommand(_bacheo.Id));

        Assert.That(existe, Is.True);
        Assert.That(_bacheo.Estado, Is.EqualTo(EstadoDeBacheo.Reparado));
        Assert.That(_unidadDeTrabajo.Confirmaciones, Is.EqualTo(1));
    }

    [Test]
    public async Task Marcar_reparado_otra_vez_lo_rechaza_el_dominio_y_no_confirma()
    {
        await _handler.Handle(new MarcarBacheoReparadoCommand(_bacheo.Id));

        var ex = Assert.ThrowsAsync<DomainException>(() => _handler.Handle(new MarcarBacheoReparadoCommand(_bacheo.Id)));

        Assert.That(ex!.Message, Is.EqualTo("El bacheo ya está reparado."));
        Assert.That(ex.Dato, Is.EqualTo(nameof(Bacheo.Estado)));
        Assert.That(_unidadDeTrabajo.Confirmaciones, Is.EqualTo(1), "sólo la primera vez");
    }

    [Test]
    public async Task Un_bacheo_reparado_admite_que_se_corrija_su_area()
    {
        await _handler.Handle(new MarcarBacheoReparadoCommand(_bacheo.Id));

        await _handler.Handle(new CorregirAreaDeBacheoCommand(_bacheo.Id, 2.10m));

        Assert.That(_bacheo.AreaM2, Is.EqualTo(2.10m));
        Assert.That(_bacheo.Estado, Is.EqualTo(EstadoDeBacheo.Reparado));
    }

    [TestCase("0", "El área del bacheo tiene que ser mayor que cero.")]
    [TestCase("-1", "El área del bacheo tiene que ser mayor que cero.")]
    [TestCase("1.234", "El área del bacheo admite hasta dos decimales.")]
    [TestCase("100000", "El área del bacheo no puede pasar de 99999.99 m².")]
    public void Un_area_que_rompe_el_diccionario_la_rechaza_el_dominio_y_el_bacheo_queda_como_estaba(
        string area, string mensaje)
    {
        var ex = Assert.ThrowsAsync<DomainException>(() =>
            _handler.Handle(new CorregirAreaDeBacheoCommand(_bacheo.Id, decimal.Parse(area, System.Globalization.CultureInfo.InvariantCulture))));

        Assert.That(ex!.Message, Is.EqualTo(mensaje));
        Assert.That(ex.Dato, Is.EqualTo(nameof(Bacheo.AreaM2)));
        Assert.That(_bacheo.AreaM2, Is.EqualTo(1.80m));
        Assert.That(_unidadDeTrabajo.Confirmaciones, Is.Zero);
    }

    [Test]
    public async Task Un_bacheo_que_no_existe_devuelve_false_sin_confirmar()
    {
        Assert.That(await _handler.Handle(new CorregirAreaDeBacheoCommand(Guid.NewGuid(), 2.10m)), Is.False);
        Assert.That(await _handler.Handle(new MarcarBacheoReparadoCommand(Guid.NewGuid())), Is.False);
        Assert.That(_unidadDeTrabajo.Confirmaciones, Is.Zero);
    }
}
