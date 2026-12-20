// EJ-N13.12 · Lo que se cambia en src/GuiaMovil.Shell/Hosting/AccionesDeLaApp.cs de la app generada:
// la acción del toque, declarada por el contenedor nativo como encolable (sin red, va al outbox).
using UICascaron.Core.Red;

namespace UICascaron.Shell.Hosting;

public sealed record AccionesDeLaApp(IReadOnlyList<AccionDeclarada> Acciones, IReadOnlyDictionary<string, ClaseDeAccion>? Endurecidas = null)
{
    public static AccionesDeLaApp Ninguna { get; } = new([]);
}

public static class AccionesDeLaPoc
{
    public const string AltaDeHallazgo = "hallazgos.alta";

    public static AccionesDeLaApp Declarar() => new(
    [
        new(AltaDeHallazgo, ClaseDeAccion.Encolable, [],
            "Un toque crea el hallazgo: sin red queda en el outbox y sale solo cuando vuelve.")
    ]);
}
