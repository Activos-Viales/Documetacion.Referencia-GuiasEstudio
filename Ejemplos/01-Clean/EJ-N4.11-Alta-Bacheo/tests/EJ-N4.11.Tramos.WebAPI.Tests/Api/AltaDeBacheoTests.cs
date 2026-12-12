using System.Net;
using System.Text.Json;

namespace Tramos.WebAPI.Tests.Api;

/// <summary>
/// El alta del bacheo por la API, sin panel: los criterios de la historia HC-5 y las precisiones del diccionario.
/// Es la otra vía de carga. Lo que el panel muestra como mensaje de un campo es lo que la API responde aquí: un 422
/// con el mensaje del centro y el dato que rompió la regla.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class AltaDeBacheoTests : ApiConBase
{
    private static string Alta(string tramo, string progresivaKm, string areaM2) =>
        $$"""{"tramo":"{{tramo}}","progresivaKm":{{progresivaKm}},"areaM2":{{areaM2}}}""";

    [Test]
    public async Task Alta_valida_201_y_la_consulta_lo_muestra_detectado_en_su_tramo()
    {
        var (estado, respuesta, _) = await PedirAsync(HttpMethod.Post, "/api/bacheos", Alta("RN99990020", "3.25", "1.80"));
        Assert.That(estado, Is.EqualTo(HttpStatusCode.Created));

        var (consulta, _, json) = await PedirAsync(HttpMethod.Get, respuesta.Headers.Location!.AbsolutePath);
        Assert.That(consulta, Is.EqualTo(HttpStatusCode.OK));
        using var documento = JsonDocument.Parse(json);
        Assert.That(documento.RootElement.GetProperty("tramo").GetString(), Is.EqualTo("RN99990020"));
        Assert.That(documento.RootElement.GetProperty("estado").GetString(), Is.EqualTo("Detectado"));

        var (lista, _, _) = await PedirAsync(HttpMethod.Get, "/api/bacheos");
        Assert.That(lista, Is.EqualTo(HttpStatusCode.OK));
    }

    [TestCase("RN99990020", "13", "1.80", "progresivaKm", "El bacheo tiene que estar dentro del tramo: entre ")]
    [TestCase("RN99990020", "3.25", "0", "areaM2", "El área del bacheo tiene que ser mayor que cero.")]
    [TestCase("RN99990020", "3.25", "1.234", "areaM2", "El área del bacheo admite hasta dos decimales.")]
    [TestCase("RN99990020", "3.25", "100000", "areaM2", "El área del bacheo no puede pasar de 99999.99 m².")]
    [TestCase("RN99990099", "3.25", "1.80", "tramo", "No existe el tramo RN99990099.")]
    public async Task Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir(
        string tramo, string progresivaKm, string areaM2, string dato, string mensaje)
    {
        var (estado, _, cuerpo) = await PedirAsync(HttpMethod.Post, "/api/bacheos", Alta(tramo, progresivaKm, areaM2));

        Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
        using var documento = JsonDocument.Parse(cuerpo);
        Assert.That(documento.RootElement.GetProperty("dato").GetString(), Is.EqualTo(dato));
        Assert.That(documento.RootElement.GetProperty("detail").GetString(), Does.StartWith(mensaje));

        var (_, _, lista) = await PedirAsync(HttpMethod.Get, "/api/bacheos");
        Assert.That(lista, Is.EqualTo("[]"), "no se guardó nada");
    }

    [Test]
    public async Task Sin_area_400_lo_rechaza_el_contrato_antes_del_caso_de_uso()
    {
        var (estado, _, cuerpo) = await PedirAsync(HttpMethod.Post, "/api/bacheos",
            """{"tramo":"RN99990020","progresivaKm":3.25}""");

        Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(cuerpo, Does.Contain("AreaM2"));
    }
}
