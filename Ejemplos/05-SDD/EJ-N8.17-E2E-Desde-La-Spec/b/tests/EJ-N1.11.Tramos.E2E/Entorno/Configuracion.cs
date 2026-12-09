namespace Tramos.E2E.Entorno;

/// <summary>
/// Dónde está cada parte del sistema, leído una sola vez de variables de entorno (E-04). El doble guion bajo es el
/// separador de secciones de la configuración de .NET; se leen sin <c>Microsoft.Extensions.Configuration</c>.
/// </summary>
public sealed class Configuracion
{
    public const string VariablePanel = "E2E__Panel";
    public const string VariableNavegador = "E2E__Navegador";
    public const string VariableApi = "E2E__Api";

    /// <summary>La API que publica <c>compose.yaml</c>, vista desde el equipo (FR-005).</summary>
    public static readonly Uri ApiPorDefecto = new("http://localhost:8080/");

    private static readonly Lazy<Configuracion> actual = new(Leer);

    private Configuracion(Uri? panel, Uri? navegador, Uri api, string? error)
    {
        Panel = panel;
        Navegador = navegador;
        Api = api;
        Error = error;
    }

    public static Configuracion Actual => actual.Value;

    /// <summary>URL del panel como la ve el navegador; nula si falta la variable.</summary>
    public Uri? Panel { get; }

    /// <summary>URL WebSocket del servidor de Playwright; nula si falta la variable.</summary>
    public Uri? Navegador { get; }

    /// <summary>URL de la API como la ve la prueba.</summary>
    public Uri Api { get; }

    /// <summary>Una variable presente pero no interpretable: el caso falla nombrándola (no se ignora).</summary>
    public string? Error { get; }

    public bool Completa => Panel is not null && Navegador is not null;

    private static Configuracion Leer()
    {
        var errores = new List<string>();
        var panel = LeerUrl(VariablePanel, ["http", "https"], errores);
        var navegador = LeerUrl(VariableNavegador, ["ws", "wss"], errores);
        var api = LeerUrl(VariableApi, ["http", "https"], errores) ?? ApiPorDefecto;
        return new Configuracion(panel, navegador, api, errores.Count == 0 ? null : string.Join(" ", errores));
    }

    private static Uri? LeerUrl(string variable, string[] esquemas, List<string> errores)
    {
        var valor = Environment.GetEnvironmentVariable(variable);
        if (string.IsNullOrWhiteSpace(valor))
            return null;

        valor = valor.Trim();
        if (!Uri.TryCreate(valor, UriKind.Absolute, out var url) || !esquemas.Contains(url.Scheme))
        {
            errores.Add($"{variable} no es una URL {string.Join(" o ", esquemas.Select(e => e + "://"))} válida: «{valor}».");
            return null;
        }

        // Con «/» al final, las rutas relativas («desarrollo/tokens») se componen debajo y no reemplazan el último tramo.
        return url.AbsoluteUri.EndsWith('/') ? url : new Uri(url.AbsoluteUri + "/");
    }
}
