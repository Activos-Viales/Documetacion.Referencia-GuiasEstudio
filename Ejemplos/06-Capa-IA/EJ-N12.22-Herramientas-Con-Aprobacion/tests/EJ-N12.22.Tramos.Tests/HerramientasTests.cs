using Microsoft.Extensions.AI;
using Tramos.Application.Abstractions;
using Tramos.Application.Bacheos;
using Tramos.Infrastructure.AI;
using Tramos.Infrastructure.Datos;

namespace Tramos.Tests;

/// <summary>Qué herramientas ve el modelo y qué argumentos tienen. Sin modelo: se mira lo que se le ofrece.</summary>
public class HerramientasTests
{
    private static IList<AITool> Ofrecidas(NivelDeAcceso nivel, bool conTextoAjeno = false)
    {
        var usuario = new UsuarioFijo(nivel == NivelDeAcceso.Carga ? "carga.ejemplo" : "consulta.ejemplo", nivel);
        var tramos = new TramosEnMemoria();
        var bacheos = new BacheosEnMemoria();
        var herramientas = new HerramientasDelInspector(new ListarBacheosAbiertos(tramos, bacheos),
            new RegistrarBacheo(tramos, bacheos, usuario, new RelojFijo()), usuario);
        return herramientas.Crear(new Conversacion { ConTextoAjeno = conTextoAjeno });
    }

    private static string[] Argumentos(AITool herramienta) =>
        ((AIFunction)herramienta).JsonSchema.GetProperty("properties").EnumerateObject().Select(p => p.Name).ToArray();

    [Test]
    public void Carga_VeLasDos_YLaDeEscrituraPideAprobacion()
    {
        var h = Ofrecidas(NivelDeAcceso.Carga);

        Assert.That(h.Select(x => x.Name), Is.EqualTo(new[] { HerramientasDelInspector.Consultar, HerramientasDelInspector.Anotar }));
        Assert.That(h[0], Is.Not.InstanceOf<ApprovalRequiredAIFunction>());
        Assert.That(h[1], Is.InstanceOf<ApprovalRequiredAIFunction>());
    }

    [Test]
    public void Consulta_VeSoloLaDeLectura() =>
        Assert.That(Ofrecidas(NivelDeAcceso.Consulta).Select(x => x.Name), Is.EqualTo(new[] { HerramientasDelInspector.Consultar }));

    [Test]
    public void ConTextoAjeno_NoSeOfreceLaDeEscritura() =>
        Assert.That(Ofrecidas(NivelDeAcceso.Carga, conTextoAjeno: true).Select(x => x.Name),
            Is.EqualTo(new[] { HerramientasDelInspector.Consultar }));

    [Test]
    public void Anotar_NoTieneArgumentoDeTramoNiDeAutorNiDeFecha() =>
        Assert.That(Argumentos(Ofrecidas(NivelDeAcceso.Carga)[1]), Is.EquivalentTo(new[] { "progresivaKm", "areaM2" }));

    [Test]
    public void Consultar_SoloRecibeElTramo() =>
        Assert.That(Argumentos(Ofrecidas(NivelDeAcceso.Carga)[0]), Is.EqualTo(new[] { "codigoDeTramo" }));
}
