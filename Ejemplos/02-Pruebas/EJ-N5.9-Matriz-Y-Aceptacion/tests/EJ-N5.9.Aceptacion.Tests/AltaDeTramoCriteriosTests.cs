using System.Net;
using System.Text.Json;
using Tramos.WebAPI.Tests.Api;

namespace Aceptacion.Tests;

/// <summary>
/// Los casos de HC-2 que la matriz encontró a medias: las pruebas de EJ-N4.11 veían el código de respuesta, pero no
/// todo el «entonces» del criterio. Cada caso lleva su historia, su criterio y su id como propiedades: con ellas se
/// filtra (dotnet test --filter "Historia=HC-2") y se traza. La base la arma ApiConBase: el conjunto de ejemplo,
/// borrado, migrado y sembrado antes de cada prueba.
/// </summary>
[Category("Base")]
[NonParallelizable]
[Property("Historia", "HC-2")]
public class AltaDeTramoCriteriosTests : ApiConBase
{
    // HC-2.1: «… entonces queda registrado y puedo consultarlo». La consulta tiene que devolver lo que se dio de alta,
    // no sólo responder 200.
    [Test]
    [Property("Criterio", "HC-2.1")]
    [Property("Caso", "TC-201")]
    public async Task TC201_El_alta_valida_queda_registrada_y_la_consulta_devuelve_lo_dado_de_alta()
    {
        var (estado, respuesta, _) = await PedirAsync(HttpMethod.Post, "/api/tramos",
            """{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}""");
        Assert.That(estado, Is.EqualTo(HttpStatusCode.Created));

        var (consulta, _, json) = await PedirAsync(HttpMethod.Get, respuesta.Headers.Location!.AbsolutePath);
        Assert.That(consulta, Is.EqualTo(HttpStatusCode.OK));
        using var documento = JsonDocument.Parse(json);
        var tramo = documento.RootElement;
        Assert.That(tramo.GetProperty("codigo").GetString(), Is.EqualTo("RN99990040"));
        Assert.That(tramo.GetProperty("superficie").GetString(), Is.EqualTo("Pavimentada"));
        Assert.That(tramo.GetProperty("progresivaOrigenKm").GetDecimal(), Is.EqualTo(20m));
        Assert.That(tramo.GetProperty("progresivaDestinoKm").GetDecimal(), Is.EqualTo(31.5m));
    }

    // HC-2.3: «… entonces el sistema lo rechaza y dice cuál es el formato esperado».
    [Test]
    [Property("Criterio", "HC-2.3")]
    [Property("Caso", "TC-203")]
    public async Task TC203_Un_codigo_con_otro_formato_se_rechaza_diciendo_el_formato_esperado()
    {
        var (estado, _, cuerpo) = await PedirAsync(HttpMethod.Post, "/api/tramos",
            """{"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}""");

        Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
        var detalle = Detalle(cuerpo);
        Assert.That(detalle, Does.Contain("no tiene el formato esperado"));
        Assert.That(detalle, Does.Contain("RN, RH o RI"));
    }

    // HC-2.5: «… entonces el sistema lo rechaza sin guardar nada». El 400 solo no alcanza: hay que mirar la base.
    [TestCase("TC-206", """{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}""")]
    [TestCase("TC-207", """{"codigo":"RN99990040","superficie":"Ripio","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}""")]
    [Property("Criterio", "HC-2.5")]
    public async Task Un_pedido_incompleto_o_fuera_del_catalogo_se_rechaza_sin_guardar_nada(string caso, string pedido)
    {
        var (estado, _, _) = await PedirAsync(HttpMethod.Post, "/api/tramos", pedido);

        Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest), caso);
        Assert.That(await TramosConCodigoAsync("RN99990040"), Is.Zero, $"{caso}: no se guardó nada");
    }

    private static string Detalle(string cuerpo)
    {
        using var documento = JsonDocument.Parse(cuerpo);
        return documento.RootElement.GetProperty("detail").GetString() ?? "";
    }
}
