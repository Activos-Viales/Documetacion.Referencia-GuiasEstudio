using Microsoft.EntityFrameworkCore;
using Tramos.Contracts;
using Tramos.Servidor;
using Tramos.Servidor.Datos;

var builder = WebApplication.CreateBuilder(args);

// La cadena llega por configuración (la variable de entorno ConnectionStrings__Tramos), nunca en el código.
var cadena = builder.Configuration.GetConnectionString("Tramos")
    ?? throw new InvalidOperationException("Falta la cadena de conexión «Tramos» (ConnectionStrings__Tramos).");

// La fábrica de contextos: lo que Microsoft recomienda para EF Core en Blazor del lado del servidor.
builder.Services.AddDbContextFactory<TramosContext>(o => o.UseNpgsql(cadena));

// Del lado del servidor, la interfaz se resuelve con el acceso directo.
builder.Services.AddScoped<IConsultaDeTramos, ConsultaDeTramosEnServidor>();

var app = builder.Build();

// La API que usa el cliente: la única puerta a los datos para el código que corre en el navegador.
app.MapGet("/api/tramos", (string ruta, IConsultaDeTramos consulta, CancellationToken ct)
    => consulta.ListarPorRutaAsync(ruta, ct));

app.Run();

// Para que las pruebas levanten la API en su proceso (WebApplicationFactory<Program>).
public partial class Program;
