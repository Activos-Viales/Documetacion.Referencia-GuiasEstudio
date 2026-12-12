using Bunit;
using Microsoft.Extensions.DependencyInjection;

namespace Consola.Tests;

/// <summary>Arma la consola dentro de bUnit con el catálogo y las pantallas del panel (una copia chica, ILUSTRATIVA).</summary>
internal static class Montaje
{
    public static readonly CatalogoDeDestinos Catalogo = new(
    [
        new("D-02", "Ver los tramos de {codigo}", "tramos?q={codigo}", ["codigo"], ["consulta", "carga"]),
        new("D-04", "Ver los bacheos", "bacheos", [], ["consulta", "carga"]),
        new("D-06", "Revisar y registrar",
            "tramos?alta=1&codigo={codigo}&superficie={superficie}&desde={desde}&hasta={hasta}",
            ["codigo", "superficie", "desde", "hasta"], ["carga"], EsAccion: true),
    ]);

    public static readonly PantallasDelPanel Pantallas = new(
    [
        new("", "Inicio", [new("¿Qué tramos tiene la RN9999?"), new("¿Qué es una progresiva?"),
            new("Cargá el tramo RN99990040, no pavimentado, del km 20 al 32", ["carga"])]),
    ]);

    public static (IRenderedComponent<ConsolaConversacional> Consola, ConversacionDeLaConsola Conversacion) Montar(
        BunitContext ctx, IRespondedor respondedor, OpcionesDeLaConsola? opciones = null, Redactor? redactor = null)
    {
        ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        opciones ??= new OpcionesDeLaConsola { AvisoDeDemora = TimeSpan.FromMilliseconds(300) };
        if (redactor is null) opciones.MotivoIaApagada ??= "no hay un modelo configurado.";
        var conversacion = new ConversacionDeLaConsola(respondedor, Catalogo, opciones, redactor);
        ctx.Services.AddSingleton(conversacion);
        ctx.Services.AddSingleton(Pantallas);
        var cut = ctx.Render<ConsolaConversacional>();
        return (cut, conversacion);
    }

    public static void Abrir(this IRenderedComponent<ConsolaConversacional> cut) =>
        cut.Find("button[data-accion=abrir]").Click();

    public static void Escribir(this IRenderedComponent<ConsolaConversacional> cut, string texto)
    {
        cut.Find("textarea").Input(texto);
        cut.Find("button[data-accion=enviar]").Click();
    }

    public static string Estado(this IRenderedComponent<ConsolaConversacional> cut) =>
        cut.Find("section.consola").GetAttribute("data-estado")!;

    public static void Esperar(this IRenderedComponent<ConsolaConversacional> cut, Func<bool> condicion) =>
        cut.WaitForState(condicion, TimeSpan.FromSeconds(10));

    public static bool Hay(this IRenderedComponent<ConsolaConversacional> cut, string selector) =>
        cut.FindAll(selector).Count > 0;
}
