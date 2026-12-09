using Tramos.Domain;

namespace Tramos.Application.AltaDeBacheo;

/// <summary>
/// El caso de uso del alta de un bacheo (escenario E2). Las reglas del bacheo (dentro del tramo, área mayor
/// que cero, precisiones) están en Bacheo.Crear; aquí va la del alta: el tramo tiene que existir.
/// El panel y la API llegan los dos aquí: ninguno decide estas reglas por su cuenta.
/// </summary>
public class AltaDeBacheoHandler
{
    /// <summary>El dato que nombran los rechazos del tramo, como se llama en el pedido.</summary>
    public const string DatoTramo = "Tramo";

    private readonly ITramoRepository _tramos;
    private readonly IBacheoRepository _bacheos;
    private readonly IUnidadDeTrabajo _unidadDeTrabajo;

    public AltaDeBacheoHandler(ITramoRepository tramos, IBacheoRepository bacheos, IUnidadDeTrabajo unidadDeTrabajo)
    {
        _tramos = tramos;
        _bacheos = bacheos;
        _unidadDeTrabajo = unidadDeTrabajo;
    }

    public async Task<Guid> Handle(AltaDeBacheoCommand command, CancellationToken ct = default)
    {
        // El código del tramo con las reglas del diccionario (sin espacios, en mayúsculas, con su formato).
        // El rechazo del formato se reenvía con el dato del pedido, «Tramo», que es donde la persona lo escribió.
        CodigoDeTramo codigo;
        try
        {
            codigo = CodigoDeTramo.Crear(command.Tramo);
        }
        catch (DomainException ex)
        {
            throw new DomainException(ex.Message, DatoTramo);
        }

        // Regla del alta: el tramo tiene que existir. Se le pregunta al puerto, no a la base.
        var tramo = await _tramos.GetByCodigoAsync(codigo, ct)
            ?? throw new DomainException($"No existe el tramo {codigo}.", DatoTramo);

        var bacheo = Bacheo.Crear(tramo, command.ProgresivaKm, command.AreaM2);
        await _bacheos.AddAsync(bacheo, ct);

        // Todas las reglas pasaron: el caso de uso confirma el alta, una sola vez.
        await _unidadDeTrabajo.ConfirmarAsync(ct);
        return bacheo.Id;
    }
}
