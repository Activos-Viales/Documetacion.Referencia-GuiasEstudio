namespace Tramos.Domain.Tests;

/// <summary>
/// Las reglas de la zona y de la ruta, con los ejemplos válidos e inválidos del diccionario de datos v1.
/// </summary>
public class ZonaYRutaTests
{
    [Test]
    public void Una_zona_del_conjunto_de_ejemplo_se_crea()
    {
        var zona = Zona.Crear(1, " Zona Norte ");

        Assert.That(zona.Id, Is.EqualTo(1));
        Assert.That(zona.Nombre, Is.EqualTo("Zona Norte"));
    }

    [Test]
    public void Una_zona_con_numero_cero_se_rechaza()
    {
        Assert.Throws<DomainException>(() => Zona.Crear(0, "Zona Norte"));
    }

    [TestCase("")]
    [TestCase(null)]
    public void Una_zona_sin_nombre_se_rechaza(string? nombre)
    {
        Assert.Throws<DomainException>(() => Zona.Crear(1, nombre));
    }

    [Test]
    public void Una_zona_con_un_nombre_de_61_caracteres_se_rechaza()
    {
        Assert.Throws<DomainException>(() => Zona.Crear(1, new string('a', 61)));
    }

    [Test]
    public void El_codigo_de_ruta_se_guarda_en_mayusculas_y_sin_espacios()
    {
        var ruta = Ruta.Crear(" rn9999 ", "Ruta de ejemplo", 1);

        Assert.That(ruta.Codigo, Is.EqualTo("RN9999"));
        Assert.That(ruta.ZonaId, Is.EqualTo(1));
    }

    [TestCase("RP9999")]   // prefijo fuera de la lista
    [TestCase("RN999")]    // cinco caracteres
    [TestCase("RN99A9")]   // una letra donde va un dígito
    [TestCase("")]
    public void Un_codigo_de_ruta_con_otro_formato_se_rechaza(string codigo)
    {
        Assert.Throws<DomainException>(() => Ruta.Crear(codigo, "Ruta de ejemplo", 1));
    }

    [Test]
    public void Una_ruta_con_un_nombre_de_101_caracteres_se_rechaza()
    {
        Assert.Throws<DomainException>(() => Ruta.Crear("RN9999", new string('a', 101), 1));
    }

    [Test]
    public void Una_ruta_sin_zona_se_rechaza()
    {
        Assert.Throws<DomainException>(() => Ruta.Crear("RN9999", "Ruta de ejemplo", 0));
    }

    [Test]
    public void El_nombre_de_una_ruta_se_corrige_y_el_codigo_no_cambia()
    {
        var ruta = Ruta.Crear("RN9998", "Ruta del puerto", 1);

        ruta.CambiarNombre(" Ruta del puerto nuevo ");

        Assert.That(ruta.Nombre, Is.EqualTo("Ruta del puerto nuevo"));
        Assert.That(ruta.Codigo, Is.EqualTo("RN9998"));
    }

    [TestCase("")]
    [TestCase(null)]
    public void Corregir_el_nombre_de_una_ruta_a_vacio_se_rechaza(string? nombre)
    {
        var ruta = Ruta.Crear("RN9998", "Ruta del puerto", 1);

        Assert.Throws<DomainException>(() => ruta.CambiarNombre(nombre));
        Assert.That(ruta.Nombre, Is.EqualTo("Ruta del puerto"));
    }
}
