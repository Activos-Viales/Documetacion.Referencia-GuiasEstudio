using Tramos.Application.AltaDeTramo;
using Tramos.Domain;

namespace Tramos.Application.Tests;

// Datos sintéticos: la ruta RN9999 no existe (ILUSTRATIVO).
public class AltaDeTramoHandlerTests
{
    private FakeTramoRepository _repository = null!;
    private AltaDeTramoHandler _handler = null!;

    [SetUp]
    public void PrepararSinBase()
    {
        _repository = new FakeTramoRepository();
        _handler = new AltaDeTramoHandler(_repository);
    }

    [Test]
    public async Task El_alta_valida_guarda_el_tramo_y_devuelve_su_id()
    {
        var id = await _handler.Handle(new AltaDeTramoCommand("RN99990020", Superficie.Pavimentada, 12.5m, 20m));

        Assert.That(_repository.Guardados, Has.Count.EqualTo(1));
        Assert.That(_repository.Guardados[0].Id, Is.EqualTo(id));
    }

    [Test]
    public async Task El_alta_con_un_codigo_que_ya_existe_se_rechaza_y_no_guarda_nada()
    {
        await _handler.Handle(new AltaDeTramoCommand("RN99990020", Superficie.Pavimentada, 12.5m, 20m));

        var error = Assert.ThrowsAsync<DomainException>(
            () => _handler.Handle(new AltaDeTramoCommand("RN99990020", Superficie.NoPavimentada, 20m, 31m)));

        Assert.That(error!.Message, Does.Contain("Ya existe"));
        Assert.That(_repository.Guardados, Has.Count.EqualTo(1));
    }

    [Test]
    public void El_alta_sin_codigo_se_rechaza_y_no_guarda_nada()
    {
        Assert.ThrowsAsync<DomainException>(
            () => _handler.Handle(new AltaDeTramoCommand("", Superficie.Pavimentada, 0m, 3m)));

        Assert.That(_repository.Guardados, Is.Empty);
    }

    [Test]
    public void El_alta_con_el_destino_antes_del_origen_se_rechaza_y_no_guarda_nada()
    {
        Assert.ThrowsAsync<DomainException>(
            () => _handler.Handle(new AltaDeTramoCommand("RN99990030", Superficie.Pavimentada, 20m, 12.5m)));

        Assert.That(_repository.Guardados, Is.Empty);
    }
}
