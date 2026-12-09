using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tramos.WebAPI.Tests;

/// <summary>
/// La API dentro del proceso de la prueba, para las pruebas que no abren la base. Desde que la API valida la cadena
/// de conexión al arrancar, sin cadena no arranca: estas pruebas le dan una que apunta a ninguna base. No es un
/// secreto: no tiene contraseña y nadie la abre.
/// </summary>
internal static class ApiSinBase
{
    public const string CadenaSinBase = "Host=sin-base";

    public static WebApplicationFactory<Program> Fabrica() =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(web =>
            web.UseSetting("ConnectionStrings:Tramos", CadenaSinBase));
}
