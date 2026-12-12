// Escribe la capa de ejemplo como la entregaría la API: con un argumento, en ese archivo; sin argumento, en pantalla.
// Uso: dotnet run --project src/EJ-N9.6.Capa -- mapa-capa/fixture/capa.geojson
using Tramos.Capa;

var capa = CapaGeoJson.Serializar(CapaDeEjemplo.Tramos, CapaDeEjemplo.Bacheos);
if (args.Length > 0)
{
    File.WriteAllText(args[0], capa);
    Console.WriteLine($"{CapaGeoJson.TipoDeMedio}: {CapaDeEjemplo.Tramos.Count} tramos y {CapaDeEjemplo.Bacheos.Count} bacheos en {args[0]}");
}
else
{
    Console.Write(capa);
}
