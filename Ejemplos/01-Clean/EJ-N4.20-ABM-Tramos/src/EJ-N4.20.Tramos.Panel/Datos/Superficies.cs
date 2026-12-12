namespace Tramos.Panel.Datos;

/// <summary>
/// El catálogo de superficie como lo muestra el panel: la palabra que viaja en la API y el rótulo que lee la persona.
/// El primer valor, vacío, obliga a elegir. Que el valor esté en el catálogo lo decide la API (400), no esta lista.
/// </summary>
public static class Superficies
{
    public static readonly IReadOnlyList<(string Valor, string Rotulo)> Catalogo =
    [
        ("", "Elija una…"),
        ("Pavimentada", "Pavimentada"),
        ("NoPavimentada", "No pavimentada"),
    ];

    public static string Rotulo(string valor) =>
        Catalogo.FirstOrDefault(s => s.Valor == valor).Rotulo ?? valor;
}
