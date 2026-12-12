using Tramos.Application.Tests.Dobles;
using Tramos.Domain;

namespace Tramos.Application.Tests;

[Category("Unitaria")]
public class MarcarBacheoReparadoTests
{
    private RepositorioDeBacheosFalso _bacheos = null!;
    private MarcarBacheoReparado _casoDeUso = null!;
    private Guid _id;

    [SetUp]
    public async Task PrepararAsync()
    {
        _bacheos = new RepositorioDeBacheosFalso();
        _casoDeUso = new MarcarBacheoReparado(_bacheos);
        var tramo = Tramo.Crear("RN99990020", Superficie.Pavimentada, 0m, 12.5m).Tramo!;
        _id = (await _bacheos.AgregarAsync(Bacheo.Crear(tramo, 4.25m, 3.75m).Bacheo!)).Bacheo.Id;
    }

    [Test]
    public async Task CA_5_1_Un_bacheo_detectado_queda_Reparado()
    {
        var resultado = await _casoDeUso.EjecutarAsync(_id);

        Assert.That(resultado, Is.TypeOf<ResultadoDeModificacionDeBacheo.Aceptado>());
        Assert.That(((ResultadoDeModificacionDeBacheo.Aceptado)resultado).Ficha.Bacheo.Estado, Is.EqualTo(EstadoDeBacheo.Reparado));
        Assert.That(_bacheos.Modificados, Has.Count.EqualTo(1));
    }

    [Test]
    public async Task CA_5_3_Marcarlo_otra_vez_incumple_las_reglas_y_no_se_guarda()
    {
        await _casoDeUso.EjecutarAsync(_id);

        var resultado = await _casoDeUso.EjecutarAsync(_id);

        Assert.That(resultado, Is.TypeOf<ResultadoDeModificacionDeBacheo.ReglasIncumplidas>());
        Assert.That(((ResultadoDeModificacionDeBacheo.ReglasIncumplidas)resultado).Motivos,
            Is.EqualTo(new[] { new MotivoDeRechazo("estado", "El bacheo ya está reparado.") }));
        Assert.That(_bacheos.Modificados, Has.Count.EqualTo(1));
    }

    [Test]
    public async Task Identificador_inexistente_no_se_encuentra() =>
        Assert.That(await _casoDeUso.EjecutarAsync(Guid.NewGuid()), Is.TypeOf<ResultadoDeModificacionDeBacheo.NoEncontrado>());
}
