using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Cliente;
using Tramos.Contracts;
using Tramos.Servidor;
using Tramos.Servidor.Datos;

namespace Tramos.Tests;

/// <summary>
/// Corre contra PostgreSQL de verdad: la cadena llega por la variable de entorno ConnectionStrings__Tramos.
/// La API se levanta dentro del proceso de la prueba con WebApplicationFactory.
/// </summary>
[NonParallelizable]
public sealed class AccesoADatosTests
{
    private WebApplicationFactory<Program> _api = null!;
    private IDbContextFactory<TramosContext> _fabrica = null!;

    // Una consulta que tarda medio segundo en la base: deja la primera operación en curso
    // mientras arranca la segunda.
    private const string ConsultaLenta = "SELECT t.* FROM \"Tramos\" AS t CROSS JOIN pg_sleep(0.5)";

    [OneTimeSetUp]
    public async Task CrearBaseYDatos()
    {
        _api = new WebApplicationFactory<Program>();
        _fabrica = _api.Services.GetRequiredService<IDbContextFactory<TramosContext>>();

        await using var db = await _fabrica.CreateDbContextAsync();
        await db.Database.EnsureDeletedAsync();
        await db.Database.EnsureCreatedAsync();
        db.Tramos.AddRange(
            new Tramo { Codigo = "RN99990010", Ruta = "RN9999", KmInicio = 0m, KmFin = 10m },
            new Tramo { Codigo = "RN99990020", Ruta = "RN9999", KmInicio = 10m, KmFin = 20.5m },
            new Tramo { Codigo = "RN99980010", Ruta = "RN9998", KmInicio = 0m, KmFin = 7.25m });
        await db.SaveChangesAsync();
    }

    [OneTimeTearDown]
    public void CerrarApi() => _api.Dispose();

    // 1. Una interfaz, dos implementaciones: el servidor con EF Core y el cliente con HttpClient contra la API.
    [Test]
    public async Task Las_dos_implementaciones_devuelven_lo_mismo()
    {
        IConsultaDeTramos enServidor = new ConsultaDeTramosEnServidor(_fabrica);
        IConsultaDeTramos enCliente = new ConsultaDeTramosEnCliente(_api.CreateClient());

        var delServidor = await enServidor.ListarPorRutaAsync("RN9999");
        var delCliente = await enCliente.ListarPorRutaAsync("RN9999");

        foreach (var t in delCliente)
            TestContext.Out.WriteLine($"cliente: {t}");
        Assert.That(delServidor, Has.Count.EqualTo(2));
        Assert.That(delCliente, Is.EqualTo(delServidor));
    }

    // 2a. Por qué la fábrica: dos operaciones a la vez sobre UN MISMO contexto, como pasaría con un contexto
    // «scoped» compartido por los componentes de un circuito. EF Core corta la segunda.
    [Test]
    public async Task Dos_operaciones_a_la_vez_sobre_un_mismo_contexto_fallan()
    {
        await using var compartido = await _fabrica.CreateDbContextAsync();

        var primera = compartido.Tramos.FromSqlRaw(ConsultaLenta).ToListAsync();
        var segunda = compartido.Tramos.Where(t => t.Ruta == "RN9998").ToListAsync();

        var error = Assert.ThrowsAsync<InvalidOperationException>(async () => await segunda);
        await primera; // la primera termina bien: el contexto se descarta recién cuando no hay nada en curso

        TestContext.Out.WriteLine($"{error!.GetType().FullName}: {error.Message}");
        Assert.That(error.Message, Does.StartWith("A second operation was started on this context instance"));
    }

    // 2b. Lo mismo con la fábrica: cada operación con su contexto corto. Pasan las dos.
    [Test]
    public async Task Con_la_fabrica_las_dos_operaciones_pasan()
    {
        async Task<int> ContarConSuContexto(Func<TramosContext, Task<int>> operacion)
        {
            await using var db = await _fabrica.CreateDbContextAsync();
            return await operacion(db);
        }

        var primera = ContarConSuContexto(db => db.Tramos.FromSqlRaw(ConsultaLenta).CountAsync());
        var segunda = ContarConSuContexto(db => db.Tramos.Where(t => t.Ruta == "RN9998").CountAsync());

        var cuentas = await Task.WhenAll(primera, segunda);

        TestContext.Out.WriteLine($"con la fábrica: {cuentas[0]} y {cuentas[1]} filas, sin error");
        Assert.That(cuentas, Is.EqualTo(new[] { 3, 1 }));
    }
}
