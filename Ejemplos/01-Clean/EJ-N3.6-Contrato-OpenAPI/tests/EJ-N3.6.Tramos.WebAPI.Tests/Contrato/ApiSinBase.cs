using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tramos.WebAPI.Tests.Contrato;

/// <summary>
/// La API dentro del proceso, sin base: el documento, la página de Scalar y los 401 no la necesitan, porque la
/// autorización corta el pedido antes de llegar al controlador. La cadena de conexión apunta a una base que no se
/// abre nunca. La API acepta los tokens de TokenDePrueba. El entorno es Development, el de la plantilla.
/// </summary>
public static class ApiSinBase
{
    public static WebApplicationFactory<Program> Crear() =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(web =>
        {
            web.UseSetting("ConnectionStrings:Tramos", "Host=localhost;Database=no_se_abre");
            TokenDePrueba.Configurar(web);
        });
}
