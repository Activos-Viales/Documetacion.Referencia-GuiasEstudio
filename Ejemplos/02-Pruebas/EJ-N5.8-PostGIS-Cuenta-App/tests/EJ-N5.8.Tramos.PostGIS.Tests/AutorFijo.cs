using Tramos.Application;

namespace Tramos.PostGIS.Tests;

/// <summary>
/// El autor de las pruebas: un nombre de cuenta dado. En la API lo da la persona de la sesión (EJ-N3.15,
/// AutorDeLaSesion); aquí no hay pedido ni sesión, y la prueba dice quién escribe. Nombres ILUSTRATIVOS.
/// </summary>
public class AutorFijo(string nombreDeCuenta) : IAutorActual
{
    public string NombreDeCuenta { get; } = nombreDeCuenta;
}
