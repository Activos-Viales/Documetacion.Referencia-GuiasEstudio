namespace Tramos.Panel.Servicios;

/// <summary>
/// El token de la persona que usa el panel, por circuito (R-12). El panel no lo interpreta ni decide permisos con él:
/// sólo lo manda a la API.
/// </summary>
public sealed class SesionDelPanel
{
    public string? Token { get; private set; }

    public bool Ingreso => !string.IsNullOrWhiteSpace(Token);

    public void Ingresar(string? token) => Token = string.IsNullOrWhiteSpace(token) ? null : token.Trim();

    public void Salir() => Token = null;
}
