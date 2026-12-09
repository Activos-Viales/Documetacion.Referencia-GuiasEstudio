using Npgsql;
using static Tramos.Bloques.Tests.BaseDeLaPrueba;

namespace Tramos.Bloques.Tests;

/// <summary>
/// Los límites de la cuenta del técnico (tramos_tecnico, en el rol tramos_qgis), la que usa QGIS: de un tramo existente
/// cambia la línea, la ruta y el código, y nada más. No borra, no da de baja, no firma por otro, no carga bacheos y no
/// apaga la regla de la provincia. Cada intento va en una transacción que se deshace siempre.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class LaCuentaDeTecnicoTests
{
    private string _tecnico = "";

    [OneTimeSetUp]
    public async Task UnTramoDeLaAplicacion()
    {
        _tecnico = Conexion(Tecnico);
        await DarDeAltaAsync(Conexion(App), "ana.carga", "RN99990210", 40m, 44m);
    }

    [TestCase("""DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990210'""", TestName = "No_borra_un_tramo")]
    [TestCase("""UPDATE "Tramos" SET "DadoDeBaja" = true WHERE "Codigo" = 'RN99990210'""", TestName = "No_da_de_baja")]
    [TestCase("""UPDATE "Tramos" SET "Superficie" = 2 WHERE "Codigo" = 'RN99990210'""", TestName = "No_cambia_la_superficie")]
    [TestCase("""UPDATE "Tramos" SET "AutorDeLaModificacion" = 'ana.carga' WHERE "Codigo" = 'RN99990210'""", TestName = "No_firma_por_otro")]
    [TestCase("""INSERT INTO "Bacheos" ("Id", "TramoId", "ProgresivaKm", "AreaM2", "Estado") SELECT gen_random_uuid(), "Id", 41, 2, 1 FROM "Tramos" WHERE "Codigo" = 'RN99990210'""", TestName = "No_carga_bacheos")]
    [TestCase("""ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Provincia" """, TestName = "No_apaga_la_regla_de_la_provincia")]
    public async Task La_base_rechaza_con_42501(string orden)
    {
        var error = await IntentarAsync(_tecnico, orden);
        Assert.That(error?.SqlState, Is.EqualTo(PostgresErrorCodes.InsufficientPrivilege)); // 42501
    }
}
