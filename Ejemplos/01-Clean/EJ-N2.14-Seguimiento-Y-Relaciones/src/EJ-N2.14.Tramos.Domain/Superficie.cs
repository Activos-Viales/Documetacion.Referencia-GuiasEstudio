namespace Tramos.Domain;

/// <summary>
/// El tipo de superficie del tramo. Es el dato del tramo que cambia el cálculo (contexto C4).
/// Valores ILUSTRATIVOS hasta el diccionario v1 del caso.
/// </summary>
public enum Superficie
{
    // Empieza en 1 a propósito: el 0 es el valor por omisión de un enum, y aquí quiere decir
    // «nadie eligió la superficie».
    Pavimentada = 1,
    NoPavimentada = 2,
}
