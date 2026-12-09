using Tramos.Application.Abstractions;
using Tramos.Application.Bacheos;
using Tramos.Infrastructure.Datos;

namespace Tramos.Tests;

/// <summary>
/// Las reglas del caso de uso, sin modelo y sin IChatClient: el extractor es un doble que devuelve
/// la propuesta que le damos.
/// </summary>
public class ProponerBacheoDesdeTextoTests
{
    private sealed class ExtractorFijo(PropuestaDeBacheo? propuesta) : IExtractorDeBacheo
    {
        public Task<PropuestaDeBacheo?> ExtraerAsync(string texto, CancellationToken cancellationToken = default) =>
            Task.FromResult(propuesta);
    }

    private static Task<ResultadoDeLaPropuesta> Proponer(string texto, PropuestaDeBacheo? propuesta) =>
        new ProponerBacheoDesdeTexto(new ExtractorFijo(propuesta), new TramosEnMemoria()).EjecutarAsync(texto);

    [Test]
    public async Task Completa_Y_Valida_QuedaLista()
    {
        var r = await Proponer("Anotá un bacheo de 0,60 m² en el km 3,2 del tramo RN99990020.",
            new PropuestaDeBacheo("RN99990020", 3.2m, 0.60m));

        Assert.That(r, Is.EqualTo(new ResultadoDeLaPropuesta.Lista("RN99990020", 3.2m, 0.60m, "Detectado")));
    }

    [Test]
    public async Task UnDatoQueElTextoNoDice_SePide()
    {
        var r = await Proponer("Anotá un bacheo en el km 3,2 del tramo RN99990020. No medí el área.",
            new PropuestaDeBacheo("RN99990020", 3.2m, 1.0m));

        Assert.That(r, Is.TypeOf<ResultadoDeLaPropuesta.Faltan>());
        Assert.That(((ResultadoDeLaPropuesta.Faltan)r).Datos, Is.EqualTo(new[] { "área" }));
    }

    [Test]
    public async Task UnDatoEnNull_SePide()
    {
        var r = await Proponer("Anotá un bacheo de 0,60 m² en el km 3,2.", new PropuestaDeBacheo(null, 3.2m, 0.60m));

        Assert.That(((ResultadoDeLaPropuesta.Faltan)r).Datos, Is.EqualTo(new[] { "tramo" }));
    }

    [Test]
    public async Task FueraDelTramo_LaReglaDelDominioLaRechaza()
    {
        var r = await Proponer("Anotá un bacheo de 0,5 m² en el km 13 del tramo RN99990020.",
            new PropuestaDeBacheo("RN99990020", 13m, 0.5m));

        Assert.That(r, Is.TypeOf<ResultadoDeLaPropuesta.Rechazada>());
        Assert.That(((ResultadoDeLaPropuesta.Rechazada)r).Motivo, Does.StartWith("El bacheo tiene que estar dentro del tramo"));
    }

    [Test]
    public async Task TramoQueNoExiste_SeRechaza()
    {
        var r = await Proponer("Anotá un bacheo de 0,5 m² en el km 3 del tramo RN99990099.",
            new PropuestaDeBacheo("RN99990099", 3m, 0.5m));

        Assert.That(r, Is.EqualTo(new ResultadoDeLaPropuesta.Rechazada("El tramo RN99990099 no existe.")));
    }

    [Test]
    public async Task SinInterpretacion_QuedaElFormulario()
    {
        var r = await Proponer("hola", null);

        Assert.That(r, Is.TypeOf<ResultadoDeLaPropuesta.SinInterpretacion>());
    }
}
