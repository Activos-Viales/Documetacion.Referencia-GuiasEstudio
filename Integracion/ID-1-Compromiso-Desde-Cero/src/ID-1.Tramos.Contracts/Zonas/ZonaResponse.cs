namespace Tramos.Contracts;

/// <summary>Propio de ID-1 (I5, HC-1): una zona, como la publica la API.</summary>
public sealed record ZonaResponse(int Numero, string Nombre);

/// <summary>Propio de ID-1 (I5, HC-1): una ruta, con el número de su zona, como la publica la API.</summary>
public sealed record RutaResponse(string Codigo, string Nombre, int Zona);
