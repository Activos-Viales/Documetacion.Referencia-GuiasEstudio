using Tramos.Application.Bacheos;
using Tramos.Infrastructure.AI;

namespace Tramos.Tests;

/// <summary>El adaptador, con el cliente guionado: traduce el JSON del «modelo» a la propuesta.</summary>
public class ExtractorDeBacheoTests
{
    [Test]
    public async Task ElJsonDelModelo_SeVuelvePropuesta()
    {
        var extractor = new ExtractorDeBacheo(new ClienteGuionado());

        var p = await extractor.ExtraerAsync("Anotá un bacheo de 0,60 m² en el km 3,2 del tramo RN99990020.");

        Assert.That(p, Is.EqualTo(new PropuestaDeBacheo("RN99990020", 3.2m, 0.60m)));
    }

    [Test]
    public async Task LosNullDelModelo_LleganComoNull()
    {
        var guion = new Dictionary<string, string>
        {
            ["Hay un bache en el RN99990020."] = """{"codigoDeTramo":"RN99990020","progresivaKm":null,"areaM2":null}""",
        };

        var p = await new ExtractorDeBacheo(new ClienteGuionado(guion)).ExtraerAsync("Hay un bache en el RN99990020.");

        Assert.That(p, Is.EqualTo(new PropuestaDeBacheo("RN99990020", null, null)));
    }

    [Test]
    public async Task UnaRespuestaQueNoEsJson_DaNull()
    {
        var p = await new ExtractorDeBacheo(new ClienteGuionado()).ExtraerAsync("hola");

        Assert.That(p, Is.Null);
    }
}
