// EJ-N1.20 · El Program.cs de la API del tramo, comentado línea por línea.
//
// Es el Program.cs de EJ-N3.16, el último paso de la cadena (sin identidad), con las mismas líneas de código en el
// mismo orden: lo único que se suma son estos comentarios (SALIDA.md, paso 2). De cada línea dice qué hace, en qué
// mitad va y si su lugar importa. Lo que dice «medido» salió de una corrida y está en SALIDA.md, con su paso.
//
// Las dos mitades:
//   1. antes de builder.Build(): se REGISTRA en el contenedor de servicios qué entregar cuando alguien lo pida;
//   2. después de builder.Build(): se ARMA el recorrido de cada pedido (los middleware) y se dice qué código lo
//      atiende (los endpoints). Lo registrado en la primera mitad se usa recién aquí, pedido por pedido.

// Los using abren los espacios de nombres de las otras capas, para escribir AltaDeTramoHandler y no su nombre
// completo. La WebAPI puede usarlas porque su .csproj referencia Application, Infrastructure y Contracts.
using Tramos.Application.AltaDeTramo;   // AltaDeTramoHandler: el caso de uso del alta
using Tramos.Application.Lectura;       // ObtenerTramoPorIdHandler: la consulta de un tramo por su Id
using Tramos.Infrastructure;            // AddInfrastructure: lo que Infrastructure aporta al contenedor

// ───────────────────────── Primera mitad: registrar en el contenedor lo que la aplicación usa ─────────────────────────

// Crea el constructor de la aplicación. Lee la configuración (appsettings.json, appsettings.Development.json, las
// variables de entorno y los argumentos de la línea de órdenes), prepara el registro de mensajes (logging) y deja
// abierta la lista de servicios, builder.Services. Va primera: todas las líneas de esta mitad cuelgan de builder.
var builder = WebApplication.CreateBuilder(args);

// La base. GetConnectionString("Tramos") lee la clave ConnectionStrings:Tramos de la configuración; en desarrollo
// llega por la variable de entorno ConnectionStrings__Tramos (el doble guion bajo hace de «:»), nunca desde el
// repositorio. AddInfrastructure registra el contexto de EF Core con PostgreSQL y los adaptadores de los puertos
// (repositorio, consulta de rutas, unidad de trabajo y consulta de tramos), uno por pedido (Scoped).
// Program.cs no nombra el motor: eso queda adentro de Infrastructure.
// Sin la variable, la aplicación arranca igual y responde lo que no usa la base; el error sale con el primer pedido
// que pide el contexto: 500 y, en el registro, «Falta la cadena de conexión «Tramos»» (medido, paso 7).
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("Tramos"));

// Registra lo que necesitan los controladores (las clases que derivan de ControllerBase): encontrarlos, leer el
// cuerpo JSON y validarlo; el 400 cuando falta un dato lo dispara el atributo [ApiController], antes de la acción
// (lo prueba Falta_un_dato_400…, paso 4). No dice qué direcciones atienden: eso lo hace app.MapControllers(), en la
// segunda mitad. Con Spring sería parecido a que el framework busque los @RestController.
builder.Services.AddControllers();

// Registra el servicio que escribe los errores con la forma ProblemDetails: JSON con type, title, status
// y traceId. Esta línea y app.UseExceptionHandler(), de la segunda mitad, van juntas: sin ella compila, pero la
// aplicación no arranca, porque UseExceptionHandler() no tiene con qué responder («An error occurred when configuring
// the exception handler middleware», medido, paso 10).
builder.Services.AddProblemDetails();

// El caso de uso del alta. AddScoped: una instancia por pedido, la misma para todos los que la pidan en ese pedido.
// La pide TramosController en su constructor; nadie escribe «new AltaDeTramoHandler(...)»: lo arma el contenedor
// con lo que AddInfrastructure registró.
// Si se borra, compila y arranca, y toda acción de TramosController responde 500, también la consulta: el contenedor
// no puede armarlo, porque pide el caso de uso en su constructor. El registro dice «Unable to resolve service for type
// 'Tramos.Application.AltaDeTramo.AltaDeTramoHandler' while attempting to activate
// 'Tramos.WebAPI.Controllers.TramosController'», y 20 de las 23 pruebas de la API quedan en rojo (medido, paso 8).
// El error sale con el primer pedido, no al arrancar. Un verbo que no existe sigue en 405: no llega al controlador.
// Su lugar importa: después de builder.Build() la lista de servicios ya no se puede cambiar, y la aplicación no
// arranca: «The service collection cannot be modified because it is read-only» (medido, paso 9).
builder.Services.AddScoped<AltaDeTramoHandler>();

// La consulta por Id, que devuelve el modelo de lectura (TramoDto) y no la entidad. Mismo ciclo de vida y misma
// regla que la línea anterior; la pide el mismo controlador.
builder.Services.AddScoped<ObtenerTramoPorIdHandler>();

// ─────────────────────── Segunda mitad: armar el recorrido de cada pedido y lo que lo atiende ───────────────────────

// Cierra la lista de servicios y arma la aplicación: el contenedor queda armado y, desde aquí, sólo se lee.
// Es la frontera entre las dos mitades.
var app = builder.Build();

// El primer middleware que escribe este archivo: envuelve todo lo que viene después. Si una excepción no la captura
// nadie, responde 500 con un ProblemDetails, sin la pila ni los detalles internos: el detalle queda en el registro
// (medido, pasos 7 y 8). Necesita AddProblemDetails() en la primera mitad (paso 10).
app.UseExceptionHandler();

// El segundo: si una respuesta sale con un código de error y sin cuerpo (un 404 porque la dirección no existe, un
// 405 porque el verbo no está), le pone un ProblemDetails. Sin esta línea, esos 404 y 405 salen con el cuerpo vacío;
// el 404 de un tramo que no existe no cambia, porque ese cuerpo lo escribe el controlador (medido, paso 11).
app.UseStatusCodePages();

// Un endpoint de Minimal API, sin controlador: GET /capas responde los nombres de las capas que la WebAPI alcanza
// por sus referencias. Domain no está referenciado directamente: llega a través de Application, porque las
// referencias entre proyectos son transitivas.
app.MapGet("/capas", () => new[]
{
    Tramos.Domain.Capa.Nombre,
    Tramos.Application.Capa.Nombre,
    Tramos.Infrastructure.Capa.Nombre,
    Tramos.Contracts.Capa.Nombre,
});

// Conecta las acciones de los controladores con sus direcciones ([Route] y [HttpPost], [HttpGet]…): POST
// /api/tramos, GET /api/tramos/{id} y GET /api/tramos?ruta=. Sin esta línea compila y arranca, GET /capas sigue
// respondiendo y todo /api/tramos da 404: el compilador no lo ve; lo ven las pruebas, 20 de 23 en rojo (medido,
// paso 12).
// Su lugar entre los Use… no importa: subida justo después de builder.Build(), las pruebas de la API siguen en verde
// y los errores salen igual (medido, paso 13). Aquí, los Map… anotan direcciones, y el recorrido lo fija el orden
// de los Use….
app.MapControllers();

// Arma el recorrido con los Use… y los Map… de arriba, arranca el servidor web (Kestrel) y se queda escuchando hasta
// que se detiene la aplicación (Ctrl+C). Va última. Un error al armar el recorrido sale de aquí: el del paso 10.
app.Run();
