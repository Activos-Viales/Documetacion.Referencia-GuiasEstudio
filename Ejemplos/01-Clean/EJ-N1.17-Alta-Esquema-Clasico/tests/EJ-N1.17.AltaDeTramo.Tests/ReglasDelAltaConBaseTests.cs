using AltaDeTramo.Models;
using AltaDeTramo.Services;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace AltaDeTramo.Tests;

/// <summary>
/// Las mismas siete reglas del alta que EJ-N1.13 prueba sin base, ahora en el esquema clásico.
/// Para llamar a TramoService.Guardar hace falta un TramosContext, y para el contexto, una base: las siete
/// pruebas piden PostgreSQL. Cada una dice en su salida qué pasó.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class ReglasDelAltaConBaseTests
{
    private string _conexion = "";

    [OneTimeSetUp]
    public void LeerLaConexion() => _conexion = BaseDePrueba.Conexion("reglas");

    [SetUp]
    public Task PrepararLaBase() => BaseDePrueba.Preparar(_conexion);

    private static Tramo Nuevo(string codigo, decimal origen, decimal destino, string superficie = "Pavimentada") =>
        new() { Codigo = codigo, Superficie = superficie, ProgresivaOrigenKm = origen, ProgresivaDestinoKm = destino };

    private async Task<int> CuantosTramos()
    {
        await using var db = BaseDePrueba.Nuevo(_conexion);
        return await db.Tramos.CountAsync();
    }

    private async Task Guardar(Tramo tramo)
    {
        await using var db = BaseDePrueba.Nuevo(_conexion);
        await new TramoService(db).Guardar(tramo, "carga.norte");
    }

    private static void Contar(Exception ex) =>
        TestContext.Out.WriteLine($"{ex.GetType().Name}: {ex.Message}"
            + (ex.InnerException is null ? "" : $" | adentro: {ex.InnerException.GetType().Name}: {ex.InnerException.Message}"));

    [Test]
    public async Task El_alta_valida_guarda_el_tramo()
    {
        await Guardar(Nuevo("RN99990040", 20m, 31.5m));

        await using var db = BaseDePrueba.Nuevo(_conexion);
        var guardado = await db.Tramos.SingleAsync(t => t.Codigo == "RN99990040");
        TestContext.Out.WriteLine($"Guardado: {guardado.Codigo}, ruta {guardado.RutaCodigo}, "
            + $"km {guardado.ProgresivaOrigenKm} a {guardado.ProgresivaDestinoKm}, por {guardado.CargadoPor}.");
        Assert.That(await db.Tramos.CountAsync(), Is.EqualTo(2));
    }

    [Test]
    public async Task El_alta_con_un_codigo_que_ya_existe_se_rechaza_y_no_guarda_nada()
    {
        var ex = Assert.ThrowsAsync<InvalidOperationException>(() => Guardar(Nuevo("RN99990020", 20m, 31.5m)));
        Contar(ex!);
        Assert.That(await CuantosTramos(), Is.EqualTo(1));
    }

    [Test]
    public async Task El_alta_en_una_ruta_que_no_existe_se_rechaza_y_no_guarda_nada()
    {
        var ex = Assert.ThrowsAsync<InvalidOperationException>(() => Guardar(Nuevo("RN12340010", 0m, 5m)));
        Contar(ex!);
        Assert.That(await CuantosTramos(), Is.EqualTo(1));
    }

    /// <summary>
    /// La regla «el código es obligatorio» es un atributo de Models.Tramo, y sólo la comprueba la página.
    /// Quien llama al servicio sin pasar por la página no la ve: el servicio falla al cortar el código.
    /// </summary>
    [Test]
    public async Task El_alta_sin_codigo_falla_en_el_servicio_porque_la_regla_esta_en_la_pagina()
    {
        var ex = Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => Guardar(Nuevo("", 20m, 31.5m)));
        Contar(ex!);
        Assert.That(await CuantosTramos(), Is.EqualTo(1));
    }

    [Test]
    public async Task El_alta_con_el_destino_antes_del_origen_se_rechaza_y_no_guarda_nada()
    {
        var ex = Assert.ThrowsAsync<InvalidOperationException>(() => Guardar(Nuevo("RN99990040", 31.5m, 20m)));
        Contar(ex!);
        Assert.That(await CuantosTramos(), Is.EqualTo(1));
    }

    /// <summary>
    /// El rango de la progresiva también es un atributo de Models.Tramo. Por el servicio llega hasta la base,
    /// y la rechaza la columna numeric(9,3).
    /// </summary>
    [Test]
    public async Task La_progresiva_fuera_de_rango_la_rechaza_la_base_no_el_servicio()
    {
        var ex = Assert.ThrowsAsync<DbUpdateException>(() => Guardar(Nuevo("RN99990040", 20m, 1000000m)));
        Contar(ex!);
        Assert.That(ex!.InnerException, Is.TypeOf<PostgresException>());
        TestContext.Out.WriteLine($"SqlState: {((PostgresException)ex.InnerException!).SqlState}");
        Assert.That(await CuantosTramos(), Is.EqualTo(1));
    }

    /// <summary>
    /// Nadie revisa los decimales: ni el atributo Range ni el servicio. La columna numeric(9,3) redondea sin avisar.
    /// </summary>
    [Test]
    public async Task La_progresiva_con_mas_de_tres_decimales_se_guarda_redondeada_sin_aviso()
    {
        await Guardar(Nuevo("RN99990040", 12.3456m, 31.5m));

        await using var db = BaseDePrueba.Nuevo(_conexion);
        var guardado = await db.Tramos.SingleAsync(t => t.Codigo == "RN99990040");
        TestContext.Out.WriteLine($"Se pidió 12.3456 y la base guardó {guardado.ProgresivaOrigenKm}.");
        Assert.That(guardado.ProgresivaOrigenKm, Is.EqualTo(12.346m));
    }
}
