using Tramos.Application;

namespace Tramos.Infrastructure.Tests.ConBase;

/// <summary>
/// El autor de las pruebas: un nombre de cuenta dado. En la aplicación lo da la identidad del usuario autenticado.
/// Nombres ILUSTRATIVOS.
/// </summary>
public class AutorFijo(string nombreDeCuenta) : IAutorActual
{
    public string NombreDeCuenta { get; } = nombreDeCuenta;
}
