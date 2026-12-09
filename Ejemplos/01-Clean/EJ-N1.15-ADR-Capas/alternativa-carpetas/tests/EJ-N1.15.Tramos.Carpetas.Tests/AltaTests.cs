using Tramos.Carpetas.Domain;
using Tramos.Carpetas.Infrastructure;

namespace Tramos.Carpetas.Tests;

// Que el ejemplo funciona: el repositorio guarda un tramo del caso.
public class AltaTests
{
    [Test]
    public void Guardar_un_tramo_lo_deja_en_el_repositorio()
    {
        var repositorio = new RepositorioDeTramosEnMemoria();

        repositorio.Guardar(new Tramo("RN99990020"));

        Assert.That(repositorio.Cantidad(), Is.EqualTo(1));
    }
}
