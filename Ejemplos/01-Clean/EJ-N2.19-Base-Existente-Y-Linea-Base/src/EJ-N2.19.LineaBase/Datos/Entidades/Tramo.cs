using System;
using System.Collections.Generic;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace LineaBase.Datos;

public partial class Tramo
{
    public int Id { get; set; }

    public string Codigo { get; set; } = null!;

    public string RutaCodigo { get; set; } = null!;

    public decimal KmInicio { get; set; }

    public decimal KmFin { get; set; }

    public string Superficie { get; set; } = null!;

    public decimal? AnchoM { get; set; }

    [Column("observaciones")]
    [StringLength(200)]
    public string? Observaciones { get; set; }

    [Column("fecha_relevamiento")]
    public DateOnly? FechaRelevamiento { get; set; }

    public virtual Ruta RutaCodigoNavigation { get; set; } = null!;
}
