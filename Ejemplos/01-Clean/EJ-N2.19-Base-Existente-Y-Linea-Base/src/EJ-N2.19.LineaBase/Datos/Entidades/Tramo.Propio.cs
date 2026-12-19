namespace LineaBase.Datos;

// La parte propia de la clase parcial: el scaffold escribe Tramo.cs y no toca este archivo.
public partial class Tramo
{
    public string Etiqueta => $"{Codigo}  {RutaCodigo}  km {KmInicio} a {KmFin}  {Superficie}";
}
