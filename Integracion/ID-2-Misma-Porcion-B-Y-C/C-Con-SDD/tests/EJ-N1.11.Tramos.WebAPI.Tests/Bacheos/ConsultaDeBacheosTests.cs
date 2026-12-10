using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Tramos.Contracts;

namespace Tramos.WebAPI.Tests.Integracion;

/// <summary>Consulta de un bacheo y del inventario de un tramo por la API, contra PostGIS real (US3).</summary>
[Category("Integracion")]
public class ConsultaDeBacheosTests
{
    private static readonly string[] NueveDatos =
    [
        "id", "codigoTramo", "progresiva", "area", "estado", "fechaAlta", "autorAlta", "fechaModificacion", "autorModificacion",
    ];

    private FabricaDeLaApi _api = null!;

    [OneTimeSetUp]
    public void CrearApi() => _api = new FabricaDeLaApi();

    [OneTimeTearDown]
    public async Task CerrarApiAsync() => await _api.DisposeAsync();

    [SetUp]
    public Task PrepararAsync() => DatosDeBacheos.PrepararAsync(_api);

    [Test]
    public async Task CA_3_1_Por_identificador_devuelve_exactamente_los_nueve_datos()
    {
        var creado = await DatosDeBacheos.DarDeAltaAsync(_api);
        using var cliente = _api.CrearCliente(Tokens.Consulta("consulta.demo"));

        var respuesta = await cliente.GetAsync($"/bacheos/{creado.Id}");

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        Assert.That(json.RootElement.EnumerateObject().Select(p => p.Name), Is.EquivalentTo(NueveDatos));
        Assert.That(json.RootElement.GetProperty("fechaModificacion").ValueKind, Is.EqualTo(JsonValueKind.Null));
        Assert.That(json.RootElement.GetProperty("autorModificacion").ValueKind, Is.EqualTo(JsonValueKind.Null));
        var bacheo = json.RootElement.Deserialize<BacheoRespuesta>(JsonSerializerOptions.Web);
        Assert.That(bacheo, Is.EqualTo(creado));
        Assert.That(bacheo!.CodigoTramo, Is.EqualTo("RN99990020"));
        Assert.That(bacheo.Estado, Is.EqualTo("Detectado"));
        Assert.That(bacheo.AutorAlta, Is.EqualTo("carga.demo"));
    }

    [Test]
    public async Task CA_3_2_Identificador_inexistente_responde_404()
    {
        using var cliente = _api.CrearCliente(Tokens.Consulta("consulta.demo"));

        var respuesta = await cliente.GetAsync($"/bacheos/{Guid.NewGuid()}");

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        Assert.That(respuesta.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
    }

    [Test]
    public async Task CA_3_3_El_inventario_sale_por_progresiva_y_por_orden_de_alta_con_su_estado()
    {
        var medioPrimero = await DatosDeBacheos.DarDeAltaAsync(_api, 6m);
        var ultimo = await DatosDeBacheos.DarDeAltaAsync(_api, 10m);
        var primero = await DatosDeBacheos.DarDeAltaAsync(_api, 1m);
        var medioSegundo = await DatosDeBacheos.DarDeAltaAsync(_api, 6m);
        // Reparado directo en la base, para no depender del marcado reparado (US5).
        await FabricaDeLaApi.CambiarEstadoDeBacheoAsync(ultimo.Id, "Reparado");
        using var cliente = _api.CrearCliente(Tokens.Consulta("consulta.demo"));

        var inventario = await cliente.GetFromJsonAsync<BacheoRespuesta[]>("/tramos/codigo/RN99990020/bacheos");

        Assert.That(inventario, Is.EqualTo(new[] { primero, medioPrimero, medioSegundo, ultimo with { Estado = "Reparado" } }));
    }

    [Test]
    public async Task CA_3_4_Un_tramo_sin_bacheos_devuelve_lista_vacia()
    {
        using var cliente = _api.CrearCliente(Tokens.Consulta("consulta.demo"));

        var respuesta = await cliente.GetAsync("/tramos/codigo/RN99990020/bacheos");

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(await respuesta.Content.ReadFromJsonAsync<BacheoRespuesta[]>(), Is.Empty);
    }

    [TestCase("RN99990099")]
    [TestCase("RX12")]
    public async Task CA_3_5_Codigo_sin_tramo_o_con_formato_invalido_responde_404(string codigo)
    {
        using var cliente = _api.CrearCliente(Tokens.Consulta("consulta.demo"));

        var respuesta = await cliente.GetAsync($"/tramos/codigo/{codigo}/bacheos");

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        Assert.That(respuesta.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
    }

    [Test]
    public async Task CA_3_5_El_codigo_del_inventario_se_normaliza()
    {
        var creado = await DatosDeBacheos.DarDeAltaAsync(_api);
        using var cliente = _api.CrearCliente(Tokens.Consulta("consulta.demo"));

        var respuesta = await cliente.GetAsync("/tramos/codigo/%20%20rn99990020%20/bacheos");

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(await respuesta.Content.ReadFromJsonAsync<BacheoRespuesta[]>(), Is.EqualTo(new[] { creado }));
    }

    [TestCase("consulta")]
    [TestCase("carga")]
    public async Task CA_3_6_Usuarios_de_consulta_y_de_carga_obtienen_200_en_los_dos_puntos(string rol)
    {
        var creado = await DatosDeBacheos.DarDeAltaAsync(_api);
        using var cliente = _api.CrearCliente(Tokens.Firmar("persona", rol));

        var porId = await cliente.GetAsync($"/bacheos/{creado.Id}");
        var inventario = await cliente.GetAsync("/tramos/codigo/RN99990020/bacheos");

        Assert.That(porId.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(inventario.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [Test]
    public async Task CA_3_7_Sin_usuario_identificado_recibe_401_en_los_dos_puntos()
    {
        var creado = await DatosDeBacheos.DarDeAltaAsync(_api);
        using var cliente = _api.CrearCliente();

        Assert.That((await cliente.GetAsync($"/bacheos/{creado.Id}")).StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        Assert.That((await cliente.GetAsync("/tramos/codigo/RN99990020/bacheos")).StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
    }
}
