using System.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Tramos.Application.Abstractions;
using Tramos.Application.Bacheos;
using Tramos.Proveedores;

// La configuración sale de las variables de entorno: IA__Proveedor, IA__Endpoint, IA__Modelo, IA__Clave…
var configuracion = new ConfigurationBuilder().AddEnvironmentVariables().Build();

using var proveedor = new ServiceCollection().AddTramosConIA(configuracion).BuildServiceProvider();

OpcionesDeProveedor ia;
try { ia = proveedor.GetRequiredService<IOptions<OpcionesDeProveedor>>().Value; }
catch (OptionsValidationException ex)
{
    Console.Error.WriteLine($"La configuración no alcanza: {string.Join(" ", ex.Failures)}");
    return 2;
}
Console.WriteLine($"proveedor: {ia.Proveedor} · modelo: {ia.Modelo ?? "(ninguno)"} · servidor: {ia.Endpoint ?? "(el del proveedor)"}");

var textos = args.Length > 0 ? args :
[
    "Anotá un bacheo de 0,60 m² en el km 3,2 del tramo RN99990020.",
    "Anotá un bacheo en el km 3,2 del tramo RN99990020. No medí el área.",
    "Anotá un bacheo de 0,5 m² en el km 13 del tramo RN99990020.",
];

foreach (var texto in textos)
{
    using var alcance = proveedor.CreateScope();
    // El caso de uso de siempre; el extractor va envuelto para ver lo que propuso el modelo antes de las reglas.
    var casoDeUso = new ProponerBacheoDesdeTexto(
        new ExtractorQueMuestra(alcance.ServiceProvider.GetRequiredService<IExtractorDeBacheo>()),
        alcance.ServiceProvider.GetRequiredService<ITramoRepository>());
    Console.WriteLine();
    Console.WriteLine($"pedido:    {texto}");
    var reloj = Stopwatch.StartNew();
    var resultado = await casoDeUso.EjecutarAsync(texto);
    Console.WriteLine($"resultado: {Describir(resultado)}  ({reloj.Elapsed.TotalSeconds:0.0} s)");
}
return 0;

static string Describir(ResultadoDeLaPropuesta r) => r switch
{
    ResultadoDeLaPropuesta.Lista l => $"lista para revisar: {l.CodigoDeTramo}, km {l.ProgresivaKm}, {l.AreaM2} m², {l.Estado}",
    ResultadoDeLaPropuesta.Faltan f => $"faltan datos: {string.Join(", ", f.Datos)}",
    ResultadoDeLaPropuesta.Rechazada x => $"rechazada: {x.Motivo}",
    _ => "sin interpretación: queda el formulario de alta",
};

/// <summary>Muestra la propuesta que devolvió el adaptador, tal como llega al caso de uso.</summary>
sealed class ExtractorQueMuestra(IExtractorDeBacheo interno) : IExtractorDeBacheo
{
    public async Task<PropuestaDeBacheo?> ExtraerAsync(string texto, CancellationToken cancellationToken = default)
    {
        var propuesta = await interno.ExtraerAsync(texto, cancellationToken);
        Console.WriteLine(propuesta is null
            ? "propuesta: (ninguna)"
            : $"propuesta: tramo {propuesta.CodigoDeTramo ?? "null"}, km {propuesta.ProgresivaKm?.ToString() ?? "null"}, área {propuesta.AreaM2?.ToString() ?? "null"}");
        return propuesta;
    }
}
