using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Infrastructure.Persistence;

namespace Tramos.Infrastructure.Tests.Seguimiento;

/// <summary>
/// Cuánto vive el contexto: uno por ámbito (un pedido, en la WebAPI), y nunca dentro de un Singleton.
/// No piden base: el contenedor de servicios valida los tiempos de vida al armarse, sin abrir ninguna conexión.
/// </summary>
public class VidaDelContextoTests
{
    private static readonly ServiceProviderOptions ConValidacion = new() { ValidateScopes = true, ValidateOnBuild = true };

    [Test]
    public void Falla_el_contexto_dentro_de_un_Singleton_no_pasa_la_validacion()
    {
        var servicios = new ServiceCollection();
        servicios.AddDbContext<TramosDbContext>(o => o.UseNpgsql());
        servicios.AddSingleton<RegistroDeBacheos>();

        var ex = Assert.Throws<AggregateException>(() => servicios.BuildServiceProvider(ConValidacion));
        TestContext.Out.WriteLine($"{ex!.GetType().Name}: {ex.Message}");

        Assert.That(ex.Message, Does.Contain("Cannot consume scoped service 'Tramos.Infrastructure.Persistence.TramosDbContext'"));
    }

    [Test]
    public void Con_AddScoped_cada_ambito_tiene_su_propio_contexto()
    {
        var servicios = new ServiceCollection();
        servicios.AddDbContext<TramosDbContext>(o => o.UseNpgsql());
        servicios.AddScoped<RegistroDeBacheos>();
        using var proveedor = servicios.BuildServiceProvider(ConValidacion);

        using var pedido1 = proveedor.CreateScope();
        using var pedido2 = proveedor.CreateScope();
        var a = pedido1.ServiceProvider.GetRequiredService<RegistroDeBacheos>().Contexto;
        var a2 = pedido1.ServiceProvider.GetRequiredService<TramosDbContext>();
        var b = pedido2.ServiceProvider.GetRequiredService<RegistroDeBacheos>().Contexto;
        TestContext.Out.WriteLine($"mismo ámbito, el mismo contexto: {ReferenceEquals(a, a2)}; otro ámbito, otro contexto: {!ReferenceEquals(a, b)}");

        Assert.That(a, Is.SameAs(a2));
        Assert.That(a, Is.Not.SameAs(b));
    }

    /// <summary>Un servicio que guarda el contexto que recibe.</summary>
    public class RegistroDeBacheos(TramosDbContext contexto)
    {
        public TramosDbContext Contexto => contexto;
    }
}
