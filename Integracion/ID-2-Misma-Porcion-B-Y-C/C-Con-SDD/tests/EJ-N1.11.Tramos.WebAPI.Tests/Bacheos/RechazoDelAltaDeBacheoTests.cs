using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Tramos.Contracts;

namespace Tramos.WebAPI.Tests.Integracion;

/// <summary>Rechazo del alta de un bacheo por la API: 400 de forma o 422 de reglas, sin guardar nada (US2).</summary>
[Category("Integracion")]
public class RechazoDelAltaDeBacheoTests
{
    private FabricaDeLaApi _api = null!;

    [OneTimeSetUp]
    public void CrearApi() => _api = new FabricaDeLaApi();

    [OneTimeTearDown]
    public async Task CerrarApiAsync() => await _api.DisposeAsync();

    [SetUp]
    public Task PrepararAsync() => DatosDeBacheos.PrepararAsync(_api);

    private async Task<HttpResponseMessage> PedirAltaAsync(object pedido, string? token = null)
    {
        using var cliente = _api.CrearCliente(token ?? Tokens.Carga("carga.demo"));
        return await cliente.PostAsJsonAsync("/bacheos", pedido);
    }

    private static async Task<Dictionary<string, string[]>> ErroresAsync(HttpResponseMessage respuesta)
    {
        Assert.That(respuesta.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        return json.RootElement.GetProperty("errors").Deserialize<Dictionary<string, string[]>>()!;
    }

    [TestCase("RN99990099")]
    [TestCase("RX12")]
    public async Task CA_2_2_Tramo_inexistente_o_codigo_invalido_responde_422(string codigo)
    {
        var respuesta = await PedirAltaAsync(new { codigoTramo = codigo, progresiva = 1m, area = 1m });

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
        var errores = await ErroresAsync(respuesta);
        Assert.That(errores.Keys, Is.EquivalentTo(new[] { "codigoTramo" }));
        Assert.That(errores["codigoTramo"], Is.EqualTo(new[] { $"El tramo {codigo} no existe." }));
        Assert.That(await FabricaDeLaApi.LeerBacheosAsync(), Is.Empty);
    }

    [Test]
    public async Task CA_2_3_Progresiva_fuera_del_tramo_responde_422_con_las_progresivas_del_tramo()
    {
        var respuesta = await PedirAltaAsync(new { codigoTramo = "RN99990020", progresiva = 12.501m, area = 1m });

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
        Assert.That((await ErroresAsync(respuesta))["progresiva"],
            Is.EqualTo(new[] { "La progresiva debe estar dentro del tramo RN99990020: entre 0,000 y 12,500 km." }));
        Assert.That(await FabricaDeLaApi.LeerBacheosAsync(), Is.Empty);
    }

    [Test]
    public async Task CA_2_8_Progresiva_fuera_y_area_negativa_se_informan_juntas()
    {
        var respuesta = await PedirAltaAsync(new { codigoTramo = "RN99990020", progresiva = 12.501m, area = -1m });

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
        var errores = await ErroresAsync(respuesta);
        Assert.That(errores.Keys, Is.EquivalentTo(new[] { "progresiva", "area" }));
        Assert.That(errores["area"], Is.EqualTo(new[] { "El área debe ser mayor que cero." }));
        Assert.That(await FabricaDeLaApi.LeerBacheosAsync(), Is.Empty);
    }

    [Test]
    public async Task CA_2_9_Con_errores_de_forma_responde_400_sin_evaluar_las_reglas()
    {
        var respuesta = await PedirAltaAsync(new { codigoTramo = "RN99990020", progresiva = 99m });

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        var errores = await ErroresAsync(respuesta);
        Assert.That(errores.Keys, Is.EquivalentTo(new[] { "area" }));
        Assert.That(errores["area"], Is.EqualTo(new[] { "El área es obligatoria." }));
        Assert.That(await FabricaDeLaApi.LeerBacheosAsync(), Is.Empty);
    }

    [Test]
    public async Task CA_2_10_Ningun_rechazo_guarda_nada_ni_aparece_en_el_inventario()
    {
        var malFormado = await PedirAltaAsync(new { codigoTramo = "RN99990020", progresiva = 4.25m, area = 3.755m });
        var sinToken = await PostSinTokenAsync();
        var deConsulta = await PedirAltaAsync(new { codigoTramo = "RN99990020", progresiva = 4.25m, area = 3.75m },
            Tokens.Consulta("consulta.demo"));
        var reglas = await PedirAltaAsync(new { codigoTramo = "RN99990020", progresiva = 4.25m, area = 0m });

        Assert.Multiple(() =>
        {
            Assert.That(malFormado.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(sinToken.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That(deConsulta.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
            Assert.That(reglas.StatusCode, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
        });
        Assert.That(await FabricaDeLaApi.LeerBacheosAsync(), Is.Empty);
        using var cliente = _api.CrearCliente(Tokens.Consulta("consulta.demo"));
        Assert.That(await cliente.GetFromJsonAsync<BacheoRespuesta[]>("/tramos/codigo/RN99990020/bacheos"), Is.Empty);
    }

    [Test]
    public async Task Un_cuerpo_que_no_es_JSON_valido_responde_400_y_no_guarda_nada()
    {
        using var cliente = _api.CrearCliente(Tokens.Carga("carga.demo"));

        var respuesta = await cliente.PostAsync("/bacheos", new StringContent("{ no es json", Encoding.UTF8, "application/json"));

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(await FabricaDeLaApi.LeerBacheosAsync(), Is.Empty);
    }

    private async Task<HttpResponseMessage> PostSinTokenAsync()
    {
        using var cliente = _api.CrearCliente();
        return await cliente.PostAsJsonAsync("/bacheos", new { codigoTramo = "RN99990020", progresiva = 4.25m, area = 3.75m });
    }
}
