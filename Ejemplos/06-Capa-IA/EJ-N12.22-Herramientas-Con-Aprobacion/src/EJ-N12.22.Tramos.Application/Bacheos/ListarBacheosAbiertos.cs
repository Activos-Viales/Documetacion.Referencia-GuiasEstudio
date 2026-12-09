using Tramos.Application.Abstractions;
using Tramos.Domain;

namespace Tramos.Application.Bacheos;

/// <summary>Un bacheo sin reparar, con lo que hace falta para contestar: ni su id, ni la fecha, ni quién lo cargó.</summary>
public sealed record BacheoAbierto(decimal ProgresivaKm, decimal AreaM2, string Estado);

public abstract record ResultadoDeLaConsulta
{
    public sealed record Encontrado(string CodigoDeTramo, IReadOnlyList<BacheoAbierto> Abiertos) : ResultadoDeLaConsulta;
    public sealed record TramoInexistente(string CodigoDeTramo) : ResultadoDeLaConsulta;
}

/// <summary>Caso de uso de lectura: los bacheos sin reparar de un tramo. Es la herramienta de sólo lectura.</summary>
public sealed class ListarBacheosAbiertos(ITramoRepository tramos, IBacheoRepository bacheos)
{
    public async Task<ResultadoDeLaConsulta> EjecutarAsync(string codigoDeTramo, CancellationToken cancellationToken = default)
    {
        var codigo = codigoDeTramo.Trim().ToUpperInvariant();
        if (await tramos.BuscarPorCodigoAsync(codigo, cancellationToken) is null)
            return new ResultadoDeLaConsulta.TramoInexistente(codigo);

        var abiertos = (await bacheos.ListarPorTramoAsync(codigo, cancellationToken))
            .Where(b => b.Estado == EstadoDeBacheo.Detectado)
            .OrderBy(b => b.ProgresivaKm)
            .Select(b => new BacheoAbierto(b.ProgresivaKm, b.AreaM2, b.Estado.ToString()))
            .ToList();
        return new ResultadoDeLaConsulta.Encontrado(codigo, abiertos);
    }
}
