using Tramos.Domain;

namespace Tramos.Application;

public record AltaDeTramoRequest(string Codigo, string Superficie, decimal Desde, decimal Hasta);

public record ResultadoDelAlta(Tramo? Tramo, string? Error);

// Las mismas reglas que en las versiones 1 y 2; ahora pide interfaces, no clases concretas.
public class AltaDeTramo
{
    private readonly ITramoRepository _tramos;
    private readonly IConsultaDeRutas _rutas;

    public AltaDeTramo(ITramoRepository tramos, IConsultaDeRutas rutas)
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

public class ConsultaDeTramos
{
    private readonly ITramoRepository _tramos;

    public ConsultaDeTramos(ITramoRepository tramos) => _tramos = tramos;

    public IReadOnlyList<Tramo> Todos() => _tramos.Todos();
}
