// La forma de MAF: métodos comunes con [Description] (System.ComponentModel), que AIFunctionFactory
// convierte en herramientas (AIFunction de Microsoft.Extensions.AI, sobre la que MAF se construye).
using System.ComponentModel;
using Microsoft.Extensions.AI;

namespace Inspeccion.Asistente;

public sealed class HerramientasMaf(Inventario inventario)
{
    [Description("Devuelve los bacheos sin reparar (defectos abiertos) de un tramo: progresiva en km, área en m² y estado. No devuelve los reparados ni quién los cargó. Un tramo que no existe vuelve como error.")]
    public string ConsultarDefectos(
        [Description("Código del tramo, tal como figura en el inventario.")] string tramo) =>
        inventario.ConsultarDefectos(tramo);

    [Description("Anota un bacheo nuevo, en estado Detectado. La fecha y el autor los pone el sistema.")]
    public string RegistrarBacheo(
        [Description("Código del tramo, tal como figura en el inventario.")] string tramo,
        [Description("Dónde está el bacheo, en km (número con punto decimal, por ejemplo 3.2).")] double progresiva_km,
        [Description("El área en m² (número con punto decimal, por ejemplo 0.6).")] double area_m2) =>
        inventario.RegistrarBacheo(tramo, progresiva_km, area_m2);

    public IList<AITool> Crear() =>
    [
        AIFunctionFactory.Create(ConsultarDefectos, name: "consultar_defectos"),
        AIFunctionFactory.Create(RegistrarBacheo, name: "registrar_bacheo"),
    ];
}
