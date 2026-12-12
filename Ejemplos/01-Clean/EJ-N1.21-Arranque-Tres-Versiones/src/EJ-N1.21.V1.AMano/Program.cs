// EJ-N1.21, versión 1: a mano y sin contenedor. Cada objeto propio lo crea este archivo con new.
var builder = WebApplication.CreateBuilder(args);

// Primera mitad: preparar. No se registra nada propio; las piezas se arman a mano.
string[] rutas = builder.Configuration.GetSection("Rutas:Conocidas").Get<string[]>() ?? [];
var tramos = new TramosEnMemoria();             // una sola, para toda la aplicación
var rutasConocidas = new RutasConocidas(rutas);

var app = builder.Build();

// Segunda mitad: lo que recorre cada pedido.
app.MapPost("/tramos", (AltaDeTramoRequest pedido) =>
{
    var alta = new AltaDeTramo(tramos, rutasConocidas);   // a mano, en cada pedido
    return Respuestas.DelAlta(alta.Ejecutar(pedido));
});

app.MapGet("/tramos", () =>
{
    var consulta = new ConsultaDeTramos(tramos);          // a mano, en cada pedido
    return consulta.Todos();
});

app.Run();
