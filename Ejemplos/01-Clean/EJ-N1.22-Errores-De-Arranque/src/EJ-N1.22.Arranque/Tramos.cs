using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

// El alta de EJ-N1.21 (versión 2), más quién la hizo. Datos de la historia HC-2 del caso (ILUSTRATIVO).

public record Tramo(string Codigo, string Superficie, decimal Desde, decimal Hasta, string RegistradoPor);

public record AltaDeTramoRequest(string Codigo, string Superficie, decimal Desde, decimal Hasta);

public record ResultadoDelAlta(Tramo? Tramo, string? Error);

public class TramosEnMemoria
{
    private readonly List<Tramo> _tramos = new();

    public bool Existe(string codigo) => _tramos.Any(t => t.Codigo == codigo);
    public void Agregar(Tramo tramo) => _tramos.Add(tramo);
    public IReadOnlyList<Tramo> Todos() => _tramos.ToList();
}

public class RutasConocidas
{
    private readonly HashSet<string> _rutas;

    public RutasConocidas(IEnumerable<string> rutas) => _rutas = rutas.ToHashSet();

    public bool Existe(string ruta) => _rutas.Contains(ruta);
}

// Quién hace el pedido. Se arma una vez por pedido (Scoped), con el usuario de ese pedido.
public class UsuarioActual
{
    public UsuarioActual(IHttpContextAccessor accesor) =>
        Nombre = accesor.HttpContext?.User.Identity?.Name ?? "anónimo";

    public string Nombre { get; }
}

public class AltaDeTramo
{
    private readonly TramosEnMemoria _tramos;
    private readonly RutasConocidas _rutas;
    private readonly UsuarioActual _usuario;

    public AltaDeTramo(TramosEnMemoria tramos, RutasConocidas rutas, UsuarioActual usuario)
    {
        _tramos = tramos;
        _rutas = rutas;
        _usuario = usuario;
    }

    public ResultadoDelAlta Ejecutar(AltaDeTramoRequest pedido)
    {
        var codigo = pedido.Codigo.Trim().ToUpperInvariant();
        var ruta = codigo.Length >= 6 ? codigo[..6] : codigo;

        if (!_rutas.Existe(ruta))
            return new ResultadoDelAlta(null, $"La ruta {ruta} no existe.");
        if (_tramos.Existe(codigo))
            return new ResultadoDelAlta(null, $"El código {codigo} ya existe.");
        if (pedido.Hasta <= pedido.Desde)
            return new ResultadoDelAlta(null, "La progresiva de destino tiene que ser mayor que la de origen.");

        var tramo = new Tramo(codigo, pedido.Superficie, pedido.Desde, pedido.Hasta, _usuario.Nombre);
        _tramos.Agregar(tramo);
        return new ResultadoDelAlta(tramo, null);
    }
}

public class ConsultaDeTramos
{
    private readonly TramosEnMemoria _tramos;

    public ConsultaDeTramos(TramosEnMemoria tramos) => _tramos = tramos;

    public IReadOnlyList<Tramo> Todos() => _tramos.Todos();
}

// Autenticación de juguete (ILUSTRATIVO, no es seguridad): el usuario es lo que diga el encabezado
// X-Usuario. Sirve para ver el orden del pipeline sin tokens; la identidad real es de U-N3.3.
public class EncabezadoDeUsuario : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string Esquema = "Encabezado";

    public EncabezadoDeUsuario(IOptionsMonitor<AuthenticationSchemeOptions> opciones,
        ILoggerFactory registro, UrlEncoder codificador)
        : base(opciones, registro, codificador) { }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var nombre = Request.Headers["X-Usuario"].ToString();
        if (string.IsNullOrWhiteSpace(nombre))
            return Task.FromResult(AuthenticateResult.NoResult());

        var identidad = new ClaimsIdentity([new Claim(ClaimTypes.Name, nombre)], Esquema);
        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identidad), Esquema);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
