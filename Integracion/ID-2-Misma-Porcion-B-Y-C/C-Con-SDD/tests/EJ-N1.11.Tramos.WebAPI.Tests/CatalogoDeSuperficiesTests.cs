using Tramos.Contracts;
using Tramos.Domain;

namespace Tramos.WebAPI.Tests;

/// <summary>
/// Contracts no puede ver el Domain, así que su lista de superficies es una copia para mostrar: esta prueba la ata al
/// catálogo del Domain (R-13).
/// </summary>
[Category("Unitaria")]
public class CatalogoDeSuperficiesTests
{
    [Test]
    public void El_catalogo_de_Contracts_es_el_del_Domain()
    {
        Assert.That(CatalogoDeSuperficies.Valores, Is.EqualTo(Enum.GetNames<Superficie>()));
    }
}
