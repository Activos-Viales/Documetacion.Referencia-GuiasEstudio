using System.Net;
using System.Net.Http.Json;
using Tramos.Contracts;

namespace Tramos.WebAPI.Tests.Integracion;

/// <summary>
/// Datos de partida de las pruebas del bacheo, cargados por la API: la ruta <c>RN9999</c> y el tramo
/// <c>RN99990020</c>, de 0,000 a 12,500 km.
/// </summary>
internal static class DatosDeBacheos
{
    public const string Tramo = "RN99990020";

    public static async Task PrepararAsync(FabricaDeLaApi api)
    {
        await FabricaDeLaApi.VaciarAsync();
        await FabricaDeLaApi.AgregarRutasAsync("RN9999");
        using var cliente = api.CrearCliente(Tokens.Carga("ana.carga"));
        var respuesta = await cliente.PostAsJsonAsync("/tramos",
            new { codigo = Tramo, superficie = "Pavimentada", progresivaInicial = 0m, progresivaFinal = 12.5m });
        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.Created), await respuesta.Content.ReadAsStringAsync());
    }

    public static async Task<BacheoRespuesta> DarDeAltaAsync(
        FabricaDeLaApi api, decimal progresiva = 4.250m, decimal area = 3.75m, string autor = "carga.demo")
    {
        using var cliente = api.CrearCliente(Tokens.Carga(autor));
        var respuesta = await cliente.PostAsJsonAsync("/bacheos", new { codigoTramo = Tramo, progresiva, area });
        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.Created), await respuesta.Content.ReadAsStringAsync());
        return (await respuesta.Content.ReadFromJsonAsync<BacheoRespuesta>())!;
    }
}
