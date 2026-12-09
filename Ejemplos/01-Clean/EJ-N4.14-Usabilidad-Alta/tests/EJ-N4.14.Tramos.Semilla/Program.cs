using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Domain;
using Tramos.Infrastructure;
using Tramos.Infrastructure.Persistence;

// Deja la base de la API con el conjunto de ejemplo del caso de estudio (ILUSTRATIVO): la borra, le aplica las
// migraciones y siembra dos zonas, tres rutas y dos tramos. Usa la misma cadena que la API, ConnectionStrings__Tramos,
// y las mismas clases: el contexto y el repositorio de Infrastructure, y las fábricas del dominio. Es para la base de
// desarrollo de este ejemplo: borra todo lo que haya.
var cadena = Environment.GetEnvironmentVariable("ConnectionStrings__Tramos");
if (string.IsNullOrEmpty(cadena))
{
    Console.Error.WriteLine("Falta la variable ConnectionStrings__Tramos, la misma que usa la API.");
    return 1;
}

var servicios = new ServiceCollection().AddInfrastructure(cadena).BuildServiceProvider();
await using var ambito = servicios.CreateAsyncScope();
var db = ambito.ServiceProvider.GetRequiredService<TramosDbContext>();
var tramos = ambito.ServiceProvider.GetRequiredService<ITramoRepository>();

await db.Database.EnsureDeletedAsync();
await db.Database.MigrateAsync();

db.Zonas.AddRange(Zona.Crear(1, "Zona Norte"), Zona.Crear(2, "Zona Sur"));
db.Rutas.AddRange(
    Ruta.Crear("RN9999", "Ruta de ejemplo", 1),
    Ruta.Crear("RN9998", "Ruta del puerto", 1),
    Ruta.Crear("RH0001", "Ruta del sur", 2));
await tramos.AddAsync(Tramo.Crear(CodigoDeTramo.Crear("RN99990020"), Superficie.Pavimentada, 0m, 12.5m));
await tramos.AddAsync(Tramo.Crear(CodigoDeTramo.Crear("RN99990030"), Superficie.NoPavimentada, 12.5m, 20m));
await db.SaveChangesAsync();

Console.WriteLine($"Base «{db.Database.GetDbConnection().Database}»: migraciones {string.Join(", ", await db.Database.GetAppliedMigrationsAsync())}.");
Console.WriteLine($"Sembrado: {await db.Zonas.CountAsync()} zonas, {await db.Rutas.CountAsync()} rutas y {await db.Tramos.CountAsync()} tramos.");
return 0;
