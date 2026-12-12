namespace Tramos.Contracts;

/// <summary>
/// Lo que la API publica de un bacheo: su identificador, el código de su tramo, su progresiva, su área y su
/// estado como palabra del catálogo (Detectado o Reparado), no el número con que se guarda.
/// </summary>
public record BacheoResponse(
    Guid Id,
    string? Tramo,
    decimal ProgresivaKm,
    decimal AreaM2,
    string Estado);
