using Tramos.Application.AltaDeTramo;
using Tramos.Domain;

namespace Tramos.Application.Tests;

// Datos del conjunto de ejemplo del caso y de su historia del alta (ILUSTRATIVO): existen las rutas
// RN9999, RN9998 y RH0001; RN1234 no existe.
public class AltaDeTramoHandlerTests
{
    private FakeTramoRepository _repository = null!;
    private FakeUnidadDeTrabajo _unidadDeTrabajo = null!;
    private AltaDeTramoHandler _handler = null!;

    [SetUp]
    public void PrepararSinBase()
    {
        _repository = new FakeTramoRepository();
        _unidadDeTrabajo = new FakeUnidadDeTrabajo();
        _handler = new AltaDeTramoHandler(_repository, new FakeConsultaDeRutas("RN9999", "RN9998", "RH0001"), _unidadDeTrabajo);
    }

    [Test]
    public async Task El_alta_valida_guarda_el_tramo_confirma_una_vez_y_devuelve_su_id()
    {
        var id = await _handler.Handle(new AltaDeTramoCommand("RN99990040", Superficie.Pavimentada, 20m, 31.5m));

        Assert.That(_repository.Guardados, Has.Count.EqualTo(1));
        Assert.That(_repository.Guardados[0].Id, Is.EqualTo(id));
        Assert.That(_unidadDeTrabajo.Confirmaciones, Is.EqualTo(1));
    }

    [Test]
    public async Task El_alta_con_un_codigo_que_ya_existe_se_rechaza_y_no_guarda_nada()
    {
        await _handler.Handle(new AltaDeTramoCommand("RN99990040", Superficie.Pavimentada, 20m, 31.5m));

        var error = Assert.ThrowsAsync<DomainException>(
            () => _handler.Handle(new AltaDeTramoCommand("RN99990040", Superficie.NoPavimentada, 31.5m, 40m)));

        Assert.That(error!.Message, Does.Contain("Ya existe"));
        Assert.That(_repository.Guardados, Has.Count.EqualTo(1));
        Assert.That(_unidadDeTrabajo.Confirmaciones, Is.EqualTo(1));
    }

    [Test]
    public void El_alta_en_una_ruta_que_no_existe_se_rechaza_y_no_guarda_nada()
    {
        var error = Assert.ThrowsAsync<DomainException>(
            () => _handler.Handle(new AltaDeTramoCommand("RN12340010", Superficie.Pavimentada, 0m, 3m)));

        Assert.That(error!.Message, Does.Contain("RN1234 no existe"));
        Assert.That(_repository.Guardados, Is.Empty);
        Assert.That(_unidadDeTrabajo.Confirmaciones, Is.Zero);
    }

    [Test]
    public void El_alta_sin_codigo_se_rechaza_y_no_guarda_nada()
    {
        Assert.ThrowsAsync<DomainException>(
            () => _handler.Handle(new AltaDeTramoCommand("", Superficie.Pavimentada, 0m, 3m)));

        Assert.That(_repository.Guardados, Is.Empty);
        Assert.That(_unidadDeTrabajo.Confirmaciones, Is.Zero);
    }

    [Test]
    public void El_alta_con_el_destino_antes_del_origen_se_rechaza_y_no_guarda_nada()
    {
        Assert.ThrowsAsync<DomainException>(
            () => _handler.Handle(new AltaDeTramoCommand("RN99990030", Superficie.Pavimentada, 20m, 12.5m)));

        Assert.That(_repository.Guardados, Is.Empty);
        Assert.That(_unidadDeTrabajo.Confirmaciones, Is.Zero);
    }

    [Test]
    public void El_alta_con_una_progresiva_fuera_de_rango_se_rechaza_y_no_guarda_nada()
    {
        // 1000000 no entra en la precisión 9,3 del diccionario: la base no lo guardaría.
        var error = Assert.ThrowsAsync<DomainException>(
            () => _handler.Handle(new AltaDeTramoCommand("RN99990040", Superficie.Pavimentada, 0m, 1_000_000m)));

        Assert.That(error!.Message, Does.Contain("no puede pasar de 999999.999 km"));
        Assert.That(_repository.Guardados, Is.Empty);
        Assert.That(_unidadDeTrabajo.Confirmaciones, Is.Zero);
    }

    [Test]
    public void El_alta_con_mas_de_tres_decimales_se_rechaza_y_no_guarda_nada()
    {
        // 12.3456 tiene un decimal de más: la base lo redondearía a 12.346 sin avisar.
        var error = Assert.ThrowsAsync<DomainException>(
            () => _handler.Handle(new AltaDeTramoCommand("RN99990040", Superficie.Pavimentada, 0m, 12.3456m)));

        Assert.That(error!.Message, Does.Contain("hasta tres decimales"));
        Assert.That(_repository.Guardados, Is.Empty);
        Assert.That(_unidadDeTrabajo.Confirmaciones, Is.Zero);
    }
}
