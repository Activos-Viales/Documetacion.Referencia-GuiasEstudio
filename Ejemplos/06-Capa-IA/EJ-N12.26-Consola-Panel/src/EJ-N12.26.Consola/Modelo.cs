namespace Consola;

/// <summary>
/// El estado del hilo, que decide qué se dibuja. «Redactando» existe sólo si hay redacción por partes. La tabla de
/// T-N12.9.2 tiene diez estados: estos nueve y «IA apagada», que no es un estado del hilo sino un modo que se suma a
/// cualquiera de ellos (la cabecera dice el motivo, la consola sigue con respuestas fijas y la raíz lleva data-ia).
/// </summary>
public enum EstadoDeLaConsola
{
    Vacio,
    Pensando,
    Redactando,
    Respuesta,
    Error,
    SinPermiso,
    Aclaracion,
    ConsolaApagada,
    NoDisponible,
}

/// <summary>De dónde salió el texto de una respuesta: lo dice el rótulo de origen, en cada respuesta.</summary>
public enum Origen
{
    RespuestaFija,
    RedactadoConIa,
}

/// <summary>Sobre qué pantalla pregunta la persona. Lo arma el servidor desde la dirección; la consola no lo inventa.</summary>
public sealed record ContextoDePantalla(string Rotulo, string Ruta);

/// <summary>Lo que la consola manda: el texto, la pantalla (si el chip está puesto) y el rol de la persona.</summary>
public sealed record Consulta(string Texto, ContextoDePantalla? Contexto, string Rol);

/// <summary>Un enlace ya armado: sale del catálogo de destinos, nunca del texto de una respuesta.</summary>
public sealed record Enlace(string Rotulo, string Href, bool EsAccion);

/// <summary>Una opción para aclarar: el rótulo que lee la persona y el texto que se pregunta al elegirla.</summary>
public sealed record OpcionDeAclaracion(string Rotulo, string Pregunta);

/// <summary>Lo que el servidor contesta a una consulta. Cada forma lleva a un estado distinto.</summary>
public abstract record Resultado;

/// <summary>
/// Una respuesta: el texto, un resumen de una línea (lo que se anuncia) y los destinos que la acompañan, por id del
/// catálogo con sus argumentos. Si Redactable, la redacción con IA puede reescribir el texto; si no, va tal cual.
/// </summary>
public sealed record Respuesta(
    string Texto,
    string Resumen,
    IReadOnlyList<PedidoDeDestino> Destinos,
    bool Redactable = false) : Resultado;

/// <summary>Un destino por id del catálogo, con los argumentos que armó el código (nunca el modelo).</summary>
public sealed record PedidoDeDestino(string Id, IReadOnlyDictionary<string, string>? Argumentos = null);

/// <summary>La persona pidió algo que su rol no puede hacer: la negativa útil, con lo que sí puede.</summary>
public sealed record SinPermiso(string Texto) : Resultado;

/// <summary>La pregunta admite más de una lectura y la respuesta cambia según cuál: se ofrecen opciones.</summary>
public sealed record Aclaracion(string Pregunta, IReadOnlyList<OpcionDeAclaracion> Opciones) : Resultado;

/// <summary>El servidor ya no tiene la conversación (venció o no es de esta persona).</summary>
public sealed record NoDisponible : Resultado;

/// <summary>Un turno del diálogo: la pregunta de la persona y lo que llegó, o un separador de navegación.</summary>
public sealed class Turno
{
    public required int Numero { get; init; }
    public required string Pregunta { get; init; }
    public DateTimeOffset Hora { get; init; }
    public string? Texto { get; set; }
    public Origen Origen { get; set; } = Origen.RespuestaFija;
    public string? Aviso { get; set; }
    public string? Bloqueo { get; set; }
    public IReadOnlyList<Enlace> Enlaces { get; set; } = [];
    public IReadOnlyList<OpcionDeAclaracion> Opciones { get; set; } = [];
    public bool Pendiente { get; set; } = true;
    public bool Fallo { get; set; }
}
