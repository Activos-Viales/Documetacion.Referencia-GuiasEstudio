# Research: Alta de tramo de ruta

**Feature**: `001-alta-tramo` | **Fecha**: 2026-12-09 | **Plan**: [plan.md](plan.md)

Sin interfaz interactiva: donde la spec, la constitución o el pedido no fijan una decisión, se
toma **la más simple que cumple la constitución** y se anota acá. Cada entrada sigue el formato
*Decisión / Razón / Alternativas*. Las marcadas **(a verificar al implementar)** dependen de un
dato que no se puede medir sin construir (una etiqueta de imagen, un comportamiento de librería).

---

## Pila (fijada por el pedido y la constitución, sin cambios)

C# sobre .NET 10 (SDK `10.0.403` de `global.json`), ASP.NET Core Web API con OpenAPI, EF Core
10.0.12 con Npgsql 10.0.3 sobre PostgreSQL con PostGIS (`postgis/postgis:18-3.7`), panel Blazor
Interactive Server del esqueleto, NUnit 4.3.2. Todos los paquetes salen de
`Directory.Packages.props`; **esta funcionalidad no agrega ninguna fila** (todos los paquetes que
usa ya están fijados ahí).

---

## R-01. Base para las pruebas de integración

- **Decisión**: las pruebas de integración usan una base PostGIS **ya levantada** (el servicio
  `db` del `compose.yaml`, imagen `postgis/postgis:18-3.7`) y leen la cadena de conexión de la
  variable de entorno `TRAMOS_PRUEBAS_DB`. No se usa Testcontainers ni ninguna base en memoria o
  sustituto (ni EF InMemory ni SQLite). Si la variable no está definida, la fijación de la prueba
  **falla** con un mensaje que dice qué variable falta (`Assert.Fail` en `[OneTimeSetUp]`); no se
  marca como ignorada, porque una prueba saltada en silencio ocultaría un criterio sin verificar
  (FR-016).
- **Dónde van las fijaciones**: cada `[SetUpFixture]` de integración vive en un espacio de nombres
  hijo del proyecto de pruebas (`Tramos.Infrastructure.Tests.Persistencia`,
  `Tramos.WebAPI.Tests.Tramos`), nunca en el raíz. NUnit la aplica a su espacio de nombres y a los
  hijos; en el raíz alcanzaría a las pruebas que no usan la base (`ReferenciasDeInfrastructureTests`,
  `SuperficieTests`, `CatalogoDeSuperficiesTests`) y las haría fallar sin la variable.
- **Razón**: lo pide el usuario. Cumple la constitución VI («PostgreSQL con PostGIS real, en
  contenedor»): la base es la misma imagen en contenedor; sólo cambia quién la levanta. Cumple
  FR-015 («levantada para la prueba»): se levanta con `docker compose up -d db` antes de correr.
- **Alternativas**: Testcontainers.PostgreSql (está en `Directory.Packages.props`, pero el pedido
  lo excluye); base en memoria (prohibida por constitución y spec).

## R-02. Aislamiento entre proyectos de prueba que comparten la base

- **Decisión**: cada proyecto de pruebas de integración usa **su propia base de datos** dentro
  del servidor de `TRAMOS_PRUEBAS_DB`: toma el `Database` de la cadena y le agrega un sufijo
  (`_infrastructure`, `_webapi`). En `[OneTimeSetUp]` la borra si existe, la crea y le aplica las
  migraciones (que crean la extensión `postgis`). Entre pruebas de un mismo proyecto se vacían las
  tablas (`TRUNCATE tramos, rutas`) y se cargan las rutas que la prueba necesita. Dentro de un
  proyecto las pruebas corren en serie (NUnit no paraleliza si no se pide).
- **Razón**: `dotnet test` sobre la solución corre los proyectos de prueba en paralelo; si dos
  proyectos vaciaran las mismas tablas, se pisarían. Borrar y crear la base en cada corrida
  garantiza «entorno recién levantado» (SC-001) sin depender de corridas anteriores.
- **Alternativas**: un esquema por proyecto (obliga a parametrizar el esquema de las migraciones);
  correr con `-m:1` (depende de que quien corre se acuerde del parámetro); transacción revertida
  por prueba (no sirve para CA-2.10, que necesita dos conexiones que se vean).
- **Requisito sobre el usuario de la base**: el de `TRAMOS_PRUEBAS_DB` necesita permiso para crear
  bases y la extensión `postgis`. El usuario de `POSTGRES_USER` del contenedor es superusuario.

## R-03. Dónde vive cada validación: forma (400) y reglas (422)

- **Decisión**: el caso de uso `DarDeAltaTramo` de **Application** recibe el pedido crudo
  (`string?` código, `string?` superficie, `decimal?` progresivas) y valida en dos pasos:
  1. **Forma** (`ValidadorDeFormaDelAlta`, Application): código presente y no vacío tras recortar;
     superficie presente y exactamente `Pavimentada` o `NoPavimentada`; las dos progresivas
     presentes. Si algo falla devuelve *pedido mal formado* con **todos** los motivos de forma y no
     sigue (CA-2.12).
  2. **Reglas**: las del tramo en **Domain** (formato del código, progresivas) más las que
     dependen de lo guardado en **Application** vía puertos (la ruta existe, el código no existe).
     Se juntan **todos** los motivos (CA-2.7) y se devuelve *reglas incumplidas*.

  La WebAPI sólo traduce el resultado: *mal formado* → 400, *reglas incumplidas* → 422,
  *aceptado* → 201.
- **Razón**: la spec dice que la superficie «la valida el contrato» (código de respuesta 400),
  pero la constitución III prohíbe que la API tenga reglas y FR-014 exige probar la forma sin base
  ni pantalla. Poner la validación de forma en Application cumple las tres cosas: el *contrato*
  define qué es 400, el centro lo decide una vez y se prueba con unitarias.
- **Alternativas**: `[Required]`/`[AllowedValues]` en los DTO de Contracts con validación de
  ASP.NET Core (duplica el catálogo fuera del centro y no junta errores de deserialización con los
  demás); superficie tipada como `enum` en el DTO (el deserializador corta en el primer error y no
  puede informar «sin código» junto con «superficie inválida», CA-2.12).
- **JSON mal formado** (no es JSON, o una progresiva que no es número): lo rechaza el enlace de
  parámetros de ASP.NET Core con 400 `ProblemDetails` antes de llegar al caso de uso. Es forma, y
  ninguna regla llega a evaluarse, como pide FR-008.

## R-04. Comparación exacta de la superficie

- **Decisión**: la superficie se compara ordinalmente contra `Enum.GetNames<Superficie>()` del
  Domain. No se usa `Enum.TryParse`.
- **Razón**: `Enum.TryParse` acepta números (`"0"`) y, con `ignoreCase`, `pavimentada`; la spec
  exige la palabra exacta (CA-2.3).
- **Alternativas**: una lista de cadenas aparte (sería una segunda copia del catálogo).

## R-05. Normalización y formato del código

- **Decisión**: `CodigoDeTramo` (Domain) normaliza con `Trim()` y `ToUpperInvariant()` y valida
  con `^(RN|RH|RI)[0-9]{8}$`. Expone `CodigoDeRuta` (los 6 primeros caracteres). El mensaje de
  error nombra el formato esperado: «El código debe tener 10 caracteres: RN, RH o RI, seguido de
  ocho dígitos (por ejemplo, RN99990040).»
- **Razón**: `[0-9]` y no `\d`, porque en .NET `\d` acepta dígitos Unicode de otras escrituras.
  `Trim()` quita también tabuladores y saltos de línea, no sólo espacios: es lo más simple y ningún
  código válido los contiene.
- **Alternativas**: `Trim(' ')` (sólo espacios; deja pasar un tabulador que luego falla el formato
  con un mensaje menos claro).

## R-06. Progresivas: tipo, precisión y límites

- **Decisión**: `decimal` en C#, `numeric(9,3)` en la base (el decimal 9,3 del diccionario del
  caso). Regla de precisión: se rechaza si `valor * 1000` no es entero (más de tres decimales
  **significativos**). Las dos progresivas deben ser `>= 0` (el mensaje de CA-2.4 habla de «las
  progresivas») y `<= 999999.999` (FR-006, CA-2.13), y la final `>` la inicial.
- **Razón**: `decimal` no pierde precisión decimal. Se usa el valor y no `decimal.Scale` porque
  `12.3500` tiene escala 4 pero es una progresiva válida de tres decimales. El máximo es una regla
  del Domain (422) y no se deja a la columna: así un valor que no cabe nunca llega a la base.
- **Alternativas**: `double` (pierde precisión al comparar decimales); kilómetros en metros
  enteros (cambia la unidad que ve el usuario).

## R-07. Unicidad del código y altas simultáneas

- **Decisión**: índice único `ux_tramos_codigo` sobre `tramos.codigo`. Como el código se guarda ya
  normalizado en mayúsculas, un índice común alcanza para «sin distinguir mayúsculas». El caso de
  uso consulta antes (`ExisteCodigoAsync`) para poder informar el duplicado junto con los demás
  motivos (CA-2.7); si dos altas pasan esa consulta a la vez, la segunda choca con el índice:
  Infrastructure atrapa la `DbUpdateException` cuya `PostgresException` tiene `SqlState` `23505`
  y nombre de restricción `ux_tramos_codigo`, y devuelve *código duplicado*, que Application
  convierte en el mismo motivo 422 (CA-2.10).
- **Razón**: sólo la base garantiza la unicidad ante concurrencia (FR-009). Es una regla que vive
  en la base: queda en la migración y con prueba de integración (constitución V).
- **Alternativas**: bloqueo o transacción serializable (más complejo, y el índice hace falta
  igual); índice sobre `upper(codigo)` o `citext` (innecesario si se guarda normalizado).

## R-08. Rutas

- **Decisión**: tabla `rutas` con clave primaria `codigo varchar(6)`; `tramos.ruta_codigo` con
  clave foránea `fk_tramos_rutas`. La funcionalidad no da de alta rutas: las pruebas las insertan
  en su preparación y el quickstart las inserta con `psql`. **No** se siembran rutas en las
  migraciones.
- **Razón**: FR-004 exige que la ruta exista; la clave foránea lo garantiza también en la base
  (SC-004). Sembrar datos ilustrativos en una migración los llevaría a producción.
- **Alternativas**: sin tabla de rutas, aceptando cualquier código bien formado (incumple FR-004).

## R-09. Identificador del tramo

- **Decisión**: `Guid` versión 7 (`Guid.CreateVersion7()`), generado al crear el tramo en el
  Domain; columna `uuid`.
- **Razón**: el tramo tiene identidad antes de guardarse (no hace falta releerlo) y el valor no
  revela cuántos tramos hay. La versión 7 se ordena por tiempo y no fragmenta el índice.
- **Alternativas**: `bigint` identidad (el Domain no conoce el id hasta guardar).

## R-10. Fecha y autor del alta: un único punto (constitución VII)

- **Decisión**: un `SaveChangesInterceptor` de Infrastructure, `RegistroDeEscrituraInterceptor`,
  asigna `fecha_alta` (de `TimeProvider`, el reloj del servidor) y `autor_alta` (de
  `IUsuarioActual`, puerto de Application que la WebAPI implementa con la identidad autenticada) a
  toda entidad agregada que tenga registro de escritura. En el modelo de EF son **propiedades
  sombra** que se configuran con una única extensión (`TieneRegistroDeEscritura()`). Los valores
  que mande el cliente se ignoran: el DTO de alta no tiene esos campos y el deserializador descarta
  campos desconocidos.
- **Razón**: un solo punto común a toda escritura, como exige VII; la futura modificación o baja
  usa el mismo interceptor. El Domain no carga con datos de auditoría que nunca valida.
- **Alternativas**: asignarlos en el caso de uso (se repetiría en cada caso); propiedades en la
  entidad (el Domain no las usa y la consulta no las muestra).
- **Prueba**: CA-1.2, integración: el pedido trae `fechaAlta` y `autor` falsos; la fila guardada
  tiene el autor del token y una fecha entre el instante anterior y el posterior al pedido.

## R-11. Autenticación y roles (401 / 403)

- **Decisión**: la WebAPI valida **tokens JWT Bearer** (`Microsoft.AspNetCore.Authentication.JwtBearer`,
  ya en `Directory.Packages.props`) firmados con clave simétrica HS256, con emisor, audiencia y
  clave tomados de la configuración `Autenticacion:Emisor`, `Autenticacion:Audiencia` y
  `Autenticacion:ClaveDeFirma`. `MapInboundClaims = false`; el autor es el claim `sub` y el rol, el
  claim `role`, con dos valores: `carga` y `consulta`. Políticas: `PuedeCargar` (rol `carga`) para
  el alta; `PuedeConsultar` (rol `carga` o `consulta`) para la consulta. Sin token → 401; token
  válido sin el rol → 403.
- **Emisión de tokens**: un sistema de identidad del organismo queda **fuera de alcance**. Para
  desarrollo y demostración, la WebAPI expone `POST /desarrollo/tokens` **sólo en el entorno
  `Development`**; aparece en el documento OpenAPI cuando existe (constitución IV). Las pruebas no
  lo usan: firman sus propios tokens con la clave de la configuración de prueba
  (`JsonWebTokenHandler`, que llega con JwtBearer).
- **Razón**: es el mecanismo más simple que da identidad (autor) y rol por pedido, sin base de
  cuentas. Identity sobre EF Core (también fijado) obligaría a crear tablas de cuentas, pantallas
  de ingreso y cookies entre panel y API, nada de lo cual pide la spec.
- **Alternativas**: ASP.NET Core Identity (más piezas); `dotnet user-jwts` (guarda la clave en
  los secretos de usuario del equipo, que el contenedor no ve: rompe IX); un único token fijo del
  panel (todas las altas tendrían el mismo autor: rompe FR-010).
- **Usuario del token de desarrollo**: obligatorio y de 200 caracteres como máximo, el largo de
  `tramos.autor_alta`, porque es el `sub` que termina guardado como autor; si no cumple, 400.
- **Clave en el repositorio**: sólo una clave de desarrollo, en `appsettings.Development.json` y
  en `compose.yaml`, rotulada como tal. Producción la recibe por variable de entorno.

## R-12. Panel: cómo se identifica quien carga

- **Decisión**: el panel tiene una página **Ingresar** donde la persona pega su token; queda en un
  servicio con alcance de circuito (`SesionDelPanel`) y el cliente HTTP del panel lo manda como
  `Authorization: Bearer` en cada pedido. El panel no decide permisos: muestra lo que responde la
  API (401, 403, 400, 422).
- **Razón**: el panel sólo conoce Contracts (III) y pasa por la API, así que la regla de permisos
  es una sola (FR-017). Pegar el token es lo mínimo que da a cada persona su autoría.
- **Alternativas**: que el panel pida el token a `/desarrollo/tokens` (ataría el panel a un punto
  que sólo existe en desarrollo).

## R-13. Catálogo de superficies en el panel

- **Decisión**: Contracts expone `CatalogoDeSuperficies.Valores` (`Pavimentada`, `NoPavimentada`)
  para que el panel arme su lista desplegable. Una prueba unitaria de `Tramos.WebAPI.Tests` (que ve
  Domain y Contracts) verifica que coincide con `Enum.GetNames<Superficie>()`. El documento
  OpenAPI declara el `enum` de la propiedad `superficie` con un transformador de esquema que toma
  los valores del Domain.
- **Razón**: Contracts no puede referenciar Domain. Una lista de valores para mostrar no es una
  regla (el panel no valida con ella), y la prueba evita que las dos listas se separen.
- **Alternativas**: un punto `GET /superficies` (más superficie de API para un dato fijo).

## R-14. Forma de los errores

- **Decisión**: 400 y 422 responden `application/problem+json` con `ValidationProblemDetails`
  (RFC 9457): `title`, `status` y `errors`, un diccionario de campo (`codigo`, `superficie`,
  `progresivaInicial`, `progresivaFinal`) a lista de mensajes. 401, 403 y 404 responden
  `ProblemDetails` (`AddProblemDetails()`).
- **Razón**: es el formato estándar de ASP.NET Core, queda descrito en OpenAPI y el panel puede
  mostrar cada motivo junto a su campo (SC-005).

## R-15. Estilo de la API y documento OpenAPI

- **Decisión**: Minimal APIs con `TypedResults` (el esqueleto ya usa `MapGet`), documento con
  `Microsoft.AspNetCore.OpenApi` (`/openapi/v1.json`) y la interfaz Scalar
  (`Scalar.AspNetCore`, en `/scalar`) **sólo en `Development`**. El esquema Bearer se declara en el
  documento con un transformador. El contrato esperado está en
  [contracts/openapi.yaml](contracts/openapi.yaml).
- **Razón**: `TypedResults` y `ProducesProblem` documentan solos los tipos y las respuestas de
  error (IV).
- **Alternativas**: controladores MVC (más código para tres puntos).

## R-16. Consulta de los tramos de una ruta inexistente

- **Decisión**: `GET /rutas/{codigoRuta}/tramos` normaliza el código de ruta como el del tramo
  (recorta y pasa a mayúsculas) y devuelve la lista de tramos, **vacía** si la ruta no existe o
  no tiene tramos. Orden: `progresiva_inicial` ascendente y, en empate, `codigo`.
- **Razón**: la spec sólo fija el caso de la ruta existente sin tramos (CA-3.4, lista vacía); no
  dice nada de la inexistente. Responder igual es lo más simple. El desempate hace estable el
  orden, porque la spec admite tramos superpuestos (FR-007).
- **Alternativas**: 404 para la ruta inexistente (otra consulta y otra respuesta que la spec no
  pide).

## R-17. Migraciones y arranque desde cero

- **Decisión**: migraciones de EF Core en `Tramos.Infrastructure` (`Persistencia/Migraciones`),
  generadas con la herramienta local `dotnet-ef` 10.0.12 declarada en `.config/dotnet-tools.json`
  (como indica el comentario de `Directory.Packages.props`). `Microsoft.EntityFrameworkCore.Design`
  se referencia en Infrastructure con `PrivateAssets="all"` y una fábrica de diseño
  (`IDesignTimeDbContextFactory`), para no depender del arranque de la WebAPI. La primera migración
  declara la extensión `postgis`, las tablas, el índice único y la clave foránea. La WebAPI aplica
  las migraciones al arrancar si `BaseDeDatos:AplicarMigraciones` es `true`. Ese valor se activa
  **sólo** con la variable `BaseDeDatos__AplicarMigraciones=true` del servicio `api` de
  `compose.yaml`; ningún `appsettings*.json` lo define y por defecto es `false`. Con eso
  `docker compose up` levanta todo desde cero (IX), y las pruebas (que corren la API en proceso en
  `Development`) no intentan migrar al arrancar: cada fijación migra su propia base (R-02).
- **Razón**: un solo comando, sin pasos manuales sobre la base (V y IX).
- **Alternativas**: un contenedor aparte con el *bundle* de migraciones (otra imagen que mantener).
- **PostGIS sin geometría**: la geometría está fuera de alcance; no se agrega el plugin
  NetTopologySuite de Npgsql ni columnas espaciales. La extensión se declara igual para que el
  esquema corra sobre la misma base que producción.

## R-18. Contenedores

- **Decisión**: `compose.yaml` en la raíz con tres servicios: `db` (`postgis/postgis:18-3.7`, con
  `healthcheck` `pg_isready`), `api` y `panel`, cada uno con su `Dockerfile` multietapa
  (`mcr.microsoft.com/dotnet/sdk` para compilar y `mcr.microsoft.com/dotnet/aspnet` para correr,
  con etiqueta fija de la línea 10.0 que corresponda al SDK de `global.json`) **(a verificar al
  implementar: la etiqueta exacta)**. `api` espera a que `db` esté sana.
- **Razón**: IX exige base, API y panel en contenedores, versiones fijas y un solo comando.
- **Licencias**: imágenes de .NET (MIT), PostgreSQL (licencia PostgreSQL), PostGIS (GPL-2.0):
  todas reconocidas por la OSI (I).

## R-19. Trazabilidad de las pruebas a los criterios

- **Decisión**: cada prueba que cubre un criterio lleva su identificador al principio del nombre
  del método (`CA_2_8_Codigo_repetido_se_rechaza_con_422`) y la categoría NUnit `Unitaria` o
  `Integracion`. La tabla de cobertura está en [plan.md](plan.md#cobertura-de-criterios).
- **Razón**: FR-013 pide nombrar el criterio; con el prefijo, `dotnet test --filter
  "Name~CA_2_8"` encuentra la prueba y la salida de la corrida muestra el criterio.
- **Alternativas**: `[Property("CA", ...)]` (no se ve en la salida por defecto).

## R-20. Pruebas unitarias de Application sin base

- **Decisión**: las pruebas unitarias del caso de uso usan **dobles de los puertos**
  (`IRepositorioDeTramos`, `IRepositorioDeRutas`) escritos a mano en el proyecto de pruebas.
- **Razón**: FR-014 exige probar las reglas sin base. Un doble de un puerto no es «una base en
  memoria»: no reemplaza a la base en ninguna prueba de integración, y todo lo que depende de lo
  guardado (ruta existente, código único, concurrencia) se vuelve a probar contra PostGIS real.
- **Alternativas**: EF Core InMemory o SQLite (prohibidos).

## R-21. Pruebas del panel

- **Decisión**: no se agrega un proyecto de pruebas del panel en esta funcionalidad. Los criterios
  son de la API y del dominio; el panel no tiene reglas propias y se verifica con la demostración
  del [quickstart](quickstart.md) (constitución VIII: «una prueba o una demostración»).
- **Razón**: un proyecto de producción o de pruebas nuevo requiere justificación; ningún
  criterio la da.
- **Alternativas**: bUnit (fijado en el `.props`, pero arrastra el conflicto NU1605 anotado ahí).

## R-22. La prueba que falla bloquea la integración (FR-016)

- **Decisión**: la integración continua queda **fuera de esta funcionalidad**. El bloqueo sale de
  dos cosas que ya existen: `dotnet test EJ-N1.11-Esqueleto.slnx` termina con error si alguna
  prueba falla (incluidas las de integración sin `TRAMOS_PRUEBAS_DB`, R-01), y la revisión de un
  compañero verifica la definición de terminado de la constitución, que dice «un cambio que no
  cumple alguna no se integra».
- **Razón**: un flujo de GitHub Actions corre en un servicio que no es de código abierto, en
  tensión con el principio I; la revisión ya es obligatoria y alcanza para cumplir FR-016.
- **Alternativas**: GitHub Actions `.github/workflows/pruebas.yml` (descartado por el principio
  I); un servidor de integración continua de código abierto (queda para una funcionalidad
  propia).

## R-23. Mapeo entre capas

- **Decisión**: mapeo a mano (un método por dirección) entre `Tramo` y `TramoRespuesta`.
- **Razón**: son cinco campos; Riok.Mapperly (fijado) no ahorra código acá.

## R-24. Consulta de un tramo por su código (cambio de intención, FR-021)

- **Decisión**: `GET /tramos/codigo/{codigo}` (operación `ConsultarTramoPorCodigo`, política
  `PuedeConsultar`). `ConsultarTramos.ObtenerPorCodigoAsync(string?)` normaliza y valida con
  `CodigoDeTramo.TryCrear`, el mismo objeto valor del alta; si el formato no es válido devuelve
  nulo **sin consultar el repositorio**, y si es válido busca con
  `IRepositorioDeTramos.ObtenerPorCodigoAsync(CodigoDeTramo)`, que usa el índice
  `ux_tramos_codigo` ya existente. Nulo → 404 `ProblemDetails`. Sin migración nueva. Sólo API: el
  panel no suma pantalla en este cambio.
- **Razón**: la normalización y el formato son reglas del centro (constitución III); reutilizar
  `CodigoDeTramo` evita repetirlas en la API. Un código inválido no puede tener tramo, así que
  responder 404 como al código sin tramo es lo que pide la spec (CA-3.8) y ahorra una consulta.
  Un segmento propio (`/codigo/`) no compite con `/tramos/{id:guid}` y deja la ruta legible. El
  pedido viene del alta de un bacheo (E2), que usa la API; la spec no pide pantalla.
- **Alternativas**: `GET /tramos/{codigo}` desambiguado por la restricción `guid` (funciona, pero
  un mismo segmento con dos significados confunde en el contrato); `GET /tramos?codigo=` (una
  lista para un resultado único y otra semántica para el 404); 400/422 para el código inválido
  (la spec lo descarta); una página del panel (no pedida, queda para cuando haga falta).
