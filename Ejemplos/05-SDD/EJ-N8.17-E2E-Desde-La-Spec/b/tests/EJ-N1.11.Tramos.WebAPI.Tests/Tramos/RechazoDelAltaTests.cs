using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Tramos.WebAPI.Tests.Integracion;

/// <summary>Rechazos del alta por la API, en proceso y contra PostGIS real (US2).</summary>
[Category("Integracion")]
public class RechazoDelAltaTests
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

    private static object Pedido(string? codigo = "RN99990040", string? superficie = "Pavimentada",
        decimal inicial = 12.350m, decimal final = 18.900m) => new
    {
        codigo,
        superficie,
        progresivaInicial = inicial,
        progresivaFinal = final,
    };

    /// <summary>El diccionario <c>errors</c> de un ValidationProblemDetails: campo → mensajes.</summary>
    private static async Task<Dictionary<string, string[]>> ErroresAsync(HttpResponseMessage respuesta)
    {
        Assert.That(respuesta.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        return json.RootElement.GetProperty("errors").EnumerateObject()
            .ToDictionary(p => p.Name, p => p.Value.EnumerateArray().Select(m => m.GetString()!).ToArray());
    }

    [TestCase("RN99990040")]
    [TestCase("rn99990040")]
    public async Task CA_2_8_Codigo_repetido_se_rechaza_con_422_y_el_existente_no_cambia(string repetido)
    {
        using var cliente = _api.CrearCliente(Tokens.Carga("ana.carga"));
        Assert.That((await cliente.PostAsJsonAsync("/tramos", Pedido())).StatusCode, Is.EqualTo(HttpStatusCode.Created));
        var existente = (await FabricaDeLaApi.LeerTramosAsync()).Single();

        using var otro = _api.CrearCliente(Tokens.Carga("carla.carga"));
        var respuesta = await otro.PostAsJsonAsync("/tramos", Pedido(repetido, "NoPavimentada", 1m, 2m));

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
        Assert.That((await ErroresAsync(respuesta))["codigo"], Is.EqualTo(new[] { "Ya existe un tramo con el código RN99990040." }));
        Assert.That(await FabricaDeLaApi.LeerTramosAsync(), Is.EqualTo(new[] { existente }));
    }

    [Test]
    public async Task CA_2_9_Tramo_de_una_ruta_inexistente_se_rechaza_con_422()
    {
        using var cliente = _api.CrearCliente(Tokens.Carga("ana.carga"));

        var respuesta = await cliente.PostAsJsonAsync("/tramos", Pedido("RN12340010"));

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
        Assert.That((await ErroresAsync(respuesta))["codigo"], Is.EqualTo(new[] { "La ruta RN1234 no existe." }));
        Assert.That(await FabricaDeLaApi.LeerTramosAsync(), Is.Empty);
    }

    [Test]
    public async Task CA_2_10_Dos_altas_simultaneas_con_el_mismo_codigo_dejan_un_201_y_un_422()
    {
        using var ana = _api.CrearCliente(Tokens.Carga("ana.carga"));
        using var carla = _api.CrearCliente(Tokens.Carga("carla.carga"));

        var respuestas = await Task.WhenAll(
            ana.PostAsJsonAsync("/tramos", Pedido()),
            carla.PostAsJsonAsync("/tramos", Pedido()));

        Assert.That(respuestas.Select(r => r.StatusCode),
            Is.EquivalentTo(new[] { HttpStatusCode.Created, HttpStatusCode.UnprocessableEntity }));
        var rechazo = respuestas.Single(r => r.StatusCode == HttpStatusCode.UnprocessableEntity);
        Assert.That((await ErroresAsync(rechazo))["codigo"], Is.EqualTo(new[] { "Ya existe un tramo con el código RN99990040." }));
        Assert.That(await FabricaDeLaApi.LeerTramosAsync(), Has.Count.EqualTo(1));
    }

    private static IEnumerable<TestCaseData> Rechazos()
    {
        yield return new TestCaseData("carga", Pedido(superficie: "Asfalto"), HttpStatusCode.BadRequest).SetArgDisplayNames("400");
        yield return new TestCaseData(null, Pedido(), HttpStatusCode.Unauthorized).SetArgDisplayNames("401");
        yield return new TestCaseData("consulta", Pedido(), HttpStatusCode.Forbidden).SetArgDisplayNames("403");
        yield return new TestCaseData("carga", Pedido(inicial: 20m), HttpStatusCode.UnprocessableEntity).SetArgDisplayNames("422");
    }

    [TestCaseSource(nameof(Rechazos))]
    public async Task CA_2_11_Ningun_rechazo_deja_datos_guardados(string? rol, object pedido, HttpStatusCode esperado)
    {
        using var cliente = _api.CrearCliente(rol is null ? null : Tokens.Firmar("ana", rol));

        var respuesta = await cliente.PostAsJsonAsync("/tramos", pedido);

        Assert.That(respuesta.StatusCode, Is.EqualTo(esperado));
        Assert.That((await FabricaDeLaApi.LeerTramosAsync()).Where(t => t.Codigo == "RN99990040"), Is.Empty);
    }

    [Test]
    public async Task CA_2_12_Errores_de_forma_y_de_reglas_responden_400_solo_con_los_de_forma()
    {
        using var cliente = _api.CrearCliente(Tokens.Carga("ana.carga"));

        var respuesta = await cliente.PostAsJsonAsync("/tramos", Pedido(codigo: null, superficie: "Asfalto", inicial: -1m));

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        var errores = await ErroresAsync(respuesta);
        Assert.That(errores.Keys, Is.EquivalentTo(new[] { "codigo", "superficie" }));
        Assert.That(errores["codigo"], Is.EqualTo(new[] { "El código es obligatorio." }));
        Assert.That(errores["superficie"],
            Is.EqualTo(new[] { "La superficie es obligatoria y debe ser una de: Pavimentada, NoPavimentada." }));
        Assert.That(await FabricaDeLaApi.LeerTramosAsync(), Is.Empty);
    }

    [Test]
    public async Task CA_2_7_Varias_reglas_incumplidas_responden_422_con_todos_los_motivos()
    {
        using var cliente = _api.CrearCliente(Tokens.Carga("ana.carga"));

        var respuesta = await cliente.PostAsJsonAsync("/tramos", Pedido("RN99990050", inicial: -1m, final: -2.0001m));

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
        var errores = await ErroresAsync(respuesta);
        Assert.That(errores["progresivaInicial"], Is.EqualTo(new[] { "Las progresivas no pueden ser negativas." }));
        Assert.That(errores["progresivaFinal"], Is.EquivalentTo(new[]
        {
            "Las progresivas no pueden ser negativas.",
            "Las progresivas admiten hasta tres decimales (precisión de un metro).",
            "La progresiva final debe ser mayor que la inicial.",
        }));
    }

    [TestCase("{ esto no es JSON")]
    [TestCase("""{"codigo":"RN99990040","superficie":"Pavimentada","progresivaInicial":"doce","progresivaFinal":18.9}""")]
    public async Task Cuerpo_que_no_es_JSON_valido_o_progresiva_que_no_es_numero_responde_400(string cuerpo)
    {
        using var cliente = _api.CrearCliente(Tokens.Carga("ana.carga"));

        var respuesta = await cliente.PostAsync("/tramos", new StringContent(cuerpo, Encoding.UTF8, "application/json"));

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(await FabricaDeLaApi.LeerTramosAsync(), Is.Empty);
    }
}
