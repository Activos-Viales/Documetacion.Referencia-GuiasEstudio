using System.Collections.Concurrent;
using System.Security.Cryptography;
using Hallazgos.Receptor.Identidad;

namespace Hallazgos.Receptor.Fotos;

/// <summary>
/// La foto de un envío, aparte del cuerpo: PUT /respuestas/{clave}/fotos/{id}, con el JPEG entero como cuerpo.
/// Sigue el contrato del receptor de UICascaron v0.5.3 (Demo/tools/UICascaron.Receptor/RecepcionDeFotos.cs y
/// FotosRecibidas.cs), en el mismo orden:
///   413 si pasa de 10 MB (por Content-Length, y también leyendo, sin juntar en memoria más de lo permitido);
///   415 si no llega como image/jpeg;
///   422 si el cuerpo no es un JPEG entero (empieza con FF D8 FF y termina con FF D9);
///   201 «recibida», 200 «repetida» (los mismos bytes otra vez) y 409 (otra foto con la misma clave e id).
/// Lo que este receptor NO revisa, y el de UICascaron sí: que la respuesta haya llegado antes y nombre la foto
/// (404 y 422) y que la foto no traiga la ubicación en sus metadatos (422). Las fotos quedan en memoria: el ejemplo
/// enseña el contrato, no dónde se guardan.
/// </summary>
public static class RecepcionDeFotos
{
    public const long LimiteDeBytes = 10 * 1024 * 1024;

    public static void Mapear(RouteGroupBuilder receptor) =>
        receptor.MapPut("/respuestas/{clave}/fotos/{id}", async (string clave, string id, HttpContext http,
            FotosRecibidas fotos, CancellationToken ct) =>
        {
            if (http.Request.ContentLength > LimiteDeBytes)
                return Resultado(413, $"la foto pasa de {LimiteDeBytes / (1024 * 1024)} MB", clave, id);

            using var cuerpo = new MemoryStream();
            var buffer = new byte[81920];
            int leidos;
            while ((leidos = await http.Request.Body.ReadAsync(buffer, ct)) > 0)
            {
                if (cuerpo.Length + leidos > LimiteDeBytes)
                    return Resultado(413, $"la foto pasa de {LimiteDeBytes / (1024 * 1024)} MB", clave, id);
                cuerpo.Write(buffer, 0, leidos);
            }

            var tipo = http.Request.ContentType;
            if (tipo is null || !tipo.StartsWith("image/jpeg", StringComparison.OrdinalIgnoreCase))
                return Resultado(415, "la foto va como image/jpeg", clave, id);
            var jpeg = cuerpo.ToArray();
            if (!EsJpegEntero(jpeg))
                return Resultado(422, "el cuerpo no es un JPEG entero", clave, id);

            var (status, detalle) = fotos.Guardar(AutorDelToken.De(http.User), clave, id, jpeg);   // autor del token
            return Resultado(status, detalle, clave, id);
        });

    private static bool EsJpegEntero(byte[] b) =>
        b.Length >= 5 && b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF && b[^2] == 0xFF && b[^1] == 0xD9;

    private static IResult Resultado(int status, string detalle, string clave, string id) =>
        Results.Json(new { status, detalle, clave, id }, statusCode: status);
}

/// <summary>Las huellas de las fotos recibidas, por autor, clave e id (en memoria, mientras corre el receptor).</summary>
public sealed class FotosRecibidas
{
    private readonly ConcurrentDictionary<string, string> _huellas = new();

    public (int Status, string Detalle) Guardar(string autor, string clave, string id, byte[] jpeg)
    {
        var huella = Convert.ToHexString(SHA256.HashData(jpeg));
        if (_huellas.TryAdd($"{autor}\n{clave}\n{id}", huella))
            return (201, "recibida");
        return _huellas[$"{autor}\n{clave}\n{id}"] == huella
            ? (200, "repetida")
            : (409, "ya hay otra foto con esa clave e id");
    }
}
