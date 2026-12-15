namespace Inspeccion.Busqueda.Application;

/// <summary>
/// La fusión por puesto (Reciprocal Rank Fusion): cada lista suma 1 / (constante + puesto) a cada fragmento que
/// trae, con el puesto contado desde 1. Usa sólo el orden de cada lista, nunca su puntaje: por eso junta listas
/// cuyas puntuaciones no están en la misma escala (un conteo de términos y un coseno).
/// La constante de RRF es 60, la del artículo de Cormack, Clarke y Büttcher (SIGIR 2009), y se declara: otros
/// motores usan otra (Qdrant, 2 por omisión y puestos desde 0). En este código «k» queda para los k primeros.
/// </summary>
public sealed class FusionRrf(int constante = FusionRrf.ConstanteDeRrf)
{
    public const int ConstanteDeRrf = 60;

    public int Constante { get; } = constante;

    /// <summary>
    /// Fusiona <paramref name="listas"/> (cada una ordenada de mejor a peor) y devuelve los <paramref name="k"/>
    /// primeros con su puntaje fusionado. Un empate se ordena por id, para que la salida no dependa del orden de llegada.
    /// </summary>
    public IReadOnlyList<Puntuado> Fusionar(IEnumerable<IReadOnlyList<Puntuado>> listas, int k)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(k);
        var suma = new Dictionary<string, double>(StringComparer.Ordinal);
        foreach (var lista in listas)
        {
            for (var i = 0; i < lista.Count; i++)
            {
                var puesto = i + 1;
                suma[lista[i].Id] = suma.GetValueOrDefault(lista[i].Id) + 1.0 / (Constante + puesto);
            }
        }

        return suma
            .OrderByDescending(p => p.Value)
            .ThenBy(p => p.Key, StringComparer.Ordinal)
            .Take(k)
            .Select(p => new Puntuado(p.Key, p.Value))
            .ToList();
    }
}
