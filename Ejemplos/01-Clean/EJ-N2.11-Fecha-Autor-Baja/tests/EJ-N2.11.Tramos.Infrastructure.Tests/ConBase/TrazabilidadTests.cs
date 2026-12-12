using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tramos.Application;
using Tramos.Application.AltaDeTramo;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;
using Tramos.Infrastructure.Persistence.Consultas;
using Tramos.Infrastructure.Persistence.Repositories;
using Tramos.Infrastructure.Persistence.Trazabilidad;

namespace Tramos.Infrastructure.Tests.ConBase;

/// <summary>
/// Fecha, autor y baja lógica, con una prueba por vía contra PostgreSQL real: la aplicación escribe con la cuenta
/// de base de la aplicación y el autor de la identidad; QGIS escribe con la cuenta de base de la persona, sin pasar
/// por la aplicación (aquí, SQL directo con esa cuenta, como lo mandaría QGIS al guardar una capa).
///
/// Las cuentas son ILUSTRATIVAS: «app_tramos» (la de la aplicación, en el rol tramos_aplicacion) y «carla_qgis»
/// (la de una persona que edita desde QGIS, en el rol tramos_qgis). Los roles y sus permisos los crea la migración
/// Trazabilidad; las cuentas con contraseña las crea quien administra la base, y aquí, la preparación de la prueba.
///
/// Piden una base: categoría «Base», variable ConnectionStrings__TramosPruebas, con una cuenta que pueda crear
/// bases y roles (la del contenedor de prueba). Sin la variable, quedan ignoradas.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class TrazabilidadTests
{
    private const string CuentaDeLaAplicacion = "app_tramos";
    private const string CuentaDeQgis = "carla_qgis";
    private const string ClaveDePrueba = "guias"; // ILUSTRATIVA, sólo para el contenedor de prueba

    private string _administrador = "";
    private string _aplicacion = "";
    private string _qgis = "";
    private readonly RegistroDeSql _sql = new();

    [OneTimeSetUp]
    public void LeerLaConexion()
    {
        _administrador = Environment.GetEnvironmentVariable(BaseMigradaTests.Variable) ?? "";
        if (_administrador == "")
            Assert.Ignore($"Sin base: falta la variable {BaseMigradaTests.Variable}.");
        _aplicacion = ConCuenta(CuentaDeLaAplicacion);
        _qgis = ConCuenta(CuentaDeQgis);
    }

    private string ConCuenta(string cuenta) =>
        new NpgsqlConnectionStringBuilder(_administrador) { Username = cuenta, Password = ClaveDePrueba }.ConnectionString;

    /// <summary>Un contexto de la aplicación: su cuenta de base y el autor que da la identidad.</summary>
    private TramosDbContext DeLaAplicacion(IAutorActual autor) =>
        new(new DbContextOptionsBuilder<TramosDbContext>()
            .UseNpgsql(_aplicacion)
            .LogTo(_sql.Filtro, _sql.Registrar)
            .AddInterceptors(new AutorInterceptor(autor))
            .Options);

    private TramosDbContext DeLaAplicacion(string autor) => DeLaAplicacion(new AutorFijo(autor));

    /// <summary>
    /// La base de las pruebas, nueva y migrada con la cuenta de administración; las zonas y rutas del conjunto de
    /// ejemplo; y las dos cuentas de login, cada una en su rol.
    /// </summary>
    [SetUp]
    public async Task BaseMigradaConCuentasAsync()
    {
        _sql.Mostrar = false;
        // Las conexiones que quedaron abiertas en el pool, con otra cuenta, no dejarían borrar la base.
        NpgsqlConnection.ClearAllPools();
        await using (var db = new TramosDbContext(new DbContextOptionsBuilder<TramosDbContext>()
                         .UseNpgsql(_administrador).Options))
        {
            await db.Database.EnsureDeletedAsync();
            await db.Database.MigrateAsync();
            db.Zonas.AddRange(Zona.Crear(1, "Zona Norte"), Zona.Crear(2, "Zona Sur"));
            db.Rutas.AddRange(
                Ruta.Crear("RN9999", "Ruta de ejemplo", 1),
                Ruta.Crear("RN9998", "Ruta del puerto", 1),
                Ruta.Crear("RH0001", "Ruta del sur", 2));
            await db.SaveChangesAsync();
        }
        await EjecutarAsync(_administrador, $"""
            DO $$
            BEGIN
              IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = '{CuentaDeLaAplicacion}') THEN
                CREATE ROLE {CuentaDeLaAplicacion} LOGIN PASSWORD '{ClaveDePrueba}' IN ROLE tramos_aplicacion;
              END IF;
              IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = '{CuentaDeQgis}') THEN
                CREATE ROLE {CuentaDeQgis} LOGIN PASSWORD '{ClaveDePrueba}' IN ROLE tramos_qgis;
              END IF;
            END $$;
            """);
        _sql.Mostrar = true;
        _sql.Limpiar();
    }

    [TearDown]
    public void CerrarLasConexiones() => NpgsqlConnection.ClearAllPools();

    [Test]
    public async Task Para_la_base_es_la_aplicacion_quien_esta_en_el_rol_tramos_aplicacion()
    {
        var filas = await FilasAsync(_administrador, """
            SELECT rolname || ' · superusuario = ' || rolsuper || ' · ¿es la aplicación? '
                   || pg_has_role(rolname, 'tramos_aplicacion', 'MEMBER')
            FROM pg_roles WHERE rolname IN ('app_tramos', 'carla_qgis', current_user) ORDER BY rolname
            """);
        foreach (var fila in filas)
            Linea(fila);

        Linea("");
        Linea("Permisos sobre la tabla Tramos (information_schema.table_privileges):");
        foreach (var fila in await FilasAsync(_administrador, """
            SELECT grantee || ' · ' || string_agg(privilege_type, ', ' ORDER BY privilege_type)
            FROM information_schema.table_privileges
            WHERE table_name = 'Tramos' AND grantee IN ('tramos_aplicacion', 'tramos_qgis')
            GROUP BY grantee ORDER BY grantee
            """))
            Linea($"  {fila}");

        Assert.That(filas, Has.Some.StartWith("app_tramos").And.EndWith("true"));
        Assert.That(filas, Has.Some.StartWith("carla_qgis").And.EndWith("false"));
    }

    [Test]
    public async Task Alta_desde_la_aplicacion_guarda_el_autor_de_la_identidad_y_la_fecha_del_servidor()
    {
        var antes = await RelojDeLaBaseAsync();
        Guid id;
        await using (var db = DeLaAplicacion("ana.carga"))
        {
            var handler = new AltaDeTramoHandler(new TramoRepository(db), new ConsultaDeRutas(db), new UnidadDeTrabajo(db));
            id = await handler.Handle(new AltaDeTramoCommand("RN99990020", Superficie.Pavimentada, 0m, 12.5m));

            var tramo = db.Tramos.Local.Single();
            Linea($"Lo que EF Core leyó de vuelta: FechaDeAlta = " +
                  $"{db.Entry(tramo).Property(ColumnasDeTrazabilidad.FechaDeAlta).CurrentValue:O}");
            Assert.That(_sql.Comandos.Last(), Does.StartWith("INSERT INTO \"Tramos\""));
        }
        var despues = await RelojDeLaBaseAsync();

        var fila = await TrazaAsync(id);
        Linea($"En la base: {fila}");
        Linea($"Reloj de la base antes del alta: {antes:O}; después: {despues:O}");

        Assert.That(fila.AutorDelAlta, Is.EqualTo("ana.carga"));
        Assert.That(fila.AutorDeLaModificacion, Is.EqualTo("ana.carga"));
        Assert.That(fila.FechaDeAlta, Is.InRange(antes, despues));
        Assert.That(fila.FechaDeModificacion, Is.EqualTo(fila.FechaDeAlta));
        Assert.That(fila.DadoDeBaja, Is.False);
    }

    [Test]
    public async Task La_fecha_la_pone_la_base_aunque_quien_escribe_mande_otra()
    {
        var id = Guid.NewGuid();
        // La cuenta de la aplicación escribe por SQL, con una fecha del año 2000 en las dos columnas.
        await EjecutarAsync(_aplicacion, $"""
            INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo",
                                  "FechaDeAlta", "FechaDeModificacion", "AutorDelAlta", "AutorDeLaModificacion")
            VALUES ('{id}', 'RN99990020', 1, 0, 12.5, 'RN9999',
                    '2000-01-01T00:00:00Z', '2000-01-01T00:00:00Z', 'ana.carga', 'ana.carga')
            """);

        var fila = await TrazaAsync(id);
        Linea($"Mandó 2000-01-01; en la base: {fila}");
        Assert.That(fila.FechaDeAlta.Year, Is.Not.EqualTo(2000));
        Assert.That(fila.FechaDeModificacion.Year, Is.Not.EqualTo(2000));
    }

    [Test]
    public async Task Corregir_desde_la_aplicacion_cambia_la_ultima_modificacion_y_no_toca_el_alta()
    {
        var id = await AltaDesdeLaAplicacionAsync("ana.carga", "RN99990020");
        var alta = await TrazaAsync(id);
        Linea($"Después del alta:       {alta}");

        _sql.Limpiar();
        await using (var db = DeLaAplicacion("beto.carga"))
        {
            var tramo = (await new TramoRepository(db).GetByIdAsync(id))!;
            tramo.Corregir(Superficie.NoPavimentada, 0m, 13m);
            await new UnidadDeTrabajo(db).ConfirmarAsync();
        }
        var correccion = await TrazaAsync(id);
        Linea($"Después de la corrección: {correccion}");

        Assert.That(_sql.Comandos.Last(), Does.StartWith("UPDATE \"Tramos\""));
        Assert.That(correccion.AutorDelAlta, Is.EqualTo("ana.carga"));
        Assert.That(correccion.FechaDeAlta, Is.EqualTo(alta.FechaDeAlta));
        Assert.That(correccion.AutorDeLaModificacion, Is.EqualTo("beto.carga"));
        Assert.That(correccion.FechaDeModificacion, Is.GreaterThan(alta.FechaDeModificacion));
    }

    [Test]
    public async Task Alta_desde_QGIS_firma_con_la_cuenta_de_la_persona_aunque_la_fila_traiga_otro_autor()
    {
        var id = Guid.NewGuid();
        // Como lo guardaría QGIS, con la cuenta de la persona; la fila trae otro autor y otra fecha, y no trae la baja.
        await EjecutarAsync(_qgis, $"""
            INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo",
                                  "FechaDeAlta", "AutorDelAlta", "AutorDeLaModificacion")
            VALUES ('{id}', 'RN99990030', 2, 12.5, 20, 'RN9999', '2000-01-01T00:00:00Z', 'ana.carga', 'ana.carga')
            """);

        var fila = await TrazaAsync(id);
        Linea($"QGIS mandó «ana.carga» y 2000-01-01; en la base: {fila}");
        Assert.That(fila.AutorDelAlta, Is.EqualTo(CuentaDeQgis));
        Assert.That(fila.AutorDeLaModificacion, Is.EqualTo(CuentaDeQgis));
        Assert.That(fila.FechaDeAlta.Year, Is.Not.EqualTo(2000));
        Assert.That(fila.DadoDeBaja, Is.False);
    }

    [Test]
    public async Task La_aplicacion_no_pisa_a_QGIS_ni_QGIS_a_la_aplicacion()
    {
        var deQgis = Guid.NewGuid();
        await EjecutarAsync(_qgis, $"""
            INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo")
            VALUES ('{deQgis}', 'RN99990030', 2, 12.5, 20, 'RN9999')
            """);
        var deLaAplicacion = await AltaDesdeLaAplicacionAsync("ana.carga", "RN99990020");

        // La aplicación corrige el tramo que cargó QGIS.
        await using (var db = DeLaAplicacion("beto.carga"))
        {
            var tramo = (await new TramoRepository(db).GetByIdAsync(deQgis))!;
            tramo.Corregir(Superficie.NoPavimentada, 12.5m, 21m);
            await new UnidadDeTrabajo(db).ConfirmarAsync();
        }
        // QGIS corrige el tramo que cargó la aplicación, y trata de dejar otro autor del alta.
        await EjecutarAsync(_qgis, $"""
            UPDATE "Tramos" SET "ProgresivaDestinoKm" = 12.6, "AutorDelAlta" = 'carla_qgis' WHERE "Id" = '{deLaAplicacion}'
            """);

        var a = await TrazaAsync(deQgis);
        var b = await TrazaAsync(deLaAplicacion);
        Linea($"Cargado por QGIS, corregido por la aplicación: {a}");
        Linea($"Cargado por la aplicación, corregido por QGIS: {b}");

        Assert.That(a.AutorDelAlta, Is.EqualTo(CuentaDeQgis));
        Assert.That(a.AutorDeLaModificacion, Is.EqualTo("beto.carga"));
        Assert.That(b.AutorDelAlta, Is.EqualTo("ana.carga"));
        Assert.That(b.AutorDeLaModificacion, Is.EqualTo(CuentaDeQgis));
    }

    [Test]
    public async Task Baja_logica_desaparece_de_las_consultas_de_EF_y_queda_en_la_base()
    {
        var activo = await AltaDesdeLaAplicacionAsync("ana.carga", "RN99990020");
        var retirado = await AltaDesdeLaAplicacionAsync("ana.carga", "RN99990030", 12.5m, 20m);

        _sql.Limpiar();
        await using (var db = DeLaAplicacion("beto.carga"))
        {
            var tramo = (await new TramoRepository(db).GetByIdAsync(retirado))!;
            tramo.DarDeBaja();
            await new UnidadDeTrabajo(db).ConfirmarAsync();
        }

        Linea("");
        Linea("Las consultas de la aplicación:");
        await using (var db = DeLaAplicacion("beto.carga"))
        {
            var conFiltro = await db.Tramos.AsNoTracking().Select(t => t.Codigo).ToListAsync();
            Linea($"  db.Tramos: {string.Join(", ", conFiltro)}");
            var porId = await new TramoRepository(db).GetByIdAsync(retirado);
            Linea($"  GetByIdAsync del dado de baja: {(porId is null ? "null" : porId.Codigo!.Valor)}");
            var todos = await db.Tramos.IgnoreQueryFilters().AsNoTracking()
                .Select(t => new { t.Codigo, t.DadoDeBaja }).ToListAsync();
            Linea($"  db.Tramos.IgnoreQueryFilters(): {string.Join(", ", todos.Select(t => $"{t.Codigo} (baja = {t.DadoDeBaja})"))}");

            Assert.That(conFiltro.Single()!.Valor, Is.EqualTo("RN99990020"));
            Assert.That(porId, Is.Null);
            Assert.That(todos, Has.Count.EqualTo(2));
        }

        Linea("");
        Linea("Lo que lee QGIS, por SQL y sin la aplicación:");
        _sql.Mostrar = false;
        var deQgis = await FilasAsync(_qgis, """
            SELECT "Codigo" || ' · DadoDeBaja = ' || "DadoDeBaja" || ' · modificó ' || "AutorDeLaModificacion"
            FROM "Tramos" ORDER BY "Codigo"
            """);
        foreach (var fila in deQgis)
            Linea($"  {fila}");
        Assert.That(deQgis, Has.Count.EqualTo(2));
        Assert.That(activo, Is.Not.EqualTo(retirado));
    }

    [Test]
    public async Task El_codigo_de_un_tramo_dado_de_baja_sigue_ocupado()
    {
        var retirado = await AltaDesdeLaAplicacionAsync("ana.carga", "RN99990020");
        await using (var db = DeLaAplicacion("ana.carga"))
        {
            (await new TramoRepository(db).GetByIdAsync(retirado))!.DarDeBaja();
            await new UnidadDeTrabajo(db).ConfirmarAsync();
        }

        await using (var db = DeLaAplicacion("ana.carga"))
        {
            var codigo = CodigoDeTramo.Crear("RN99990020");
            var conFiltro = await db.Tramos.AnyAsync(t => t.Codigo == codigo);
            var sinFiltro = await db.Tramos.IgnoreQueryFilters().AnyAsync(t => t.Codigo == codigo);
            Linea($"¿Existe RN99990020? Con el filtro: {conFiltro}; con IgnoreQueryFilters: {sinFiltro}");

            // El alta pregunta con IgnoreQueryFilters (TramoRepository.ExistsByCodigoAsync): lo rechaza sin escribir.
            var handler = new AltaDeTramoHandler(new TramoRepository(db), new ConsultaDeRutas(db), new UnidadDeTrabajo(db));
            var rechazo = Assert.ThrowsAsync<DomainException>(() =>
                handler.Handle(new AltaDeTramoCommand("RN99990020", Superficie.Pavimentada, 0m, 12.5m)));
            Linea($"El alta: DomainException: {rechazo!.Message}");

            Assert.That(conFiltro, Is.False);
            Assert.That(sinFiltro, Is.True);
        }

        // Falla provocada: si el alta hubiera preguntado con el filtro, habría llegado a la base.
        await using (var db = DeLaAplicacion("ana.carga"))
        {
            db.Tramos.Add(Tramo.Crear(CodigoDeTramo.Crear("RN99990020"), Superficie.Pavimentada, 0m, 12.5m));
            var error = Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
            var deLaBase = (PostgresException)error!.InnerException!;
            Linea($"Sin preguntar: SqlState {deLaBase.SqlState}, {deLaBase.ConstraintName}: {deLaBase.MessageText}");
            Assert.That(deLaBase.SqlState, Is.EqualTo(PostgresErrorCodes.UniqueViolation)); // 23505
        }
    }

    [Test]
    public async Task Falla_la_cuenta_de_la_aplicacion_no_puede_borrar_un_tramo_42501()
    {
        var id = await AltaDesdeLaAplicacionAsync("ana.carga", "RN99990020");

        await using (var db = DeLaAplicacion("ana.carga"))
        {
            var tramo = (await new TramoRepository(db).GetByIdAsync(id))!;
            db.Tramos.Remove(tramo);
            var error = Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
            var deLaBase = (PostgresException)error!.InnerException!;
            Linea($"DELETE con la cuenta de la aplicación: SqlState {deLaBase.SqlState}: {deLaBase.MessageText}");
            Assert.That(deLaBase.SqlState, Is.EqualTo(PostgresErrorCodes.InsufficientPrivilege)); // 42501
        }

        var quedan = await FilasAsync(_administrador, "SELECT count(*)::text FROM \"Tramos\"");
        Linea($"Filas en Tramos después del intento: {quedan.Single()}");
        Assert.That(quedan.Single(), Is.EqualTo("1"));
    }

    [Test]
    public async Task Falla_sin_autor_no_se_escribe()
    {
        // En la aplicación, sin identidad registrada: SinAutor lanza antes de mandar nada a la base.
        await using (var db = DeLaAplicacion(new SinAutor()))
        {
            db.Tramos.Add(Tramo.Crear(CodigoDeTramo.Crear("RN99990020"), Superficie.Pavimentada, 0m, 12.5m));
            var error = Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync());
            Linea($"Sin identidad: {error!.GetType().Name}: {error.Message}");
            Linea($"Comandos SQL enviados: {_sql.Comandos.Count}");
            Assert.That(_sql.Comandos, Is.Empty);
        }

        // En la base: la cuenta de la aplicación, por SQL y sin autor.
        var sql = Assert.ThrowsAsync<PostgresException>(() => EjecutarAsync(_aplicacion, $"""
            INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo")
            VALUES ('{Guid.NewGuid()}', 'RN99990020', 1, 0, 12.5, 'RN9999')
            """));
        Linea($"La cuenta de la aplicación, sin autor: SqlState {sql!.SqlState}, columna {sql.ColumnName}: {sql.MessageText}");
        Assert.That(sql.SqlState, Is.EqualTo(PostgresErrorCodes.NotNullViolation)); // 23502
    }

    [Test]
    public async Task Falla_sin_el_disparador_QGIS_firma_por_otro_y_elige_la_fecha()
    {
        await EjecutarAsync(_administrador, "ALTER TABLE \"Tramos\" DISABLE TRIGGER \"TR_Tramos_Trazabilidad\"");
        try
        {
            var id = Guid.NewGuid();
            await EjecutarAsync(_qgis, $"""
                INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo",
                                      "FechaDeAlta", "AutorDelAlta", "AutorDeLaModificacion")
                VALUES ('{id}', 'RN99990030', 2, 12.5, 20, 'RN9999', '2000-01-01T00:00:00Z', 'ana.carga', 'ana.carga')
                """);
            var fila = await TrazaAsync(id);
            Linea($"Sin el disparador, QGIS mandó «ana.carga» y 2000-01-01; en la base: {fila}");
            Assert.That(fila.AutorDelAlta, Is.EqualTo("ana.carga"));
            Assert.That(fila.FechaDeAlta.Year, Is.EqualTo(2000));
        }
        finally
        {
            await EjecutarAsync(_administrador, "ALTER TABLE \"Tramos\" ENABLE TRIGGER \"TR_Tramos_Trazabilidad\"");
        }
    }

    [Test]
    public async Task Limite_un_codigo_mal_formado_que_entro_por_QGIS_hace_fallar_la_consulta_de_la_aplicacion()
    {
        await AltaDesdeLaAplicacionAsync("ana.carga", "RN99990020");
        // La base no valida el formato del código (sólo el largo y que no se repita): QGIS puede guardar «RX12».
        await EjecutarAsync(_qgis, $"""
            INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm")
            VALUES ('{Guid.NewGuid()}', 'RX12', 2, 30, 31)
            """);

        _sql.Mostrar = false;
        await using var db = DeLaAplicacion("ana.carga");
        var error = Assert.CatchAsync(() => db.Tramos.AsNoTracking().ToListAsync());
        Linea($"Leer todos los tramos: {error!.GetType().Name}: {error.Message}");
        for (var interna = error.InnerException; interna is not null; interna = interna.InnerException)
            Linea($"  causa: {interna.GetType().Name}: {interna.Message}");
    }

    [Test]
    public async Task Limite_ExecuteUpdate_no_pasa_por_el_interceptor_y_queda_el_autor_anterior()
    {
        var id = await AltaDesdeLaAplicacionAsync("ana.carga", "RN99990020");
        var alta = await TrazaAsync(id);
        Linea($"Después del alta:            {alta}");

        // Otra persona corrige la superficie con ExecuteUpdate: un UPDATE directo, sin cargar el tramo ni SaveChanges.
        _sql.Limpiar();
        await using (var db = DeLaAplicacion("beto.carga"))
        {
            var filas = await db.Tramos.Where(t => t.Id == id)
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.Superficie, Superficie.NoPavimentada));
            Linea($"ExecuteUpdate devolvió {filas}");
        }
        var despues = await TrazaAsync(id);
        Linea($"Después de ExecuteUpdate:    {despues}");

        Assert.That(_sql.Comandos.Last(), Does.StartWith("UPDATE \"Tramos\""));
        // El interceptor no corrió: la fila sigue firmada por quien la modificó antes, aunque el cambio sea de otro.
        Assert.That(despues.AutorDeLaModificacion, Is.EqualTo("ana.carga"));
        // La fecha sí cambia: la pone el disparador de la base, que no depende de EF Core.
        Assert.That(despues.FechaDeModificacion, Is.GreaterThan(alta.FechaDeModificacion));
    }

    // --- Ayudas ---

    private async Task<Guid> AltaDesdeLaAplicacionAsync(
        string autor, string codigo, decimal origen = 0m, decimal destino = 12.5m)
    {
        var mostrar = _sql.Mostrar;
        _sql.Mostrar = false;
        await using var db = DeLaAplicacion(autor);
        var handler = new AltaDeTramoHandler(new TramoRepository(db), new ConsultaDeRutas(db), new UnidadDeTrabajo(db));
        var id = await handler.Handle(new AltaDeTramoCommand(codigo, Superficie.Pavimentada, origen, destino));
        _sql.Mostrar = mostrar;
        return id;
    }

    private record Traza(
        string Codigo, DateTimeOffset FechaDeAlta, string AutorDelAlta,
        DateTimeOffset FechaDeModificacion, string AutorDeLaModificacion, bool DadoDeBaja)
    {
        public override string ToString() =>
            $"{Codigo} · alta {FechaDeAlta:O} por {AutorDelAlta} · modificación {FechaDeModificacion:O} " +
            $"por {AutorDeLaModificacion} · baja = {DadoDeBaja}";
    }

    /// <summary>Lee las columnas de la trazabilidad con la cuenta de administración, sin EF Core ni filtro.</summary>
    private async Task<Traza> TrazaAsync(Guid id)
    {
        await using var conexion = new NpgsqlConnection(_administrador);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand("""
            SELECT "Codigo", "FechaDeAlta", "AutorDelAlta", "FechaDeModificacion", "AutorDeLaModificacion", "DadoDeBaja"
            FROM "Tramos" WHERE "Id" = @id
            """, conexion);
        comando.Parameters.AddWithValue("id", id);
        await using var lector = await comando.ExecuteReaderAsync();
        Assert.That(await lector.ReadAsync(), Is.True, "la fila tiene que existir");
        return new Traza(
            lector.GetString(0), lector.GetFieldValue<DateTimeOffset>(1), lector.GetString(2),
            lector.GetFieldValue<DateTimeOffset>(3), lector.GetString(4), lector.GetBoolean(5));
    }

    private async Task<DateTimeOffset> RelojDeLaBaseAsync()
    {
        await using var conexion = new NpgsqlConnection(_administrador);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand("SELECT clock_timestamp()", conexion);
        await using var lector = await comando.ExecuteReaderAsync();
        await lector.ReadAsync();
        return lector.GetFieldValue<DateTimeOffset>(0);
    }

    private static async Task EjecutarAsync(string cadena, string sql)
    {
        await using var conexion = new NpgsqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand(sql, conexion);
        await comando.ExecuteNonQueryAsync();
    }

    private static async Task<List<string>> FilasAsync(string cadena, string sql)
    {
        await using var conexion = new NpgsqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand(sql, conexion);
        var filas = new List<string>();
        await using var lector = await comando.ExecuteReaderAsync();
        while (await lector.ReadAsync())
            filas.Add(lector.GetString(0));
        return filas;
    }

    private static void Linea(string texto) => TestContext.Out.WriteLine(texto);
}
