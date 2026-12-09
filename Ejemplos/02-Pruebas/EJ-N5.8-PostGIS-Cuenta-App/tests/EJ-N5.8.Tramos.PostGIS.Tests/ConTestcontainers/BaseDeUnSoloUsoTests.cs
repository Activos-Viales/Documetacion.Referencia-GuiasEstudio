using System.Runtime.CompilerServices;
using DotNet.Testcontainers.Builders;
using Npgsql;
using Testcontainers.PostgreSql;

namespace Tramos.PostGIS.Tests.ConTestcontainers;

/// <summary>
/// La variante opcional para aislar la base: un contenedor por corrida, que la prueba levanta y tira con
/// Testcontainers.PostgreSql, con la imagen de PostGIS del proyecto y los mismos guiones de inicio de db/.
///
/// Compilada y SIN CORRIDA: lleva [Explicit], así «dotnet test» no la corre. Que Testcontainers.PostgreSql funcione con
/// la imagen postgis/postgis no está verificado (la página del módulo usa la imagen postgres y no menciona PostGIS),
/// y pide que la prueba pueda hablar con Docker. Para correrla: --filter "Category=Testcontainers".
/// </summary>
[Explicit("Variante opcional: levanta su propio contenedor desde la prueba. Compilada, sin corrida.")]
[Category("Testcontainers")]
public class BaseDeUnSoloUsoTests
{
    private const string Imagen = "postgis/postgis:18-3.7";

    // Claves de una sola corrida, inventadas aquí: no salen de ningún archivo ni quedan escritas.
    private readonly string _claveDeLaDuenia = Guid.NewGuid().ToString("N");
    private readonly string _claveDeLaApp = Guid.NewGuid().ToString("N");

    private PostgreSqlContainer _base = null!;

    [OneTimeSetUp]
    public async Task LevantarLaBase()
    {
        var ejemplo = CarpetaDelEjemplo();
        var datos = Path.GetFullPath(Path.Combine(ejemplo, "..", "..", "01-Clean",
            "EJ-N2.12-Volcado-Y-Restauracion", "sql", "datos.sql"));

        _base = new PostgreSqlBuilder(Imagen)
            .WithDatabase("tramos")
            .WithEnvironment("TRAMOS_DUENIO_CLAVE", _claveDeLaDuenia)
            .WithEnvironment("TRAMOS_APP_CLAVE", _claveDeLaApp)
            // Los mismos guiones que monta compose.yaml, copiados al contenedor antes de arrancar.
            .WithResourceMapping(File.ReadAllBytes(Path.Combine(ejemplo, "db", "20-cuentas.sh")),
                FilePath.Of("/docker-entrypoint-initdb.d/20-cuentas.sh"))
            .WithResourceMapping(File.ReadAllBytes(Path.Combine(ejemplo, "db", "30-esquema.sh")),
                FilePath.Of("/docker-entrypoint-initdb.d/30-esquema.sh"))
            .WithResourceMapping(File.ReadAllBytes(Path.Combine(ejemplo, "db", "esquema.sql")),
                FilePath.Of("/esquema/esquema.sql"))
            .WithResourceMapping(File.ReadAllBytes(datos), FilePath.Of("/docker-entrypoint-initdb.d/50-datos.sql"))
            .Build();

        await _base.StartAsync();
    }

    [OneTimeTearDown]
    public async Task TirarLaBase() => await _base.DisposeAsync();

    [Test]
    public async Task La_base_de_un_solo_uso_tiene_la_cuenta_de_la_aplicacion_en_su_rol()
    {
        // La cadena que da Testcontainers es la de administración; la prueba entra con la cuenta de la aplicación.
        var conexion = new NpgsqlConnectionStringBuilder(_base.GetConnectionString())
        {
            Username = "tramos_app",
            Password = _claveDeLaApp,
        }.ConnectionString;

        await using var c = new NpgsqlConnection(conexion);
        await c.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            "SELECT session_user, pg_has_role(session_user, 'tramos_aplicacion', 'MEMBER')", c);
        await using var fila = await cmd.ExecuteReaderAsync();
        await fila.ReadAsync();
        TestContext.Out.WriteLine($"Cuenta: {fila.GetString(0)}; en tramos_aplicacion: {fila.GetBoolean(1)}");

        Assert.That(fila.GetString(0), Is.EqualTo("tramos_app"));
        Assert.That(fila.GetBoolean(1), Is.True);
    }

    /// <summary>La carpeta de EJ-N5.8, desde la ruta de este archivo al compilar (bin/ puede estar en otro lado).</summary>
    private static string CarpetaDelEjemplo([CallerFilePath] string esteArchivo = "") =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(esteArchivo)!, "..", "..", ".."));
}
