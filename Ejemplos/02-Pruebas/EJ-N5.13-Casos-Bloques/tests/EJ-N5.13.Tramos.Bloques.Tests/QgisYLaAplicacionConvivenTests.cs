using Npgsql;
using static Tramos.Bloques.Tests.BaseDeLaPrueba;

namespace Tramos.Bloques.Tests;

/// <summary>
/// QGIS y la aplicación escriben en la misma tabla. La escritura de QGIS se simula con la cuenta del técnico, por SQL:
/// es la misma cuenta y la misma orden que manda QGIS al guardar la línea (EJ-N9.4 y EJ-N9.5 lo muestran en QGIS).
/// La corrección del técnico queda firmada con su cuenta, y la aplicación no la puede pisar.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class QgisYLaAplicacionConvivenTests
{
    private const string Codigo = "RN99990310";
    private string _app = "";
    private string _tecnico = "";

    [OneTimeSetUp]
    public async Task LaAplicacionDaDeAltaYElTecnicoCorrigeLaLinea()
    {
        _app = Conexion(App);
        _tecnico = Conexion(Tecnico);
        await DarDeAltaAsync(_app, "ana.carga", Codigo, 50m, 53m);
        await EjecutarAsync(_tecnico, $"""UPDATE "Tramos" SET "Geometria" = {LineaAdentro} WHERE "Codigo" = '{Codigo}'""");
    }

    [Test]
    public async Task La_correccion_de_QGIS_queda_firmada_con_la_cuenta_del_tecnico()
    {
        var alta = await LeerAsync<string>(_tecnico, $"""SELECT "AutorDelAlta" FROM "Tramos" WHERE "Codigo" = '{Codigo}'""");
        var modificacion = await LeerAsync<string>(_tecnico, $"""SELECT "AutorDeLaModificacion" FROM "Tramos" WHERE "Codigo" = '{Codigo}'""");

        Assert.Multiple(() =>
        {
            Assert.That(alta, Is.EqualTo("ana.carga"), "el alta sigue siendo de quien la hizo");
            Assert.That(modificacion, Is.EqualTo("tramos_tecnico"), "la base no firma la corrección con la cuenta del técnico");
        });
    }

    [Test]
    public async Task La_aplicacion_no_pisa_la_linea_que_corrigio_QGIS()
    {
        var error = await IntentarAsync(_app, $"""UPDATE "Tramos" SET "Geometria" = {OtraLineaAdentro} WHERE "Codigo" = '{Codigo}'""");
        var linea = await LeerAsync<string>(_tecnico, $"""SELECT ST_AsText("Geometria") FROM "Tramos" WHERE "Codigo" = '{Codigo}'""");

        Assert.Multiple(() =>
        {
            Assert.That(error?.SqlState, Is.EqualTo(PostgresErrorCodes.InsufficientPrivilege)); // 42501
            Assert.That(linea, Is.EqualTo("LINESTRING(-58.45 -34.5,-58.42 -34.55)"), "la línea no es la que guardó el técnico");
        });
    }
}
