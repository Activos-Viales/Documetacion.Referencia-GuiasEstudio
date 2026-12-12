using System.Net;
using System.Text.Json;

namespace Tramos.WebAPI.Tests.Api;

/// <summary>
/// Lo que el ABM del panel le pide a la API, sin panel: la página de la lista (con filtro, orden y corte), la
/// modificación (HC-4) y la baja. Cada rechazo del centro es un 422 con el mensaje y, si la regla es de un dato, el dato.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class AbmDelTramoTests : ApiConBase
{
    private const string Rn99990030 = "/api/tramos/";

    private async Task<string> IdDe(string codigo)
    {
        var (_, _, json) = await PedirAsync(HttpMethod.Get, "/api/tramos?ruta=" + codigo[..6]);
        using var documento = JsonDocument.Parse(json);
        return documento.RootElement.EnumerateArray().Single(t => t.GetProperty("codigo").GetString() == codigo)
            .GetProperty("id").GetString()!;
    }

    [Test]
    public async Task Modificar_la_superficie_204_y_la_consulta_muestra_la_nueva()
    {
        var id = await IdDe("RN99990030");

        var (estado, _, cuerpo) = await PedirAsync(HttpMethod.Put, Rn99990030 + id,
            """{"superficie":"Pavimentada","progresivaOrigenKm":12.5,"progresivaDestinoKm":20}""");
        Assert.That(estado, Is.EqualTo(HttpStatusCode.NoContent));
        Assert.That(cuerpo, Is.Empty);

        var (_, _, json) = await PedirAsync(HttpMethod.Get, Rn99990030 + id);
        Assert.That(json, Does.Contain("\"superficie\":\"Pavimentada\""));
    }

    [Test]
    public async Task Modificar_con_destino_menor_que_origen_422_con_el_dato_y_el_tramo_queda_como_estaba()
    {
        var id = await IdDe("RN99990030");

        var (estado, _, cuerpo) = await PedirAsync(HttpMethod.Put, Rn99990030 + id,
            """{"superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":12.5}""");

        Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
        using var documento = JsonDocument.Parse(cuerpo);
        Assert.That(documento.RootElement.GetProperty("dato").GetString(), Is.EqualTo("progresivaDestinoKm"));
        var (_, _, json) = await PedirAsync(HttpMethod.Get, Rn99990030 + id);
        Assert.That(json, Does.Contain("\"superficie\":\"NoPavimentada\"").And.Contain("\"progresivaOrigenKm\":12.5"));
    }

    [Test]
    public async Task Modificar_con_una_superficie_fuera_del_catalogo_400_y_uno_que_no_existe_404()
    {
        var id = await IdDe("RN99990030");
        var (malFormado, _, _) = await PedirAsync(HttpMethod.Put, Rn99990030 + id,
            """{"superficie":"Ripio","progresivaOrigenKm":12.5,"progresivaDestinoKm":20}""");
        var (noExiste, _, _) = await PedirAsync(HttpMethod.Put, Rn99990030 + Guid.Empty,
            """{"superficie":"Pavimentada","progresivaOrigenKm":12.5,"progresivaDestinoKm":20}""");

        Assert.That(malFormado, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(noExiste, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task La_baja_de_un_tramo_sin_bacheos_204_y_despues_404()
    {
        var id = await IdDe("RN99990030");

        var (estado, _, _) = await PedirAsync(HttpMethod.Delete, Rn99990030 + id);
        var (despues, _, _) = await PedirAsync(HttpMethod.Get, Rn99990030 + id);

        Assert.That(estado, Is.EqualTo(HttpStatusCode.NoContent));
        Assert.That(despues, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task La_baja_de_un_tramo_con_bacheos_422_y_el_tramo_sigue()
    {
        await AgregarBacheoAsync("RN99990020", 3.25m, 1.80m);
        var id = await IdDe("RN99990020");

        var (estado, _, cuerpo) = await PedirAsync(HttpMethod.Delete, Rn99990030 + id);
        var (despues, _, _) = await PedirAsync(HttpMethod.Get, Rn99990030 + id);

        Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
        Assert.That(cuerpo, Does.Contain("El tramo RN99990020 tiene bacheos: no se puede dar de baja."));
        Assert.That(despues, Is.EqualTo(HttpStatusCode.OK));
    }

    [Test]
    public async Task La_pagina_3_de_10_con_23_tramos_trae_3_y_el_total()
    {
        for (var n = 1; n <= 21; n++)
        {
            var (alta, _, _) = await PedirSinMostrarAsync(HttpMethod.Post, "/api/tramos",
                $$"""{"codigo":"RN9998{{n * 10:0000}}","superficie":"Pavimentada","progresivaOrigenKm":{{(n - 1) * 5}},"progresivaDestinoKm":{{n * 5}}}""");
            Assert.That(alta, Is.EqualTo(HttpStatusCode.Created));
        }

        var (estado, _, json) = await PedirAsync(HttpMethod.Get, "/api/tramos/pagina?page=3&size=10&orden=codigo");

        Assert.That(estado, Is.EqualTo(HttpStatusCode.OK));
        using var documento = JsonDocument.Parse(json);
        Assert.That(documento.RootElement.GetProperty("total").GetInt32(), Is.EqualTo(23));
        Assert.That(documento.RootElement.GetProperty("tramos").GetArrayLength(), Is.EqualTo(3));
    }

    [TestCase("/api/tramos/pagina?page=0")]
    [TestCase("/api/tramos/pagina?size=7")]
    [TestCase("/api/tramos/pagina?orden=nombre")]
    [TestCase("/api/tramos/pagina?page=abc")]
    public async Task Un_parametro_fuera_de_su_lista_400(string ruta)
    {
        var (estado, _, _) = await PedirAsync(HttpMethod.Get, ruta);

        Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    /// <summary>Un pedido sin imprimirlo: para las 21 altas que preparan la página.</summary>
    private async Task<(HttpStatusCode, HttpResponseMessage, string)> PedirSinMostrarAsync(HttpMethod metodo, string ruta, string json)
    {
        using var pedido = new HttpRequestMessage(metodo, ruta) { Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json") };
        var respuesta = await Cliente.SendAsync(pedido);
        return (respuesta.StatusCode, respuesta, await respuesta.Content.ReadAsStringAsync());
    }
}
