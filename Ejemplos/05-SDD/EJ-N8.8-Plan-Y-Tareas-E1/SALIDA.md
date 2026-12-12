# SALIDA · EJ-N8.8

**Fecha:** 2026-12-09. **Herramientas:** Spec Kit 1.4.9 (el repo de EJ-N8.7); Claude Code 2.1.310, modelo `claude-opus-5-5`, **sin interfaz interactiva** (`claude -p`). Ninguno de estos pasos compila ni corre código: son documentos. Los datos del caso son ILUSTRATIVOS.

**Partida:** el repositorio de EJ-N8.7, después de la primera vuelta de clarify. Un commit por paso; esta carpeta es el repositorio después del último, sin `.git`. Cada sesión entera, pasada a texto, está en `sesiones/`; acá van la consigna literal, el informe final del agente, literal, y lo que cambió.

**Cómo lo corre el lector:** en Claude Code, desde la raíz del repo, cada comando con su texto: `/speckit-clarify …`, `/speckit-plan …`, `/speckit-checklist …`, `/speckit-tasks …` y `/speckit-analyze …`. Con una sesión interactiva, contesta las preguntas cuando aparecen en lugar de escribirlas antes.

## 1. SK-3, segunda vuelta · `/speckit-clarify`

**Reloj:** 116 s. La primera vuelta (EJ-N8.7) dejó tres pendientes, una diferencia con la respuesta 10 y la respuesta 11 sin cargar, y el propio comando recomendó otra vuelta antes de planificar. Las respuestas nuevas (`respuestas-clarify-2.md`, ILUSTRATIVO) se escribieron antes de la sesión, desde la hoja de requisitos del caso, sin ver las preguntas.

**Consigna (literal):**

```text
/speckit-clarify Sin interfaz interactiva: no puedo contestarte en vivo. Es la segunda vuelta de clarify sobre esta spec. Las respuestas del practicante, escritas antes de esta sesión, están abajo, entre las líneas «---». Para cada pregunta que te hagas, tomá la respuesta de ese texto y registrala en la spec como pide el comando. Si un supuesto o un criterio de la spec contradice esas respuestas, tratalo como una pregunta más y aplicá la respuesta. Si una pregunta no tiene respuesta en el texto, no la contestes vos: dejala como pendiente en el informe final.
---
# Respuestas del practicante para la segunda vuelta de clarify (ILUSTRATIVO)

Escritas antes de correr /speckit-clarify por segunda vez, después de leer el informe de la primera vuelta y sin ver las preguntas nuevas. Salen de la hoja de requisitos del caso (la historia del alta del tramo, la de la consulta, el diccionario v1 y la matriz de permisos). Los datos son inventados.

1. **Código con formato inválido** (`RX12`, `RN9999004`). El formato del código es una regla del dominio: el alta se rechaza con 422 y el mensaje dice cuál es el formato esperado. Un código que falta, vacío o sólo con espacios, sigue siendo un dato obligatorio que falta: 400.
2. **Superficie fuera del catálogo** (`Asfalto`, `pavimentada`, ` Pavimentada`). La superficie la valida el contrato de la API: 400, con las superficies admitidas en el mensaje y sin guardar nada. Lo mismo si falta.
3. **Motivos de las dos clases en un mismo pedido.** Primero se valida la forma del pedido (el contrato): si falla, se responde 400 con todos los motivos de la forma y no se evalúan las reglas. Si la forma está bien, se evalúan las reglas y se responde 422 con todos los motivos de las reglas juntos.
4. **La consulta entra en esta funcionalidad** (la historia de consulta del caso): un tramo por su identificador, el que asigna el sistema al darlo de alta, y los tramos de una ruta, ordenados por progresiva de origen. Muestra el identificador, el código, la superficie como palabra del catálogo y las dos progresivas, y nada más: ni la fecha ni el autor (quedan guardados), ni la longitud. Un identificador que no existe responde «no encontrado» (404). Consultan el usuario de consulta y el de carga (200); uno sin identificar recibe 401. Esto reemplaza la respuesta 10 de la primera vuelta.
5. **Fuera de alcance:** la geometría, la baja, la modificación, los bacheos y el alta desde QGIS.
---
```

**El informe final del agente (literal):**

```markdown
Terminé la segunda vuelta de clarify. Hice 5 preguntas y las 5 tenían respuesta en tu texto, así que no inventé ninguna respuesta. No hay `.specify/extensions.yml`, así que no se corrió ningún hook, ni antes ni después. No hice commit.

**Spec actualizada:** `specs/001-alta-tramo/spec.md`

## Preguntas y respuestas aplicadas

| # | Pregunta | Respuesta (tu punto) | Qué contradecía de la spec |
|---|---|---|---|
| 1 | ¿Qué respuesta recibe un código con formato inválido, y cuál uno que falta? | 1: formato inválido 422 con el formato esperado; código que falta, vacío o sólo espacios 400 | CA-2.2 no decía qué código devolver |
| 2 | ¿Qué respuesta recibe una superficie fuera del catálogo o que falta? | 2: 400 en los dos casos, con las superficies admitidas en el mensaje | CA-2.3 sólo daba 400 cuando faltaba |
| 3 | ¿Qué se responde si un pedido tiene errores de forma y también viola reglas? | 3: primero la forma (400 con todos sus motivos, sin evaluar reglas); si la forma está bien, 422 con todos los motivos de reglas | CA-2.7 y FR-008 decían «todos los motivos» sin distinguir las dos clases |
| 4 | ¿Cómo se consulta, qué se muestra y quién consulta? | 4: por identificador y por ruta; sólo identificador, código, superficie y progresivas; 404 si el identificador no existe; 200 para usuarios de consulta y de carga, 401 sin identificar | La consulta era por código y mostraba ruta, fecha y autor (CA-3.1, CA-3.2, FR-011). CA-1.2 verificaba fecha y autor con la consulta. |
| 5 | ¿Qué queda fuera de alcance? | 5: geometría, baja, modificación, bacheos y alta desde QGIS | En los supuestos faltaban bacheos y QGIS |

**Secciones que toqué:**
- **Clarifications:** 5 viñetas nuevas en la sesión de hoy, que ya existía.
- **Historia 1:** el alta asigna un identificador. CA-1.2 ahora verifica fecha y autor en la base, no en la consulta.
- **Historia 2:** se reescribieron CA-2.1, CA-2.2, CA-2.3 y CA-2.7, y se agregó **CA-2.12** (errores de forma y de reglas en el mismo pedido).
- **Historia 3:** se reescribieron CA-3.1 a CA-3.3 y se agregaron **CA-3.5** y **CA-3.6** (permisos de la consulta).
- **Edge Cases**.
- **Requisitos funcionales:** cambios en FR-001, 002, 005, 008, 011, 012, 013, 014 y 018, y dos nuevos: **FR-019** (qué se muestra en la consulta) y **FR-020** (quién puede consultar).
- **Key Entities:** el tramo tiene identificador.
- **SC-001:** ahora cubre de CA-1.1 a CA-3.6.
- **Assumptions:** lo que queda fuera de alcance.

**Checklist de calidad:** queda en 13/16, sin cambios. No hay ítems que pasen a cumplirse ni regresiones. Siguen sin marcar:
- «No implementation details» y «No implementation details leak»: son la excepción deliberada de PostGIS y los códigos HTTP.
- «Requirements are testable and unambiguous»: queda sin marcar por los pendientes de abajo.

## Pendientes sin respuesta en tu texto (no los contesté)

1. **Cómo se entera la persona de carga del identificador.** ¿La respuesta 201 devuelve el identificador asignado, o el tramo completo? La consulta ahora es por identificador, así que sin esto no hay forma de consultar lo que se acaba de cargar.
2. **Consulta por una ruta que no existe.** ¿Responde 404 o una lista vacía? CA-3.4 sólo cubre una ruta que existe y no tiene tramos.
3. **Identificador con formato inválido en la consulta** (por ejemplo, letras donde se esperan números). ¿Responde 400 o 404?
4. **Clase de prueba de la validación de forma (400).** Dejé [U] en CA-2.1 y CA-2.3, y puse [I] en CA-2.12 porque recorre la API completa. Si el contrato se tiene que probar sólo a nivel de API en proceso, hay que reetiquetarlos.

## Cobertura

| Categoría | Estado |
|---|---|
| Alcance y comportamiento funcional | Resuelto |
| Lo que queda fuera de alcance | Resuelto |
| Roles y permisos | Resuelto (consulta) |
| Modelo de datos e identidad | Resuelto (identificador), con el pendiente 1 abierto |
| Recorridos del usuario y estados de error | Resuelto, con los pendientes 2 y 3 abiertos |
| Seguridad (autenticación y permisos) | Resuelto |
| Casos negativos | Resuelto |
| Concurrencia | Clear |
| Rendimiento y escala | Outstanding, de bajo impacto (SC-002 alcanza) |
| Observabilidad | Outstanding, de bajo impacto |
| Integraciones externas | Clear (QGIS quedó fuera de alcance) |
| Restricciones técnicas | Clear (las fija la constitución) |
| Terminología | Resuelto («progresiva de origen» = inicial) |
| Criterios de aceptación verificables | Resuelto, salvo el pendiente 4 |
| TODO y marcadores abiertos | Clear |

**Recomendación:** antes de `/speckit-plan`, conseguir las respuestas al pendiente 1 y, si se puede, al 2 y al 3. Cambian el contrato de la API y las pruebas de integración. Con esas respuestas, conviene correr una tercera vuelta de `/speckit-clarify`, o agregarlas a mano en la sesión de Clarifications. Después de eso, el siguiente paso es `/speckit-plan`.

Si querés, hago el commit como `SK-4: segunda vuelta de clarify (/speckit-clarify)`, siguiendo la serie de los anteriores.
```

**Lo que cambió:**

```text
$ git diff --stat a1e8052~1 a1e8052
 specs/001-alta-tramo/spec.md | 130 +++++++++++++++++++++++++++----------------
 1 file changed, 83 insertions(+), 47 deletions(-)
```

## 2. SK-4 · `/speckit-plan`

**Reloj:** 395 s. La consigna da la pila y una sola restricción de entorno: las pruebas de integración usan una base PostGIS ya levantada, por la variable `TRAMOS_PRUEBAS_DB`, sin Testcontainers.

**Consigna (literal):**

```text
/speckit-plan Sin interfaz interactiva: no puedo contestarte en vivo. Construimos sobre el esqueleto que ya está en el repositorio (`EJ-N1.11-Esqueleto.slnx`, con sus proyectos en `src/` y `tests/`), con la pila de la constitución: C# sobre .NET 10 (SDK de `global.json`), ASP.NET Core Web API con OpenAPI, EF Core 10 con Npgsql sobre PostgreSQL con PostGIS (imagen `postgis/postgis:18-3.7`), el panel Blazor del esqueleto y NUnit para las pruebas, como los proyectos de prueba que ya existen. Los paquetes salen sólo de `Directory.Packages.props`. Las pruebas de integración no levantan la base: usan una base PostGIS ya levantada, y toman su cadena de conexión de la variable de entorno `TRAMOS_PRUEBAS_DB`. No uses Testcontainers ni una base en memoria. Si te falta una decisión, elegí la más simple que cumpla la constitución y anotala en `research.md`.
```

**El informe final del agente (literal):**

```markdown
Terminé el plan del alta de tramo: plan, decisiones, modelo de datos, contrato de la API y guía de validación. La verificación contra la constitución pasa antes y después del diseño, sin violaciones y sin dudas abiertas. No hay hooks (`.specify/extensions.yml` no existe). Es sólo diseño: no compilé ni corrí nada.

**Rama de la funcionalidad:** `001-alta-tramo`. El repositorio sigue en `main`; no creé la rama ni hice commit.

**Archivos generados**, en `specs/001-alta-tramo/`:
- `plan.md`: incluye una tabla que asigna cada uno de los 23 criterios a su prueba.
- `research.md`: 23 decisiones (R-01 a R-23).
- `data-model.md`
- `contracts/openapi.yaml`
- `quickstart.md`

**Lo que fijé según tu pedido:**
- No se agregan proyectos ni filas a `Directory.Packages.props`. Todo lo que se usa ya estaba fijado.
- Las pruebas de integración usan una base ya levantada con `docker compose`, leen `TRAMOS_PRUEBAS_DB` y no usan Testcontainers ni una base en memoria.
- Si falta la variable, las pruebas fallan en vez de saltearse, para que ningún criterio quede sin verificar.

**Decisiones que tomé yo, porque nadie las había fijado** (todas en `research.md`):
- **Bases de prueba separadas (R-02):** `dotnet test` corre los proyectos de prueba en paralelo. Por eso cada proyecto de integración crea su propia base (`<db>_infrastructure`, `<db>_webapi`) y la recrea en cada corrida. El usuario de `TRAMOS_PRUEBAS_DB` necesita permiso para crear bases y la extensión `postgis`.
- **Validación en Application (R-03):** la forma del pedido (400) y las reglas (422) se validan en Application, no con atributos en los DTO. Así la API no tiene reglas propias y se pueden informar juntos, por ejemplo, «sin código» y «superficie inválida».
- **Autenticación (R-11, R-12):** tokens JWT firmados, con roles `carga` y `consulta`. El autor del alta sale del usuario del token.
  - Agregué `POST /desarrollo/tokens`, que existe sólo en el entorno de desarrollo, para obtener tokens en la demostración. Las pruebas firman sus propios tokens.
  - En el panel, la persona pega su token. Un sistema real de identidad queda fuera de alcance.
- **Ruta inexistente en la consulta (R-16):** devuelve una lista vacía, igual que una ruta sin tramos. La spec no decía qué hacer en ese caso.
- **Fecha y autor (R-10):** los asigna un único punto de la persistencia, como pide la constitución; el cliente no puede mandarlos.
- **Panel sin pruebas automáticas (R-21):** se verifica con la demostración del quickstart.

**Falta confirmar al implementar:**
- **Etiquetas de imagen (R-18):** las etiquetas exactas de las imágenes de .NET para los contenedores.
- **Versiones de las acciones (R-22):** las de GitHub Actions del flujo de CI.
- **Protección de la rama:** para que una prueba roja bloquee de verdad la integración, hay que configurarla en el repositorio remoto. No se hace desde el código.

El siguiente paso es `/speckit-tasks`.
```

**Lo que cambió:**

```text
$ git diff --stat 8fc4a1b~1 8fc4a1b
 specs/001-alta-tramo/contracts/openapi.yaml | 204 ++++++++++++++++++
 specs/001-alta-tramo/data-model.md          | 174 ++++++++++++++++
 specs/001-alta-tramo/plan.md                | 260 +++++++++++++++++++++++
 specs/001-alta-tramo/quickstart.md          | 116 +++++++++++
 specs/001-alta-tramo/research.md            | 307 ++++++++++++++++++++++++++++
 5 files changed, 1061 insertions(+)
```

## 3. SK-5 · `/speckit-checklist` (opcional)

**Reloj:** 85 s. Corrió a la vez que SK-6, cada una sobre sus propios archivos.

**Consigna (literal):**

```text
/speckit-checklist Sin interfaz interactiva: no puedo contestarte en vivo. Quiero una lista de control de los requisitos del alta y de la consulta de tramos, con foco en la API: los códigos de respuesta, los motivos de rechazo, los permisos y las pruebas que pide la spec. Es para mí, como autor, antes de pasar a las tareas. Profundidad estándar. Si necesitás elegir algo más, elegí lo más simple y decilo en el informe.
```

**El informe final del agente (literal):**

```markdown
Creé una lista de control nueva en `specs/001-alta-tramo/checklists/api.md`, con 35 ítems y todos sin marcar. Los ítems evalúan cómo está escrita la spec, no el código. Todos remiten a una sección de la spec o llevan una marca como `[Gap]`, `[Ambiguity]` o `[Conflict]`.

**Cómo quedó armada**
- **Temas, como pediste:** códigos de respuesta (CHK001–008), motivos de rechazo (CHK009–016), en qué orden se evalúan los rechazos (CHK017–018), permisos (CHK019–023), datos y orden de la consulta (CHK024–026) y pruebas que pide la spec (CHK027–035).
- **Profundidad:** estándar.
- **Para quién y cuándo:** para vos, como autor, antes de `/speckit-tasks`.

**Lo que elegí yo, por lo más simple**
- No te hice preguntas y tomé los valores por defecto.
- Nombre del archivo: `api.md`.
- Dejé fuera el panel como pantalla, la meta de usabilidad (SC-002), la infraestructura y el punto `/desarrollo/tokens`. El panel aparece una sola vez, en CHK022, porque los casos de borde de la spec lo mencionan al hablar de permisos.
- Usé el plan y el contrato OpenAPI sólo para encontrar decisiones que hoy están ahí y no en la spec. La nota final del archivo lo aclara.

**Lo que conviene mirar primero**
- **CHK027:** CA-2.1 a CA-2.7 piden un código 400 o 422, pero están marcados sólo como prueba unitaria, que no pasa por la API. Ninguna prueba exigida comprueba ese código para cada motivo; sólo CA-2.12 lo hace.
- **CHK001 y CHK034:** la spec no dice que las progresivas sean obligatorias, y ningún criterio cubre el 400 por progresiva faltante ni por JSON inválido.
- **CHK005:** cuando la ruta consultada no existe, el contrato devuelve una lista vacía; la spec sólo cubre la ruta que existe y no tiene tramos.
- **CHK017:** la spec no dice qué va primero, el 401/403 o el 400/422. Por ejemplo, un usuario de consulta que manda un pedido mal formado: ¿recibe 403 o 400?
- **CHK003:** ningún requisito dice que la respuesta 201 le devuelva el identificador a quien da de alta, y la consulta depende de ese identificador.
- **CHK031:** la spec pide «un único comando», pero el plan necesita la base levantada antes de correr las pruebas.

No hay archivo `.specify/extensions.yml`, así que no hubo hooks que correr.
```

**Lo que cambió:**

```text
$ git diff --stat 726f573~1 726f573
 specs/001-alta-tramo/checklists/api.md | 75 ++++++++++++++++++++++++++++++++++
 1 file changed, 75 insertions(+)
```

## 4. SK-6 · `/speckit-tasks`

**Reloj:** 337 s.

**Consigna (literal):**

```text
/speckit-tasks Sin interfaz interactiva: no puedo contestarte en vivo. La spec pide las pruebas: incluí las tareas de prueba de cada criterio de aceptación.
```

**El informe final del agente (literal):**

```markdown
Generé `tasks.md` en `specs/001-alta-tramo/tasks.md`, con 82 tareas. Los 23 criterios de aceptación, de CA-1.1 a CA-3.6, tienen cada uno al menos una tarea de prueba. Comprobé que todas las tareas siguen el formato pedido (casilla, número correlativo de T001 a T082, etiqueta de historia y ruta de archivo). No hay `.specify/extensions.yml`, así que no había hooks que correr, y no hice commit.

**Tareas por fase**

| Fase | Tareas | Cuántas |
|---|---|---|
| 1. Preparación (dotnet-ef, paquetes, servicio `db` en `compose.yaml`) | T001–T004 | 4 |
| 2. Base común (tipos del dominio, contexto de EF con el registro de fecha y autor, JWT con roles, OpenAPI, bases de prueba contra PostGIS) | T005–T023 | 19 |
| 3. US1: alta válida (P1) 🎯 | T024–T048 | 25 |
| 4. US2: rechazo de un tramo inválido (P1) | T049–T067 | 19 |
| 5. US3: consulta (P2) | T068–T077 | 10 |
| 6. Cierre (prueba del contrato OpenAPI, CI, trazabilidad, quickstart desde cero) | T078–T082 | 5 |

**Cómo están cubiertas las pruebas**
- Cada prueba lleva el criterio al principio del nombre (por ejemplo `CA_2_8_...`) y la categoría `Unitaria` o `Integracion`.
- Las pruebas unitarias están en Domain.Tests y Application.Tests, sin base de datos.
- Las de integración corren contra la base PostGIS indicada en `TRAMOS_PRUEBAS_DB`. Si falta esa variable, fallan en lugar de saltearse.
- En cada historia las pruebas se escriben primero y tienen que fallar. Antes de pasar al panel hay una tarea que exige ver en verde las pruebas de la API, como pide el principio IV de la constitución.

**Cómo se prueba cada historia por separado**
- **US1:** `--filter "Name~CA_1_"`. Un alta válida devuelve 201 y guarda el tramo con el código normalizado, la fecha del reloj del servidor y el autor del token. Un usuario de consulta recibe 403 y uno sin identificar 401, y en ningún caso queda guardado nada.
- **US2:** `--filter "Name~CA_2_"`. Primero se valida la forma del pedido (400) y después las reglas (422). Cada paso informa todos sus motivos juntos, ningún rechazo guarda nada y, de dos altas simultáneas con el mismo código, se acepta exactamente una.
- **US3:** `--filter "Name~CA_3_"`. Cada tramo se consulta con sus cinco datos y nada más, la lista de una ruta sale ordenada por progresiva de origen y las respuestas son 200, 401 o 404 según el caso.

**Tareas paralelizables:** 38 llevan `[P]`. US3 puede avanzar en paralelo con US2 una vez terminada US1. Comparten algunos archivos (el repositorio de tramos, los puntos de la API y el cliente del panel), así que esas tareas hay que coordinarlas.

**MVP sugerido:** US1 + US2. La spec dice que las reglas no pueden entregarse después del alta, y las dos historias son P1.

**Decisiones que tomé sin poder consultarte:**
- **Pruebas del alta en dos archivos:** el plan las juntaba en `AltaTests`. Las separé en `AltaTests` (US1) y `RechazoDelAltaTests` (US2) para que cada historia tenga su archivo. La tarea T080 actualiza la tabla de cobertura del plan.
- **Reglas repartidas entre US1 y US2:** `CodigoDeTramo`, `Tramo.Crear` y el validador de forma se crean en US1 sólo con el camino válido, y US2 les agrega las reglas de rechazo. Así cada prueba falla antes de que exista el código que la hace pasar.
- **Pruebas que no salen de un criterio:** sumé algunas para reglas que la constitución exige probar: el registro de fecha y autor, la clave foránea a rutas, `CodigoDeRuta`, `ConsultarTramos` y el documento OpenAPI comparado con `contracts/openapi.yaml`.
```

**Lo que cambió:**

```text
$ git diff --stat fc96545~1 fc96545
 specs/001-alta-tramo/tasks.md | 305 ++++++++++++++++++++++++++++++++++++++++++
 1 file changed, 305 insertions(+)
```

**La cuenta de criterios, sobre la carpeta.** Esta carpeta es el repositorio después de las decisiones de §6, que sumaron CA-2.13: la lista quedó en 80 tareas. Comprobación del 2026-12-09, 20:33, desde la raíz de esta carpeta:

```text
$ grep '^- \[ \] T' specs/001-alta-tramo/tasks.md | grep -oE 'CA_[0-9]_[0-9]+' | sort -u | wc -l
24
$ grep -oE 'CA-[0-9]\.[0-9]+' specs/001-alta-tramo/spec.md | sort -u | wc -l
24
$ grep -c '^- \[ \] T' specs/001-alta-tramo/tasks.md
80
```

Son los 24 criterios de la spec, de CA-1.1 a CA-3.6, y cada uno aparece en las tareas como el prefijo de una prueba (`CA_x_y_…`).

## 5. SK-7, primera corrida · `/speckit-analyze` (opcional)

**Reloj:** 209 s. Analyze no escribe archivos: su informe completo está en `analyze-1.md`.

**Consigna (literal):**

```text
/speckit-analyze Sin interfaz interactiva: no puedo contestarte en vivo. Analizá la spec, el plan y las tareas, y dejá el informe completo en tu respuesta. No edites ningún archivo.
```

**El informe, resumido** (el texto completo, en `analyze-1.md`): 23 hallazgos; por severidad, CRÍTICO 1, ALTO 3, MEDIO 9, BAJO 10.

**El primer párrafo del informe (literal):**

```markdown
# Informe de análisis de la especificación: `001-alta-tramo`

Lo más importante: hay **1 hallazgo crítico** (CI en GitHub Actions frente al principio I de la constitución) y **3 altos** que conviene resolver antes de `/speckit-implement`. Todos los requisitos tienen al menos una tarea. No modifiqué ningún archivo. No existe `.specify/extensions.yml`, así que no había hooks que ejecutar.

## Hallazgos

```

## 6. Las decisiones sobre el informe (la persona, no un comando)

**Reloj:** 365 s. Las decisiones (`decisiones-sobre-analyze.md`, ILUSTRATIVO) se escribieron después de leer el informe y antes de implementar. La consigna no le pasó el informe al agente, y por eso no pudo aplicar I4, I5 ni I7, que se nombraban sólo por su identificador: lo dice al final de su informe.

**Consigna (literal):**

```text
Sin interfaz interactiva: no puedo contestarte en vivo. Leí el informe de /speckit-analyze que está en tu sesión anterior; no lo tenés, así que guiate por los identificadores y por los archivos. Aplicá las decisiones de abajo, entre las líneas «---», a specs/001-alta-tramo/ (spec.md, plan.md, research.md, data-model.md, contracts/, quickstart.md y tasks.md), en ese orden: primero la spec. No toques la constitución ni el código, y no hagas commit. Al final, listá qué cambiaste en cada archivo.
---
# Decisiones del practicante sobre el informe de analyze (ILUSTRATIVO)

Escritas después de leer el informe de `/speckit-analyze` y antes de implementar. Si un cambio toca un requisito, primero cambia la spec, y después el plan y las tareas.

1. **C1 (CI en GitHub Actions frente al principio I).** La integración continua queda fuera de esta funcionalidad: se quitan la tarea de CI y lo que el plan dice de ella. Una prueba roja bloquea la integración por la revisión de la definición de terminado («un cambio que no cumple alguna no se integra»), y `dotnet test` sale con error. Ajustá FR-016 para que diga eso.
2. **C2 (pantalla antes de la API completa).** La pantalla del alta se construye al final de la historia 2, después de que el alta responda y pruebe 400 y 422.
3. **I1 e I2.** Aplicá las dos recomendaciones del informe: las fijaciones de integración en un espacio de nombres hijo, y la migración al arrancar sólo desde las variables de `compose.yaml`.
4. **U2 (tope de las progresivas).** El diccionario del caso fija las progresivas en decimal 9,3: el máximo es 999999,999 km. Un valor mayor es una regla del alta que no se cumple (422). Va a la spec (FR-006 y un caso en la historia 2) y a la columna del modelo de datos.
5. **I3.** El usuario del token de desarrollo, de 200 caracteres como máximo.
6. **I4, I5 e I7.** Corregilos como dice el informe.
7. **Lo demás** (U1, A1, U3, C3, U4, U5, U6, I6, T1, D1, A2, U7, C4, F1) queda como está en esta vuelta.
---
```

**El informe final del agente (literal):**

```markdown
Apliqué las decisiones 1 a 5 en los siete archivos, empezando por la spec. **La 6 (I4, I5 e I7) no la apliqué:** tu nota pide corregirlos «como dice el informe» y yo no tengo el informe. Además no me alcanza con adivinar, porque podría tocar algo que dejaste a propósito como está (I6, U1…). No toqué la constitución ni el código, y no hice commit.

## Qué cambió en cada archivo

**spec.md**
- **FR-016:** dice que `dotnet test` termina con error si una prueba falla y que el cambio no se integra por la revisión de la definición de terminado («un cambio que no cumple alguna no se integra»). La integración continua queda fuera de esta funcionalidad.
- **FR-006:** el máximo de las progresivas es 999999,999 km (decimal 9,3) y un valor mayor da 422.
- **Nuevo CA-2.13 [U]** en la historia 2: una progresiva final de 1000000,000 se rechaza con 422 indicando el máximo.
- Un caso de borde nuevo: 999999,999 se acepta y un valor mayor se rechaza.
- En los supuestos: la integración continua se suma a lo que queda fuera de alcance, y se agrega el máximo de las progresivas.

**plan.md**
- Saqué GitHub Actions de los componentes, `.github/workflows/pruebas.yml` del árbol de archivos, la fase 5 de CI y las «acciones de GitHub» de los pendientes.
- En la verificación de la constitución, el principio VI ahora explica el bloqueo como en FR-016, y el IX dice que las migraciones se activan sólo con la variable de `compose.yaml`.
- En las fases de entrega, la pantalla del alta va al final de la historia 2 (C2).
- **I1:** en el árbol, `BaseDePruebas.cs` pasa a `Persistencia/` y `FabricaDeLaApi.cs` a `Tramos/`, cada una en un espacio de nombres hijo. Agregué un párrafo con el motivo: en el raíz, su `Assert.Fail` haría fallar `ReferenciasDe*Tests`, `SuperficieTests` y `CatalogoDeSuperficiesTests`, que no usan la base.
- Pasé de 23 a 24 criterios y agregué la fila de CA-2.13 a la tabla de cobertura.

**research.md**
- **R-01:** las `[SetUpFixture]` van en un espacio de nombres hijo (I1).
- **R-06:** la columna pasa a `numeric(9,3)` y el máximo es una regla del Domain (422). Quité el párrafo «Límite conocido».
- **R-11:** el usuario del token de desarrollo es obligatorio y tiene 200 caracteres como máximo (I3).
- **R-17:** sólo `BaseDeDatos__AplicarMigraciones=true` de `compose.yaml` activa la migración al arrancar; ningún `appsettings*.json` la define (I2).
- **R-22:** reescrita. No hay CI; el bloqueo viene de `dotnet test` y de la revisión. GitHub Actions queda como alternativa descartada por el principio I.

**data-model.md**
- `ProgresivaInicial` y `ProgresivaFinal` llevan `<= 999999.999`.
- Nuevo motivo «Las progresivas no pueden superar 999999,999 km.» (CA-2.13).
- Las columnas de las progresivas pasan a `numeric(9,3)`.
- `TokenDeDesarrolloPedido.usuario` es obligatorio y de 200 caracteres como máximo.

**contracts/openapi.yaml**
- La descripción de las progresivas incluye el máximo. No lo puse como `maximum` en el esquema porque eso lo convertiría en un 400 del contrato, y según tu decisión es un 422.
- `usuario` del token lleva `minLength: 1` y `maxLength: 200`, y la descripción del 400 lo menciona.

**quickstart.md**
- El paso 1 explica que la API migra porque `compose.yaml` se lo indica, y que fuera de compose no migra.
- La comprobación negativa agrega que las demás pruebas siguen en verde y que `dotnet test` termina con error (FR-016).

**tasks.md** (renumerado, ahora T001–T080)
- **C1:** eliminé la antigua T079 (`pruebas.yml`) y saqué la CI del propósito de la fase 6 y de la estrategia. T079, que corre la suite completa, ahora verifica que `dotnet test` termina con error.
- **C2:** las tareas del panel de US1 (antes T044–T048) y la antigua T067 (mostrar los motivos) se juntaron en T062–T066, al final de US2. Esperan a T061, que corre CA_1 y CA_2 en verde. Actualicé las dependencias: las pantallas de US3 esperan a T062 y T064.
- **I1:** T021 y T022 ubican las fijaciones en `Tramos.Infrastructure.Tests.Persistencia` y `Tramos.WebAPI.Tests.Tramos`, con la convención anotada en el encabezado.
- **I2:** T019 deja la migración apagada por defecto, T020 ya no define `AplicarMigraciones`, T022 ya no lo pone en `false` y T041 dice que `compose.yaml` es el único lugar que lo activa.
- **I3:** T017 rechaza con 400 un usuario vacío o de más de 200 caracteres.
- **U2:** T045 suma `CA_2_13_...` y T053 menciona el máximo.
- Actualicé todas las referencias cruzadas entre tareas, los ejemplos de paralelo y las notas (24 criterios). De paso corregí una referencia que ya estaba corrida en la antigua T032: decía «T069» y apuntaba a la tarea de pruebas en vez de la que suma `ObtenerAsync`.

## I4, I5 e I7: candidatos que vi, sin aplicar
Son inconsistencias que encontré al leer los archivos; no sé si coinciden con las del informe:
- El plan dice «tres pantallas del panel», pero lista cuatro (Ingresar, NuevoTramo, Tramo, TramosDeRuta).
- `ContratoOpenApiTests` (T077) es la única prueba sin `[Category]`.
- La tabla de cobertura del plan ubica CA-2.8 a CA-2.12 en `AltaTests`, pero las tareas los ponen en `RechazoDelAltaTests`. Hoy eso queda para T078.

Si me pasás el texto de I4, I5 e I7 (o me confirmás estos tres), los aplico en otra vuelta.
```

**Lo que cambió:**

```text
$ git diff --stat 8798751~1 8798751
 specs/001-alta-tramo/contracts/openapi.yaml |   8 +-
 specs/001-alta-tramo/data-model.md          |  11 +-
 specs/001-alta-tramo/plan.md                |  39 ++++--
 specs/001-alta-tramo/quickstart.md          |   8 +-
 specs/001-alta-tramo/research.md            |  47 +++++---
 specs/001-alta-tramo/spec.md                |  24 ++--
 specs/001-alta-tramo/tasks.md               | 177 +++++++++++++++-------------
 7 files changed, 181 insertions(+), 133 deletions(-)
```

## 7. SK-7, segunda corrida · `/speckit-analyze`

**Reloj:** 312 s. La misma consigna que la primera corrida. Su informe completo está en `analyze-2.md`.

**Consigna (literal):**

```text
/speckit-analyze Sin interfaz interactiva: no puedo contestarte en vivo. Analizá la spec, el plan y las tareas, y dejá el informe completo en tu respuesta. No edites ningún archivo.
```

**El informe, resumido** (el texto completo, en `analyze-2.md`): 24 hallazgos; por severidad, CRITICAL 1, HIGH 3, MEDIUM 8, LOW 12.

**El primer párrafo del informe (literal):**

```markdown
# Informe de análisis de especificación: `001-alta-tramo`

Analicé `spec.md`, `plan.md`, `tasks.md`, `data-model.md`, `research.md`, `quickstart.md`, `contracts/openapi.yaml` y la constitución, y los contrasté con el código del esqueleto. No modifiqué ningún archivo. Como no existe `.specify/extensions.yml`, no hubo hooks que ejecutar.

**Veredicto:** los artefactos son sólidos. Los 24 criterios de aceptación tienen al menos una prueba, y todos los campos con restricciones del modelo de datos están citados en alguna tarea. Hay **1 hallazgo CRITICAL**, de arreglo chico, que conviene resolver antes de `/speckit-implement`. Los 3 HIGH tocan el cumplimiento de la constitución.

```

## 8. Lo que se ve

- **Clarify no se agota en una vuelta.** La segunda contestó las cinco preguntas con las respuestas escritas antes. Sumó CA-2.12, CA-3.5, CA-3.6, FR-019 y FR-020, y dejó cuatro pendientes nuevos: si el 201 devuelve el identificador, qué responde una ruta que no existe, qué responde un identificador mal formado y qué clase de prueba lleva el 400. Volvió a recomendar otra vuelta. No se hizo: son decisiones del contrato de la API, y la consigna del plan le pedía al agente elegir lo más simple y anotarlo en `research.md` (por ejemplo, R-16: una ruta que no existe devuelve una lista vacía).
- **El plan decide más de lo que se le dio.** Con una consigna de una pila y una restricción, dejó cinco archivos (1.061 líneas) y 23 decisiones en `research.md`. Algunas no se pedían: tokens JWT con un punto `POST /desarrollo/tokens`, sólo para desarrollo, y una CI en GitHub Actions. Su propia comprobación contra la constitución dio «sin violaciones».
- **El checklist revisa los requisitos, no el código.** Dejó 35 preguntas sin marcar en `checklists/api.md`, para que las conteste el autor. Por ejemplo, CHK027: CA-2.1 a CA-2.7 afirman 400 o 422, pero su prueba es unitaria y no pasa por la API.
- **Tasks** dejó 82 tareas, 38 con `[P]`, agrupadas por historia, con las pruebas de cada criterio antes del código que las hace pasar. Después de las decisiones quedaron 80.
- **Analyze no es una compuerta que se cierra.** La primera corrida halló 23 hallazgos. El crítico era la CI: el principio I de la constitución pide código abierto sin excepciones, también en los servicios, y la comprobación del plan no lo había visto. La persona decidió y el agente lo aplicó, primero en la spec. La segunda corrida, con la misma consigna, halló 24, con un crítico y tres altos nuevos:
  - CO1: los `GET` pueden responder 403, y el contrato no lo declara;
  - CO2: la restricción `NOT NULL` de fecha y autor no la ejercita ninguna prueba;
  - CO3: las pruebas corren con el SDK instalado fuera de un contenedor;
  - CO4: es el C3 de la primera corrida, que la persona había dejado como estaba, y que pasó de MEDIO a HIGH.

  Cada corrida lee todo de nuevo: no compara con la anterior ni sigue sus identificadores.
- **Se implementó con CO1 a CO4 abiertos.** Fue una decisión de la persona, que se registra acá, con la expectativa de que converge los devolviera como tareas nuevas en `tasks.md` si el código no los cumplía. No pasó: en EJ-N8.9, ninguna de las tres vueltas de converge los devolvió como tarea, y CO1 sigue abierto (en el `contracts/openapi.yaml` de EJ-N8.9, ningún `GET` declara 403).
