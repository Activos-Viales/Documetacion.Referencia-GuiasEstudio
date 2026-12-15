using System.Text;
using Inspeccion.Busqueda.Application;
using Microsoft.Extensions.AI;

namespace Inspeccion.Busqueda.Infrastructure;

/// <summary>
/// NO calidad. Un generador de vectores estable, sin red ni modelo, como el modo falso de la guía de la capa de IA:
/// sirve para probar el cableado, las garantías y la medición, no para decir qué tan bien se recupera.
///
/// La regla es fija: cada término del texto (normalizado como en la lista por términos) suma 1 en la posición que da su
/// hash FNV-1a de 32 bits, y el vector se normaliza. Antes, una tabla corta de sinónimos del guion lleva algunas palabras
/// a la del manual («grietas» → «fisura», «largo» → «longitudinal»), para que «grietas a lo largo de la calzada» quede
/// cerca de la fisura longitudinal. Fuera de esa tabla, dos textos se parecen sólo si comparten palabras.
/// </summary>
public sealed class GeneradorGuionado(int dimensiones = RegistroDeFragmento.Dimensiones) : IEmbeddingGenerator<string, Embedding<float>>
{
    public const string Modelo = "guion";

    public int Dimensiones { get; } = dimensiones;

    /// <summary>
    /// La tabla del guion, ya normalizada (sin tildes y en singular). Es parte del guion, no del manual, y es corta a
    /// propósito: sólo el ejemplo del tema. Crecerla hasta acertar el oro sería medir el guion, no la búsqueda.
    /// </summary>
    public static readonly IReadOnlyDictionary<string, string> Sinonimos = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["grieta"] = "fisura",
        ["rajadura"] = "fisura",
        ["largo"] = "longitudinal",
    };

    public float[] Vector(string texto)
    {
        var vector = new float[Dimensiones];
        foreach (var termino in ListaPorTerminos.Terminos(texto))
        {
            var palabra = Sinonimos.GetValueOrDefault(termino, termino);
            vector[(int)(Fnv1a(palabra) % (uint)Dimensiones)] += 1;
        }
        var norma = MathF.Sqrt(vector.Sum(x => x * x));
        if (norma > 0)
        {
            for (var i = 0; i < vector.Length; i++) vector[i] /= norma;
        }
        return vector;
    }

    public static uint Fnv1a(string texto)
    {
        var hash = 2166136261u;
        foreach (var b in Encoding.UTF8.GetBytes(texto))
        {
            hash ^= b;
            hash *= 16777619u;
        }
        return hash;
    }

    public Task<GeneratedEmbeddings<Embedding<float>>> GenerateAsync(
        IEnumerable<string> values, EmbeddingGenerationOptions? options = null, CancellationToken cancellationToken = default) =>
        Task.FromResult(new GeneratedEmbeddings<Embedding<float>>(
            values.Select(v => new Embedding<float>(Vector(v)) { ModelId = Modelo })));

    public object? GetService(Type serviceType, object? serviceKey = null) =>
        serviceKey is null && serviceType == typeof(EmbeddingGeneratorMetadata)
            ? new EmbeddingGeneratorMetadata(Modelo, null, Modelo, Dimensiones)
            : serviceKey is null && serviceType.IsInstanceOfType(this) ? this : null;

    public void Dispose() { }
}
