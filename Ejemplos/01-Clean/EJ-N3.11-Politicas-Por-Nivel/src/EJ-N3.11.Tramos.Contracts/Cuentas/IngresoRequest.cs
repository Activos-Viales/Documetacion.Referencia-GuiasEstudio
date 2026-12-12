namespace Tramos.Contracts.Cuentas;

/// <summary>
/// Lo que el panel manda para ingresar: el usuario y la clave que escribió la persona. Viaja una sola vez, en el
/// ingreso; después viaja la cookie.
/// </summary>
public record IngresoRequest(string Usuario, string Clave);
