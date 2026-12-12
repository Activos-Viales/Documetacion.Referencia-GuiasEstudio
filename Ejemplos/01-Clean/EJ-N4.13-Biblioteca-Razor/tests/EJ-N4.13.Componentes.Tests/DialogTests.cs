namespace Componentes.Tests;

/// <summary>
/// El diálogo de confirmación: no se ve hasta que la página lo pide, y ConfirmAsync devuelve la
/// decisión de la persona. Ninguna función de JavaScript: bUnit no tiene navegador, y si el
/// componente llamara a una, la prueba fallaría.
/// </summary>
public class DialogTests
{
    private static readonly ConfirmationRequest Baja =
        new("¿Dar de baja el tramo RN99990020?", "El tramo deja de aparecer en el listado.", "Dar de baja");

    [Test]
    public void No_dibuja_nada_hasta_que_la_pagina_pide_la_confirmacion()
    {
        using var ctx = new BunitContext();
        var cut = ctx.Render<Dialog>();

        Assert.That(cut.FindAll("[role=dialog]"), Is.Empty);
    }

    [Test]
    public async Task Confirmar_devuelve_true_y_cierra()
    {
        using var ctx = new BunitContext();
        var cut = ctx.Render<Dialog>();

        Task<bool> decision = null!;
        await cut.InvokeAsync(() => { decision = cut.Instance.ConfirmAsync(Baja); });
        Assert.That(cut.Find("#dialogo-titulo").TextContent, Is.EqualTo("¿Dar de baja el tramo RN99990020?"));
        Assert.That(cut.Find("[data-accion=confirmar]").TextContent, Is.EqualTo("Dar de baja"));
        Assert.That(cut.Find("[data-accion=confirmar]").ClassList, Does.Contain("btn--danger"));

        cut.Find("[data-accion=confirmar]").Click();

        Assert.That(await decision, Is.True);
        Assert.That(cut.FindAll("[role=dialog]"), Is.Empty);
    }

    [Test]
    public async Task Cancelar_devuelve_false_y_cierra()
    {
        using var ctx = new BunitContext();
        var cut = ctx.Render<Dialog>();

        Task<bool> decision = null!;
        await cut.InvokeAsync(() => { decision = cut.Instance.ConfirmAsync(Baja); });
        cut.Find("[data-accion=cancelar]").Click();

        Assert.That(await decision, Is.False);
        Assert.That(cut.FindAll("[role=dialog]"), Is.Empty);
    }

    [Test]
    public async Task Un_segundo_pedido_con_el_dialogo_abierto_se_rechaza()
    {
        using var ctx = new BunitContext();
        var cut = ctx.Render<Dialog>();

        await cut.InvokeAsync(() => { _ = cut.Instance.ConfirmAsync(Baja); });

        Assert.ThrowsAsync<InvalidOperationException>(
            async () => await cut.InvokeAsync(() => { _ = cut.Instance.ConfirmAsync(Baja); }));
    }
}
