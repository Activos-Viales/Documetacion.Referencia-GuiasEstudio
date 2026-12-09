namespace Tramos.Application.Tests;

/// <summary>Doble de prueba de la unidad de trabajo: cuenta cuántas veces se confirmó.</summary>
public class FakeUnidadDeTrabajo : IUnidadDeTrabajo
{
    public int Confirmaciones { get; private set; }

    public Task<int> ConfirmarAsync(CancellationToken ct = default)
    {
        Confirmaciones++;
        return Task.FromResult(1);
    }
}
