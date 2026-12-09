using System.Globalization;
using System.Text.RegularExpressions;
using Tramos.Application.Abstractions;
using Tramos.Domain;

namespace Tramos.Application.Bacheos;

/// <summary>
/// Caso de uso: del texto del inspector, una propuesta de bacheo lista para revisar.
/// Depende del puerto, no del modelo. Las reglas viven aquí y en el dominio, y se prueban sin modelo.
/// </summary>
public sealed partial class ProponerBacheoDesdeTexto(IExtractorDeBacheo extractor, ITramoRepository tramos)
{
    public async Task<ResultadoDeLaPropuesta> EjecutarAsync(string texto, CancellationToken cancellationToken = default)
    {
        var propuesta = await extractor.ExtraerAsync(texto, cancellationToken);
        if (propuesta is null)
            return new ResultadoDeLaPropuesta.SinInterpretacion();

        // Un dato que el texto no dice se trata como ausente, aunque el extractor lo haya dado.
        var numeros = NumerosDelTexto(texto);
        var codigo = propuesta.CodigoDeTramo?.Trim().ToUpperInvariant();
        if (codigo is not null && !texto.Contains(codigo, StringComparison.OrdinalIgnoreCase)) codigo = null;
        var progresiva = propuesta.ProgresivaKm is { } km && numeros.Contains(km) ? km : (decimal?)null;
        var area = propuesta.AreaM2 is { } m2 && numeros.Contains(m2) ? m2 : (decimal?)null;

        var faltan = new List<string>();
        if (codigo is null) faltan.Add("tramo");
        if (progresiva is null) faltan.Add("progresiva");
        if (area is null) faltan.Add("área");
        if (faltan.Count > 0)
            return new ResultadoDeLaPropuesta.Faltan(faltan);

        var tramo = await tramos.BuscarPorCodigoAsync(codigo!, cancellationToken);
        if (tramo is null)
            return new ResultadoDeLaPropuesta.Rechazada($"El tramo {codigo} no existe.");

        try
        {
            var bacheo = Bacheo.Crear(tramo, progresiva!.Value, area!.Value);
            return new ResultadoDeLaPropuesta.Lista(bacheo.CodigoDeTramo, bacheo.ProgresivaKm, bacheo.AreaM2, bacheo.Estado.ToString());
        }
        catch (DomainException ex)
        {
            return new ResultadoDeLaPropuesta.Rechazada(ex.Message);
        }
    }

    /// <summary>Los números que aparecen en el texto, con coma o con punto decimal («3,2» y «3.2» son 3.2).</summary>
    private static HashSet<decimal> NumerosDelTexto(string texto) =>
        Numero().Matches(texto)
            .Select(m => decimal.Parse(m.Value.Replace(',', '.'), CultureInfo.InvariantCulture))
            .ToHashSet();

    [GeneratedRegex(@"[0-9]+(?:[.,][0-9]+)?")]
    private static partial Regex Numero();
}
