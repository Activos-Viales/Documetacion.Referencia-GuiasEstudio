using Tramos.Application.Tests.Dobles;
using Tramos.Domain;

namespace Tramos.Application.Tests;

[Category("Unitaria")]
public class CorregirAreaDeBacheoTests
{
    private RepositorioDeBacheosFalso _bacheos = null!;
    private CorregirAreaDeBacheo _casoDeUso = null!;
    private Guid _id;

    [SetUp]
    public async Task PrepararAsync()
    {
        _bacheos = new RepositorioDeBacheosFalso();
        _casoDeUso = new CorregirAreaDeBacheo(_bacheos);
        var tramo = Tramo.Crear("RN99990020", Superficie.Pavimentada, 0m, 12.5m).Tramo!;
        _id = (await _bacheos.AgregarAsync(Bacheo.Crear(tramo, 4.25m, 3.75m).Bacheo!)).Bacheo.Id;
    }

    [Test]
    public async Task CA_4_1_Correccion_valida_se_acepta_con_el_area_nueva()
    {
        var resultado = await _casoDeUso.EjecutarAsync(_id, new PedidoDeCorreccionDeArea(4.10m));

        Assert.That(resultado, Is.TypeOf<ResultadoDeModificacionDeBacheo.Aceptado>());
        var ficha = ((ResultadoDeModificacionDeBacheo.Aceptado)resultado).Ficha;
        Assert.That(ficha.Bacheo.Area, Is.EqualTo(4.10m));
        Assert.That(ficha.Bacheo.Estado, Is.EqualTo(EstadoDeBacheo.Detectado));
        Assert.That(_bacheos.Modificados, Has.Count.EqualTo(1));
    }

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(10000000)]
    public async Task CA_4_3_Area_invalida_incumple_las_reglas_y_no_se_guarda(decimal area)
    {
        var resultado = await _casoDeUso.EjecutarAsync(_id, new PedidoDeCorreccionDeArea(area));

        Assert.That(resultado, Is.TypeOf<ResultadoDeModificacionDeBacheo.ReglasIncumplidas>());
        Assert.That(((ResultadoDeModificacionDeBacheo.ReglasIncumplidas)resultado).Motivos.Select(m => m.Campo),
            Is.EqualTo(new[] { "area" }));
        Assert.That(_bacheos.Modificados, Is.Empty);
        Assert.That((await _bacheos.ObtenerAsync(_id))!.Bacheo.Area, Is.EqualTo(3.75m));
    }

    [Test]
    public async Task CA_4_3_Area_con_mas_de_dos_decimales_esta_mal_formada_sin_llegar_al_repositorio()
    {
        var resultado = await _casoDeUso.EjecutarAsync(_id, new PedidoDeCorreccionDeArea(3.755m));

        Assert.That(resultado, Is.TypeOf<ResultadoDeModificacionDeBacheo.MalFormado>());
        Assert.That(_bacheos.SePidioModificar, Is.False);
    }

    [Test]
    public async Task Identificador_inexistente_no_se_encuentra()
    {
        var resultado = await _casoDeUso.EjecutarAsync(Guid.NewGuid(), new PedidoDeCorreccionDeArea(4.10m));

        Assert.That(resultado, Is.TypeOf<ResultadoDeModificacionDeBacheo.NoEncontrado>());
    }

    [Test]
    public async Task Con_forma_invalida_e_identificador_inexistente_gana_la_forma()
    {
        var resultado = await _casoDeUso.EjecutarAsync(Guid.NewGuid(), new PedidoDeCorreccionDeArea(null));

        Assert.That(resultado, Is.TypeOf<ResultadoDeModificacionDeBacheo.MalFormado>());
        Assert.That(_bacheos.SePidioModificar, Is.False);
    }
}
