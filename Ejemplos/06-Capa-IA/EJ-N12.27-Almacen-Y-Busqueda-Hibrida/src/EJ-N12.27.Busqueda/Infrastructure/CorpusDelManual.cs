using System.Text.RegularExpressions;
using Inspeccion.Busqueda.Application;

namespace Inspeccion.Busqueda.Infrastructure;

/// <summary>
/// Parte el manual por título, con tope: un fragmento por sección «## CÓDIGO · Título» y, adentro, se juntan párrafos
/// hasta <see cref="Tope"/> caracteres; lo que no entra empieza otro fragmento (CÓDIGO#2). Un párrafo más largo que el
/// tope va entero. El tope de 500 es el del caso de la guía de la capa de IA de Lab-Documentos (§8.8). La primera línea de la sección dice el nivel («Nivel: 1» o «Nivel: 2»); sin ella, no se arranca.
/// </summary>
public static partial class CorpusDelManual
{
    public const int Tope = 500;
    public const string RutaRelativa = "corpus/manual-de-inspeccion.md";
    public const string RutaDelOro = "oro/oro.v1.json";

    public static IReadOnlyList<Fragmento> Partir(string markdown, int tope = Tope)
    {
        var fragmentos = new List<Fragmento>();
        foreach (var seccion in Regex.Split(markdown.Replace("\r\n", "\n"), @"^## ", RegexOptions.Multiline).Skip(1))
        {
            var lineas = seccion.Split('\n');
            var titulo = Titulo().Match(lineas[0].Trim());
            if (!titulo.Success) throw new InvalidDataException($"Título sin código: «{lineas[0].Trim()}».");
            var codigo = titulo.Groups["codigo"].Value;

            var parrafos = string.Join('\n', lineas.Skip(1)).Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
            var nivel = parrafos.Count > 0 ? NivelDeLaFicha().Match(parrafos[0]) : Match.Empty;
            if (!nivel.Success) throw new InvalidDataException($"{codigo}: falta la línea «Nivel: 1» o «Nivel: 2».");
            parrafos.RemoveAt(0);

            var partes = new List<string>();
            foreach (var parrafo in parrafos)
            {
                if (partes.Count > 0 && partes[^1].Length + 2 + parrafo.Length <= tope) partes[^1] += "\n\n" + parrafo;
                else partes.Add(parrafo);
            }
            for (var i = 0; i < partes.Count; i++)
            {
                fragmentos.Add(new Fragmento(i == 0 ? codigo : $"{codigo}#{i + 1}", titulo.Value, partes[i], int.Parse(nivel.Groups[1].Value)));
            }
        }
        return fragmentos;
    }

    /// <summary>Busca un archivo del ejemplo subiendo desde la carpeta actual y desde la del programa.</summary>
    public static string BuscarArchivo(string relativa)
    {
        foreach (var inicio in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            for (var dir = new DirectoryInfo(inicio); dir is not null; dir = dir.Parent)
            {
                var ruta = Path.Combine(dir.FullName, relativa);
                if (File.Exists(ruta)) return ruta;
            }
        }
        throw new FileNotFoundException($"No encontré {relativa} subiendo desde la carpeta actual ni desde la del programa.");
    }

    public static IReadOnlyList<Fragmento> Leer() => Partir(File.ReadAllText(BuscarArchivo(RutaRelativa)));

    [GeneratedRegex(@"^(?<codigo>[A-Z]{2}-\d+) · .+$")]
    private static partial Regex Titulo();

    [GeneratedRegex(@"^Nivel: ([12])$")]
    private static partial Regex NivelDeLaFicha();
}
