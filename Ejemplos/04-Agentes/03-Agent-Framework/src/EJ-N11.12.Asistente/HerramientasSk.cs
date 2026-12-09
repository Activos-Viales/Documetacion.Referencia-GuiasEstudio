// La forma de Semantic Kernel: los mismos métodos, marcados con [KernelFunction] y agrupados en un
// plugin. La [Description] es la misma de System.ComponentModel; lo que SK agrega es [KernelFunction]
// y el plugin (KernelPluginFactory).
using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace Inspeccion.Asistente;

public sealed class HerramientasSk(Inventario inventario)
{
    [KernelFunction("consultar_defectos")]
    [Description("Devuelve los bacheos sin reparar (defectos abiertos) de un tramo: progresiva en km, área en m² y estado. No devuelve los reparados ni quién los cargó. Un tramo que no existe vuelve como error.")]
    public string ConsultarDefectos(
        [Description("Código del tramo, tal como figura en el inventario.")] string tramo) =>
        inventario.ConsultarDefectos(tramo);

    [KernelFunction("registrar_bacheo")]
    [Description("Anota un bacheo nuevo, en estado Detectado. La fecha y el autor los pone el sistema.")]
    public string RegistrarBacheo(
        [Description("Código del tramo, tal como figura en el inventario.")] string tramo,
        [Description("Dónde está el bacheo, en km (número con punto decimal, por ejemplo 3.2).")] double progresiva_km,
        [Description("El área en m² (número con punto decimal, por ejemplo 0.6).")] double area_m2) =>
        inventario.RegistrarBacheo(tramo, progresiva_km, area_m2);

    public KernelPlugin Crear() => KernelPluginFactory.CreateFromObject(this, "Inspeccion");
}
