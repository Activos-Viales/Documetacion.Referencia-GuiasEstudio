namespace Inspeccion.Busqueda.Infrastructure;

/// <summary>
/// La sección «IA:Embeddings»: el modelo que convierte el texto en vectores. Llega por variable de entorno
/// (IA__Embeddings__Endpoint, IA__Embeddings__Modelo). Sin modelo configurado, la búsqueda va sólo por términos.
/// No hay Proveedor ni Clave: el único proveedor que corre es el servidor Ollama local, y nadie las leería.
/// </summary>
public sealed class OpcionesDeEmbeddings
{
    public const string Seccion = "IA:Embeddings";

    /// <summary>La dirección del servidor Ollama (http://…).</summary>
    public string? Endpoint { get; set; }

    /// <summary>El modelo de embeddings, por ejemplo qwen3-embedding:0.6b.</summary>
    public string? Modelo { get; set; }
}

/// <summary>
/// La sección «IA:Busqueda» (IA__Busqueda__Almacen, IA__Busqueda__Cadena, IA__Busqueda__Fusion,
/// IA__Busqueda__UmbralCoseno).
/// </summary>
public sealed class OpcionesDeBusqueda
{
    public const string Seccion = "IA:Busqueda";

    /// <summary>«memoria» (la respuesta del caso) o «pgvector» (el almacén, para ver el cambio de adaptador).</summary>
    public string Almacen { get; set; } = "memoria";

    /// <summary>La cadena de conexión del almacén. Sólo con «pgvector»; llega por variable de entorno.</summary>
    public string? Cadena { get; set; }

    /// <summary>«codigo» (FusionRrf, por omisión) o «conector» (la búsqueda híbrida del almacén).</summary>
    public string Fusion { get; set; } = "codigo";

    /// <summary>El umbral de coseno de la evidencia. Sin calibrar: se declara y se muestra con los cosenos de cada pregunta.</summary>
    public double UmbralCoseno { get; set; } = 0.30;
}
