namespace Consola;

/// <summary>
/// El puerto de las respuestas: el servidor decide qué contestar (la intención, los datos, los destinos y el permiso).
/// Sin modelo, lo implementa RespuestasFijas. La consola sólo dibuja lo que vuelve.
/// </summary>
public interface IRespondedor
{
    Task<Resultado> ResponderAsync(Consulta consulta, CancellationToken ct);
}

/// <summary>Las opciones de la consola, desde la configuración («Consola» en appsettings).</summary>
public sealed class OpcionesDeLaConsola
{
    /// <summary>Con false no hay rastro de la consola: ni botón ni panel.</summary>
    public bool Encendida { get; set; } = true;

    /// <summary>
    /// El motivo por el que la redacción con IA está apagada, sin valores (ni claves ni direcciones). Null si está
    /// encendida. Lo arma la raíz de composición: si no hay un redactor configurado, el motivo es ése.
    /// </summary>
    public string? MotivoIaApagada { get; set; }

    /// <summary>Cuánto se espera una respuesta antes de pasar a Error.</summary>
    public TimeSpan EsperaMaxima { get; set; } = TimeSpan.FromSeconds(20);

    /// <summary>A partir de cuándo «Buscando…» pasa a «Sigue buscando…».</summary>
    public TimeSpan AvisoDeDemora { get; set; } = TimeSpan.FromSeconds(5);

    /// <summary>El rol de la persona. ILUSTRATIVO: llega de la identidad cuando el panel tenga ingreso (U-N3.4).</summary>
    public string Rol { get; set; } = "carga";

    /// <summary>El máximo de caracteres de una pregunta.</summary>
    public int MaximoDeCaracteres { get; set; } = 500;
}
