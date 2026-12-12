using Tramos.Application;

namespace Tramos.Infrastructure.Tests.Persistencia;

/// <summary>Doble escrito a mano de la persona autenticada.</summary>
public sealed class UsuarioDePrueba(string identificador) : IUsuarioActual
{
    public string Identificador { get; } = identificador;
}

/// <summary>Reloj fijo: la hora que devuelve es siempre la misma.</summary>
public sealed class RelojFijo(DateTimeOffset ahora) : TimeProvider
{
    public DateTimeOffset Ahora { get; } = ahora;

    public override DateTimeOffset GetUtcNow() => Ahora;
}
