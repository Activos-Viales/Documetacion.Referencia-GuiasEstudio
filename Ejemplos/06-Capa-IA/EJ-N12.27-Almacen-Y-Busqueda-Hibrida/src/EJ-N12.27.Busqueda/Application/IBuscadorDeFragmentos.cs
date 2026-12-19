namespace Inspeccion.Busqueda.Application;

/// <summary>
/// Un fragmento del manual: lo que se busca y lo que se cita. <see cref="Id"/> es el código de la ficha
/// (FL-3), con «#2» si la sección pasó el tope y se partió. <see cref="Nivel"/> es quién lo puede leer:
/// 1, cualquier inspector; 2, sólo quien supervisa.
/// </summary>
public sealed record Fragmento(string Id, string Titulo, string Texto, int Nivel)
{
    /// <summary>Lo que se indexa, por términos y por vector: el título y el texto.</summary>
    public string Indexable => $"{Titulo}\n{Texto}";
}

/// <summary>Un fragmento en una lista ordenada, con el puntaje de esa lista. El puesto es la posición, desde 1.</summary>
public sealed record Puntuado(string Id, double Puntaje);

/// <summary>
/// Lo que devuelve una búsqueda. <see cref="Fusion"/> es la respuesta: los k primeros de la fusión, sólo con
/// fragmentos que tienen evidencia; vacía si ninguna lista la tiene. Las dos listas de antes de fusionar quedan
/// a la vista para medir y para comprobar las garantías:
/// <see cref="PorTerminos"/>, los que comparten términos con la pregunta, y
/// <see cref="PorCoseno"/>, todos los que quien pregunta puede leer, ordenados por coseno (vacía si no hay vectores).
/// </summary>
public sealed record ResultadoDeBusqueda(
    IReadOnlyList<Puntuado> Fusion,
    IReadOnlyList<Puntuado> PorTerminos,
    IReadOnlyList<Puntuado> PorCoseno,
    bool SoloTerminos,
    string? Motivo = null)
{
    public bool EsVacio => Fusion.Count == 0;
}

/// <summary>
/// El puerto del núcleo. Quien lo implementa aplica el permiso (<paramref name="nivel"/>) antes de puntuar,
/// en las dos listas, exige evidencia antes de fusionar y, si el servicio de vectores no responde, sigue por términos.
/// </summary>
public interface IBuscadorDeFragmentos
{
    Task<ResultadoDeBusqueda> BuscarAsync(string pregunta, int nivel, int k, CancellationToken cancellationToken = default);
}
