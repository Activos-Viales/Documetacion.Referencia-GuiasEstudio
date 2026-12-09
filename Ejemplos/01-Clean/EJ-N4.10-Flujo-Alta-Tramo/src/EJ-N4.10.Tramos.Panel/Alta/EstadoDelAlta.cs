namespace Tramos.Panel.Alta;

/// <summary>
/// El inventario de estados de la pantalla de alta de un tramo: cada valor es una fila de la tabla de estados del
/// flujo (FLU-ALTA-TRAMO.md, en la carpeta del ejemplo). La pantalla está siempre en uno, y sólo en uno.
/// </summary>
public enum EstadoDelAlta
{
    /// <summary>El formulario, sin un intento de guardar todavía. Es el estado «vacío» de la pantalla.</summary>
    Vacio,

    /// <summary>El pedido viaja a la API: Guardar está deshabilitado. Es el estado «cargando».</summary>
    Enviando,

    /// <summary>La API rechazó un dato (400 por la forma del pedido, 422 por una regla del alta). Se corrige y se vuelve a guardar.</summary>
    ErrorDeEntrada,

    /// <summary>La API dice que quien carga no puede dar de alta tramos (401 o 403).</summary>
    SinPermiso,

    /// <summary>La API no respondió o respondió que no está disponible (502, 503, 504). Probar de nuevo puede andar.</summary>
    Indisponible,

    /// <summary>La API respondió algo que el flujo no prevé (por ejemplo, 500). Probar de nuevo no lo arregla.</summary>
    ErrorInesperado,

    /// <summary>La API respondió 201: el tramo está guardado. Es el estado «con datos».</summary>
    Exito,
}
