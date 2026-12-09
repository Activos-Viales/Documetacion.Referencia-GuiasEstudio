using Tramos.Domain;

namespace Tramos.Application.Tests.Dobles;

/// <summary>
/// Doble escrito a mano del puerto de tramos (R-20). Registra lo que se le agrega y devuelve el resultado de guardado
/// que la prueba configure. No es una base en memoria: no aplica ninguna regla de la base.
/// </summary>
public sealed class RepositorioDeTramosFalso : IRepositorioDeTramos
{
    public List<Tramo> Agregados { get; } = [];

    public ResultadoDeGuardado ResultadoAlGuardar { get; set; } = ResultadoDeGuardado.Guardado;

    /// <summary>Los códigos que la prueba da por existentes en la red.</summary>
    public HashSet<string> CodigosExistentes { get; } = [];

    public bool FueConsultado { get; private set; }

    public Task<bool> ExisteCodigoAsync(CodigoDeTramo codigo, CancellationToken cancelacion = default)
    {
        FueConsultado = true;
        return Task.FromResult(CodigosExistentes.Contains(codigo.Valor));
    }

    public Task<ResultadoDeGuardado> AgregarAsync(Tramo tramo, CancellationToken cancelacion = default)
    {
        if (ResultadoAlGuardar == ResultadoDeGuardado.Guardado)
            Agregados.Add(tramo);
        return Task.FromResult(ResultadoAlGuardar);
    }

    /// <summary>La última ruta que se pidió listar; nula si nunca se listó.</summary>
    public CodigoDeRuta? RutaConsultada { get; private set; }

    public Task<Tramo?> ObtenerAsync(Guid id, CancellationToken cancelacion = default) =>
        Task.FromResult(Agregados.SingleOrDefault(t => t.Id == id));

    /// <summary>El último código que se pidió obtener; nulo si nunca se consultó por código.</summary>
    public CodigoDeTramo? CodigoConsultado { get; private set; }

    public Task<Tramo?> ObtenerPorCodigoAsync(CodigoDeTramo codigo, CancellationToken cancelacion = default)
    {
        CodigoConsultado = codigo;
        return Task.FromResult(Agregados.SingleOrDefault(t => t.Codigo == codigo));
    }

    // El orden es responsabilidad de la implementación real (se prueba contra PostGIS): acá, el de llegada.
    public Task<IReadOnlyList<Tramo>> ListarDeRutaAsync(CodigoDeRuta ruta, CancellationToken cancelacion = default)
    {
        RutaConsultada = ruta;
        return Task.FromResult<IReadOnlyList<Tramo>>(Agregados.Where(t => t.Ruta == ruta).ToList());
    }
}
