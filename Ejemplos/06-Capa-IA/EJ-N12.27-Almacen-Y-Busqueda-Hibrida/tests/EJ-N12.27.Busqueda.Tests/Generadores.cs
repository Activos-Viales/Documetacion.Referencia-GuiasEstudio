using Microsoft.Extensions.AI;
using Inspeccion.Busqueda.Infrastructure;

namespace Inspeccion.Busqueda.Tests;

/// <summary>
/// Un generador de pruebas con los vectores a la vista: cada clave que el texto contiene (sin distinguir mayúsculas)
/// suma 1 en su eje; un texto sin ninguna clave cae en el último eje, lejos de todo. El coseno esperado se calcula a mano.
/// </summary>
public sealed class GeneradorDeEjes(int dimensiones, params (string Clave, int Eje)[] ejes) : IEmbeddingGenerator<string, Embedding<float>>
{
    public GeneradorDeEjes(params (string Clave, int Eje)[] ejes) : this(RegistroDeFragmento.Dimensiones, ejes) { }

    /// <summary>Desde que se pone en true, toda llamada falla como un servidor que no responde.</summary>
    public bool Caido { get; set; }

    public int Llamadas { get; private set; }

    public float[] Vector(string texto)
    {
        var v = new float[dimensiones];
        foreach (var (clave, eje) in ejes)
        {
            if (texto.Contains(clave, StringComparison.OrdinalIgnoreCase)) v[eje] += 1;
        }
        if (v.All(x => x == 0)) v[dimensiones - 1] = 1;
        return v;
    }

    public Task<GeneratedEmbeddings<Embedding<float>>> GenerateAsync(
        IEnumerable<string> values, EmbeddingGenerationOptions? options = null, CancellationToken cancellationToken = default)
    {
        Llamadas++;
        if (Caido) throw new HttpRequestException("El servidor de embeddings no responde (simulado).");
        return Task.FromResult(new GeneratedEmbeddings<Embedding<float>>(values.Select(v => new Embedding<float>(Vector(v)) { ModelId = "ejes" })));
    }

    public object? GetService(Type serviceType, object? serviceKey = null) =>
        serviceKey is null && serviceType == typeof(EmbeddingGeneratorMetadata)
            ? new EmbeddingGeneratorMetadata("ejes", null, "ejes", dimensiones)
            : serviceKey is null && serviceType.IsInstanceOfType(this) ? this : null;

    public void Dispose() { }
}
