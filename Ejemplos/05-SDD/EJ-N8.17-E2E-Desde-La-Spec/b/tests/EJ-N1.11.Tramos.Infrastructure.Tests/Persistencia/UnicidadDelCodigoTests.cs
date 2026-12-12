using Tramos.Application;
using Tramos.Infrastructure.Persistencia;

namespace Tramos.Infrastructure.Tests.Persistencia;

/// <summary>La unicidad del código vive en la base (<c>ux_tramos_codigo</c>) y se cumple ante altas simultáneas.</summary>
[Category("Integracion")]
public class UnicidadDelCodigoTests
{
    [SetUp]
    public async Task PrepararAsync()
    {
        await BaseDePruebas.VaciarAsync();
        await BaseDePruebas.AgregarRutasAsync("RN9999");
    }

    [Test]
    public async Task CA_2_10_Dos_contextos_que_guardan_el_mismo_codigo_a_la_vez_dejan_una_sola_fila()
    {
        await using var primero = BaseDePruebas.CrearContexto("ana.carga");
        await using var segundo = BaseDePruebas.CrearContexto("carla.carga");

        // Ninguno de los dos consultó antes: los dos llegan a la base, que es la única que decide (R-07).
        var resultados = await Task.WhenAll(
            new RepositorioDeTramos(primero).AgregarAsync(RegistroDeEscrituraTests.NuevoTramo("RN99990040")),
            new RepositorioDeTramos(segundo).AgregarAsync(RegistroDeEscrituraTests.NuevoTramo("RN99990040")));

        Assert.That(resultados, Is.EquivalentTo(new[] { ResultadoDeGuardado.Guardado, ResultadoDeGuardado.CodigoDuplicado }));
        Assert.That(await BaseDePruebas.ContarTramosAsync(), Is.EqualTo(1));
    }

    [Test]
    public async Task Tras_un_duplicado_el_contexto_queda_sin_la_entrada_fallida()
    {
        await using (var antes = BaseDePruebas.CrearContexto())
            await new RepositorioDeTramos(antes).AgregarAsync(RegistroDeEscrituraTests.NuevoTramo("RN99990040"));

        await using var contexto = BaseDePruebas.CrearContexto();
        var repositorio = new RepositorioDeTramos(contexto);
        var duplicado = await repositorio.AgregarAsync(RegistroDeEscrituraTests.NuevoTramo("RN99990040"));
        var otro = await repositorio.AgregarAsync(RegistroDeEscrituraTests.NuevoTramo("RN99990050"));

        Assert.That(duplicado, Is.EqualTo(ResultadoDeGuardado.CodigoDuplicado));
        Assert.That(otro, Is.EqualTo(ResultadoDeGuardado.Guardado));
        Assert.That(await BaseDePruebas.ContarTramosAsync(), Is.EqualTo(2));
    }

    [Test]
    public async Task ExisteCodigo_responde_segun_lo_guardado()
    {
        await using var contexto = BaseDePruebas.CrearContexto();
        var repositorio = new RepositorioDeTramos(contexto);
        var tramo = RegistroDeEscrituraTests.NuevoTramo("RN99990040");

        Assert.That(await repositorio.ExisteCodigoAsync(tramo.Codigo), Is.False);
        await repositorio.AgregarAsync(tramo);
        Assert.That(await repositorio.ExisteCodigoAsync(tramo.Codigo), Is.True);
    }
}
