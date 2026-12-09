using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;

namespace Tramos.WebAPI.Tests;

/// <summary>
/// La compuerta del contrato: la respuesta del tramo publica exactamente los campos que alguien decidió.
/// Si un campo nuevo de la entidad llega a la respuesta, falla y dice cuál es.
/// Levanta la API de EJ-N3.16 dentro de la prueba, contra la base de la variable ConnectionStrings__Tramos,
/// que borra, migra y siembra (una zona y una ruta) antes de empezar.
/// </summary>
public class ContratoDelTramoTests
{
    // Los nombres como salen en el JSON (camelCase, lo que hace ASP.NET Core por omisión).
    private static readonly string[] CamposDecididos =
        ["id", "codigo", "superficie", "progresivaOrigenKm", "progresivaDestinoKm"];

    private WebApplicationFactory<Program> _fabrica = null!;
    private HttpClient _cliente = null!;

    [OneTimeSetUp]
    public async Task PrepararLaBase()
    {
        _fabrica = new WebApplicationFactory<Program>();
        await using (var ambito = _fabrica.Services.CreateAsyncScope())
        {
            var db = ambito.ServiceProvider.GetRequiredService<TramosDbContext>();
            await db.Database.EnsureDeletedAsync();
            await db.Database.MigrateAsync();    // la migración Inicial de EJ-N2.7
            db.Zonas.Add(Zona.Crear(9, "Zona de pruebas"));
            db.Rutas.Add(Ruta.Crear("RI0009", "Ruta de pruebas", 9));
            await db.SaveChangesAsync();
        }
        _cliente = _fabrica.CreateClient();
    }

    [OneTimeTearDown]
    public void Cerrar()
    {
        _cliente.Dispose();
        _fabrica.Dispose();
    }

    [Test]
    public async Task La_consulta_por_id_publica_solo_los_campos_decididos()
    {
        var alta = await _cliente.PostAsJsonAsync("/api/tramos", new
        {
            codigo = "RI00090010",
            superficie = "Pavimentada",
            progresivaOrigenKm = 0m,
            progresivaDestinoKm = 4.2m,
        });
        Assert.That(alta.StatusCode, Is.EqualTo(HttpStatusCode.Created));

        var json = await _cliente.GetStringAsync(alta.Headers.Location);
        TestContext.Out.WriteLine($"GET {alta.Headers.Location} → {json}");

        Assert.That(Campos(json), Is.EquivalentTo(CamposDecididos),
            $"La respuesta publica: {string.Join(", ", Campos(json))}");
    }

    [Test]
    public async Task La_lista_de_la_ruta_publica_solo_los_campos_decididos()
    {
        var alta = await _cliente.PostAsJsonAsync("/api/tramos", new
        {
            codigo = "RI00090020",
            superficie = "NoPavimentada",
            progresivaOrigenKm = 4.2m,
            progresivaDestinoKm = 9m,
        });
        Assert.That(alta.StatusCode, Is.EqualTo(HttpStatusCode.Created));

        var json = await _cliente.GetStringAsync("/api/tramos?ruta=RI0009");
        TestContext.Out.WriteLine($"GET /api/tramos?ruta=RI0009 → {json}");

        using var documento = JsonDocument.Parse(json);
        Assert.That(documento.RootElement.GetArrayLength(), Is.GreaterThan(0));
        foreach (var tramo in documento.RootElement.EnumerateArray())
            Assert.That(Campos(tramo.GetRawText()), Is.EquivalentTo(CamposDecididos),
                $"La respuesta publica: {string.Join(", ", Campos(tramo.GetRawText()))}");
    }

    private static string[] Campos(string json)
    {
        using var documento = JsonDocument.Parse(json);
        return documento.RootElement.EnumerateObject().Select(p => p.Name).ToArray();
    }
}
