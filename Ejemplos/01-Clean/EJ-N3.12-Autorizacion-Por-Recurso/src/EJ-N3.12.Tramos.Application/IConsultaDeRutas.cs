namespace Tramos.Application;

/// <summary>
/// Lo que el alta necesita saber de las rutas, dicho sin nombrar la base: es un puerto de Application.
/// La implementación vive en Infrastructure; en las pruebas, una consulta falsa.
/// </summary>
public interface IConsultaDeRutas
{
    /// <summary>¿Existe la ruta con este código (por ejemplo, RN9999)?</summary>
    Task<bool> ExisteAsync(string codigoDeRuta, CancellationToken ct = default);

    /// <summary>¿De qué zona es la ruta con este código? null si la ruta no existe.</summary>
    Task<int?> ZonaDeAsync(string codigoDeRuta, CancellationToken ct = default);
}
