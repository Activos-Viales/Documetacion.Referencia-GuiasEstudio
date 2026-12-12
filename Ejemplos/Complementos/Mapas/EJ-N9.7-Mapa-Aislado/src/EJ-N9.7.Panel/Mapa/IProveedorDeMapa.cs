using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Tramos.Panel.Mapa;

/// <summary>
/// El puerto del mapa: dice qué componente dibuja. Las páginas usan siempre MapaDeTramos, que pide este puerto;
/// cada adaptador es un componente con un parámetro Capa. Cambiar de librería es cambiar el registro, no las páginas.
/// </summary>
public interface IProveedorDeMapa
{
    Type Componente { get; }
}

public sealed class ProveedorDeMapa<TComponente> : IProveedorDeMapa where TComponente : IComponent
{
    public Type Componente => typeof(TComponente);
}

public static class RegistroDelMapa
{
    /// <summary>En Program.cs: builder.Services.AddMapa&lt;MapaLeaflet&gt;(); es la única línea que nombra al adaptador.</summary>
    public static IServiceCollection AddMapa<TComponente>(this IServiceCollection servicios) where TComponente : IComponent =>
        servicios.AddSingleton<IProveedorDeMapa, ProveedorDeMapa<TComponente>>();
}
