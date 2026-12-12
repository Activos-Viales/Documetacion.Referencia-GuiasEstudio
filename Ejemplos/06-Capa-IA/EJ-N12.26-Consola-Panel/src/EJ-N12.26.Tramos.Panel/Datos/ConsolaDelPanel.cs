using Consola;
using static Consola.CatalogoDeDestinos;
using static Consola.PantallasDelPanel;

namespace Tramos.Panel.Datos;

/// <summary>
/// Lo que el panel le dice a la consola: las pantallas que reconoce (el chip y las sugerencias) y el catálogo de
/// destinos. Los ids de destino son los del mapa conversacional (EJ-N12.21). Las rutas son relativas, como las del
/// menú. D-06 es el alta con los campos puestos: el mapa lo dejaba pendiente; este ejemplo lo construye.
/// </summary>
public static class ConsolaDelPanel
{
    private static readonly string[] Todos = ["consulta", "carga"];
    private static readonly string[] Carga = ["carga"];

    public static readonly CatalogoDeDestinos Catalogo = new(
    [
        new("D-02", "Ver los tramos de {codigo}", "tramos?q={codigo}", ["codigo"], Todos),
        new("D-03", "Ver la ficha del tramo", "tramos/{id}", ["id"], Todos),
        new("D-04", "Ver los bacheos", "bacheos", [], Todos),
        new("D-05", "Ir a Tramos para cargar", "tramos", [], Carga),
        new("D-06", "Revisar y registrar",
            "tramos?alta=1&codigo={codigo}&superficie={superficie}&desde={desde}&hasta={hasta}",
            ["codigo", "superficie", "desde", "hasta"], Carga, EsAccion: true),
    ]);

    private static readonly Sugerencia TramosDeLaRuta = new("¿Qué tramos tiene la RN9999?");
    private static readonly Sugerencia Progresiva = new("¿Qué es una progresiva?");
    private static readonly Sugerencia AltaDeTramo = new("Cargá el tramo RN99990040, no pavimentado, del km 20 al 32", Carga);

    public static readonly PantallasDelPanel Pantallas = new(
    [
        new("", "Inicio", [TramosDeLaRuta, Progresiva, AltaDeTramo]),
        new("tramos", "Tramos", [TramosDeLaRuta, Progresiva, AltaDeTramo]),
        new("bacheos", "Bacheos", [new("¿Cómo está el bache?"), new("¿Qué es un bacheo?")]),
        new("rutas", "Rutas", [TramosDeLaRuta]),
        new("zonas", "Zonas", [TramosDeLaRuta]),
    ]);
}
