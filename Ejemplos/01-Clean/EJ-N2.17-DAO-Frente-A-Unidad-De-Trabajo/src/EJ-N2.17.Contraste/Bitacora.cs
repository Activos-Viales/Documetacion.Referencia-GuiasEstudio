namespace Contraste;

/// <summary>Lo que el ejemplo escribe en la consola mientras corre, con quién lo hace al principio de la línea.</summary>
public static class Bitacora
{
    public static void Servicio(string texto) => Console.WriteLine($"    [servicio] {texto}");
    public static void Dao(string texto) => Console.WriteLine($"    [DAO]      {texto}");

    /// <summary>Los eventos de EF Core, en una línea cada uno y sin la fecha.</summary>
    public static void Ef(string texto)
    {
        var linea = texto.Trim();
        var corte = linea.IndexOf(" Microsoft.EntityFrameworkCore.", StringComparison.Ordinal);
        if (corte >= 0)
            linea = linea[(corte + 1)..];
        Console.WriteLine($"    [EF Core]  {linea}");
    }
}
