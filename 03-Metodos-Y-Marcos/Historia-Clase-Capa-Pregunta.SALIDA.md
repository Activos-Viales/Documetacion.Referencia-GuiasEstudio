# EJ-N1.18 · Salida: la comprobación de `Historia-Clase-Capa-Pregunta.md`

EJ-N1.18 es un documento: no compila ni corre. Su salida es una comprobación de lo que afirma: que cada clase, método o línea que nombran sus tablas (§3 y §4) existe en el ejemplo que indica la tabla. No comprueba que la ubicación sea la correcta; eso lo enseña la guía 1, en U-N1.9.

## Qué se corrió

- **Fecha:** 2026-12-09 (hora de Argentina).
- **Revisión del repo comprobada:** `822ea31`.
- **Cómo se corre** (desde la raíz del repo, con el guion de abajo guardado como `ej-n1-18.sh`; sólo necesita `git`):

```bash
bash ej-n1-18.sh          # sobre HEAD
bash ej-n1-18.sh 822ea31  # sobre otra revisión
```

- Cada búsqueda es un `git grep` con la declaración o la línea, en la carpeta que da la tabla. Si no encuentra nada, escribe «NO ESTÁ».

## Resultado

Las 19 búsquedas encuentran lo que buscan: ninguna dice «NO ESTÁ».

| Tabla | Qué se buscó | Dónde | Encontrado |
| --- | --- | --- | --- |
| §3 | `AltaDeTramoCommand`, `AltaDeTramoHandler.Handle`, `IConsultaDeRutas.ExisteAsync`, `IUnidadDeTrabajo.ConfirmarAsync` | EJ-N1.13, Application | sí |
| §3 | `Tramo.Crear`, `CodigoDeTramo.Crear`, `Superficie`, `ITramoRepository` con `ExistsByCodigoAsync` y `AddAsync` | EJ-N1.12, Domain | sí |
| §3 | `TramoRepository`, `ConsultaDeRutas`, `UnidadDeTrabajo`, `TramosDbContext`, `TramoConfiguration` | EJ-N2.7, `Infrastructure/Persistence/` | sí |
| §3 | `AltaDeTramoRequest` y `TramosController.Alta` | EJ-N3.3 | sí |
| §3 | `TramoResponse` | EJ-N3.16, Contracts | sí |
| §4 | `TramoService.Guardar`, la comparación de progresivas, `db.Rutas.AnyAsync`, `db.Tramos.AnyAsync`, `db.Tramos.Add`, `SaveChangesAsync` | EJ-N1.17, `Services/TramoService.cs` | sí |
| §4 | `[Required]`, `[StringLength]`, `[Range]`, `[Precision(9, 3)]`, `string Superficie`, `FechaDeCarga`, `CargadoPor` | EJ-N1.17, `Models/Tramo.cs` | sí |
| §4 | el índice único de `TramosContext`; `[BindProperty]`, el `<select>` y el listado en JSON de las páginas | EJ-N1.17, `Data/` y `Pages/Tramos/` | sí |
| §4 | `ReglasDelAltaConBaseTests` y `AltaDeTramoHandlerTests` | EJ-N1.17 y EJ-N1.13, `tests/` | sí |

La fila de la pantalla del alta (§3) y la de los datos de autoría (§4) no nombran una clase que exista: dicen A CONSTRUIR, y no se buscan.

## Salida completa

```text
revisión: 822ea31

## AltaDeTramoCommand · EJ-N1.13-Alta-De-Tramo/src/*Application/AltaDeTramo
EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/AltaDeTramo/AltaDeTramoCommand.cs:6:public record AltaDeTramoCommand(

## AltaDeTramoHandler.Handle · EJ-N1.13-Alta-De-Tramo/src/*Application/AltaDeTramo
EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs:9:public class AltaDeTramoHandler
EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs:22:    public async Task<Guid> Handle(AltaDeTramoCommand command, CancellationToken ct = default)

## Tramo.Crear · EJ-N1.12-Entidad-Tramo/src/*Domain/Tramo.cs
EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/Tramo.cs:46:    public static Tramo Crear(

## CodigoDeTramo.Crear · EJ-N1.12-Entidad-Tramo/src/*Domain/CodigoDeTramo.cs
EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/CodigoDeTramo.cs:21:    public static CodigoDeTramo Crear(string? valor)

## Superficie · EJ-N1.12-Entidad-Tramo/src/*Domain/Superficie.cs
EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/Superficie.cs:7:public enum Superficie

## ITramoRepository (ExistsByCodigoAsync, AddAsync) · EJ-N1.12-Entidad-Tramo/src/*Domain/ITramoRepository.cs
EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/ITramoRepository.cs:8:public interface ITramoRepository
EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/ITramoRepository.cs:12:    Task<bool> ExistsByCodigoAsync(CodigoDeTramo codigo, CancellationToken ct = default);
EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/ITramoRepository.cs:14:    Task AddAsync(Tramo tramo, CancellationToken ct = default);

## IConsultaDeRutas.ExisteAsync · EJ-N1.13-Alta-De-Tramo/src/*Application
EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs:28:        if (!await _rutas.ExisteAsync(codigo.Ruta, ct))
EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/IConsultaDeRutas.cs:7:public interface IConsultaDeRutas
EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/IConsultaDeRutas.cs:10:    Task<bool> ExisteAsync(string codigoDeRuta, CancellationToken ct = default);

## IUnidadDeTrabajo.ConfirmarAsync · EJ-N1.13-Alta-De-Tramo/src/*Application
EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs:39:        await _unidadDeTrabajo.ConfirmarAsync(ct);
EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/IUnidadDeTrabajo.cs:8:public interface IUnidadDeTrabajo
EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/IUnidadDeTrabajo.cs:10:    Task<int> ConfirmarAsync(CancellationToken ct = default);

## TramoRepository, ConsultaDeRutas, UnidadDeTrabajo · EJ-N2.7-Esquema-Desde-Diccionario/src/*Infrastructure/Persistence
EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/Persistence/Consultas/ConsultaDeRutas.cs:12:public class ConsultaDeRutas : IConsultaDeRutas
EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/Persistence/Repositories/TramoRepository.cs:12:public class TramoRepository : ITramoRepository
EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/Persistence/UnidadDeTrabajo.cs:9:public class UnidadDeTrabajo : IUnidadDeTrabajo

## TramosDbContext, TramoConfiguration · EJ-N2.7-Esquema-Desde-Diccionario/src/*Infrastructure/Persistence
EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/Persistence/Configurations/TramoConfiguration.cs:12:public class TramoConfiguration : IEntityTypeConfiguration<Tramo>
EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/Persistence/TramosDbContext.cs:10:public class TramosDbContext : DbContext

## AltaDeTramoRequest · EJ-N3.3-Endpoints-Tramo/src/*Contracts
EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Contracts/AltaDeTramoRequest.cs:14:public record AltaDeTramoRequest(

## TramoResponse · EJ-N3.16-DTO-Y-Mapeo/src/*Contracts
EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts/TramoResponse.cs:12:public record TramoResponse(

## TramosController.Alta · EJ-N3.3-Endpoints-Tramo/src/*WebAPI/Controllers
EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.WebAPI/Controllers/TramosController.cs:14:public class TramosController : ControllerBase
EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.WebAPI/Controllers/TramosController.cs:29:    public async Task<IActionResult> Alta(AltaDeTramoRequest request, CancellationToken ct)

## TramoService.Guardar y sus líneas con el contexto · EJ-N1.17-Alta-Esquema-Clasico/src/*/Services/TramoService.cs
EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/Services/TramoService.cs:12:    public async Task<Tramo> Guardar(Tramo tramo, string usuario)
EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/Services/TramoService.cs:16:        if (tramo.ProgresivaDestinoKm <= tramo.ProgresivaOrigenKm)
EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/Services/TramoService.cs:22:        if (!await db.Rutas.AnyAsync(r => r.Codigo == tramo.RutaCodigo))
EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/Services/TramoService.cs:26:        if (await db.Tramos.AnyAsync(t => t.Codigo == tramo.Codigo))
EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/Services/TramoService.cs:33:        db.Tramos.Add(tramo);
EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/Services/TramoService.cs:34:        await db.SaveChangesAsync();

## Models/Tramo.cs: atributos, Superficie, FechaDeCarga, CargadoPor · EJ-N1.17-Alta-Esquema-Clasico/src/*/Models/Tramo.cs
EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/Models/Tramo.cs:15:    [Required(ErrorMessage = "El código de tramo es obligatorio.")]
EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/Models/Tramo.cs:16:    [StringLength(10, MinimumLength = 10, ErrorMessage = "El código de tramo tiene diez caracteres.")]
EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/Models/Tramo.cs:22:    [Required(ErrorMessage = "La superficie es obligatoria.")]
EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/Models/Tramo.cs:23:    public string Superficie { get; set; } = "";
EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/Models/Tramo.cs:25:    [Precision(9, 3)]
EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/Models/Tramo.cs:26:    [Range(0, 999999.999, ErrorMessage = "La progresiva de origen va de 0 a 999999.999 km.")]
EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/Models/Tramo.cs:29:    [Precision(9, 3)]
EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/Models/Tramo.cs:30:    [Range(0, 999999.999, ErrorMessage = "La progresiva de destino va de 0 a 999999.999 km.")]
EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/Models/Tramo.cs:34:    public DateTime FechaDeCarga { get; set; }
EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/Models/Tramo.cs:37:    public string? CargadoPor { get; set; }

## TramosContext: el índice único · EJ-N1.17-Alta-Esquema-Clasico/src/*/Data/TramosContext.cs
EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/Data/TramosContext.cs:9:public class TramosContext(DbContextOptions<TramosContext> options) : DbContext(options)
EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/Data/TramosContext.cs:17:        modelBuilder.Entity<Tramo>().HasIndex(t => t.Codigo).IsUnique();

## Pages/Tramos: el formulario, el <select> y el listado · EJ-N1.17-Alta-Esquema-Clasico/src/*/Pages/Tramos
EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/Pages/Tramos/Alta.cshtml:11:        <select asp-for="Tramo.Superficie">
EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/Pages/Tramos/Alta.cshtml.cs:11:public class AltaModel(TramoService service) : PageModel
EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/Pages/Tramos/Alta.cshtml.cs:13:    [BindProperty]
EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/Pages/Tramos/Index.cshtml.cs:11:public class IndexModel(TramoService service) : PageModel
EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/Pages/Tramos/Index.cshtml.cs:18:    public async Task<JsonResult> OnGetListaAsync() => new(await service.Listar());

## ReglasDelAltaConBaseTests · EJ-N1.17-Alta-Esquema-Clasico/tests
EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/ReglasDelAltaConBaseTests.cs:15:public class ReglasDelAltaConBaseTests

## AltaDeTramoHandlerTests · EJ-N1.13-Alta-De-Tramo/tests
EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Application.Tests/AltaDeTramoHandlerTests.cs:8:public class AltaDeTramoHandlerTests

```

### El guion (`ej-n1-18.sh`)

```bash
# Comprueba que cada clase, método o línea que nombra Historia-Clase-Capa-Pregunta.md existe en el ejemplo que dice.
# Se corre desde la raíz del repo de guías. Cada búsqueda es un git grep sobre la revisión dada (por omisión, HEAD).
set -u
REV=${1:-HEAD}
E=Ejemplos/01-Clean
busca(){ # <qué se busca> <expresión> <carpeta>
  echo "## $1 · $3"
  r=$(git grep -n -E "$2" "$REV" -- "$E/$3" "$E/$3/*" | sed "s|^$REV:$E/||")
  if [ -n "$r" ]; then echo "$r"; else echo "NO ESTÁ"; fi
  echo
}
echo "revisión: $(git rev-parse --short "$REV")"; echo
# §3: historia → clase → capa → pregunta
busca AltaDeTramoCommand 'record AltaDeTramoCommand' 'EJ-N1.13-Alta-De-Tramo/src/*Application/AltaDeTramo'
busca AltaDeTramoHandler.Handle 'class AltaDeTramoHandler|Task<Guid> Handle' 'EJ-N1.13-Alta-De-Tramo/src/*Application/AltaDeTramo'
busca Tramo.Crear 'static Tramo Crear' 'EJ-N1.12-Entidad-Tramo/src/*Domain/Tramo.cs'
busca CodigoDeTramo.Crear 'static CodigoDeTramo Crear' 'EJ-N1.12-Entidad-Tramo/src/*Domain/CodigoDeTramo.cs'
busca Superficie 'enum Superficie' 'EJ-N1.12-Entidad-Tramo/src/*Domain/Superficie.cs'
busca 'ITramoRepository (ExistsByCodigoAsync, AddAsync)' 'interface ITramoRepository|ExistsByCodigoAsync|AddAsync' 'EJ-N1.12-Entidad-Tramo/src/*Domain/ITramoRepository.cs'
busca 'IConsultaDeRutas.ExisteAsync' 'interface IConsultaDeRutas|ExisteAsync' 'EJ-N1.13-Alta-De-Tramo/src/*Application'
busca 'IUnidadDeTrabajo.ConfirmarAsync' 'interface IUnidadDeTrabajo|ConfirmarAsync' 'EJ-N1.13-Alta-De-Tramo/src/*Application'
busca 'TramoRepository, ConsultaDeRutas, UnidadDeTrabajo' 'class (TramoRepository|ConsultaDeRutas|UnidadDeTrabajo)\b' 'EJ-N2.7-Esquema-Desde-Diccionario/src/*Infrastructure/Persistence'
busca 'TramosDbContext, TramoConfiguration' 'class (TramosDbContext|TramoConfiguration)\b' 'EJ-N2.7-Esquema-Desde-Diccionario/src/*Infrastructure/Persistence'
busca AltaDeTramoRequest 'record AltaDeTramoRequest|class AltaDeTramoRequest' 'EJ-N3.3-Endpoints-Tramo/src/*Contracts'
busca TramoResponse 'record TramoResponse|class TramoResponse' 'EJ-N3.16-DTO-Y-Mapeo/src/*Contracts'
busca TramosController.Alta 'class TramosController|> Alta\(' 'EJ-N3.3-Endpoints-Tramo/src/*WebAPI/Controllers'
# §4: de EJ-N1.17 a la cadena
busca 'TramoService.Guardar y sus líneas con el contexto' 'Task<Tramo> Guardar|ProgresivaDestinoKm <= tramo.ProgresivaOrigenKm|db\.Rutas\.AnyAsync|db\.Tramos\.AnyAsync|db\.Tramos\.Add|SaveChangesAsync' 'EJ-N1.17-Alta-Esquema-Clasico/src/*/Services/TramoService.cs'
busca 'Models/Tramo.cs: atributos, Superficie, FechaDeCarga, CargadoPor' '\[Required|\[StringLength|\[Range|\[Precision\(9, 3\)\]|string Superficie|FechaDeCarga|CargadoPor' 'EJ-N1.17-Alta-Esquema-Clasico/src/*/Models/Tramo.cs'
busca 'TramosContext: el índice único' 'class TramosContext|IsUnique' 'EJ-N1.17-Alta-Esquema-Clasico/src/*/Data/TramosContext.cs'
busca 'Pages/Tramos: el formulario, el <select> y el listado' 'BindProperty|<select|class (AltaModel|IndexModel)|OnGetListaAsync' 'EJ-N1.17-Alta-Esquema-Clasico/src/*/Pages/Tramos'
busca ReglasDelAltaConBaseTests 'class ReglasDelAltaConBaseTests' 'EJ-N1.17-Alta-Esquema-Clasico/tests'
busca AltaDeTramoHandlerTests 'class AltaDeTramoHandlerTests' 'EJ-N1.13-Alta-De-Tramo/tests'
```
