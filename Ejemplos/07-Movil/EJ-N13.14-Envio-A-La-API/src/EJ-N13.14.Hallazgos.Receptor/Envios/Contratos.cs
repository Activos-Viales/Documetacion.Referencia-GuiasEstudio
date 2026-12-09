using System.Text.Json;

namespace Hallazgos.Receptor.Envios;

/// <summary>
/// Lo que manda la app por una acción propia (POST acciones/{accion}): la misma forma que el envío de acción de
/// UICascaron, en JSON con nombres en camelCase. No hay campo de autor: el autor sale del token.
/// </summary>
/// <param name="Accion">El id de la acción («hallazgos.alta»); tiene que ser el de la ruta.</param>
/// <param name="Coleccion">La colección local donde la app guardó el documento («hallazgos»).</param>
/// <param name="IdDelDocumento">El documento que la acción crea o cambia. Dos acciones sobre el mismo documento
/// (alta y anulación) llevan el mismo id y claves distintas.</param>
/// <param name="ClaveIdempotencia">Una por ejecución de la acción: reenviar con la misma clave no duplica.</param>
/// <param name="VersionContenido">La versión del contenido que tomó el dato.</param>
/// <param name="VersionesDeReferencia">Conjunto → versión con que se tomó («plan» → 3).</param>
/// <param name="Datos">Los datos de la acción, tal cual.</param>
public sealed record EnvioDeAccion(
    string Accion,
    string Coleccion,
    string IdDelDocumento,
    string ClaveIdempotencia,
    string VersionContenido,
    Dictionary<string, int>? VersionesDeReferencia,
    JsonElement Datos);

/// <summary>Lo que manda la app por una respuesta a un formulario del framework (POST respuestas).</summary>
public sealed record EnvioDeRespuesta(
    string ClaveIdempotencia,
    string EncuestaId,
    int VersionDefinicion,
    string VersionContenido,
    DateTimeOffset RegistradaEn,
    Dictionary<string, JsonElement> Valores);

/// <summary>Lo que devuelve el receptor por cada envío guardado.</summary>
public sealed record Recibo(string Clave, string Ruta, string Autor, DateTimeOffset RecibidoEl, string Estado)
{
    public static Recibo De(EnvioRecibido envio, string estado) =>
        new(envio.Clave, envio.Ruta, envio.Autor, envio.RecibidoEl, estado);
}
