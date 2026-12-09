namespace Tramos.Domain;

/// <summary>El estado de un bacheo. Valores ILUSTRATIVOS hasta el diccionario v1 del caso.</summary>
public enum EstadoDeBacheo
{
    // Empieza en 1, como Superficie: el 0 quiere decir «nadie lo eligió».
    Detectado = 1,
    Reparado = 2,
}
