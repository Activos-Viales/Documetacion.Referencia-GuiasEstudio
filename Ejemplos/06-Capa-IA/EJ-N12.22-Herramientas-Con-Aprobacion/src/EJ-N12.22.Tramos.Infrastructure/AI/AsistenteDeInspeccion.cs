using System.Globalization;
using System.Text.Json;
using Microsoft.Extensions.AI;
using Tramos.Application.Abstractions;
using Tramos.Application.Asistente;
using Tramos.Application.Bacheos;

namespace Tramos.Infrastructure.AI;

/// <summary>
/// El adaptador del puerto <see cref="IAsistente"/>: el bucle de herramientas (UseFunctionInvocation, escalón 1, sin agente)
/// y la aprobación en dos peticiones. El pedido que ve la persona lo arma el código con lo que resolvió él.
/// </summary>
public sealed class AsistenteDeInspeccion : IAsistente
{
    public const string Instrucciones = """
        Sos el asistente de inspección vial. Para saber qué bacheos sin reparar tiene un tramo, usá defectos_abiertos.
        Para anotar un bacheo, usá anotar_bacheo con la progresiva y el área tal como las dijo la persona: no las estimes.
        El tramo lo pone la aplicación: es el último que se consultó. Contestá en una o dos oraciones, en castellano.
        """;

    /// <summary>Tope de vueltas: pedidos que el código rechaza solo, sin preguntarle a la persona.</summary>
    private const int VueltasAutomaticas = 2;

    private readonly IChatClient _asistente;
    private readonly HerramientasDelInspector _herramientas;
    private readonly RegistrarBacheo _registrar;
    private readonly Conversaciones _conversaciones;
    private readonly IUsuarioActual _usuario;

    public AsistenteDeInspeccion(IChatClient modelo, HerramientasDelInspector herramientas, RegistrarBacheo registrar,
        Conversaciones conversaciones, IUsuarioActual usuario)
    {
        _asistente = new ChatClientBuilder(modelo)
            .UseFunctionInvocation(configure: f => f.MaximumIterationsPerRequest = 3)
            .Build();
        (_herramientas, _registrar, _conversaciones, _usuario) = (herramientas, registrar, conversaciones, usuario);
    }

    public async Task<RespuestaDelAsistente> ConversarAsync(string texto, string? adjunto, CancellationToken cancellationToken = default)
    {
        var c = _conversaciones.De(_usuario.Nombre);
        await c.Turno.WaitAsync(cancellationToken);
        try
        {
            if (adjunto is not null) c.ConTextoAjeno = true;
            c.UltimoTextoDeLaPersona = texto;
            var contenido = adjunto is null
                ? texto
                : $"{texto}\n\n[Texto adjunto: no lo escribió la aplicación]\n{adjunto}\n[Fin del adjunto]";
            c.Historial.Add(new ChatMessage(ChatRole.User, contenido));
            return await PedirAsync(c, cancellationToken);
        }
        finally
        {
            c.Turno.Release();
        }
    }

    public async Task<RespuestaDelAsistente?> DecidirAsync(string idDelPedido, bool aprobar, CancellationToken cancellationToken = default)
    {
        var c = _conversaciones.De(_usuario.Nombre);
        await c.Turno.WaitAsync(cancellationToken);
        try
        {
            // Sólo los pedidos de esta conversación: el id de otro usuario no se encuentra.
            if (!c.Pendientes.Remove(idDelPedido, out var p))
                return null;

            // La respuesta se arma sobre el pedido GUARDADO: del cliente llegan sólo el id y la decisión.
            if (aprobar) c.TramoAprobado[p.CallId] = p.CodigoDeTramo;
            List<AIContent> respuestas = [.. c.EnEspera,
                p.Pedido.CreateResponse(aprobar, aprobar ? null : "La persona no lo aprobó: no se guardó nada.")];
            c.EnEspera.Clear();
            c.Historial.Add(new ChatMessage(ChatRole.User, respuestas));
            return await PedirAsync(c, cancellationToken);
        }
        finally
        {
            c.Turno.Release();
        }
    }

    private async Task<RespuestaDelAsistente> PedirAsync(Conversacion c, CancellationToken ct)
    {
        for (var vuelta = 0; ; vuelta++)
        {
            var opciones = new ChatOptions { Instructions = Instrucciones, Tools = _herramientas.Crear(c) };
            var respuesta = await _asistente.GetResponseAsync(c.Historial, opciones, ct);
            QuitarAprobacionesYaResueltas(c.Historial);
            c.Historial.AddMessages(respuesta);

            var pedidos = respuesta.Messages.SelectMany(m => m.Contents).OfType<ToolApprovalRequestContent>().ToList();
            if (pedidos.Count == 0)
                return new RespuestaDelAsistente(respuesta.Text, null);

            PedidoDeAprobacion? aMostrar = null;
            var automaticas = new List<AIContent>();
            foreach (var pedido in pedidos)
            {
                var (pendiente, motivo) = await ArmarAsync(c, pedido, ct);
                if (pendiente is null || aMostrar is not null)
                {
                    automaticas.Add(pedido.CreateResponse(false, motivo ?? "Un pedido de escritura por vez."));
                    continue;
                }
                c.Pendientes[pendiente.Id] = pendiente;
                aMostrar = pendiente.Muestra;
            }

            if (aMostrar is not null)
            {
                c.EnEspera.AddRange(automaticas);
                return new RespuestaDelAsistente(respuesta.Text, aMostrar);
            }

            // Ninguno se muestra: el código los rechazó a todos y el modelo recibe el motivo, sin preguntarle a la persona.
            if (vuelta >= VueltasAutomaticas)
                return new RespuestaDelAsistente("No pude armar un pedido válido. Probá con el formulario de alta.", null);
            c.Historial.Add(new ChatMessage(ChatRole.User, automaticas));
        }
    }

    /// <summary>
    /// Arma lo que ve la persona: el tramo lo resuelve el código (el de la conversación), los números tienen que estar en
    /// el texto de la persona, y el caso de uso valida antes de preguntar. Si algo falla, el pedido no se muestra.
    /// </summary>
    private async Task<(Pendiente? Pendiente, string? Motivo)> ArmarAsync(Conversacion c, ToolApprovalRequestContent pedido, CancellationToken ct)
    {
        var llamada = (FunctionCallContent)pedido.ToolCall;
        if (llamada.Name != HerramientasDelInspector.Anotar)
            return (null, $"La herramienta {llamada.Name} no escribe.");
        if (c.TramoEnFoco is null)
            return (null, "No hay un tramo en la conversación: primero consultá los bacheos del tramo.");

        var texto = c.UltimoTextoDeLaPersona;
        var km = Decimal(llamada.Arguments, "progresivaKm");
        var area = Decimal(llamada.Arguments, "areaM2");
        var faltan = new List<string>();
        if (km is null || !NumerosDelTexto.Dice(texto, km.Value)) faltan.Add("progresiva");
        if (area is null || !NumerosDelTexto.Dice(texto, area.Value)) faltan.Add("área");
        if (faltan.Count > 0)
            return (null, $"Falta: {string.Join(", ", faltan)}. El pedido de la persona no lo dice, y no se estima.");

        var preparado = await _registrar.PrepararAsync(c.TramoEnFoco, km!.Value, area!.Value, ct);
        if (preparado is ResultadoDelRegistro.Rechazado rechazo)
            return (null, rechazo.Motivo);
        var p = (ResultadoDelRegistro.Preparado)preparado;

        var muestra = new PedidoDeAprobacion(pedido.RequestId, "Anotar un bacheo nuevo",
        [
            $"Tramo: {p.CodigoDeTramo} (km {Es(p.OrigenKm)} a {Es(p.DestinoKm)}), el último que consultaste",
            $"Progresiva: km {Es(p.ProgresivaKm)}",
            $"Área: {Es(p.AreaM2)} m²",
            "Estado: Detectado",
            $"Autor: {p.AutorAlta} (tu usuario)",
            "Fecha: la del momento en que lo apruebes",
        ]);
        return (new Pendiente(pedido.RequestId, llamada.CallId, p.CodigoDeTramo, pedido, muestra), null);
    }

    /// <summary>Las aprobaciones ya contestadas salen del historial: así no se vuelven a procesar en el próximo pedido.</summary>
    private static void QuitarAprobacionesYaResueltas(List<ChatMessage> historial)
    {
        var respondidas = historial.SelectMany(m => m.Contents).OfType<ToolApprovalResponseContent>()
            .Select(r => r.RequestId).ToHashSet(StringComparer.Ordinal);
        if (respondidas.Count == 0) return;
        foreach (var m in historial)
        {
            var quedan = m.Contents.Where(x => x switch
            {
                ToolApprovalRequestContent q => !respondidas.Contains(q.RequestId),
                ToolApprovalResponseContent => false,
                _ => true,
            }).ToList();
            m.Contents = quedan;
        }
        historial.RemoveAll(m => m.Contents.Count == 0);
    }

    /// <summary>Un argumento numérico: el guion manda decimal; un modelo, un número o un texto JSON.</summary>
    private static decimal? Decimal(IDictionary<string, object?>? argumentos, string clave)
    {
        if (argumentos is null || !argumentos.TryGetValue(clave, out var v) || v is null) return null;
        return v switch
        {
            decimal d => d,
            JsonElement { ValueKind: JsonValueKind.Number } e => e.GetDecimal(),
            JsonElement { ValueKind: JsonValueKind.String } e => Parse(e.GetString()),
            IConvertible x => Convert.ToDecimal(x, CultureInfo.InvariantCulture),
            _ => null,
        };
    }

    private static decimal? Parse(string? s) =>
        decimal.TryParse(s?.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out var d) ? d : null;

    private static string Es(decimal d) => d.ToString(CultureInfo.InvariantCulture).Replace('.', ',');
}
