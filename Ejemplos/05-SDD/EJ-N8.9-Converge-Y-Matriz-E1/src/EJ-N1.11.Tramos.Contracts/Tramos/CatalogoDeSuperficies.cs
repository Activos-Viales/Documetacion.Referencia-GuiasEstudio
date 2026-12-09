namespace Tramos.Contracts;

/// <summary>
/// Las superficies que se pueden elegir, para armar listas en los clientes. No valida nada: la regla está en el
/// centro, y una prueba de Tramos.WebAPI.Tests la ata al catálogo del Domain (R-13).
/// </summary>
public static class CatalogoDeSuperficies
{
    public static IReadOnlyList<string> Valores { get; } = ["Pavimentada", "NoPavimentada"];
}
