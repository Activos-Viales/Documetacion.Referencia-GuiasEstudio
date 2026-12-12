using Npgsql;
using static Tramos.Bloques.Tests.BaseDeLaPrueba;

namespace Tramos.Bloques.Tests;

/// <summary>
/// El código repetido. Desde la aplicación lo frena el caso de uso del alta, antes de llegar a la base (EJ-N3.15). QGIS no
/// pasa por la aplicación: lo frena el índice único de la base sobre "Codigo", con 23505. Los tramos RN99990020 y
/// RN99990030 son los del conjunto de ejemplo (60-tramos.sql de EJ-N9.4). QGIS manda el autor que tenga el formulario
/// ('qgis'); la base lo reemplaza por la cuenta del técnico.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class ElCodigoRepetidoTests
{
    [TestCase("""INSERT INTO "Tramos" ("Id", "Codigo", "RutaCodigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "AutorDelAlta", "AutorDeLaModificacion") VALUES (gen_random_uuid(), 'RN99990020', 'RN9999', 1, 60, 61, 'qgis', 'qgis')""", TestName = "QGIS_no_da_de_alta_un_codigo_que_ya_existe")]
    [TestCase("""UPDATE "Tramos" SET "Codigo" = 'RN99990020' WHERE "Codigo" = 'RN99990030'""", TestName = "QGIS_no_le_pone_a_un_tramo_el_codigo_de_otro")]
    public async Task La_base_rechaza_con_23505(string orden)
    {
        var error = await IntentarAsync(Conexion(Tecnico), orden);
        Assert.That(error?.SqlState, Is.EqualTo(PostgresErrorCodes.UniqueViolation)); // 23505
    }
}
