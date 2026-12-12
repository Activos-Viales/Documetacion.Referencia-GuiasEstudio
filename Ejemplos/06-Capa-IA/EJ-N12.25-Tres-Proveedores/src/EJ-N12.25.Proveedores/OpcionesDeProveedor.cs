namespace Tramos.Proveedores;

/// <summary>
/// La sección «IA» de la configuración, con los tres proveedores. Cada dato llega por variable de entorno
/// (IA__Proveedor, IA__Endpoint, IA__Modelo, IA__Clave…): se cambia de proveedor sin recompilar, y la clave
/// nunca queda en el repo ni en appsettings.json.
/// </summary>
public sealed class OpcionesDeProveedor
{
    public const string Seccion = "IA";

    /// <summary>«guion» (sin red ni modelo), «ollama», «gemini» o «claude».</summary>
    public string Proveedor { get; set; } = "";

    /// <summary>La dirección del servidor. Con «ollama», obligatoria; con «gemini» y «claude», la de cada uno por omisión.</summary>
    public string? Endpoint { get; set; }

    /// <summary>El nombre del modelo en el proveedor. Obligatorio salvo con «guion».</summary>
    public string? Modelo { get; set; }

    /// <summary>La clave de API. Sólo «gemini» y «claude» la usan, y sólo llega por variable de entorno.</summary>
    public string? Clave { get; set; }

    /// <summary>La temperatura. Viaja con «ollama» y «gemini»; con «claude» no se envía (ver README).</summary>
    public float? Temperatura { get; set; }

    /// <summary>El largo del contexto (num_ctx). Sólo lo entiende la API nativa de Ollama.</summary>
    public int? Contexto { get; set; }

    /// <summary>El tope de tokens de la respuesta. Claude lo exige en cada pedido; a los otros les pone un techo.</summary>
    public int MaxTokens { get; set; } = 256;
}
