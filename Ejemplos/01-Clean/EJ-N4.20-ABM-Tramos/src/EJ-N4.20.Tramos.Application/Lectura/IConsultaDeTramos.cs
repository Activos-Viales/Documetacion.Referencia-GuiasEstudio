namespace Tramos.Application.Lectura;

/// <summary>
/// El puerto de la consulta de los tramos de una ruta. Devuelve ya el modelo de lectura: quien lo implementa
/// puede armarlo en la consulta misma (proyección), sin cargar entidades.
/// </summary>
public interface IConsultaDeTramos
{
    Task<IReadOnlyList<TramoDto>> DeLaRutaAsync(string ruta, CancellationToken ct = default);

    /// <summary>
    /// Una página de la lista de todos los tramos, filtrada, ordenada y cortada en la base: la pantalla recibe
    /// sólo los tramos de esa página y el total, nunca la lista entera para filtrarla ella.
    /// </summary>
    Task<PaginaDeTramos> PaginaAsync(ConsultaDeLaLista consulta, CancellationToken ct = default);
}
