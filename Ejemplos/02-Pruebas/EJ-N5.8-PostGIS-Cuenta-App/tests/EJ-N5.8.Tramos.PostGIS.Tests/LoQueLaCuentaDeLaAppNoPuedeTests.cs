using Npgsql;
using static Tramos.PostGIS.Tests.BaseDeLaPrueba;

namespace Tramos.PostGIS.Tests;

/// <summary>
/// Lo que la cuenta de la aplicación no puede hacer en la base, aunque el código lo intente: borrar, apagar el
/// disparador de la fecha y del autor, o actuar como la dueña de las tablas. Cada intento va en su transacción, que se
/// deshace siempre: si la cuenta pudiera, la prueba falla y la base no queda cambiada.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class LoQueLaCuentaDeLaAppNoPuedeTests
{
    private string _conexion = "";

    [OneTimeSetUp]
    public async Task LeerLaConexionYDarDeAltaUnTramo()
    {
        _conexion = Conexion();
        await DarDeAltaAsync(_conexion, "ana.carga", "RN99990070", 0m, 6m);
    }

    [TestCase("""DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990070'""", TestName = "No_borra_un_tramo")]
    [TestCase("""DELETE FROM "Bacheos" """, TestName = "No_borra_bacheos")]
    [TestCase("""ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Trazabilidad" """, TestName = "No_apaga_el_disparador_de_la_fecha_y_del_autor")]
    [TestCase("""SET ROLE tramos_duenio""", TestName = "No_actua_como_la_duenia_de_las_tablas")]
    public async Task La_base_rechaza_con_42501(string orden)
    {
        await using var c = await AbrirAsync(_conexion);
        await using var transaccion = await c.BeginTransactionAsync();
        await using var cmd = new NpgsqlCommand(orden, c, transaccion);

        try
        {
            var error = Assert.ThrowsAsync<PostgresException>(async () =>
                Linea($"{orden.Trim()} → la base lo aceptó: {await cmd.ExecuteNonQueryAsync()} filas (se deshace)"));
            if (error is not null)
                Linea($"{orden.Trim()} → SqlState {error.SqlState}: {error.MessageText}");

            Assert.That(error?.SqlState, Is.EqualTo(PostgresErrorCodes.InsufficientPrivilege)); // 42501
        }
        finally
        {
            // También cuando la base acepta y la aserción falla: el intento no se confirma nunca.
            await transaccion.RollbackAsync();
        }
    }
}
