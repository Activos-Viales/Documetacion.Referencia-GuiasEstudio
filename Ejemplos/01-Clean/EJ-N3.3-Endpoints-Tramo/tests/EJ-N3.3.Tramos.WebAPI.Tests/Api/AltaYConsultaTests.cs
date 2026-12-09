using System.Net;
using System.Text.Json;

namespace Tramos.WebAPI.Tests.Api;

/// <summary>
/// El alta (POST /api/tramos) y la consulta (GET /api/tramos/{id}) con cada código de respuesta: los criterios de
/// HC-2 del caso y los del contrato. El controlador no tiene reglas: los 422 salen del dominio y del caso de uso, y
/// los 400 del contrato de entrada, antes de llegar a la acción.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class AltaYConsultaTests : ApiConBase
{
    private const string AltaValida =
        """{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}""";

    [Test]
    public async Task Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200()
    {
        var (estado, respuesta, cuerpo) = await PedirAsync(HttpMethod.Post, "/api/tramos", AltaValida);
        Assert.That(estado, Is.EqualTo(HttpStatusCode.Created));
        Assert.That(cuerpo, Is.Empty);

        var (consulta, _, json) = await PedirAsync(HttpMethod.Get, respuesta.Headers.Location!.AbsolutePath);
        Assert.That(consulta, Is.EqualTo(HttpStatusCode.OK));

        // La consulta devuelve la entidad tal cual (a propósito; EJ-N3.16 lo corrige): los campos que salen.
        using var documento = JsonDocument.Parse(json);
        var campos = documento.RootElement.EnumerateObject().Select(p => $"{p.Name} ({p.Value.ValueKind})");
        TestContext.Out.WriteLine($"Campos publicados: {string.Join(", ", campos)}");
    }

    [Test]
    public async Task El_mismo_codigo_otra_vez_422_lo_rechaza_el_caso_de_uso()
    {
        await PedirAsync(HttpMethod.Post, "/api/tramos", AltaValida);
        var (estado, _, cuerpo) = await PedirAsync(HttpMethod.Post, "/api/tramos", AltaValida);

        Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
        Assert.That(cuerpo, Does.Contain("Ya existe un tramo con el código RN99990040."));
        Assert.That(await TramosConCodigoAsync("RN99990040"), Is.EqualTo(1));
    }

    [Test]
    public async Task Una_ruta_que_no_existe_422_lo_rechaza_el_caso_de_uso_sin_escribir()
    {
        var (estado, _, cuerpo) = await PedirAsync(HttpMethod.Post, "/api/tramos",
            """{"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}""");

        Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
        Assert.That(cuerpo, Does.Contain("La ruta RN1234 no existe."));
        Assert.That(await TramosConCodigoAsync("RN12340010"), Is.Zero);
    }

    [Test]
    public async Task Un_codigo_con_otro_formato_422_lo_rechaza_el_dominio()
    {
        var (estado, _, _) = await PedirAsync(HttpMethod.Post, "/api/tramos",
            """{"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}""");

        Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
    }

    [Test]
    public async Task Destino_menor_que_el_origen_422_lo_rechaza_el_dominio()
    {
        var (estado, _, _) = await PedirAsync(HttpMethod.Post, "/api/tramos",
            """{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":31.5,"progresivaDestinoKm":20}""");

        Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
        Assert.That(await TramosConCodigoAsync("RN99990040"), Is.Zero);
    }

    [Test]
    public async Task Falta_un_dato_400_sin_llegar_a_la_accion()
    {
        var (estado, _, cuerpo) = await PedirAsync(HttpMethod.Post, "/api/tramos",
            """{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}""");

        Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(cuerpo, Does.Contain("ProgresivaDestinoKm"));
    }

    [TestCase("Ripio")]
    [TestCase("pavimentada")]
    public async Task Una_superficie_fuera_del_catalogo_400(string superficie)
    {
        var (estado, _, cuerpo) = await PedirAsync(HttpMethod.Post, "/api/tramos",
            $$"""{"codigo":"RN99990040","superficie":"{{superficie}}","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}""");

        Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(cuerpo, Does.Contain("Superficie"));
    }

    [Test]
    public async Task Un_cuerpo_que_no_es_JSON_400()
    {
        var (estado, _, _) = await PedirAsync(HttpMethod.Post, "/api/tramos", """{"codigo":"RN99990040",""");

        Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [Test]
    public async Task Un_id_que_no_existe_404()
    {
        var (estado, _, _) = await PedirAsync(HttpMethod.Get, $"/api/tramos/{Guid.Empty}");

        Assert.That(estado, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task Un_verbo_que_el_controlador_no_tiene_405()
    {
        var (estado, _, _) = await PedirAsync(HttpMethod.Delete, $"/api/tramos/{Guid.Empty}");

        Assert.That(estado, Is.EqualTo(HttpStatusCode.MethodNotAllowed));
    }
}
