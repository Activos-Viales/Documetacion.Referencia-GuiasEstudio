using Tramos.Domain;

namespace Tramos.Application.Tests.Dobles;

/// <summary>Doble escrito a mano del puerto de rutas (R-20): las rutas que existen las fija la prueba.</summary>
public sealed class RepositorioDeRutasFalso(params string[] existentes) : IRepositorioDeRutas
{
    public bool FueConsultado { get; private set; }

    public Task<bool> ExisteAsync(CodigoDeRuta ruta, CancellationToken cancelacion = default)
    {
        FueConsultado = true;
        return Task.FromResult(existentes.Contains(ruta.Valor));
    }
}
