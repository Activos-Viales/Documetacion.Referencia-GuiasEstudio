using System.Net;
using System.Net.Http.Headers;

namespace Hallazgos.Receptor.Tests;

/// <summary>
/// La ruta de fotos, PUT /respuestas/{clave}/fotos/{id}, con el contrato del receptor de UICascaron v0.5.3:
/// la foto entra una vez (201 y, repetida, 200) y se rechaza si no es image/jpeg (415), si pasa de 10 MB (413)
/// o si el cuerpo no es un JPEG entero (422). Los bytes son ILUSTRATIVOS: un JPEG mínimo, no una foto.
/// </summary>
public class RutaDeFotosTests
{
    private const string Agente = "agente.norte";
    private const string Ruta = "/respuestas/k-foto/fotos/f-1";

    private static readonly byte[] JpegMinimo = [0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, 0x4A, 0x46, 0x49, 0x46, 0x00, 0xFF, 0xD9];

    private static ByteArrayContent Cuerpo(byte[] bytes, string tipo)
    {
        var contenido = new ByteArrayContent(bytes);
        contenido.Headers.ContentType = new MediaTypeHeaderValue(tipo);
        return contenido;
    }

    [Test]
    public async Task La_foto_se_recibe_una_vez_y_la_repetida_da_200()
    {
        using var receptor = new ReceptorDePrueba();
        var cliente = receptor.ClienteDe(Agente);

        var primera = await cliente.PutAsync(Ruta, Cuerpo(JpegMinimo, "image/jpeg"));
        var segunda = await cliente.PutAsync(Ruta, Cuerpo(JpegMinimo, "image/jpeg"));

        Assert.That(primera.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        Assert.That(segunda.StatusCode, Is.EqualTo(HttpStatusCode.OK), "la misma foto otra vez es «repetida»");
    }

    [Test]
    public async Task Una_foto_que_no_va_como_image_jpeg_da_415()
    {
        using var receptor = new ReceptorDePrueba();
        var respuesta = await receptor.ClienteDe(Agente).PutAsync(Ruta, Cuerpo(JpegMinimo, "image/png"));
        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.UnsupportedMediaType));
    }

    [Test]
    public async Task Una_foto_de_mas_de_10_MB_da_413()
    {
        using var receptor = new ReceptorDePrueba();
        var grande = new byte[10 * 1024 * 1024 + 1];
        var respuesta = await receptor.ClienteDe(Agente).PutAsync(Ruta, Cuerpo(grande, "image/jpeg"));
        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.RequestEntityTooLarge));
    }

    [Test]
    public async Task Un_cuerpo_que_no_es_un_JPEG_da_422()
    {
        using var receptor = new ReceptorDePrueba();
        var respuesta = await receptor.ClienteDe(Agente).PutAsync(Ruta, Cuerpo("no es una foto"u8.ToArray(), "image/jpeg"));
        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
    }
}
