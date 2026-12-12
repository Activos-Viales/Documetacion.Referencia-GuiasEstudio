using Npgsql;

namespace Tramos.Infrastructure.Tests.Persistencia;

/// <summary>El tramo del bacheo también lo exige la base (<c>fk_bacheos_tramos</c>, constitución V, 002 R-05).</summary>
[Category("Integracion")]
public class ClaveForaneaDeTramoTests
{
    private const string Insertar =
        "INSERT INTO bacheos (id, tramo_codigo, progresiva, area, estado, fecha_alta, autor_alta) " +
        "VALUES (@id, @tramo, 1, 1, 'Detectado', now(), 'prueba.autor')";

    [SetUp]
    public async Task PrepararAsync()
    {
        await BaseDePruebas.VaciarAsync();
        await RegistroDeModificacionTests.AgregarTramoAsync();
    }

    [Test]
    public async Task Un_bacheo_de_un_tramo_inexistente_no_se_guarda_aunque_se_saltee_el_caso_de_uso()
    {
        var error = Assert.ThrowsAsync<PostgresException>(() => BaseDePruebas.EjecutarAsync(Insertar,
            new NpgsqlParameter("id", Guid.NewGuid()), new NpgsqlParameter("tramo", "RN99990099")));

        Assert.That(error!.SqlState, Is.EqualTo(PostgresErrorCodes.ForeignKeyViolation));
        Assert.That(error.ConstraintName, Is.EqualTo("fk_bacheos_tramos"));
        Assert.That(await BaseDePruebas.ContarBacheosAsync(), Is.Zero);
    }

    [Test]
    public async Task Un_bacheo_de_un_tramo_existente_se_guarda()
    {
        await BaseDePruebas.EjecutarAsync(Insertar,
            new NpgsqlParameter("id", Guid.NewGuid()), new NpgsqlParameter("tramo", "RN99990020"));

        Assert.That(await BaseDePruebas.ContarBacheosAsync(), Is.EqualTo(1));
    }
}
