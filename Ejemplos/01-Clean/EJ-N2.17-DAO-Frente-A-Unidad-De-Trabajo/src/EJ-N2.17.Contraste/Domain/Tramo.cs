namespace Contraste.Domain;

/// <summary>
/// El tramo, reducido a lo que el contraste necesita. El completo, con sus reglas, es el de la cadena
/// (EJ-N1.12 en adelante). Lo que importa aquí es su estado: un tramo sin código está «incompleto»
/// (diccionario de datos v1, fila «Código»): sólo puede llegar desde QGIS, y alguien lo completa después.
/// </summary>
public class Tramo
{
    public Guid Id { get; private set; }

    /// <summary>Diez caracteres: el código de la ruta (6) y cuatro dígitos de orden. Falta si está incompleto.</summary>
    public string? Codigo { get; private set; }

    /// <summary>Los 6 primeros caracteres del código. La base lo guarda con su clave foránea a la ruta.</summary>
    public string? RutaCodigo { get; private set; }

    public Superficie Superficie { get; private set; }
    public decimal ProgresivaOrigenKm { get; private set; }
    public decimal ProgresivaDestinoKm { get; private set; }

    public bool EstaIncompleto => Codigo is null;

    private Tramo() { }

    /// <summary>
    /// Arma un tramo con los datos de una fila que ya está en la base. Lo usa el DAO, que materializa a mano lo que
    /// lee; EF Core no lo necesita, porque materializa solo.
    /// </summary>
    public static Tramo DesdeLaBase(Guid id, string? codigo, string? rutaCodigo, Superficie superficie,
        decimal progresivaOrigenKm, decimal progresivaDestinoKm) => new()
    {
        Id = id,
        Codigo = codigo,
        RutaCodigo = rutaCodigo,
        Superficie = superficie,
        ProgresivaOrigenKm = progresivaOrigenKm,
        ProgresivaDestinoKm = progresivaDestinoKm,
    };

    /// <summary>
    /// Completa un tramo incompleto: le pone su código y, con él, su ruta. Es el cambio de estado del tramo
    /// (de incompleto a completo). Que el código no esté repetido lo pregunta el caso de uso; aquí no se
    /// pregunta, a propósito: el fallo provocado del ejemplo es el índice único de la base.
    /// </summary>
    public void Completar(string codigo)
    {
        if (!EstaIncompleto)
            throw new DomainException("El tramo ya tiene código.");
        codigo = codigo.Trim().ToUpperInvariant();
        if (codigo.Length != 10 || !(codigo.StartsWith("RN") || codigo.StartsWith("RH") || codigo.StartsWith("RI"))
            || !codigo[2..].All(char.IsAsciiDigit))
            throw new DomainException("El código del tramo tiene 10 caracteres: RN, RH o RI y ocho dígitos.");
        Codigo = codigo;
        RutaCodigo = codigo[..6];
    }
}

public enum Superficie
{
    Pavimentada = 1,
    NoPavimentada = 2,
}
