using System.Net;
using System.Text.Json;
using Tramos.WebAPI.Tests.Api;

namespace Aceptacion.Tests;

/// <summary>
/// El caso de HC-5 que la matriz encontró a medias: la prueba de EJ-N4.11 mira que el mensaje empiece con
/// «… entre », pero no que diga entre qué progresivas. El tramo RN99990020 del conjunto de ejemplo va de 0 a 12,5 km.
/// </summary>
[Category("Base")]
[NonParallelizable]
[Property("Historia", "HC-5")]
public class AltaDeBacheoCriteriosTests : ApiConBase
{
    // HC-5.2: «… entonces el sistema la rechaza y dice entre qué progresivas tiene que estar».
    [Test]
    [Property("Criterio", "HC-5.2")]
    [Property("Caso", "TC-502")]
    public async Task TC502_Una_progresiva_fuera_del_tramo_se_rechaza_diciendo_entre_que_progresivas()
    {
        var (estado, _, cuerpo) = await PedirAsync(HttpMethod.Post, "/api/bacheos",
            """{"tramo":"RN99990020","progresivaKm":13,"areaM2":1.80}""");

        Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
        using var documento = JsonDocument.Parse(cuerpo);
        Assert.That(documento.RootElement.GetProperty("dato").GetString(), Is.EqualTo("progresivaKm"));
        var detalle = documento.RootElement.GetProperty("detail").GetString();
        Assert.That(detalle, Does.Contain("entre 0"), "la progresiva de origen del tramo");
        Assert.That(detalle, Does.Contain("12.5"), "la progresiva de destino del tramo");
    }
}
