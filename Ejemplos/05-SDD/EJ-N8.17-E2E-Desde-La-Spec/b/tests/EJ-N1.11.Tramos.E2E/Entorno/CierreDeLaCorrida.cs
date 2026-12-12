using Tramos.E2E.Entorno;

namespace Tramos.E2E;

/// <summary>
/// Cierra la conexión al navegador al terminar la corrida. No comprueba nada: cada caso aplica el estado del entorno
/// en su propio <c>[SetUp]</c>, para quedar ignorado o fallido uno por uno (E-05).
/// </summary>
[SetUpFixture]
public sealed class CierreDeLaCorrida
{
    [OneTimeTearDown]
    public Task CerrarAsync() => EstadoDelEntorno.CerrarAsync();
}
