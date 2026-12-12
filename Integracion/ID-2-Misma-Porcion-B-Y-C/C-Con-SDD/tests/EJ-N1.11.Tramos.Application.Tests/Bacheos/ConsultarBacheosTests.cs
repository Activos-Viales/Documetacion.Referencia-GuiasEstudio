using Tramos.Application.Tests.Dobles;
using Tramos.Domain;

namespace Tramos.Application.Tests;

[Category("Unitaria")]
public class ConsultarBacheosTests
{
    private RepositorioDeTramosFalso _tramos = null!;
    private RepositorioDeBacheosFalso _bacheos = null!;
    private ConsultarBacheos _consulta = null!;

    [SetUp]
    public void Preparar()
    {
        _tramos = new RepositorioDeTramosFalso();
        _tramos.CodigosExistentes.Add("RN99990020");
        _bacheos = new RepositorioDeBacheosFalso();
        _consulta = new ConsultarBacheos(_tramos, _bacheos);
    }

    [Test]
    public async Task CA_3_5_Codigo_de_formato_invalido_devuelve_nulo_sin_consultar()
    {
        Assert.That(await _consulta.ListarDeTramoAsync("RX12"), Is.Null);
        Assert.That(_tramos.FueConsultado, Is.False);
    }

    [Test]
    public async Task CA_3_5_Codigo_sin_tramo_devuelve_nulo() =>
        Assert.That(await _consulta.ListarDeTramoAsync("RN99990099"), Is.Null);

    [Test]
    public async Task CA_3_5_El_codigo_se_normaliza_y_devuelve_los_bacheos_del_tramo()
    {
        var tramo = Tramo.Crear("RN99990020", Superficie.Pavimentada, 0m, 12.5m).Tramo!;
        var ficha = await _bacheos.AgregarAsync(Bacheo.Crear(tramo, 4.25m, 3.75m).Bacheo!);

        Assert.That(await _consulta.ListarDeTramoAsync("  rn99990020 "), Is.EqualTo(new[] { ficha }));
    }

    [Test]
    public async Task CA_3_5_Un_tramo_sin_bacheos_devuelve_lista_vacia()
    {
        var lista = await _consulta.ListarDeTramoAsync("  rn99990020 ");

        Assert.That(lista, Is.Not.Null.And.Empty);
    }

    [Test]
    public async Task Identificador_inexistente_devuelve_nulo() =>
        Assert.That(await _consulta.ObtenerAsync(Guid.NewGuid()), Is.Null);
}
