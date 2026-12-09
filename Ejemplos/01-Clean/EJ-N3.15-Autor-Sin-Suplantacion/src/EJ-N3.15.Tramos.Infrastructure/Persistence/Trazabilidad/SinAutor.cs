using Tramos.Application;

namespace Tramos.Infrastructure.Persistence.Trazabilidad;

/// <summary>
/// El autor cuando todavía nadie dijo quién escribe: no inventa uno, lanza. Lo registra AddInfrastructure por si
/// quien arranca la aplicación no registra otro; la identidad del usuario lo reemplaza.
/// </summary>
public class SinAutor : IAutorActual
{
    public string NombreDeCuenta => throw new InvalidOperationException(
        "No hay autor: falta registrar IAutorActual con la identidad de quien escribe. Sin autor no se escribe.");
}
