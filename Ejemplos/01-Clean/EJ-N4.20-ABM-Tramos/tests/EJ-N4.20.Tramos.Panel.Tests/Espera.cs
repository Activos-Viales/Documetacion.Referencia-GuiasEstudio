using Bunit;
using Microsoft.AspNetCore.Components;
using NUnit.Framework.Constraints;

namespace Tramos.Panel.Tests;

/// <summary>
/// Espera a que lo que se mira cumpla la condición (lo que dibuja una respuesta que llega después), y recién entonces
/// afirma. No usa WaitForAssertion de bUnit: NUnit 4 anota cada Assert.That que falla, aunque se lo atrape, así que
/// los intentos intermedios de la espera dejarían la prueba en rojo aunque el último pase.
/// </summary>
internal static class Espera
{
    public static void Hasta<T, TActual>(this IRenderedComponent<T> cut, Func<TActual> actual, IResolveConstraint condicion,
        TimeSpan? tiempo = null) where T : IComponent
    {
        var restriccion = condicion.Resolve();
        try
        {
            cut.WaitForState(() => Cumple(restriccion, actual), tiempo ?? TimeSpan.FromSeconds(10));
        }
        catch (Exception ex) when (ex.GetType().Name == "WaitForFailedException")
        {
            // Se acabó el tiempo: la afirmación de abajo dice qué había.
        }
        // La restricción ya resuelta: una expresión de NUnit (Has.Count.EqualTo…) se resuelve una sola vez.
        Assert.That(actual(), restriccion);
    }

    /// <summary>Si lo que se mira todavía no existe (un elemento que no se dibujó), no cumple: se sigue esperando.</summary>
    private static bool Cumple<TActual>(IConstraint restriccion, Func<TActual> actual)
    {
        try
        {
            return restriccion.ApplyTo(actual()).IsSuccess;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
