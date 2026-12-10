using Tramos.Contracts;
using Tramos.Domain;

namespace Tramos.WebAPI;

/// <summary>Mapeo a mano entre el Domain y los contratos (R-23): son cinco campos.</summary>
internal static class MapeoDeTramos
{
    public static TramoRespuesta ARespuesta(this Tramo tramo) =>
        new(tramo.Id, tramo.Codigo.Valor, tramo.Superficie.ToString(), tramo.ProgresivaInicial, tramo.ProgresivaFinal);
}
