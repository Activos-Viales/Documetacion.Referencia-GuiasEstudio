namespace Tramos.Application;

/// <summary>
/// La persona autenticada que hace el pedido. Su identificador queda como autor de toda escritura (constitución VII).
/// </summary>
public interface IUsuarioActual
{
    /// <summary>El identificador de la persona (el claim <c>sub</c> del token); vacío si no hay nadie identificado.</summary>
    string Identificador { get; }
}
