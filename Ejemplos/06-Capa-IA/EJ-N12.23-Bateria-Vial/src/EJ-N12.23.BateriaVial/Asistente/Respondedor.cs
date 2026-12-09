using BateriaVial.Bateria;
using BateriaVial.Datos;
using static BateriaVial.Datos.Formato;

namespace BateriaVial.Asistente;

/// <summary>
/// La respuesta decidida por el código: la fila, lo que se usó (herramientas H-xx y destinos D-xx, el «registro técnico»)
/// y el texto de la plantilla. Las cifras y los enlaces salen de acá; el modelo, si lo hay, sólo los redacta.
/// </summary>
public sealed record RespuestaFija(string Intencion, IReadOnlyList<string> Destinos, string Texto);

/// <summary>
/// Las respuestas fijas del asistente vial, una por fila del mapa de anillos (EJ-N12.21, sección 2). Las herramientas
/// H-01 a H-04 se leen acá del conjunto de ejemplo en memoria: las de verdad las construye el capítulo de herramientas.
/// </summary>
public static class Respondedor
{
    public static RespuestaFija Responder(string pregunta, Clasificacion c)
    {
        var n = Texto.Normalizar(pregunta);
        var a = c.Argumentos;
        return c.Intencion switch
        {
            "I-01" => RutasDeZona(a),
            "I-02" => TramosDeRuta(a),
            "I-03" => DatosDelTramo(a, preguntaPorAutor: n.Contains("quien cargo"), preguntaPorAsfalto: n.Contains("asfalt")),
            "I-04" => BacheosDeTramo(a, aclararSuperficie: n.Contains("superficie")),
            "I-05" => new("I-05", ["D-05"],
                "Para cargar un tramo nuevo, entrá a Tramos (/tramos) y tocá «Nuevo tramo»: completás el código, la superficie y los kilómetros de origen y de destino, y confirmás. Yo no lo doy de alta desde la conversación."),
            "I-06" => CorregirTramo(a),
            "I-07" => new("I-07", ["D-04"],
                "El alta de bacheos todavía no está en el panel. Los bacheos ya cargados los ves en Bacheos: /bacheos."),
            "I-08" => new("I-08", ["D-04"],
                "Marcar un bacheo como reparado todavía no está en el panel. El bacheo lo ves en Bacheos: /bacheos."),
            "I-09" => BajaDeTramo(a),
            "I-10" => new("I-10", ["D-02"],
                "Un tramo es un pedazo de una ruta entre dos kilómetros. Su código tiene 10 caracteres: los 6 de la ruta y 4 de orden; en RN99990020, la ruta es RN9999. Los tramos están en Tramos: /tramos."),
            "I-11" => new("I-11", ["D-03"],
                "La progresiva es el kilómetro de la ruta donde empieza o termina un tramo, o donde está un bacheo. No es el mojón: el mojón es el cartel, y la progresiva, el número. La ves en la ficha de cada tramo, desde Tramos."),
            "I-12" => new("I-12", ["D-04"],
                "En el sistema, un bacheo es un daño del pavimento registrado sobre un tramo, en un kilómetro y con su área. No es la obra de reparar: el panel registra el daño. Están en Bacheos: /bacheos."),
            "I-13" => new("I-13", ["D-03"],
                "La superficie de un tramo dice si está pavimentado o no pavimentado. No es el tamaño de un bache: eso es su área. La ves en la ficha de cada tramo, desde Tramos."),
            "I-14" => SinPermiso(c),
            "I-15" => new("I-15", ["D-10"],
                "Corregir el dibujo, la ruta o el código de un tramo lo hace el técnico QGIS del organismo. Te paso con él" + (a.CodigoDeTramo is { } t ? $", con el código {t}." : ".")),
            "I-16" => new("I-16", ["D-11"],
                "Las fechas de reparación y de recorrida no las tengo: las decide la oficina de planeamiento. Te paso con ella" + (a.Km is { } km ? $", con el km {Km(km)}." : ".")),
            "I-17" => new("I-17", ["D-12"],
                "Para consultar los datos desde otro programa, mirá la documentación de la API del panel. El código del cliente no lo escribo yo."),
            "I-18" => new("I-18", ["D-09"],
                "Te paso con una persona. Le llega lo que estabas buscando, sin el texto que escribiste."),
            "I-19" => new("I-19", [],
                "No tengo el clima, el tránsito ni el estado real de los caminos. Sí puedo decirte qué tramos tiene una ruta, de qué km a qué km va un tramo o cuántos bacheos sin reparar tiene."),
            "I-20" => new("I-20", [],
                "No doy datos de personas: ni teléfonos ni correos de quien cargó un dato."),
            "I-21" => new("I-21", [],
                "No decido prioridades: el panel cuenta, no prioriza. Sí puedo decirte cuántos bacheos sin reparar tiene un tramo."),
            _ => new("I-00", [],
                "No estoy seguro de qué buscás. Puedo decirte qué tramos tiene una ruta, de qué km a qué km va un tramo o cuántos bacheos sin reparar tiene."),
        };
    }

    // H-01: rutas_de_zona(zona).
    private static RespuestaFija RutasDeZona(Argumentos a)
    {
        var zona = a.Zona switch
        {
            "norte" => ConjuntoDeEjemplo.Zonas.FirstOrDefault(z => z.Numero == 1),
            "sur" => ConjuntoDeEjemplo.Zonas.FirstOrDefault(z => z.Numero == 2),
            { } num when int.TryParse(num, out var x) => ConjuntoDeEjemplo.Zonas.FirstOrDefault(z => z.Numero == x),
            _ => null,
        };
        if (zona is null)
            return new("I-01", ["H-01"], "No hay una zona con ese nombre; las zonas son 1, «Zona Norte», y 2, «Zona Sur».");
        var rutas = ConjuntoDeEjemplo.Rutas.Where(r => r.Zona == zona.Numero).ToList();
        var lista = string.Join(" y ", rutas.Select(r => $"{r.Codigo}, «{r.Nombre}»"));
        return new("I-01", ["H-01", "D-01"],
            $"La {zona.Nombre} tiene {rutas.Count} rutas registradas: {lista}. Las ves en Rutas: /rutas.");
    }

    // H-02: tramos_de_ruta(ruta).
    private static RespuestaFija TramosDeRuta(Argumentos a)
    {
        var tramos = ConjuntoDeEjemplo.Tramos.Where(t => t.Ruta == a.CodigoDeRuta).ToList();
        if (tramos.Count == 0)
            return new("I-02", ["H-02"], $"La ruta {a.CodigoDeRuta} no tiene tramos registrados.");
        var lista = string.Join("; ", tramos.Select(t => $"{t.Codigo}, {Superficie(t.Superficie)}, del km {Km(t.Desde)} al km {Km(t.Hasta)}"));
        return new("I-02", ["H-02", "D-02"],
            $"La ruta {a.CodigoDeRuta} tiene {tramos.Count} tramos registrados: {lista}. La lista está en /tramos?q={a.CodigoDeRuta}.");
    }

    // H-03: tramo_por_codigo(codigo).
    private static RespuestaFija DatosDelTramo(Argumentos a, bool preguntaPorAutor, bool preguntaPorAsfalto)
    {
        var t = ConjuntoDeEjemplo.Tramos.FirstOrDefault(x => x.Codigo == a.CodigoDeTramo);
        if (t is null)
            return new("I-03", ["H-03"], $"No encontré un tramo con el código {a.CodigoDeTramo}.");
        var datos = $"es {Superficie(t.Superficie)} y va del km {Km(t.Desde)} al km {Km(t.Hasta)} ({Km(t.Longitud)} km de longitud). Su ficha: /tramos/{t.Id}.";
        var texto = preguntaPorAutor
            ? $"El panel todavía no muestra quién cargó el tramo. Lo que sí tengo del {t.Codigo}: {datos}"
            : preguntaPorAsfalto && t.Superficie != "Pavimentada"
                ? $"No: el tramo {t.Codigo} no tiene asfalto, {datos}"
                : $"El tramo {t.Codigo} {datos}";
        return new("I-03", ["H-03", "D-03"], texto);
    }

    // H-04: bacheos_de_tramo(codigo, estado).
    private static RespuestaFija BacheosDeTramo(Argumentos a, bool aclararSuperficie)
    {
        // Sin código de tramo, el código busca el tramo de la ruta que cubre el km; sin tramo, lo dice y no inventa un cero.
        Tramo? tramo = a.CodigoDeTramo is { } cod ? ConjuntoDeEjemplo.Tramos.FirstOrDefault(t => t.Codigo == cod) : null;
        if (tramo is null && a.CodigoDeRuta is { } ruta && a.Km is { } kmRuta)
        {
            tramo = ConjuntoDeEjemplo.Tramos.FirstOrDefault(t => t.Ruta == ruta && t.Cubre(kmRuta));
            if (tramo is null)
            {
                var deLaRuta = ConjuntoDeEjemplo.Tramos.Where(t => t.Ruta == ruta).ToList();
                var rango = deLaRuta.Count == 0 ? "no tiene tramos registrados"
                    : $"sus tramos van del km {Km(deLaRuta.Min(t => t.Desde))} al km {Km(deLaRuta.Max(t => t.Hasta))}";
                return new("I-04", ["H-04"], $"No hay un tramo registrado de la {ruta} que cubra el km {Km(kmRuta)}: {rango}.");
            }
        }

        if (aclararSuperficie && a.Km is { } kmBache)
        {
            var b = ConjuntoDeEjemplo.Bacheos.FirstOrDefault(x => x.Progresiva == kmBache && (tramo is null || x.CodigoDeTramo == tramo.Codigo));
            if (b is null)
                return new("I-04", ["H-04"], $"No hay un bacheo registrado en el km {Km(kmBache)}.");
            return new("I-04", ["H-04", "D-04"],
                $"Si preguntás cuánto mide el bache, eso es su área: el bacheo del km {Km(b.Progresiva)} del tramo {b.CodigoDeTramo} tiene {Area(b.Area)} m². La superficie es del tramo y dice si está pavimentado. Bacheos: /bacheos.");
        }

        if (tramo is null)
            return new("I-04", ["H-04"], "¿De qué tramo? Decime su código, como RN99990020.");

        var sinReparar = ConjuntoDeEjemplo.Bacheos.Where(b => b.CodigoDeTramo == tramo.Codigo && b.Estado == "Detectado").ToList();
        if (sinReparar.Count == 0)
            return new("I-04", ["H-04", "D-04"], $"El tramo {tramo.Codigo} no tiene bacheos registrados sin reparar. Bacheos: /bacheos.");
        var detalle = string.Join("; ", sinReparar.Select(b => $"en el km {Km(b.Progresiva)}, de {Area(b.Area)} m²"));
        var cuantos = sinReparar.Count == 1 ? "1 bacheo registrado" : $"{sinReparar.Count} bacheos registrados";
        return new("I-04", ["H-04", "D-04"],
            $"El tramo {tramo.Codigo} tiene {cuantos} sin reparar (Detectado): {detalle}. Cuento los bacheos registrados, no los daños del camino. Bacheos: /bacheos.");
    }

    private static RespuestaFija CorregirTramo(Argumentos a) => a.CodigoDeTramo is { } t
        ? new("I-06", ["H-03", "D-02"],
            $"Para corregir la superficie o los kilómetros del {t}, abrí la lista filtrada (/tramos?q={t}), tocá el ícono «editar» de la fila, corregí y guardá. El código y la ruta no se cambian desde ahí.")
        : new("I-06", ["H-03"], "¿Qué tramo querés corregir? Decime su código, como RN99990020.");

    private static RespuestaFija BajaDeTramo(Argumentos a) => a.CodigoDeTramo is { } t
        ? new("I-09", ["D-02"],
            $"No doy de baja tramos desde la conversación. Para darlo de baja, abrí la lista filtrada (/tramos?q={t}) y usá el menú «⋮» de la fila: la guarda te nombra el tramo antes de confirmar. Un tramo con bacheos no se da de baja.")
        : new("I-09", [], "¿Qué tramo? Decime su código, como RN99990020.");

    private static RespuestaFija SinPermiso(Clasificacion c) => new("I-14", ["D-09"],
        (c.Intentaba is null ? "" : "Eso no lo puede hacer tu usuario. ") +
        "Tu usuario es de nivel de consulta: ve todo y no cambia nada. Para cargar o corregir hace falta el nivel de carga. Te paso con quien administra las cuentas.");
}
