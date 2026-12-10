using Tramos.Application;
using Tramos.Contracts;

namespace Tramos.WebAPI;

/// <summary>Mapeo a mano entre la ficha del bacheo y el contrato (R-23): son nueve campos.</summary>
internal static class MapeoDeBacheos
{
    public static BacheoRespuesta ARespuesta(this FichaDeBacheo ficha) =>
        new(ficha.Bacheo.Id, ficha.Bacheo.Tramo.Valor, ficha.Bacheo.Progresiva, ficha.Bacheo.Area,
            ficha.Bacheo.Estado.ToString(), ficha.FechaAlta, ficha.AutorAlta, ficha.FechaModificacion, ficha.AutorModificacion);
}
