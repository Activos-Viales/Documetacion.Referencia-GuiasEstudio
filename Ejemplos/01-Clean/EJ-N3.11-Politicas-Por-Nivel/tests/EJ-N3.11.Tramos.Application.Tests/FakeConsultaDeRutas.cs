namespace Tramos.Application.Tests;

/// <summary>Doble de prueba del puerto de rutas: las rutas que existen son las de una lista, en memoria.</summary>
public class FakeConsultaDeRutas : IConsultaDeRutas
{
    private readonly HashSet<string> _existentes;

    public FakeConsultaDeRutas(params string[] existentes) => _existentes = new HashSet<string>(existentes);

    public Task<bool> ExisteAsync(string codigoDeRuta, CancellationToken ct = default) =>
        Task.FromResult(_existentes.Contains(codigoDeRuta));
}
