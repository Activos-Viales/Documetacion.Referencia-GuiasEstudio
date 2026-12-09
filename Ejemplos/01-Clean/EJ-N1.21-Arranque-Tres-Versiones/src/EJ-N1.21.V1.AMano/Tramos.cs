// Las piezas del alta de un tramo. Este archivo es el mismo en las versiones 1 y 2:
// lo único que cambia entre ellas es Program.cs, es decir, quién crea estos objetos.
// Los datos y las reglas son los de la historia HC-2 del caso de estudio, simplificados (ILUSTRATIVO).

public record Tramo(string Codigo, string Superficie, decimal Desde, decimal Hasta);

public record AltaDeTramoRequest(string Codigo, string Superficie, decimal Desde, decimal Hasta);

public record ResultadoDelAlta(Tramo? Tramo, string? Error);

// Guarda los tramos mientras la aplicación está levantada (no hay base todavía).
public class TramosEnMemoria
{
    private readonly List<Tramo> _tramos = new();

    public bool Existe(string codigo) => _tramos.Any(t => t.Codigo == codigo);
    public void Agregar(Tramo tramo) => _tramos.Add(tramo);
    public IReadOnlyList<Tramo> Todos() => _tramos.ToList();
}

// Las rutas que existen. Las recibe ya leídas de la configuración.
public class RutasConocidas
{
    private readonly HashSet<string> _rutas;

    public RutasConocidas(IEnumerable<string> rutas) => _rutas = rutas.ToHashSet();

    public bool Existe(string ruta) => _rutas.Contains(ruta);
}

// El caso de uso: las reglas del alta. Necesita las dos piezas de arriba y no sabe quién las crea.
public class AltaDeTramo
{
    private readonly TramosEnMemoria _tramos;
    private readonly RutasConocidas _rutas;

    public AltaDeTramo(TramosEnMemoria tramos, RutasConocidas rutas)
    {
        _tramos = tramos;
        _rutas = rutas;
    }

    public ResultadoDelAlta Ejecutar(AltaDeTramoRequest pedido)
    {
        var codigo = pedido.Codigo.Trim().ToUpperInvariant();
        var ruta = codigo.Length >= 6 ? codigo[..6] : codigo;

        if (!_rutas.Existe(ruta))
            return new ResultadoDelAlta(null, $"La ruta {ruta} no existe.");
        if (_tramos.Existe(codigo))
            return new ResultadoDelAlta(null, $"El código {codigo} ya existe.");
        if (pedido.Hasta <= pedido.Desde)
            return new ResultadoDelAlta(null, "La progresiva de destino tiene que ser mayor que la de origen.");

        var tramo = new Tramo(codigo, pedido.Superficie, pedido.Desde, pedido.Hasta);
        _tramos.Agregar(tramo);
        return new ResultadoDelAlta(tramo, null);
    }
}

// La consulta: devuelve los tramos registrados.
public class ConsultaDeTramos
{
    private readonly TramosEnMemoria _tramos;

    public ConsultaDeTramos(TramosEnMemoria tramos) => _tramos = tramos;

    public IReadOnlyList<Tramo> Todos() => _tramos.Todos();
}

// Traduce el resultado del alta a una respuesta HTTP: 201 si se registró, 422 si una regla la rechazó.
public static class Respuestas
{
    public static IResult DelAlta(ResultadoDelAlta resultado) =>
        resultado.Tramo is not null
            ? Results.Created($"/tramos/{resultado.Tramo.Codigo}", resultado.Tramo)
            : Results.UnprocessableEntity(new { error = resultado.Error });
}
