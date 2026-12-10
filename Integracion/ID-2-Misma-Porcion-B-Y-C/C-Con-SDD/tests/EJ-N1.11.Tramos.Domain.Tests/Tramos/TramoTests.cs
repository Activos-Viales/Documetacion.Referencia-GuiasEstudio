namespace Tramos.Domain.Tests;

[Category("Unitaria")]
public class TramoTests
{
    private const string Negativa = "Las progresivas no pueden ser negativas.";
    private const string FinalNoMayor = "La progresiva final debe ser mayor que la inicial.";
    private const string Precision = "Las progresivas admiten hasta tres decimales (precisión de un metro).";
    private const string Maximo = "Las progresivas no pueden superar 999999,999 km.";
    private const string Formato =
        "El código debe tener 10 caracteres: RN, RH o RI, seguido de ocho dígitos (por ejemplo, RN99990040).";

    private static CreacionDeTramo Crear(decimal inicial, decimal final, string codigo = "RN99990040") =>
        Tramo.Crear(codigo, Superficie.Pavimentada, inicial, final);

    [Test]
    public void CA_2_4_Progresiva_inicial_negativa_se_rechaza()
    {
        var creacion = Crear(-0.001m, 5m);

        Assert.That(creacion.Creado, Is.False);
        Assert.That(creacion.Motivos, Is.EqualTo(new[] { new MotivoDeRechazo("progresivaInicial", Negativa) }));
    }

    [Test]
    public void CA_2_4_Progresiva_inicial_cero_se_acepta()
    {
        var creacion = Crear(0m, 5m);

        Assert.That(creacion.Creado, Is.True);
        Assert.That(creacion.Motivos, Is.Empty);
    }

    [TestCase(18.900, 18.900)]
    [TestCase(18.900, 12.350)]
    public void CA_2_5_Progresiva_final_igual_o_menor_que_la_inicial_se_rechaza(decimal inicial, decimal final)
    {
        var creacion = Crear(inicial, final);

        Assert.That(creacion.Creado, Is.False);
        Assert.That(creacion.Motivos, Is.EqualTo(new[] { new MotivoDeRechazo("progresivaFinal", FinalNoMayor) }));
    }

    [Test]
    public void CA_2_6_Progresiva_con_mas_de_tres_decimales_se_rechaza()
    {
        var creacion = Crear(12.3501m, 18.900m);

        Assert.That(creacion.Creado, Is.False);
        Assert.That(creacion.Motivos, Is.EqualTo(new[] { new MotivoDeRechazo("progresivaInicial", Precision) }));
    }

    [Test]
    public void CA_2_6_Ceros_a_la_derecha_no_cuentan_como_decimales()
    {
        var creacion = Crear(12.3500m, 18.9000000m);

        Assert.That(creacion.Creado, Is.True);
        Assert.That(creacion.Tramo!.ProgresivaInicial, Is.EqualTo(12.350m));
    }

    [Test]
    public void CA_2_7_Varias_reglas_incumplidas_se_informan_todas_juntas()
    {
        var creacion = Crear(-1m, -2.0001m, codigo: "RX12");

        Assert.That(creacion.Creado, Is.False);
        Assert.That(creacion.Motivos, Is.EquivalentTo(new[]
        {
            new MotivoDeRechazo("codigo", Formato),
            new MotivoDeRechazo("progresivaInicial", Negativa),
            new MotivoDeRechazo("progresivaFinal", Negativa),
            new MotivoDeRechazo("progresivaFinal", Precision),
            new MotivoDeRechazo("progresivaFinal", FinalNoMayor),
        }));
    }

    [Test]
    public void CA_2_13_Progresiva_mayor_que_el_maximo_se_rechaza()
    {
        var creacion = Crear(12.350m, 1000000.000m);

        Assert.That(creacion.Creado, Is.False);
        Assert.That(creacion.Motivos, Is.EqualTo(new[] { new MotivoDeRechazo("progresivaFinal", Maximo) }));
    }

    [Test]
    public void CA_2_13_Progresiva_igual_al_maximo_se_acepta()
    {
        var creacion = Crear(12.350m, 999999.999m);

        Assert.That(creacion.Creado, Is.True);
    }

    [Test]
    public void Un_tramo_valido_tiene_identificador_y_la_ruta_de_su_codigo()
    {
        var tramo = Crear(12.350m, 18.900m, codigo: "  rn99990040 ").Tramo!;

        Assert.That(tramo.Id, Is.Not.EqualTo(Guid.Empty));
        Assert.That(tramo.Codigo.Valor, Is.EqualTo("RN99990040"));
        Assert.That(tramo.Ruta.Valor, Is.EqualTo("RN9999"));
    }
}
