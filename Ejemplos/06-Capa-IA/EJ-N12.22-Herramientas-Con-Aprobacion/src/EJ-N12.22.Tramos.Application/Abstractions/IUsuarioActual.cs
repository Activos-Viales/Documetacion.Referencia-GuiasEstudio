namespace Tramos.Application.Abstractions;

/// <summary>Los dos niveles del inspector (guía 1, U-N3.4): consulta (1) y carga (2).</summary>
public enum NivelDeAcceso
{
    Consulta = 1,
    Carga = 2,
}

/// <summary>
/// Quién hace el pedido. Sale de la identidad de la sesión (lo implementa Presentation), nunca de un
/// argumento que pueda escribir el modelo.
/// </summary>
public interface IUsuarioActual
{
    string Nombre { get; }
    NivelDeAcceso Nivel { get; }
}
