using System.Net;
using System.Text.Json;

namespace Tramos.WebAPI.Tests.Api;

/// <summary>
/// El 422 de una regla del alta nombra el campo que la rompió, en «errors», con la misma forma que el 400 del
/// contrato: así el panel pone el mensaje al lado del campo sin leer el texto. La regla sigue en el dominio o en el
/// caso de uso; el controlador sólo publica el campo que la excepción trae.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class RechazoPorCampoTests : ApiConBase
{
    [TestCase("""{"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}""", 422, "Codigo")]
    [TestCase("""{"codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}""", 422, "Codigo")]
    [TestCase("""{"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}""", 422, "Codigo")]
    [TestCase("""{"superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}""", 422, "Codigo")]
    [TestCase("""{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":-0.5,"progresivaDestinoKm":5}""", 422, "ProgresivaOrigenKm")]
    [TestCase("""{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":1000000,"progresivaDestinoKm":1000001}""", 422, "ProgresivaOrigenKm")]
    [TestCase("""{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":12.3456}""", 422, "ProgresivaDestinoKm")]
    [TestCase("""{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":20}""", 422, "ProgresivaDestinoKm")]
    [TestCase("""{"codigo":"RN99990040","superficie":null,"progresivaOrigenKm":20,"progresivaDestinoKm":31.5}""", 400, "Superficie")]
    [TestCase("""{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}""", 400, "ProgresivaDestinoKm")]
    public async Task El_rechazo_nombra_el_campo_en_errors(string pedido, int estado, string campo)
    {
        var (codigo, _, cuerpo) = await PedirAsync(HttpMethod.Post, "/api/tramos", pedido);
        Assert.That((int)codigo, Is.EqualTo(estado));

        using var documento = JsonDocument.Parse(cuerpo);
        var errores = documento.RootElement.GetProperty("errors").EnumerateObject().Select(p => p.Name).ToArray();
        Assert.That(errores, Is.EqualTo(new[] { campo }));
        Assert.That(await TramosConCodigoAsync("RN99990040"), Is.EqualTo(0), "no se escribió nada");
    }
}
