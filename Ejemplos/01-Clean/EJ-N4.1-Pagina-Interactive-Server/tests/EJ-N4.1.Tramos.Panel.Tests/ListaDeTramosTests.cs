using Bunit;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Tramos.Contracts;
using Tramos.Panel.Components.Pages;
using Tramos.Panel.Components.Shared;
using Tramos.Panel.Servicios;

namespace Tramos.Panel.Tests;

/// <summary>
/// bUnit pinta los componentes en memoria, sin navegador y sin circuito: prueba lo que hace el C#
/// de la página cuando llega un clic (el dato cambia y la tabla se vuelve a pintar), no el viaje
/// del clic por el circuito.
/// </summary>
public class ListaDeTramosTests
{
    private BunitContext _contexto = default!;

    [SetUp]
    public void Crear()
    {
        _contexto = new BunitContext();
        _contexto.Services.AddScoped<TramosEnMemoria>();
    }

    [TearDown]
    public void Cerrar() => _contexto.Dispose();

    [Test]
    public void Muestra_los_tres_tramos_de_arranque()
    {
        var pagina = _contexto.Render<ListaDeTramos>();

        Assert.That(pagina.FindAll("tbody tr"), Has.Count.EqualTo(3));
    }

    [Test]
    public void Sumar_vuelve_a_pintar_la_tabla_con_un_tramo_mas()
    {
        var pagina = _contexto.Render<ListaDeTramos>();

        pagina.Find("#sumar").Click();

        Assert.That(pagina.FindAll("tbody tr"), Has.Count.EqualTo(4));
        Assert.That(pagina.Find("#resumen").TextContent, Is.EqualTo("Hay 4 tramos. Se sumó RN99990040."));
    }

    [Test]
    public void Quitar_en_una_fila_le_avisa_a_la_pagina_y_la_pagina_quita()
    {
        var pagina = _contexto.Render<ListaDeTramos>();

        pagina.Find("tbody tr:first-child button.quitar").Click();

        Assert.That(pagina.FindAll("tbody tr"), Has.Count.EqualTo(2));
        Assert.That(pagina.Find("#resumen").TextContent, Is.EqualTo("Hay 2 tramos. Se quitó RN99990010."));
    }

    [Test]
    public void La_fila_recibe_el_tramo_por_parametro_y_avisa_su_id_por_evento()
    {
        var tramo = new TramoResponse(Guid.NewGuid(), "RN99990020", "NoPavimentada", 12.500m, 30.250m);
        Guid? avisado = null;

        var fila = _contexto.Render<FilaDeTramo>(parametros => parametros
            .Add(f => f.Tramo, tramo)
            .Add(f => f.AlQuitar, (Guid id) => avisado = id));
        fila.Find("button.quitar").Click();

        Assert.That(fila.Find("td").TextContent, Is.EqualTo("RN99990020"));
        Assert.That(avisado, Is.EqualTo(tramo.Id));
    }
}
