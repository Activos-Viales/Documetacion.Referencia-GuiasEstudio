using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Tramos.Contracts;

namespace Tramos.WebAPI.Tests.Integracion;

/// <summary>Consulta de tramos por la API, en proceso y contra PostGIS real (US3). Los tramos se cargan por la API.</summary>
[Category("Integracion")]
public class ConsultaTests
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
        await FabricaDeLaApi.AgregarRutasAsync("RN9999", "RH1234");
    }

    private async Task<TramoRespuesta> DarDeAltaAsync(string codigo, decimal inicial, decimal final, string superficie = "Pavimentada")
    {
        using var cliente = _api.CrearCliente(Tokens.Carga("ana.carga"));
        var respuesta = await cliente.PostAsJsonAsync("/tramos",
            new { codigo, superficie, progresivaInicial = inicial, progresivaFinal = final });
        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.Created), await respuesta.Content.ReadAsStringAsync());
        return (await respuesta.Content.ReadFromJsonAsync<TramoRespuesta>())!;
    }

    [Test]
    public async Task CA_3_1_Por_identificador_devuelve_exactamente_los_cinco_datos_publicos()
    {
        var creado = await DarDeAltaAsync("RN99990040", 12.350m, 18.900m);
        using var cliente = _api.CrearCliente(Tokens.Consulta("beto.consulta"));

        var respuesta = await cliente.GetAsync($"/tramos/{creado.Id}");

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        Assert.That(json.RootElement.EnumerateObject().Select(p => p.Name),
            Is.EquivalentTo(new[] { "id", "codigo", "superficie", "progresivaInicial", "progresivaFinal" }));
        Assert.That(json.RootElement.Deserialize<TramoRespuesta>(JsonSerializerOptions.Web),
            Is.EqualTo(new TramoRespuesta(creado.Id, "RN99990040", "Pavimentada", 12.350m, 18.900m)));
    }

    [Test]
    public async Task CA_3_2_Identificador_inexistente_responde_404()
    {
        using var cliente = _api.CrearCliente(Tokens.Consulta("beto.consulta"));

        var respuesta = await cliente.GetAsync($"/tramos/{Guid.NewGuid()}");

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        Assert.That(respuesta.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
    }

    [Test]
    public async Task CA_3_3_Los_tramos_de_una_ruta_salen_ordenados_por_progresiva_de_origen()
    {
        var medio = await DarDeAltaAsync("RN99990020", 10m, 20m);
        var ultimo = await DarDeAltaAsync("RN99990030", 20m, 30.5m, "NoPavimentada");
        var primero = await DarDeAltaAsync("RN99990010", 0m, 10m);
        await DarDeAltaAsync("RH12340010", 0m, 5m); // de otra ruta: no aparece
        using var cliente = _api.CrearCliente(Tokens.Consulta("beto.consulta"));

        var tramos = await cliente.GetFromJsonAsync<TramoRespuesta[]>("/rutas/RN9999/tramos");

        Assert.That(tramos, Is.EqualTo(new[] { primero, medio, ultimo }));
    }

    [Test]
    public async Task CA_3_4_Una_ruta_existente_sin_tramos_devuelve_lista_vacia()
    {
        using var cliente = _api.CrearCliente(Tokens.Consulta("beto.consulta"));

        var respuesta = await cliente.GetAsync("/rutas/RN9999/tramos");

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(await respuesta.Content.ReadFromJsonAsync<TramoRespuesta[]>(), Is.Empty);
    }

    [TestCase("consulta")]
    [TestCase("carga")]
    public async Task CA_3_5_Usuarios_de_consulta_y_de_carga_obtienen_200_en_los_dos_puntos(string rol)
    {
        var creado = await DarDeAltaAsync("RN99990040", 12.350m, 18.900m);
        using var cliente = _api.CrearCliente(Tokens.Firmar("persona", rol));

        var porId = await cliente.GetAsync($"/tramos/{creado.Id}");
        var porRuta = await cliente.GetAsync("/rutas/rn9999/tramos");

        Assert.That(porId.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(porRuta.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(await porRuta.Content.ReadFromJsonAsync<TramoRespuesta[]>(), Is.EqualTo(new[] { creado }));
    }

    [Test]
    public async Task CA_3_6_Sin_usuario_identificado_recibe_401_en_los_dos_puntos()
    {
        var creado = await DarDeAltaAsync("RN99990040", 12.350m, 18.900m);
        using var cliente = _api.CrearCliente();

        Assert.That((await cliente.GetAsync($"/tramos/{creado.Id}")).StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        Assert.That((await cliente.GetAsync("/rutas/RN9999/tramos")).StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    [TestCase("RN99990020")]
    [TestCase("  rn99990020 ")]
    public async Task CA_3_7_Por_codigo_devuelve_exactamente_los_cinco_datos_publicos(string codigo)
    {
        var creado = await DarDeAltaAsync("RN99990020", 0m, 12.5m);
        using var cliente = _api.CrearCliente(Tokens.Consulta("beto.consulta"));

        var respuesta = await cliente.GetAsync($"/tramos/codigo/{Uri.EscapeDataString(codigo)}");

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        Assert.That(json.RootElement.EnumerateObject().Select(p => p.Name),
            Is.EquivalentTo(new[] { "id", "codigo", "superficie", "progresivaInicial", "progresivaFinal" }));
        Assert.That(json.RootElement.Deserialize<TramoRespuesta>(JsonSerializerOptions.Web),
            Is.EqualTo(new TramoRespuesta(creado.Id, "RN99990020", "Pavimentada", 0m, 12.5m)));
    }

    [TestCase("RN99990099")]
    [TestCase("RX12")]
    [TestCase("RN9999002")]
    public async Task CA_3_8_Codigo_sin_tramo_o_con_formato_invalido_responde_404(string codigo)
    {
        await DarDeAltaAsync("RN99990020", 0m, 12.5m);
        using var cliente = _api.CrearCliente(Tokens.Consulta("beto.consulta"));

        var respuesta = await cliente.GetAsync($"/tramos/codigo/{codigo}");

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        Assert.That(respuesta.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
    }

    [TestCase("consulta")]
    [TestCase("carga")]
    public async Task CA_3_9_Usuarios_de_consulta_y_de_carga_obtienen_200_por_codigo(string rol)
    {
        var creado = await DarDeAltaAsync("RN99990020", 0m, 12.5m);
        using var cliente = _api.CrearCliente(Tokens.Firmar("persona", rol));

        var respuesta = await cliente.GetAsync("/tramos/codigo/RN99990020");

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(await respuesta.Content.ReadFromJsonAsync<TramoRespuesta>(), Is.EqualTo(creado));
    }

    [Test]
    public async Task CA_3_10_Sin_usuario_identificado_recibe_401_por_codigo()
    {
        await DarDeAltaAsync("RN99990020", 0m, 12.5m);
        using var cliente = _api.CrearCliente();

        Assert.That((await cliente.GetAsync("/tramos/codigo/RN99990020")).StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    [Test]
    public async Task Un_token_firmado_con_otra_clave_recibe_401()
    {
        using var cliente = _api.CrearCliente(Tokens.Firmar("intruso", "carga", clave: "otra-clave-que-no-es-la-de-las-pruebas-0123456789"));

        Assert.That((await cliente.GetAsync("/rutas/RN9999/tramos")).StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    [Test]
    public async Task Un_usuario_sin_rol_conocido_recibe_403()
    {
        using var cliente = _api.CrearCliente(Tokens.Firmar("persona", "visitante"));

        Assert.That((await cliente.GetAsync("/rutas/RN9999/tramos")).StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
    }

    [Test]
    public async Task Una_ruta_con_codigo_invalido_devuelve_lista_vacia()
    {
        using var cliente = _api.CrearCliente(Tokens.Consulta("beto.consulta"));

        Assert.That(await cliente.GetFromJsonAsync<TramoRespuesta[]>("/rutas/XX/tramos"), Is.Empty);
    }
}
