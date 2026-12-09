using Tramos.Panel.Datos;

namespace Tramos.Panel.Tests;

/// <summary>
/// La dirección de la lista, convertida a mano: cada parámetro llega como texto, y lo que no sirve vuelve al valor por
/// omisión en vez de romper la página. Cambiar el orden, el tamaño o el filtro vuelve a la página 1.
/// </summary>
public class EstadoDeLaListaTests
{
    [TestCase("3", "25", " rn9998 ", "-codigo", 3, 25, "rn9998", "-codigo")]
    [TestCase(null, null, null, null, 1, 10, null, "codigo")]
    [TestCase("abc", "7", "   ", "nombre", 1, 10, null, "codigo")]
    [TestCase("0", "-10", "", "ORIGEN", 1, 10, null, "codigo")]
    [TestCase("+2", "1e1", null, null, 1, 10, null, "codigo")]
    [TestCase("99999999999", "50", null, "-origen", 1, 50, null, "-origen")]
    public void Cada_parametro_se_convierte_a_mano(
        string? page, string? size, string? q, string? orden, int pagina, int tamano, string? texto, string elegido)
    {
        var estado = EstadoDeLaLista.Desde(page, size, q, orden);
        TestContext.Out.WriteLine($"page={page ?? "∅"} size={size ?? "∅"} q={q ?? "∅"} orden={orden ?? "∅"} -> {estado.Href}");

        Assert.That(estado, Is.EqualTo(new EstadoDeLaLista(pagina, tamano, texto, elegido)));
    }

    [Test]
    public void Cambiar_orden_tamano_o_filtro_vuelve_a_la_pagina_1_y_cambiar_de_pagina_no_toca_lo_demas()
    {
        var estado = EstadoDeLaLista.Desde("3", "10", "RN9998", "codigo");

        Assert.That(estado.ConOrden("-codigo").Href, Is.EqualTo("tramos?page=1&size=10&orden=-codigo&q=RN9998"));
        Assert.That(estado.ConTamano(25).Href, Is.EqualTo("tramos?page=1&size=25&orden=codigo&q=RN9998"));
        Assert.That(estado.SinFiltro().Href, Is.EqualTo("tramos?page=1&size=10&orden=codigo"));
        Assert.That(estado.ConPagina(2).Href, Is.EqualTo("tramos?page=2&size=10&orden=codigo&q=RN9998"));
        Assert.That(estado.ConsultaDeLaApi, Is.EqualTo("api/tramos/pagina?page=3&size=10&orden=codigo&q=RN9998"));
    }

    [Test]
    public void El_texto_del_filtro_viaja_escapado()
    {
        var estado = EstadoDeLaLista.Desde(null, null, "a&b c", null);

        Assert.That(estado.Href, Is.EqualTo("tramos?page=1&size=10&orden=codigo&q=a%26b%20c"));
    }
}
