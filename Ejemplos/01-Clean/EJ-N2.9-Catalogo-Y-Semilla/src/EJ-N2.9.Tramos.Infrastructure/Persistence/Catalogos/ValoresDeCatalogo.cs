using Tramos.Domain;

namespace Tramos.Infrastructure.Persistence.Catalogos;

// Las filas de las tablas de catálogo. No son entidades del dominio: el dominio sigue usando sus enum
// (Superficie, EstadoDeBacheo). Estas clases existen para que la base tenga la lista cerrada de valores,
// con un nombre legible para quien la mire desde afuera (QGIS, una consulta a mano), y para que una clave
// foránea rechace lo que no está en la lista.
//
// El código es la clave y no cambia; el nombre y la descripción sí pueden cambiar.
// Valores del catálogo v1 del caso de estudio: ILUSTRATIVOS, el organismo todavía no dio los suyos.

/// <summary>Una fila del catálogo de superficie del tramo (tabla «Superficies»).</summary>
public class ValorDeSuperficie
{
    public Superficie Codigo { get; init; }

    public string Nombre { get; init; } = "";

    public string Descripcion { get; init; } = "";
}

/// <summary>Una fila del catálogo de estado del bacheo (tabla «EstadosDeBacheo»).</summary>
public class ValorDeEstadoDeBacheo
{
    public EstadoDeBacheo Codigo { get; init; }

    public string Nombre { get; init; } = "";

    public string Descripcion { get; init; } = "";
}

/// <summary>
/// Una fila del catálogo de tipos de activo (tabla «TiposDeActivo»). Ninguna tabla la referencia todavía:
/// el bacheo es el único tipo con tabla propia, y los demás llegan en etapas posteriores.
/// </summary>
public class TipoDeActivo
{
    public int Codigo { get; init; }

    public string Nombre { get; init; } = "";

    /// <summary>«Puntual» o «Lineal». Nulo si el catálogo todavía no la fija (alcantarilla y defensa).</summary>
    public string? Naturaleza { get; init; }
}
