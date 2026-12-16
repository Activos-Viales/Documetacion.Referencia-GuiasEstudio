using System;
using System.Collections.Generic;

namespace LineaBase.Datos;

public partial class Ruta
{
    public string Codigo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Tramo> Tramos { get; set; } = new List<Tramo>();
}
