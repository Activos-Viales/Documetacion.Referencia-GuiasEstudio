using Tramos.Contracts;

namespace Tramos.Panel.Alta;

/// <summary>
/// Lo que el panel sabe después de pedir el alta: a qué estado pasa la pantalla y con qué. Lo arma ClienteDeTramos a
/// partir de la respuesta HTTP; la pantalla no mira códigos HTTP.
/// </summary>
/// <param name="Estado">El estado al que pasa la pantalla.</param>
/// <param name="Tramo">En el éxito, el tramo como lo publica la API, leído de vuelta desde la ubicación del 201 (puede faltar si esa lectura falló).</param>
/// <param name="Errores">En el error de entrada, los mensajes de la API por campo del pedido («errors» del ProblemDetails).</param>
/// <param name="Detalle">El «detail» del ProblemDetails, si vino.</param>
/// <param name="CodigoHttp">El código de la respuesta, o null si no hubo respuesta.</param>
public sealed record ResultadoDelAlta(
    EstadoDelAlta Estado,
    TramoResponse? Tramo = null,
    IReadOnlyDictionary<string, string[]>? Errores = null,
    string? Detalle = null,
    int? CodigoHttp = null);
