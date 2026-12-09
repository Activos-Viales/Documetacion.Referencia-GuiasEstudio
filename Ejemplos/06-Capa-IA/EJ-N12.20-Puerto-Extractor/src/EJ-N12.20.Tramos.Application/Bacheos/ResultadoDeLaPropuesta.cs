namespace Tramos.Application.Bacheos;

/// <summary>Los cuatro finales posibles. Ninguno guarda nada: la persona revisa y registra.</summary>
public abstract record ResultadoDeLaPropuesta
{
    /// <summary>Los tres datos están en el texto y pasan las reglas del dominio.</summary>
    public sealed record Lista(string CodigoDeTramo, decimal ProgresivaKm, decimal AreaM2, string Estado) : ResultadoDeLaPropuesta;

    /// <summary>Falta algún dato, o el extractor dio uno que el texto no dice: se pide, no se inventa.</summary>
    public sealed record Faltan(IReadOnlyList<string> Datos) : ResultadoDeLaPropuesta;

    /// <summary>Los datos están, pero una regla los rechaza (el tramo no existe, el km está fuera del tramo…).</summary>
    public sealed record Rechazada(string Motivo) : ResultadoDeLaPropuesta;

    /// <summary>El extractor no pudo interpretar el texto: queda el formulario de alta.</summary>
    public sealed record SinInterpretacion : ResultadoDeLaPropuesta;
}
