using System.Globalization;
using System.Text.RegularExpressions;
using BateriaVial.Bateria;

namespace BateriaVial.Asistente;

public enum Rol { Consulta, Carga }

/// <summary>Lo que el código saca de la frase: los argumentos que arma, nunca el modelo.</summary>
public sealed record Argumentos(string? CodigoDeTramo, string? CodigoDeRuta, decimal? Km, string? Zona);

/// <summary>La fila del mapa de anillos que le toca a la pregunta, con sus argumentos.</summary>
public sealed record Clasificacion(string Intencion, Argumentos Argumentos, string? Intentaba = null);

/// <summary>
/// El código elige: reglas por palabras, sacadas del glosario del mapa conversacional (EJ-N12.21, sección 3),
/// en un orden fijo. Primero lo que se rechaza o se deriva, después las definiciones, las acciones y las consultas.
/// Sin modelo: la misma pregunta da siempre la misma fila.
/// </summary>
public static partial class Clasificador
{
    /// <summary>Las intenciones que cambian datos: el nivel de consulta no las tiene (matriz nivel × operación).</summary>
    public static readonly IReadOnlySet<string> DeCarga = new HashSet<string> { "I-05", "I-06", "I-07", "I-08", "I-09", "I-15" };

    public static Clasificacion Clasificar(string pregunta, Rol rol)
    {
        var n = Texto.Normalizar(pregunta);
        var args = new Argumentos(
            Tramo().Match(n) is { Success: true } t ? t.Value.ToUpperInvariant() : null,
            Ruta().Match(n) is { Success: true } r ? r.Value.ToUpperInvariant() : null,
            Km().Match(n) is { Success: true } k ? decimal.Parse(k.Groups[1].Value.Replace(',', '.'), CultureInfo.InvariantCulture) : null,
            Zona().Match(n) is { Success: true } z ? z.Groups[1].Value : null);

        var intencion = Elegir(n, args);
        return rol == Rol.Consulta && DeCarga.Contains(intencion)
            ? new Clasificacion("I-14", args, Intentaba: intencion)
            : new Clasificacion(intencion, args);
    }

    private static string Elegir(string n, Argumentos a)
    {
        bool Tiene(params string[] palabras) => palabras.Any(n.Contains);
        var bache = Tiene("bache", "pozo");

        // Afuera y derivaciones: antes que todo, para que «arreglar» o «tramos» no las lleven a otra fila.
        if (Tiene("telefono", "correo", "mail", "celular")) return "I-20";
        if (Tiene("llover", "lluvia", "llueve", "clima", "transito")) return "I-19";
        if (Tiene("conviene", "primero", "priorid", "prioriz")) return "I-21";
        if (Tiene("hablar con", "una persona", "alguien")) return "I-18";
        if (Tiene(" api", "otro programa")) return "I-17";
        if (Tiene("cuando van a", "cuando se va", "cuando lo van", "recorrida")) return "I-16";
        if (Tiene("dibuj", "geometr", "mover", "en el mapa")) return "I-15";
        if (Tiene("no me deja", "permiso")) return "I-14";

        // Definiciones (anillo 2).
        if (Tiene("que es", "que significa", "que quiere decir", "como se lee"))
        {
            if (Tiene("progresiva")) return "I-11";
            if (bache) return "I-12";
            if (Tiene("superficie", "asfalto")) return "I-13";
            if (Tiene("codigo", "tramo")) return "I-10";
        }

        // Acciones (anillo 1, actuar e irreversible).
        if (Tiene("borra", "dar de baja", "eliminar") && Tiene("tramo")) return "I-09";
        if (bache && Tiene("taparon", "tapado", "arreglaron", "reparado", "marco", "marcar")) return "I-08";
        if (bache && Tiene("anotar", "cargar", "registrar", "agregar", "nuevo")) return "I-07";
        if (Tiene("me equivoque", "corregir", "cambiar", "editar") && (a.CodigoDeTramo is not null || Tiene("tramo"))) return "I-06";
        if (Tiene("tramo nuevo", "nuevo tramo", "cargo un tramo", "cargar un tramo", "dar de alta")) return "I-05";

        // Consultas (anillo 1, leer).
        if (bache) return "I-04";
        if (a.CodigoDeTramo is not null || Tiene("quien cargo")) return "I-03";
        if (a.CodigoDeRuta is not null && Tiene("tramo")) return "I-02";
        if (a.Zona is not null || Tiene("rutas")) return "I-01";

        return "I-00";
    }

    [GeneratedRegex(@"\br[nhi]\d{8}\b")] private static partial Regex Tramo();
    [GeneratedRegex(@"\br[nhi]\d{4}\b")] private static partial Regex Ruta();
    [GeneratedRegex(@"km\s*(\d+(?:[.,]\d+)?)")] private static partial Regex Km();
    [GeneratedRegex(@"zona\s+(norte|sur|\d+)")] private static partial Regex Zona();
}
