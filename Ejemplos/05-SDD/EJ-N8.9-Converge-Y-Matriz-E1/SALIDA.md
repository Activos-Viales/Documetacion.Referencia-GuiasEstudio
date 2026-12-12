# SALIDA · EJ-N8.9

**Fecha:** 2026-12-09. **Herramientas:** Spec Kit 1.4.9 (el repo de EJ-N8.8); Claude Code 2.1.310, modelo `claude-opus-5-5`, **sin interfaz interactiva** (`claude -p`); SDK de .NET 10.0.403 (imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`); base de pruebas `postgis/postgis:18-3.7` (`sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`). Los datos del caso son ILUSTRATIVOS.

El ejemplo entero, en orden: implement (secciones 1 a 4), converge hasta «Converged» (5 a 7), el cambio de E2 por la spec, con su propia vuelta de converge (8), la comprobación propia (9), la matriz criterio → prueba (10) y lo que queda (11).

## 1. Implement · `/speckit-implement`

**Partida:** el repositorio de EJ-N8.8, con 80 tareas en `tasks.md`. **Reloj:** 1.340 s (22 min 20 s), 246 vueltas del agente. La sesión entera, pasada a texto, está en `sesiones/SK-8-implement.txt`.

**Cómo lo corre el lector:** en Claude Code, desde la raíz del repo, con el SDK de .NET instalado y la base de pruebas levantada (`docker compose up -d db` y la variable `TRAMOS_PRUEBAS_DB`, como dice `specs/001-alta-tramo/quickstart.md`): `/speckit-implement`, con el texto de abajo. En esta corrida, cada `dotnet` del agente corrió en un contenedor del SDK, sobre el mismo repositorio, y la base fue un contenedor suelto de la misma imagen que usa `compose.yaml`.

**Consigna (literal):**

```text
/speckit-implement Sin interfaz interactiva: no puedo contestarte en vivo. La base de pruebas ya está levantada, y `TRAMOS_PRUEBAS_DB` ya está definida en el entorno donde corre `dotnet`: no levantes contenedores ni corras `docker`. Compilá y corré las pruebas con `dotnet`, desde la raíz del repositorio. Si una tarea no se puede hacer en este entorno (por ejemplo, levantar el sistema con `docker compose` o configurar el repositorio remoto), no la marques como hecha: dejala pendiente y decilo en el informe final. No hagas commit.
```

**El informe final del agente (literal):**

```markdown
Quedaron hechas 78 de las 80 tareas de `tasks.md`. Las pruebas pasan: `dotnet test EJ-N1.11-Esqueleto.slnx` da 102 de 102 en verde contra la base PostGIS de `TRAMOS_PRUEBAS_DB`, y los 24 criterios (CA-1.1 a CA-3.6) tienen al menos una prueba con su identificador en el nombre. Las otras dos necesitan Docker y quedan sin marcar. No hice commit.

**Antes de empezar:** las listas de control tenían ítems sin marcar y el comando pide frenar y preguntarte. Como no podías contestar, seguí; los cambios quedan sin commit, así que podés descartarlos. Si esos ítems te importan, conviene revisar el código contra ellos.

| Lista | Total | Marcados | Sin marcar | Estado |
|---|---|---|---|---|
| requirements.md | 16 | 13 | 3 | ✗ |
| api.md | 35 | 0 | 35 | ✗ |

No toqué las marcas de esas listas.

**Pruebas por proyecto**

| Proyecto | Pasan | Tipo |
|---|---|---|
| Domain.Tests | 26 | unitarias |
| Application.Tests | 27 | unitarias |
| Infrastructure.Tests | 10 | integración contra PostGIS |
| WebAPI.Tests | 39 | integración, contrato OpenAPI y referencias del esqueleto |

- **Corrida sin la base:** corrí `dotnet test -e TRAMOS_PRUEBAS_DB=` (vaciar la variable fue la única forma de "quitarla" que se podía usar acá). Las 36 pruebas de integración fallan con el mensaje que nombra la variable, las otras 66 siguen en verde y la corrida termina con error, como pide FR-016.
- **Migración inicial:** se generó con `dotnet tool exec dotnet-ef@10.0.12`. Cada llamada a `dotnet` corre en un entorno nuevo, así que lo instalado con `dotnet tool restore` no se conserva. La revisé: crea la extensión `postgis`, las dos tablas, el índice único, la clave foránea y el índice por ruta, y no carga rutas.

**Cambios respecto del plan**
- **Espacios de nombres:** si los archivos de las carpetas `Tramos/` hubieran usado un espacio `Tramos.Domain.Tramos`, las pruebas de referencias del esqueleto (que no se pueden tocar) dejarían de compilar. Usan el espacio de su capa (`Tramos.Domain`, `Tramos.Application`, etc.), y la fijación de integración de WebAPI.Tests quedó en `Tramos.WebAPI.Tests.Integracion`. Lo anoté en `plan.md`, donde también actualicé la tabla de cobertura con los archivos reales.
- **Orden de prueba primero:** en US2 escribí las reglas de `CodigoDeTramo` y `Tramo` junto con las de US1, porque están en los mismos archivos. Esas pruebas no se vieron fallar antes de que existiera el código.
- **Panel:** lo pasé a interactividad global para que el token pegado en Ingresar no se pierda al cambiar de página.
- **Pruebas que agregué** sin que el plan las pidiera:
  - JSON inválido → 400;
  - token firmado con otra clave → 401;
  - rol desconocido → 403;
  - ruta con código inválido → lista vacía.

**Pendientes (no se pueden hacer en este entorno)**
- **T066:** el servicio `panel` ya está en `compose.yaml`, pero falta comprobar `docker compose up -d --build` con un alta aceptada y otra rechazada desde el panel.
- **T080:** validar el quickstart de punta a punta, con los escenarios 1 a 12 por la API y los pasos 1 a 5 del panel.
- **Sin probar con Docker:** marqué T041 y T065 porque los Dockerfile están escritos, pero no los construí. Las etiquetas `sdk:10.0.403` y `aspnet:10.0.14` salen del runtime que trae el SDK de `global.json`; no confirmé que existan en el registro de imágenes. El panel tampoco se probó en un navegador.

No hay `.specify/extensions.yml`, así que no había hooks que correr.
```

**Lo que cambió:**

```text
$ git diff --stat <EJ-N8.8> <EJ-N8.9> | tail -1
 81 files changed, 3288 insertions(+), 110 deletions(-)
```

`Directory.Packages.props`, `global.json`, `.specify/` y las pruebas de referencias del esqueleto no cambiaron. De `specs/`, cambiaron `plan.md` (los espacios de nombres y la tabla de cobertura) y `tasks.md` (78 de 80 marcadas).

## 2. Lo que pasó dentro de la sesión

- **19 llamadas a `dotnet` que llegaron a correr,** contadas en el registro de llamadas a `dotnet` de la corrida: 4 `build`, 7 `test`, 3 para crear la migración inicial y 5 para consultar versiones o restaurar herramientas. Salen de 17 órdenes de la sesión, porque dos traen dos llamadas cada una (`dotnet tool restore && dotnet tool run …` y `dotnet --list-runtimes; dotnet --list-sdks`). Otras 6 órdenes con `dotnet` las negó el permiso de la sesión y no corrieron (`sesiones/SK-8-implement.txt`, líneas 29, 32, 135, 137, 355 y 357).
- **Un error de compilación, en el primer `build`:** `error CS0234: The type or namespace name 'Application' does not exist in the namespace 'Tramos.Application.Tramos'`, en `tests/EJ-N1.11.Tramos.Application.Tests/ReferenciasDeApplicationTests.cs`. El plan ponía las clases nuevas en un espacio `Tramos.<Capa>.Tramos`, y eso tapaba el nombre `Tramos` en las pruebas del esqueleto. El agente movió las clases al espacio de su capa y lo anotó en `plan.md`. El segundo `build` compiló.
- **Ninguna corrida de pruebas tuvo una prueba en rojo,** salvo la provocada. Las corridas fueron creciendo de 11 a 102 pruebas, siempre en verde. El agente lo dice: en la historia 2, las reglas se escribieron junto con las de la historia 1, «y esas pruebas no se vieron fallar antes de que existiera el código».
- **La falla provocada** (FR-016: una prueba que falla bloquea la integración), corrida por el agente con la variable vacía:

```text
$ dotnet test EJ-N1.11-Esqueleto.slnx -e TRAMOS_PRUEBAS_DB= 2>&1 | grep -E "Passed!|Failed!|TRAMOS_PRUEBAS_DB" | sort | uniq -c
     36    OneTimeSetUp: Falta la variable de entorno TRAMOS_PRUEBAS_DB con la cadena de conexión a la base PostGIS de pruebas.
      1 Failed!  - Failed:     9, Passed:     1, Skipped:     0, Total:    10, Duration: 86 ms - Tramos.Infrastructure.Tests.dll (net10.0)
      1 Failed!  - Failed:    27, Passed:    12, Skipped:     0, Total:    39, Duration: 612 ms - Tramos.WebAPI.Tests.dll (net10.0)
      2 Falta la variable de entorno TRAMOS_PRUEBAS_DB con la cadena de conexión a la base PostGIS de pruebas.
      1 Passed!  - Failed:     0, Passed:    26, Skipped:     0, Total:    26, Duration: 18 ms - Tramos.Domain.Tests.dll (net10.0)
      1 Passed!  - Failed:     0, Passed:    27, Skipped:     0, Total:    27, Duration: 88 ms - Tramos.Application.Tests.dll (net10.0)
```

  El agente filtró la salida con `grep`, `sort` y `uniq -c`; se quitaron dos líneas del entorno de esta corrida. Las 53 unitarias y las 13 que no tocan la base siguieron en verde.

## 3. La corrida de comprobación, aparte del agente

Después de la sesión, sobre el mismo repositorio, con la base levantada y sin tocar nada:

```text
$ export TRAMOS_PRUEBAS_DB="Host=localhost;Port=5432;Database=tramos_pruebas;Username=tramos;Password=tramos"
$ dotnet test EJ-N1.11-Esqueleto.slnx
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.11.Tramos.Domain -> /w/src/EJ-N1.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.11.Tramos.Domain.Tests -> /w/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /w/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    26, Skipped:     0, Total:    26, Duration: 90 ms - Tramos.Domain.Tests.dll (net10.0)
  EJ-N1.11.Tramos.Application -> /w/src/EJ-N1.11.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.11.Tramos.Contracts -> /w/src/EJ-N1.11.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.11.Tramos.Infrastructure -> /w/src/EJ-N1.11.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.11.Tramos.WebAPI -> /w/src/EJ-N1.11.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N1.11.Tramos.Application.Tests -> /w/tests/EJ-N1.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
  EJ-N1.11.Tramos.WebAPI.Tests -> /w/tests/EJ-N1.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /w/tests/EJ-N1.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    39, Skipped:     0, Total:    39, Duration: 4 s - Tramos.WebAPI.Tests.dll (net10.0)
  EJ-N1.11.Tramos.Infrastructure.Tests -> /w/tests/EJ-N1.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
Test run for /w/tests/EJ-N1.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 718 ms - Tramos.Infrastructure.Tests.dll (net10.0)
Test run for /w/tests/EJ-N1.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    27, Skipped:     0, Total:    27, Duration: 33 ms - Tramos.Application.Tests.dll (net10.0)
```

**Resultado:** 102 pruebas, 102 en verde: Domain 26, Application 27, Infrastructure 10 y WebAPI 39. Fecha: 2026-12-09T16:44:57-03:00.

**Los 24 criterios tienen nombre en alguna prueba:**

```text
$ grep -rhoE 'CA_[0-9]_[0-9]+' tests | sort -u | wc -l
24
```

Eso dice que cada criterio está nombrado en una prueba. No dice que la prueba lo cubra: eso lo dice la matriz.

## 4. Lo que no se hizo en implement

- **T066 y T080,** sin marcar: piden levantar el sistema con `docker compose up -d --build` y recorrer `quickstart.md`. La consigna le prohibió al agente correr `docker`.
- **Los Dockerfile** de la API y del panel están escritos, y no se construyeron. El panel no se probó en un navegador.
- **Las listas de control** (`checklists/`) quedaron como estaban: `requirements.md`, 13 de 16; `api.md`, 0 de 35. El comando pide frenar y preguntar si hay ítems sin marcar; sin interfaz, el agente siguió y lo dijo.
- **Los valores de desarrollo** (la clave de firma de los tokens y la contraseña de la base) están en `appsettings.Development.json` y en `compose.yaml`, rotulados «sólo de desarrollo». Son ILUSTRATIVOS, no secretos.

## 5. Converge, vuelta 1 · `/speckit-converge`

**Partida:** el repositorio de la sección 1, después de implement. **Cómo lo corre el lector:** en Claude Code, desde la raíz del repo, `/speckit-converge` con el texto de abajo. Converge lee la spec, el plan, las tareas y la constitución, y compara con el código: si falta algo, agrega tareas nuevas al final de `tasks.md`; si no falta nada, informa «Converged» y no toca el archivo.

**Reloj:** 117 s, 20 vueltas del agente. La sesión entera, pasada a texto: `sesiones/SK-9-converge-1.txt`.

**Consigna (literal):**

```text
/speckit-converge Sin interfaz interactiva: no puedo contestarte en vivo. No levantes contenedores ni corras `docker` ni `dotnet`. No hagas commit.
```

**El informe final del agente (literal):**

````markdown
## Hallazgos de la convergencia

La implementación cumple con la spec, el plan y las tareas, salvo un punto. Agregué una tarea nueva, la **T081**, en `## Phase 7: Convergence` al final de `specs/001-alta-tramo/tasks.md`. No toqué la spec, el plan, el código ni las tareas que ya estaban, y no hice commit.

| ID | Tipo | Severidad | Origen | Evidencia | Qué falta |
|----|------|-----------|--------|-----------|-----------|
| F1 | contradicts | CRITICAL | Constitución III | `src/EJ-N1.11.Tramos.Panel/Components/Pages/Tramo.razor`: el enlace «Ver los tramos de la ruta» saca la ruta con `tramo.Codigo[..6]`. Así el panel repite la regla de FR-004 (`CodigoDeTramo.Ruta`), que tiene que estar solo en el centro. Además, T075 no pide ese enlace. | Quitar el enlace (T081). La consulta por ruta sigue en el menú. |

Lo marqué CRITICAL porque la regla del skill pone así toda violación de un principio de la constitución. En la práctica pesa poco: es un enlace de navegación y no valida nada. No se puede arreglar agregando la ruta a `TramoRespuesta`, porque FR-019 limita la respuesta a cinco datos. Por eso la solución es quitar el enlace.

**Qué revisé:**
- **Requisitos y criterios:** FR-001 a FR-020, SC-001, SC-003, SC-004 y SC-005, y los 24 criterios de CA-1.1 a CA-3.6. Cada criterio tiene al menos un método `CA_x_y_…`, y los marcados [U] y [I] tienen las dos pruebas donde el plan las pide. SC-002 no entra porque es una medida de usabilidad.
- **Decisiones del plan:**
  - Las capas y las dependencias entre ellas.
  - La validación en dos pasos (400 y 422).
  - El índice único y la traducción del error 23505 de código duplicado.
  - La clave foránea a la ruta.
  - El interceptor que guarda fecha y autor.
  - Las fijaciones de prueba en un espacio de nombres hijo.
  - Que el contrato OpenAPI coincide con `contracts/openapi.yaml`.
  - Que `data-model.md` coincide con el código, incluidos los mensajes.
  - `compose.yaml`, los Dockerfile con etiquetas fijas y el panel, que solo habla con la API.
- **Constitución:** los 9 principios. Uno con hallazgo (III).
- **Totales:** 1 hallazgo (contradicts), de severidad CRITICAL.

**Lo que no se pudo comprobar:**
- **Pruebas sin correr:** respeté tu pedido y no ejecuté `dotnet` ni `docker`. Que las pruebas pasen sale de leer el código; no lo confirmé con una corrida.
- **T066 y T080 siguen sin marcar:** son las comprobaciones con `docker compose` del panel y del quickstart. El código que piden ya está, porque el servicio `panel` figura en `compose.yaml`. Como ya existen como tareas, no las dupliqué.

## Próximo paso

Corré `/speckit-implement` para completar T081, y T066 y T080 cuando puedas levantar contenedores. Después, otro `/speckit-converge` debería salir limpio.
````

**Resultado:** una tarea nueva, T081, en `## Phase 7: Convergence` (el resultado `tasks_appended`). Lo que encontró no lo había encontrado ninguna prueba: el panel repetía una regla del dominio (sacaba la ruta del código con `[..6]`).

## 6. Implement, vuelta 2 · `/speckit-implement` (T081)

**Partida:** el repositorio con T081. Misma forma de correr que en la sección 1.

**Reloj:** 147 s, 20 vueltas del agente. La sesión entera, pasada a texto: `sesiones/SK-8-implement-2.txt`.

**Consigna (literal):**

```text
/speckit-implement Sin interfaz interactiva: no puedo contestarte en vivo. La base de pruebas ya está levantada, y `TRAMOS_PRUEBAS_DB` ya está definida en el entorno donde corre `dotnet`: no levantes contenedores ni corras `docker`. Compilá y corré las pruebas con `dotnet`, desde la raíz del repositorio. Si una tarea no se puede hacer en este entorno (por ejemplo, levantar el sistema con `docker compose` o configurar el repositorio remoto), no la marques como hecha: dejala pendiente y decilo en el informe final. No hagas commit.
```

**El informe final del agente (literal):**

````markdown
Hice la única tarea que se puede hacer en este entorno (T081). Quedan dos pendientes porque necesitan `docker`. No hice commit.

**Checklists (los reporto pero no los toqué):**

| Checklist | Total | Marcados | Sin marcar | Estado |
|---|---|---|---|---|
| api.md | 35 | 0 | 35 | ✗ FAIL |
| requirements.md | 16 | 13 | 3 | ✗ FAIL |

El paso de los checklists pide frenar y preguntar si hay ítems sin marcar. Como no podías contestarme, seguí igual: `api.md` está entero sin revisar, y en `requirements.md` quedan sin marcar dos ítems sobre detalles de implementación en la spec y uno sobre requisitos que se puedan probar. Conviene que alguien los revise.

**T081 — hecha `[X]`:** saqué de `src/EJ-N1.11.Tramos.Panel/Components/Pages/Tramo.razor` el enlace «Ver los tramos de la ruta». Ese enlace sacaba la ruta del código con `tramo.Codigo[..6]` en el panel, y esa regla le corresponde al centro. Ahora la página muestra sólo los cinco datos o «No encontrado.» si la API devuelve 404. La consulta por ruta se sigue abriendo desde el menú («Tramos de una ruta», en `MainLayout.razor`).

**Pruebas:** `dotnet build EJ-N1.11-Esqueleto.slnx` compila sin errores y `dotnet test EJ-N1.11-Esqueleto.slnx` pasa las 102 pruebas, incluidas las de integración contra la base de pruebas:

| Proyecto | Pruebas |
|---|---|
| Domain | 26 |
| Application | 27 |
| Infrastructure | 10 |
| WebAPI | 39 |

**Pendientes, sin marcar, porque necesitan `docker`:**
- **T066:** sumar el servicio `panel` a `compose.yaml` y comprobar con `docker compose up -d --build` un alta aceptada y otra rechazada desde el panel. La tarea pide escribir el servicio y comprobarlo juntos, así que no la empecé.
- **T080:** validar `quickstart.md` de punta a punta con `docker compose down -v && docker compose up -d --build`, los escenarios 1 a 12 por la API y los pasos 1 a 5 del panel.

No hay `.specify/extensions.yml`, así que no había hooks que correr ni antes ni después.
````

## 7. Converge, vuelta 2 · «Converged»

**Partida:** el repositorio después de la vuelta 2 de implement.

**Reloj:** 83 s, 17 vueltas del agente. La sesión entera, pasada a texto: `sesiones/SK-9-converge-2.txt`.

**Consigna (literal):**

```text
/speckit-converge Sin interfaz interactiva: no puedo contestarte en vivo. No levantes contenedores ni corras `docker` ni `dotnet`. No hagas commit.
```

**El informe final del agente (literal):**

````markdown
## Resultado: no hay tareas nuevas (`converged`)

✅ **El código cumple lo que piden la spec, el plan y las tareas.** No encontré ninguna brecha nueva, así que `tasks.md` quedó sin tocar. Tampoco creé ni modifiqué código ni hice commit.

Quedan dos cosas por comprobar, que no sumé como tareas porque ya están en `tasks.md`:

- **T066 y T080 siguen abiertas.** El código que piden ya existe: el servicio `panel` está en `compose.yaml` con el puerto 8081 y `Api__UrlBase`, y el `Dockerfile` del panel también. Lo que falta es probar el sistema levantado con `docker compose up`, y me pediste que no corriera `docker`.
- **No corrí `dotnet test`**, también por tu pedido. Todo lo que digo sale de leer el código y las pruebas, no de ejecutarlas. Ninguna prueba se ejecutó en esta revisión.

## Hallazgos

| ID | Tipo de brecha | Severidad | Origen | Evidencia | Trabajo pendiente |
|----|----------|----------|--------|----------|----------------|
| — | — | — | — | Sin brechas nuevas | — |

**Qué revisé:**

- **Requisitos y criterios:** 18 requisitos (FR-001 a FR-020), los 24 criterios de aceptación (CA-1.1 a CA-3.6), los casos límite y los criterios de éxito SC-001, SC-003, SC-004 y SC-005. Cada criterio tiene al menos una prueba que lleva su nombre (`CA_x_y_…`). Los marcados [U] tienen prueba unitaria y los marcados [I], prueba de integración contra PostGIS.
- **Decisiones del plan:**
  - Capas y estructura de archivos.
  - Validación en dos pasos: forma → 400, reglas → 422.
  - Unicidad del código con `ux_tramos_codigo` y la traducción del error 23505.
  - Clave foránea `fk_tramos_rutas`.
  - Fecha y autor asignados en un solo lugar, `RegistroDeEscrituraInterceptor`.
  - JWT con políticas por rol.
  - OpenAPI con `Bearer` y el `enum` de superficie.
  - Fijaciones de prueba en espacios de nombres hijos.
  - Migraciones activadas sólo desde `compose.yaml`.
  - Las 81 tareas existentes, incluida T081 de la vuelta anterior: el enlace que derivaba la ruta ya no está en `Tramo.razor`.
- **Constitución:** los 9 principios, I a IX. No encontré violaciones: el panel no valida nada ni decide permisos, y ni la API ni el panel repiten reglas del centro.
- **Brechas encontradas:** ninguna. Cero en cada tipo (falta, parcial, contradice, no pedido) y en cada severidad (crítica, alta, media, baja).

## Próximos pasos

1. En un entorno donde se pueda usar Docker, corré `/speckit-implement` para cerrar **T066 y T080**: `docker compose down -v && docker compose up -d --build`, los escenarios 1 a 12 por la API y los pasos 1 a 5 del panel del quickstart.
2. Corré `dotnet test EJ-N1.11-Esqueleto.slnx` con `TRAMOS_PRUEBAS_DB` apuntando a la base PostGIS, para confirmar que todo pasa.
3. Con eso en verde, se puede pasar a la revisión y abrir el PR.

No existe `.specify/extensions.yml`, así que no había hooks para ejecutar.
````

**Resultado:** «Converged» (`converged`): `tasks.md` quedó igual byte a byte. Dos vueltas de converge para E1.

## 8. El cambio de E2, por la spec

La próxima funcionalidad, el alta de un bacheo (E2), nombra el tramo por su código. Hoy un tramo sólo se consulta por su identificador o por su ruta. No es un defecto: el código hace lo que dice la spec. Lo que cambia es lo que se quiere, así que el cambio entra por la spec y baja por el ciclo: specify, plan, tasks, implement y converge. Los datos del cambio son ILUSTRATIVOS.

### 8.1 La spec, el plan y las tareas

**Cómo lo corre el lector:** en Claude Code, desde la raíz del repo, con el texto de abajo como pedido (sin comando: el texto nombra el orden de Spec Kit para cambiar una spec existente).

**Reloj:** 201 s, 46 vueltas del agente. La sesión entera, pasada a texto: `sesiones/E2-1-cambio-de-spec-plan-y-tareas.txt`.

**Consigna (literal):**

```text
Sin interfaz interactiva: no puedo contestarte en vivo. No escribas código, no corras `dotnet` ni `docker`, y no hagas commit.

Cambio de intención en la funcionalidad `specs/001-alta-tramo`. Viene de la próxima funcionalidad, el alta de un bacheo (E2): para cargar un bacheo, la persona de carga nombra el tramo por su código, como en «Dado el tramo `RN99990020`, de 0 a 12,5 km, cuando doy de alta un bacheo en el km 3,25…». Hoy un tramo sólo se consulta por su identificador o por su ruta: así quedó en la segunda vuelta de clarify. No es un defecto: el código hace lo que dice la spec. Lo que cambia es lo que se quiere.

Lo acordado (los datos son ILUSTRATIVOS):
1. El sistema permite consultar un tramo por su código.
2. El código se normaliza como en el alta (espacios alrededor y minúsculas): `rn99990020` encuentra `RN99990020`.
3. Si no hay ningún tramo con ese código, responde «no encontrado» (404). Un código con formato inválido tampoco tiene tramo: también 404.
4. Devuelve los mismos cinco datos que la consulta por identificador.
5. Pueden consultar el usuario de consulta y el usuario de carga; sin usuario identificado, 401.

Seguí este orden, que es el de Spec Kit para cambiar una spec existente («specify -> plan -> tasks -> implement -> converge»):
1. Revisá `spec.md`: el requisito nuevo y sus criterios de aceptación, con identificador y clase de prueba como los demás, y lo que cambia en la sección de clarificaciones o de supuestos. Que la spec no contradiga el cambio en ningún lugar.
2. Revisá `plan.md` y lo que lo acompaña (`contracts/`, `data-model.md`, `quickstart.md`) para el cambio.
3. Agregá a `tasks.md` las tareas del cambio, en una fase nueva al final, con pruebas primero. No toques las tareas que ya están ni sus marcas.

Al terminar, decí qué archivos cambiaste y qué identificadores nuevos quedaron.
```

**El informe final del agente (literal):**

````markdown
Agregué la consulta de un tramo por su código a spec, plan, documentos de diseño y tareas. No escribí código, no corrí `dotnet` ni `docker` y no hice commit. Agregué a `tasks.md` sólo con `>>` al final, así que las tareas que ya estaban y sus marcas quedaron como estaban.

## Archivos cambiados (todos en `specs/001-alta-tramo/`)

- **`spec.md`**:
  - **Clarificaciones**: una entrada nueva, «Cambio de intención 2026-12-09», con lo acordado. La respuesta de la segunda vuelta («un tramo por su identificador y los tramos de una ruta») quedó marcada como ampliada, no anulada.
  - **Historia 3**: la historia y su prueba independiente ahora incluyen la consulta por código.
  - **Casos límite**: los datos se normalizan; un código sin tramo y uno con formato inválido responden 404. El 422 por formato del código es sólo del alta.
  - **FR-013 y SC-001**: ahora abarcan de `CA-1.1` a `CA-3.10`.
  - **Supuestos**: la consulta por código viene de E2, y el alta del bacheo sigue fuera de alcance.
- **`plan.md`**: nota del cambio, el resumen y el alcance (cinco puntos en total contando el de desarrollo, 28 criterios), la estructura de carpetas, seis filas nuevas en la tabla de cobertura y la nueva verificación de la constitución.
- **`research.md`**: decisión nueva **R-24**. La ruta es `GET /tramos/codigo/{codigo}`. El código se normaliza y se valida con `CodigoDeTramo.TryCrear`. Un formato inválido devuelve 404 sin consultar la base. Usa el índice `ux_tramos_codigo`, así que no hace falta migración. Es sólo API, sin pantalla.
- **`contracts/openapi.yaml`**: el punto `/tramos/codigo/{codigo}`, operación `ConsultarTramoPorCodigo`, con respuestas 200, 401 y 404.
- **`data-model.md`**: la consulta `ConsultarTramoPorCodigo` y la operación `ObtenerPorCodigoAsync(CodigoDeTramo)` en el repositorio de tramos. Aclara que no hay migración.
- **`quickstart.md`**: escenarios 13 a 15.
- **`tasks.md`**: fase 8 al final, con las pruebas primero.

## Identificadores nuevos

- **Requisito:** FR-021
- **Criterios de aceptación:**
  - **CA-3.7** [U][I]: con el código escrito de las dos formas, devuelve los cinco datos.
  - **CA-3.8** [U][I]: 404 si no hay tramo con ese código y también si el formato es inválido.
  - **CA-3.9** [I]: el usuario de consulta y el de carga reciben 200.
  - **CA-3.10** [I]: sin usuario identificado, 401.
- **Decisión de diseño:** R-24
- **Tareas:**
  - T082–T084: pruebas.
  - T085–T088: implementación.
  - T089: corrida de las pruebas.
  - T090: trazabilidad.
  - T091: escenarios del quickstart.
- **Operación OpenAPI:** `ConsultarTramoPorCodigo`

## Lo que no toqué

- **Encabezado y textos de fases anteriores en `tasks.md`**: siguen diciendo «`CA-1.1` a `CA-3.6`» y «cuatro puntos» (línea 15, objetivo de la fase 5, T077 y T078). No los cambié para no tocar lo que ya estaba. La fase 8 aclara que completa la cobertura hasta CA-3.10.
- **`checklists/api.md`**: es un registro de la revisión anterior y no lo cambié.
````

### 8.2 Analyze sobre el cambio · `/speckit-analyze`



**Reloj:** 109 s, 16 vueltas del agente. La sesión entera, pasada a texto: `sesiones/E2-2-analyze.txt`.

**Consigna (literal):**

```text
/speckit-analyze Sin interfaz interactiva: no puedo contestarte en vivo. Es después de un cambio de intención (la consulta de un tramo por su código, fase 8 de tasks.md). No hagas commit.
```

**El informe final del agente (literal):**

````markdown
## Informe de análisis de la especificación: `001-alta-tramo`, después del cambio de intención

El cambio de la fase 8 (consultar un tramo por su código) está bien encajado en la spec, el plan, `data-model.md`, el contrato, el quickstart y `tasks.md`. **No hay problemas críticos ni de severidad alta.** Lo que encontré son textos de `tasks.md` y del plan que no se actualizaron al sumar CA-3.7 a CA-3.10, y algunos detalles menores. No escribí ningún archivo ni hice commit. No existe `.specify/extensions.yml`, así que no había hooks para correr.

| ID | Categoría | Severidad | Dónde | Resumen | Recomendación |
|----|-----------|-----------|-------|---------|---------------|
| I1 | Inconsistencia | MEDIUM | tasks.md:L14-15 frente a spec.md:L262 (FR-013) y L296 (SC-001) | La cabecera **Tests** todavía dice «cada criterio `CA-1.1` a `CA-3.6` tiene al menos una tarea de prueba». Desde el cambio, el rango es `CA-1.1` a `CA-3.10`. | Cambiar el rango a `CA-3.10` y citar T082 y T083. |
| I2 | Inconsistencia | MEDIUM | tasks.md:L310 frente a plan.md:L69 | Las **Notes** dicen «24 criterios de aceptación». Son 28: 5 de US1, 13 de US2 y 10 de US3. El plan ya dice 28. | Cambiar a 28. |
| I3 | Inconsistencia | LOW | data-model.md:L106-109 frente a tasks.md:L344 (T082) y L351 (T086) | `data-model.md` describe la operación como `ConsultarTramoPorCodigo(string codigo)`, que no admite nulo. El método es `ObtenerPorCodigoAsync(string?)`, y T082 prueba `null`. | Escribir `string? codigo` en `data-model.md`. |
| I4 | Inconsistencia | LOW | plan.md:L136-L190 y L183-189 | El árbol de pruebas del plan no nombra `ConsultarTramosTests` (Application.Tests), que es donde van las pruebas unitarias de CA-3.7 y CA-3.8. Tampoco nombra `RechazoDelAltaTests`. | Agregarlas al árbol. |
| I5 | Inconsistencia | LOW | tasks.md:L25 y T022 frente a plan.md:L267-273 | `tasks.md` todavía pone la fijación de WebAPI.Tests en el espacio de nombres `Tramos.WebAPI.Tests.Tramos`. El plan registra que se cambió a `Tramos.WebAPI.Tests.Integracion`. Viene de antes del cambio, pero T083 toca esa zona. | Actualizar la convención en `tasks.md`. |
| C1 | Cobertura | LOW | plan.md:L259 (CA-3.8, I) y quickstart.md:L92 frente a spec.md:L164 | La spec da dos ejemplos de código inválido, `RX12` y `RN9999002`. La fila de integración del plan y el escenario 14 del quickstart sólo usan `RX12`. T083 sí prueba los dos. | Sumar `RN9999002` a la fila del plan (T090 ya revisa esa tabla). |
| U1 | Falta de especificación | LOW | tasks.md:L353 (T088) frente a contracts/openapi.yaml:L110-114 | T088 fija el título del 404 («No existe un tramo con ese código.»), pero ni el contrato ni `data-model.md` lo registran. Ese mismo título también responde a un código con formato inválido. | Registrar el título en `data-model.md` → Consultas, o aceptarlo como detalle de implementación. |
| D1 | Duplicación | LOW | spec.md:L153-156 frente a L167-170 | CA-3.5 y CA-3.6 hablan de consultar «un tramo existente». Se pueden leer como si ya incluyeran la consulta por código, que es lo que cubren CA-3.9 y CA-3.10. | Acotar CA-3.5 a «por identificador» para que no se superpongan. |
| S1 | Estilo | LOW | spec.md:L249 | FR-021 está numerado entre FR-012 y FR-019. | Aceptable, porque mantiene juntos los requisitos de consulta. A lo sumo, aclarar que la numeración no es correlativa. |

### Cobertura de requisitos

| Requisito | ¿Tiene tarea? | Tareas | Notas |
|-----------|---------------|--------|-------|
| FR-001 | Sí | T026, T028, T030, T034, T039 | |
| FR-002 | Sí | T024, T029, T044, T046, T052, T054 | |
| FR-003 | Sí | T035, T051, T056, T058 | |
| FR-004 | Sí | T029, T050, T051, T055–T057 | |
| FR-005 | Sí | T033, T043, T046, T054, T060 | |
| FR-006 | Sí | T045, T053 | |
| FR-007 | Sí (no se controla) | — | Decisión explícita; no lleva código |
| FR-008 | Sí | T048, T051, T056, T059 | |
| FR-009 | Sí | T049, T051, T058 | |
| FR-010 | Sí | T012, T027, T028 | |
| FR-011 | Sí | T067, T068, T070, T072 | |
| FR-012 | Sí | T067, T068, T071, T072 | |
| FR-013 | Sí | T078, T079, **T090** | T090 traza CA-3.7 a CA-3.10 |
| FR-014 | Sí | T024, T026, T044–T046, **T082** | |
| FR-015 | Sí | T021, T022, T027, T028, T049–T051, T068, **T083** | |
| FR-016 | Sí | T079, **T089** | |
| FR-017 | Sí | T015, T028, T039 | |
| FR-018 | Sí | T051, T059 | |
| FR-019 | Sí | T038, T068, T072, **T083**, **T088** | |
| FR-020 | Sí | T015, T068, T072, **T083** | |
| **FR-021** | **Sí (pendiente)** | **T082–T091** | Fase 8 completa |
| SC-001 | Sí | T079, T089, T090 | |
| SC-002 | Sí (demostración) | T066, T080 | Usabilidad; sólo se demuestra en el panel |
| SC-003 | Sí | T068, T083 | Los tramos se cargan con POST y después se consultan |
| SC-004 | Sí | T049–T051 | |
| SC-005 | Sí | T059, T064 | |

### Cobertura de campos con restricciones (`data-model.md`)

| Campo | Dónde se define | Tareas | Notas |
|-------|-----------------|--------|-------|
| `Superficie` (enum) | L9-16 | T005, T033, T060 | Coincide |
| `CodigoDeRuta.Valor` | L22 | T008, T070 | Coincide (usa `[0-9]`, R-05) |
| `CodigoDeTramo.Valor` y `CodigoDeTramo.Ruta` | L34-39 | T029, T052 | T086 los reutiliza con `TryCrear` sin repetir la regla |
| `Tramo.Id`, `.Codigo`, `.Ruta`, `.Superficie` | L47-50 | T030, T053 | Coincide |
| `Tramo.ProgresivaInicial` y `Tramo.ProgresivaFinal` | L51-52 | T030, T053 | El máximo `999999.999` coincide |
| `PedidoDeAlta.*` (4 campos) | L80-89 | T031, T033, T054 | Coincide |
| `tramos.*` (8 columnas) y `rutas.codigo` | L131-146 | T011, T012, T035 | Coincide. T087 lee con `ux_tramos_codigo` sin migración nueva, como dice L149-150 |
| `AltaDeTramoPedido.*` y `TramoRespuesta.*` | L172-173 | T038, T060, T072, **T088** | Coincide (sólo los cinco datos) |
| `CatalogoDeSuperficies.Valores` | L174 | T043 | Coincide |
| `TokenDeDesarrolloPedido.usuario` y `.rol`, `TokenDeDesarrolloRespuesta.token` | L175-176 | T010, T017 | Coincide: el máximo de 200 caracteres es el de `autor_alta` |

No hay citas sin resolver ni tareas que contradigan una restricción.

### Constitución

No hay conflictos:
- **III**: T086 reutiliza `CodigoDeTramo.TryCrear`, que ya existe en `src/EJ-N1.11.Tramos.Domain/Tramos/CodigoDeTramo.cs:30`, y T088 deja que la API sólo convierta un resultado nulo en 404.
- **IV**: el orden es pruebas → Application → Infrastructure → API, el punto se declara en OpenAPI (T084, T088) y no hay pantalla nueva.
- **VI**: la consulta tiene prueba de integración contra PostGIS (T083).
- **Definición de terminado**: T090 actualiza la documentación y T091 hace la demostración.

### Tareas sin requisito

Ninguna. T081 (convergencia) cumple la constitución III.

### Métricas

- Requisitos: 26 (21 FR y 5 SC)
- Tareas: 91, de las cuales 12 están pendientes: T066, T080 y T082–T091
- Cobertura: 100 % (26 de 26)
- Ambigüedades: 1 (U1)
- Duplicaciones: 1 (D1)
- Críticos: 0 (además, 0 de severidad alta)

### Próximos pasos

- Podés pasar a `/speckit-implement` para la fase 8 sin bloqueos.
- Antes de cerrar, conviene editar `tasks.md` para corregir I1 e I2. Son textos que T090 no corrige y que contradicen a FR-013.
- I3, I4, C1 y U1 se pueden juntar en una edición a mano de `data-model.md` y `plan.md`. C1 y la tabla de cobertura también caen dentro de T090.
- D1, si querés hacerlo, se resuelve con un ajuste de redacción en `/speckit-specify`.

Como no podés contestar en vivo, no apliqué nada. Si en una próxima corrida me pedís las ediciones para los 4 primeros hallazgos (I1, I2, I3 y C1), te las propongo como pares de texto «antes» y «después», listos para aplicar.
````

**Lo que se hizo con el informe:** nada. Los hallazgos (2 MEDIUM, 6 LOW) quedaron sin aplicar, y la sección 11 los lista.

### 8.3 Implement del cambio · `/speckit-implement`



**Reloj:** 245 s, 28 vueltas del agente. La sesión entera, pasada a texto: `sesiones/E2-3-implement.txt`.

**Consigna (literal):**

```text
/speckit-implement Sin interfaz interactiva: no puedo contestarte en vivo. La base de pruebas ya está levantada, y `TRAMOS_PRUEBAS_DB` ya está definida en el entorno donde corre `dotnet`: no levantes contenedores ni corras `docker`. Compilá y corré las pruebas con `dotnet`, desde la raíz del repositorio. Si una tarea no se puede hacer en este entorno (por ejemplo, levantar el sistema con `docker compose` o configurar el repositorio remoto), no la marques como hecha: dejala pendiente y decilo en el informe final. No hagas commit.
```

**El informe final del agente (literal):**

````markdown
## Resultado: la consulta por código está hecha y todas las pruebas pasan; T066, T080 y T091 siguen pendientes

Hice la fase 8 (la consulta de un tramo por su código, T082 a T090). No hice commit.

**Antes de empezar:**
- **Listas de control:** como no podía preguntarte en vivo, seguí con la implementación igual.

  | Checklist | Total | Marcados | Sin marcar | Estado |
  |---|---|---|---|---|
  | api.md | 35 | 0 | 35 | ✗ FAIL |
  | requirements.md | 16 | 13 | 3 | ✗ FAIL |

  Las dos son listas de revisión de los requisitos, no tareas de implementación, y no las toqué.
- **Hooks:** no existe `.specify/extensions.yml`, así que no hubo hooks que ejecutar, ni antes ni después.

**Lo que hice:**
- **Pruebas primero (T082–T084):** sumé los casos `CA_3_7` a `CA_3_10` en `ConsultarTramosTests.cs` (unitarias) y en `ConsultaTests.cs` (integración), y el punto `/tramos/codigo/{codigo}` en `ContratoOpenApiTests.cs`. Antes de implementar, el proyecto no compilaba porque faltaban `ObtenerPorCodigoAsync` y `CodigoConsultado`: ese fue el rojo esperado.
- **T085:** agregué `ObtenerPorCodigoAsync(CodigoDeTramo)` a `IRepositorioDeTramos` y al doble, que anota el código que recibe.
- **T086:** `ConsultarTramos.ObtenerPorCodigoAsync(string?)` normaliza y valida el código con `CodigoDeTramo.TryCrear`. Si el formato es inválido devuelve nulo sin consultar el repositorio.
- **T087:** `RepositorioDeTramos.ObtenerPorCodigoAsync` busca sin seguimiento por el código ya normalizado, usando `ux_tramos_codigo`. No hizo falta migración.
- **T088:** el punto `GET /tramos/codigo/{codigo}` (operación `ConsultarTramoPorCodigo`, política `PuedeConsultar`) responde 404 `ProblemDetails` con «No existe un tramo con ese código.» y declara 200, 401 y 404 en OpenAPI. La API no valida el código.
- **T089:** corrí el filtro de la tarea con `dotnet` y pasó: Application 13/13 y WebAPI 25/25. Después corrí la suite completa `dotnet test EJ-N1.11-Esqueleto.slnx`: **118 pruebas, 0 fallas**.

  | Proyecto | Pruebas |
  |---|---|
  | Application | 34 |
  | Domain | 26 |
  | Infrastructure | 10 |
  | WebAPI | 48 |

- **T090:** cada uno de `CA-3.7` a `CA-3.10` tiene al menos un método de prueba. La tabla «Cobertura de criterios» de `plan.md` ya nombraba los archivos reales, así que no la cambié.

**Pendientes (no los marqué como hechos):**
- **T091:** los escenarios 13 a 15 del quickstart necesitan `docker compose up -d --build`, que en este entorno no puedo correr.
- **T066 y T080:** venían pendientes de antes por el mismo motivo, porque también necesitan `docker compose`.

Lo que cubren esos escenarios ya está probado con la API en proceso contra la base de pruebas (`CA_3_7` a `CA_3_10`). Lo único que falta es verificarlo contra los contenedores.
````

### 8.4 Converge, vuelta 3 · «Converged»



**Reloj:** 67 s, 18 vueltas del agente. La sesión entera, pasada a texto: `sesiones/SK-9-converge-3.txt`.

**Consigna (literal):**

```text
/speckit-converge Sin interfaz interactiva: no puedo contestarte en vivo. No levantes contenedores ni corras `docker` ni `dotnet`. No hagas commit.
```

**El informe final del agente (literal):**

````markdown
## Resultado de la convergencia: ✅ convergido

El código cumple la spec, el plan y las tareas. **No modifiqué `tasks.md`**, que queda igual byte a byte, y no toqué ningún otro archivo. Respeté tus restricciones: no levanté contenedores, no corrí `docker` ni `dotnet` y no hice commit. Por eso todo lo que sigue sale de leer el código. **Ninguna prueba se ejecutó en esta pasada.**

No hay `.specify/extensions.yml`, así que no había hooks que correr, ni antes ni después.

### Qué revisé

- **Requisitos y criterios:** FR-001 a FR-021 y SC-001, SC-003, SC-004 y SC-005 (dejé afuera SC-002 porque es una medida de uso). También los 28 criterios, de CA-1.1 a CA-3.10, y los casos borde de la spec.
- **Decisiones del plan (14):**
  - capas y referencias entre proyectos;
  - validación en dos pasos: 400 y después 422;
  - índice único `ux_tramos_codigo` y conversión del error 23505;
  - clave foránea `fk_tramos_rutas`;
  - interceptor que registra fecha y autor;
  - JWT con las políticas `PuedeCargar` y `PuedeConsultar`;
  - los cinco puntos de la API en OpenAPI, con el esquema `Bearer` y el `enum` de superficie;
  - migraciones al arrancar sólo desde `compose.yaml`;
  - consulta por código: `CodigoDeTramo.TryCrear` y nulo → 404, según R-24;
  - el panel sólo referencia a Contracts;
  - las fijaciones de prueba están en espacios de nombres hijos.
- **Constitución:** los 9 principios. No encontré violaciones:
  - Las pruebas de referencias del esqueleto y los `Capa.cs` siguen como en el primer commit.
  - La corrección T081 sigue en pie: `Tramo.razor` ya no saca la ruta del código.
- **Tareas existentes:** T001 a T091, sin fiarme de las marcas de hecho.
- **Hallazgos:** 0 en total, sin faltantes, incompletos, contradicciones ni agregados no pedidos.

### Lo que falta

Hay tres tareas sin marcar en `tasks.md` que no son huecos nuevos. Las tres piden levantar contenedores, y por eso tampoco las agregué otra vez:

- **T066:** el servicio `panel` ya está en `compose.yaml`. Falta comprobarlo con `docker compose up`.
- **T080:** recorrer el quickstart de punta a punta.
- **T091:** probar los escenarios 13 a 15 por la API. Los leí contra el código y coinciden.

### Detalle de documentación, fuera del código

Dos textos de `tasks.md` quedaron atrasados desde el cambio de intención: la introducción dice «`CA-1.1` a `CA-3.6`» y las notas dicen «24 criterios». Hoy son de CA-1.1 a CA-3.10, 28 en total, como ya dicen el plan y la tabla de cobertura. Converge no puede corregir esos textos; si querés, los arreglás a mano.

### Próximo paso

Para el código del alcance especificado no hace falta otra pasada de `/speckit-implement`. Antes de pasar a revisión, conviene correr en un entorno con Docker estas tres cosas:

1. T066, T080 y T091.
2. `dotnet test EJ-N1.11-Esqueleto.slnx` con `TRAMOS_PRUEBAS_DB`, para confirmar en verde lo que acá sólo leí.
3. La definición de terminado de la constitución.
````

**Resultado:** «Converged» sobre el cambio: `tasks.md` igual byte a byte.

## 9. La comprobación propia, después del cambio

Después de la vuelta 3 de converge, sobre el mismo repositorio, con la base de pruebas levantada y sin tocar nada (2026-12-09T19:20-03:00):

```text
$ export TRAMOS_PRUEBAS_DB="Host=localhost;Port=5432;Database=tramos_pruebas;Username=tramos;Password=tramos"
$ dotnet test EJ-N1.11-Esqueleto.slnx --logger trx --results-directory .trx
Passed!  - Failed:     0, Passed:    26, Skipped:     0, Total:    26, Duration: 75 ms - Tramos.Domain.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    34, Skipped:     0, Total:    34, Duration: 80 ms - Tramos.Application.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 3 s - Tramos.Infrastructure.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    48, Skipped:     0, Total:    48, Duration: 6 s - Tramos.WebAPI.Tests.dll (net10.0)

$ grep -rhoE 'CA_[0-9]_[0-9]+' tests | sort -u | wc -l
28
```

(Se muestran sólo las cuatro líneas de resumen de `dotnet test`.) **Resultado:** 118 pruebas, 118 en verde: 102 de antes y 16 del cambio. Los 28 criterios (CA-1.1 a CA-3.10) están nombrados en alguna prueba.

## 10. La matriz criterio → prueba

Sale de dos lugares: los criterios de `specs/001-alta-tramo/spec.md` (cada uno con su clase de prueba pedida, `[U]` unitaria, `[I]` integración) y los archivos `.trx` de la corrida de la sección 9. La arma `matriz/matriz.py`:

```bash
python3 matriz/trx-a-tsv.py .trx > pruebas.tsv
bash matriz/mutar.sh > mutantes.log
python3 matriz/matriz.py specs/001-alta-tramo/spec.md pruebas.tsv mutantes.log
```

`pruebas.tsv` es la lista clase · método · resultado que sale de los `.trx`; `mutantes.log`, la salida de `matriz/mutar.sh` (abajo). Las tres órdenes van desde la raíz del repositorio, con el SDK y la base de pruebas como en la sección 9.

Una fila con una prueba que se llama `CA_x_y` no dice que la prueba proteja el criterio: una prueba sin `Assert` también la llena. Por eso la última columna dice si la prueba **se vio en rojo** con el criterio roto a propósito. Cada «mutante» es un cambio de una línea en el código que rompe un criterio (`matriz/mutantes.tsv`); `matriz/mutar.sh` aplica uno por vez sobre una copia del repositorio, corre la suite entera y anota qué pruebas quedan en rojo. 18 mutantes, para 21 de los 28 criterios.

**Resultado:** 28 filas, ninguna vacía. Cada criterio tiene las clases de prueba que pide la spec (las `[U][I]`, una de cada una). 21 criterios se vieron en rojo con un mutante; 7 no tienen mutante (columna «—»).

| Criterio | Clase pedida | Pruebas (clase · método) | Corrida | Vista en rojo |
| --- | --- | --- | --- | --- |
| CA-1.1 | [U][I] | AltaTests · `CA_1_1_Alta_valida_responde_201_y_guarda_el_tramo_de_la_ruta` (I)<br>DarDeAltaTramoTests · `CA_1_1_Pedido_valido_se_acepta_con_identificador_y_los_mismos_datos` (U) | 2 Passed | — |
| CA-1.2 | [I] | AltaTests · `CA_1_2_Fecha_y_autor_los_asigna_el_servidor_aunque_el_pedido_los_traiga` (I) | 1 Passed | M10 |
| CA-1.3 | [U][I] | AltaTests · `CA_1_3_Codigo_con_espacios_y_minusculas_se_guarda_normalizado` (I)<br>CodigoDeTramoTests · `CA_1_3_Codigo_con_espacios_y_minusculas_se_normaliza` (U) | 2 Passed | M01 |
| CA-1.4 | [I] | AltaTests · `CA_1_4_Usuario_de_consulta_recibe_403_y_no_se_guarda_nada` (I) | 1 Passed | M09 |
| CA-1.5 | [I] | AltaTests · `CA_1_5_Sin_usuario_identificado_recibe_401_y_no_se_guarda_nada` (I) | 1 Passed | — |
| CA-2.1 | [U] | ValidadorDeFormaDelAltaTests · `CA_2_1_Sin_codigo_el_pedido_esta_mal_formado` (U) | 3 Passed | M07 |
| CA-2.2 | [U] | CodigoDeTramoTests · `CA_2_2_Codigo_con_formato_invalido_se_rechaza_indicando_el_formato` (U) | 6 Passed | M02 |
| CA-2.3 | [U] | ValidadorDeFormaDelAltaTests · `CA_2_3_Superficie_ausente_o_fuera_del_catalogo_esta_mal_formada_e_indica_las_admitidas` (U) | 7 Passed | M08 |
| CA-2.4 | [U] | TramoTests · `CA_2_4_Progresiva_inicial_cero_se_acepta` (U)<br>TramoTests · `CA_2_4_Progresiva_inicial_negativa_se_rechaza` (U) | 2 Passed | M03 |
| CA-2.5 | [U] | TramoTests · `CA_2_5_Progresiva_final_igual_o_menor_que_la_inicial_se_rechaza` (U) | 2 Passed | M04 |
| CA-2.6 | [U] | TramoTests · `CA_2_6_Ceros_a_la_derecha_no_cuentan_como_decimales` (U)<br>TramoTests · `CA_2_6_Progresiva_con_mas_de_tres_decimales_se_rechaza` (U) | 2 Passed | M05 |
| CA-2.7 | [U] | DarDeAltaTramoTests · `CA_2_7_Con_codigo_de_formato_invalido_no_se_consultan_los_repositorios` (U)<br>DarDeAltaTramoTests · `CA_2_7_Ruta_inexistente_codigo_repetido_y_progresivas_se_informan_todos_juntos` (U)<br>RechazoDelAltaTests · `CA_2_7_Varias_reglas_incumplidas_responden_422_con_todos_los_motivos` (I)<br>TramoTests · `CA_2_7_Varias_reglas_incumplidas_se_informan_todas_juntas` (U) | 4 Passed | M01, M03, M05, M11, M12 |
| CA-2.8 | [I] | RechazoDelAltaTests · `CA_2_8_Codigo_repetido_se_rechaza_con_422_y_el_existente_no_cambia` (I) | 2 Passed | M01 |
| CA-2.9 | [I] | RechazoDelAltaTests · `CA_2_9_Tramo_de_una_ruta_inexistente_se_rechaza_con_422` (I) | 1 Passed | M11 |
| CA-2.10 | [I] | DarDeAltaTramoTests · `CA_2_10_Si_al_guardar_la_base_informa_codigo_duplicado_se_rechaza_como_codigo_existente` (U)<br>RechazoDelAltaTests · `CA_2_10_Dos_altas_simultaneas_con_el_mismo_codigo_dejan_un_201_y_un_422` (I)<br>UnicidadDelCodigoTests · `CA_2_10_Dos_contextos_que_guardan_el_mismo_codigo_a_la_vez_dejan_una_sola_fila` (I) | 3 Passed | M13 |
| CA-2.11 | [I] | RechazoDelAltaTests · `CA_2_11_Ningun_rechazo_deja_datos_guardados` (I) | 4 Passed | M09 |
| CA-2.12 | [I] | DarDeAltaTramoTests · `CA_2_12_Errores_de_forma_cortan_antes_de_evaluar_las_reglas` (U)<br>RechazoDelAltaTests · `CA_2_12_Errores_de_forma_y_de_reglas_responden_400_solo_con_los_de_forma` (I) | 2 Passed | — |
| CA-2.13 | [U] | TramoTests · `CA_2_13_Progresiva_igual_al_maximo_se_acepta` (U)<br>TramoTests · `CA_2_13_Progresiva_mayor_que_el_maximo_se_rechaza` (U) | 2 Passed | M06 |
| CA-3.1 | [I] | ConsultaTests · `CA_3_1_Por_identificador_devuelve_exactamente_los_cinco_datos_publicos` (I) | 1 Passed | — |
| CA-3.2 | [I] | ConsultaTests · `CA_3_2_Identificador_inexistente_responde_404` (I) | 1 Passed | — |
| CA-3.3 | [I] | ConsultaTests · `CA_3_3_Los_tramos_de_una_ruta_salen_ordenados_por_progresiva_de_origen` (I) | 1 Passed | M14, M18 |
| CA-3.4 | [I] | ConsultaTests · `CA_3_4_Una_ruta_existente_sin_tramos_devuelve_lista_vacia` (I) | 1 Passed | — |
| CA-3.5 | [I] | ConsultaTests · `CA_3_5_Usuarios_de_consulta_y_de_carga_obtienen_200_en_los_dos_puntos` (I) | 2 Passed | M01 |
| CA-3.6 | [I] | ConsultaTests · `CA_3_6_Sin_usuario_identificado_recibe_401_en_los_dos_puntos` (I) | 1 Passed | — |
| CA-3.7 | [U][I] | ConsultaTests · `CA_3_7_Por_codigo_devuelve_exactamente_los_cinco_datos_publicos` (I)<br>ConsultarTramosTests · `CA_3_7_Por_codigo_normaliza_y_devuelve_el_tramo` (U) | 4 Passed | M01, M16, M18 |
| CA-3.8 | [U][I] | ConsultaTests · `CA_3_8_Codigo_sin_tramo_o_con_formato_invalido_responde_404` (I)<br>ConsultarTramosTests · `CA_3_8_Por_codigo_con_formato_invalido_devuelve_nulo_sin_consultar` (U)<br>ConsultarTramosTests · `CA_3_8_Por_codigo_sin_tramo_devuelve_nulo` (U) | 8 Passed | M15, M16, M18 |
| CA-3.9 | [I] | ConsultaTests · `CA_3_9_Usuarios_de_consulta_y_de_carga_obtienen_200_por_codigo` (I) | 2 Passed | M16, M18 |
| CA-3.10 | [I] | ConsultaTests · `CA_3_10_Sin_usuario_identificado_recibe_401_por_codigo` (I) | 1 Passed | M17 |

(U) = proyecto de pruebas de Domain o de Application; (I) = Infrastructure o WebAPI, contra la base. «Corrida»: cuántos casos de esas pruebas corrieron y cómo terminaron (un método con varios casos cuenta cada caso).

**Los mutantes, uno por uno** (`matriz/mutantes.tsv`; corrida del 2026-12-09, de 19:21 a 19:33):

| Mutante | Archivo | Qué rompe (criterio) | Pruebas en rojo | ¿Rojo en una prueba del criterio? |
| --- | --- | --- | --- | --- |
| M01 | `CodigoDeRuta.cs` | CA-1.3: el código no se normaliza | 12: `CA_1_3_Codigo_con_espacios_y_minusculas_se_guarda_normalizado`, `CA_1_3_Codigo_con_espacios_y_minusculas_se_normaliza`, `CA_2_7_Ruta_inexistente_codigo_repetido_y_progresivas_se_informan_todos_juntos`, `CA_2_8_Codigo_repetido_se_rechaza_con_422_y_el_existente_no_cambia`, `CA_3_5_Usuarios_de_consulta_y_de_carga_obtienen_200_en_los_dos_puntos`, `CA_3_7_Por_codigo_devuelve_exactamente_los_cinco_datos_publicos`, `CA_3_7_Por_codigo_normaliza_y_devuelve_el_tramo`, `Los_tres_prefijos_de_ruta_se_admiten`, `Por_ruta_normaliza_el_codigo_antes_de_consultar`, `Se_normaliza_recortando_y_pasando_a_mayusculas`, `Un_tramo_valido_tiene_identificador_y_la_ruta_de_su_codigo` | sí |
| M02 | `CodigoDeTramo.cs` | CA-2.2: el formato acepta cualquier carácter | 1: `CA_2_2_Codigo_con_formato_invalido_se_rechaza_indicando_el_formato` | sí |
| M03 | `Tramo.cs` | CA-2.4: se acepta una progresiva negativa | 5: `CA_2_4_Progresiva_inicial_negativa_se_rechaza`, `CA_2_7_Con_codigo_de_formato_invalido_no_se_consultan_los_repositorios`, `CA_2_7_Ruta_inexistente_codigo_repetido_y_progresivas_se_informan_todos_juntos`, `CA_2_7_Varias_reglas_incumplidas_responden_422_con_todos_los_motivos`, `CA_2_7_Varias_reglas_incumplidas_se_informan_todas_juntas` | sí |
| M04 | `Tramo.cs` | CA-2.5: final igual a la inicial se acepta | 1: `CA_2_5_Progresiva_final_igual_o_menor_que_la_inicial_se_rechaza` | sí |
| M05 | `Tramo.cs` | CA-2.6: se aceptan cuatro decimales | 4: `CA_2_6_Progresiva_con_mas_de_tres_decimales_se_rechaza`, `CA_2_7_Ruta_inexistente_codigo_repetido_y_progresivas_se_informan_todos_juntos`, `CA_2_7_Varias_reglas_incumplidas_responden_422_con_todos_los_motivos`, `CA_2_7_Varias_reglas_incumplidas_se_informan_todas_juntas` | sí |
| M06 | `Tramo.cs` | CA-2.13: se acepta pasar el máximo | 1: `CA_2_13_Progresiva_mayor_que_el_maximo_se_rechaza` | sí |
| M07 | `ValidadorDeFormaDelAlta.cs` | CA-2.1: código vacío o en blanco no es falta de forma | 2: `CA_2_1_Sin_codigo_el_pedido_esta_mal_formado` | sí |
| M08 | `ValidadorDeFormaDelAlta.cs` | CA-2.3: la superficie acepta mayúsculas distintas | 1: `CA_2_3_Superficie_ausente_o_fuera_del_catalogo_esta_mal_formada_e_indica_las_admitidas` | sí |
| M09 | `TramosEndpoints.cs` | CA-1.4: el usuario de consulta puede dar de alta | 2: `CA_1_4_Usuario_de_consulta_recibe_403_y_no_se_guarda_nada`, `CA_2_11_Ningun_rechazo_deja_datos_guardados` | sí |
| M10 | `RegistroDeEscrituraInterceptor.cs` | CA-1.2: el autor no es el usuario del pedido | 2: `Al_guardar_un_tramo_se_registran_la_hora_del_reloj_y_el_autor`, `CA_1_2_Fecha_y_autor_los_asigna_el_servidor_aunque_el_pedido_los_traiga` | sí |
| M11 | `DarDeAltaTramo.cs` | CA-2.9: no se mira si la ruta existe | 2: `CA_2_7_Ruta_inexistente_codigo_repetido_y_progresivas_se_informan_todos_juntos`, `CA_2_9_Tramo_de_una_ruta_inexistente_se_rechaza_con_422` | sí |
| M12 | `DarDeAltaTramo.cs` | CA-2.8: no se consulta si el código ya existe | 1: `CA_2_7_Ruta_inexistente_codigo_repetido_y_progresivas_se_informan_todos_juntos` | **no** |
| M13 | `RepositorioDeTramos.cs` | CA-2.10: el duplicado simultáneo no se traduce | 4: `CA_2_10_Dos_altas_simultaneas_con_el_mismo_codigo_dejan_un_201_y_un_422`, `CA_2_10_Dos_contextos_que_guardan_el_mismo_codigo_a_la_vez_dejan_una_sola_fila`, `Tras_un_duplicado_el_contexto_queda_sin_la_entrada_fallida`, `executing DbCommand ` | sí |
| M14 | `RepositorioDeTramos.cs` | CA-3.3: la ruta sale en orden inverso | 1: `CA_3_3_Los_tramos_de_una_ruta_salen_ordenados_por_progresiva_de_origen` | sí |
| M15 | `ConsultarTramos.cs` | CA-3.8: un código de formato inválido rompe la consulta | 6: `CA_3_8_Codigo_sin_tramo_o_con_formato_invalido_responde_404`, `CA_3_8_Por_codigo_con_formato_invalido_devuelve_nulo_sin_consultar` | sí |
| M16 | `TramosEndpoints.cs` | CA-3.9: el usuario de consulta no puede consultar por código | 6: `CA_3_7_Por_codigo_devuelve_exactamente_los_cinco_datos_publicos`, `CA_3_8_Codigo_sin_tramo_o_con_formato_invalido_responde_404`, `CA_3_9_Usuarios_de_consulta_y_de_carga_obtienen_200_por_codigo` | sí |
| M17 | `TramosEndpoints.cs` | CA-3.10: se consulta por código sin usuario identificado | 1: `CA_3_10_Sin_usuario_identificado_recibe_401_por_codigo` | sí |
| M18 | `RepositorioDeTramos.cs` | CA-3.7: la búsqueda por código no encuentra el tramo | 7: `CA_3_3_Los_tramos_de_una_ruta_salen_ordenados_por_progresiva_de_origen`, `CA_3_7_Por_codigo_devuelve_exactamente_los_cinco_datos_publicos`, `CA_3_8_Codigo_sin_tramo_o_con_formato_invalido_responde_404`, `CA_3_9_Usuarios_de_consulta_y_de_carga_obtienen_200_por_codigo`, `ExisteCodigo_responde_segun_lo_guardado` | sí |

Dos cosas que mostró la corrida:

- **M12 no lo encontró ninguna prueba de CA-2.8.** Con el caso de uso sin mirar si el código existe, las pruebas de CA-2.8 siguen en verde. Lo que lo explica, por lectura del código y sin medirlo: el índice único de la base rechaza igual el duplicado, y la API lo traduce al mismo 422. Lo encontró una prueba de CA-2.7, la que junta varios motivos. La fila de CA-2.8 está llena y la prueba pasa, pero no protege lo que dice el criterio en la capa de Application.
- **Dos corridas en rojo que no se repitieron.** Con M01 y con M14, la primera corrida de la solución entera dio 35 pruebas de WebAPI en rojo. El proyecto de WebAPI, corrido solo con el mismo mutante dos veces, dio 5 (M01) y 1 (M14), siempre las mismas. La tabla usa esas. La causa de las 35 no se buscó: SIN VERIFICAR.

## 11. Lo que queda

- **T066, T080 y T091** siguen sin marcar en `tasks.md`: piden levantar el sistema con `docker compose`, y las consignas no lo dejaban. El sistema se levantó con su `compose.yaml` en EJ-N8.17, desde cero, y el alta se probó ahí en un navegador. `tasks.md` es del agente: las marcas no se tocaron.
- **Los hallazgos de analyze sobre el cambio** (sección 8.2) quedaron sin aplicar. Comparar los documentos entre sí es de analyze: converge compara el código con la spec, y no vuelve tarea un texto viejo de `tasks.md` ni lo corrige, aunque puede mencionarlo. En la vuelta 3 lo mencionó (sección 8.4, «Detalle de documentación»): `tasks.md` todavía dice «`CA-1.1` a `CA-3.6`» y «24 criterios», y el archivo quedó igual.
- **Los 7 criterios sin mutante** (CA-1.1, CA-1.5, CA-2.12, CA-3.1, CA-3.2, CA-3.4 y CA-3.6) tienen prueba en verde, pero no se los vio fallar.
- **Las listas de control** (`checklists/`) siguen como quedaron en la sección 4.
