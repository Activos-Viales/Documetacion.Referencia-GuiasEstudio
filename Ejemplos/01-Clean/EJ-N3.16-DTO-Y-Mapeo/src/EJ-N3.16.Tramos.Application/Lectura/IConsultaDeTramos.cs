namespace Tramos.Application.Lectura;

/// <summary>
/// El puerto de la consulta de los tramos de una ruta. Devuelve ya el modelo de lectura: quien lo implementa
/// puede armarlo en la consulta misma (proyección), sin cargar entidades.
/// </summary>
public interface IConsultaDeTramos
{
    Task<IReadOnlyList<TramoDto>> DeLaRutaAsync(string ruta, CancellationToken ct = default);
}
