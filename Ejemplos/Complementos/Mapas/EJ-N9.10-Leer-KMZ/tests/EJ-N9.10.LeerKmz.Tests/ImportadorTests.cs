using NetTopologySuite.Geometries;
using Npgsql;

namespace LeerKmz.Tests;

/// <summary>
/// Contra la base de prueba (PostGIS). Las conexiones llegan por variables de entorno:
/// ConnectionStrings__Admin (prepara los datos), ConnectionStrings__Importador (la cuenta de la importación)
/// y ConnectionStrings__App (la cuenta de la aplicación, que no toca la geometría).
/// </summary>
[Category("Base")]
public class ImportadorTests
{
    private static readonly GeometryFactory Fabrica = new(new PrecisionModel(), 4326);
    private static readonly LineString Linea =
        Fabrica.CreateLineString([new(-58.35, -34.62), new(-58.33, -34.635), new(-58.31, -34.65)]);

    private static NpgsqlDataSource Fuente(string cuenta) =>
        NpgsqlDataSource.Create(Environment.GetEnvironmentVariable($"ConnectionStrings__{cuenta}")
            ?? throw new InvalidOperationException($"falta ConnectionStrings__{cuenta}"));

    private static async Task<object?> Admin(string sql)
    {
        await using var datos = Fuente("Admin");
        await using var orden = datos.CreateCommand(sql);
        return await orden.ExecuteScalarAsync();
    }

    [SetUp]
    public async Task DatosDelCaso() => await Admin("""
        TRUNCATE tramo RESTART IDENTITY;
        INSERT INTO tramo (codigo, prog_inicio_km, prog_fin_km, geometria) VALUES
            ('RN99990020', 0, 12.5, ST_GeomFromText('LINESTRING(-58.4 -34.6, -58.35 -34.62)', 4326)),
            ('RN99990030', 12.5, 20, NULL);
        """);

    [Test]
    public async Task Carga_la_linea_en_un_tramo_sin_geometria_y_la_base_pone_el_autor()
    {
        await using var datos = Fuente("Importador");
        var resultado = await new ImportadorDeGeometria(datos).ImportarAsync("RN99990030", Linea);

        Assert.That(resultado, Is.EqualTo(ResultadoDeImportacion.Cargada));
        Assert.That(await Admin("SELECT ST_NPoints(geometria) FROM tramo WHERE codigo = 'RN99990030'"), Is.EqualTo(3));
        Assert.That(await Admin("SELECT modificado_por FROM tramo WHERE codigo = 'RN99990030'"), Is.EqualTo("importador_kmz"));
    }

    [Test]
    public async Task No_reemplaza_una_geometria_existente()
    {
        await using var datos = Fuente("Importador");
        var resultado = await new ImportadorDeGeometria(datos).ImportarAsync("RN99990020", Linea);

        Assert.That(resultado, Is.EqualTo(ResultadoDeImportacion.YaTeniaGeometria));
        Assert.That(await Admin("SELECT ST_AsText(geometria) FROM tramo WHERE codigo = 'RN99990020'"),
            Is.EqualTo("LINESTRING(-58.4 -34.6,-58.35 -34.62)"));
    }

    [Test]
    public async Task Un_tramo_que_no_existe_no_se_crea()
    {
        await using var datos = Fuente("Importador");
        var resultado = await new ImportadorDeGeometria(datos).ImportarAsync("RN99990099", Linea);

        Assert.That(resultado, Is.EqualTo(ResultadoDeImportacion.TramoInexistente));
        Assert.That(await Admin("SELECT count(*) FROM tramo"), Is.EqualTo(2L));
    }

    [Test]
    public async Task La_cuenta_de_la_aplicacion_no_puede_escribir_la_geometria()
    {
        await using var datos = Fuente("App");
        var e = Assert.ThrowsAsync<PostgresException>(() => new ImportadorDeGeometria(datos).ImportarAsync("RN99990030", Linea));

        Assert.That(e!.SqlState, Is.EqualTo("42501"));
        TestContext.Out.WriteLine($"{e.SqlState}: {e.MessageText}");
    }
}
