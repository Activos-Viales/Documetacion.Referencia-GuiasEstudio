using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Hallazgos.Receptor.Tests;

/// <summary>
/// Lo que T-N13.6.3 pregunta: ¿por qué el servidor no duplica un envío doble? Y lo que pregunta T-N13.8.3:
/// ¿qué devuelve si llega dos veces, y con la sesión vencida? Los datos son ILUSTRATIVOS.
/// </summary>
public class EnvioIdempotenteTests
{
    private const string Agente = "agente.norte";

    private static object Hallazgo(string clave, string clasificacion = "bache") => new
    {
        accion = "hallazgos.alta",
        coleccion = "hallazgos",
        idDelDocumento = "h-0001",
        claveIdempotencia = clave,
        versionContenido = "1.0.0",
        versionesDeReferencia = new Dictionary<string, int> { ["plan"] = 3 },
        datos = new { clasificacion, tramo = "RN99990020", progresivaKm = 3.25 }
    };

    private static async Task<int> Registros(HttpClient cliente) =>
        (await cliente.GetFromJsonAsync<JsonElement>("/envios")).GetArrayLength();

    [Test]
    public async Task El_mismo_envio_dos_veces_deja_un_registro()
    {
        using var receptor = new ReceptorDePrueba();
        var cliente = receptor.ClienteDe(Agente);

        var primero = await cliente.PostAsJsonAsync("/acciones/hallazgos.alta", Hallazgo("k-1"));
        var segundo = await cliente.PostAsJsonAsync("/acciones/hallazgos.alta", Hallazgo("k-1"));

        Assert.That(primero.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        Assert.That(segundo.StatusCode, Is.EqualTo(HttpStatusCode.OK), "el reenvío es «repetido», no otro alta");
        Assert.That(await Registros(cliente), Is.EqualTo(1));
    }

    [Test]
    public async Task Dos_envios_a_la_vez_con_la_misma_clave_dejan_un_registro()
    {
        using var receptor = new ReceptorDePrueba();
        var cliente = receptor.ClienteDe(Agente);

        var respuestas = await Task.WhenAll(Enumerable.Range(0, 4)
            .Select(_ => cliente.PostAsJsonAsync("/acciones/hallazgos.alta", Hallazgo("k-2"))));

        Assert.That(respuestas.Count(r => r.StatusCode == HttpStatusCode.Created), Is.EqualTo(1));
        Assert.That(respuestas.Count(r => r.StatusCode == HttpStatusCode.OK), Is.EqualTo(3));
        Assert.That(await Registros(cliente), Is.EqualTo(1));
    }

    [Test]
    public async Task Dos_claves_distintas_son_dos_registros()
    {
        using var receptor = new ReceptorDePrueba();
        var cliente = receptor.ClienteDe(Agente);

        await cliente.PostAsJsonAsync("/acciones/hallazgos.alta", Hallazgo("k-3"));
        await cliente.PostAsJsonAsync("/acciones/hallazgos.alta", Hallazgo("k-4"));

        Assert.That(await Registros(cliente), Is.EqualTo(2));
    }

    [Test]
    public async Task Sin_token_es_401_y_no_escribe()
    {
        using var receptor = new ReceptorDePrueba();

        var sinToken = await receptor.ClienteDe(null).PostAsJsonAsync("/acciones/hallazgos.alta", Hallazgo("k-5"));

        Assert.That(sinToken.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        Assert.That(await Registros(receptor.ClienteDe(Agente)), Is.EqualTo(0));
    }

    [Test]
    public async Task El_autor_sale_del_token_aunque_el_cuerpo_traiga_otro()
    {
        using var receptor = new ReceptorDePrueba();
        var cliente = receptor.ClienteDe(Agente);
        var conAutorFalso = new
        {
            accion = "hallazgos.alta", coleccion = "hallazgos", idDelDocumento = "h-0001", claveIdempotencia = "k-6",
            versionContenido = "1.0.0", autor = "otra.persona", datos = new { clasificacion = "bache" }
        };

        var respuesta = await cliente.PostAsJsonAsync("/acciones/hallazgos.alta", conAutorFalso);
        var recibo = await respuesta.Content.ReadFromJsonAsync<JsonElement>();

        Assert.That(recibo.GetProperty("autor").GetString(), Is.EqualTo(Agente));
    }

    [Test]
    public async Task La_clave_de_otra_identidad_es_403()
    {
        using var receptor = new ReceptorDePrueba();
        await receptor.ClienteDe(Agente).PostAsJsonAsync("/acciones/hallazgos.alta", Hallazgo("k-7"));

        var ajena = await receptor.ClienteDe("agente.sur").PostAsJsonAsync("/acciones/hallazgos.alta", Hallazgo("k-7"));

        Assert.That(ajena.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
    }

    [Test]
    public async Task La_misma_clave_con_otro_cuerpo_es_409()
    {
        using var receptor = new ReceptorDePrueba();
        var cliente = receptor.ClienteDe(Agente);
        await cliente.PostAsJsonAsync("/acciones/hallazgos.alta", Hallazgo("k-8"));

        var otro = await cliente.PostAsJsonAsync("/acciones/hallazgos.alta", Hallazgo("k-8", "banquina"));

        Assert.That(otro.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
        Assert.That(await Registros(cliente), Is.EqualTo(1));
    }

    [Test]
    public async Task El_encabezado_y_el_cuerpo_tienen_que_decir_la_misma_clave()
    {
        using var receptor = new ReceptorDePrueba();
        var cliente = receptor.ClienteDe(Agente);
        using var pedido = new HttpRequestMessage(HttpMethod.Post, "/acciones/hallazgos.alta")
        {
            Content = JsonContent.Create(Hallazgo("k-9"))
        };
        pedido.Headers.Add("Idempotency-Key", "otra-clave");

        var respuesta = await cliente.SendAsync(pedido);

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [Test]
    public async Task Una_respuesta_enviada_dos_veces_deja_un_registro()
    {
        using var receptor = new ReceptorDePrueba();
        var cliente = receptor.ClienteDe(Agente);
        var respuesta = new
        {
            claveIdempotencia = "r-1", encuestaId = "estado-de-banquina", versionDefinicion = 1,
            versionContenido = "1.0.0", registradaEn = "2026-12-09T10:00:00-03:00",
            valores = new Dictionary<string, object> { ["estado"] = "regular" }
        };

        var primero = await cliente.PostAsJsonAsync("/respuestas", respuesta);
        var segundo = await cliente.PostAsJsonAsync("/respuestas", respuesta);

        Assert.That(primero.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        Assert.That(segundo.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(await Registros(cliente), Is.EqualTo(1));
    }

    [Test]
    public async Task Las_referencias_vienen_con_su_version()
    {
        using var receptor = new ReceptorDePrueba();
        var cliente = receptor.ClienteDe(Agente);

        var plan = await cliente.GetFromJsonAsync<JsonElement>("/referencias/plan");
        var noHay = await cliente.GetAsync("/referencias/zonas");

        Assert.That(plan.GetProperty("version").GetInt32(), Is.EqualTo(3));
        Assert.That(noHay.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }
}
