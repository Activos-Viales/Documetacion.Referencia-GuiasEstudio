using Tramos.Application;
using Tramos.Domain;

namespace Tramos.Infrastructure;

// Guarda los tramos mientras la aplicación está levantada (no hay base todavía).
public class TramosEnMemoria : ITramoRepository
{
    private readonly List<Tramo> _tramos = new();

    public bool Existe(string codigo) => _tramos.Any(t => t.Codigo == codigo);
    public void Agregar(Tramo tramo) => _tramos.Add(tramo);
    public IReadOnlyList<Tramo> Todos() => _tramos.ToList();
}

public class RutasConocidas : IConsultaDeRutas
{
    private readonly HashSet<string> _rutas;

    public RutasConocidas(IEnumerable<string> rutas) => _rutas = rutas.ToHashSet();

    public bool Existe(string ruta) => _rutas.Contains(ruta);
}
