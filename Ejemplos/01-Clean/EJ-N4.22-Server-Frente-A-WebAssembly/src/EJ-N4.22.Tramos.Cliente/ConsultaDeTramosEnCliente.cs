using System.Net.Http.Json;
using Tramos.Contracts;

namespace Tramos.Cliente;

/// <summary>
/// La versión del cliente (Interactive WebAssembly, o Auto ya en el navegador): le pide los datos a la API del
/// servidor, que es la que usa EF Core. El HttpClient llega configurado con la dirección base de la API.
/// </summary>
public sealed class ConsultaDeTramosEnCliente(HttpClient http) : IConsultaDeTramos
{
    public async Task<IReadOnlyList<TramoResumen>> ListarPorRutaAsync(string ruta, CancellationToken ct = default)
    {
        var tramos = await http.GetFromJsonAsync<List<TramoResumen>>(
            $"api/tramos?ruta={Uri.EscapeDataString(ruta)}", ct);
        return tramos ?? [];
    }
}
