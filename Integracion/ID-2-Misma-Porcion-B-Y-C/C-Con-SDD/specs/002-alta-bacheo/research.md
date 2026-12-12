# Research: Alta de bacheo sobre un tramo

**Feature**: `002-alta-bacheo` | **Fecha**: 2026-12-09 | **Plan**: [plan.md](plan.md)

Sin interfaz interactiva: donde la spec, la constitución o el pedido no fijan una decisión, se
toma **la más simple que cumple la constitución** y se anota acá. Cada entrada sigue el formato
*Decisión / Razón / Alternativas*. Las marcadas **(a verificar al implementar)** dependen de un
comportamiento de librería que no se puede medir sin construir.

Esta funcionalidad se construye sobre `001-alta-tramo`: lo que allí se decidió (sus R-01 a R-24)
sigue valiendo y no se repite. Para no confundir numeraciones, acá se cita como «001 R-xx».

---

## Pila (fijada por el pedido y la constitución, sin cambios)

C# sobre .NET 10 (SDK `10.0.403` de `global.json`), ASP.NET Core Web API con OpenAPI
(`Microsoft.AspNetCore.OpenApi` 10.0.16, Scalar 3.4.4, JwtBearer 10.0.16), EF Core 10.0.12 con
Npgsql 10.0.3 sobre PostgreSQL con PostGIS (`postgis/postgis:18-3.7`), NUnit 4.3.2 con
`Microsoft.AspNetCore.Mvc.Testing` 10.0.11. Todos los paquetes salen de `Directory.Packages.props`;
**esta funcionalidad no agrega ninguna fila ni ningún `PackageReference`**: todo lo que usa ya lo
referencian los proyectos de la 001. Tampoco agrega proyectos.

---

## R-01. Base para las pruebas de integración

- **Decisión**: la misma de 001 R-01 y R-02. Las pruebas de integración usan la base PostGIS
  **ya levantada** (servicio `db` de `compose.yaml`), con la cadena de `TRAMOS_PRUEBAS_DB`; cada
  proyecto usa su propia base (`<db>_infrastructure`, `<db>_webapi`), que su `[SetUpFixture]`
  borra, crea y migra. Sin Testcontainers y sin base en memoria ni sustituto. Las pruebas nuevas
  van en los espacios de nombres hijos que ya tienen la fijación
  (`Tramos.Infrastructure.Tests.Persistencia` y `Tramos.WebAPI.Tests.Integracion`).
- **Cambio obligado en las fijaciones existentes**: `VaciarAsync` pasa de
  `TRUNCATE tramos, rutas` a `TRUNCATE bacheos, tramos, rutas` en `BaseDePruebas` y en
  `FabricaDeLaApi`. Con la clave foránea de `bacheos` a `tramos` (R-05), PostgreSQL rechaza
  truncar `tramos` sin truncar también la tabla que la referencia.
- **Razón**: lo pide el usuario y cumple la constitución VI y FR-022 («la misma base que usa el
  sistema, levantada para la prueba»). Reutilizar las fijaciones mantiene un único comando
  (`dotnet test EJ-N1.11-Esqueleto.slnx`, FR-020).
- **Alternativas**: `TRUNCATE ... CASCADE` (vaciaría `bacheos` igual, pero de forma implícita:
  se prefiere nombrar la tabla); fijaciones nuevas para el bacheo (dos fijaciones de un mismo
  espacio de nombres recrearían la misma base).

## R-02. Dónde vive cada validación: forma (400) y reglas (422)

- **Decisión**: como en 001 R-03.
  - **Domain** (`Bacheo`, `EstadoDeBacheo`): las reglas del bacheo (progresiva dentro del tramo y
    su precisión, área positiva y su máximo, estado inicial, transición `Detectado → Reparado`,
    corrección del área).
  - **Application**: la forma de los pedidos (`ValidadorDeFormaDeBacheo`: datos obligatorios y
    decimales del área), los casos de uso y las reglas que dependen de lo guardado (el tramo
    existe).
  - **WebAPI**: sólo traduce el resultado del caso de uso (201/200, 400, 404, 422).
- **Orden en la corrección y en el marcado reparado**: forma (400) → existencia del bacheo (404)
  → reglas (422). La spec no fija qué gana entre 400 y 404; la forma se decide sin base y es lo
  más barato, como en el alta. Marcar reparado no tiene cuerpo, así que no tiene paso de forma.
- **Razón**: constitución III (reglas una sola vez en el centro) y FR-021 (forma y reglas con
  pruebas unitarias sin base ni pantalla).
- **Alternativas**: validación de ASP.NET Core en los DTO (duplica reglas fuera del centro, 001 R-03).

## R-03. Precisión del área (400) y de la progresiva (422)

- **Decisión**:
  - **Área**: «más de dos decimales» es forma (400, FR-004, CA-2.6). La comprobación vive una
    sola vez en el Domain, `Bacheo.AreaTienePrecisionAdmitida(decimal)` (`valor % 0.01m == 0`,
    por el valor y no por `decimal.Scale`, como 001 R-06), y la usa el validador de forma de
    Application. Además, `Bacheo.Crear` y `Bacheo.CorregirArea` la exigen como **precondición**:
    si se las llama con más de dos decimales lanzan `ArgumentException` (error de programación;
    en la práctica la forma lo frena antes).
  - **Progresiva**: «más de tres decimales» es regla (422, CA-2.4), igual que en el tramo
    (`valor % 0.001m != 0`).
- **Razón**: la spec clasifica distinto las dos precisiones (3.ª vuelta de clarificación). La
  precondición en el Domain protege el invariante aunque alguien salte la forma: la columna
  `numeric(9,2)` **redondearía en silencio** 3,755 a 3,76 en vez de rechazarlo.
- **Alternativas**: dejar la precisión del área sólo en Application (el Domain podría crear un
  bacheo que la base guarde redondeado); tratarla como motivo de regla del Domain (daría 422,
  contra la spec).

## R-04. Tramo inexistente, código inválido y todos los motivos juntos

- **Decisión**: el código del tramo se normaliza y valida con `CodigoDeTramo.TryCrear` del
  Domain (001 R-05). Si el formato no es válido, **no se consulta** el repositorio. Si es válido,
  se busca con `IRepositorioDeTramos.ObtenerPorCodigoAsync` (de la 001, usa `ux_tramos_codigo`).
  En los dos casos sin tramo el motivo es el mismo: campo `codigoTramo`, «El tramo X no existe.»,
  con X el código normalizado (CA-2.2).
  - Con tramo: `Bacheo.Crear(tramo, progresiva, area)` junta todos los motivos del Domain.
  - Sin tramo: las reglas de la progresiva no se pueden evaluar (dependen de las progresivas del
    tramo), pero las del área sí (`Bacheo.ValidarArea`), y se informan junto con el motivo del
    tramo (CA-2.8: todos los motivos de las reglas juntos).
- **Razón**: misma normalización que el alta del tramo (FR-002) sin repetirla; un código inválido
  no puede tener tramo, así que el motivo es el mismo y se ahorra una consulta.
- **Alternativas**: un motivo de formato aparte para `RX12` (la spec pide «el tramo no existe»
  para los dos).

## R-05. Relación del bacheo con su tramo: clave foránea por código

- **Decisión**: `bacheos.tramo_codigo varchar(10) NOT NULL` con clave foránea
  `fk_bacheos_tramos` → `tramos(codigo)`. Para que EF Core la modele, el código del tramo pasa a
  ser **clave alternativa**: en `TramoConfiguracion`, `HasIndex(t => t.Codigo).IsUnique()` se
  reemplaza por `HasAlternateKey(t => t.Codigo).HasName("ux_tramos_codigo")`. La migración
  cambia el índice único por una restricción única **con el mismo nombre**: la unicidad, el
  índice que la respalda y el `ConstraintName` del error `23505` que atrapa
  `RepositorioDeTramos` (001 R-07) quedan iguales, y `UnicidadDelCodigoTests` lo sigue probando
  **(a verificar al implementar: que `dotnet-ef` genere `DropIndex` + `AddUniqueConstraint` con
  ese nombre)**.
- **Razón**: el bacheo nombra al tramo por su código en el alta, la consulta y el inventario
  (FR-002, FR-016, FR-017). Guardar el código evita un *join* para cada respuesta y deja la
  entidad del Domain con un valor (`CodigoDeTramo`) en vez de una navegación. El código de un
  tramo no cambia (no hay modificación ni baja de tramos), y la clave foránea garantiza en la
  base que no haya bacheos sobre tramos inexistentes (SC-004). Es una regla que vive en la base:
  queda en la migración y con prueba de integración (constitución V).
- **Alternativas**: `tramo_id uuid` → `tramos(id)` (obliga a un *join* o a una navegación en el
  Domain para mostrar el código; una navegación a un `Tramo` leído sin seguimiento haría que EF
  intente insertarlo otra vez); guardar los dos (redundante).
- **Desvío respecto de la spec**: la spec dice que esta funcionalidad no modifica el tramo. La
  entidad `Tramo` y su comportamiento no cambian; sólo cambia cómo se declara en la base la
  unicidad que ya existía, con el mismo nombre y el mismo efecto.

- **Verificado al implementar**: `dotnet ef migrations add Bacheos` generó `DropIndex("ux_tramos_codigo")` +
  `AddUniqueConstraint("ux_tramos_codigo", "tramos", "codigo")`, con el mismo nombre y sin corrección a mano.
  `UnicidadDelCodigoTests` de la 001 sigue en verde.

## R-06. Identificador del bacheo

- **Decisión**: `Guid` versión 7 generado en `Bacheo.Crear`, columna `uuid`, como 001 R-09.
- **Razón**: misma razón que el tramo; además las rutas `/bacheos/{id:guid}` siguen el patrón
  de `/tramos/{id:guid}`.

## R-07. Fecha y autor del alta y de la última modificación (constitución VII, FR-012)

- **Decisión**: se extiende el **mismo** `RegistroDeEscrituraInterceptor` de Infrastructure; sigue
  siendo el único punto que asigna fecha y autor.
  - Nueva marca `TieneRegistroDeModificacion()` (junto a `TieneRegistroDeEscritura()`, en
    `RegistroDeEscritura`), que agrega las propiedades sombra `FechaModificacion`
    (`fecha_modificacion timestamptz NULL`) y `AutorModificacion`
    (`autor_modificacion varchar(200) NULL`).
  - Entradas `Added` de tipos con registro de escritura → `fecha_alta`, `autor_alta` (como hoy);
    la modificación queda **nula** (CA-1.2, CA-3.1: no repite la del alta).
  - Entradas `Modified` de tipos con registro de modificación → `fecha_modificacion` y
    `autor_modificacion`; la fecha y el autor del alta no se tocan (CA-4.2, CA-5.2).
  - Una entrada `Modified` de un tipo con registro de escritura **sin** registro de
    modificación (hoy, el tramo, que no tiene modificación) hace lanzar al interceptor: no hay
    escritura sin registro.
  - El interceptor llama a `ChangeTracker.DetectChanges()` antes de recorrer las entradas, porque
    el cambio de área o de estado se hace en propiedades de la entidad seguida y EF puede no
    haberlo detectado cuando dispara `SavingChanges` **(a verificar al implementar)**.
  - Sin usuario identificado, lanza (como hoy). Un pedido rechazado no llega a `SaveChanges`, así
    que no cambia nada (FR-012). No se guardan los valores anteriores.
- **Verificado al implementar**: con `DetectChanges()` el interceptor ve como `Modified` la entrada del bacheo
  cambiado por `CorregirArea` y `MarcarReparado` (`RegistroDeModificacionTests`, CA-4.2, CA-5.2). Dos ajustes que
  surgieron: (1) la fecha se trunca a microsegundos en el interceptor, porque `timestamptz` no guarda más y si no la
  respuesta del alta o de la modificación mostraría una fecha distinta de la que devuelve la consulta; (2) si una
  modificación aceptada deja el mismo valor (corregir 3,75 por 3,75), `RepositorioDeBacheos` marca la entrada como
  `Modified` para que también quede registrada.
- **Razón**: VII pide un único punto común a toda escritura; la 001 lo dejó preparado («la futura
  modificación o baja usa el mismo interceptor», 001 R-10). Una marca aparte evita agregar
  columnas de modificación a `tramos`, que no se modifican en ninguna funcionalidad todavía.
- **Alternativas**: asignar la modificación en cada caso de uso (se repetiría y rompe VII);
  columnas de modificación también en `tramos` (cambio de esquema sin uso).

## R-08. Cómo llegan la fecha y el autor a la consulta

- **Decisión**: el Domain no carga fecha ni autor (001 R-10). Application define un modelo de
  lectura, `FichaDeBacheo(Bacheo Bacheo, DateTimeOffset FechaAlta, string AutorAlta,
  DateTimeOffset? FechaModificacion, string? AutorModificacion)`. El repositorio la arma leyendo
  las propiedades sombra (`EF.Property<T>` en las consultas; la entrada del contexto tras
  guardar), y los casos de uso devuelven fichas. La WebAPI mapea la ficha a `BacheoRespuesta`.
- **Razón**: a diferencia del tramo, la consulta del bacheo muestra fecha y autor (FR-017). Un
  modelo de lectura los muestra sin darle al Domain datos que nunca valida y sin abrir un segundo
  lugar donde asignarlos.
- **Alternativas**: propiedades en la entidad con *setter* privado que llena EF (el Domain
  cargaría datos de auditoría y podría tentarse a asignarlos); una segunda consulta SQL en la
  WebAPI (lógica de persistencia fuera de Infrastructure).

## R-09. Modificaciones simultáneas: bloqueo de la fila (FR-011, CA-5.4)

- **Decisión**: las dos modificaciones (corregir el área y marcar reparado) pasan por un único
  método del puerto, `IRepositorioDeBacheos.ModificarAsync(Guid id, Func<Bacheo,
  IReadOnlyList<MotivoDeRechazo>> cambio)`. Infrastructure abre una transacción, **bloquea la
  fila** con `SELECT id FROM bacheos WHERE id = @id FOR UPDATE`, lee el bacheo con seguimiento,
  aplica el cambio del Domain y, si no hay motivos, guarda (el interceptor pone fecha y autor) y
  confirma; si hay motivos, revierte. Devuelve `NoEncontrado`, `Rechazado(motivos)` o
  `Modificado(ficha)`.
- **Cómo cumple CA-5.4**: el segundo pedido espera el bloqueo; al obtenerlo, su lectura (nueva
  sentencia en `READ COMMITTED`) ya ve el bacheo `Reparado` y el Domain lo rechaza: exactamente
  uno se acepta, el otro recibe 422 «ya está reparado».
- **Razón**: es la regla de la base que garantiza FR-011, sin reintentos ni respuestas nuevas
  (409) que la spec no define; sirve igual para la corrección. La regla sigue en el Domain: el
  repositorio sólo da la exclusión y la transacción.
- **Alternativas**: concurrencia optimista con `xmin` (obliga a reintentar y a decidir qué
  responder cuando se agotan los reintentos); `ExecuteUpdate ... WHERE estado = 'Detectado'`
  (no pasa por `SaveChanges`, así que **saltea el interceptor** y rompe VII, y deja la regla en
  SQL); transacción serializable (también obliga a reintentar).
- **Prueba**: integración en Infrastructure (dos contextos marcan reparado a la vez: uno
  `Modificado`, otro `Rechazado`) y en WebAPI (dos `POST` en paralelo: un 200 y un 422).
- **Verificado al implementar**: `SELECT id AS "Value" FROM bacheos WHERE id = @id FOR UPDATE` con
  `Database.SqlQuery<Guid>` dentro de `BeginTransactionAsync` bloquea la fila hasta el `Commit`/`Rollback`. La prueba
  de Infrastructure demora 200 ms el cambio del Domain para que el segundo pedido llegue mientras el primero tiene
  la fila: sin el bloqueo, los dos leerían `Detectado` y la prueba fallaría. Pasó en todas las corridas.

## R-10. Puntos de la API

- **Decisión** (Minimal APIs con `TypedResults`, como 001 R-15):

  | Método y ruta                           | Operación                   | Política        | Respuestas              |
  |-----------------------------------------|-----------------------------|-----------------|-------------------------|
  | `POST /bacheos`                         | `DarDeAltaBacheo`           | `PuedeCargar`   | 201, 400, 401, 403, 422 |
  | `GET /bacheos/{id:guid}`                | `ConsultarBacheo`           | `PuedeConsultar`| 200, 401, 404           |
  | `GET /tramos/codigo/{codigo}/bacheos`   | `ConsultarBacheosDeTramo`   | `PuedeConsultar`| 200, 401, 404           |
  | `PUT /bacheos/{id:guid}/area`           | `CorregirAreaDeBacheo`      | `PuedeCargar`   | 200, 400, 401, 403, 404, 422 |
  | `POST /bacheos/{id:guid}/reparacion`    | `MarcarBacheoReparado`      | `PuedeCargar`   | 200, 401, 403, 404, 422 |

- **Razón**: el alta nombra el tramo en el cuerpo, porque que falte el código es un error de
  forma (400, FR-002) y no una ruta inexistente. El inventario cuelga de la consulta del tramo
  por código de la 001 (`/tramos/codigo/{codigo}`, 001 R-24). Corregir el área reemplaza un
  único valor: `PUT` sobre ese recurso. Marcar reparado es una acción sin datos (FR-010): un
  `POST` sin cuerpo a un recurso propio, que no deja al cliente elegir el estado.
- **Alternativas**: `PATCH /bacheos/{id}` con `{ estado }` (el cliente podría pedir volver a
  `Detectado`, que no se admite, y mezcla dos operaciones con reglas distintas);
  `POST /tramos/codigo/{codigo}/bacheos` (el código faltante sería 404/405 y no el 400 que pide
  la spec); controladores MVC (más código).

## R-11. Respuesta del bacheo

- **Decisión**: `BacheoRespuesta` (Contracts) con exactamente nueve propiedades: `id`,
  `codigoTramo`, `progresiva`, `area`, `estado`, `fechaAlta`, `autorAlta`, `fechaModificacion`,
  `autorModificacion`. Las dos últimas son `null` mientras el bacheo no se modifique (se
  serializan como `null`, no se omiten). `estado` es texto (`Detectado` / `Reparado`) y el
  documento OpenAPI declara su `enum` con un transformador que toma los valores del Domain, como
  la superficie (001 R-13). La misma respuesta sale del alta (201), la corrección y el marcado
  reparado (200), la consulta y cada elemento del inventario.
- **Razón**: FR-017 / CA-3.1 fijan los datos y «ningún otro»; devolver el bacheo en el 201 y los
  200 deja ver el resultado sin otra consulta (FR-019).
- **Alternativas**: omitir los nulos (la forma de la respuesta cambiaría según el estado del
  bacheo); una lista de estados en Contracts (no hay panel que la use en esta versión).

## R-12. Orden del inventario

- **Decisión**: `progresiva` ascendente, luego `fecha_alta` ascendente y, en empate, `id`.
- **Razón**: FR-016 pide «a igual progresiva, por orden de alta»; `fecha_alta` es exactamente eso
  (la asigna el servidor, con microsegundos). El `id` (Guid v7) sólo desempata altas en el mismo
  microsegundo, para que el orden sea estable.
- **Alternativas**: sólo el `id` v7 (dentro del mismo milisegundo su orden es aleatorio); una
  columna de número de alta (otra secuencia para el mismo dato).

## R-13. Inventario de un tramo sin bacheos o inexistente

- **Decisión**: `ConsultarBacheos.ListarDeTramoAsync(string? codigo)` normaliza con
  `CodigoDeTramo.TryCrear`; formato inválido → nulo sin consultar; formato válido → si el tramo no
  existe (`IRepositorioDeTramos.ExisteCodigoAsync`, de la 001) nulo; si existe, la lista (vacía
  si no tiene bacheos). Nulo → 404.
- **Razón**: la spec distingue tramo sin bacheos (lista vacía, CA-3.4) de tramo inexistente (404,
  CA-3.5), a diferencia de la ruta inexistente de la 001 (001 R-16).

## R-14. Mensajes de rechazo y formato de los números

- **Decisión**: campos (como en el JSON): `codigoTramo`, `progresiva`, `area`, `estado`, en una
  clase `CamposDelBacheo` del Domain (la `Campos` de la 001 queda para el tramo). Mensajes en
  [data-model.md](data-model.md). Los números dentro de un mensaje (progresivas del tramo) se
  escriben con coma decimal usando un `NumberFormatInfo` propio con `NumberDecimalSeparator = ","`
  y formato `0.000`, no una cultura (`es-AR`).
- **Razón**: SC-005 pide que el mensaje diga qué corregir; CA-2.3 pide informar las progresivas
  del tramo. Un `NumberFormatInfo` propio da el mismo texto aunque el contenedor corra con
  globalización invariante, donde una cultura podría no estar disponible.
- **Alternativas**: `CultureInfo.GetCultureInfo("es-AR")` (depende de ICU en la imagen).

## R-15. Permisos

- **Decisión**: las políticas de la 001 (001 R-11): `PuedeCargar` (rol `carga`) para el alta, la
  corrección y el marcado reparado; `PuedeConsultar` (`carga` o `consulta`) para la consulta y el
  inventario. Sin token → 401, sin el rol → 403, antes de leer el cuerpo y de tocar la base.
- **Razón**: FR-013 y FR-018 son la misma regla de permisos de la 001; el autor es el `sub` del
  token (FR-012: «el nombre de la cuenta»).

## R-16. Campos que el cliente no puede informar

- **Decisión**: `AltaDeBacheoPedido` tiene sólo `codigoTramo`, `progresiva` y `area`;
  `CorreccionDeAreaPedido`, sólo `area`; marcar reparado no lee cuerpo. Un `estado`, `fechaAlta`,
  `autorAlta`, `fechaModificacion`, `autorModificacion`, `id` o una fecha de reparación que
  vengan en el JSON se descartan al deserializar (CA-1.2, CA-1.4, CA-4.2, CA-5.2).
- **Razón**: lo que no está en el contrato no puede llegar al caso de uso; es lo mismo que hizo
  la 001 con la fecha y el autor.

## R-17. Migración y arranque desde cero

- **Decisión**: una migración nueva, `Bacheos`, generada con la herramienta local `dotnet-ef`
  (001 R-17): crea la tabla `bacheos` con su clave primaria, la clave foránea, el índice de
  inventario y las columnas de registro, y cambia `ux_tramos_codigo` de índice a restricción
  única (R-05). `docker compose up` la aplica al arrancar como a la inicial. **Sin restricciones
  `CHECK`**: el área positiva, su máximo y la progresiva dentro del tramo son reglas del Domain
  (la última ni siquiera se puede expresar como `CHECK` de una fila); la columna `numeric(9,2)`
  igual impide guardar más de 9.999.999,99.
- **Razón**: esquema versionado sin cambios a mano (V); un solo comando (IX).
- **Alternativas**: `CHECK (area > 0)` (una segunda copia de una regla que ya garantiza el Domain;
  se puede sumar en otra funcionalidad si aparece una escritura que no pase por él).

## R-18. Trazabilidad de las pruebas a los criterios

- **Decisión**: como 001 R-19: el identificador del criterio al principio del nombre del método
  (`CA_5_4_Dos_reparaciones_simultaneas_dejan_un_200_y_un_422`) y la categoría `Unitaria` o
  `Integracion`. La tabla de cobertura está en [plan.md](plan.md#cobertura-de-criterios).
  `dotnet test --filter "Name~CA_5_4"` encuentra la prueba (FR-020).

## R-19. Pruebas unitarias sin base: dobles de puertos

- **Decisión**: como 001 R-20. `RepositorioDeBacheosFalso` escrito a mano en
  `Application.Tests/Tramos/Dobles` (junto a los de la 001); su `ModificarAsync` aplica el cambio del Domain en memoria. Se
  reutiliza `RepositorioDeTramosFalso` para el tramo. Todo lo que depende de lo guardado
  (tramo que existe, orden, concurrencia, fecha y autor) se vuelve a probar contra PostGIS real.
- **Razón**: FR-021 pide unitarias sin base; un doble de un puerto no reemplaza la base en ninguna
  prueba de integración.

## R-20. Contrato OpenAPI

- **Decisión**: [contracts/openapi.yaml](contracts/openapi.yaml) describe **sólo lo que suma**
  esta funcionalidad (cinco puntos y sus esquemas); el documento real sigue siendo uno
  (`/openapi/v1.json`) y contiene los puntos de las dos. `ContratoOpenApiTests` suma un caso por
  punto nuevo (rutas, `operationId` y respuestas), que las de error de escritura sean
  `application/problem+json`, que `BacheoRespuesta` tenga sólo los nueve datos y que `estado`
  declare el `enum` del Domain.
- **Razón**: constitución IV: todo punto en OpenAPI con entradas, salidas y errores.

## R-21. Panel

- **Decisión**: el panel no cambia (FR-013: «sólo la API»). Sin proyecto de pruebas del panel.
- **Razón**: constitución IV: la pantalla va después de la regla y de la API; la spec la deja para
  una funcionalidad posterior.

## R-22. La prueba que falla bloquea la integración (FR-023)

- **Decisión**: como 001 R-22. `dotnet test EJ-N1.11-Esqueleto.slnx` sale con error si alguna
  prueba falla (incluidas las de integración sin `TRAMOS_PRUEBAS_DB`, que fallan y no se
  saltean), y la revisión de la definición de terminado no integra el cambio. Las pruebas de la
  001 se corren en el mismo comando y deben seguir en verde. Sin integración continua.

## R-23. Mapeo y forma de los errores

- **Decisión**: mapeo a mano `FichaDeBacheo → BacheoRespuesta` (`MapeoDeBacheos`, como 001 R-23).
  400 y 422 con `ValidationProblemDetails` agrupado por campo (001 R-14), reutilizando el
  `Rechazo` de `TramosEndpoints` (pasa de `private` a `internal`); 404 con `ProblemDetails`.
  Títulos: «El pedido está mal formado.» (el de la 001), «El bacheo no cumple las reglas.»

## R-24. La solución de ID-2C suma la spec

- **Decisión**: `ID-2C-Con-SDD.slnx` suma una carpeta `/specs/002-alta-bacheo/` con los archivos
  de esta spec (como tiene la 001). `EJ-N1.11-Esqueleto.slnx` no cambia: no hay proyectos nuevos.
