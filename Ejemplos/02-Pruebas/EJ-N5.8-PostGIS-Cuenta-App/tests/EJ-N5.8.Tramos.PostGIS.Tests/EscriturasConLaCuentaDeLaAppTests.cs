using Npgsql;
using Tramos.Domain;
using static Tramos.PostGIS.Tests.BaseDeLaPrueba;

namespace Tramos.PostGIS.Tests;

/// <summary>
/// Las escrituras del tramo y del bacheo contra PostGIS real, con la cuenta de la aplicación: lo que sólo la base sabe
/// de la fecha y del autor. Cada prueba escribe un tramo con su propio código; la cuenta de la aplicación no borra, así
/// que la base tiene que estar recién levantada (compose.yaml: down -v al terminar).
/// </summary>
[Category("Base")]
[NonParallelizable]
public class EscriturasConLaCuentaDeLaAppTests
{
    private string _conexion = "";

    [OneTimeSetUp]
    public void LeerLaConexion() => _conexion = Conexion();

    [Test]
    public async Task La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion()
    {
        await using var c = await AbrirAsync(_conexion);
        await using var cmd = new NpgsqlCommand("""
            SELECT session_user, r.rolsuper,
                   pg_has_role(session_user, 'tramos_aplicacion', 'MEMBER'),
                   pg_has_role(session_user, 'tramos_duenio', 'MEMBER'),
                   current_setting('server_version'), postgis_lib_version()
            FROM pg_roles r WHERE r.rolname = session_user
            """, c);
        await using var fila = await cmd.ExecuteReaderAsync();
        await fila.ReadAsync();
        var cuenta = fila.GetString(0);
        var superusuario = fila.GetBoolean(1);
        var enElRolDeLaAplicacion = fila.GetBoolean(2);
        var enElRolDeLaDuenia = fila.GetBoolean(3);
        Linea($"Cuenta: {cuenta}; superusuario: {superusuario}; en tramos_aplicacion: {enElRolDeLaAplicacion}; " +
              $"en tramos_duenio: {enElRolDeLaDuenia}");
        Linea($"PostgreSQL {fila.GetString(4)}, PostGIS {fila.GetString(5)}");

        Assert.That(superusuario, Is.False, "la prueba se conecta con una cuenta de administración");
        Assert.That(enElRolDeLaAplicacion, Is.True, "la cuenta no está en el rol de la aplicación");
        Assert.That(enElRolDeLaDuenia, Is.False, "la cuenta puede actuar como la dueña de las tablas");
    }

    [Test]
    public async Task El_alta_del_tramo_guarda_el_autor_de_la_identidad_y_la_fecha_del_servidor()
    {
        var antes = await RelojDeLaBaseAsync(_conexion);
        await DarDeAltaAsync(_conexion, "ana.carga", "RN99990030", 0m, 12.5m);
        var despues = await RelojDeLaBaseAsync(_conexion);

        var t = await TrazabilidadAsync(_conexion, "RN99990030");
        Linea($"Reloj de la base antes del alta:   {antes:O}");
        Linea($"RN99990030 en la base: {t}");
        Linea($"Reloj de la base después del alta: {despues:O}");

        Assert.That(t.AutorDelAlta, Is.EqualTo("ana.carga"));
        Assert.That(t.AutorDeLaModificacion, Is.EqualTo("ana.carga"));
        Assert.That(t.FechaDeAlta, Is.InRange(antes, despues));
        Assert.That(t.FechaDeModificacion, Is.EqualTo(t.FechaDeAlta));
    }

    [Test]
    public async Task La_fecha_que_manda_quien_escribe_no_cuenta_la_pone_la_base()
    {
        // Una fila escrita con SQL por la cuenta de la aplicación, con las fechas en el INSERT: como lo haría un error en
        // el código, o un programa que no pasa por EF Core.
        var antes = await RelojDeLaBaseAsync(_conexion);
        await using (var c = await AbrirAsync(_conexion))
        await using (var cmd = new NpgsqlCommand("""
            INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo",
                                  "AutorDelAlta", "AutorDeLaModificacion", "FechaDeAlta", "FechaDeModificacion")
            VALUES (@id, 'RN99990040', 1, 0, 8, 'RN9999', 'ana.carga', 'ana.carga',
                    '2000-01-01T00:00:00Z', '2000-01-01T00:00:00Z')
            """, c))
        {
            cmd.Parameters.AddWithValue("id", Guid.NewGuid());
            Linea($"INSERT con FechaDeAlta = 2000-01-01: {await cmd.ExecuteNonQueryAsync()} fila");
        }
        var despues = await RelojDeLaBaseAsync(_conexion);

        var t = await TrazabilidadAsync(_conexion, "RN99990040");
        Linea($"RN99990040 en la base: {t}");

        Assert.That(t.FechaDeAlta, Is.InRange(antes, despues));
        Assert.That(t.FechaDeModificacion, Is.InRange(antes, despues));
    }

    [Test]
    public async Task Una_modificacion_no_reescribe_ni_el_autor_ni_la_fecha_del_alta()
    {
        await DarDeAltaAsync(_conexion, "ana.carga", "RN99990050", 0m, 10m);
        var alta = await TrazabilidadAsync(_conexion, "RN99990050");
        Linea($"Después del alta:         {alta}");

        // Otra persona de carga modifica el tramo y, en la misma orden, intenta firmar el alta y cambiar su fecha.
        await using (var c = await AbrirAsync(_conexion))
        await using (var cmd = new NpgsqlCommand("""
            UPDATE "Tramos"
            SET "ProgresivaDestinoKm" = 11, "AutorDeLaModificacion" = 'beto.carga',
                "AutorDelAlta" = 'beto.carga', "FechaDeAlta" = '2000-01-01T00:00:00Z'
            WHERE "Codigo" = 'RN99990050'
            """, c))
            Linea($"UPDATE que también trae AutorDelAlta y FechaDeAlta: {await cmd.ExecuteNonQueryAsync()} fila");

        var t = await TrazabilidadAsync(_conexion, "RN99990050");
        Linea($"Después de la modificación: {t}");

        Assert.That(t.AutorDelAlta, Is.EqualTo("ana.carga"));
        Assert.That(t.FechaDeAlta, Is.EqualTo(alta.FechaDeAlta));
        Assert.That(t.AutorDeLaModificacion, Is.EqualTo("beto.carga"));
        Assert.That(t.FechaDeModificacion, Is.GreaterThan(alta.FechaDeModificacion));
    }

    [Test]
    public async Task El_alta_de_un_bacheo_con_la_cuenta_de_la_aplicacion_queda_detectado_y_colgado_del_tramo()
    {
        // HC-5: el tramo RN99990020, de 0 a 12,5 km; un bacheo en el km 3,25 con 1,80 m².
        var tramoId = await DarDeAltaAsync(_conexion, "ana.carga", "RN99990020", 0m, 12.5m);
        Guid bacheoId;
        await using (var db = Contexto(_conexion, "ana.carga"))
        {
            var tramo = await db.Tramos.FindAsync(tramoId);
            var bacheo = Bacheo.Crear(tramo!, 3.25m, 1.80m);
            db.Bacheos.Add(bacheo);
            Linea($"SaveChangesAsync del bacheo: {await db.SaveChangesAsync()} fila");
            bacheoId = bacheo.Id;
        }

        await using var c = await AbrirAsync(_conexion);
        await using (var cmd = new NpgsqlCommand("""
            SELECT t."Codigo", b."ProgresivaKm", b."AreaM2", b."Estado"
            FROM "Bacheos" b JOIN "Tramos" t ON t."Id" = b."TramoId" WHERE b."Id" = @id
            """, c))
        {
            cmd.Parameters.AddWithValue("id", bacheoId);
            await using var fila = await cmd.ExecuteReaderAsync();
            Assert.That(await fila.ReadAsync(), Is.True);
            Linea($"En la base: tramo {fila.GetString(0)}, km {fila.GetDecimal(1)}, {fila.GetDecimal(2)} m², " +
                  $"estado {fila.GetInt32(3)} ({(EstadoDeBacheo)fila.GetInt32(3)})");
            Assert.That(fila.GetString(0), Is.EqualTo("RN99990020"));
            Assert.That(fila.GetInt32(3), Is.EqualTo((int)EstadoDeBacheo.Detectado));
        }

        // Lo que la tabla del bacheo guarda en este paso de la cadena: todavía sin fecha ni autor (HC-8, el bacheo).
        await using (var cmd = new NpgsqlCommand("""
            SELECT string_agg(column_name, ', ' ORDER BY ordinal_position)
            FROM information_schema.columns WHERE table_name = 'Bacheos'
            """, c))
            Linea($"Columnas de Bacheos: {await cmd.ExecuteScalarAsync()}");
    }

    [Test]
    public async Task Limite_con_la_cuenta_de_la_aplicacion_la_base_guarda_el_autor_que_le_mandan()
    {
        // La base cree el autor que manda una cuenta del rol de la aplicación: no puede saber quién está frente a la
        // pantalla. Que ese autor sea el de la sesión lo cuida la API (EJ-N3.15), no la base.
        await using (var c = await AbrirAsync(_conexion))
        await using (var cmd = new NpgsqlCommand("""
            INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo",
                                  "AutorDelAlta", "AutorDeLaModificacion")
            VALUES (@id, 'RN99990060', 2, 0, 4, 'RN9999', 'otra.persona', 'otra.persona')
            """, c))
        {
            cmd.Parameters.AddWithValue("id", Guid.NewGuid());
            await cmd.ExecuteNonQueryAsync();
        }

        var t = await TrazabilidadAsync(_conexion, "RN99990060");
        Linea($"RN99990060, escrito por tramos_app con el autor «otra.persona»: {t}");
        Assert.That(t.AutorDelAlta, Is.EqualTo("otra.persona"));
    }
}
