namespace Tramos.Contracts;

/// <summary>Pedido de un token de prueba. Sólo existe en el entorno Development (R-11).</summary>
/// <param name="Usuario">Identificador de la persona: obligatorio, 200 caracteres como máximo.</param>
/// <param name="Rol"><c>carga</c> o <c>consulta</c>.</param>
public sealed record TokenDeDesarrolloPedido(string? Usuario, string? Rol);

/// <summary>Token JWT firmado con la clave de desarrollo.</summary>
public sealed record TokenDeDesarrolloRespuesta(string Token);
