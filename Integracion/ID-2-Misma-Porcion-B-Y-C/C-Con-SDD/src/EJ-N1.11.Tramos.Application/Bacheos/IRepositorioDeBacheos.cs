using Tramos.Domain;

namespace Tramos.Application;

/// <summary>Los bacheos guardados. Lo implementa Infrastructure.</summary>
public interface IRepositorioDeBacheos
{
    /// <summary>Guarda el bacheo; la ficha trae la fecha y el autor del alta que asignó la persistencia (R-08).</summary>
    Task<FichaDeBacheo> AgregarAsync(Bacheo bacheo, CancellationToken cancelacion = default);

    /// <summary>La ficha del bacheo con ese identificador, o nula.</summary>
    Task<FichaDeBacheo?> ObtenerAsync(Guid id, CancellationToken cancelacion = default);

    /// <summary>Los bacheos del tramo por progresiva ascendente, luego por orden de alta y, en empate, por id (R-12).</summary>
    Task<IReadOnlyList<FichaDeBacheo>> ListarDeTramoAsync(CodigoDeTramo tramo, CancellationToken cancelacion = default);

    /// <summary>
    /// Aplica <paramref name="cambio"/> (un método del Domain) al bacheo con la fila bloqueada, de modo que dos
    /// modificaciones simultáneas del mismo bacheo se hagan una después de la otra (FR-011, R-09). Sin motivos guarda
    /// (con la fecha y el autor de la modificación); con motivos no guarda nada.
    /// </summary>
    Task<ResultadoDeModificacion> ModificarAsync(
        Guid id, Func<Bacheo, IReadOnlyList<MotivoDeRechazo>> cambio, CancellationToken cancelacion = default);
}

/// <summary>Lo que hizo <see cref="IRepositorioDeBacheos.ModificarAsync"/>.</summary>
public abstract record ResultadoDeModificacion
{
    private ResultadoDeModificacion()
    {
    }

    /// <summary>No existe un bacheo con ese identificador.</summary>
    public sealed record NoEncontrado : ResultadoDeModificacion;

    /// <summary>El Domain rechazó el cambio; no se guardó nada.</summary>
    public sealed record Rechazado(IReadOnlyList<MotivoDeRechazo> Motivos) : ResultadoDeModificacion;

    /// <summary>El cambio quedó guardado; la ficha trae la fecha y el autor de la modificación.</summary>
    public sealed record Modificado(FichaDeBacheo Ficha) : ResultadoDeModificacion;
}
