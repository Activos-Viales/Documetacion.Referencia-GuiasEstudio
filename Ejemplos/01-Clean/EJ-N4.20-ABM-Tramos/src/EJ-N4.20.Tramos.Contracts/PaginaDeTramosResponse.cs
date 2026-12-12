namespace Tramos.Contracts;

/// <summary>
/// Una página de la lista de tramos (GET /api/tramos/pagina): los tramos de esa página, cuántos hay en total con
/// ese filtro, y la página y el tamaño que se usaron. Con el total, el panel arma el paginador sin pedir la lista entera.
/// </summary>
public record PaginaDeTramosResponse(
    IReadOnlyList<TramoResponse> Tramos,
    int Total,
    int Pagina,
    int Tamano);
