using System.Globalization;

namespace Tramos.Panel.Datos;

/// <summary>
/// El estado de la lista de tramos, entero en la dirección: page, size, q y orden. Así sobrevive a F5 y se puede
/// pasar por chat. Nada vive en localStorage ni en una cookie.
/// Cada parámetro llega como texto (o no llega) y se convierte a mano: un valor que no sirve vuelve al de omisión,
/// en vez de romper la página. Cambiar el orden, el filtro o el tamaño vuelve a la página 1.
/// </summary>
public sealed record EstadoDeLaLista(int Page, int Size, string? Q, string Orden)
{
    public static readonly int[] Tamanos = [10, 25, 50];

    public static readonly string[] Ordenes = ["codigo", "-codigo", "origen", "-origen"];

    public static readonly EstadoDeLaLista PorOmision = new(1, 10, null, "codigo");

    public static EstadoDeLaLista Desde(string? page, string? size, string? q, string? orden)
    {
        var pagina = int.TryParse(page, NumberStyles.None, CultureInfo.InvariantCulture, out var p) && p >= 1 ? p : 1;
        var tamano = int.TryParse(size, NumberStyles.None, CultureInfo.InvariantCulture, out var t) && Tamanos.Contains(t) ? t : 10;
        var texto = string.IsNullOrWhiteSpace(q) ? null : q.Trim();
        var elegido = orden is not null && Ordenes.Contains(orden) ? orden : "codigo";
        return new EstadoDeLaLista(pagina, tamano, texto, elegido);
    }

    public EstadoDeLaLista ConPagina(int pagina) => this with { Page = pagina };

    public EstadoDeLaLista ConTamano(int tamano) => this with { Size = tamano, Page = 1 };

    public EstadoDeLaLista ConOrden(string orden) => this with { Orden = orden, Page = 1 };

    public EstadoDeLaLista SinFiltro() => this with { Q = null, Page = 1 };

    /// <summary>La dirección del panel con este estado, relativa a la base («tramos?page=…»).</summary>
    public string Href => "tramos?" + Parametros();

    /// <summary>El mismo estado, como lo pide la API.</summary>
    public string ConsultaDeLaApi => "api/tramos/pagina?" + Parametros();

    private string Parametros()
    {
        var partes = new List<string>
        {
            $"page={Page.ToString(CultureInfo.InvariantCulture)}",
            $"size={Size.ToString(CultureInfo.InvariantCulture)}",
            $"orden={Uri.EscapeDataString(Orden)}",
        };
        if (Q is not null)
            partes.Add($"q={Uri.EscapeDataString(Q)}");
        return string.Join("&", partes);
    }
}
