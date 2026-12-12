namespace Tramos.Domain;

/// <summary>Catálogo de estado del bacheo (diccionario del caso). El 0 quiere decir «nadie lo eligió».</summary>
public enum EstadoDeBacheo
{
    Detectado = 1,
    Reparado = 2,
}
