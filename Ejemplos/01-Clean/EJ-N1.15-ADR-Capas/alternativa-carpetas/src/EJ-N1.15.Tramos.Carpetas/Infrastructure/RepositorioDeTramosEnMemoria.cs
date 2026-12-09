using Tramos.Carpetas.Application;
using Tramos.Carpetas.Domain;

namespace Tramos.Carpetas.Infrastructure;

// El cómo: en este ejemplo, una lista en memoria. No hay base.
public class RepositorioDeTramosEnMemoria : IRepositorioDeTramos
{
    private readonly List<Tramo> _tramos = new();

    public void Guardar(Tramo tramo)
    {
        _tramos.Add(tramo);
    }

    public int Cantidad()
    {
        return _tramos.Count;
    }
}
