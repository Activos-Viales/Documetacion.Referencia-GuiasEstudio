using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Microsoft.JSInterop.Infrastructure;

namespace Tramos.Mapa.Tests;

/// <summary>
/// Un navegador de mentira detrás del JSRuntime real de .NET. Las llamadas de C# a JavaScript pasan por la
/// misma serialización que en el panel (nombres en camelCase; la referencia .NET viaja como {"__dotNetObject":n})
/// y las de JavaScript a C# entran por el mismo despachador (DotNetDispatcher). Lo único que falta es el JavaScript:
/// en su lugar, este doble anota cada llamada y contesta.
/// </summary>
public sealed class NavegadorDePrueba : JSRuntime
{
    private TaskCompletionSource<DotNetInvocationResult> resultado = new();

    public NavegadorDePrueba()
    {
        // En el panel, el elemento viaja como {"__internalId":"…"}: lo agrega el runtime del circuito, no el JSRuntime base.
        JsonSerializerOptions.Converters.Add(new ElementoComoEnBlazor());
    }

    private readonly TaskCompletionSource dibujado = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public List<string> Anotaciones { get; } = [];

    /// <summary>Se completa cuando el navegador contestó el primer «render» del módulo.</summary>
    public Task Dibujado => dibujado.Task;

    /// <summary>El JSON de los argumentos de la última llamada a cada función del módulo.</summary>
    public Dictionary<string, string?> Argumentos { get; } = [];

    /// <summary>Simula el circuito cerrado: toda llamada al módulo lanza JSDisconnectedException.</summary>
    public bool CircuitoCerrado { get; set; }

    protected override void BeginInvokeJS(long taskId, string identifier, string? argsJson, JSCallResultType resultType, long targetInstanceId)
    {
        var quien = targetInstanceId == 0 ? identifier : $"modulo.{identifier}";
        if (CircuitoCerrado && targetInstanceId != 0)
        {
            Anotaciones.Add($"{quien} → JSDisconnectedException");
            throw new JSDisconnectedException("El circuito se cerró (simulado).");
        }

        Anotaciones.Add($"{quien}({argsJson})");
        Argumentos[identifier] = argsJson;

        // import devuelve una referencia al módulo; el resto, nada. La respuesta llega después, como del navegador.
        var respuesta = identifier == "import" ? """{"__jsObjectId":1}""" : "null";
        ThreadPool.QueueUserWorkItem(_ =>
        {
            DotNetDispatcher.EndInvokeJS(this, $"[{taskId},true,{respuesta}]");
            if (identifier == "render") dibujado.TrySetResult();
        });
    }

    protected override void EndInvokeDotNet(DotNetInvocationInfo invocationInfo, in DotNetInvocationResult invocationResult)
        => resultado.TrySetResult(invocationResult);

    /// <summary>El id con que la referencia .NET viajó en «montar»: es el que usa JavaScript para llamar de vuelta.</summary>
    public long IdDeLaReferencia()
    {
        var argumentos = JsonNode.Parse(Argumentos["montar"]!)!.AsArray();
        return argumentos[1]!["__dotNetObject"]!.GetValue<long>();
    }

    /// <summary>Lo que hace Blazor cuando main.js llama a invokeMethodAsync(metodo, ...args).</summary>
    public Task<DotNetInvocationResult> LlamarDesdeJavaScript(string metodo, long idDeLaReferencia, string argsJson)
    {
        resultado = new(TaskCreationOptions.RunContinuationsAsynchronously);
        DotNetDispatcher.BeginInvokeDotNet(this, new DotNetInvocationInfo(null, metodo, idDeLaReferencia, "1"), argsJson);
        return resultado.Task;
    }
}

/// <summary>Escribe el ElementReference como lo escribe Blazor: {"__internalId":"…"}.</summary>
internal sealed class ElementoComoEnBlazor : JsonConverter<ElementReference>
{
    public override ElementReference Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => throw new NotSupportedException();

    public override void Write(Utf8JsonWriter writer, ElementReference value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteString("__internalId", value.Id);
        writer.WriteEndObject();
    }
}
