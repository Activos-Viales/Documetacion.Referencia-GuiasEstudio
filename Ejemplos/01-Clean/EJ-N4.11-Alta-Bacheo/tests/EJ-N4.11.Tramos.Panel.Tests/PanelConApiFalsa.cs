using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Panel.Api;

namespace Tramos.Panel.Tests;

/// <summary>El panel entero dentro de la prueba, con su cliente de la API apuntando a una API de mentira.</summary>
public static class PanelConApiFalsa
{
    public static WebApplicationFactory<Program> Crear(ApiFalsa api) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(web =>
            web.ConfigureTestServices(servicios =>
                servicios.AddHttpClient<ClienteDeBacheos>().ConfigurePrimaryHttpMessageHandler(() => api)));
}
