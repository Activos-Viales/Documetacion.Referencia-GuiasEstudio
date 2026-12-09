using System.ClientModel;
using System.ClientModel.Primitives;
using Anthropic;
using Anthropic.Core;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using OllamaSharp;
using OpenAI;
using Tramos.Application.Abstractions;
using Tramos.Application.Bacheos;
using Tramos.Infrastructure.AI;
using Tramos.Infrastructure.Datos;

namespace Tramos.Proveedores;

/// <summary>
/// La raíz de composición de la IA: el único archivo que nombra los adaptadores de los proveedores.
/// El caso de uso (ProponerBacheoDesdeTexto) y el adaptador del puerto (ExtractorDeBacheo) son los de
/// EJ-N12.20 y no cambian: sólo conocen IChatClient.
/// </summary>
public static class RaizDeIA
{
    public const string EndpointDeGemini = "https://generativelanguage.googleapis.com/v1beta/openai/";

    public static IServiceCollection AddTramosConIA(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<ITramoRepository, TramosEnMemoria>();

        services.AddOptions<OpcionesDeProveedor>()
            .Bind(configuration.GetSection(OpcionesDeProveedor.Seccion))
            .Validate(o => o.Proveedor is "guion" or "ollama" or "gemini" or "claude",
                "IA__Proveedor tiene que ser «guion», «ollama», «gemini» o «claude».")
            .Validate(o => o.Proveedor != "ollama" || Uri.TryCreate(o.Endpoint, UriKind.Absolute, out _),
                "Con «ollama», IA__Endpoint es obligatorio y tiene que ser una dirección completa (http://…).")
            .Validate(o => o.Proveedor == "guion" || !string.IsNullOrWhiteSpace(o.Modelo),
                "Con «ollama», «gemini» o «claude», IA__Modelo es obligatorio.")
            .Validate(o => o.Proveedor is not ("gemini" or "claude") || !string.IsNullOrWhiteSpace(o.Clave),
                "Con «gemini» o «claude», IA__Clave es obligatoria: se da por variable de entorno, nunca en el repo.");

        services.AddSingleton<IChatClient>(sp => CrearCliente(sp.GetRequiredService<IOptions<OpcionesDeProveedor>>().Value));
        services.AddScoped<IExtractorDeBacheo, ExtractorDeBacheo>();
        services.AddScoped<ProponerBacheoDesdeTexto>();
        return services;
    }

    /// <summary>
    /// Un adaptador por proveedor, y debajo lo que cada uno lleva en el pedido. Con <paramref name="http"/>
    /// se le da al adaptador otro HttpClient (las pruebas lo usan para ver qué viaja, sin red).
    /// </summary>
    public static IChatClient CrearCliente(OpcionesDeProveedor ia, HttpClient? http = null)
    {
        IChatClient adaptador = ia.Proveedor switch
        {
            // Servidor Ollama local, por su API nativa (/api/chat).
            // En CPU una respuesta puede pasar los 100 s que espera un HttpClient por omisión.
            "ollama" => new OllamaApiClient(
                ConDireccion(http ?? new HttpClient { Timeout = TimeSpan.FromMinutes(5) }, ia.Endpoint!), ia.Modelo!, null!),

            // Gemini, por su endpoint compatible con la API de OpenAI: sirve el cliente de OpenAI.
            "gemini" => new OpenAI.Chat.ChatClient(ia.Modelo!, new ApiKeyCredential(ia.Clave!), new OpenAIClientOptions
            {
                Endpoint = new Uri(ia.Endpoint ?? EndpointDeGemini),
                Transport = http is null ? null : new HttpClientPipelineTransport(http),
            }).AsIChatClient(),

            // Claude, con el SDK oficial de C#.
            "claude" => new AnthropicClient(new ClientOptions
            {
                ApiKey = ia.Clave!,
                BaseUrl = ia.Endpoint ?? "https://api.anthropic.com",
                HttpClient = http ?? new HttpClient(),
            }).AsIChatClient(ia.Modelo!, ia.MaxTokens),

            // Sin red ni modelo: el guion de EJ-N12.20.
            _ => new ClienteGuionado(),
        };

        return new ChatClientBuilder(adaptador)
            .ConfigureOptions(o =>
            {
                o.MaxOutputTokens ??= ia.MaxTokens;
                if (ia.Proveedor != "claude")
                    o.Temperature ??= ia.Temperatura;
                if (ia.Proveedor == "ollama")
                {
                    // num_ctx sólo existe en la API nativa de Ollama.
                    if (ia.Contexto is { } contexto)
                        (o.AdditionalProperties ??= [])["num_ctx"] = contexto;
                    // Sin razonamiento: qwen3.5 razona por omisión y, con un tope chico, la respuesta vuelve vacía.
                    o.Reasoning ??= new ReasoningOptions { Effort = ReasoningEffort.None };
                }
            })
            .Build();
    }

    private static HttpClient ConDireccion(HttpClient http, string endpoint)
    {
        http.BaseAddress ??= new Uri(endpoint);
        return http;
    }
}
