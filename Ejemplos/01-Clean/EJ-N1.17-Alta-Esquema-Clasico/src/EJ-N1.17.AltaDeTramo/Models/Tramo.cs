using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace AltaDeTramo.Models;

/// <summary>
/// La clase de la tabla «Tramos»: una propiedad por columna. Es la misma clase en todo el recorrido:
/// la página la recibe del formulario, el servicio la guarda y la base la devuelve.
/// Algunas reglas viven aquí, como atributos, y sólo las comprueba la página (ModelState).
/// </summary>
public class Tramo
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "El código de tramo es obligatorio.")]
    [StringLength(10, MinimumLength = 10, ErrorMessage = "El código de tramo tiene diez caracteres.")]
    public string Codigo { get; set; } = "";

    /// <summary>Los seis primeros caracteres del código. La completa el servicio.</summary>
    public string RutaCodigo { get; set; } = "";

    [Required(ErrorMessage = "La superficie es obligatoria.")]
    public string Superficie { get; set; } = "";

    [Precision(9, 3)]
    [Range(0, 999999.999, ErrorMessage = "La progresiva de origen va de 0 a 999999.999 km.")]
    public decimal ProgresivaOrigenKm { get; set; }

    [Precision(9, 3)]
    [Range(0, 999999.999, ErrorMessage = "La progresiva de destino va de 0 a 999999.999 km.")]
    public decimal ProgresivaDestinoKm { get; set; }

    /// <summary>La pone el servicio al guardar.</summary>
    public DateTime FechaDeCarga { get; set; }

    /// <summary>La cuenta que cargó el tramo. La pone el servicio al guardar.</summary>
    public string? CargadoPor { get; set; }
}
