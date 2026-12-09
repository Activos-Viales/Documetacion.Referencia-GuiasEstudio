namespace Tramos.Domain;

/// <summary>
/// El estado de un bacheo: el catálogo de estado del caso de estudio. Valores ILUSTRATIVOS: el organismo
/// todavía no dio los suyos.
/// </summary>
public enum EstadoDeBacheo
{
    // Empieza en 1, como Superficie: el 0 quiere decir «nadie lo eligió».
    Detectado = 1,
    Reparado = 2,
}
