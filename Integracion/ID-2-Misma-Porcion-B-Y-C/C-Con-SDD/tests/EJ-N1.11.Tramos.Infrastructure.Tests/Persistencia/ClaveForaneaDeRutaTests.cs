using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tramos.Domain;
using Tramos.Infrastructure.Persistencia;

namespace Tramos.Infrastructure.Tests.Persistencia;

/// <summary>La ruta existente también la exige la base (<c>fk_tramos_rutas</c>, constitución V).</summary>
[Category("Integracion")]
public class ClaveForaneaDeRutaTests
{
    [SetUp]
    public async Task PrepararAsync()
    {
        await BaseDePruebas.VaciarAsync();
        await BaseDePruebas.AgregarRutasAsync("RN9999");
    }

    [Test]
    public async Task Un_tramo_de_una_ruta_inexistente_no_se_guarda_aunque_se_saltee_el_caso_de_uso()
    {
        await using var contexto = BaseDePruebas.CrearContexto();
        contexto.Add(RegistroDeEscrituraTests.NuevoTramo("RN12340010"));

        var error = Assert.ThrowsAsync<DbUpdateException>(() => contexto.SaveChangesAsync());

        var postgres = error!.InnerException as PostgresException;
        Assert.That(postgres?.SqlState, Is.EqualTo(PostgresErrorCodes.ForeignKeyViolation));
        Assert.That(postgres?.ConstraintName, Is.EqualTo("fk_tramos_rutas"));
        Assert.That(await BaseDePruebas.ContarTramosAsync(), Is.Zero);
    }

    [TestCase("RN9999", true)]
    [TestCase("RN1234", false)]
    public async Task ExisteAsync_responde_segun_la_tabla_de_rutas(string codigo, bool existe)
    {
        await using var contexto = BaseDePruebas.CrearContexto();
        CodigoDeRuta.TryCrear(codigo, out var ruta);

        Assert.That(await new RepositorioDeRutas(contexto).ExisteAsync(ruta!), Is.EqualTo(existe));
    }
}
