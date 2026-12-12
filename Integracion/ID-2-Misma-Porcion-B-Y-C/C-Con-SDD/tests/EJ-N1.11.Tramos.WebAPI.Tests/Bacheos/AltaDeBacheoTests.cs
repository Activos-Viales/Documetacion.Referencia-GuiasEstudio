using System.Net;
using System.Net.Http.Json;
using Tramos.Contracts;

namespace Tramos.WebAPI.Tests.Integracion;

/// <summary>Alta válida de un bacheo por la API, en proceso y contra PostGIS real (US1).</summary>
[Category("Integracion")]
public class AltaDeBacheoTests
{
    private FabricaDeLaApi _api = null!;

    [OneTimeSetUp]
    public void CrearApi() => _api = new FabricaDeLaApi();

    [OneTimeTearDown]
    public async Task CerrarApiAsync() => await _api.DisposeAsync();

    [SetUp]
    public Task PrepararAsync() => DatosDeBacheos.PrepararAsync(_api);

    [Test]
    public async Task CA_1_1_Alta_valida_responde_201_y_guarda_el_bacheo_Detectado()
    {
        using var cliente = _api.CrearCliente(Tokens.Carga("carga.demo"));

        var respuesta = await cliente.PostAsJsonAsync("/bacheos", new { codigoTramo = "RN99990020", progresiva = 4.250m, area = 3.75m });

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        var bacheo = await respuesta.Content.ReadFromJsonAsync<BacheoRespuesta>();
        var filas = await FabricaDeLaApi.LeerBacheosAsync();
        Assert.Multiple(() =>
        {
            Assert.That(respuesta.Headers.Location?.ToString(), Is.EqualTo($"/bacheos/{bacheo!.Id}"));
            Assert.That(bacheo.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(bacheo.CodigoTramo, Is.EqualTo("RN99990020"));
            Assert.That(bacheo.Progresiva, Is.EqualTo(4.250m));
            Assert.That(bacheo.Area, Is.EqualTo(3.75m));
            Assert.That(bacheo.Estado, Is.EqualTo("Detectado"));
            Assert.That(filas, Has.Count.EqualTo(1));
            Assert.That(filas[0].Id, Is.EqualTo(bacheo.Id));
            Assert.That(filas[0].TramoCodigo, Is.EqualTo("RN99990020"));
            Assert.That(filas[0].Progresiva, Is.EqualTo(4.250m));
            Assert.That(filas[0].Area, Is.EqualTo(3.75m));
            Assert.That(filas[0].Estado, Is.EqualTo("Detectado"));
        });
    }

    [Test]
    public async Task CA_1_2_Fecha_y_autor_los_asigna_el_servidor_y_la_modificacion_queda_nula()
    {
        using var cliente = _api.CrearCliente(Tokens.Carga("carga.demo"));
        var antes = DateTimeOffset.UtcNow;

        var respuesta = await cliente.PostAsJsonAsync("/bacheos", new
        {
            codigoTramo = "RN99990020",
            progresiva = 4.250m,
            area = 3.75m,
            fechaAlta = "2000-01-01T00:00:00Z",
            autorAlta = "otro",
            fechaModificacion = "2000-01-02T00:00:00Z",
            autorModificacion = "otro",
        });

        var despues = DateTimeOffset.UtcNow;
        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        var bacheo = await respuesta.Content.ReadFromJsonAsync<BacheoRespuesta>();
        var fila = (await FabricaDeLaApi.LeerBacheosAsync()).Single();
        Assert.Multiple(() =>
        {
            Assert.That(fila.AutorAlta, Is.EqualTo("carga.demo"));
            Assert.That(fila.FechaAlta, Is.InRange(antes, despues));
            Assert.That(fila.FechaModificacion, Is.Null);
            Assert.That(fila.AutorModificacion, Is.Null);
            Assert.That(bacheo!.AutorAlta, Is.EqualTo("carga.demo"));
            Assert.That(bacheo.FechaAlta, Is.EqualTo(fila.FechaAlta));
            Assert.That(bacheo.FechaModificacion, Is.Null);
            Assert.That(bacheo.AutorModificacion, Is.Null);
        });
    }

    [Test]
    public async Task CA_1_3_El_codigo_del_tramo_se_guarda_normalizado()
    {
        using var cliente = _api.CrearCliente(Tokens.Carga("carga.demo"));

        var respuesta = await cliente.PostAsJsonAsync("/bacheos", new { codigoTramo = "  rn99990020 ", progresiva = 4.250m, area = 3.75m });

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        Assert.That((await FabricaDeLaApi.LeerBacheosAsync()).Single().TramoCodigo, Is.EqualTo("RN99990020"));
    }

    [Test]
    public async Task CA_1_4_El_estado_del_pedido_se_ignora_y_el_bacheo_queda_Detectado()
    {
        using var cliente = _api.CrearCliente(Tokens.Carga("carga.demo"));

        var respuesta = await cliente.PostAsJsonAsync("/bacheos",
            new { codigoTramo = "RN99990020", progresiva = 4.250m, area = 3.75m, estado = "Reparado" });

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        Assert.That((await FabricaDeLaApi.LeerBacheosAsync()).Single().Estado, Is.EqualTo("Detectado"));
    }

    [Test]
    public async Task CA_1_5_Las_progresivas_de_los_extremos_del_tramo_se_aceptan()
    {
        using var cliente = _api.CrearCliente(Tokens.Carga("carga.demo"));

        var enCero = await cliente.PostAsJsonAsync("/bacheos", new { codigoTramo = "RN99990020", progresiva = 0m, area = 1m });
        var enElFinal = await cliente.PostAsJsonAsync("/bacheos", new { codigoTramo = "RN99990020", progresiva = 12.5m, area = 1m });

        Assert.That(enCero.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        Assert.That(enElFinal.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        Assert.That((await FabricaDeLaApi.LeerBacheosAsync()).Select(f => f.Progresiva), Is.EqualTo(new[] { 0m, 12.5m }));
    }

    [Test]
    public async Task CA_1_6_Dos_bacheos_en_la_misma_progresiva_se_aceptan()
    {
        var primero = await DatosDeBacheos.DarDeAltaAsync(_api, 4.25m);
        var segundo = await DatosDeBacheos.DarDeAltaAsync(_api, 4.25m);

        var filas = await FabricaDeLaApi.LeerBacheosAsync();
        Assert.That(filas.Select(f => f.Id), Is.EqualTo(new[] { primero.Id, segundo.Id }));
    }

    [Test]
    public async Task CA_1_7_Usuario_de_consulta_recibe_403_y_no_se_guarda_nada()
    {
        using var cliente = _api.CrearCliente(Tokens.Consulta("consulta.demo"));

        var respuesta = await cliente.PostAsJsonAsync("/bacheos", new { codigoTramo = "RN99990020", progresiva = 4.25m, area = 3.75m });

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
        Assert.That(await FabricaDeLaApi.LeerBacheosAsync(), Is.Empty);
    }

    [Test]
    public async Task CA_1_8_Sin_usuario_identificado_recibe_401_y_no_se_guarda_nada()
    {
        using var cliente = _api.CrearCliente();

        var respuesta = await cliente.PostAsJsonAsync("/bacheos", new { codigoTramo = "RN99990020", progresiva = 4.25m, area = 3.75m });

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        Assert.That(await FabricaDeLaApi.LeerBacheosAsync(), Is.Empty);
    }
}
