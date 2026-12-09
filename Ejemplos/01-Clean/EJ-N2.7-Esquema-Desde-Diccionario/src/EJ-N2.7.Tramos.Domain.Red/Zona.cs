namespace Tramos.Domain;

/// <summary>
/// Una zona de la provincia, que agrupa rutas. Del diccionario ILUSTRATIVO del ejemplo
/// (el diccionario v1 del caso todavía no existe): Id numérico y Nombre único.
/// </summary>
public class Zona
{
    public const int LargoMaximoDelNombre = 60;

    public int Id { get; private set; }

    public string Nombre { get; private set; } = "";

    // Constructor privado: una zona se crea con Crear, que comprueba el nombre.
    private Zona() { }

    public static Zona Crear(int id, string? nombre)
    {
        if (id <= 0)
            throw new DomainException("El número de zona tiene que ser positivo.");
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainException("El nombre de la zona es obligatorio.");
        if (nombre.Trim().Length > LargoMaximoDelNombre)
            throw new DomainException($"El nombre de la zona no puede pasar de {LargoMaximoDelNombre} caracteres.");

        return new Zona { Id = id, Nombre = nombre.Trim() };
    }
}
