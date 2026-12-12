using Tramos.Application.BajaDeTramo;
using Tramos.Application.ModificacionDeTramo;
using Tramos.Domain;

namespace Tramos.Application.Tests;

/// <summary>La modificación (HC-4) y la baja, sin base: qué guardan, cuándo confirman y qué rechazan.</summary>
public class ModificarYDarDeBajaTests
{
    private FakeTramoRepository _repository = null!;
    private FakeUnidadDeTrabajo _unidadDeTrabajo = null!;
    private Tramo _tramo = null!;

    [SetUp]
    public void PrepararSinBase()
    {
        _repository = new FakeTramoRepository();
        _unidadDeTrabajo = new FakeUnidadDeTrabajo();
        _tramo = Tramo.Crear(CodigoDeTramo.Crear("RN99990030"), Superficie.NoPavimentada, 12.5m, 20m);
        _repository.Guardados.Add(_tramo);
    }

    [Test]
    public async Task Modificar_cambia_y_confirma_una_vez()
    {
        var existe = await new ModificarTramoHandler(_repository, _unidadDeTrabajo)
            .Handle(new ModificarTramoCommand(_tramo.Id, Superficie.Pavimentada, 12.5m, 20m));

        Assert.That(existe, Is.True);
        Assert.That(_tramo.Superficie, Is.EqualTo(Superficie.Pavimentada));
        Assert.That(_unidadDeTrabajo.Confirmaciones, Is.EqualTo(1));
    }

    [Test]
    public void Modificar_con_una_regla_rota_no_confirma()
    {
        Assert.ThrowsAsync<DomainException>(() => new ModificarTramoHandler(_repository, _unidadDeTrabajo)
            .Handle(new ModificarTramoCommand(_tramo.Id, Superficie.Pavimentada, 20m, 12.5m)));

        Assert.That(_unidadDeTrabajo.Confirmaciones, Is.Zero);
        Assert.That(_tramo.Superficie, Is.EqualTo(Superficie.NoPavimentada));
    }

    [Test]
    public async Task Modificar_un_tramo_que_no_existe_devuelve_false()
    {
        var existe = await new ModificarTramoHandler(_repository, _unidadDeTrabajo)
            .Handle(new ModificarTramoCommand(Guid.NewGuid(), Superficie.Pavimentada, 0m, 1m));

        Assert.That(existe, Is.False);
        Assert.That(_unidadDeTrabajo.Confirmaciones, Is.Zero);
    }

    [Test]
    public async Task La_baja_saca_el_tramo_y_confirma()
    {
        var existe = await new DarDeBajaTramoHandler(_repository, _unidadDeTrabajo).Handle(new DarDeBajaTramoCommand(_tramo.Id));

        Assert.That(existe, Is.True);
        Assert.That(_repository.Guardados, Is.Empty);
        Assert.That(_unidadDeTrabajo.Confirmaciones, Is.EqualTo(1));
    }

    [Test]
    public void Un_tramo_con_bacheos_no_se_da_de_baja()
    {
        _repository.ConBacheos.Add(_tramo.Id);

        var ex = Assert.ThrowsAsync<DomainException>(() =>
            new DarDeBajaTramoHandler(_repository, _unidadDeTrabajo).Handle(new DarDeBajaTramoCommand(_tramo.Id)));

        Assert.That(ex!.Message, Is.EqualTo("El tramo RN99990030 tiene bacheos: no se puede dar de baja."));
        Assert.That(_repository.Guardados, Has.Count.EqualTo(1));
        Assert.That(_unidadDeTrabajo.Confirmaciones, Is.Zero);
    }
}
