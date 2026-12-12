using Tramos.Application.Lectura;
using Tramos.Domain;

namespace Tramos.Application.Tests;

/// <summary>La consulta por Id, sin base: devuelve el modelo de lectura, copiado a mano de la entidad.</summary>
public class ObtenerTramoPorIdHandlerTests
{
    [Test]
    public async Task Devuelve_el_modelo_de_lectura_con_los_datos_de_la_entidad()
    {
        var repositorio = new FakeTramoRepository();
        var tramo = Tramo.Crear(CodigoDeTramo.Crear("RN99990020"), Superficie.Pavimentada, 0m, 12.5m);
        repositorio.Guardados.Add(tramo);

        var dto = await new ObtenerTramoPorIdHandler(repositorio).Handle(new ObtenerTramoPorIdQuery(tramo.Id));

        Assert.That(dto, Is.EqualTo(new TramoDto(tramo.Id, "RN99990020", Superficie.Pavimentada, 0m, 12.5m)));
    }

    [Test]
    public async Task Un_id_que_no_existe_devuelve_null()
    {
        var dto = await new ObtenerTramoPorIdHandler(new FakeTramoRepository())
            .Handle(new ObtenerTramoPorIdQuery(Guid.NewGuid()));

        Assert.That(dto, Is.Null);
    }
}
