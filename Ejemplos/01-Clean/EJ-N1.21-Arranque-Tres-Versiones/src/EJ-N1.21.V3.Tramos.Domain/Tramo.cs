namespace Tramos.Domain;

// El tramo, tal como lo guarda el alta. Los datos son los de la historia HC-2 del caso (ILUSTRATIVO).
public record Tramo(string Codigo, string Superficie, decimal Desde, decimal Hasta);
