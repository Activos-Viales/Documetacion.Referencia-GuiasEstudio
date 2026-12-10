using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tramos.Application;
using Tramos.Domain;
using Tramos.Infrastructure.Persistencia;

namespace Tramos.Infrastructure.Tests.Persistencia;

/// <summary>
/// El registro de escritura extendido a las modificaciones (constitución VII, 002 R-07): el alta deja la modificación
/// nula; modificar la llena sin tocar el alta. Contra PostGIS real.
/// </summary>
[Category("Integracion")]
public class RegistroDeModificacionTests
{
    private static readonly DateTimeOffset HoraDelAlta = new(2026, 12, 9, 13, 45, 30, TimeSpan.Zero);
    private static readonly DateTimeOffset HoraDeLaModificacion = new(2026, 12, 10, 8, 15, 0, TimeSpan.Zero);

    [SetUp]
    public async Task PrepararAsync()
    {
        await BaseDePruebas.VaciarAsync();
        await AgregarTramoAsync();
    }

    [Test]
    public async Task Al_agregar_un_bacheo_se_registra_el_alta_y_la_modificacion_queda_nula()
    {
        var ficha = await AgregarBacheoAsync("ana.carga", HoraDelAlta);

        var fila = await LeerFilaAsync(ficha.Bacheo.Id);
        Assert.Multiple(() =>
        {
            Assert.That(fila.FechaAlta, Is.EqualTo(HoraDelAlta));
            Assert.That(fila.AutorAlta, Is.EqualTo("ana.carga"));
            Assert.That(fila.FechaModificacion, Is.Null);
            Assert.That(fila.AutorModificacion, Is.Null);
            Assert.That(ficha.FechaAlta, Is.EqualTo(HoraDelAlta));
            Assert.That(ficha.AutorAlta, Is.EqualTo("ana.carga"));
            Assert.That(ficha.FechaModificacion, Is.Null);
            Assert.That(ficha.AutorModificacion, Is.Null);
        });
    }

    [Test]
    public async Task Al_modificar_se_registra_la_modificacion_sin_tocar_el_alta()
    {
        var id = (await AgregarBacheoAsync("ana.carga", HoraDelAlta)).Bacheo.Id;

        await using var contexto = BaseDePruebas.CrearContexto("beto.carga", new RelojFijo(HoraDeLaModificacion));
        var resultado = await new RepositorioDeBacheos(contexto).ModificarAsync(id, b => b.CorregirArea(4.10m));

        Assert.That(resultado, Is.TypeOf<ResultadoDeModificacion.Modificado>());
        var ficha = ((ResultadoDeModificacion.Modificado)resultado).Ficha;
        var fila = await LeerFilaAsync(id);
        Assert.Multiple(() =>
        {
            Assert.That(fila.Area, Is.EqualTo(4.10m));
            Assert.That(fila.FechaAlta, Is.EqualTo(HoraDelAlta));
            Assert.That(fila.AutorAlta, Is.EqualTo("ana.carga"));
            Assert.That(fila.FechaModificacion, Is.EqualTo(HoraDeLaModificacion));
            Assert.That(fila.AutorModificacion, Is.EqualTo("beto.carga"));
            Assert.That(ficha, Is.EqualTo(ficha with
            {
                FechaAlta = HoraDelAlta, AutorAlta = "ana.carga",
                FechaModificacion = HoraDeLaModificacion, AutorModificacion = "beto.carga",
            }));
            Assert.That(ficha.Bacheo.Area, Is.EqualTo(4.10m));
        });
    }

    [Test]
    public async Task Un_cambio_con_motivos_se_rechaza_y_la_fila_no_cambia()
    {
        var id = (await AgregarBacheoAsync("ana.carga", HoraDelAlta)).Bacheo.Id;
        var antes = await LeerFilaAsync(id);

        await using var contexto = BaseDePruebas.CrearContexto("beto.carga", new RelojFijo(HoraDeLaModificacion));
        var resultado = await new RepositorioDeBacheos(contexto).ModificarAsync(id, b => b.CorregirArea(0m));

        Assert.That(resultado, Is.TypeOf<ResultadoDeModificacion.Rechazado>());
        Assert.That(((ResultadoDeModificacion.Rechazado)resultado).Motivos.Select(m => m.Campo), Is.EqualTo(new[] { "area" }));
        Assert.That(await LeerFilaAsync(id), Is.EqualTo(antes));
    }

    [Test]
    public async Task Modificar_un_bacheo_inexistente_no_lo_encuentra()
    {
        await using var contexto = BaseDePruebas.CrearContexto();

        var resultado = await new RepositorioDeBacheos(contexto).ModificarAsync(Guid.NewGuid(), b => b.MarcarReparado());

        Assert.That(resultado, Is.TypeOf<ResultadoDeModificacion.NoEncontrado>());
    }

    [Test]
    public async Task Guardar_un_tramo_modificado_lanza_porque_no_tiene_registro_de_modificacion()
    {
        await using var contexto = BaseDePruebas.CrearContexto();
        var tramo = await contexto.Set<Tramo>().SingleAsync();
        contexto.Entry(tramo).Property(t => t.Superficie).CurrentValue = Superficie.NoPavimentada;

        Assert.ThrowsAsync<InvalidOperationException>(() => contexto.SaveChangesAsync());
    }

    internal static async Task AgregarTramoAsync()
    {
        await BaseDePruebas.AgregarRutasAsync("RN9999");
        await using var contexto = BaseDePruebas.CrearContexto();
        contexto.Add(Tramo.Crear("RN99990020", Superficie.Pavimentada, 0m, 12.5m).Tramo!);
        await contexto.SaveChangesAsync();
    }

    internal static async Task<FichaDeBacheo> AgregarBacheoAsync(string autor = "prueba.autor", DateTimeOffset? hora = null)
    {
        await using var contexto = BaseDePruebas.CrearContexto(autor, hora is null ? null : new RelojFijo(hora.Value));
        var tramo = await contexto.Set<Tramo>().AsNoTracking().SingleAsync();
        return await new RepositorioDeBacheos(contexto).AgregarAsync(Bacheo.Crear(tramo, 4.25m, 3.75m).Bacheo!);
    }

    internal static async Task<FilaDeBacheo> LeerFilaAsync(Guid id)
    {
        await using var conexion = new NpgsqlConnection(BaseDePruebas.Cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand(
            "SELECT area, estado, fecha_alta, autor_alta, fecha_modificacion, autor_modificacion FROM bacheos WHERE id = @id",
            conexion);
        comando.Parameters.AddWithValue("id", id);
        await using var lector = await comando.ExecuteReaderAsync();
        Assert.That(await lector.ReadAsync(), Is.True, $"No hay un bacheo {id} en la base.");
        return new FilaDeBacheo(
            lector.GetDecimal(0), lector.GetString(1),
            lector.GetFieldValue<DateTimeOffset>(2), lector.GetString(3),
            lector.IsDBNull(4) ? null : lector.GetFieldValue<DateTimeOffset>(4),
            lector.IsDBNull(5) ? null : lector.GetString(5));
    }
}

public sealed record FilaDeBacheo(
    decimal Area, string Estado, DateTimeOffset FechaAlta, string AutorAlta,
    DateTimeOffset? FechaModificacion, string? AutorModificacion);
