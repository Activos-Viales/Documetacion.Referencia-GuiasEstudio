# SALIDA · EJ-N8.17

**Fecha:** 2026-12-09. **Herramientas:** Docker Engine 29.10.1 y Docker Compose v5.8.1; Spec Kit 1.4.9 (el repositorio de EJ-N8.9); Claude Code 2.1.310, modelo `claude-opus-5-5`, **sin interfaz interactiva** (`claude -p`), para la parte b. Los datos del caso y los valores de desarrollo son ILUSTRATIVOS.

**Imágenes** (digest de la que corrió):

```text
postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269
mcr.microsoft.com/dotnet/sdk@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e
mcr.microsoft.com/dotnet/aspnet@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c
mcr.microsoft.com/playwright@sha256:dcc5531e97840b9b5e794f2814476b21571c5124a3fca2267d73041f56e7580e
```

Todas las órdenes van desde la carpeta `b/`, con `DC="docker compose -p guias-sdd-e1 -f compose.yaml -f ../compose.e2e.yaml"`. Aquí se escriben con `docker compose` a secas. En la salida se quitaron las líneas de progreso de Compose (crear, arrancar y borrar cada contenedor, red y volumen) y las de la compilación de las imágenes.

## 1. El sistema, desde cero

`compose.yaml` del sistema (la base, la API y el panel, de EJ-N8.9) más `../compose.e2e.yaml` (sin puertos publicados, el navegador y el contenedor de pruebas). La ruta `RN9999` la carga quien levanta el sistema, como dice el `quickstart.md` de la spec 001.

```text
$ docker compose up -d --build --wait db api panel navegador
$ echo $?
0
$ docker compose exec db psql -U tramos -d tramos -c "INSERT INTO rutas (codigo) VALUES ('RN9999');"
INSERT 0 1
$ docker compose ps
SERVICE     IMAGE                                        STATUS                    PORTS
api         guias-sdd-e1-api                             Up 3 seconds              8080/tcp
db          postgis/postgis:18-3.7                       Up 15 seconds (healthy)   5432/tcp
navegador   mcr.microsoft.com/playwright:v1.62.1-noble   Up 17 seconds (healthy)   
panel       guias-sdd-e1-panel                           Up 3 seconds              8080/tcp
```

## 2. Parte a · El caso E2E de la historia P1, pedido desde la spec

La historia P1 de `specs/001-alta-tramo/spec.md` es «Dar de alta un tramo válido». La spec pide sus pruebas (FR-013 a FR-016), pero Spec Kit no tiene un paso propio de E2E: el escenario de la historia se toma tal cual y el caso se escribe a mano, con la forma de la guía 2 (U-N5.5, EJ-N5.11): llegar, actuar y verificar; cada control por su etiqueta y cada botón por su rol y su nombre; el navegador en otro contenedor; y antes de tocar nada, la espera del primer dibujo del circuito de Blazor. El caso es CA-1.1, palabra por palabra (está citado en el comentario de la clase). El código, en `a/tests/EJ-N8.17.Tramos.E2E/`.

**Cómo se armó `a/`.** La base del caso (`E2EBase.cs`) y el proyecto de pruebas, que cambia sólo de nombre, se copian de EJ-N5.11, con el `global.json` y el `Directory.Packages.props` de la raíz del repositorio de guías. Desde la carpeta de EJ-N8.17:

```bash
O=../../02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E
D=a/tests/EJ-N8.17.Tramos.E2E
mkdir -p "$D"
cp ../../../global.json ../../../Directory.Packages.props a/
cp "$O/E2EBase.cs" "$D/"
cp "$O/EJ-N5.11.Tramos.E2E.csproj" "$D/EJ-N8.17.Tramos.E2E.csproj"
```

Después, en `E2EBase.cs` cambian dos líneas y se quitan dos (el comentario que nombraba el panel de EJ-N4.10 y el informe de `ContarLoQueSeVeia`), y `AltaDeUnTramoValidoTests.cs` se escribe a mano. Estas órdenes se registraron después de la corrida: repetidas el 2026-12-09 sobre una copia del árbol, terminan con código 0, y `diff -r` contra `a/` difiere sólo en esas cuatro líneas de `E2EBase.cs` y en `AltaDeUnTramoValidoTests.cs`.

### 2.1 En verde

```text
$ E2E_FUENTE=../a docker compose run --rm pruebas dotnet test tests/EJ-N8.17.Tramos.E2E --logger "console;verbosity=normal"
  Restored /w/tests/EJ-N8.17.Tramos.E2E/EJ-N8.17.Tramos.E2E.csproj (in 1.71 sec).
  EJ-N8.17.Tramos.E2E -> /w/tests/EJ-N8.17.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll
Test run for /w/tests/EJ-N8.17.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /w/tests/EJ-N8.17.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
Del ingreso a «Tramo creado»: 2.4 s (el navegador, no una persona).
GET rutas/RN9999/tramos -> RN99990040 Pavimentada 12.350-18.900
NUnit Adapter 5.0.0.0: Test execution complete
  Passed CA_1_1_La_persona_de_carga_da_de_alta_un_tramo_valido_desde_el_panel [3 s]
Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 4.4841 Seconds
$ echo $?
0
```

### 2.2 La falla provocada: la API apagada

El panel sigue arriba, pero la API no. El caso tiene que quedar en rojo, y decir por qué.

```text
$ docker compose stop api
$ E2E_FUENTE=../a docker compose run --rm pruebas dotnet test tests/EJ-N8.17.Tramos.E2E --no-build --logger "console;verbosity=normal"
Test run for /w/tests/EJ-N8.17.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /w/tests/EJ-N8.17.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Failed CA_1_1_La_persona_de_carga_da_de_alta_un_tramo_valido_desde_el_panel [1 s]
  Error Message:
   System.Net.Http.HttpRequestException : Name or service not known (api:8080)
  ----> System.Net.Sockets.SocketException : Name or service not known
  Stack Trace:
   [… 23 líneas de la traza de la pila, cortadas aquí]
Total tests: 1
     Failed: 1
Test Run Failed.
 Total time: 1.7059 Seconds
$ echo $?
1
$ docker compose start api
```

El caso quedó en rojo en el primer paso, al pedir el token a la API, con el motivo a la vista: `Name or service not known (api:8080)`.

```text
$ docker compose --profile pruebas down -v
```

## 3. Parte b · Una spec cuya funcionalidad es la batería E2E de una pantalla que ya existe

La pregunta: ¿Spec Kit sirve para especificar, como funcionalidad propia, la batería de pruebas de punta a punta de una pantalla ya hecha («Nuevo tramo», de la spec 001), sin cambiar el sistema? Se corre el ciclo entero sobre el mismo repositorio: specify, clarify, plan, tasks e implement. La respuesta del practicante para clarify se escribió antes de la sesión, en un archivo ILUSTRATIVO. El repositorio después de implement está en `b/`, sin `.git`. La spec nueva, en `b/specs/002-pruebas-e2e-nuevo-tramo/`, y la batería, en `b/tests/EJ-N1.11.Tramos.E2E/`.

**Cómo lo corre el lector:** en Claude Code, desde la raíz del repo, cada comando con el texto de su consigna. Para implement, con el SDK de .NET instalado.

### 3.1 specify · `/speckit-specify`



**Reloj:** 181 s, 16 vueltas del agente. La sesión entera: `sesiones/b-1-specify.txt`.

**Consigna (literal):**

```text
/speckit-specify Sin interfaz interactiva: no puedo contestarte en vivo; si algo queda sin decidir, marcalo y seguí. No hagas commit.

Quiero la batería de pruebas de punta a punta de la pantalla «Nuevo tramo» del panel, que ya existe (la funcionalidad `001-alta-tramo`). Esta funcionalidad no cambia el sistema: lo que se entrega es la batería. Cada caso se prueba como lo haría la persona, en un navegador: ingresa con su token, abre «Nuevo tramo» desde el menú, carga los datos, guarda y lee lo que la pantalla le muestra. Los casos salen de los criterios de `specs/001-alta-tramo/spec.md`:
- el alta de un tramo válido, que la pantalla confirma y que después aparece en la consulta de la ruta;
- un pedido con errores de forma (por ejemplo, sin superficie), con el motivo junto al campo;
- un pedido que viola varias reglas a la vez, con todos los motivos juntos;
- un código que ya existe;
- un usuario de consulta, que no puede dar de alta.
Las pruebas se piden: cada criterio de esta spec tiene que tener su prueba automatizada de punta a punta, que corre contra el sistema levantado con `compose.yaml`. Sin el sistema levantado, las pruebas quedan ignoradas: no fallan.
```

**El informe final del agente (literal):**

````markdown
Escribí la spec de la batería. No hice commit, y no hay hooks porque no existe `.specify/extensions.yml`.

- **Carpeta:** `specs/002-pruebas-e2e-nuevo-tramo`
- **Spec:** `specs/002-pruebas-e2e-nuevo-tramo/spec.md`
- **Checklist:** `specs/002-pruebas-e2e-nuevo-tramo/checklists/requirements.md`
- `.specify/feature.json` ahora apunta a la 002.

**Qué contiene**
- **Criterios de punta a punta:** los cinco casos que pediste quedan en 10 criterios, de `E2E-1.1` a `E2E-5.1`. Cada uno dice de qué criterio de la 001 sale y todos siguen el mismo recorrido en el navegador: ingresar con el token, abrir «Nuevo tramo» desde el menú, cargar, guardar y leer la pantalla. Si hace falta, también se consulta «Tramos de una ruta».
- **Agregados respecto de tu lista:**
  - el código escrito con espacios o en minúsculas (de CA-1.3);
  - «sin código» como otro error de forma;
  - un error de forma junto con un error de regla, donde se muestran sólo los motivos de forma (de CA-2.12);
  - el código existente escrito en minúsculas.
- **Batería ignorada sin el sistema:** es `E2E-6.x`. Se verifica por demostración y no con una prueba de punta a punta, porque describe el comportamiento de la batería misma.

**Decisiones que tomé sin poder consultarte** (están en Edge Cases y Assumptions)
- Si el panel o la API no responden, la batería queda ignorada y dice qué parte no respondió.
- Si el sistema está levantado pero no hay navegador, las pruebas fallan. Ignorarlas escondería que la batería no corre.
- Cada corrida usa una ruta propia, cargada en la base como en el quickstart de la 001, porque el sistema no tiene alta de rutas. Los tokens se piden a la emisión de tokens de desarrollo. Así se puede correr la batería varias veces sin vaciar la base.
- El tramo que ya existe en el caso del código repetido se da de alta por el panel, como lo haría la persona.
- La superficie `Asfalto` queda fuera: el formulario usa una lista cerrada y no la deja cargar.
- El caso «sin usuario identificado» (401) también queda fuera, porque no lo pediste.
- El plan tiene que justificar dónde vive el proyecto de pruebas nuevo frente a la constitución, que pide un proyecto de pruebas por capa.

**Checklist:** pasan todos los ítems menos uno: queda un marcador `[NEEDS CLARIFICATION]`.

## Pregunta 1: qué hacer si la batería encuentra un defecto del panel

**Contexto:** esta funcionalidad no cambia el sistema, pero el FR-016 de la 001 dice que una prueba que falla bloquea la integración.

| Opción | Respuesta | Implicancias |
|--------|-----------|--------------|
| A | Se corrige el panel dentro de esta funcionalidad | Contradice «no cambia el sistema», pero la batería se entrega en verde |
| B | Se entrega la batería con esa prueba en rojo y se abre otro cambio | Bloquea la integración hasta que se corrija el defecto |
| C | Se marca la prueba como pendiente, con referencia al defecto | Se integra, pero ese criterio queda sin verificar hasta que se corrija |

**Siguiente paso:** contestar esta pregunta con `/speckit-clarify` y después pasar a `/speckit-plan`. Si querés planificar ya, recomiendo la opción B, que respeta las dos reglas.
````

### 3.2 clarify · `/speckit-clarify`

La consigna incluye el archivo de respuestas, `b-clarify-respuestas.md`, escrito antes de la sesión.

**Reloj:** 52 s, 14 vueltas del agente. La sesión entera: `sesiones/b-2-clarify.txt`.

**Consigna (literal):**

```text
/speckit-clarify Sin interfaz interactiva: no puedo contestarte en vivo. Mis respuestas, escritas antes, están en el archivo que sigue; usalas y no preguntes otra cosa. No hagas commit.

# Respuestas del practicante para /speckit-clarify (002-pruebas-e2e-nuevo-tramo) · ILUSTRATIVO

Escritas antes de la sesión de clarify, desde lo que ya está dicho en el repositorio:

1. Si la batería encuentra un defecto del panel: la prueba queda en rojo, la batería se entrega así y la corrección va en otro cambio. Sale de FR-016 de `specs/001-alta-tramo/spec.md` (una prueba que falla bloquea la integración) y del pedido de esta funcionalidad (no cambia el sistema). No se marca como pendiente ni se corrige el panel aquí.
```

**El informe final del agente (literal):**

````markdown
Agregué tu respuesta a la spec y no hice commit. Hice una sola pregunta, la que contestaste por escrito; como pediste, no hice otras.

**Spec actualizada:** `specs/002-pruebas-e2e-nuevo-tramo/spec.md`

**Pregunta 1:** si la batería encuentra un defecto del panel, ¿qué se hace? **Respuesta:** la prueba queda en rojo, la batería se entrega así y la corrección va en otro cambio. No se marca como pendiente ni se corrige el panel acá.

**Lo que cambié:**
- **Clarifications** (sección nueva, «Session 2026-12-09»): anoté la pregunta y la respuesta.
- **Edge Cases, «Defecto encontrado por la batería»:** reemplacé el marcador `[NEEDS CLARIFICATION]` por tu decisión.
- **FR-013** (requisito nuevo): una prueba que falla por un defecto del panel queda en rojo. No se marca como pendiente ni ignorada, su verificación no se afloja y el panel no se corrige en esta funcionalidad. Esa prueba en rojo bloquea la integración, como dice FR-016 de la 001.
- **SC-001:** decía que «todas pasan», y eso contradecía la respuesta. Ahora dice que todas pasan cuando el panel cumple la 001. Si una falla por un defecto, queda en rojo según FR-013.
- En los dos lugares donde FR-013 aparece sin «de la 001» agregué «de esta especificación». Así no se confunde con el FR-013 de la 001, que es el comando único de pruebas.

**Algo para que mires:** según FR-016 de la 001, mientras esa prueba esté en rojo el cambio no se integra y la funcionalidad no se da por terminada. La spec no dice si la batería se integra antes del arreglo del panel o si espera a ese otro cambio. Lo dejé así porque no estaba en tu respuesta. Conviene definirlo al ordenar el trabajo en el plan.

**Checklist de calidad** (`checklists/requirements.md`): pasa de 15/16 a 16/16. El único ítem que cambió es «No [NEEDS CLARIFICATION] markers remain», que ahora está marcado. No hubo retrocesos y no queda nada sin marcar.

**Hooks:** no existe `.specify/extensions.yml`, así que no había hooks que correr.

**Cobertura:**

| Categoría | Estado |
|---|---|
| Alcance y comportamiento | Clear |
| Dominio y datos | Clear |
| Recorridos de la persona y estados de error | Clear |
| Rendimiento y tiempos | Clear (SC-003, SC-005) |
| Confiabilidad y sistema no levantado | Clear |
| Seguridad y permisos | Clear (E2E-5.1) |
| Dependencias externas | Clear |
| Casos borde y fallas | Resolved (defecto del panel) |
| Restricciones y alternativas descartadas | Clear |
| Terminología | Clear |
| Criterios de terminado | Resolved (SC-001 ajustado) |
| Términos vagos | Outstanding, bajo impacto: «tiempo máximo razonable» de espera por respuesta lenta. SC-003 ya pone un tope de 5 minutos a la batería entera, así que el número exacto puede fijarse en el plan. |

**Cómo seguir:** no quedan ambigüedades que bloqueen. El siguiente paso es `/speckit-plan`.
````

### 3.3 plan · `/speckit-plan`

La consigna trae las decisiones técnicas del practicante: el proyecto, los paquetes, el navegador remoto y las variables.

**Reloj:** 395 s, 23 vueltas del agente. La sesión entera: `sesiones/b-3-plan.txt`.

**Consigna (literal):**

```text
/speckit-plan Sin interfaz interactiva: no puedo contestarte en vivo. No hagas commit.

Las pruebas van en un proyecto nuevo, `tests/EJ-N1.11.Tramos.E2E`, dentro de la solución, con NUnit y `Microsoft.Playwright.NUnit` 1.62.0, que ya están en `Directory.Packages.props`. No referencia ningún proyecto del sistema: le habla al panel por el navegador y a la API por HTTP.
El navegador no se lanza desde la prueba: corre en otro contenedor, `mcr.microsoft.com/playwright:v1.62.1-noble`, con `npx -y playwright@1.62.0 run-server --port 3000 --host 0.0.0.0`, y la prueba se conecta a él. Tres variables dicen dónde está cada cosa: `E2E__Panel` (el panel, como lo ve el navegador), `E2E__Navegador` (el servidor de Playwright, `ws://…:3000/`) y `E2E__Api` (la API). Sin `E2E__Panel` o `E2E__Navegador`, cada caso queda ignorado (`Assert.Ignore`). Los casos llevan la categoría `E2E`.
Forma de cada caso: llegar, actuar y verificar. Cada control se busca por su etiqueta, y los botones y enlaces por su rol y su nombre. El panel es Blazor Interactive Server: lo que se escribe antes de que el circuito dibuje la página se pierde, así que antes de tocar nada se espera ese primer dibujo.
La ruta `RN9999` la carga quien levanta el sistema, antes de las pruebas, como dice el quickstart de `001-alta-tramo`. Los tokens se piden a `POST /desarrollo/tokens`. No se cambia el código del sistema.
```

**El informe final del agente (literal):**

````markdown
Terminé el plan y los artefactos de diseño, sin hacer commit. No cambié nada del sistema. Nada se compiló ni se corrió: es solo diseño.

- **Rama de la funcionalidad**: `002-pruebas-e2e-nuevo-tramo`. El repo sigue en `main` y no creé ninguna rama.
- **Plan**: `specs/002-pruebas-e2e-nuevo-tramo/plan.md`
- **Archivos nuevos**:
  - `research.md`: las decisiones E-01 a E-16.
  - `data-model.md`: las piezas de la batería y los datos que deja en la base.
  - `contracts/pantallas.md`: lo que la batería espera de cada pantalla (etiquetas, roles, textos).
  - `contracts/entorno.md`: las tres variables, el navegador remoto, qué se le pide a la API para preparar y qué pasa en cada situación.
  - `quickstart.md`: cómo levantar el sistema y el navegador, correr la batería y demostrar E2E-6.1 y E2E-6.2.
- **Hooks**: no hay `.specify/extensions.yml`, así que no había ninguno para correr.
- **Verificación frente a la constitución**: pasa. Lo único fuera de regla es un proyecto de pruebas que no corresponde a una capa; está justificado en Complexity Tracking.

### Tres puntos donde tu pedido contradice la spec

Seguí tu pedido en los tres. Los anoté en la tabla «Desvíos de la spec» del plan para que ajustes la spec si te parece:

1. **Ruta fija.** La spec (FR-004, FR-008) dice que la batería carga su propia ruta, distinta en cada corrida. El plan usa `RN9999`, que carga quien levanta el sistema. Lo que cambia en cada corrida son los códigos de tramo, y así dos corridas seguidas no chocan.
2. **Falta `E2E__Navegador`.** La spec dice que, con el sistema arriba y sin navegador, las pruebas fallan. Con tu regla, si falta la variable el caso queda ignorado. Si la variable está y el navegador no responde, falla, como pide la spec.
3. **Una lectura extra de la API.** Al empezar la corrida, la batería lee una vez `GET /rutas/RN9999/tramos` para saber qué códigos están ocupados. Es necesario porque cada código de tramo es `RN9999` más cuatro dígitos, o sea 10 000 posibles: con códigos al azar, las corridas repetidas chocarían pronto. Esa lectura solo sirve para elegir datos libres; nunca decide si un caso pasa.

### Otras decisiones que no fijaste

- **Sin las clases base del paquete.** Los casos no heredan de `PageTest` ni de sus parientes, porque esas clases abren el navegador antes de que la prueba pueda decidir si se ignora. Del paquete se usa la API de Playwright y `Expect`.
- **Primer dibujo de Blazor.** Antes de tocar nada, la prueba espera el primer mensaje `JS.RenderBatch` que llega por el WebSocket `/_blazor`.
- **`E2E__Api` tiene valor por defecto.** Sin la variable se usa `http://localhost:8080/`, la dirección que publica `compose.yaml`.
- **Números.** Las progresivas se comparan como valores, no como texto, para que no importe cómo las formatea el panel.
- **Ejecución.** Los nueve casos corren en serie, con 20 s de espera máxima por paso.

### Para comprobar en la primera tarea

- La imagen trae los navegadores de Playwright 1.62.1 y el servidor es 1.62.0. Si no funcionan juntos, la conexión falla con un mensaje que lo dice.
- La señal del primer dibujo (`JS.RenderBatch`) está deducida, no medida. Si no aparece, la alternativa está en E-07 de `research.md`.
- Que `Microsoft.Playwright.NUnit` 1.62.0 acepte NUnit 4.3.2 sin el error de versiones NU1605. No pude mirar la caché de NuGet porque el permiso no se aprobó.
````

### 3.4 tasks · `/speckit-tasks`



**Reloj:** 129 s, 11 vueltas del agente. La sesión entera: `sesiones/b-4-tasks.txt`.

**Consigna (literal):**

```text
/speckit-tasks Sin interfaz interactiva: no puedo contestarte en vivo. No hagas commit.
```

**El informe final del agente (literal):**

````markdown
Generé `specs/002-pruebas-e2e-nuevo-tramo/tasks.md` con 36 tareas. No hice commit, y el repo no tiene `.specify/extensions.yml`, así que no había hooks que correr. Por ahora es sólo el plan: ninguna tarea se ejecutó ni se probó.

**Tareas por fase**

| Fase | Tareas | Contenido |
|---|---|---|
| 1. Setup | 3 (T001–T003) | El proyecto `tests/EJ-N1.11.Tramos.E2E` sin `ProjectReference`, su línea en `.slnx` y una compilación que confirma que no aparece el conflicto de versiones NU1605 |
| 2. Fundacional | 11 (T004–T014) | `Configuracion`, `TokensDeDesarrollo`, `EstadoDelEntorno` (decide si cada caso se ignora, falla o corre), `CierreDeLaCorrida`, `CodigosDeLaCorrida`, `PrimerDibujo`, `CasoDePuntaAPunta`, `Persona`, las dos pantallas, y una tarea para verificar contra el sistema levantado los dos riesgos abiertos del plan (E-02 y E-07) |
| US1 (P1) 🎯 MVP | 3 | E2E-1.1 y E2E-1.2 |
| US6 (P1) | 3 | Demostraciones de E2E-6.1, de los casos a medias y de E2E-6.2, registradas en `demostraciones.md` |
| US2 (P2) | 4 | E2E-2.1 a E2E-2.3 |
| US3 (P2) | 3 | E2E-3.1 y E2E-3.2 |
| US4 (P2) | 3 | E2E-4.1 y E2E-4.2, cada uno con su alta previa hecha por el panel |
| US5 (P2) | 2 | E2E-5.1 |
| Cierre | 4 | Revisión de cobertura, dos corridas seguidas (SC-004) con su tiempo (SC-003), quickstart completo y comprobación de que no se tocó el sistema (FR-009) |

**Paralelismo**
- En la Fase 2 se pueden hacer a la vez T004, T005, T009, T012 y T013.
- Terminada la Fase 2, cada historia vive en su propia clase, así que T015, T021, T025, T028 y T031 pueden ir en paralelo.
- Las corridas contra el sistema van de a una, porque dos corridas simultáneas podrían elegir el mismo código de tramo (E-13).

**Prueba independiente de cada historia**
- **US1 a US5:** cada una se corre sola con `--filter "FullyQualifiedName~<Clase>Tests"`.
- **US6:** se sigue el quickstart, pasos 3 a 5: casos ignorados con su motivo y `$?` en 0 con el sistema apagado; casos ejecutados, y error si alguno falla, con el sistema arriba.

**MVP sugerido:** Fases 1 y 2 más US1. Conviene sumar US6 enseguida, para integrar la batería sin romper el comando único de pruebas.

**Decisiones mías**
- Puse US6 justo después de US1 aunque las dos son P1, porque para demostrar que los casos quedan ignorados tiene que existir al menos uno.
- Cada historia termina con una tarea de «ver en rojo una vez», que sale de las «Fases de entrega» del plan.
- Las demostraciones se registran en un archivo nuevo, `specs/002-pruebas-e2e-nuevo-tramo/demostraciones.md`. FR-002 pide documentarlas pero el plan no dice dónde.

**Formato:** las 36 líneas cumplen `- [ ] Txxx [P?] [USn?] descripción` con ruta de archivo; las de Setup, Fundacional y Cierre no llevan etiqueta de historia. Las tareas que usan campos con restricciones citan `data-model.md` → `Entidad.campo`: Configuración de la corrida, Persona simulada, Códigos de la corrida, Estado del entorno y Caso de la batería.
````

### 3.5 implement · `/speckit-implement`



**Reloj:** 463 s, 47 vueltas del agente. La sesión entera: `sesiones/b-5-implement.txt`.

**Consigna (literal):**

```text
/speckit-implement Sin interfaz interactiva: no puedo contestarte en vivo. En este entorno no hay sistema levantado ni navegador: no levantes contenedores ni corras `docker`. Compilá con `dotnet build` y corré `dotnet test` desde la raíz del repositorio (los casos E2E tienen que quedar ignorados, no fallar). Las tareas que piden correr la batería contra el sistema levantado no las marques como hechas: dejalas pendientes y decilo en el informe final. No hagas commit.
```

**El informe final del agente (literal):**

````markdown
Escribí la batería E2E. `dotnet build` compila sin advertencias y `dotnet test` desde la raíz termina con salida 0. Los 10 casos E2E quedaron omitidos con el motivo «Faltan E2E__Panel / E2E__Navegador: la batería no sabe dónde está el sistema.» y las otras 118 pruebas pasan. Ningún caso corrió contra el sistema: este entorno no tiene sistema levantado ni navegador.

**Hechas (22 de 36):**
- **T001–T003:** proyecto `tests/EJ-N1.11.Tramos.E2E` y su línea en la solución. NUnit quedó en 4.3.2 y no hubo NU1605. `Microsoft.Playwright.NUnit` 1.62.0 sólo pide NUnit ≥ 3.13.2.
- **T004–T013:** la preparación del entorno (configuración, tokens, comprobación de si los casos se ignoran o fallan, códigos libres de `RN9999`, cierre del navegador) y las piezas que manejan el panel (primer dibujo, persona, las dos pantallas).
- **T015, T016, T021–T023, T025, T026, T028, T029, T031:** los 10 casos, uno por criterio de E2E-1.1 a E2E-5.1. La tabla del plan suma 10 filas aunque el texto dice «nueve». Antes de escribir los textos que verifican los casos, los comparé con el código de la API y del panel.
- **T033:** revisión de los casos. Cada uno lleva su criterio al principio del nombre, `[Description]` y los tres bloques (Llegar, Actuar, Verificar). Ninguno decide su resultado con la API, y la única navegación directa es a la raíz del panel.
- **Alcance:** `git status` muestra sólo el proyecto nuevo y la línea en `EJ-N1.11-Esqueleto.slnx`. `src/`, `compose.yaml`, `Directory.Packages.props` y las otras pruebas no cambiaron.

**Pendientes, porque necesitan el sistema levantado o el navegador:**
- **T014:** verificar que la imagen de Playwright funcione con el servidor 1.62.0 (E-02) y la señal del primer dibujo (E-07). No escribí el caso provisional: fui directo a los casos definitivos de T015. Hasta que corra contra el panel, no hay pruebas de que esa señal llegue.
- **T017, T024, T027, T030, T032:** ver en rojo una vez cada caso y dejarlo en verde.
- **T018–T020:** las demostraciones de E2E-6.1 y E2E-6.2. No existe `demostraciones.md`. La corrida de acá muestra los casos omitidos cuando faltan las variables, pero no es la demostración del quickstart.
- **T034, T035:** la repetición de la corrida y el quickstart completo.
- **T036:** el alcance ya lo comprobé. La queda abierta la otra mitad: anotar los casos que queden en rojo por un defecto del panel, lo que sólo se sabe corriendo la batería.

Intenté probar sin sistema dos ramas más: la API que no responde y una URL mal escrita. Este entorno no me dejó pasarle variables de entorno a `dotnet test`, así que esas dos ramas no corrieron.

**Decisiones que no estaban en las tareas:**
- En E2E-4.x, después del alta previa, se vuelve a «Nuevo tramo» pasando por «Tramos de una ruta». Si el enlace lleva a la página en la que ya se está, el panel conserva el formulario y la confirmación anterior, y la espera del resultado vería esa confirmación vieja.
- Cuando una verificación de motivo falla, el informe dice qué se esperaba, qué motivos se leyeron y el texto de la pantalla (FR-011).

No hice commit y no hay hooks de extensión registrados (`.specify/extensions.yml` no existe).
````

**Una intervención durante la corrida.** Mientras implement corría, quien ejecutaba hizo un `git stash` en el repositorio, fuera de la sesión del agente: la línea del proyecto nuevo en `EJ-N1.11-Esqueleto.slnx` faltó cerca de 1 minuto, hasta el `git stash pop`. El informe del agente no lo menciona.

### 3.6 La batería contra el sistema, 1.ª corrida: la API no arrancó

Con el sistema bajado y levantado otra vez desde cero, la API terminó con el código 139 (una falla de segmentación). La base estaba vacía: las migraciones las aplica la API al arrancar.

```text
$ docker compose up -d --build --wait db api panel navegador
container guias-sdd-e1-api-1 exited (139)
$ echo $?
1
$ docker compose exec db psql -U tramos -d tramos -c "INSERT INTO rutas (codigo) VALUES ('RN9999');"
ERROR:  relation "rutas" does not exist
LINE 1: INSERT INTO rutas (codigo) VALUES ('RN9999');
                    ^
$ docker compose ps
SERVICE     IMAGE                                        STATUS                   PORTS
db          postgis/postgis:18-3.7                       Up 2 minutes (healthy)   5432/tcp
navegador   mcr.microsoft.com/playwright:v1.62.1-noble   Up 2 minutes (healthy)   
panel       guias-sdd-e1-panel                           Up 2 minutes             8080/tcp
$ docker compose run --rm pruebas dotnet test tests/EJ-N1.11.Tramos.E2E --logger "console;verbosity=normal"
  EJ-N1.11.Tramos.E2E -> /w/tests/EJ-N1.11.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll
Test run for /w/tests/EJ-N1.11.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /w/tests/EJ-N1.11.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll
   NUnit3TestExecutor discovered 10 of 10 NUnit test cases using Current Discovery mode, Non-Explicit run
E2E_1_1_Alta_valida_se_confirma_y_aparece_en_la_ruta: La API no responde en http://api:8080/
E2E_1_2_Codigo_con_espacios_y_minusculas_se_normaliza: La API no responde en http://api:8080/
E2E_4_1_Codigo_existente_se_rechaza_y_no_cambia_el_tramo: La API no responde en http://api:8080/
E2E_4_2_Codigo_existente_en_minusculas_se_rechaza_igual: La API no responde en http://api:8080/
E2E_2_1_Sin_superficie_muestra_el_motivo_junto_al_campo: La API no responde en http://api:8080/
E2E_2_2_Sin_codigo_muestra_el_motivo_junto_al_campo: La API no responde en http://api:8080/
E2E_2_3_Error_de_forma_no_evalua_las_reglas: La API no responde en http://api:8080/
E2E_5_1_Usuario_de_consulta_no_puede_dar_de_alta: La API no responde en http://api:8080/
E2E_3_1_Varias_reglas_muestran_todos_los_motivos: La API no responde en http://api:8080/
  Skipped E2E_1_1_Alta_valida_se_confirma_y_aparece_en_la_ruta [693 ms]
  Skipped E2E_1_2_Codigo_con_espacios_y_minusculas_se_normaliza [< 1 ms]
  Skipped E2E_4_1_Codigo_existente_se_rechaza_y_no_cambia_el_tramo [< 1 ms]
  Skipped E2E_4_2_Codigo_existente_en_minusculas_se_rechaza_igual [< 1 ms]
  Skipped E2E_2_1_Sin_superficie_muestra_el_motivo_junto_al_campo [< 1 ms]
  Skipped E2E_2_2_Sin_codigo_muestra_el_motivo_junto_al_campo [< 1 ms]
  Skipped E2E_2_3_Error_de_forma_no_evalua_las_reglas [< 1 ms]
  Skipped E2E_5_1_Usuario_de_consulta_no_puede_dar_de_alta [< 1 ms]
  Skipped E2E_3_1_Varias_reglas_muestran_todos_los_motivos [< 1 ms]
E2E_3_2_Formato_y_regla_se_muestran_a_la_vez: La API no responde en http://api:8080/
NUnit Adapter 5.0.0.0: Test execution complete
  Skipped E2E_3_2_Formato_y_regla_se_muestran_a_la_vez [< 1 ms]
Test Run Successful.
Total tests: 10
    Skipped: 10
 Total time: 1.3269 Seconds
$ echo $?
0
```

**La batería terminó en verde (código 0) con la API caída:** los 10 casos quedaron omitidos, cada uno con «La API no responde». Es lo que pide la spec 002 (si el panel o la API no responden, la batería queda ignorada y dice qué parte no respondió), y es justo lo que un paso de integración no debería aceptar: un sistema roto pasa. La causa del 139 no se buscó: los registros se borraron con `down -v`. SIN VERIFICAR.

### 3.7 La batería contra el sistema, 2.ª corrida

```text
$ docker compose up -d --build --wait db api panel navegador
$ echo $?
0
$ docker compose exec db psql -U tramos -d tramos -c "INSERT INTO rutas (codigo) VALUES ('RN9999');"
INSERT 0 1
$ docker compose ps
SERVICE     IMAGE                                        STATUS                    PORTS
api         guias-sdd-e1-api                             Up 2 seconds              8080/tcp
db          postgis/postgis:18-3.7                       Up 14 seconds (healthy)   5432/tcp
navegador   mcr.microsoft.com/playwright:v1.62.1-noble   Up 13 seconds (healthy)   
panel       guias-sdd-e1-panel                           Up 1 second               8080/tcp
$ docker compose run --rm pruebas dotnet test tests/EJ-N1.11.Tramos.E2E --logger "console;verbosity=normal"
  EJ-N1.11.Tramos.E2E -> /w/tests/EJ-N1.11.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll
Test run for /w/tests/EJ-N1.11.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /w/tests/EJ-N1.11.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll
   NUnit3TestExecutor discovered 10 of 10 NUnit test cases using Current Discovery mode, Non-Explicit run
  Passed E2E_1_1_Alta_valida_se_confirma_y_aparece_en_la_ruta [4 s]
  Passed E2E_1_2_Codigo_con_espacios_y_minusculas_se_normaliza [745 ms]
  Passed E2E_4_1_Codigo_existente_se_rechaza_y_no_cambia_el_tramo [973 ms]
  Passed E2E_4_2_Codigo_existente_en_minusculas_se_rechaza_igual [880 ms]
  Passed E2E_2_1_Sin_superficie_muestra_el_motivo_junto_al_campo [607 ms]
  Passed E2E_2_2_Sin_codigo_muestra_el_motivo_junto_al_campo [523 ms]
  Passed E2E_2_3_Error_de_forma_no_evalua_las_reglas [545 ms]
  Passed E2E_5_1_Usuario_de_consulta_no_puede_dar_de_alta [706 ms]
  Passed E2E_3_1_Varias_reglas_muestran_todos_los_motivos [674 ms]
NUnit Adapter 5.0.0.0: Test execution complete
  Passed E2E_3_2_Formato_y_regla_se_muestran_a_la_vez [534 ms]
Test Run Successful.
Total tests: 10
     Passed: 10
 Total time: 11.8102 Seconds
$ echo $?
0
```

**Resultado:** 10 casos, 10 en verde (E2E-1.1 a E2E-5.1), en 11,8 s.

```text
$ docker compose --profile pruebas down -v
$ docker ps -a --filter name=guias-sdd-e1 -q | wc -l
0
$ docker volume ls --filter name=guias-sdd-e1 -q | wc -l
0
```

## 4. Lo que queda

- **Ningún caso de la parte b se vio en rojo.** Las tareas de «ver en rojo una vez» (T017, T024, T027, T030 y T032 de la spec 002) siguen sin marcar, igual que T014, T018 a T020, T034 y T035: piden el sistema levantado, y la consigna de implement no lo daba. La parte a sí se vio en rojo (sección 2.2).
- **La batería se omite con la API caída** y termina en 0 (sección 3.6). Para la guía, es el ejemplo de una regla que hace pasar a un sistema roto.
- **El código 139 de la API** en la 2.ª vez que se levantó el sistema: sin causa, SIN VERIFICAR.
- **Lo que respondió la parte b:** Spec Kit tomó la funcionalidad sin quejarse (spec 002, un plan que justifica un proyecto de pruebas fuera de las capas, 36 tareas y 10 casos que pasan), y en esta corrida no cambió nada del sistema. Es una corrida, no una regla.
