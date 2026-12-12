using Tramos.Domain;

namespace Tramos.Application.AltaDeTramo;

/// <summary>
/// El caso de uso del alta de un tramo desde la aplicación (escenario E1).
/// Las reglas que hacen que un tramo pueda existir están en Tramo.Crear; aquí van las del alta.
/// </summary>
public class AltaDeTramoHandler
{
    private readonly ITramoRepository _repository;
    private readonly IConsultaDeRutas _rutas;
    private readonly IUnidadDeTrabajo _unidadDeTrabajo;

    public AltaDeTramoHandler(ITramoRepository repository, IConsultaDeRutas rutas, IUnidadDeTrabajo unidadDeTrabajo)
    {
        _repository = repository;
        _rutas = rutas;
        _unidadDeTrabajo = unidadDeTrabajo;
    }

    public async Task<Guid> Handle(AltaDeTramoCommand command, CancellationToken ct = default)
    {
        // Desde la aplicación el código es obligatorio: un tramo incompleto sólo llega desde QGIS.
        var codigo = CodigoDeTramo.Crear(command.Codigo);

        // Regla del alta: el tramo pertenece a una ruta que ya existe. Se le pregunta al puerto, no a la base.
        if (!await _rutas.ExisteAsync(codigo.Ruta, ct))
            throw new DomainException($"La ruta {codigo.Ruta} no existe.", nameof(Tramo.Codigo));

        // Regla del alta: dos tramos no comparten código. Se le pregunta al puerto, no a la base.
        if (await _repository.ExistsByCodigoAsync(codigo, ct))
            throw new DomainException($"Ya existe un tramo con el código {codigo}.", nameof(Tramo.Codigo));

        var tramo = Tramo.Crear(codigo, command.Superficie, command.ProgresivaOrigenKm, command.ProgresivaDestinoKm);
        await _repository.AddAsync(tramo, ct);

        // Todas las reglas pasaron: el caso de uso confirma el alta, una sola vez.
        await _unidadDeTrabajo.ConfirmarAsync(ct);
        return tramo.Id;
    }
}
