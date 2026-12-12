namespace Tramos.Domain.Tests;

[Category("Unitaria")]
public class BacheoTests
{
    private const string FueraDelTramo = "La progresiva debe estar dentro del tramo RN99990020: entre 0,000 y 12,500 km.";
    private const string PrecisionDeProgresiva = "La progresiva admite hasta tres decimales (precisión de un metro).";
    private const string AreaNoPositiva = "El área debe ser mayor que cero.";
    private const string AreaMaxima = "El área no puede superar 9999999,99 m².";
    private const string YaReparado = "El bacheo ya está reparado.";

    private static readonly Tramo TramoDePrueba =
        Tramo.Crear("RN99990020", Superficie.Pavimentada, 0m, 12.5m).Tramo
        ?? throw new InvalidOperationException("Los datos de la prueba deberían formar un tramo válido.");

    private static CreacionDeBacheo Crear(decimal progresiva, decimal area) => Bacheo.Crear(TramoDePrueba, progresiva, area);

    private static Bacheo NuevoBacheo(decimal progresiva = 4.250m, decimal area = 3.75m) =>
        Crear(progresiva, area).Bacheo
        ?? throw new InvalidOperationException("Los datos de la prueba deberían formar un bacheo válido.");

    [Test]
    public void CA_1_1_Bacheo_valido_se_crea_con_identificador_y_los_mismos_datos()
    {
        var creacion = Crear(4.250m, 3.75m);

        Assert.That(creacion.Creado, Is.True);
        Assert.That(creacion.Motivos, Is.Empty);
        var bacheo = creacion.Bacheo!;
        Assert.Multiple(() =>
        {
            Assert.That(bacheo.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(bacheo.Tramo.Valor, Is.EqualTo("RN99990020"));
            Assert.That(bacheo.Progresiva, Is.EqualTo(4.250m));
            Assert.That(bacheo.Area, Is.EqualTo(3.75m));
            Assert.That(bacheo.Estado, Is.EqualTo(EstadoDeBacheo.Detectado));
        });
    }

    [TestCase(0, 0.01)]
    [TestCase(4.25, 3.75)]
    [TestCase(12.5, 9999999.99)]
    public void CA_1_4_Todo_bacheo_creado_esta_Detectado(decimal progresiva, decimal area) =>
        Assert.That(NuevoBacheo(progresiva, area).Estado, Is.EqualTo(EstadoDeBacheo.Detectado));

    [TestCase(0)]
    [TestCase(12.5)]
    public void CA_1_5_Las_progresivas_de_los_extremos_del_tramo_se_aceptan(decimal progresiva)
    {
        var creacion = Crear(progresiva, 3.75m);

        Assert.That(creacion.Creado, Is.True);
        Assert.That(creacion.Motivos, Is.Empty);
    }

    [TestCase(12.501)]
    [TestCase(-0.001)]
    public void CA_2_3_Progresiva_fuera_del_tramo_se_rechaza_con_las_progresivas_del_tramo(decimal progresiva)
    {
        var creacion = Crear(progresiva, 3.75m);

        Assert.That(creacion.Creado, Is.False);
        Assert.That(creacion.Motivos, Is.EqualTo(new[] { new MotivoDeRechazo("progresiva", FueraDelTramo) }));
        Assert.That(creacion.Motivos[0].Mensaje, Does.Contain("0,000").And.Contain("12,500"));
    }

    [Test]
    public void CA_2_4_Progresiva_con_mas_de_tres_decimales_se_rechaza()
    {
        var creacion = Crear(4.2501m, 3.75m);

        Assert.That(creacion.Creado, Is.False);
        Assert.That(creacion.Motivos, Is.EqualTo(new[] { new MotivoDeRechazo("progresiva", PrecisionDeProgresiva) }));
    }

    [Test]
    public void CA_2_4_Progresiva_con_ceros_a_la_derecha_se_acepta() =>
        Assert.That(Crear(4.2500m, 3.75m).Creado, Is.True);

    [TestCase(0)]
    [TestCase(-1)]
    public void CA_2_5_Area_no_positiva_se_rechaza(decimal area)
    {
        var creacion = Crear(4.25m, area);

        Assert.That(creacion.Creado, Is.False);
        Assert.That(creacion.Motivos, Is.EqualTo(new[] { new MotivoDeRechazo("area", AreaNoPositiva) }));
    }

    [Test]
    public void CA_2_5_Area_minima_se_acepta() => Assert.That(Crear(4.25m, 0.01m).Creado, Is.True);

    [Test]
    public void CA_2_6_Crear_con_area_de_mas_de_dos_decimales_lanza() =>
        Assert.Throws<ArgumentException>(() => Crear(4.25m, 3.755m));

    [Test]
    public void CA_2_6_La_precision_del_area_se_mide_por_el_valor()
    {
        Assert.That(Bacheo.AreaTienePrecisionAdmitida(3.750m), Is.True);
        Assert.That(Bacheo.AreaTienePrecisionAdmitida(3.755m), Is.False);
    }

    [Test]
    public void CA_2_7_Area_mayor_que_el_maximo_se_rechaza()
    {
        var creacion = Crear(4.25m, 10000000.00m);

        Assert.That(creacion.Creado, Is.False);
        Assert.That(creacion.Motivos, Is.EqualTo(new[] { new MotivoDeRechazo("area", AreaMaxima) }));
    }

    [Test]
    public void CA_2_7_Area_maxima_se_acepta() => Assert.That(Crear(4.25m, 9999999.99m).Creado, Is.True);

    [Test]
    public void CA_2_8_Todos_los_motivos_se_informan_juntos()
    {
        var creacion = Crear(12.501m, -1m);

        Assert.That(creacion.Creado, Is.False);
        Assert.That(creacion.Motivos, Is.EquivalentTo(new[]
        {
            new MotivoDeRechazo("progresiva", FueraDelTramo),
            new MotivoDeRechazo("area", AreaNoPositiva),
        }));
    }

    [Test]
    public void CA_4_1_Corregir_el_area_cambia_solo_el_area()
    {
        var bacheo = NuevoBacheo();
        var (id, tramo, progresiva, estado) = (bacheo.Id, bacheo.Tramo, bacheo.Progresiva, bacheo.Estado);

        var motivos = bacheo.CorregirArea(4.10m);

        Assert.That(motivos, Is.Empty);
        Assert.Multiple(() =>
        {
            Assert.That(bacheo.Area, Is.EqualTo(4.10m));
            Assert.That(bacheo.Id, Is.EqualTo(id));
            Assert.That(bacheo.Tramo, Is.EqualTo(tramo));
            Assert.That(bacheo.Progresiva, Is.EqualTo(progresiva));
            Assert.That(bacheo.Estado, Is.EqualTo(estado));
        });
    }

    [TestCase(0, AreaNoPositiva)]
    [TestCase(-1, AreaNoPositiva)]
    [TestCase(10000000, AreaMaxima)]
    public void CA_4_3_Corregir_con_un_area_invalida_se_rechaza_y_no_cambia(decimal area, string mensaje)
    {
        var bacheo = NuevoBacheo();

        var motivos = bacheo.CorregirArea(area);

        Assert.That(motivos, Is.EqualTo(new[] { new MotivoDeRechazo("area", mensaje) }));
        Assert.That(bacheo.Area, Is.EqualTo(3.75m));
    }

    [Test]
    public void CA_4_3_Corregir_con_area_de_mas_de_dos_decimales_lanza()
    {
        var bacheo = NuevoBacheo();

        Assert.Throws<ArgumentException>(() => bacheo.CorregirArea(3.755m));
        Assert.That(bacheo.Area, Is.EqualTo(3.75m));
    }

    [Test]
    public void CA_4_5_Un_bacheo_reparado_admite_corregir_el_area_y_sigue_reparado()
    {
        var bacheo = NuevoBacheo();
        bacheo.MarcarReparado();

        var motivos = bacheo.CorregirArea(5m);

        Assert.That(motivos, Is.Empty);
        Assert.That(bacheo.Area, Is.EqualTo(5m));
        Assert.That(bacheo.Estado, Is.EqualTo(EstadoDeBacheo.Reparado));
    }

    [Test]
    public void CA_5_1_Marcar_reparado_un_bacheo_detectado_cambia_solo_el_estado()
    {
        var bacheo = NuevoBacheo();
        var (id, tramo, progresiva, area) = (bacheo.Id, bacheo.Tramo, bacheo.Progresiva, bacheo.Area);

        var motivos = bacheo.MarcarReparado();

        Assert.That(motivos, Is.Empty);
        Assert.Multiple(() =>
        {
            Assert.That(bacheo.Estado, Is.EqualTo(EstadoDeBacheo.Reparado));
            Assert.That(bacheo.Id, Is.EqualTo(id));
            Assert.That(bacheo.Tramo, Is.EqualTo(tramo));
            Assert.That(bacheo.Progresiva, Is.EqualTo(progresiva));
            Assert.That(bacheo.Area, Is.EqualTo(area));
        });
    }

    [Test]
    public void CA_5_3_Marcar_reparado_un_bacheo_ya_reparado_se_rechaza()
    {
        var bacheo = NuevoBacheo();
        bacheo.MarcarReparado();

        var motivos = bacheo.MarcarReparado();

        Assert.That(motivos, Is.EqualTo(new[] { new MotivoDeRechazo("estado", YaReparado) }));
        Assert.That(bacheo.Estado, Is.EqualTo(EstadoDeBacheo.Reparado));
    }
}
