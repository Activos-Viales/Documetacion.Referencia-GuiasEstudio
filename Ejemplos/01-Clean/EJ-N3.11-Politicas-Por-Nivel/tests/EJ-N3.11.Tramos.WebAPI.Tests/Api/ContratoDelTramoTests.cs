using System.Net;
using System.Text.Json;

namespace Tramos.WebAPI.Tests.Api;

/// <summary>
/// La compuerta del contrato: la respuesta del tramo publica exactamente los campos que alguien decidió, cada uno
/// con su tipo JSON. Si un campo nuevo de la entidad llega a la respuesta, o un campo cambia de forma (un texto que
/// pasa a ser un número o un objeto), falla y dice cuál.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class ContratoDelTramoTests : ApiConBase
{
    // Cada campo como sale en el JSON (camelCase, lo que hace ASP.NET Core por omisión) y su tipo JSON.
    private static readonly string[] CamposDecididos =
    [
        "id: String",
        "codigo: String",
        "superficie: String",
        "progresivaOrigenKm: Number",
        "progresivaDestinoKm: Number",
    ];

    [Test]
    public async Task La_consulta_por_id_publica_solo_los_campos_decididos_con_su_tipo()
    {
        var (alta, respuesta, _) = await PedirAsync(HttpMethod.Post, "/api/tramos",
            """{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}""");
        Assert.That(alta, Is.EqualTo(HttpStatusCode.Created));

        var (estado, _, json) = await PedirAsync(HttpMethod.Get, respuesta.Headers.Location!.AbsolutePath);
        Assert.That(estado, Is.EqualTo(HttpStatusCode.OK));

        using var documento = JsonDocument.Parse(json);
        Assert.That(Forma(documento.RootElement), Is.EquivalentTo(CamposDecididos));
        Assert.That(documento.RootElement.GetProperty("superficie").GetString(), Is.EqualTo("Pavimentada"));
    }

    [Test]
    public async Task Los_tramos_de_una_ruta_publican_solo_los_campos_decididos_con_su_tipo()
    {
        var (estado, _, json) = await PedirAsync(HttpMethod.Get, "/api/tramos?ruta=RN9999");
        Assert.That(estado, Is.EqualTo(HttpStatusCode.OK));

        using var documento = JsonDocument.Parse(json);
        var codigos = documento.RootElement.EnumerateArray().Select(t => t.GetProperty("codigo").GetString());
        Assert.That(codigos, Is.EqualTo(new[] { "RN99990020", "RN99990030" }));
        foreach (var tramo in documento.RootElement.EnumerateArray())
            Assert.That(Forma(tramo), Is.EquivalentTo(CamposDecididos));
    }

    [Test]
    public async Task Una_ruta_sin_tramos_da_una_lista_vacia()
    {
        var (estado, _, json) = await PedirAsync(HttpMethod.Get, "/api/tramos?ruta=RH0001");

        Assert.That(estado, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(json, Is.EqualTo("[]"));
    }

    [Test]
    public async Task Sin_la_ruta_400()
    {
        var (estado, _, cuerpo) = await PedirAsync(HttpMethod.Get, "/api/tramos");

        Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(cuerpo, Does.Contain("ruta"));
    }

    /// <summary>Los campos de un objeto JSON, cada uno con su tipo: «nombre: tipo».</summary>
    private static string[] Forma(JsonElement objeto) =>
        objeto.EnumerateObject().Select(p => $"{p.Name}: {p.Value.ValueKind}").ToArray();
}
