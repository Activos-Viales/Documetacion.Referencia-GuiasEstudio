using Microsoft.AspNetCore.Mvc.Testing;

namespace AltaDeTramo.Tests;

/// <summary>
/// Lo que llega a la pantalla: el listado en JSON devuelve la clase de la tabla tal cual, con todas sus
/// columnas, aunque nadie haya decidido mostrarlas. Pide la base, como todo en este esquema.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class PantallaConBaseTests
{
    private string _conexion = "";
    private WebApplicationFactory<Program> _fabrica = null!;

    [OneTimeSetUp]
    public void LevantarLaAplicacion()
    {
        _conexion = BaseDePrueba.Conexion("pantalla");
        _fabrica = new WebApplicationFactory<Program>().WithWebHostBuilder(web =>
        {
            web.UseSetting("ConnectionStrings:Tramos", _conexion);
            web.UseSetting("Logging:LogLevel:Microsoft.EntityFrameworkCore", "Warning");
        });
    }

    [OneTimeTearDown]
    public void Apagar() => _fabrica?.Dispose();

    [SetUp]
    public Task PrepararLaBase() => BaseDePrueba.Preparar(_conexion);

    [Test]
    public async Task El_listado_devuelve_todas_las_columnas_de_la_tabla()
    {
        using var cliente = _fabrica.CreateClient();
        var json = await cliente.GetStringAsync("/Tramos?handler=Lista");
        TestContext.Out.WriteLine(json);

        Assert.That(json, Does.Contain("\"cargadoPor\":\"carga.norte\""));
        Assert.That(json, Does.Contain("\"fechaDeCarga\""));
    }
}
