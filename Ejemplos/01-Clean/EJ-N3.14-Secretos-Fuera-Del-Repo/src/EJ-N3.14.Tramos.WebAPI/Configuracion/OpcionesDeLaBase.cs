using System.ComponentModel.DataAnnotations;

namespace Tramos.WebAPI.Configuracion;

/// <summary>
/// La cadena de conexión, leída como una clase. Program.cs pide que se valide al arrancar: si el secreto no llegó por
/// ningún lado, la API no arranca y el mensaje dice dónde va. El código no sabe de dónde viene el valor: en
/// desarrollo, de Secret Manager; en un contenedor o en el servidor, de una variable de entorno.
/// </summary>
public sealed class OpcionesDeLaBase
{
    /// <summary>La sección de la configuración: «ConnectionStrings», la misma que lee GetConnectionString.</summary>
    public const string Seccion = "ConnectionStrings";

    /// <summary>La cadena de la base del caso. Lleva la contraseña: es un secreto.</summary>
    [Required(ErrorMessage = "Falta la cadena de conexión «Tramos». En desarrollo: "
        + "dotnet user-secrets set \"ConnectionStrings:Tramos\" \"…\" --project src/EJ-N3.14.Tramos.WebAPI. "
        + "En un contenedor o en el servidor: la variable de entorno ConnectionStrings__Tramos.")]
    public string? Tramos { get; set; }
}
