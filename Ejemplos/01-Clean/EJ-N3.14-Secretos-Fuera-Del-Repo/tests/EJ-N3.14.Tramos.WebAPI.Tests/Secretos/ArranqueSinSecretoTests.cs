using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Options;

namespace Tramos.WebAPI.Tests.Secretos;

/// <summary>
/// Sin la cadena de conexión, la API no arranca, y el mensaje dice dónde va. No pide base: falla antes de abrirla.
/// </summary>
public class ArranqueSinSecretoTests
{
    [Test]
    public void Sin_la_cadena_de_conexion_la_API_no_arranca_y_dice_donde_va()
    {
        // Vacía a propósito: tapa lo que hubiera en Secret Manager o en una variable de entorno de esta máquina.
        using var fabrica = new WebApplicationFactory<Program>().WithWebHostBuilder(web =>
            web.UseSetting("ConnectionStrings:Tramos", ""));

        var error = Assert.Catch(() => fabrica.CreateClient());

        // El error de la validación puede venir envuelto: se busca en la cadena de excepciones internas.
        var validacion = Cadena(error).OfType<OptionsValidationException>().FirstOrDefault();
        TestContext.Out.WriteLine($"{validacion?.GetType().Name}: {validacion?.Message}");

        Assert.That(validacion, Is.Not.Null, "se esperaba la validación de las opciones al arrancar");
        Assert.That(validacion!.OptionsType.Name, Is.EqualTo("OpcionesDeLaBase"));
        Assert.That(validacion.Message, Does.Contain("dotnet user-secrets set"));
        Assert.That(validacion.Message, Does.Contain("ConnectionStrings__Tramos"));
    }

    private static IEnumerable<Exception> Cadena(Exception? error)
    {
        for (; error is not null; error = error.InnerException)
            yield return error;
    }
}
