namespace Consola.Tests;

/// <summary>Un respondedor que contesta lo que la prueba le diga, cuando la prueba lo diga.</summary>
internal sealed class RespondedorDePrueba : IRespondedor
{
    private TaskCompletionSource<Resultado> pendiente = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public Func<Consulta, Resultado>? Responder { get; set; }
    public Exception? Fallar { get; set; }
    public List<Consulta> Consultas { get; } = [];

    public async Task<Resultado> ResponderAsync(Consulta consulta, CancellationToken ct)
    {
        Consultas.Add(consulta);
        if (Fallar is { } ex) throw ex;
        if (Responder is { } responder) return responder(consulta);
        // Sin respuesta: queda pensando hasta que la prueba conteste o se cancele.
        using var registro = ct.Register(() => pendiente.TrySetCanceled(ct));
        return await pendiente.Task;
    }

    public void Contestar(Resultado resultado) => pendiente.TrySetResult(resultado);
}
