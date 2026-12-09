using Microsoft.JSInterop;

namespace Tramos.Panel.Tests;

/// <summary>
/// Hace de navegador en las pruebas: recibe las llamadas que la página le hace a JavaScript,
/// las anota en orden y guarda los datos en un diccionario que hace de localStorage.
/// No corre el archivo .js: prueba el lado C# de la interop.
/// </summary>
public sealed class NavegadorDePrueba : IJSRuntime
{
    public List<string> Anotaciones { get; } = [];
    public Dictionary<string, string> Almacen { get; } = [];
    public ModuloDePrueba? Modulo { get; private set; }

    /// <summary>Simula que el circuito ya se cerró: liberar el módulo falla como en la realidad.</summary>
    public bool CircuitoCerrado { get; set; }

    public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
    {
        Anotaciones.Add($"{identifier}({string.Join(", ", args ?? [])})");
        if (identifier != "import")
            throw new InvalidOperationException($"La página llamó a una función global: {identifier}");
        Modulo = new ModuloDePrueba(this);
        return ValueTask.FromResult((TValue)(object)Modulo);
    }

    public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
        => InvokeAsync<TValue>(identifier, args);
}

/// <summary>La referencia al módulo que devuelve el import, con las tres funciones de ultimo-tramo.js.</summary>
public sealed class ModuloDePrueba(NavegadorDePrueba navegador) : IJSObjectReference
{
    public bool Liberado { get; private set; }

    public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
    {
        args ??= [];
        navegador.Anotaciones.Add($"modulo.{identifier}({string.Join(", ", args)})");
        object? resultado = null;
        switch (identifier)
        {
            case "leer":
                resultado = navegador.Almacen.GetValueOrDefault((string)args[0]!);
                break;
            case "guardar":
                navegador.Almacen[(string)args[0]!] = (string)args[1]!;
                break;
            case "olvidar":
                navegador.Almacen.Remove((string)args[0]!);
                break;
            default:
                throw new JSException($"El módulo no exporta «{identifier}»");
        }
        return ValueTask.FromResult((TValue)resultado!);
    }

    public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
        => InvokeAsync<TValue>(identifier, args);

    public ValueTask DisposeAsync()
    {
        if (navegador.CircuitoCerrado)
        {
            navegador.Anotaciones.Add("modulo.dispose → JSDisconnectedException");
            throw new JSDisconnectedException("El circuito ya se cerró: no se puede llamar a JavaScript.");
        }
        navegador.Anotaciones.Add("modulo.dispose");
        Liberado = true;
        return ValueTask.CompletedTask;
    }
}
