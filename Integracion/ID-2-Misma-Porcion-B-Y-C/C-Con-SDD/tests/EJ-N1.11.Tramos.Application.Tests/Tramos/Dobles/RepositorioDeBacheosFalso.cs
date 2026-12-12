using Tramos.Domain;

namespace Tramos.Application.Tests.Dobles;

/// <summary>
/// Doble escrito a mano del puerto de bacheos (R-19). Guarda en una lista y arma las fichas con una fecha y un autor
/// fijos de prueba; <see cref="ModificarAsync"/> aplica el cambio del Domain en memoria y guarda sólo sin motivos. No
/// es una base en memoria: el orden, el bloqueo y el registro de escritura se prueban contra PostGIS.
/// </summary>
public sealed class RepositorioDeBacheosFalso : IRepositorioDeBacheos
{
    public static readonly DateTimeOffset FechaDePrueba = new(2026, 12, 9, 10, 0, 0, TimeSpan.Zero);
    public const string AutorDePrueba = "prueba.carga";

    private readonly List<FichaDeBacheo> _fichas = [];

    /// <summary>Los bacheos que recibió <see cref="AgregarAsync"/>, en orden de llegada.</summary>
    public List<Bacheo> Agregados { get; } = [];

    /// <summary>Las fichas que guardó <see cref="ModificarAsync"/> (sólo los cambios sin motivos).</summary>
    public List<FichaDeBacheo> Modificados { get; } = [];

    /// <summary>Si se llamó a <see cref="ModificarAsync"/>, se haya guardado o no.</summary>
    public bool SePidioModificar { get; private set; }

    public Task<FichaDeBacheo> AgregarAsync(Bacheo bacheo, CancellationToken cancelacion = default)
    {
        Agregados.Add(bacheo);
        var ficha = new FichaDeBacheo(bacheo, FechaDePrueba, AutorDePrueba, null, null);
        _fichas.Add(ficha);
        return Task.FromResult(ficha);
    }

    public Task<FichaDeBacheo?> ObtenerAsync(Guid id, CancellationToken cancelacion = default) =>
        Task.FromResult(_fichas.SingleOrDefault(f => f.Bacheo.Id == id));

    // El orden es responsabilidad de la implementación real (se prueba contra PostGIS): acá, el de llegada.
    public Task<IReadOnlyList<FichaDeBacheo>> ListarDeTramoAsync(CodigoDeTramo tramo, CancellationToken cancelacion = default) =>
        Task.FromResult<IReadOnlyList<FichaDeBacheo>>(_fichas.Where(f => f.Bacheo.Tramo == tramo).ToList());

    public Task<ResultadoDeModificacion> ModificarAsync(
        Guid id, Func<Bacheo, IReadOnlyList<MotivoDeRechazo>> cambio, CancellationToken cancelacion = default)
    {
        SePidioModificar = true;
        var indice = _fichas.FindIndex(f => f.Bacheo.Id == id);
        if (indice < 0)
            return Task.FromResult<ResultadoDeModificacion>(new ResultadoDeModificacion.NoEncontrado());

        var motivos = cambio(_fichas[indice].Bacheo);
        if (motivos.Count > 0)
            return Task.FromResult<ResultadoDeModificacion>(new ResultadoDeModificacion.Rechazado(motivos));

        var modificada = _fichas[indice] with { FechaModificacion = FechaDePrueba, AutorModificacion = AutorDePrueba };
        _fichas[indice] = modificada;
        Modificados.Add(modificada);
        return Task.FromResult<ResultadoDeModificacion>(new ResultadoDeModificacion.Modificado(modificada));
    }
}
