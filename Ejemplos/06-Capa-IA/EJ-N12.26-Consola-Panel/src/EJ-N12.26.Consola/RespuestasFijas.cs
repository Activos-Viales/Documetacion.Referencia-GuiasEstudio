using System.Globalization;
using System.Text;

namespace Consola;

/// <summary>
/// Las respuestas sin modelo: un guion de entradas, cada una con las frases que la disparan y lo que contesta.
/// La pregunta se compara sin tildes, sin signos y en minúsculas. Si nada coincide, la respuesta es «no sé»,
/// con sugerencias. Los datos son los del conjunto de ejemplo del panel (RN9999, RN99990020 y RN99990030):
/// ILUSTRATIVOS. En la aplicación, cada dato sale de una herramienta de lectura (U-N12.5), no de este guion.
/// </summary>
public sealed class RespuestasFijas(IReadOnlyList<RespuestasFijas.Entrada> guion, TimeProvider? reloj = null) : IRespondedor
{
    /// <summary>Una entrada: las frases que la disparan, una demora (para ver «Buscando…») y lo que contesta.</summary>
    public sealed record Entrada(string[] Frases, Func<Consulta, Resultado> Responder, TimeSpan Demora = default);

    private readonly TimeProvider reloj = reloj ?? TimeProvider.System;

    public async Task<Resultado> ResponderAsync(Consulta consulta, CancellationToken ct)
    {
        var texto = Normalizar(consulta.Texto);
        var entrada = guion.FirstOrDefault(e => e.Frases.Any(f => texto.Contains(Normalizar(f))));
        if (entrada is null)
            return NoSe;
        if (entrada.Demora > TimeSpan.Zero)
            await Task.Delay(entrada.Demora, reloj, ct);
        return entrada.Responder(consulta);
    }

    /// <summary>El «no sé» del anillo de afuera: dice que no sabe y ofrece lo que sí sabe.</summary>
    public static readonly Respuesta NoSe = new(
        "Todavía no sé responder eso. Puedo contarte qué tramos tiene una ruta, explicarte un término o armarte el alta de un tramo.",
        "No sé responder esa pregunta.", []);

    public static string Normalizar(string texto)
    {
        var sinTildes = new StringBuilder();
        foreach (var c in texto.Normalize(NormalizationForm.FormD))
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sinTildes.Append(char.IsLetterOrDigit(c) || c == ',' ? char.ToLowerInvariant(c) : ' ');
        return string.Join(' ', sinTildes.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }

    /// <summary>El guion de la demostración (ILUSTRATIVO), una entrada por estado que se quiere ver.</summary>
    public static IReadOnlyList<Entrada> GuionDeDemostracion(TimeSpan demoraLarga) =>
    [
        new(["que tramos tiene la rn9999", "tramos de la rn9999"], _ => new Respuesta(
            "La ruta RN9999 tiene 2 tramos: RN99990020, pavimentado, del km 0 al 12,5; y RN99990030, no pavimentado, del km 12,5 al 20.",
            "RN9999 tiene 2 tramos.",
            [new("D-02", new Dictionary<string, string> { ["codigo"] = "RN9999" })])),

        new(["que es una progresiva"], _ => new Respuesta(
            "Progresiva: el kilómetro de la ruta donde empieza o termina un tramo, o donde está un bacheo.",
            "Qué es una progresiva.", [new("D-02", new Dictionary<string, string> { ["codigo"] = "RN9999" })],
            Redactable: true)),

        new(["que es un bacheo", "que significa bacheo"], _ => new Respuesta(
            "Bacheo: un daño del pavimento registrado sobre un tramo, en un kilómetro y con su área. No es la obra de repararlo.",
            "Qué es un bacheo.", [], Redactable: true)),

        // El alta: la consola no la hace. Arma el destino D-06 con los datos que la frase trae, y la persona
        // revisa y confirma en el formulario del panel. Al rol de consulta se le dice por qué no y qué puede hacer.
        new(["carga el tramo rn99990040", "cargar el tramo rn99990040"], c => c.Rol == "carga"
            ? new Respuesta(
                "Armé el alta del tramo RN99990040: no pavimentado, del km 20 al 32. Revisala y confirmala en el formulario: la consola no guarda nada.",
                "Alta de RN99990040 lista para revisar.",
                [new("D-06", new Dictionary<string, string>
                {
                    ["codigo"] = "RN99990040", ["superficie"] = "NoPavimentada", ["desde"] = "20", ["hasta"] = "32",
                })])
            : new SinPermiso(
                "Tu cuenta es de consulta: podés ver tramos y bacheos, pero no cargarlos. Si necesitás cargar, pedí el permiso a quien administra las cuentas.")),

        new(["bache del km 3,2 del rn99990020"], _ => new Respuesta(
            "El bache del km 3,2 del tramo RN99990020 está pendiente de reparar.", "Bache del km 3,2: pendiente.",
            [new("D-04")])),
        new(["bache del km 8 del rn99990020"], _ => new Respuesta(
            "El bache del km 8 del tramo RN99990020 ya está reparado.", "Bache del km 8: reparado.", [new("D-04")])),

        // La pregunta general va después de las dos precisas: gana la primera entrada que coincide.
        new(["como esta el bache"], _ => new Aclaracion("¿De qué bache hablás?",
        [
            new("RN99990020, km 3,2", "como esta el bache del km 3,2 del RN99990020"),
            new("RN99990020, km 8", "como esta el bache del km 8 del RN99990020"),
        ])),
        // Una consulta que tarda más que la espera máxima: se ve «Buscando…», «Sigue buscando…» y después el error.
        new(["cuantos bacheos hay en toda la provincia"], _ => NoSe, demoraLarga),

        new(["retoma la conversacion de ayer"], _ => new NoDisponible()),
    ];
}
