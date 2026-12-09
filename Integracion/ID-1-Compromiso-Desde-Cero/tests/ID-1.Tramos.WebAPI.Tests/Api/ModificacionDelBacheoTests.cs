using System.Net;
using System.Text.Json;

namespace Tramos.WebAPI.Tests.Api;

/// <summary>
/// La modificación del bacheo por la API y contra PostgreSQL (HC-6), antes de la pantalla. Cada prueba parte de la base
/// del conjunto de ejemplo (ApiConBase, de EJ-N4.20) y le suma, aparte de la API, el bacheo del caso: RN99990020,
/// km 3,25, 1,80 m², detectado. Lo que se mira es lo que queda guardado: se vuelve a pedir el bacheo después de cada
/// cambio, también después de cada rechazo.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class ModificacionDelBacheoTests : ApiConBase
{
    private string _bacheo = "";

    [SetUp]
    public async Task ConElBacheoDelCaso()
    {
        await AgregarBacheoAsync("RN99990020", 3.25m, 1.80m);
        var (_, _, lista) = await PedirAsync(HttpMethod.Get, "/api/bacheos");
        using var documento = JsonDocument.Parse(lista);
        _bacheo = $"/api/bacheos/{documento.RootElement[0].GetProperty("id").GetString()}";
    }

    private async Task<(decimal Area, string Estado)> LeerAsync()
    {
        var (estado, _, cuerpo) = await PedirAsync(HttpMethod.Get, _bacheo);
        Assert.That(estado, Is.EqualTo(HttpStatusCode.OK));
        using var documento = JsonDocument.Parse(cuerpo);
        return (documento.RootElement.GetProperty("areaM2").GetDecimal(), documento.RootElement.GetProperty("estado").GetString()!);
    }

    [Test]
    public async Task Corregir_el_area_a_2_10_204_y_la_consulta_muestra_el_area_nueva()
    {
        var (estado, _, _) = await PedirAsync(HttpMethod.Put, $"{_bacheo}/area", """{"areaM2":2.10}""");

        Assert.That(estado, Is.EqualTo(HttpStatusCode.NoContent));
        Assert.That(await LeerAsync(), Is.EqualTo((2.10m, "Detectado")));
    }

    [Test]
    public async Task Marcar_reparado_204_y_otra_vez_422_con_el_dato_estado()
    {
        var (primera, _, _) = await PedirAsync(HttpMethod.Post, $"{_bacheo}/reparacion");
        Assert.That(primera, Is.EqualTo(HttpStatusCode.NoContent));
        Assert.That(await LeerAsync(), Is.EqualTo((1.80m, "Reparado")));

        var (segunda, _, cuerpo) = await PedirAsync(HttpMethod.Post, $"{_bacheo}/reparacion");
        Assert.That(segunda, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
        using var documento = JsonDocument.Parse(cuerpo);
        Assert.That(documento.RootElement.GetProperty("detail").GetString(), Is.EqualTo("El bacheo ya está reparado."));
        Assert.That(documento.RootElement.GetProperty("dato").GetString(), Is.EqualTo("estado"));
        Assert.That(await LeerAsync(), Is.EqualTo((1.80m, "Reparado")), "sigue reparado, sin otro cambio");
    }

    [TestCase("0", "El área del bacheo tiene que ser mayor que cero.")]
    [TestCase("1.234", "El área del bacheo admite hasta dos decimales.")]
    [TestCase("100000", "El área del bacheo no puede pasar de 99999.99 m².")]
    public async Task Un_area_que_rompe_el_diccionario_422_con_el_dato_y_sin_guardar(string area, string mensaje)
    {
        var (estado, _, cuerpo) = await PedirAsync(HttpMethod.Put, $"{_bacheo}/area", $$"""{"areaM2":{{area}}}""");

        Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
        using var documento = JsonDocument.Parse(cuerpo);
        Assert.That(documento.RootElement.GetProperty("detail").GetString(), Is.EqualTo(mensaje));
        Assert.That(documento.RootElement.GetProperty("dato").GetString(), Is.EqualTo("areaM2"));
        Assert.That(await LeerAsync(), Is.EqualTo((1.80m, "Detectado")), "el bacheo quedó como estaba");
    }

    [Test]
    public async Task Sin_area_400_lo_rechaza_el_contrato()
    {
        var (estado, _, cuerpo) = await PedirAsync(HttpMethod.Put, $"{_bacheo}/area", "{}");

        Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(cuerpo, Does.Contain("AreaM2"));
    }

    [Test]
    public async Task Un_bacheo_que_no_existe_404_en_las_dos_operaciones()
    {
        var (area, _, _) = await PedirAsync(HttpMethod.Put, $"/api/bacheos/{Guid.Empty}/area", """{"areaM2":2.10}""");
        var (reparacion, _, _) = await PedirAsync(HttpMethod.Post, $"/api/bacheos/{Guid.Empty}/reparacion");

        Assert.That(area, Is.EqualTo(HttpStatusCode.NotFound));
        Assert.That(reparacion, Is.EqualTo(HttpStatusCode.NotFound));
    }
}
