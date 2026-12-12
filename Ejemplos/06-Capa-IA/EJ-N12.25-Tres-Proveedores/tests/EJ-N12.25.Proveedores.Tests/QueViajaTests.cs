using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.AI;
using Tramos.Application.Bacheos;
using Tramos.Infrastructure.AI;

namespace Tramos.Proveedores.Tests;

/// <summary>
/// El mismo adaptador del puerto (ExtractorDeBacheo) con los tres proveedores, sin red: qué pedido arma cada
/// adaptador para la misma propuesta. Así se ve qué viaja y qué se descarta (num_ctx, temperatura, formato).
/// La respuesta es fija y escrita para la prueba: no es la del proveedor.
/// </summary>
public class QueViajaTests
{
    private const string Texto = "Anotá un bacheo en el km 3,2 del tramo RN99990020. No medí el área.";
    private const string Propuesta = """{"codigoDeTramo":"RN99990020","progresivaKm":3.2,"areaM2":null}""";

    private static string RespuestaFija(string proveedor) => proveedor switch
    {
        "ollama" => new JsonObject
        {
            ["model"] = "modelo-de-prueba", ["created_at"] = "2026-12-09T00:00:00Z",
            ["message"] = new JsonObject { ["role"] = "assistant", ["content"] = Propuesta },
            ["done"] = true, ["done_reason"] = "stop",
        }.ToJsonString(),
        "gemini" => new JsonObject
        {
            ["id"] = "respuesta-fija", ["object"] = "chat.completion", ["created"] = 1, ["model"] = "modelo-de-prueba",
            ["choices"] = new JsonArray(new JsonObject
            {
                ["index"] = 0, ["finish_reason"] = "stop",
                ["message"] = new JsonObject { ["role"] = "assistant", ["content"] = Propuesta },
            }),
            ["usage"] = new JsonObject { ["prompt_tokens"] = 1, ["completion_tokens"] = 1, ["total_tokens"] = 2 },
        }.ToJsonString(),
        _ => new JsonObject
        {
            ["id"] = "respuesta-fija", ["type"] = "message", ["role"] = "assistant", ["model"] = "modelo-de-prueba",
            ["content"] = new JsonArray(new JsonObject { ["type"] = "text", ["text"] = Propuesta }),
            ["stop_reason"] = "end_turn", ["stop_sequence"] = null,
            ["usage"] = new JsonObject { ["input_tokens"] = 1, ["output_tokens"] = 1 },
        }.ToJsonString(),
    };

    private static OpcionesDeProveedor Opciones(string proveedor, float? temperatura, int? contexto, string modelo = "modelo-de-prueba") => new()
    {
        Proveedor = proveedor,
        Endpoint = proveedor == "ollama" ? "http://localhost:11435" : null,
        Modelo = modelo,
        Clave = proveedor == "ollama" ? null : "clave-de-prueba",   // no es una clave: no sale de esta máquina
        Temperatura = temperatura,
        Contexto = contexto,
    };

    private static void Mostrar(string proveedor, HttpEspia espia)
    {
        TestContext.Out.WriteLine($"{proveedor}: {espia.Metodo} {espia.Direccion}");
        TestContext.Out.WriteLine($"cabeceras: {string.Join(", ", espia.Cabeceras)}");
        TestContext.Out.WriteLine(JsonNode.Parse(espia.Cuerpo!)!.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
    }

    private static async Task<(HttpEspia Espia, PropuestaDeBacheo? Propuesta, Exception? Error)> Pedir(string proveedor)
    {
        var espia = new HttpEspia(RespuestaFija(proveedor));
        var ia = Opciones(proveedor, temperatura: 0.2f, contexto: 8192);
        using var http = new HttpClient(espia);
        var extractor = new ExtractorDeBacheo(RaizDeIA.CrearCliente(ia, http));
        try { return (espia, await extractor.ExtraerAsync(Texto), null); }
        catch (Exception ex) { return (espia, null, ex); }
    }

    [TestCase("ollama")]
    [TestCase("gemini")]
    [TestCase("claude")]
    public async Task LoQueViaja(string proveedor)
    {
        var (espia, propuesta, error) = await Pedir(proveedor);

        Mostrar(proveedor, espia);
        TestContext.Out.WriteLine(error is null
            ? $"propuesta leída de la respuesta fija: {propuesta}"
            : $"la respuesta fija no se pudo leer: {error.GetType().Name}: {error.Message}");

        var cuerpo = JsonNode.Parse(espia.Cuerpo!)!.AsObject();
        Assert.That(error, Is.Null);
        Assert.That(propuesta, Is.EqualTo(new PropuestaDeBacheo("RN99990020", 3.2m, null)));
        switch (proveedor)
        {
            case "ollama":   // API nativa: num_ctx, temperatura y tope en «options»; el esquema en «format»; sin razonamiento
                Assert.That(cuerpo["options"]!["num_ctx"]!.GetValue<int>(), Is.EqualTo(8192));
                Assert.That(cuerpo["options"]!["temperature"]!.GetValue<float>(), Is.EqualTo(0.2f));
                Assert.That(cuerpo["options"]!["num_predict"]!.GetValue<int>(), Is.EqualTo(256));
                Assert.That(cuerpo["format"]!["type"]!.GetValue<string>(), Is.EqualTo("object"));
                Assert.That(cuerpo["think"]!.GetValue<bool>(), Is.False);
                break;
            case "gemini":   // la forma de OpenAI: temperatura, max_completion_tokens y response_format json_schema
                Assert.That(cuerpo["temperature"]!.GetValue<float>(), Is.EqualTo(0.2f));
                Assert.That(cuerpo["max_completion_tokens"]!.GetValue<int>(), Is.EqualTo(256));
                Assert.That(cuerpo["response_format"]!["type"]!.GetValue<string>(), Is.EqualTo("json_schema"));
                Assert.That(cuerpo.ContainsKey("num_ctx"), Is.False);
                break;
            default:         // Claude: max_tokens obligatorio, output_config con el esquema, sin temperatura
                Assert.That(cuerpo["max_tokens"]!.GetValue<int>(), Is.EqualTo(256));
                Assert.That(cuerpo["output_config"]!["format"]!["type"]!.GetValue<string>(), Is.EqualTo("json_schema"));
                Assert.That(cuerpo.ContainsKey("temperature"), Is.False);
                break;
        }
    }

    /// <summary>
    /// Lo mismo para los tres, sin pasar por las reglas de la raíz: temperatura, top_p y num_ctx en ChatOptions.
    /// Muestra qué hace cada adaptador con lo que su proveedor no entiende: lo traduce, lo pasa o lo descarta.
    /// </summary>
    [TestCase("ollama", "modelo-de-prueba", true, true, true)]
    [TestCase("gemini", "modelo-de-prueba", true, true, false)]
    [TestCase("claude", "modelo-de-prueba", false, false, false)]
    [TestCase("claude", "claude-haiku-4-5", false, false, false)]
    public async Task LoQueHaceCadaAdaptadorConLasMismasOpciones(
        string proveedor, string modelo, bool viajaTemperatura, bool viajaTopP, bool viajaNumCtx)
    {
        var espia = new HttpEspia(RespuestaFija(proveedor));
        using var http = new HttpClient(espia);
        var chat = RaizDeIA.CrearCliente(Opciones(proveedor, temperatura: null, contexto: null, modelo), http);
        var opciones = new ChatOptions { Temperature = 0.2f, TopP = 0.5f, AdditionalProperties = new() { ["num_ctx"] = 8192 } };

        try { await chat.GetResponseAsync("Decí «listo».", opciones); }
        catch (Exception ex) { TestContext.Out.WriteLine($"(la respuesta fija no se pudo leer: {ex.GetType().Name})"); }

        Mostrar(proveedor, espia);
        var cuerpo = espia.Cuerpo!;
        TestContext.Out.WriteLine($"viaja temperatura: {cuerpo.Contains("\"temperature\"")} · top_p: {cuerpo.Contains("\"top_p\"")} · num_ctx: {cuerpo.Contains("\"num_ctx\"")}");
        Assert.Multiple(() =>
        {
            Assert.That(cuerpo.Contains("\"temperature\""), Is.EqualTo(viajaTemperatura), "temperatura");
            Assert.That(cuerpo.Contains("\"top_p\""), Is.EqualTo(viajaTopP), "top_p");
            Assert.That(cuerpo.Contains("\"num_ctx\""), Is.EqualTo(viajaNumCtx), "num_ctx");
        });
    }
}
