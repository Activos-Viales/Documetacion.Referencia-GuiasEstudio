using Tramos.Application;
using Tramos.Domain;

namespace Tramos.Infrastructure.EnMemoria;

/// <summary>
/// Guarda lo que un pedido dejó preparado hasta que el caso de uso confirma, como hará el DbContext de EF Core.
/// Es del pedido: cuando el pedido termina, el contenedor la descarta (Dispose) y ya no se puede usar.
/// Cada una lleva un número, para ver en las pruebas cuál usó cada pedido.
/// </summary>
public sealed class UnidadDeTrabajoEnMemoria : IUnidadDeTrabajo, IDisposable
{
    private static int _creadas;
    private readonly AlmacenDeTramos _almacen;
    private readonly List<Tramo> _pendientes = new();

    public UnidadDeTrabajoEnMemoria(AlmacenDeTramos almacen)
    {
        _almacen = almacen;
        Numero = Interlocked.Increment(ref _creadas);
    }

    public int Numero { get; }

    public bool Descartada { get; private set; }

    public void Preparar(Tramo tramo)
    {
        ObjectDisposedException.ThrowIf(Descartada, this);
        _pendientes.Add(tramo);
    }

    public bool EstaPreparado(CodigoDeTramo codigo) => _pendientes.Any(t => t.Codigo == codigo);

    public Task<int> ConfirmarAsync(CancellationToken ct = default)
    {
        ObjectDisposedException.ThrowIf(Descartada, this);
        var filas = _pendientes.Count;
        _almacen.Guardar(_pendientes, Numero);
        _pendientes.Clear();
        return Task.FromResult(filas);
    }

    public void Dispose() => Descartada = true;
}
