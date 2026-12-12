// FALLA PROVOCADA (no es parte del ejemplo). Copiá este archivo a src/EJ-N12.20.Tramos.Application/
// y agregá <PackageReference Include="Microsoft.Extensions.AI" /> al .csproj de Application.
// Compila, y la aplicación «anda»; la prueba de arquitectura es la que lo marca.
using Microsoft.Extensions.AI;

namespace Tramos.Application.Bacheos;

public sealed class ExtractorEnApplication(IChatClient chat)
{
    public async Task<string> ExtraerAsync(string texto) =>
        (await chat.GetResponseAsync(texto)).Text;
}
