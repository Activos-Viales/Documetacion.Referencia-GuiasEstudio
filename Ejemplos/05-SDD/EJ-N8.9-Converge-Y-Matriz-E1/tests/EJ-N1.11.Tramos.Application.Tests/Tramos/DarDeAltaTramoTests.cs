using Tramos.Application.Tests.Dobles;
using Tramos.Domain;

namespace Tramos.Application.Tests;

[Category("Unitaria")]
public class DarDeAltaTramoTests
{
    private RepositorioDeTramosFalso _tramos = null!;
    private RepositorioDeRutasFalso _rutas = null!;
    private DarDeAltaTramo _casoDeUso = null!;

    [SetUp]
    public void Preparar()
    {
        _tramos = new RepositorioDeTramosFalso();
        _rutas = new RepositorioDeRutasFalso("RN9999");
        _casoDeUso = new DarDeAltaTramo(_tramos, _rutas);
    }

    [Test]
    public async Task CA_1_1_Pedido_valido_se_acepta_con_identificador_y_los_mismos_datos()
    {
        var resultado = await _casoDeUso.EjecutarAsync(new PedidoDeAlta("RN99990040", "Pavimentada", 12.350m, 18.900m));

        Assert.That(resultado, Is.TypeOf<ResultadoDeAlta.Aceptado>());
        var tramo = ((ResultadoDeAlta.Aceptado)resultado).Tramo;
        Assert.Multiple(() =>
        {
            Assert.That(tramo.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(tramo.Codigo.Valor, Is.EqualTo("RN99990040"));
            Assert.That(tramo.Ruta.Valor, Is.EqualTo("RN9999"));
            Assert.That(tramo.Superficie, Is.EqualTo(Superficie.Pavimentada));
            Assert.That(tramo.ProgresivaInicial, Is.EqualTo(12.350m));
            Assert.That(tramo.ProgresivaFinal, Is.EqualTo(18.900m));
            Assert.That(_tramos.Agregados, Is.EqualTo(new[] { tramo }));
        });
    }

    [Test]
    public async Task CA_2_7_Ruta_inexistente_codigo_repetido_y_progresivas_se_informan_todos_juntos()
    {
        _tramos.CodigosExistentes.Add("RN12340010");

        var resultado = await _casoDeUso.EjecutarAsync(new PedidoDeAlta(" rn12340010", "Pavimentada", -1m, 5.0001m));

        Assert.That(resultado, Is.TypeOf<ResultadoDeAlta.ReglasIncumplidas>());
        Assert.That(((ResultadoDeAlta.ReglasIncumplidas)resultado).Motivos, Is.EquivalentTo(new[]
        {
            new MotivoDeRechazo("codigo", "La ruta RN1234 no existe."),
            new MotivoDeRechazo("codigo", "Ya existe un tramo con el código RN12340010."),
            new MotivoDeRechazo("progresivaInicial", "Las progresivas no pueden ser negativas."),
            new MotivoDeRechazo("progresivaFinal", "Las progresivas admiten hasta tres decimales (precisión de un metro)."),
        }));
        Assert.That(_tramos.Agregados, Is.Empty);
    }

    [Test]
    public async Task CA_2_7_Con_codigo_de_formato_invalido_no_se_consultan_los_repositorios()
    {
        var resultado = await _casoDeUso.EjecutarAsync(new PedidoDeAlta("RX12", "Pavimentada", -1m, 5m));

        Assert.That(resultado, Is.TypeOf<ResultadoDeAlta.ReglasIncumplidas>());
        Assert.That(((ResultadoDeAlta.ReglasIncumplidas)resultado).Motivos.Select(m => m.Campo),
            Is.EquivalentTo(new[] { "codigo", "progresivaInicial" }));
        Assert.That(_rutas.FueConsultado, Is.False);
        Assert.That(_tramos.FueConsultado, Is.False);
        Assert.That(_tramos.Agregados, Is.Empty);
    }

    [Test]
    public async Task CA_2_12_Errores_de_forma_cortan_antes_de_evaluar_las_reglas()
    {
        var resultado = await _casoDeUso.EjecutarAsync(new PedidoDeAlta(null, "Asfalto", -1m, 5m));

        Assert.That(resultado, Is.TypeOf<ResultadoDeAlta.MalFormado>());
        Assert.That(((ResultadoDeAlta.MalFormado)resultado).Motivos.Select(m => m.Campo),
            Is.EqualTo(new[] { "codigo", "superficie" }));
        Assert.That(_rutas.FueConsultado, Is.False);
        Assert.That(_tramos.FueConsultado, Is.False);
        Assert.That(_tramos.Agregados, Is.Empty);
    }

    [Test]
    public async Task CA_2_10_Si_al_guardar_la_base_informa_codigo_duplicado_se_rechaza_como_codigo_existente()
    {
        _tramos.ResultadoAlGuardar = ResultadoDeGuardado.CodigoDuplicado;

        var resultado = await _casoDeUso.EjecutarAsync(new PedidoDeAlta("RN99990040", "Pavimentada", 12.350m, 18.900m));

        Assert.That(resultado, Is.TypeOf<ResultadoDeAlta.ReglasIncumplidas>());
        Assert.That(((ResultadoDeAlta.ReglasIncumplidas)resultado).Motivos, Is.EqualTo(new[]
        {
            new MotivoDeRechazo("codigo", "Ya existe un tramo con el código RN99990040."),
        }));
    }
}
