using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.AI;

namespace Tramos.Proveedores.Tests;

/// <summary>
/// El modo de herramienta (ChatOptions.ToolMode) por los tres adaptadores, sin red: con una herramienta declarada y
/// el modo «el modelo tiene que llamar a alguna» (RequireAny), qué campo arma cada uno. Nadie ejecuta la herramienta:
/// la raíz no suma la invocación de funciones, y el espía devuelve un texto fijo, escrito para la prueba.
/// </summary>
public class ModoDeHerramientaTests
{
    private static string RespuestaFija(string proveedor) => proveedor switch
    {
        "ollama" => new JsonObject
        {
            ["model"] = "modelo-de-prueba", ["created_at"] = "2026-12-09T00:00:00Z",
            ["message"] = new JsonObject { ["role"] = "assistant", ["content"] = "listo" },
            ["done"] = true, ["done_reason"] = "stop",
        }.ToJsonString(),
        "gemini" => new JsonObject
        {
            ["id"] = "respuesta-fija", ["object"] = "chat.completion", ["created"] = 1, ["model"] = "modelo-de-prueba",
            ["choices"] = new JsonArray(new JsonObject
            {
                ["index"] = 0, ["finish_reason"] = "stop",
                ["message"] = new JsonObject { ["role"] = "assistant", ["content"] = "listo" },
            }),
            ["usage"] = new JsonObject { ["prompt_tokens"] = 1, ["completion_tokens"] = 1, ["total_tokens"] = 2 },
        }.ToJsonString(),
        _ => new JsonObject
        {
            ["id"] = "respuesta-fija", ["type"] = "message", ["role"] = "assistant", ["model"] = "modelo-de-prueba",
            ["content"] = new JsonArray(new JsonObject { ["type"] = "text", ["text"] = "listo" }),
            ["stop_reason"] = "end_turn", ["stop_sequence"] = null,
            ["usage"] = new JsonObject { ["input_tokens"] = 1, ["output_tokens"] = 1 },
        }.ToJsonString(),
    };

    [TestCase("ollama")]
    [TestCase("gemini")]
    [TestCase("claude")]
    public async Task LoQueHaceCadaAdaptadorConElModoDeHerramienta(string proveedor)
    {
        var espia = new HttpEspia(RespuestaFija(proveedor));
        using var http = new HttpClient(espia);
        var chat = RaizDeIA.CrearCliente(new OpcionesDeProveedor
        {
            Proveedor = proveedor,
            Endpoint = proveedor == "ollama" ? "http://localhost:11435" : null,
            Modelo = "modelo-de-prueba",
            Clave = proveedor == "ollama" ? null : "clave-de-prueba",   // no es una clave: no sale de esta máquina
        }, http);
        var herramienta = AIFunctionFactory.Create(
            (string codigoDeTramo) => "sin datos", "consultar_tramo", "Devuelve los bacheos de un tramo");
        var opciones = new ChatOptions { Tools = [herramienta], ToolMode = ChatToolMode.RequireAny };

        try { await chat.GetResponseAsync("¿Qué bacheos tiene el tramo RN99990020?", opciones); }
        catch (Exception ex) { TestContext.Out.WriteLine($"(la respuesta fija no se pudo leer: {ex.GetType().Name})"); }

        var cuerpo = JsonNode.Parse(espia.Cuerpo!)!.AsObject();
        var legible = new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
        TestContext.Out.WriteLine($"{proveedor}: {espia.Metodo} {espia.Direccion}");
        TestContext.Out.WriteLine(cuerpo.ToJsonString(legible));
        TestContext.Out.WriteLine($"viaja la herramienta: {cuerpo.ContainsKey("tools")} · tool_choice: {cuerpo["tool_choice"]?.ToJsonString() ?? "no viaja"}");

        Assert.That(cuerpo.ContainsKey("tools"), Is.True, "la herramienta viaja con los tres");
        switch (proveedor)
        {
            case "ollama":   // la API nativa no tiene un campo para el modo: el adaptador no lo manda
                Assert.That(cuerpo.ContainsKey("tool_choice"), Is.False);
                break;
            case "gemini":   // la forma de OpenAI: «required»
                Assert.That(cuerpo["tool_choice"]!.GetValue<string>(), Is.EqualTo("required"));
                break;
            default:         // Claude: {"type":"any"}
                Assert.That(cuerpo["tool_choice"]!["type"]!.GetValue<string>(), Is.EqualTo("any"));
                break;
        }
    }
}
