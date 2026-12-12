using Bunit;
using TestContext = NUnit.Framework.TestContext;
using Tramos.Panel.Components.Pages;

namespace Tramos.Panel.Tests.Alta;

/// <summary>Lo que hace la persona en la pantalla de alta, y lo que ve, para las pruebas con bUnit.</summary>
internal static class Pantalla
{
    public static void Cargar(IRenderedComponent<AltaDeTramo> cut, string codigo, string superficie, string origen, string destino)
    {
        cut.Find("#codigo").Change(codigo);
        cut.Find("#superficie").Change(superficie);
        cut.Find("#origen").Change(origen);
        cut.Find("#destino").Change(destino);
    }

    public static void Guardar(IRenderedComponent<AltaDeTramo> cut) => cut.Find("form").Submit();

    /// <summary>
    /// Espera a que la pantalla salga de Enviando (la respuesta llegó), hasta 15 segundos. Se espera por el estado y
    /// recién después se comprueba: un Assert que falla mientras se espera queda anotado en NUnit aunque después pase.
    /// </summary>
    public static void Esperar(IRenderedComponent<AltaDeTramo> cut) =>
        cut.WaitForState(() => Estado(cut) != "Enviando", TimeSpan.FromSeconds(15));

    public static string Estado(IRenderedComponent<AltaDeTramo> cut) => cut.Find("div.alta").GetAttribute("data-estado")!;

    /// <summary>El mensaje debajo del campo con ese id, o null si no hay.</summary>
    public static string? MensajeDe(IRenderedComponent<AltaDeTramo> cut, string id)
    {
        var campo = cut.FindAll(".form__field").FirstOrDefault(f => f.QuerySelector($"#{id}") is not null);
        return campo?.QuerySelector(".validation-message")?.TextContent.Trim();
    }

    /// <summary>El texto del aviso, o null si no hay. La región del aviso está siempre: vacía, no cuenta.</summary>
    public static string? Aviso(IRenderedComponent<AltaDeTramo> cut) =>
        cut.FindAll("[role=alert], [role=status]").Select(a => a.TextContent.Trim()).FirstOrDefault(t => t.Length > 0);

    /// <summary>Lo que se ve, en pocas líneas, para la salida de la prueba.</summary>
    public static void Imprimir(IRenderedComponent<AltaDeTramo> cut)
    {
        TestContext.Out.WriteLine($"  estado: {Estado(cut)}");
        var aviso = cut.FindAll("[role=alert], [role=status]").FirstOrDefault(a => a.TextContent.Trim().Length > 0);
        if (aviso is not null)
            TestContext.Out.WriteLine($"  aviso ({aviso.ClassName}): {aviso.TextContent.Trim()}");
        foreach (var campo in cut.FindAll(".form__field"))
        {
            var entrada = campo.QuerySelector("input, select")!;
            var valor = entrada.GetAttribute("value");
            var mensaje = campo.QuerySelector(".validation-message")?.TextContent.Trim();
            TestContext.Out.WriteLine($"  {entrada.Id} = «{valor}»{(entrada.ClassList.Contains("invalid") ? " [marcado]" : "")}"
                + (mensaje is null ? "" : $" -> {mensaje}"));
        }
        var boton = cut.FindAll("button[type=submit]").FirstOrDefault();
        if (boton is not null)
            TestContext.Out.WriteLine($"  botón: «{boton.TextContent.Trim()}»{(boton.HasAttribute("disabled") ? " (deshabilitado)" : "")}");
    }
}
