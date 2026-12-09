using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Panel.Api;

namespace Tramos.Panel.Tests;

/// <summary>
/// El panel entero dentro de la prueba, con sus clientes de la API apuntando a una API de mentira. Es la de EJ-N4.20 y
/// EJ-N4.11 con los tres clientes de ID-1: los tres hablan con la misma API falsa, como en el sistema hablan con la
/// misma API. La dirección de la API se da aquí: el appsettings.json del panel se toma de EJ-N4.20 por su ruta y llega
/// a la salida de la compilación, no a la carpeta del proyecto, que es la raíz con la que la fábrica levanta el panel.
/// </summary>
public static class PanelConApiFalsa
{
    public static WebApplicationFactory<Program> Crear(ApiFalsa api) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(web =>
        {
            web.UseSetting("Api:BaseUrl", "http://api.prueba/");
            web.ConfigureTestServices(servicios =>
            {
                servicios.AddHttpClient<ClienteDeTramos>().ConfigurePrimaryHttpMessageHandler(() => api);
                servicios.AddHttpClient<ClienteDeBacheos>().ConfigurePrimaryHttpMessageHandler(() => api);
                servicios.AddHttpClient<ModificacionDeBacheos>().ConfigurePrimaryHttpMessageHandler(() => api);
            });
        });
}
