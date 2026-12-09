using Tramos.Domain;

namespace Tramos.Application.AltaDeTramo;

/// <summary>
/// El caso de uso del alta de un tramo desde la aplicación (escenario E1).
/// Las reglas que hacen que un tramo pueda existir están en Tramo.Crear; aquí van las del alta.
/// </summary>
public class AltaDeTramoHandler
{
    private readonly ITramoRepository _repository;

    public AltaDeTramoHandler(ITramoRepository repository) => _repository = repository;

    public async Task<Guid> Handle(AltaDeTramoCommand command, CancellationToken ct = default)
    {
        // Desde la aplicación el código es obligatorio: un tramo incompleto sólo llega desde QGIS.
        var codigo = CodigoDeTramo.Crear(command.Codigo);

        // Regla del alta: dos tramos no comparten código. Se le pregunta al puerto, no a la base.
        if (await _repository.ExistsByCodigoAsync(codigo, ct))
            throw new DomainException($"Ya existe un tramo con el código {codigo}.");

        var tramo = Tramo.Crear(codigo, command.Superficie, command.ProgresivaOrigenKm, command.ProgresivaDestinoKm);
        await _repository.AddAsync(tramo, ct);
        return tramo.Id;
    }
}
