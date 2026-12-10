namespace Tramos.Domain;

/// <summary>
/// Catálogo cerrado de estados de un bacheo. Todo bacheo nace <see cref="Detectado"/> y sólo puede pasar a
/// <see cref="Reparado"/>, una vez (FR-005, FR-010). Se guarda y se muestra como texto.
/// </summary>
public enum EstadoDeBacheo
{
    Detectado,
    Reparado,
}
