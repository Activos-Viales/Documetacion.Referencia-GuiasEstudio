using Microsoft.EntityFrameworkCore;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;

namespace Tramos.Infrastructure.Tests.Registro;

/// <summary>
/// Los datos tampoco van en los mensajes de error: «By default, EF Core will not include the values of any data in
/// exception messages». Dos zonas con el mismo número en el mismo contexto: el error dice qué clave chocó, y el valor
/// sólo con EnableSensitiveDataLogging. No pide base: el choque se detecta al seguir la segunda zona, antes de
/// hablar con la base (la cadena apunta a una base que no existe y nunca se abre).
/// </summary>
public class MensajeDeErrorSinBaseTests
{
    private const string SinBase = "Host=localhost;Database=no_se_abre";

    [Test]
    public void Sin_datos_sensibles_el_error_nombra_la_clave_pero_no_su_valor()
    {
        using var db = new TramosDbContext(
            new DbContextOptionsBuilder<TramosDbContext>().UseNpgsql(SinBase).Options);

        var error = Choque(db);
        TestContext.Out.WriteLine($"{error.GetType().Name}: {error.Message}");

        Assert.That(error.Message, Does.Contain("EnableSensitiveDataLogging"));
        Assert.That(error.Message, Does.Not.Contain("Id: 1"));
    }

    [Test]
    public void Con_datos_sensibles_el_error_muestra_el_valor_que_choco()
    {
        using var db = new TramosDbContext(
            new DbContextOptionsBuilder<TramosDbContext>().UseNpgsql(SinBase).EnableSensitiveDataLogging().Options);

        var error = Choque(db);
        TestContext.Out.WriteLine($"{error.GetType().Name}: {error.Message}");

        Assert.That(error.Message, Does.Contain("Id: 1"));
    }

    private static InvalidOperationException Choque(TramosDbContext db)
    {
        db.Zonas.Add(Zona.Crear(1, "Zona Norte"));
        return Assert.Throws<InvalidOperationException>(() => db.Zonas.Add(Zona.Crear(1, "Zona Norte bis")))!;
    }
}
