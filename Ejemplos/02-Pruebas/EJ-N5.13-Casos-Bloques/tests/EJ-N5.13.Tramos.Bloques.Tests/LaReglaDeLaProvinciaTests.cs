using Npgsql;
using static Tramos.Bloques.Tests.BaseDeLaPrueba;

namespace Tramos.Bloques.Tests;

/// <summary>
/// La regla de la provincia vive en la base (el disparador "TR_Tramos_Provincia" de EJ-N9.5): una línea que no queda
/// entera dentro del límite no se guarda, venga de QGIS o de la aplicación. La base la rechaza con 23514. La línea que
/// queda adentro entra: es la corrección de QgisYLaAplicacionConvivenTests.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class LaReglaDeLaProvinciaTests
{
    [TestCase(Tecnico, $"""UPDATE "Tramos" SET "Geometria" = {LineaQueSale} WHERE "Codigo" = 'RN99990030'""", TestName = "QGIS_no_mueve_una_linea_afuera")]
    [TestCase(Tecnico, $"""INSERT INTO "Tramos" ("Id", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "Geometria", "AutorDelAlta", "AutorDeLaModificacion") VALUES (gen_random_uuid(), 2, 0, 3, {LineaQueSale}, 'qgis', 'qgis')""", TestName = "QGIS_no_dibuja_un_tramo_afuera")]
    [TestCase(App, $"""INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo", "AutorDelAlta", "AutorDeLaModificacion", "Geometria") VALUES (gen_random_uuid(), 'RH00010410', 1, 0, 5, 'RH0001', 'ana.carga', 'ana.carga', {LineaQueSale})""", TestName = "La_aplicacion_no_da_de_alta_un_tramo_afuera")]
    public async Task La_base_rechaza_con_23514(string cuenta, string orden)
    {
        var error = await IntentarAsync(Conexion(cuenta), orden);
        Assert.That(error?.SqlState, Is.EqualTo(PostgresErrorCodes.CheckViolation)); // 23514
    }
}
