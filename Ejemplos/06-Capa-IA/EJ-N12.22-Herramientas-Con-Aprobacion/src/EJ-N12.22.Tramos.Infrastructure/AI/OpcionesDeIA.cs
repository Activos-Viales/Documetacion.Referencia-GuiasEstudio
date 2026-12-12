namespace Tramos.Infrastructure.AI;

/// <summary>
/// La sección «IA» de la configuración, como en EJ-N12.20. Cada dato llega por variable de entorno
/// (IA__Proveedor, IA__Endpoint, IA__Modelo): se cambia sin recompilar y nada queda en el repo.
/// </summary>
public sealed class OpcionesDeIA
{
    public const string Seccion = "IA";

    /// <summary>«guion» (sin red ni modelo) u «ollama» (el servidor Ollama local).</summary>
    public string Proveedor { get; set; } = "";

    /// <summary>La dirección del servidor. Con «ollama», obligatoria.</summary>
    public string? Endpoint { get; set; }

    /// <summary>El nombre del modelo en el servidor. Con «ollama», obligatorio.</summary>
    public string? Modelo { get; set; }
}
