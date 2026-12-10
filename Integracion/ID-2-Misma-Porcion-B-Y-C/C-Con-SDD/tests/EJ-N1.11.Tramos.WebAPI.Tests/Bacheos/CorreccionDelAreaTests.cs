using System.Net;
using System.Net.Http.Json;
using Tramos.Contracts;

namespace Tramos.WebAPI.Tests.Integracion;

/// <summary>Corrección del área de un bacheo por la API, contra PostGIS real (US4).</summary>
[Category("Integracion")]
public class CorreccionDelAreaTests
{
    private FabricaDeLaApi _api = null!;

    [OneTimeSetUp]
    public void CrearApi() => _api = new FabricaDeLaApi();

    [OneTimeTearDown]
    public async Task CerrarApiAsync() => await _api.DisposeAsync();

    [SetUp]
    public Task PrepararAsync() => DatosDeBacheos.PrepararAsync(_api);

    private async Task<HttpResponseMessage> CorregirAsync(Guid id, object pedido, string? token = null)
    {
        using var cliente = _api.CrearCliente(token ?? Tokens.Carga("carga.demo2"));
        return await cliente.PutAsJsonAsync($"/bacheos/{id}/area", pedido);
    }

    [Test]
    public async Task CA_4_1_Correccion_valida_responde_200_y_cambia_solo_el_area()
    {
        var creado = await DatosDeBacheos.DarDeAltaAsync(_api);
        var antes = (await FabricaDeLaApi.LeerBacheosAsync()).Single();

        var respuesta = await CorregirAsync(creado.Id, new { area = 4.10m });

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var bacheo = await respuesta.Content.ReadFromJsonAsync<BacheoRespuesta>();
        var fila = (await FabricaDeLaApi.LeerBacheosAsync()).Single();
        Assert.That(bacheo!.Area, Is.EqualTo(4.10m));
        Assert.That(fila with { FechaModificacion = null, AutorModificacion = null },
            Is.EqualTo(antes with { Area = 4.10m }));
    }

    [Test]
    public async Task CA_4_2_Fecha_y_autor_de_la_modificacion_los_asigna_el_servidor_sin_tocar_el_alta()
    {
        var creado = await DatosDeBacheos.DarDeAltaAsync(_api, autor: "carga.demo");
        var alta = (await FabricaDeLaApi.LeerBacheosAsync()).Single();
        var antes = DateTimeOffset.UtcNow;

        var respuesta = await CorregirAsync(creado.Id, new
        {
            area = 4.10m,
            fechaModificacion = "2000-01-01T00:00:00Z",
            autorModificacion = "otro",
        });

        var despues = DateTimeOffset.UtcNow;
        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var bacheo = await respuesta.Content.ReadFromJsonAsync<BacheoRespuesta>();
        var fila = (await FabricaDeLaApi.LeerBacheosAsync()).Single();
        Assert.Multiple(() =>
        {
            Assert.That(fila.AutorModificacion, Is.EqualTo("carga.demo2"));
            Assert.That(fila.FechaModificacion, Is.InRange(antes, despues));
            Assert.That(fila.AutorAlta, Is.EqualTo("carga.demo"));
            Assert.That(fila.FechaAlta, Is.EqualTo(alta.FechaAlta));
            Assert.That(bacheo!.AutorModificacion, Is.EqualTo("carga.demo2"));
            Assert.That(bacheo.FechaModificacion, Is.EqualTo(fila.FechaModificacion));
            Assert.That(bacheo.AutorAlta, Is.EqualTo("carga.demo"));
        });
    }

    [TestCase(0, HttpStatusCode.UnprocessableEntity)]
    [TestCase(10000000, HttpStatusCode.UnprocessableEntity)]
    [TestCase(3.755, HttpStatusCode.BadRequest)]
    public async Task CA_4_3_Area_invalida_se_rechaza_y_la_fila_no_cambia(decimal area, HttpStatusCode esperado)
    {
        var creado = await DatosDeBacheos.DarDeAltaAsync(_api);
        var antes = (await FabricaDeLaApi.LeerBacheosAsync()).Single();

        var respuesta = await CorregirAsync(creado.Id, new { area });

        Assert.That(respuesta.StatusCode, Is.EqualTo(esperado));
        Assert.That(respuesta.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
        Assert.That((await FabricaDeLaApi.LeerBacheosAsync()).Single(), Is.EqualTo(antes));
    }

    [Test]
    public async Task CA_4_4_Sin_area_responde_400_y_la_fila_no_cambia()
    {
        var creado = await DatosDeBacheos.DarDeAltaAsync(_api);
        var antes = (await FabricaDeLaApi.LeerBacheosAsync()).Single();

        var respuesta = await CorregirAsync(creado.Id, new { });

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That((await FabricaDeLaApi.LeerBacheosAsync()).Single(), Is.EqualTo(antes));
    }

    [Test]
    public async Task CA_4_5_Corregir_un_bacheo_reparado_responde_200_y_sigue_Reparado()
    {
        var creado = await DatosDeBacheos.DarDeAltaAsync(_api);
        using (var cliente = _api.CrearCliente(Tokens.Carga("carga.demo")))
            Assert.That((await cliente.PostAsync($"/bacheos/{creado.Id}/reparacion", null)).StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var respuesta = await CorregirAsync(creado.Id, new { area = 5m });

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var fila = (await FabricaDeLaApi.LeerBacheosAsync()).Single();
        Assert.That(fila.Area, Is.EqualTo(5m));
        Assert.That(fila.Estado, Is.EqualTo("Reparado"));
        Assert.That((await respuesta.Content.ReadFromJsonAsync<BacheoRespuesta>())!.Estado, Is.EqualTo("Reparado"));
    }

    [Test]
    public async Task CA_4_6_Identificador_inexistente_responde_404()
    {
        var respuesta = await CorregirAsync(Guid.NewGuid(), new { area = 4.10m });

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        Assert.That(respuesta.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
    }

    [Test]
    public async Task CA_4_7_Consulta_recibe_403_y_sin_usuario_401_sin_cambiar_la_fila()
    {
        var creado = await DatosDeBacheos.DarDeAltaAsync(_api);
        var antes = (await FabricaDeLaApi.LeerBacheosAsync()).Single();

        var deConsulta = await CorregirAsync(creado.Id, new { area = 4.10m }, Tokens.Consulta("consulta.demo"));
        using var anonimo = _api.CrearCliente();
        var sinToken = await anonimo.PutAsJsonAsync($"/bacheos/{creado.Id}/area", new { area = 4.10m });

        Assert.That(deConsulta.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
        Assert.That(sinToken.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        Assert.That((await FabricaDeLaApi.LeerBacheosAsync()).Single(), Is.EqualTo(antes));
    }
}
