namespace Componentes;

/// <summary>
/// Lo que la página le pide al diálogo. El título nombra lo que se va a perder (la aplicación pone
/// el nombre de su objeto); el aviso dice qué pasa después; el rótulo de la acción es el verbo exacto.
/// </summary>
/// <param name="Title">La pregunta, con el nombre de lo que se afecta.</param>
/// <param name="Notice">La consecuencia, en una oración.</param>
/// <param name="ActionLabel">El verbo del botón que confirma; nunca «Aceptar».</param>
/// <param name="Destructive">Si el acto no se deshace: el botón usa la variante de peligro.</param>
public sealed record ConfirmationRequest(string Title, string Notice, string ActionLabel, bool Destructive = true);
