using Tramos.Application.Tests.Dobles;
using Tramos.Domain;

namespace Tramos.Application.Tests;

[Category("Unitaria")]
public class ConsultarTramosTests
{
    private RepositorioDeTramosFalso _tramos = null!;
    private ConsultarTramos _consulta = null!;
    private Tramo _guardado = null!;

    [SetUp]
    public async Task PrepararAsync()
    {
        _tramos = new RepositorioDeTramosFalso();
        _consulta = new ConsultarTramos(_tramos);
        _guardado = Tramo.Crear("RN99990040", Superficie.Pavimentada, 12.350m, 18.900m).Tramo!;
        await _tramos.AgregarAsync(_guardado);
    }

    [Test]
    public async Task Por_identificador_existente_devuelve_el_tramo()
    {
        Assert.That(await _consulta.ObtenerAsync(_guardado.Id), Is.SameAs(_guardado));
    }

    [Test]
    public async Task Por_identificador_inexistente_devuelve_nulo()
    {
        Assert.That(await _consulta.ObtenerAsync(Guid.NewGuid()), Is.Null);
    }

    [Test]
    public async Task Por_ruta_normaliza_el_codigo_antes_de_consultar()
    {
        var tramos = await _consulta.ListarDeRutaAsync(" rn9999 ");

        Assert.That(_tramos.RutaConsultada?.Valor, Is.EqualTo("RN9999"));
        Assert.That(tramos, Is.EqualTo(new[] { _guardado }));
    }

    [TestCase("XX")]
    [TestCase("RN12")]
    [TestCase("")]
    public async Task Por_ruta_con_codigo_invalido_devuelve_lista_vacia_sin_consultar(string codigo)
    {
        var tramos = await _consulta.ListarDeRutaAsync(codigo);

        Assert.That(tramos, Is.Empty);
        Assert.That(_tramos.RutaConsultada, Is.Null);
    }

    [TestCase("RN99990020")]
    [TestCase("  rn99990020 ")]
    public async Task CA_3_7_Por_codigo_normaliza_y_devuelve_el_tramo(string codigo)
    {
        var tramo = Tramo.Crear("RN99990020", Superficie.Pavimentada, 0m, 12.500m).Tramo!;
        await _tramos.AgregarAsync(tramo);

        Assert.That(await _consulta.ObtenerPorCodigoAsync(codigo), Is.SameAs(tramo));
        Assert.That(_tramos.CodigoConsultado?.Valor, Is.EqualTo("RN99990020"));
    }

    [Test]
    public async Task CA_3_8_Por_codigo_sin_tramo_devuelve_nulo()
    {
        Assert.That(await _consulta.ObtenerPorCodigoAsync("RN99990099"), Is.Null);
        Assert.That(_tramos.CodigoConsultado?.Valor, Is.EqualTo("RN99990099"));
    }

    [TestCase("RX12")]
    [TestCase("RN9999002")]
    [TestCase("")]
    [TestCase(null)]
    public async Task CA_3_8_Por_codigo_con_formato_invalido_devuelve_nulo_sin_consultar(string? codigo)
    {
        Assert.That(await _consulta.ObtenerPorCodigoAsync(codigo), Is.Null);
        Assert.That(_tramos.CodigoConsultado, Is.Null);
    }
}
