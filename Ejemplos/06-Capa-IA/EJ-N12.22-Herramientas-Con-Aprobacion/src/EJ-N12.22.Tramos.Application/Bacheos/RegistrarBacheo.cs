using Tramos.Application.Abstractions;
using Tramos.Domain;

namespace Tramos.Application.Bacheos;

public abstract record ResultadoDelRegistro
{
    /// <summary>Pasa las reglas y se puede mostrar para aprobar. Todavía no se guardó nada.</summary>
    public sealed record Preparado(string CodigoDeTramo, decimal OrigenKm, decimal DestinoKm,
        decimal ProgresivaKm, decimal AreaM2, string AutorAlta) : ResultadoDelRegistro;

    /// <summary>Se guardó, con la fecha del reloj y el autor de la identidad.</summary>
    public sealed record Registrado(Guid Id, string CodigoDeTramo, decimal ProgresivaKm, decimal AreaM2,
        string Estado, DateTimeOffset FechaAlta, string AutorAlta) : ResultadoDelRegistro;

    public sealed record Rechazado(string Motivo) : ResultadoDelRegistro;
}

/// <summary>
/// Caso de uso de escritura: anotar un bacheo. Es la única puerta para escribir, con o sin modelo.
/// El autor sale de <see cref="IUsuarioActual"/> y la fecha del reloj: ninguno de los dos es un parámetro.
/// </summary>
public sealed class RegistrarBacheo(ITramoRepository tramos, IBacheoRepository bacheos, IUsuarioActual usuario, TimeProvider reloj)
{
    /// <summary>Valida sin guardar, para no pedirle a la persona que apruebe algo que no se puede guardar.</summary>
    public async Task<ResultadoDelRegistro> PrepararAsync(string codigoDeTramo, decimal progresivaKm, decimal areaM2,
        CancellationToken cancellationToken = default)
    {
        var (tramo, rechazo) = await ValidarAsync(codigoDeTramo, progresivaKm, areaM2, cancellationToken);
        if (rechazo is not null) return rechazo;
        return new ResultadoDelRegistro.Preparado(tramo!.Codigo, tramo.ProgresivaOrigenKm, tramo.ProgresivaDestinoKm,
            progresivaKm, areaM2, usuario.Nombre);
    }

    /// <summary>Vuelve a validar y guarda: entre el pedido y la aprobación los datos pudieron cambiar.</summary>
    public async Task<ResultadoDelRegistro> EjecutarAsync(string codigoDeTramo, decimal progresivaKm, decimal areaM2,
        CancellationToken cancellationToken = default)
    {
        var (tramo, rechazo) = await ValidarAsync(codigoDeTramo, progresivaKm, areaM2, cancellationToken);
        if (rechazo is not null) return rechazo;

        var bacheo = Bacheo.Crear(tramo!, progresivaKm, areaM2, usuario.Nombre, reloj.GetUtcNow());
        await bacheos.AgregarAsync(bacheo, cancellationToken);
        return new ResultadoDelRegistro.Registrado(bacheo.Id, bacheo.CodigoDeTramo, bacheo.ProgresivaKm, bacheo.AreaM2,
            bacheo.Estado.ToString(), bacheo.FechaAlta, bacheo.AutorAlta);
    }

    private async Task<(Tramo? Tramo, ResultadoDelRegistro.Rechazado? Rechazo)> ValidarAsync(
        string codigoDeTramo, decimal progresivaKm, decimal areaM2, CancellationToken cancellationToken)
    {
        if (usuario.Nivel != NivelDeAcceso.Carga)
            return (null, new ResultadoDelRegistro.Rechazado($"El usuario {usuario.Nombre} es de consulta: no puede registrar."));

        var tramo = await tramos.BuscarPorCodigoAsync(codigoDeTramo, cancellationToken);
        if (tramo is null)
            return (null, new ResultadoDelRegistro.Rechazado($"El tramo {codigoDeTramo} no existe."));

        try
        {
            // Las reglas del dominio, sin guardar: el bacheo de prueba se descarta.
            _ = Bacheo.Crear(tramo, progresivaKm, areaM2, usuario.Nombre, reloj.GetUtcNow());
            return (tramo, null);
        }
        catch (DomainException ex)
        {
            return (null, new ResultadoDelRegistro.Rechazado(ex.Message));
        }
    }
}
