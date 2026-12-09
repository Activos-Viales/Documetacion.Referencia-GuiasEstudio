namespace Tramos.Domain;

/// <summary>
/// Un motivo por el que se rechaza un alta: el campo del pedido al que se refiere y el mensaje para quien carga.
/// </summary>
public sealed record MotivoDeRechazo(string Campo, string Mensaje);
