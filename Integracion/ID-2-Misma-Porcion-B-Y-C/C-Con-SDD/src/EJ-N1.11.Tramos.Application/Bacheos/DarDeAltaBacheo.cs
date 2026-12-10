using Tramos.Domain;

namespace Tramos.Application;

/// <summary>
/// Caso de uso: dar de alta un bacheo sobre un tramo existente. Primero la forma (400); si está bien, todas las reglas
/// juntas (422); si se cumplen, se guarda (FR-007).
/// </summary>
public sealed class DarDeAltaBacheo(IRepositorioDeTramos tramos, IRepositorioDeBacheos bacheos)
{
    public async Task<ResultadoDeAltaDeBacheo> EjecutarAsync(PedidoDeAltaDeBacheo pedido, CancellationToken cancelacion = default)
    {
        var forma = ValidadorDeFormaDeBacheo.ValidarAlta(pedido);
        if (forma.Count > 0)
            return new ResultadoDeAltaDeBacheo.MalFormado(forma);

        var progresiva = pedido.Progresiva!.Value;
        var area = pedido.Area!.Value;

        // Un código sin el formato de un código de tramo no puede tener tramo: no se consulta (R-04).
        var tramo = CodigoDeTramo.TryCrear(pedido.CodigoTramo, out var codigo, out _)
            ? await tramos.ObtenerPorCodigoAsync(codigo, cancelacion)
            : null;

        if (tramo is null)
        {
            // Sin tramo no se puede evaluar la progresiva, pero el área sí: todos los motivos juntos (CA-2.8).
            var nombre = codigo?.Valor ?? pedido.CodigoTramo!.Trim().ToUpperInvariant();
            return new ResultadoDeAltaDeBacheo.ReglasIncumplidas([TramoInexistente(nombre), .. Bacheo.ValidarArea(area)]);
        }

        var creacion = Bacheo.Crear(tramo, progresiva, area);
        if (!creacion.Creado)
            return new ResultadoDeAltaDeBacheo.ReglasIncumplidas(creacion.Motivos);

        return new ResultadoDeAltaDeBacheo.Aceptado(await bacheos.AgregarAsync(creacion.Bacheo!, cancelacion));
    }

    private static MotivoDeRechazo TramoInexistente(string codigo) =>
        new(CamposDelBacheo.CodigoTramo, $"El tramo {codigo} no existe.");
}
