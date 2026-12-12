namespace Consola;

/// <summary>
/// El catálogo de destinos: el único lugar donde se arma un enlace. Una respuesta pide un destino por id y con
/// argumentos; el catálogo decide si existe, si el rol lo puede usar y cómo queda la dirección. Siempre relativa.
/// Los ids son los del mapa conversacional de EJ-N12.21 (D-02, D-03, D-04, D-05 y D-06).
/// </summary>
public sealed class CatalogoDeDestinos
{
    /// <summary>Un destino: su rótulo, la plantilla de la ruta, los argumentos que pide y los roles que lo ven.</summary>
    public sealed record Destino(string Id, string Rotulo, string Ruta, IReadOnlyList<string> Argumentos,
        IReadOnlyList<string> Roles, bool EsAccion = false);

    private readonly Dictionary<string, Destino> destinos;

    public CatalogoDeDestinos(IEnumerable<Destino> destinos) =>
        this.destinos = destinos.ToDictionary(d => d.Id, StringComparer.Ordinal);

    /// <summary>
    /// Arma el enlace, o null si el destino no está, el rol no lo tiene, falta un argumento o la ruta no queda relativa.
    /// Los argumentos van escapados: un valor nunca cambia la forma de la ruta.
    /// </summary>
    public Enlace? Armar(PedidoDeDestino pedido, string rol)
    {
        if (!destinos.TryGetValue(pedido.Id, out var d) || !d.Roles.Contains(rol))
            return null;
        var ruta = d.Ruta;
        var rotulo = d.Rotulo;
        foreach (var nombre in d.Argumentos)
        {
            if (pedido.Argumentos is null || !pedido.Argumentos.TryGetValue(nombre, out var valor) || string.IsNullOrWhiteSpace(valor))
                return null;
            ruta = ruta.Replace("{" + nombre + "}", Uri.EscapeDataString(valor));
            rotulo = rotulo.Replace("{" + nombre + "}", valor);
        }
        return EsRelativa(ruta) ? new Enlace(rotulo, ruta, d.EsAccion) : null;
    }

    private static bool EsRelativa(string ruta) =>
        !ruta.StartsWith('/') && !ruta.Contains("//") && !ruta.Contains(':') && !ruta.Contains('<');
}
