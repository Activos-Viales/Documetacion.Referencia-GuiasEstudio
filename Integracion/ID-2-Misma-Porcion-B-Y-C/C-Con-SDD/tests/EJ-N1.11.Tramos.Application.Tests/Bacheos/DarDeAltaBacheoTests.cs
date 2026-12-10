using Tramos.Application.Tests.Dobles;
using Tramos.Domain;

namespace Tramos.Application.Tests;

[Category("Unitaria")]
public class DarDeAltaBacheoTests
{
    private RepositorioDeTramosFalso _tramos = null!;
    private RepositorioDeBacheosFalso _bacheos = null!;
    private DarDeAltaBacheo _casoDeUso = null!;

    [SetUp]
    public void Preparar()
    {
        _tramos = new RepositorioDeTramosFalso();
        _tramos.Agregados.Add(Tramo.Crear("RN99990020", Superficie.Pavimentada, 0m, 12.5m).Tramo!);
        _bacheos = new RepositorioDeBacheosFalso();
        _casoDeUso = new DarDeAltaBacheo(_tramos, _bacheos);
    }

    [Test]
    public async Task CA_1_1_Pedido_valido_se_acepta_y_se_guarda_el_bacheo()
    {
        var resultado = await _casoDeUso.EjecutarAsync(new PedidoDeAltaDeBacheo("RN99990020", 4.250m, 3.75m));

        Assert.That(resultado, Is.TypeOf<ResultadoDeAltaDeBacheo.Aceptado>());
        var ficha = ((ResultadoDeAltaDeBacheo.Aceptado)resultado).Ficha;
        Assert.Multiple(() =>
        {
            Assert.That(ficha.Bacheo.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(ficha.Bacheo.Tramo.Valor, Is.EqualTo("RN99990020"));
            Assert.That(ficha.Bacheo.Progresiva, Is.EqualTo(4.250m));
            Assert.That(ficha.Bacheo.Area, Is.EqualTo(3.75m));
            Assert.That(_bacheos.Agregados, Is.EqualTo(new[] { ficha.Bacheo }));
        });
    }

    [Test]
    public async Task CA_1_3_El_codigo_del_tramo_se_normaliza_antes_de_buscarlo()
    {
        var resultado = await _casoDeUso.EjecutarAsync(new PedidoDeAltaDeBacheo("  rn99990020 ", 4.250m, 3.75m));

        Assert.That(resultado, Is.TypeOf<ResultadoDeAltaDeBacheo.Aceptado>());
        Assert.That(_tramos.CodigoConsultado?.Valor, Is.EqualTo("RN99990020"));
        Assert.That(_bacheos.Agregados.Single().Tramo.Valor, Is.EqualTo("RN99990020"));
    }

    [Test]
    public async Task CA_1_4_El_bacheo_guardado_esta_Detectado()
    {
        await _casoDeUso.EjecutarAsync(new PedidoDeAltaDeBacheo("RN99990020", 4.250m, 3.75m));

        Assert.That(_bacheos.Agregados.Single().Estado, Is.EqualTo(EstadoDeBacheo.Detectado));
    }

    [Test]
    public async Task CA_2_2_Codigo_de_formato_invalido_es_tramo_inexistente_sin_consultar_el_repositorio()
    {
        var resultado = await _casoDeUso.EjecutarAsync(new PedidoDeAltaDeBacheo("RX12", 1m, 1m));

        Assert.That(resultado, Is.TypeOf<ResultadoDeAltaDeBacheo.ReglasIncumplidas>());
        Assert.That(((ResultadoDeAltaDeBacheo.ReglasIncumplidas)resultado).Motivos,
            Is.EqualTo(new[] { new MotivoDeRechazo("codigoTramo", "El tramo RX12 no existe.") }));
        Assert.That(_tramos.CodigoConsultado, Is.Null);
        Assert.That(_bacheos.Agregados, Is.Empty);
    }

    [Test]
    public async Task CA_2_2_Codigo_sin_tramo_se_rechaza()
    {
        var resultado = await _casoDeUso.EjecutarAsync(new PedidoDeAltaDeBacheo(" rn99990099", 1m, 1m));

        Assert.That(resultado, Is.TypeOf<ResultadoDeAltaDeBacheo.ReglasIncumplidas>());
        Assert.That(((ResultadoDeAltaDeBacheo.ReglasIncumplidas)resultado).Motivos,
            Is.EqualTo(new[] { new MotivoDeRechazo("codigoTramo", "El tramo RN99990099 no existe.") }));
        Assert.That(_bacheos.Agregados, Is.Empty);
    }

    [Test]
    public async Task CA_2_8_Tramo_inexistente_y_area_negativa_se_informan_juntos()
    {
        var resultado = await _casoDeUso.EjecutarAsync(new PedidoDeAltaDeBacheo("RN99990099", 1m, -1m));

        Assert.That(resultado, Is.TypeOf<ResultadoDeAltaDeBacheo.ReglasIncumplidas>());
        Assert.That(((ResultadoDeAltaDeBacheo.ReglasIncumplidas)resultado).Motivos, Is.EquivalentTo(new[]
        {
            new MotivoDeRechazo("codigoTramo", "El tramo RN99990099 no existe."),
            new MotivoDeRechazo("area", "El área debe ser mayor que cero."),
        }));
        Assert.That(_bacheos.Agregados, Is.Empty);
    }

    [Test]
    public async Task CA_2_8_Progresiva_fuera_y_area_negativa_se_informan_juntos()
    {
        var resultado = await _casoDeUso.EjecutarAsync(new PedidoDeAltaDeBacheo("RN99990020", 12.501m, -1m));

        Assert.That(resultado, Is.TypeOf<ResultadoDeAltaDeBacheo.ReglasIncumplidas>());
        Assert.That(((ResultadoDeAltaDeBacheo.ReglasIncumplidas)resultado).Motivos.Select(m => m.Campo),
            Is.EquivalentTo(new[] { "progresiva", "area" }));
        Assert.That(_bacheos.Agregados, Is.Empty);
    }

    [Test]
    public async Task CA_2_9_Con_errores_de_forma_las_reglas_no_se_evaluan()
    {
        var resultado = await _casoDeUso.EjecutarAsync(new PedidoDeAltaDeBacheo("RN99990020", 99m, null));

        Assert.That(resultado, Is.TypeOf<ResultadoDeAltaDeBacheo.MalFormado>());
        Assert.That(((ResultadoDeAltaDeBacheo.MalFormado)resultado).Motivos,
            Is.EqualTo(new[] { new MotivoDeRechazo("area", "El área es obligatoria.") }));
        Assert.That(_tramos.CodigoConsultado, Is.Null);
        Assert.That(_bacheos.Agregados, Is.Empty);
    }
}
