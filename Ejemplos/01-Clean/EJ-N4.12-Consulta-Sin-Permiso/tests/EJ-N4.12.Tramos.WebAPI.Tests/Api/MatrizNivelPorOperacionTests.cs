using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;

namespace Tramos.WebAPI.Tests.Api;

/// <summary>
/// La matriz nivel × operación del caso de estudio, celda por celda, contra la API con su base. Cada fila es una
/// operación que la API publica en este paso, y cada columna, quien llama: una cuenta de nivel 1 (Consulta), una de
/// nivel 2 (Carga) o nadie. Las filas de la matriz que piden un endpoint que la API todavía no publica (zonas y rutas,
/// modificar un tramo, el bacheo) no están: no hay política que probar.
/// </summary>
[Category("Base")]
[TestFixture]
public class MatrizNivelPorOperacionTests : ApiConBase
{
    public enum Quien { Nivel1, Nivel2, SinIdentificar }

    private const string AltaValida =
        """{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}""";

    private async Task<HttpClient> ClientePara(Quien quien) => quien switch
    {
        Quien.Nivel1 => await ClienteDe(DeConsulta, ClaveDeConsulta),
        Quien.Nivel2 => await ClienteDe(Operador, ClaveDelOperador),
        _ => ClienteSinSesion(),
    };

    private async Task<Guid> IdDelTramoAsync(string codigo)
    {
        await using var ambito = Servicios.CreateAsyncScope();
        var db = ambito.ServiceProvider.GetRequiredService<TramosDbContext>();
        var valor = CodigoDeTramo.Crear(codigo);
        return await db.Tramos.Where(t => t.Codigo == valor).Select(t => t.Id).SingleAsync();
    }

    [TestCase(Quien.Nivel1, 200)]
    [TestCase(Quien.Nivel2, 200)]
    [TestCase(Quien.SinIdentificar, 401)]
    public async Task Consultar_un_tramo(Quien quien, int esperado)
    {
        var id = await IdDelTramoAsync("RN99990020");
        using var cliente = await ClientePara(quien);
        TestContext.Out.WriteLine($"# Consultar un tramo · {quien}");

        var (estado, _, _) = await PedirAsync(cliente, HttpMethod.Get, $"/api/tramos/{id}");

        Assert.That((int)estado, Is.EqualTo(esperado));
    }

    [TestCase(Quien.Nivel1, 200)]
    [TestCase(Quien.Nivel2, 200)]
    [TestCase(Quien.SinIdentificar, 401)]
    public async Task Consultar_los_tramos_de_una_ruta(Quien quien, int esperado)
    {
        using var cliente = await ClientePara(quien);
        TestContext.Out.WriteLine($"# Consultar los tramos de una ruta · {quien}");

        var (estado, _, _) = await PedirAsync(cliente, HttpMethod.Get, "/api/tramos?ruta=RN9999");

        Assert.That((int)estado, Is.EqualTo(esperado));
    }

    [TestCase(Quien.Nivel1, 403)]
    [TestCase(Quien.Nivel2, 201)]
    [TestCase(Quien.SinIdentificar, 401)]
    public async Task Dar_de_alta_un_tramo(Quien quien, int esperado)
    {
        using var cliente = await ClientePara(quien);
        TestContext.Out.WriteLine($"# Dar de alta un tramo · {quien}");

        var (estado, _, _) = await PedirAsync(cliente, HttpMethod.Post, "/api/tramos", AltaValida);

        Assert.That((int)estado, Is.EqualTo(esperado));
        Assert.That(await TramosConCodigoAsync("RN99990040"), Is.EqualTo(esperado == 201 ? 1 : 0),
            "sólo el alta aceptada escribe");
    }

    [Test]
    public async Task El_403_es_un_ProblemDetails_sin_redireccion()
    {
        using var nivel1 = await ClientePara(Quien.Nivel1);

        var (_, respuesta, _) = await PedirAsync(nivel1, HttpMethod.Post, "/api/tramos", AltaValida);

        Assert.That(respuesta.Headers.Location, Is.Null, "una API no manda a una página de «acceso denegado»");
        Assert.That(respuesta.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
    }

    // La autorización no es validación de negocio: corre antes. Al nivel 1 se le responde 403 sin mirar el cuerpo;
    // el mismo cuerpo, con el nivel 2, llega a la validación y recibe su 400 o su 422.
    [TestCase("""{"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}""", 422,
        TestName = "La_autorizacion_va_antes_que_la_validacion(ruta que no existe)")]
    [TestCase("""{"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}""", 422,
        TestName = "La_autorizacion_va_antes_que_la_validacion(código fuera del diccionario)")]
    [TestCase("""{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}""", 400,
        TestName = "La_autorizacion_va_antes_que_la_validacion(falta un dato)")]
    public async Task La_autorizacion_va_antes_que_la_validacion(string cuerpo, int delNivel2)
    {
        using var nivel1 = await ClientePara(Quien.Nivel1);
        using var nivel2 = await ClientePara(Quien.Nivel2);

        TestContext.Out.WriteLine("# Nivel1");
        var (estado1, _, _) = await PedirAsync(nivel1, HttpMethod.Post, "/api/tramos", cuerpo);
        TestContext.Out.WriteLine("# Nivel2");
        var (estado2, _, _) = await PedirAsync(nivel2, HttpMethod.Post, "/api/tramos", cuerpo);

        Assert.That((int)estado1, Is.EqualTo(403));
        Assert.That((int)estado2, Is.EqualTo(delNivel2));
    }

    [Test]
    public async Task La_sesion_no_pide_nivel_la_cubre_la_politica_de_respaldo()
    {
        // GET /api/cuentas/sesion no lleva política de nivel: cualquier cuenta identificada recibe 200.
        using var nivel1 = await ClientePara(Quien.Nivel1);

        var (estado, _, cuerpo) = await PedirAsync(nivel1, HttpMethod.Get, "/api/cuentas/sesion");

        Assert.That((int)estado, Is.EqualTo(200));
        Assert.That(cuerpo, Does.Contain(DeConsulta));
    }
}
