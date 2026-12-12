using Microsoft.EntityFrameworkCore;
using Tramos.Domain;

namespace Tramos.Infrastructure.Tests.Persistencia;

/// <summary>
/// El registro de escritura (constitución VII): el único punto que asigna fecha y autor, probado contra PostGIS real.
/// </summary>
[Category("Integracion")]
public class RegistroDeEscrituraTests
{
    [SetUp]
    public async Task PrepararAsync()
    {
        await BaseDePruebas.VaciarAsync();
        await BaseDePruebas.AgregarRutasAsync("RN9999");
    }

    [Test]
    public async Task Al_guardar_un_tramo_se_registran_la_hora_del_reloj_y_el_autor()
    {
        var hora = new DateTimeOffset(2026, 12, 9, 13, 45, 30, TimeSpan.Zero);
        var tramo = NuevoTramo("RN99990040");

        await using (var contexto = BaseDePruebas.CrearContexto("ana.carga", new RelojFijo(hora)))
        {
            contexto.Add(tramo);
            await contexto.SaveChangesAsync();
        }

        await using var lectura = BaseDePruebas.CrearContexto();
        var guardado = await lectura.Set<Tramo>().SingleAsync();
        var entrada = lectura.Entry(guardado);
        Assert.Multiple(() =>
        {
            Assert.That(entrada.Property<DateTimeOffset>("FechaAlta").CurrentValue, Is.EqualTo(hora));
            Assert.That(entrada.Property<string>("AutorAlta").CurrentValue, Is.EqualTo("ana.carga"));
        });
    }

    [TestCase("")]
    [TestCase("   ")]
    public async Task Sin_autor_no_se_guarda_nada(string autor)
    {
        await using var contexto = BaseDePruebas.CrearContexto(autor);
        contexto.Add(NuevoTramo("RN99990040"));

        Assert.ThrowsAsync<InvalidOperationException>(() => contexto.SaveChangesAsync());
        Assert.That(await BaseDePruebas.ContarTramosAsync(), Is.Zero);
    }

    internal static Tramo NuevoTramo(string codigo) =>
        Tramo.Crear(codigo, Superficie.Pavimentada, 12.350m, 18.900m).Tramo
        ?? throw new InvalidOperationException("Los datos de la prueba deberían formar un tramo válido.");
}
