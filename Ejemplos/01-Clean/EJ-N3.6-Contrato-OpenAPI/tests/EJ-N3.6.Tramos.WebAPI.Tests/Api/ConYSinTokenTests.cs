using System.Net;
using System.Net.Http.Headers;

namespace Tramos.WebAPI.Tests.Api;

/// <summary>
/// La misma consulta, sin token y con token, contra la base del conjunto de ejemplo: lo que vería quien prueba desde
/// Scalar antes y después de pegar el token.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class ConYSinTokenTests : ApiConBase
{
    [Test]
    public async Task Sin_token_401_y_con_token_200_con_los_tramos_de_la_ruta()
    {
        var token = Cliente.DefaultRequestHeaders.Authorization;

        Cliente.DefaultRequestHeaders.Authorization = null;
        var (sin, _, _) = await PedirAsync(HttpMethod.Get, "/api/tramos?ruta=RN9999");

        Cliente.DefaultRequestHeaders.Authorization = token;
        TestContext.Out.WriteLine("(con Authorization: Bearer <token>)");
        var (con, _, cuerpo) = await PedirAsync(HttpMethod.Get, "/api/tramos?ruta=RN9999");

        Assert.That(sin, Is.EqualTo(HttpStatusCode.Unauthorized));
        Assert.That(con, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(cuerpo, Does.Contain("RN99990020").And.Contain("RN99990030"));
    }

    [Test]
    public async Task El_alta_sin_token_401_no_guarda_nada()
    {
        var token = Cliente.DefaultRequestHeaders.Authorization;
        Cliente.DefaultRequestHeaders.Authorization = null;
        try
        {
            var (estado, _, _) = await PedirAsync(HttpMethod.Post, "/api/tramos",
                """{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}""");
            Assert.That(estado, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That(await TramosConCodigoAsync("RN99990040"), Is.Zero);
        }
        finally
        {
            Cliente.DefaultRequestHeaders.Authorization = token;
        }
    }
}
