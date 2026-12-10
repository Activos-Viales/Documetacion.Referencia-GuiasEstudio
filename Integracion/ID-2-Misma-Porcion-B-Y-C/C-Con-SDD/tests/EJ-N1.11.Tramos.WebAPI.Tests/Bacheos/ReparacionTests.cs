using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Tramos.Contracts;

namespace Tramos.WebAPI.Tests.Integracion;

/// <summary>Marcar reparado un bacheo por la API, contra PostGIS real (US5).</summary>
[Category("Integracion")]
public class ReparacionTests
{
    private FabricaDeLaApi _api = null!;

    [OneTimeSetUp]
    public void CrearApi() => _api = new FabricaDeLaApi();

    [OneTimeTearDown]
    public async Task CerrarApiAsync() => await _api.DisposeAsync();

    [SetUp]
    public Task PrepararAsync() => DatosDeBacheos.PrepararAsync(_api);

    private async Task<HttpResponseMessage> MarcarAsync(Guid id, string? token = null, HttpContent? cuerpo = null)
    {
        using var cliente = _api.CrearCliente(token ?? Tokens.Carga("carga.demo2"));
        return await cliente.PostAsync($"/bacheos/{id}/reparacion", cuerpo);
    }

    [Test]
    public async Task CA_5_1_Marcar_reparado_responde_200_y_el_inventario_lo_muestra_Reparado()
    {
        var creado = await DatosDeBacheos.DarDeAltaAsync(_api);
        var antes = (await FabricaDeLaApi.LeerBacheosAsync()).Single();

        var respuesta = await MarcarAsync(creado.Id);

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That((await respuesta.Content.ReadFromJsonAsync<BacheoRespuesta>())!.Estado, Is.EqualTo("Reparado"));
        var fila = (await FabricaDeLaApi.LeerBacheosAsync()).Single();
        Assert.That(fila with { FechaModificacion = null, AutorModificacion = null }, Is.EqualTo(antes with { Estado = "Reparado" }));
        using var cliente = _api.CrearCliente(Tokens.Consulta("consulta.demo"));
        var inventario = await cliente.GetFromJsonAsync<BacheoRespuesta[]>("/tramos/codigo/RN99990020/bacheos");
        Assert.That(inventario!.Single().Estado, Is.EqualTo("Reparado"));
    }

    [Test]
    public async Task CA_5_2_Fecha_y_autor_los_asigna_el_servidor_y_un_cuerpo_se_ignora()
    {
        var creado = await DatosDeBacheos.DarDeAltaAsync(_api, autor: "carga.demo");
        var alta = (await FabricaDeLaApi.LeerBacheosAsync()).Single();
        var antes = DateTimeOffset.UtcNow;

        var respuesta = await MarcarAsync(creado.Id, cuerpo: JsonContent.Create(new
        {
            fechaReparacion = "2000-01-01T00:00:00Z",
            fechaModificacion = "2000-01-01T00:00:00Z",
            autorModificacion = "otro",
            estado = "Detectado",
        }));

        var despues = DateTimeOffset.UtcNow;
        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var fila = (await FabricaDeLaApi.LeerBacheosAsync()).Single();
        Assert.Multiple(() =>
        {
            Assert.That(fila.Estado, Is.EqualTo("Reparado"));
            Assert.That(fila.AutorModificacion, Is.EqualTo("carga.demo2"));
            Assert.That(fila.FechaModificacion, Is.InRange(antes, despues));
            Assert.That(fila.AutorAlta, Is.EqualTo("carga.demo"));
            Assert.That(fila.FechaAlta, Is.EqualTo(alta.FechaAlta));
        });
    }

    [Test]
    public async Task CA_5_3_Marcarlo_otra_vez_responde_422_y_no_cambia_la_modificacion()
    {
        var creado = await DatosDeBacheos.DarDeAltaAsync(_api);
        Assert.That((await MarcarAsync(creado.Id)).StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var antes = (await FabricaDeLaApi.LeerBacheosAsync()).Single();

        var respuesta = await MarcarAsync(creado.Id, Tokens.Carga("carga.demo"));

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
        Assert.That(respuesta.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        Assert.That(json.RootElement.GetProperty("errors").GetProperty("estado")[0].GetString(),
            Is.EqualTo("El bacheo ya está reparado."));
        Assert.That((await FabricaDeLaApi.LeerBacheosAsync()).Single(), Is.EqualTo(antes));
    }

    [Test]
    public async Task CA_5_4_Dos_reparaciones_simultaneas_dejan_un_200_y_un_422()
    {
        var creado = await DatosDeBacheos.DarDeAltaAsync(_api);

        var respuestas = await Task.WhenAll(
            MarcarAsync(creado.Id, Tokens.Carga("carga.demo")),
            MarcarAsync(creado.Id, Tokens.Carga("carga.demo2")));

        Assert.That(respuestas.Select(r => r.StatusCode),
            Is.EquivalentTo(new[] { HttpStatusCode.OK, HttpStatusCode.UnprocessableEntity }));
        var fila = (await FabricaDeLaApi.LeerBacheosAsync()).Single();
        Assert.That(fila.Estado, Is.EqualTo("Reparado"));
        Assert.That(fila.AutorModificacion, Is.AnyOf("carga.demo", "carga.demo2"));
    }

    [Test]
    public async Task CA_5_5_Identificador_inexistente_responde_404()
    {
        var respuesta = await MarcarAsync(Guid.NewGuid());

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        Assert.That(respuesta.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
    }

    [Test]
    public async Task CA_5_6_Consulta_recibe_403_y_sin_usuario_401_sin_cambiar_la_fila()
    {
        var creado = await DatosDeBacheos.DarDeAltaAsync(_api);
        var antes = (await FabricaDeLaApi.LeerBacheosAsync()).Single();

        var deConsulta = await MarcarAsync(creado.Id, Tokens.Consulta("consulta.demo"));
        using var anonimo = _api.CrearCliente();
        var sinToken = await anonimo.PostAsync($"/bacheos/{creado.Id}/reparacion", null);

        Assert.That(deConsulta.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
        Assert.That(sinToken.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        Assert.That((await FabricaDeLaApi.LeerBacheosAsync()).Single(), Is.EqualTo(antes));
    }
}
