using Tramos.Application.Abstractions;
using Tramos.Application.Bacheos;
using Tramos.Infrastructure.Datos;

namespace Tramos.Tests;

/// <summary>Los casos de uso, sin modelo y sin herramientas: las reglas se prueban solas.</summary>
public class CasosDeUsoTests
{
    private static RegistrarBacheo Registrar(BacheosEnMemoria bacheos, string usuario = "carga.ejemplo", NivelDeAcceso nivel = NivelDeAcceso.Carga) =>
        new(new TramosEnMemoria(), bacheos, new UsuarioFijo(usuario, nivel), new RelojFijo());

    [Test]
    public async Task Listar_DevuelveSoloLosDetectadosDelTramo()
    {
        var r = await new ListarBacheosAbiertos(new TramosEnMemoria(), new BacheosEnMemoria()).EjecutarAsync("RN99990020");

        var encontrado = (ResultadoDeLaConsulta.Encontrado)r;
        Assert.That(encontrado.Abiertos.Select(b => b.ProgresivaKm), Is.EqualTo(new[] { 3.25m, 7.40m }));
    }

    [Test]
    public async Task Listar_UnTramoQueNoExiste_LoDice()
    {
        var r = await new ListarBacheosAbiertos(new TramosEnMemoria(), new BacheosEnMemoria()).EjecutarAsync("RN99990099");

        Assert.That(r, Is.TypeOf<ResultadoDeLaConsulta.TramoInexistente>());
    }

    [Test]
    public async Task Registrar_ElAutorYLaFecha_SalenDelUsuarioYDelReloj()
    {
        var bacheos = new BacheosEnMemoria();

        var r = (ResultadoDelRegistro.Registrado)await Registrar(bacheos).EjecutarAsync("RN99990020", 3.2m, 0.60m);

        Assert.That((r.AutorAlta, r.FechaAlta, r.Estado), Is.EqualTo(("carga.ejemplo", RelojFijo.Ahora, "Detectado")));
        Assert.That(await bacheos.ListarPorTramoAsync("RN99990020"), Has.Count.EqualTo(4));
    }

    [Test]
    public async Task Registrar_ConUsuarioDeConsulta_SeRechazaYNoGuarda()
    {
        var bacheos = new BacheosEnMemoria();

        var r = await Registrar(bacheos, "consulta.ejemplo", NivelDeAcceso.Consulta).EjecutarAsync("RN99990020", 3.2m, 0.60m);

        Assert.That(r, Is.TypeOf<ResultadoDelRegistro.Rechazado>());
        Assert.That(await bacheos.ListarPorTramoAsync("RN99990020"), Has.Count.EqualTo(3));
    }

    [Test]
    public async Task Preparar_FueraDelTramo_SeRechazaConLaReglaDelDominio()
    {
        var r = await Registrar(new BacheosEnMemoria()).PrepararAsync("RN99990020", 13m, 0.5m);

        Assert.That(((ResultadoDelRegistro.Rechazado)r).Motivo, Does.Contain("dentro del tramo"));
    }
}
