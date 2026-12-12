using System.Collections.Concurrent;
using Microsoft.Extensions.AI;
using Tramos.Application.Asistente;

namespace Tramos.Infrastructure.AI;

/// <summary>Un pedido de escritura que espera la decisión de la persona. Vive en el servidor, no en el navegador.</summary>
public sealed record Pendiente(string Id, string CallId, string CodigoDeTramo, ToolApprovalRequestContent Pedido, PedidoDeAprobacion Muestra);

/// <summary>El estado de la conversación de un usuario. Lo pone y lo lee el código; el modelo no lo ve.</summary>
public sealed class Conversacion
{
    public List<ChatMessage> Historial { get; } = [];

    /// <summary>El último texto que escribió la persona (sin adjuntos): contra él se miran los números del pedido.</summary>
    public string UltimoTextoDeLaPersona { get; set; } = "";

    /// <summary>El último tramo que devolvió la herramienta de lectura: «el mismo tramo».</summary>
    public string? TramoEnFoco { get; set; }

    /// <summary>Entró un texto que no escribió la aplicación: desde ahí no se ofrecen herramientas de escritura.</summary>
    public bool ConTextoAjeno { get; set; }

    public Dictionary<string, Pendiente> Pendientes { get; } = [];

    /// <summary>Rechazos que armó el código, que viajan con la próxima decisión de la persona.</summary>
    public List<AIContent> EnEspera { get; } = [];

    /// <summary>Por id de llamada, el tramo que la persona vio y aprobó. Se consume al ejecutar.</summary>
    public Dictionary<string, string> TramoAprobado { get; } = [];

    /// <summary>Un pedido por vez en cada conversación.</summary>
    public SemaphoreSlim Turno { get; } = new(1, 1);
}

/// <summary>Las conversaciones, una por usuario, en memoria (se pierden al reiniciar).</summary>
public sealed class Conversaciones
{
    private readonly ConcurrentDictionary<string, Conversacion> _porUsuario = new(StringComparer.Ordinal);

    public Conversacion De(string usuario) => _porUsuario.GetOrAdd(usuario, _ => new Conversacion());
}
