namespace Tramos.Application.Lectura;

/// <summary>Por qué columna se ordena la lista de tramos, y en qué sentido.</summary>
public enum OrdenDeTramos
{
    CodigoAscendente,
    CodigoDescendente,
    OrigenAscendente,
    OrigenDescendente,
}

/// <summary>
/// El pedido de una página de la lista: el texto que se busca en el código (o nada), el orden, el número de página
/// (desde 1) y su tamaño. Quien lo arma ya convirtió y acotó los valores.
/// </summary>
public record ConsultaDeLaLista(string? Texto, OrdenDeTramos Orden, int Pagina, int Tamano);

/// <summary>Una página de la lista: sus tramos y cuántos hay en total con ese filtro (para el paginador).</summary>
public record PaginaDeTramos(IReadOnlyList<TramoDto> Tramos, int Total);
