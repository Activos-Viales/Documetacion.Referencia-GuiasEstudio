using Microsoft.EntityFrameworkCore;
using Tramos.Application.Lectura;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;
using Tramos.Infrastructure.Persistence.Consultas;
using Tramos.Infrastructure.Persistence.Repositories;

namespace Tramos.Infrastructure.Tests.ConBase;

/// <summary>
/// La página de la lista de tramos se arma en la base: el filtro, el orden y el corte (LIMIT y OFFSET) van en el SQL, y
/// la aplicación recibe sólo los tramos de esa página y el total. Con 23 tramos (los dos del conjunto de ejemplo y 21
/// de RN9998, ILUSTRATIVOS) la página 3 de 10 tiene 3.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class PaginaDeTramosTests
{
    private string _conexion = "";
    private readonly RegistroDeSql _sql = new();

    [OneTimeSetUp]
    public void LeerLaConexion()
    {
        _conexion = Environment.GetEnvironmentVariable(BaseMigradaTests.Variable) ?? "";
        if (_conexion == "")
            Assert.Ignore($"Sin base: falta la variable {BaseMigradaTests.Variable}.");
    }

    private TramosDbContext Nuevo() =>
        new(new DbContextOptionsBuilder<TramosDbContext>()
            .UseNpgsql(_conexion)
            .LogTo(_sql.Filtro, _sql.Registrar)
            .Options);

    [SetUp]
    public async Task VeintitresTramos()
    {
        _sql.Mostrar = false;
        await using var db = Nuevo();
        await db.Database.EnsureDeletedAsync();
        await db.Database.MigrateAsync();
        db.Zonas.AddRange(Zona.Crear(1, "Zona Norte"), Zona.Crear(2, "Zona Sur"));
        db.Rutas.AddRange(
            Ruta.Crear("RN9999", "Ruta de ejemplo", 1),
            Ruta.Crear("RN9998", "Ruta del puerto", 1),
            Ruta.Crear("RH0001", "Ruta del sur", 2));
        var repositorio = new TramoRepository(db);
        await repositorio.AddAsync(Tramo.Crear(CodigoDeTramo.Crear("RN99990020"), Superficie.Pavimentada, 0m, 12.5m));
        await repositorio.AddAsync(Tramo.Crear(CodigoDeTramo.Crear("RN99990030"), Superficie.NoPavimentada, 12.5m, 20m));
        for (var n = 1; n <= 21; n++)
            await repositorio.AddAsync(Tramo.Crear(CodigoDeTramo.Crear($"RN9998{n * 10:0000}"),
                n % 2 == 0 ? Superficie.Pavimentada : Superficie.NoPavimentada, (n - 1) * 5m, n * 5m));
        await db.SaveChangesAsync();
        _sql.Mostrar = true;
        _sql.Limpiar();
    }

    private async Task<PaginaDeTramos> Pedir(string? texto, OrdenDeTramos orden, int pagina, int tamano)
    {
        await using var db = Nuevo();
        var resultado = await new ConsultaDeTramos(db).PaginaAsync(new ConsultaDeLaLista(texto, orden, pagina, tamano));
        TestContext.Out.WriteLine($"Total {resultado.Total}; en la página: {string.Join(", ", resultado.Tramos.Select(t => t.Codigo))}");
        return resultado;
    }

    [Test]
    public async Task La_pagina_3_de_10_trae_3_y_el_total_23_cortada_en_la_base()
    {
        var resultado = await Pedir(null, OrdenDeTramos.CodigoAscendente, 3, 10);

        Assert.That(resultado.Total, Is.EqualTo(23));
        Assert.That(resultado.Tramos.Select(t => t.Codigo), Is.EqualTo(new[] { "RN99980210", "RN99990020", "RN99990030" }));
        Assert.That(_sql.Comandos.Last(), Does.Contain("LIMIT").And.Contain("OFFSET"));
    }

    [Test]
    public async Task El_orden_descendente_invierte_la_lista()
    {
        var resultado = await Pedir(null, OrdenDeTramos.CodigoDescendente, 1, 10);

        Assert.That(resultado.Tramos[0].Codigo, Is.EqualTo("RN99990030"));
    }

    [Test]
    public async Task El_filtro_busca_dentro_del_codigo_en_la_base_y_sin_importar_mayusculas()
    {
        var resultado = await Pedir(" rn9998002 ", OrdenDeTramos.CodigoAscendente, 1, 10);

        Assert.That(resultado.Total, Is.EqualTo(1));
        Assert.That(resultado.Tramos.Single().Codigo, Is.EqualTo("RN99980020"));
        Assert.That(_sql.Comandos.Last(), Does.Contain("LIKE"));
    }

    [TestCase("%")]
    [TestCase("_")]
    public async Task Un_comodin_de_LIKE_se_busca_como_texto(string texto)
    {
        var resultado = await Pedir(texto, OrdenDeTramos.CodigoAscendente, 1, 10);

        Assert.That(resultado.Total, Is.Zero);
    }
}
