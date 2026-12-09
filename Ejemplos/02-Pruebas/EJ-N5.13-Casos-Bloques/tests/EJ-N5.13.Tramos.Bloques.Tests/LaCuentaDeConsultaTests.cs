using Npgsql;
using static Tramos.Bloques.Tests.BaseDeLaPrueba;

namespace Tramos.Bloques.Tests;

/// <summary>
/// La cuenta de consulta (tramos_consulta): lee toda la base y no escribe nada. Lo que abre para ver el mapa es la capa
/// publicada (capa_tramos, de EJ-N9.5): sin las bajas, y con el tramo al que le falta un dato marcado como incompleto.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class LaCuentaDeConsultaTests
{
    private const string Baja = "RN99980110";
    private static readonly Guid SinCodigo = Guid.Parse("3f1c2a10-0000-4000-8000-000000000120");
    private string _consulta = "";

    [OneTimeSetUp]
    public async Task UnaBajaYUnTramoIncompleto()
    {
        _consulta = Conexion(Consulta);
        var app = Conexion(App);
        var tecnico = Conexion(Tecnico);

        // La aplicación da de alta un tramo y después lo da de baja (baja lógica: la fila queda).
        await DarDeAltaAsync(app, "ana.carga", Baja, 0m, 4m);
        await EjecutarAsync(app, $"""UPDATE "Tramos" SET "DadoDeBaja" = true, "AutorDeLaModificacion" = 'beto.carga' WHERE "Codigo" = '{Baja}'""");
        // El técnico dibuja un tramo en QGIS sin cargarle el código ni la ruta: le falta un dato. QGIS manda el autor
        // que tenga el formulario; la base lo reemplaza por la cuenta del técnico (disparador de la trazabilidad).
        await EjecutarAsync(tecnico, $"""
            INSERT INTO "Tramos" ("Id", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "Geometria",
                                  "AutorDelAlta", "AutorDeLaModificacion")
            VALUES ('{SinCodigo}', 2, 30, 32, {LineaAdentro}, 'qgis', 'qgis')
            """);
    }

    [TestCase("""INSERT INTO "Tramos" ("Id", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm") VALUES (gen_random_uuid(), 1, 0, 1)""", TestName = "No_da_de_alta_un_tramo")]
    [TestCase("""UPDATE "Tramos" SET "DadoDeBaja" = false WHERE "Codigo" = 'RN99980110'""", TestName = "No_deshace_una_baja")]
    [TestCase("""DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990020'""", TestName = "No_borra_un_tramo")]
    [TestCase("""UPDATE "Bacheos" SET "Estado" = 1""", TestName = "No_cambia_un_bacheo")]
    public async Task No_escribe_la_base_rechaza_con_42501(string orden)
    {
        var error = await IntentarAsync(_consulta, orden);
        Assert.That(error?.SqlState, Is.EqualTo(PostgresErrorCodes.InsufficientPrivilege)); // 42501
    }

    [Test]
    public async Task La_capa_publicada_no_muestra_la_baja_y_la_tabla_si()
    {
        var enLaCapa = await LeerAsync<long>(_consulta, $"""SELECT count(*) FROM capa_tramos WHERE "Codigo" = '{Baja}'""");
        var enLaTabla = await LeerAsync<long>(_consulta, $"""SELECT count(*) FROM "Tramos" WHERE "Codigo" = '{Baja}'""");

        Assert.Multiple(() =>
        {
            Assert.That(enLaCapa, Is.EqualTo(0), "la capa publicada muestra un tramo dado de baja");
            Assert.That(enLaTabla, Is.EqualTo(1), "la baja es lógica: la fila sigue en la tabla");
        });
    }

    [Test]
    public async Task La_capa_marca_el_tramo_al_que_le_falta_un_dato()
    {
        var incompleto = await LeerAsync<bool>(_consulta, $"""SELECT "Incompleto" FROM capa_tramos WHERE "Id" = '{SinCodigo}'""");
        Assert.That(incompleto, Is.True, "el tramo sin código ni ruta no sale como incompleto");
    }
}
