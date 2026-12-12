using Tramos.Application;

namespace Tramos.Infrastructure.EnMemoria;

/// <summary>El adaptador del puerto IConsultaDeRutas (declarado en Application). No guarda nada propio.</summary>
public sealed class ConsultaDeRutasEnMemoria : IConsultaDeRutas
{
    private readonly AlmacenDeTramos _almacen;

    public ConsultaDeRutasEnMemoria(AlmacenDeTramos almacen) => _almacen = almacen;

    public Task<bool> ExisteAsync(string codigoDeRuta, CancellationToken ct = default) =>
        Task.FromResult(_almacen.ExisteRuta(codigoDeRuta));
}
