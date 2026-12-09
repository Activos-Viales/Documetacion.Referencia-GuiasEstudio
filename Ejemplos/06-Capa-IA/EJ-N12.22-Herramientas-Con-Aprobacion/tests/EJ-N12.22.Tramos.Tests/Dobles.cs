using Tramos.Application.Abstractions;

namespace Tramos.Tests;

/// <summary>Un usuario fijo, para probar los casos de uso sin identidad web.</summary>
public sealed class UsuarioFijo(string nombre, NivelDeAcceso nivel) : IUsuarioActual
{
    public string Nombre { get; } = nombre;
    public NivelDeAcceso Nivel { get; } = nivel;
}

/// <summary>Un reloj que no avanza: la fecha del alta se puede comparar.</summary>
public sealed class RelojFijo(DateTimeOffset ahora) : TimeProvider
{
    public static readonly DateTimeOffset Ahora = new(2026, 12, 9, 15, 0, 0, TimeSpan.Zero);

    public RelojFijo() : this(Ahora) { }

    public override DateTimeOffset GetUtcNow() => ahora;
}
