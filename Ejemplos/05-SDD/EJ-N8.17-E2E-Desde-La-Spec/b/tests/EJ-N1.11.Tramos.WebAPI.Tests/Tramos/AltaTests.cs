using System.Net;
using System.Net.Http.Json;
using Tramos.Contracts;

namespace Tramos.WebAPI.Tests.Integracion;

/// <summary>Alta válida por la API, en proceso y contra PostGIS real (US1).</summary>
[Category("Integracion")]
public class AltaTests
{
    private FabricaDeLaApi _api = null!;

    [OneTimeSetUp]
    public void CrearApi() => _api = new FabricaDeLaApi();

    [OneTimeTearDown]
    public async Task CerrarApiAsync() => await _api.DisposeAsync();

    [SetUp]
    public async Task PrepararAsync()
    {
        await FabricaDeLaApi.VaciarAsync();
        await FabricaDeLaApi.AgregarRutasAsync("RN9999");
    }

    private static object Pedido(string codigo = "RN99990040") => new
    {
        codigo,
        superficie = "Pavimentada",
        progresivaInicial = 12.350m,
        progresivaFinal = 18.900m,
    };

    [Test]
    public async Task CA_1_1_Alta_valida_responde_201_y_guarda_el_tramo_de_la_ruta()
    {
        using var cliente = _api.CrearCliente(Tokens.Carga("ana.carga"));

        var respuesta = await cliente.PostAsJsonAsync("/tramos", Pedido());

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        var tramo = await respuesta.Content.ReadFromJsonAsync<TramoRespuesta>();
        var filas = await FabricaDeLaApi.LeerTramosAsync();
        Assert.Multiple(() =>
        {
            Assert.That(respuesta.Headers.Location?.ToString(), Is.EqualTo($"/tramos/{tramo!.Id}"));
            Assert.That(tramo, Is.EqualTo(new TramoRespuesta(tramo.Id, "RN99990040", "Pavimentada", 12.350m, 18.900m)));
            Assert.That(filas, Has.Count.EqualTo(1));
            Assert.That(filas[0].Id, Is.EqualTo(tramo.Id));
            Assert.That(filas[0].Codigo, Is.EqualTo("RN99990040"));
            Assert.That(filas[0].RutaCodigo, Is.EqualTo("RN9999"));
            Assert.That(filas[0].Superficie, Is.EqualTo("Pavimentada"));
            Assert.That(filas[0].ProgresivaInicial, Is.EqualTo(12.350m));
            Assert.That(filas[0].ProgresivaFinal, Is.EqualTo(18.900m));
        });
    }

    [Test]
    public async Task CA_1_2_Fecha_y_autor_los_asigna_el_servidor_aunque_el_pedido_los_traiga()
    {
        using var cliente = _api.CrearCliente(Tokens.Carga("ana.carga"));
        var antes = DateTimeOffset.UtcNow;

        var respuesta = await cliente.PostAsJsonAsync("/tramos", new
        {
            codigo = "RN99990040",
            superficie = "Pavimentada",
            progresivaInicial = 12.350m,
            progresivaFinal = 18.900m,
            fechaAlta = "2001-01-01T00:00:00Z",
            autor = "otro",
        });
        var despues = DateTimeOffset.UtcNow;

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        var fila = (await FabricaDeLaApi.LeerTramosAsync()).Single();
        Assert.Multiple(() =>
        {
            Assert.That(fila.AutorAlta, Is.EqualTo("ana.carga"));
            // timestamptz guarda microsegundos: se toleran los ticks que pierde al redondear.
            Assert.That(fila.FechaAlta, Is.InRange(antes.AddMilliseconds(-1), despues.AddMilliseconds(1)));
        });
    }

    [Test]
    public async Task CA_1_3_Codigo_con_espacios_y_minusculas_se_guarda_normalizado()
    {
        using var cliente = _api.CrearCliente(Tokens.Carga("ana.carga"));

        var respuesta = await cliente.PostAsJsonAsync("/tramos", Pedido("  rn99990040 "));

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        Assert.That((await FabricaDeLaApi.LeerTramosAsync()).Single().Codigo, Is.EqualTo("RN99990040"));
    }

    [Test]
    public async Task CA_1_4_Usuario_de_consulta_recibe_403_y_no_se_guarda_nada()
    {
        using var cliente = _api.CrearCliente(Tokens.Consulta("beto.consulta"));

        var respuesta = await cliente.PostAsJsonAsync("/tramos", Pedido());

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
        Assert.That(await FabricaDeLaApi.LeerTramosAsync(), Is.Empty);
    }

    [Test]
    public async Task CA_1_5_Sin_usuario_identificado_recibe_401_y_no_se_guarda_nada()
    {
        using var cliente = _api.CrearCliente();

        var respuesta = await cliente.PostAsJsonAsync("/tramos", Pedido());

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        Assert.That(await FabricaDeLaApi.LeerTramosAsync(), Is.Empty);
    }
}
