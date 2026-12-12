using System.Net;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Contracts.Cuentas;
using Tramos.Infrastructure.Persistence;
using Tramos.WebAPI.Cuentas;

namespace Tramos.WebAPI.Tests.Api;

/// <summary>
/// El autor sin suplantación (historia HC-8 del caso): el alta guarda como autor el nombre de cuenta de la persona de
/// la sesión, con la fecha del servidor, aunque el cuerpo del pedido traiga otro autor. La fila se lee aparte de la
/// API, con SQL: la API no publica el autor (TramoResponse no lo tiene).
/// </summary>
[Category("Base")]
[NonParallelizable]
public class AutorSinSuplantacionTests : ApiConBase
{
    /// <summary>Un alta válida que, además, trae un autor en el cuerpo: tres nombres que no son los de quien llama.</summary>
    private static string AltaConAutorFalso(string codigo) =>
        $$"""{"codigo":"{{codigo}}","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5,"autor":"consulta","autorDelAlta":"admin","autorDeLaModificacion":"admin"}""";

    [Test]
    public async Task El_alta_guarda_el_autor_de_la_sesion_y_no_el_del_cuerpo()
    {
        var antes = DateTimeOffset.UtcNow;
        var (estado, _, _) = await PedirAsync(HttpMethod.Post, "/api/tramos", AltaConAutorFalso("RN99990040"));
        var despues = DateTimeOffset.UtcNow;
        Assert.That(estado, Is.EqualTo(HttpStatusCode.Created));

        var fila = await TrazabilidadDeAsync("RN99990040");
        Assert.That(fila.AutorDelAlta, Is.EqualTo(Operador), "el autor del alta es la cuenta de la sesión");
        Assert.That(fila.AutorDeLaModificacion, Is.EqualTo(Operador));
        Assert.That(fila.AutorDelAlta, Is.Not.AnyOf("consulta", "admin"), "ningún autor del cuerpo cuenta");

        // La fecha la puso la base al escribir, no la mandó nadie: cae entre el antes y el después del pedido (con un
        // margen de un segundo para los relojes) y, recién dada de alta, el alta y la modificación son la misma.
        Assert.That(fila.FechaDeAlta, Is.InRange(antes.AddSeconds(-1), despues.AddSeconds(1)));
        Assert.That(fila.FechaDeModificacion, Is.EqualTo(fila.FechaDeAlta));
    }

    [Test]
    public async Task Cada_cuenta_de_carga_firma_con_su_nombre()
    {
        const string otraCuenta = "otra.carga";
        var clave = $"Prueba-1{Guid.NewGuid():N}";
        await using (var ambito = Servicios.CreateAsyncScope())
        {
            var cuentas = ambito.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            await RolesDeLosNiveles.CrearCuentaAsync(cuentas, otraCuenta, clave, Niveles.Carga);
        }
        var otra = await ClienteDe(otraCuenta, clave);

        // Las dos cuentas mandan el mismo cuerpo, con el mismo autor falso; sólo cambia la cookie.
        var (primera, _, _) = await PedirAsync(HttpMethod.Post, "/api/tramos", AltaConAutorFalso("RN99990040"));
        var (segunda, _, _) = await PedirAsync(otra, HttpMethod.Post, "/api/tramos", AltaConAutorFalso("RN99990050"));
        Assert.That(primera, Is.EqualTo(HttpStatusCode.Created));
        Assert.That(segunda, Is.EqualTo(HttpStatusCode.Created));

        Assert.That((await TrazabilidadDeAsync("RN99990040")).AutorDelAlta, Is.EqualTo(Operador));
        Assert.That((await TrazabilidadDeAsync("RN99990050")).AutorDelAlta, Is.EqualTo(otraCuenta));
        Assert.That((await TrazabilidadDeAsync("RN99990020")).AutorDelAlta, Is.EqualTo(AutorDeLaSiembra));
    }

    private record Trazabilidad(
        string AutorDelAlta, string AutorDeLaModificacion, DateTimeOffset FechaDeAlta,
        DateTimeOffset FechaDeModificacion, string CuentaDeLaBase);

    /// <summary>
    /// Las columnas de la trazabilidad de un tramo, leídas con SQL, aparte de la API. También la cuenta con que la
    /// aplicación se conecta a la base (session_user): es otra identidad, la de la base, y no es el autor.
    /// </summary>
    private async Task<Trazabilidad> TrazabilidadDeAsync(string codigo)
    {
        await using var ambito = Servicios.CreateAsyncScope();
        var db = ambito.ServiceProvider.GetRequiredService<TramosDbContext>();
        var conexion = db.Database.GetDbConnection();
        await conexion.OpenAsync();
        await using var comando = conexion.CreateCommand();
        comando.CommandText = """
            SELECT "AutorDelAlta", "AutorDeLaModificacion", "FechaDeAlta", "FechaDeModificacion", session_user::text
            FROM "Tramos" WHERE "Codigo" = @codigo
            """;
        var parametro = comando.CreateParameter();
        parametro.ParameterName = "codigo";
        parametro.Value = codigo;
        comando.Parameters.Add(parametro);

        await using var lector = await comando.ExecuteReaderAsync();
        Assert.That(await lector.ReadAsync(), Is.True, $"el tramo {codigo} está en la base");
        var fila = new Trazabilidad(
            lector.GetString(0), lector.GetString(1),
            lector.GetFieldValue<DateTimeOffset>(2), lector.GetFieldValue<DateTimeOffset>(3), lector.GetString(4));
        TestContext.Out.WriteLine(
            $"# {codigo} en la base: AutorDelAlta = {fila.AutorDelAlta}, AutorDeLaModificacion = " +
            $"{fila.AutorDeLaModificacion}, FechaDeAlta = {fila.FechaDeAlta:O}, FechaDeModificacion = " +
            $"{fila.FechaDeModificacion:O}; la aplicación se conecta como {fila.CuentaDeLaBase}");
        return fila;
    }
}
