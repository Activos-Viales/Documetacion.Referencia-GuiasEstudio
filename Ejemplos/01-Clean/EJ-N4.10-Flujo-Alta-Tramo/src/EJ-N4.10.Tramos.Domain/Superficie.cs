namespace Tramos.Domain;

/// <summary>
/// El tipo de superficie del tramo. Es el dato del tramo que cambia el cálculo (contexto C4).
/// Son los valores del catálogo v1 del caso de estudio (ILUSTRATIVOS: el organismo todavía no dio los suyos).
/// </summary>
public enum Superficie
{
    // Empieza en 1 a propósito: el 0 es el valor por omisión de un enum, y aquí quiere decir
    // «nadie eligió la superficie».
    Pavimentada = 1,
    NoPavimentada = 2,
}
