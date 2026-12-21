namespace Tramos.Contracts;

/// <summary>
/// El dato que ve el panel. Es un record: dos listas con los mismos valores son iguales.
/// </summary>
public sealed record TramoResumen(string Codigo, string Ruta, decimal KmInicio, decimal KmFin);

/// <summary>
/// La consulta que usa el componente. En el modo Auto, el componente corre primero en el servidor y después en el
/// navegador: por eso la llamada va detrás de esta interfaz, con una implementación para cada lado
/// (ConsultaDeTramosEnServidor, con EF Core; ConsultaDeTramosEnCliente, con HttpClient contra la API).
/// </summary>
public interface IConsultaDeTramos
{
    Task<IReadOnlyList<TramoResumen>> ListarPorRutaAsync(string ruta, CancellationToken ct = default);
}
