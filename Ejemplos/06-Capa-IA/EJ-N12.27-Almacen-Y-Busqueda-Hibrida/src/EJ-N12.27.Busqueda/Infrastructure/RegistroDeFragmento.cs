using System.Text;
using Inspeccion.Busqueda.Application;
using Microsoft.Extensions.VectorData;

namespace Inspeccion.Busqueda.Infrastructure;

/// <summary>
/// El registro de un fragmento en un almacén de vectores, con los tres atributos de Microsoft.Extensions.VectorData:
/// la clave, los datos y el vector. El vector se calcula antes y se guarda como <see cref="ReadOnlyMemory{T}"/>, con el
/// texto en una propiedad aparte: así el texto se puede leer de vuelta (con el generador dentro del almacén, no).
/// <see cref="Nivel"/> va indexado para filtrar por permiso antes de puntuar, y <see cref="Texto"/>, con índice de texto
/// completo, para la búsqueda híbrida de un conector que la tenga.
/// </summary>
public sealed class RegistroDeFragmento
{
    /// <summary>
    /// La dimensión de la colección. La de qwen3-embedding:0.6b, el modelo de la corrida opcional; el generador del
    /// guion usa la misma. Al arrancar se pide un vector de prueba y, si su largo no es éste, no se arranca.
    /// </summary>
    public const int Dimensiones = 1024;

    [VectorStoreKey]
    public string Id { get; set; } = "";

    [VectorStoreData]
    public string Titulo { get; set; } = "";

    [VectorStoreData(IsFullTextIndexed = true)]
    public string Texto { get; set; } = "";

    [VectorStoreData(IsIndexed = true)]
    public int Nivel { get; set; }

    [VectorStoreVector(Dimensiones, DistanceFunction = DistanceFunction.CosineSimilarity)]
    public ReadOnlyMemory<float> Vector { get; set; }

    /// <summary>
    /// El nombre de la colección, por modelo y dimensión: «fragmentos_guion_1024»,
    /// «fragmentos_qwen3_embedding_0_6b_1024». Los vectores de dos modelos nunca comparten colección: cambiar de modelo
    /// es otra colección, o sea, reindexar.
    /// </summary>
    public static string NombreDeColeccion(string modelo, int dimensiones = Dimensiones)
    {
        var sb = new StringBuilder("fragmentos_");
        var guion = false;
        foreach (var c in modelo.ToLowerInvariant())
        {
            if (char.IsAsciiLetterOrDigit(c)) { sb.Append(c); guion = false; }
            else if (!guion) { sb.Append('_'); guion = true; }
        }
        if (guion) sb.Length--;
        return $"{sb}_{dimensiones}";
    }

    /// <summary>
    /// El registro de un fragmento, con su vector. <see cref="Texto"/> guarda lo que se indexa
    /// (<see cref="Fragmento.Indexable"/>: el título y el cuerpo): la búsqueda híbrida de un conector mira un solo campo,
    /// y el código de la ficha (FL-3) está en el título.
    /// </summary>
    public static RegistroDeFragmento Desde(Fragmento f, ReadOnlyMemory<float> vector) =>
        new() { Id = f.Id, Titulo = f.Titulo, Texto = f.Indexable, Nivel = f.Nivel, Vector = vector };

    /// <summary>El fragmento de vuelta, con el cuerpo sin el título que <see cref="Desde"/> le antepuso.</summary>
    public Fragmento AFragmento()
    {
        var prefijo = Titulo + "\n";
        var cuerpo = Texto.StartsWith(prefijo, StringComparison.Ordinal) ? Texto[prefijo.Length..] : Texto;
        return new Fragmento(Id, Titulo, cuerpo, Nivel);
    }
}
