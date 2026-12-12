using Tramos.Domain;

namespace Tramos.Infrastructure.EnMemoria;

/// <summary>
/// Hace de base mientras no hay base (la base llega con EF Core, en la guía de persistencia): los tramos
/// confirmados y las rutas que existen. Hay uno solo para toda la aplicación, así que lo comparten pedidos
/// simultáneos: por eso cada acceso pasa por un candado.
/// </summary>
public sealed class AlmacenDeTramos
{
    private readonly object _candado = new();
    private readonly List<Tramo> _tramos = new();
    private readonly List<Confirmacion> _confirmaciones = new();

    // Las rutas de la historia del alta del caso de estudio. ILUSTRATIVOS.
    private readonly HashSet<string> _rutas = new() { "RN9999", "RN9998", "RH0001" };

    /// <summary>Qué unidad de trabajo confirmó cada tramo: es lo que deja ver la dependencia cautiva.</summary>
    public record Confirmacion(string Codigo, int UnidadDeTrabajo);

    public bool ExisteRuta(string codigoDeRuta)
    {
        lock (_candado) return _rutas.Contains(codigoDeRuta);
    }

    public bool ExisteTramo(CodigoDeTramo codigo)
    {
        lock (_candado) return _tramos.Any(t => t.Codigo == codigo);
    }

    public Tramo? Buscar(Guid id)
    {
        lock (_candado) return _tramos.FirstOrDefault(t => t.Id == id);
    }

    public void Guardar(IEnumerable<Tramo> tramos, int unidadDeTrabajo)
    {
        lock (_candado)
        {
            foreach (var tramo in tramos)
            {
                _tramos.Add(tramo);
                _confirmaciones.Add(new Confirmacion(tramo.Codigo!.Valor, unidadDeTrabajo));
            }
        }
    }

    public IReadOnlyList<Confirmacion> Confirmaciones
    {
        get { lock (_candado) return _confirmaciones.ToList(); }
    }
}
