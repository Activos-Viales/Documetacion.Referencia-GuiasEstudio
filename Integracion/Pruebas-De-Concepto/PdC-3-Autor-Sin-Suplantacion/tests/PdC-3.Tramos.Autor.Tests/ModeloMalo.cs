using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Application;

namespace Tramos.PdC3.Tests;

/// <summary>
/// El modelo malo de PdC-3: una API que toma el autor del cuerpo del pedido. Es la API de ID-1 entera, con una sola
/// diferencia: el adaptador del puerto IAutorActual ya no es AutorDeLaSesion (la identidad), sino AutorDelCuerpo, que
/// usa el campo «autor» del JSON si viene, y si no, el de la sesión. Es el error que HC-8 prohíbe: «sin que nadie
/// pueda registrar a nombre de otro». Vive sólo en esta prueba; el código de ID-1 no cambia.
/// </summary>
public static class ModeloMalo
{
    public const string Campo = "autor";

    public static void Aplicar(IWebHostBuilder web) =>
        web.ConfigureTestServices(servicios =>
        {
            servicios.AddScoped<IAutorActual, AutorDelCuerpo>();   // gana: es el último registrado
            servicios.AddTransient<IStartupFilter, LeerElAutorDelCuerpo>();
        });

    /// <summary>Al comienzo de cada pedido con JSON, guarda el «autor» del cuerpo y deja el cuerpo para el controlador.</summary>
    private sealed class LeerElAutorDelCuerpo : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> siguiente) => app =>
        {
            app.Use(async (contexto, resto) =>
            {
                if (contexto.Request.ContentType?.Contains("json") == true)
                {
                    contexto.Request.EnableBuffering();
                    try
                    {
                        using var cuerpo = await JsonDocument.ParseAsync(contexto.Request.Body, cancellationToken: contexto.RequestAborted);
                        if (cuerpo.RootElement.ValueKind == JsonValueKind.Object
                            && cuerpo.RootElement.TryGetProperty(Campo, out var autor))
                            contexto.Items[Campo] = autor.GetString();
                    }
                    catch (JsonException) { }
                    contexto.Request.Body.Position = 0;
                }
                await resto();
            });
            siguiente(app);
        };
    }

    private sealed class AutorDelCuerpo(IHttpContextAccessor http) : IAutorActual
    {
        public string NombreDeCuenta =>
            http.HttpContext?.Items[Campo] as string
            ?? http.HttpContext?.User.Identity?.Name
            ?? throw new InvalidOperationException("Sin autor.");
    }
}
