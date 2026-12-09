using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Tramos.E2E.Entorno;

/// <summary>Una persona simulada: pega su token en «Ingresar» (FR-003). Usuarios ILUSTRATIVOS.</summary>
public sealed record PersonaSimulada(string Usuario, string Rol, string Token)
{
    public const string UsuarioDeCarga = "e2e.carga";
    public const string UsuarioDeConsulta = "e2e.consulta";
}

/// <summary>La API respondió a <c>/desarrollo/tokens</c> pero no emitió el token.</summary>
public sealed class TokenNoEmitidoException(HttpStatusCode estado)
    : Exception($"La API respondió {(int)estado} a /desarrollo/tokens.")
{
    public HttpStatusCode Estado { get; } = estado;
}

/// <summary>
/// Pide tokens a <c>POST /desarrollo/tokens</c> como preparación (FR-004, E-11). Lee el JSON con
/// <c>System.Text.Json</c>, sin <c>Tramos.Contracts</c>. Si la API no responde en el límite, sale la excepción de
/// <see cref="HttpClient"/> (<see cref="HttpRequestException"/> o <see cref="TaskCanceledException"/>).
/// </summary>
public sealed class TokensDeDesarrollo(Uri api, TimeSpan limiteDeEspera)
{
    public async Task<PersonaSimulada> EmitirAsync(string usuario, string rol)
    {
        using var http = new HttpClient { BaseAddress = api, Timeout = limiteDeEspera };
        using var respuesta = await http.PostAsJsonAsync("desarrollo/tokens", new { usuario, rol });
        if (respuesta.StatusCode != HttpStatusCode.OK)
            throw new TokenNoEmitidoException(respuesta.StatusCode);

        var cuerpo = await respuesta.Content.ReadFromJsonAsync<JsonElement>();
        var token = cuerpo.TryGetProperty("token", out var valor) ? valor.GetString() : null;
        if (string.IsNullOrEmpty(token))
            throw new TokenNoEmitidoException(respuesta.StatusCode);

        return new PersonaSimulada(usuario, rol, token);
    }

    public Task<PersonaSimulada> CargaAsync() => EmitirAsync(PersonaSimulada.UsuarioDeCarga, "carga");

    public Task<PersonaSimulada> ConsultaAsync() => EmitirAsync(PersonaSimulada.UsuarioDeConsulta, "consulta");
}
