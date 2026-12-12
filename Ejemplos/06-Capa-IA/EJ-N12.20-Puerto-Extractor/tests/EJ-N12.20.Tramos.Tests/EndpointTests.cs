using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tramos.Tests;

/// <summary>La API entera, con el proveedor «guion» de appsettings.json: sin red y sin modelo.</summary>
public class EndpointTests
{
    private WebApplicationFactory<Program> _fabrica = null!;
    private HttpClient _http = null!;

    [OneTimeSetUp]
    public void Levantar()
    {
        _fabrica = new WebApplicationFactory<Program>();
        _http = _fabrica.CreateClient();
    }

    [OneTimeTearDown]
    public void Bajar()
    {
        _http.Dispose();
        _fabrica.Dispose();
    }

    private Task<HttpResponseMessage> Pedir(string texto) =>
        _http.PostAsJsonAsync("/api/bacheos/propuesta-desde-texto", new { texto });

    [Test]
    public async Task PedidoCompleto_200ConLaPropuesta()
    {
        var r = await Pedir("Anotá un bacheo de 0,60 m² en el km 3,2 del tramo RN99990020.");

        Assert.That(r.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(await r.Content.ReadAsStringAsync(), Does.Contain("\"progresivaKm\":3.2"));
    }

    [Test]
    public async Task AreaInventada_422ConLoQueFalta()
    {
        var r = await Pedir("Anotá un bacheo en el km 3,2 del tramo RN99990020. No medí el área.");

        Assert.That(r.StatusCode, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
        Assert.That(await r.Content.ReadAsStringAsync(), Does.Contain("Falta: área."));
    }
}
