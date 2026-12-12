using Tramos.Domain;

namespace Tramos.Application;

/// <summary>
/// Caso de uso: dar de alta un tramo. Primero la forma (400); si está bien, todas las reglas juntas (422); si se
/// cumplen, se guarda (FR-008).
/// </summary>
public sealed class DarDeAltaTramo(IRepositorioDeTramos tramos, IRepositorioDeRutas rutas)
{
    public async Task<ResultadoDeAlta> EjecutarAsync(PedidoDeAlta pedido, CancellationToken cancelacion = default)
    {
        var forma = ValidadorDeFormaDelAlta.Validar(pedido);
        if (!forma.EsValida)
            return new ResultadoDeAlta.MalFormado(forma.Motivos);

        var bienFormado = forma.Pedido!;
        var creacion = Tramo.Crear(
            bienFormado.Codigo, bienFormado.Superficie, bienFormado.ProgresivaInicial, bienFormado.ProgresivaFinal);
        var motivos = creacion.Motivos.ToList();

        // Las reglas que dependen de lo guardado sólo se pueden evaluar con un código bien formado (CA-2.7).
        if (CodigoDeTramo.TryCrear(bienFormado.Codigo, out var codigo, out _))
        {
            if (!await rutas.ExisteAsync(codigo.Ruta, cancelacion))
                motivos.Add(RutaInexistente(codigo.Ruta));
            if (await tramos.ExisteCodigoAsync(codigo, cancelacion))
                motivos.Add(CodigoExistente(codigo));
        }

        if (motivos.Count > 0)
            return new ResultadoDeAlta.ReglasIncumplidas(motivos);

        var tramo = creacion.Tramo!;
        return await tramos.AgregarAsync(tramo, cancelacion) switch
        {
            ResultadoDeGuardado.Guardado => new ResultadoDeAlta.Aceptado(tramo),
            // Otra alta con el mismo código ganó entre la consulta y el guardado (FR-009, R-07).
            ResultadoDeGuardado.CodigoDuplicado => new ResultadoDeAlta.ReglasIncumplidas([CodigoExistente(tramo.Codigo)]),
            var otro => throw new InvalidOperationException($"Resultado de guardado desconocido: {otro}."),
        };
    }

    private static MotivoDeRechazo RutaInexistente(CodigoDeRuta ruta) =>
        new(Campos.Codigo, $"La ruta {ruta} no existe.");

    private static MotivoDeRechazo CodigoExistente(CodigoDeTramo codigo) =>
        new(Campos.Codigo, $"Ya existe un tramo con el código {codigo}.");
}
