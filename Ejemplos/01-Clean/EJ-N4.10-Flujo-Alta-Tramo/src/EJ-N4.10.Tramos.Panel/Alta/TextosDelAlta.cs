namespace Tramos.Panel.Alta;

/// <summary>
/// El microcopy de la pantalla de alta, en un solo lugar: lo que la persona lee en cada estado. Cada mensaje de error
/// dice qué pasó y qué hacer, y ninguno muestra un código como única explicación. Los textos de las reglas del alta
/// (los 422) no están aquí: los escribe el dominio o el caso de uso, y la pantalla los muestra tal cual, al lado del
/// campo que nombran.
/// </summary>
public static class TextosDelAlta
{
    public const string Guardar = "Guardar";
    public const string Guardando = "Guardando…";

    /// <summary>Arriba del formulario, cuando la API rechazó uno o más datos (400 o 422).</summary>
    public const string ResumenDeEntrada = "No se guardó el tramo: revisá los datos marcados y volvé a guardar.";

    /// <summary>Un rechazo de la API que no nombra un campo del formulario.</summary>
    public const string PedidoNoEntendido = "El servicio de tramos no entendió el pedido. Revisá los datos y volvé a guardar.";

    public const string SinPermiso =
        "No tenés permiso para dar de alta tramos. Si lo necesitás, pedíselo a quien administra el panel.";

    public const string Indisponible =
        "No se pudo guardar: el servicio de tramos no responde. Lo que cargaste sigue en el formulario; "
        + "probá guardar de nuevo en unos minutos.";

    public static string Inesperado(int? codigoHttp) =>
        $"No se pudo guardar por un error del servicio de tramos (respuesta {codigoHttp}). Lo que cargaste sigue en el "
        + "formulario. Si vuelve a pasar, avisale a quien administra el panel.";

    public static string Exito(string? codigo) => $"Tramo {codigo} guardado.";

    /// <summary>
    /// El 400 dice que al pedido le falta un dato (la forma del contrato). El texto del framework está en inglés y
    /// habla del pedido, no de la persona: el panel pone el suyo, por campo.
    /// </summary>
    public static string FaltaElDato(string campo) => campo switch
    {
        nameof(FormularioDeAlta.Codigo) => "Escribí el código del tramo.",
        nameof(FormularioDeAlta.Superficie) => "Elegí la superficie: pavimentada o no pavimentada.",
        nameof(FormularioDeAlta.ProgresivaOrigenKm) => "Escribí la progresiva de origen, en km.",
        nameof(FormularioDeAlta.ProgresivaDestinoKm) => "Escribí la progresiva de destino, en km.",
        _ => PedidoNoEntendido,
    };
}
