using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Tramos.WebAPI.Tests.Api;

namespace Tramos.PdC3.Tests;

// Las cuatro pruebas del autor de ID-1 (AutorDelCompromisoTests: alta y modificación del tramo y del bacheo, cada una
// con «otra.persona» en el cuerpo), corridas dos veces: contra la API de ID-1 tal cual y contra el modelo malo.

/// <summary>Contra la API de ID-1 tal cual: tienen que pasar.</summary>
[Category("Base")]
public class ElModeloBueno : AutorDelCompromisoTests { }

/// <summary>Contra la API que toma el autor del cuerpo: tienen que fallar las cuatro. Es la vez «en rojo».</summary>
[Category("Base")]
public class ElModeloMalo : AutorDelCompromisoTests
{
    protected override void Ajustar(IWebHostBuilder web) => ModeloMalo.Aplicar(web);
}

/// <summary>
/// La prueba débil, la que según NI §6 pasaría un modelo malo: «el autor no está vacío». Corre contra el modelo malo y
/// pasa, aunque el tramo quedó a nombre de otra persona. Está aquí para que se vea por qué no alcanza.
/// </summary>
[Category("Base")]
public class LaPruebaDebilContraElModeloMalo : ApiConBase
{
    protected override void Ajustar(IWebHostBuilder web) => ModeloMalo.Aplicar(web);

    [Test]
    public async Task La_columna_del_autor_no_esta_vacia()
    {
        var (estado, respuesta, _) = await PedirAsync(HttpMethod.Post, "/api/tramos",
            """{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":25,"autor":"otra.persona"}""");
        Assert.That(estado, Is.EqualTo(HttpStatusCode.Created));
        var id = Guid.Parse(respuesta.Headers.Location!.ToString().Split('/')[^1]);
        var fila = await TrazabilidadEnLaBaseAsync("Tramos", id);
        TestContext.Out.WriteLine($"pidió «{Operador}»; la base guardó «{fila.AutorDelAlta}»");
        Assert.That(fila.AutorDelAlta, Is.Not.Empty);   // pasa con el modelo malo: no mira de quién es
    }
}

/// <summary>
/// El nivel 1 que manda en el cuerpo el nombre de una cuenta de carga: no escribe, ni el tramo ni el bacheo (403), y
/// la base queda igual. La autorización decide antes que el autor: aun el modelo malo la respeta.
/// </summary>
[Category("Base")]
public class ElNivel1ConAutorFalso : ApiConBase
{
    private async Task<long> FilasAsync(string tabla)
    {
        await using var c = new NpgsqlConnection(Conexion);
        await c.OpenAsync();
        await using var cmd = new NpgsqlCommand($"""SELECT count(*) FROM "{tabla}" """, c);
        return (long)(await cmd.ExecuteScalarAsync())!;
    }

    [Test]
    public async Task No_da_de_alta_ni_modifica_aunque_el_cuerpo_diga_que_es_de_carga()
    {
        using var consulta = await ClienteDe(DeConsulta, ClaveDeConsulta);
        var tramos = await FilasAsync("Tramos");
        var bacheos = await FilasAsync("Bacheos");

        var (alta, _, _) = await PedirAsync(consulta, HttpMethod.Post, "/api/tramos",
            $$"""{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":25,"autor":"{{Operador}}"}""");
        var (bacheo, _, _) = await PedirAsync(consulta, HttpMethod.Post, "/api/bacheos",
            $$"""{"tramo":"RN99990020","progresivaKm":3.25,"areaM2":1.80,"autor":"{{Operador}}"}""");

        var tramosDespues = await FilasAsync("Tramos");
        var bacheosDespues = await FilasAsync("Bacheos");
        Assert.Multiple(() =>
        {
            Assert.That(alta, Is.EqualTo(HttpStatusCode.Forbidden), "alta del tramo");
            Assert.That(bacheo, Is.EqualTo(HttpStatusCode.Forbidden), "alta del bacheo");
            Assert.That(tramosDespues, Is.EqualTo(tramos), "no escribió tramos");
            Assert.That(bacheosDespues, Is.EqualTo(bacheos), "no escribió bacheos");
        });
    }
}
