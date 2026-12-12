using System.Reflection;

namespace Registro.Tests;

/// <summary>Las reglas del registro de defectos y la tasa de éxito, sin pantalla ni base.</summary>
public class RegistroTests
{
    // Una matriz chica, escrita aquí: dos criterios, uno con su caso y otro sin caso.
    private static readonly Matriz MatrizChica = new(
        new HashSet<string> { "HC-5.2", "HC-5.4" },
        new Dictionary<string, IReadOnlySet<string>> { ["HC-5.2"] = new HashSet<string> { "TC-502" } });

    private static Defecto Cerrado(string traza = "HC-5.2", string verificacion = "TC-502") => new(
        "DEF-004", "2026-12-09", "revisión cruzada", "POST /api/bacheos", "alta en el km 13 del tramo de 0 a 12,5",
        "rechazo con el rango", "201", "crítico", traza, "cerrado", "practicante C", "se restituyó la regla", verificacion);

    [Test]
    public void El_registro_del_ejemplo_cumple_las_reglas()
    {
        var carpeta = typeof(RegistroTests).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .First(a => a.Key == "CarpetaDelEjemplo").Value!;
        var matriz = Archivos.Matriz(
            Path.Combine(carpeta, "../EJ-N5.9-Matriz-Y-Aceptacion/criterios.psv"),
            Path.Combine(carpeta, "../EJ-N5.9-Matriz-Y-Aceptacion/matriz.psv"));

        Assert.That(Reglas.Validar(Archivos.Defectos(Path.Combine(carpeta, "defectos.psv")), matriz), Is.Empty);
        Assert.That(Reglas.ValidarSesiones(Archivos.Sesiones(Path.Combine(carpeta, "sesiones.psv")), ["tramo", "bacheo"]), Is.Empty);
    }

    [Test]
    public void Un_defecto_cerrado_con_su_caso_cumple() =>
        Assert.That(Reglas.Validar([Cerrado()], MatrizChica), Is.Empty);

    [Test]
    public void Un_criterio_que_no_existe_se_rechaza() =>
        Assert.That(Reglas.Validar([Cerrado(traza: "HC-5.5")], MatrizChica),
            Has.Some.Contains("el criterio HC-5.5 no está en criterios.psv"));

    [Test]
    public void Cerrado_sin_lo_que_lo_verifica_se_rechaza() =>
        Assert.That(Reglas.Validar([Cerrado(verificacion: "")], MatrizChica),
            Has.Some.Contains("está cerrado sin lo que lo verifica"));

    [Test]
    public void Cerrado_con_un_caso_de_otro_criterio_se_rechaza() =>
        Assert.That(Reglas.Validar([Cerrado(traza: "HC-5.4")], MatrizChica),
            Has.Some.Contains("el caso TC-502 no instrumenta HC-5.4"));

    [TestCase("grave")]
    [TestCase("")]
    public void Una_severidad_fuera_de_la_escala_se_rechaza(string severidad) =>
        Assert.That(Reglas.Validar([Cerrado() with { Severidad = severidad }], MatrizChica),
            Has.Some.Contains("no es de la escala"));

    [Test]
    public void Sin_los_pasos_para_volver_a_verlo_se_rechaza() =>
        Assert.That(Reglas.Validar([Cerrado() with { Pasos = "" }], MatrizChica),
            Has.Some.Contains("falta los pasos para volver a verlo"));

    [Test]
    public void Un_id_repetido_se_rechaza() =>
        Assert.That(Reglas.Validar([Cerrado(), Cerrado()], MatrizChica), Has.Some.Contains("el id está 2 veces"));

    [TestCase("heurística 6", true)]
    [TestCase("heurística 11", false)]
    [TestCase("se ve feo", false)]
    public void La_traza_sin_criterio_tiene_que_ser_una_de_las_diez_heuristicas(string traza, bool vale) =>
        Assert.That(Reglas.Validar([Cerrado(traza: traza, verificacion: "sesión P2")], MatrizChica),
            vale ? Is.Empty : Has.Some.Contains("no es un criterio"));

    [Test]
    public void La_tarea_cuenta_solo_si_sus_dos_partes_fueron_sin_ayuda()
    {
        List<Sesion> sesiones =
        [
            new("P1", "tramo", "sin ayuda", "", ""), new("P1", "bacheo", "con ayuda", "", "le dijeron qué tramo"),
            new("P2", "tramo", "sin ayuda", "", ""), new("P2", "bacheo", "sin ayuda", "", ""),
        ];

        Assert.That(Reglas.TasaDeExito(sesiones), Is.EqualTo((1, 2)));
        Assert.That(Reglas.TasaDeExito(sesiones, "tramo"), Is.EqualTo((2, 2)));
        Assert.That(Reglas.TasaDeExito(sesiones, "bacheo"), Is.EqualTo((1, 2)));
    }

    [Test]
    public void Con_ayuda_sin_decir_que_se_dijo_se_rechaza() =>
        Assert.That(Reglas.ValidarSesiones([new("P1", "tramo", "sin ayuda", "", ""), new("P1", "bacheo", "con ayuda", "", "")], ["tramo", "bacheo"]),
            Has.Some.Contains("con ayuda, pero no dice qué se dijo"));
}
