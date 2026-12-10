# ID-1 · El compromiso desde cero: la base, la API y el panel con un solo comando

**Qué es.** La integración del caso de estudio: una sola aplicación, la del compromiso, que crece por incrementos, de I0 a I7, y en cada uno junta lo que enseñan las guías. Cada incremento con código queda en una etiqueta de git y tiene su salida. La carpeta, tal como está en la rama, es la del último incremento construido.

**Estado:** I0 a I4, construidos y corridos el 2026-12-09. I5, construido y compilado el mismo día, y corrido desde cero el 2026-12-10, con PdC-1: el sistema levanta y `probar.sh` da 96 de 96; la aceptación no da el compromiso por cumplido, porque la prueba del recorrido de HC-9 falla por un defecto propio (ver su sección). A CONSTRUIR: I6 e I7, que suman a esta carpeta sin reescribirla.

## Los estados de la carpeta

Antes de I1, esta carpeta fue EJ-N6.11, el ejemplo de U-N6.5 de la guía de Entorno: la base, la API y el panel de EJ-N3.16 con Compose. EJ-N6.12 usa ese estado. Cada estado tiene su código, sus imágenes, sus datos y su salida:

| Estado | Dónde queda | Código | Imágenes | Datos | Salida |
| --- | --- | --- | --- | --- | --- |
| EJ-N6.11, antes de I1 | El commit `95c5fdd` | EJ-N3.16 | Los Dockerfile de EJ-N6.10 | El `sql/datos.sql` de EJ-N2.12 | `SALIDA.md` |
| I1 · El esqueleto | La etiqueta `id1-i1` | EJ-N1.11 | Los Dockerfile de EJ-N6.10, con `EJ` y `PREFIJO` | Ninguno: la base tiene sólo sus cuentas | `SALIDA-I1.md` |
| I2 · La porción A | La etiqueta `id1-i2` | EJ-N4.20 | Los de `imagenes/` | El `sembrar.sql` de EJ-N4.20 | `SALIDA-I2.md` |
| I3 · La porción B | La etiqueta `id1-i3` | Los proyectos de `src/` y `tests/`: EJ-N4.20 y EJ-N4.11 por su ruta, más la modificación del bacheo | Los de `imagenes/`, etiqueta `i3` | El `sembrar.sql` de EJ-N4.20 | `SALIDA-I3.md` |
| I4 · La porción C | La etiqueta `id1-i4` | Lo de I3, más EJ-N3.15 y EJ-N4.12 por su ruta: el ingreso, los niveles y el autor | Los de `imagenes/`, etiqueta `i4`, con el anillo de claves en un volumen | El mismo, cargado como la dueña (`db/50-datos.sh`) | `SALIDA-I4.md` |
| I5 · El cierre desde cero | La etiqueta `id1-i5` y la rama | Lo de I4, más el catálogo v1 de EJ-N2.I, la consulta de zonas y rutas y la aceptación de EJ-N5.9 | Los de `imagenes/`, etiqueta `i5` | El catálogo, por la migración; la red de ejemplo, como en I4 | `SALIDA-I5.md`, parcial |

I0 no tiene estado propio, porque no agrega archivos (ver su sección). En las etiquetas `id1-i1` e `id1-i2`, la salida de I1 se llama `SALIDA.md`, y la de EJ-N6.11 no está: se lee en `95c5fdd` o en la rama. Desde `id1-i3`, cada salida tiene su archivo, `SALIDA-I1.md` a `SALIDA-I5.md`, y `SALIDA.md` es la de EJ-N6.11.

La documentación de I3 a I5 está en la rama, no en sus etiquetas: este `README.md`, las secciones 7 y 8 de `INSTALACION.md` y los `README.md` de PdC-1 y PdC-3. En `id1-i3`, `id1-i4` e `id1-i5`, el `README.md` todavía describe I2. Las órdenes de cada etapa se leen en la rama y se corren con la carpeta en su etiqueta.

Las órdenes de cada estado se corren con la carpeta en ese estado. Desde la raíz del clon, con los cambios propios guardados antes:

```bash
git switch --detach id1-i1     # o id1-i2 … id1-i5, o 95c5fdd para EJ-N6.11
# … las órdenes de la sección de ese estado …
git switch -                   # de vuelta a la rama
```

## Qué hay en la carpeta

La tabla describe la rama, que es la carpeta en I5. La columna «La usa» dice en qué estados está cada archivo; en una etiqueta anterior, el archivo dice lo de ese estado.

| Ruta | Qué es | La usa |
| --- | --- | --- |
| `compose.yaml` | Los servicios, los volúmenes nombrados y el arranque ordenado. Desde I4, dos volúmenes: `datos`, la base, y `claves`, el anillo de claves de la sesión, que comparten la API y el panel | Todos; cambia en cada estado |
| `.env.example` | La plantilla de las variables, sin claves. Su copia con claves va fuera del repositorio. Desde I4 suma la clave de las cuentas de prueba y, opcional, la primera cuenta de administración | Todos |
| `.gitignore` | Por si alguien deja la copia con claves en esta carpeta: no entra | Todos |
| `ID-1-Compromiso-Desde-Cero.slnx` | La solución. En I1 e I2 lista los proyectos del paso de la cadena, por su ruta; desde I3, los proyectos de `src/` y `tests/` | I1 a I5 |
| `Directory.Build.props` | Las carpetas de los ejemplos que la solución compila por su ruta, nombradas una sola vez | I3 a I5 |
| `src/`, `tests/` | Los proyectos de ID-1: cada `.csproj` dice qué archivos toma de qué ejemplo. Aquí viven sólo los archivos que juntan dos ejemplos y lo que ningún ejemplo tiene | I3 a I5 |
| `db/20-cuentas.sh` | Las cuentas `tramos_duenio` y `tramos_app`, con las claves del entorno del servicio; desde I4, también los dos roles de la trazabilidad | Todos |
| `db/30-esquema.sh` | El esquema, aplicado como la dueña, y los permisos de la API | EJ-N6.11, I2 a I5 |
| `db/esquema.sql`, `db/cuentas.sql` | Los scripts idempotentes de las migraciones, generados con `dotnet ef` y sin editar: el del caso (cuatro migraciones en I4, cinco en I5) y, desde I4, el de las cuentas | EJ-N6.11, I2 a I5 |
| `db/generar-esquema.sh` | Lo que vuelve a generar los dos scripts, dentro del contenedor del SDK | EJ-N6.11, I4, I5 |
| `db/50-datos.sh` | Carga el conjunto de datos de ejemplo como la dueña de las tablas, para que lo sembrado tenga autor | I4, I5 |
| `imagenes/api/`, `imagenes/panel/` | Los Dockerfile de la API y del panel, con su lista de permitidos | I2 a I5 |
| `pruebas/compilar.sh` | Compila la solución y corre las pruebas que no piden base ni API | I1 a I5 |
| `pruebas/probar.sh` | Las pruebas del sistema levantado. Cambia en cada estado | Todos |
| `pruebas/sin-espera.yaml` | La falla provocada del arranque ordenado (T-N6.5.2) | EJ-N6.11 |
| `pruebas/integracion.yaml`, `pruebas/integracion.sh` | Las pruebas de integración contra el PostGIS del sistema levantado | I2 a I5 |
| `pruebas/cuentas-de-prueba.yaml` | Pone la API en el entorno de desarrollo para que cree las cuentas de prueba, «consulta» y «carga». No es para un sistema en uso | I4, I5 |
| `pruebas/aceptacion.sh`, `aceptacion/criterios.psv`, `aceptacion/matriz.psv` | La aceptación del compromiso: los criterios de HC-1 a HC-9, la matriz criterio → caso y el guion que corre todas las pruebas y arma el informe | I5 |
| `INSTALACION.md` | La guía de instalación: lo que lee quien instala sin los practicantes al lado. Las secciones 1 a 6 son las de EJ-N6.11; la 7 suma las cuentas de prueba de I4, y la 8, los pasos desde cero de I5 | EJ-N6.11; I4; I5 |
| `THIRD-PARTY-NOTICES.md` | Los avisos de terceros de lo que este sistema usa y entrega | Todos; no cambia |
| `SALIDA.md`, `SALIDA-I1.md` a `SALIDA-I5.md` | Las salidas de EJ-N6.11 y de cada incremento. La de I5 es parcial | Cada estado, la suya |

## Los incrementos

ID-1 crece por las etapas del caso de estudio, I0 a I7. Qué demuestra cada una y qué unidades de las guías reúne está en la sección 5 del marco de referencia <!-- etapa 6: enlace a 01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos -->; aquí va, por incremento, lo que se ve en el código o en los documentos y cómo se comprueba. La teoría está en cada tema, que se nombra por su id.

### I0 · Del problema a la lista, sin código

**Estado:** compuesto el 2026-12-09, sin código propio. **Etiqueta de git:** ninguna. I0 no agrega archivos a esta carpeta: reúne documentos y ejemplos que ya están en el repositorio, cada uno con su `SALIDA.md`. La primera etiqueta de ID-1 es `id1-i1`, la del esqueleto.

**Qué demuestra.** Que antes de escribir una línea de la aplicación el equipo sabe qué construir, en qué orden y con qué criterio de terminado. Es el escenario E7, «Del problema a las tareas del equipo» (marco, sección 2). I0 no es una porción vertical, que atraviesa todas las capas: es su preparación. Por eso no se levanta nada y no hay una `SALIDA.md` de I0. Lo que se comprueba es que cada pieza exista y que su propia salida diga lo que esta sección afirma.

**Qué junta.** Las cuatro primeras piezas son del caso de estudio dado (versión 0.2.0), que se lee como un documento: I0 no cierra ninguna historia, las escribe <!-- etapa 6: enlace a 01-Marco-De-Referencia/Caso-De-Estudio.md#cde-etapas -->. Los ejemplos van por su carpeta.

| Pieza | Qué es | Dónde | La enseña |
| --- | --- | --- | --- |
| Historias HC-1 a HC-9 | Quién pide, qué y para qué, con sus criterios «dado, cuando, entonces» | Caso de estudio, sección 3 | U-N7.3 (T-N7.3.3, T-N7.3.4) |
| Diccionario de datos v1 | Zona, ruta, tramo y bacheo: tipo, formato, regla y dónde la valida el código | Caso de estudio, sección 4 | U-N2.1 (T-N2.1.4) |
| Catálogo v1 | Los tipos de activo, con el bacheo primero, y los valores de superficie y de estado | Caso de estudio, sección 5 | Ninguna guía: es un dato del organismo |
| Matriz nivel × operación | Qué puede cada nivel, con la respuesta HTTP de cada celda | Caso de estudio, sección 6 | U-N3.4 (T-N3.4.3) |
| EJ-N7.6 | El descenso de la guía 3 en quince pasos, del problema al compromiso validado, sobre E1 → E2 | [`EJ-N7.6-Descenso-Vial/`](../../Ejemplos/03-Tradicional/EJ-N7.6-Descenso-Vial/) | T-N7.2.1 a T-N7.2.3, T-N7.3.1, T-N7.5.3 |
| EJ-N7.8 | El Product Backlog del caso: compromiso, Bloques 1 a 3 y horizonte, con los tres incrementos del Plan | [`EJ-N7.8-Backlog-Priorizado/`](../../Ejemplos/03-Tradicional/EJ-N7.8-Backlog-Priorizado/) | T-N7.5.1 a T-N7.5.3 |
| EJ-N7.10 | El plan por horas de la porción B, con los cuatro Encuentros, las dependencias y los riesgos | [`EJ-N7.10-Gantt-Encuentros/`](../../Ejemplos/03-Tradicional/EJ-N7.10-Gantt-Encuentros/) | T-N7.7.1 a T-N7.7.3 |
| EJ-N1.15 | El ADR «capas como proyectos», con la alternativa descartada por una corrida | [`EJ-N1.15-ADR-Capas/`](../../Ejemplos/01-Clean/EJ-N1.15-ADR-Capas/) | T-N1.7.2 |
| EJ-N9.1 | Qué pieza muestra el tramo en un mapa, cuál lo gestiona y dónde va cada una en las capas | [`EJ-N9.1-Piezas/`](../../Ejemplos/Complementos/Mapas/EJ-N9.1-Piezas/) | T-N9.1.1 a T-N9.1.3 |
| EJ-N9.2 | El largo del tramo en grados y en metros: lo que el diccionario tendrá que decidir cuando el tramo tenga geometría | [`EJ-N9.2-Largo-En-Metros/`](../../Ejemplos/Complementos/Mapas/EJ-N9.2-Largo-En-Metros/) | T-N9.2.1 a T-N9.2.3 |
| EJ-N6.1 (existente) | Una funcionalidad nueva por GitHub flow, con tres personas que rotan autor, revisor y verificador | Escenario 01 de la guía práctica de GitHub flow del repositorio público Lab-Documentos, revisión `19fa5b9` (`Guides/GitFlow/Git-Flow-Guides/GitHubFlow-Practice-Guide/Guia-Practica-GitHubFlow.md`) | T-N6.1.2 |

Las unidades de I0 que no tienen pieza en la tabla se leen en esta etapa, y sus ejemplos no entran en la composición: U-N1.0 (C#), desde el inicio; U-N7.1, U-N7.4 y lo esencial de U-N7.6; U-N1.1 a U-N1.4 en lo conceptual, y T-N1.7.1. De U-N6.1, que también va desde el inicio, I0 toma EJ-N6.1.

**El terminado, punto por punto.** El de I0 son las entregas de las tareas 1 a 4 del Plan de Trabajo de la práctica profesional supervisada (PPS), en su Anexo E, «Entregables», y el punto 6 de su definición de terminado, en el Anexo B: «Su documentación y el registro de avance están actualizados». Para cada entrega, la tabla dice qué pieza de I0 sirve de modelo y qué muestra su salida. Este repositorio da modelos, no las entregas: esas las escribe el equipo con el organismo. Donde ninguna pieza de I0 sirve de modelo, la fila lo dice.

| Tarea | Entrega | Modelo en I0 | Qué muestra su salida |
| --- | --- | --- | --- |
| 1 | Minuta de arranque, guion y registro de entrevistas | Ninguno | — |
| 1 | Proceso actual, con el trabajo con la geometría y la consulta rápida | Ninguno | — |
| 1 | Glosario | El glosario del caso (marco, sección 9) | Sin salida: es un documento dado |
| 2 | Modelo de dominio | Las entidades zona, ruta, tramo y bacheo del diccionario; no se da un diagrama | Sin salida: es un documento dado |
| 2 | Informe de fuentes de datos | Ninguno | — |
| 2 | Catálogo v1 | Caso de estudio, sección 5 | Sin salida propia. Sus formatos son los que valida el código de la guía 1 y quedan congelados en la versión 1 (caso de estudio, sección 9) |
| 2 | Historias con criterios de aceptación | Caso de estudio, sección 3 | En EJ-N7.6, HC-1 a HC-8 se citan con el mismo título que en el caso: 1 de 1 cada una (verificación 5). En EJ-N7.8, HC-1 a HC-9 aparecen una vez cada una en la lista |
| 3 | Arquitectura con registros de decisión | EJ-N1.15; EJ-N9.1 para las piezas del mapa | EJ-N1.15: la alternativa compila y sus 2 pruebas pasan (paso 2); la segunda falla provocada también pasa, y nadie la ve (paso 4); la misma falla con una capa por proyecto no compila, `error CS0234` (paso 5). Por eso se descarta. EJ-N9.1: las ocho búsquedas dan lo que dice su tabla |
| 3 | Diccionario de datos v1 | Caso de estudio, sección 4; EJ-N9.2 para lo que falta de la geometría | EJ-N9.2: el mismo tramo mide 0,0539 en grados y 5.095,457 m en EPSG:5348, y 12.500 m por progresivas; las fallas F1 a F3 se rechazan y las pruebas quedan «todas en verde» |
| 3 | Convenciones | Ninguno | — |
| 3 | Informe preliminar del estudio de factibilidad | Ninguno. EJ-N7.10 lo ubica en el plan, para el Encuentro 2 (32 h) | — |
| 4 | Lista priorizada | EJ-N7.8 | 37 ítems: 9 de compromiso, 8 del Bloque 1, 8 del Bloque 2, 7 del Bloque 3 y 5 de horizonte; «orden: bien» y «dependencias: bien», con código de salida 0 |
| 4 | Plan de incrementos con orden de integración | EJ-N7.8 («Qué demuestra cada incremento») y EJ-N7.10 | EJ-N7.10: Encuentros a las 16, 32, 51 y 60 h; el bacheo, de 39 a 45 h, después del hito del tramo de la porción A (39 h); las barras suman 60 h (fila 5) |
| 4 | Riesgos | EJ-N7.10, sección 5 | Ningún riesgo ni dependencia dibujado como tarea (fila 4) |
| 4 | Métricas | Ninguno | — |
| 4 | Matriz de permisos | Caso de estudio, sección 6 | Sin salida en I0: la guía 2 prueba cada celda en U-N5.3, en I4 |
| Punto 6 | Documentación y registro de avance al día | EJ-N7.10, sección 6 (un seguimiento a las 41 h, ILUSTRATIVO); EJ-N6.1, para integrar cada aporte por una rama corta revisada | EJ-N7.10: los hitos sin duración y el eje en horas acumuladas (filas 2 y 3). EJ-N6.1 no tiene salida propia: la guía da los pasos y no trae una salida capturada |

**Lo que I0 no muestra.** Nada se ejecuta contra la aplicación del caso: la primera corrida de ID-1 es la del esqueleto, en I1. Tampoco las entregas que no tienen modelo en I0 (seis filas de la tabla): el repositorio no las reemplaza.

### Antes de I1 · EJ-N6.11, el sistema con Compose

**Estado:** construido y corrido el 2026-12-09, en el commit `95c5fdd`; la salida es la `SALIDA.md` de esta carpeta. **Etiqueta de git:** ninguna, porque es anterior al primer incremento. Las órdenes de esta sección se corren con la carpeta en ese commit (ver «Los estados de la carpeta», arriba).

**Temas.** T-N6.5.1 (`compose.yaml`), T-N6.5.2 (arranque ordenado) y T-N6.5.4 (guía de instalación), del capítulo U-N6.5 del complemento de Entorno. T-N6.5.3 (respaldo y restauración) usa este sistema en EJ-N6.12 (`Ejemplos/Complementos/Entorno/EJ-N6.12/`).

#### Qué demuestra

- Que con el repositorio y un archivo de claves, `docker compose up` levanta tres servicios: `db` (PostGIS), `api` y `panel`.
- Que la base nace con sus cuentas, su esquema y las zonas y rutas de ejemplo, porque la imagen corre los guiones de `db/` la primera vez, cuando el volumen está vacío.
- Que la API no arranca hasta que la base está **lista**, no sólo **corriendo**: `depends_on` con `condition: service_healthy` y un `healthcheck` con `pg_isready` por TCP.
- **Falla provocada:** con `pruebas/sin-espera.yaml`, la API espera sólo a que el contenedor de la base esté corriendo, y sus primeras respuestas son errores.
- Que las claves no están en el repositorio ni en las imágenes: llegan de un archivo fuera del clon, con `--env-file`.

**Lo que se toma de otros ejemplos, por su ruta y sin copiarlo:**
- las imágenes de la API y del panel se construyen con los Dockerfile de EJ-N6.10, desde la raíz del repositorio, sobre el código de EJ-N3.16;
- las zonas y las rutas son el `sql/datos.sql` de EJ-N2.12, montado tal cual.

#### Cómo se corre

Los pasos completos, con lo que hay que tener antes, están en `INSTALACION.md`. En corto, desde esta carpeta:

```bash
cp .env.example ../../../viales.env      # fuera del clon; completar las tres claves
docker compose --env-file ../../../viales.env build
docker compose --env-file ../../../viales.env up -d --wait
bash pruebas/probar.sh 8080 8081
docker compose --env-file ../../../viales.env down          # apaga; el volumen y los datos quedan
```

#### El esquema

`db/esquema.sql` sale de las migraciones de EJ-N3.16 (`Inicial` y `Bacheos`). Se vuelve a generar, desde la raíz del repositorio, con el SDK del `global.json` y la herramienta `dotnet-ef` del manifiesto:

```bash
docker run --rm -v "$PWD":/repo:ro -v "$PWD/Integracion/ID-1-Compromiso-Desde-Cero/db":/salida \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Database=tramos;Username=tramos_duenio" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash /repo/Integracion/ID-1-Compromiso-Desde-Cero/db/generar-esquema.sh
```

`dotnet ef` escribe el script sin conectarse a la base. La cadena de conexión va igual, sin clave, porque `AddInfrastructure` la exige al armar el contexto (`DependencyInjection.cs` de EJ-N3.16). El script es idempotente: cada migración se aplica sólo si no figura en `__EFMigrationsHistory`.

#### Datos

Las zonas 1 y 2 y las rutas `RN9999`, `RN9998` y `RH0001` del conjunto de ejemplo del caso de estudio, y los tramos `RN99990040` y `RN99990050`, que dan de alta las pruebas. Todos ILUSTRATIVOS, como las cuentas.

#### Lo que esta parte no muestra

- La identidad: la API y el panel de EJ-N3.16 no piden ingreso.
- Que el panel lea de la API: en este paso de la cadena todavía no la llama, y por eso no depende de ella.
- La «otra computadora»: la corrida es en el mismo equipo donde se construyeron las imágenes.
- La geometría de los tramos (EJ-N2.10) y las cuentas de técnico y de consulta (EJ-N2.12).

### I1 · El esqueleto de punta a punta

**Estado:** construido y corrido el 2026-12-09; la salida es la `SALIDA-I1.md` de esta carpeta, que en la etiqueta se llama `SALIDA.md`. **Etiqueta de git:** `id1-i1`. Las imágenes de esta etapa llevan la etiqueta `i1` (`ETIQUETA_ID1=i1` en `.env.example`): `tramos-api:i1` y `tramos-panel:i1`.

**Qué demuestra.** Que el esqueleto de la guía 1 ya corre como un sistema, antes de que exista la primera entidad:
- las capas, cada una en su proyecto, compilan, y las pruebas que vigilan sus referencias pasan;
- el panel es otra aplicación, que referencia sólo `Contracts`;
- la base PostGIS corre en su contenedor, con un volumen nombrado y dos cuentas: la dueña de la base y la de la aplicación, que no puede crear tablas;
- las claves de esas cuentas llegan de un archivo fuera del clon y no quedan en el repositorio ni en las imágenes;
- un solo comando de Compose levanta la base, la API y el panel desde cero, y otro los baja sin dejar contenedores ni volumen.

El código es el de EJ-N1.11, tomado por su ruta: `ID-1-Compromiso-Desde-Cero.slnx` lista sus seis proyectos y sus cuatro proyectos de pruebas, y no copia ninguno. Las imágenes se construyen con los Dockerfile de EJ-N6.10, que reciben por argumento qué paso de la cadena compilar (`EJ` y `PREFIJO`, en `compose.yaml`). La teoría está en cada tema: la regla de dependencia, en T-N1.2.1 y T-N1.6.1; la imagen y el volumen de PostGIS, en T-N6.2.2 y T-N6.2.3; los secretos fuera del repositorio, en U-N3.5.

**Lo que esta etapa todavía no tiene.** Son cuatro diferencias con el esqueleto que pide el Plan (ver el terminado, abajo), y la salida las declara porque no las prueba (`SALIDA-I1.md`, sección 3):
- no hay entidad de ejemplo ni tablas: la base tiene sólo sus cuentas y PostGIS;
- la API no usa la base: no recibe la cadena de conexión y no espera a la base;
- no hay ingreso: ni la API ni el panel piden una cuenta;
- el panel no llama a la API: su página es la de la plantilla de Blazor.

La entidad, la API que usa la base y el panel que lee de la API llegan con el tramo, en I2. El ingreso llega en un incremento siguiente, y la sección de ese incremento lo dice.

**Qué junta.** Los ejemplos van por su carpeta. La columna «En `id1-i1`» dice si la pieza es parte del código de la etiqueta o si se lee en esta etapa.

| Pieza | Qué es | Dónde | En `id1-i1` | La enseña |
| --- | --- | --- | --- | --- |
| EJ-N1.11 | El esqueleto: cinco proyectos de capa, un proyecto de pruebas por capa y el panel, que comparte con la API sólo `Contracts` | [`EJ-N1.11-Esqueleto/`](../../Ejemplos/01-Clean/EJ-N1.11-Esqueleto/) | Es el código de la etiqueta | T-N1.2.1; U-N1.1; U-N1.6 (T-N1.6.1) |
| EJ-N1.14 | Los ciclos de vida del contenedor de dependencias y la dependencia cautiva | [`EJ-N1.14-Ciclos-De-Vida/`](../../Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/) | Se lee: el esqueleto todavía no registra servicios | U-N1.3 (T-N1.3.3) |
| EJ-N3.9 | El ingreso al panel con la cookie de la plataforma: sin cookie, 401; con ella, 200 | [`EJ-N3.9-Ingreso-Panel/`](../../Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/) | Se lee: es la diferencia del ingreso | U-N3.3 (T-N3.3.1 a T-N3.3.3) |
| EJ-N3.14 | Los secretos fuera del repositorio: Secret Manager en desarrollo, variables de entorno en el contenedor, y una API que no arranca sin su cadena de conexión | [`EJ-N3.14-Secretos-Fuera-Del-Repo/`](../../Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/) | Se lee. La misma regla se ve aquí con las claves de la base, que llegan con `--env-file` | U-N3.5 (T-N3.5.1 a T-N3.5.3) |
| EJ-N6.3 | El repositorio desde el primer commit: licencia, autores, avisos de terceros, `.env` ignorado y una rama corta integrada | [`EJ-N6.3/`](../../Ejemplos/Complementos/Entorno/EJ-N6.3/) | La plantilla `.env.example`, sin valores, y el `.gitignore` que deja afuera la copia con claves siguen ese ejemplo | U-N6.1 (T-N6.1.1, T-N6.1.3, T-N6.1.4) |
| EJ-N6.6 | PostGIS en un contenedor con volumen nombrado: el dato sobrevive al contenedor, y sin el volumen se pierde | [`EJ-N6.6/`](../../Ejemplos/Complementos/Entorno/EJ-N6.6/) | El volumen `datos` se monta en `/var/lib/postgresql`, la carpeta que ese ejemplo midió en la imagen `postgis/postgis:18-3.7` | U-N6.2 (T-N6.2.2, T-N6.2.3) |
| EJ-N6.10 | Las imágenes de la API y del panel en dos etapas: el SDK compila y la imagen final lleva sólo el runtime | [`EJ-N6.10/`](../../Ejemplos/Complementos/Entorno/EJ-N6.10/) | Sus Dockerfile construyen las dos imágenes de la etapa | U-N6.4 (T-N6.4.1), que se estudia en I4 |
| EJ-N1.8 (existente) | Contraste: las capas como carpetas de un solo proyecto, vigiladas por una prueba | Repositorio público Lab-E2E.WebBlazor, commit `1f02f40`: `docs/adr/0003-capas.md` y `tests/MovilidadUrbana.UnitTests/Arquitectura/ArquitecturaTests.cs` | Se lee; no se corre | U-N1.6 |
| EJ-N5.14 (existente) | La prueba de arquitectura de ese laboratorio: dos referencias prohibidas que compilan sin avisos y dejan la prueba en rojo | [`EJ-N5.14-Prueba-De-Arquitectura/`](../../Ejemplos/02-Pruebas/EJ-N5.14-Prueba-De-Arquitectura/) | Se lee; no se corre | T-N5.7.3 |
| PdC-4 | Dirección de dependencias: las pruebas de las capas y la del panel en verde, y tres referencias prohibidas que compilan, cada una vista en rojo | [`PdC-4-Direccion-De-Dependencias/`](../Pruebas-De-Concepto/PdC-4-Direccion-De-Dependencias/) | Corre sobre EJ-N1.11, el código de la etiqueta, y suma la prueba del panel: 7 de 7 en verde con el esqueleto tal cual, rojo con cada referencia prohibida y otra vez 7 de 7 al quitarlas (su `SALIDA.md` de esa corrida, sección 2, en el commit `73400dc`; desde I2 la salida de esa carpeta es la corrida sobre EJ-N4.20) | U-N1.6; T-N5.7.3 |
| PdC-2 | El panel pasa por la API | [`PdC-2-El-Panel-Pasa-Por-La-API/`](../Pruebas-De-Concepto/PdC-2-El-Panel-Pasa-Por-La-API/) | Su parte 1 corre sobre EJ-N1.11: en su `bin/`, el panel lleva sólo `Tramos.Contracts.dll` y `Tramos.Panel.dll`, no tiene cliente HTTP, y sin ninguna API corriendo `GET /` responde 200 (su `SALIDA.md`, paso 1). Lo que pasa por la API se prueba en I2 | U-N4.1; U-N3.1 |

Las demás unidades de I1 se estudian en esta etapa y entran al código de ID-1 con la primera entidad: U-N1.5, U-N5.2, U-N4.1 y U-N3.1, sobre la entidad de ejemplo, y U-N5.1, porque las cinco pruebas del esqueleto miran referencias y no una regla. T-N1.7.3, la ficha de un paquete, se aplica cuando la solución suma el primero que no es de la plataforma. U-N6.3, el entorno fijado, ya se ve: el `global.json` y el `Directory.Packages.props` de la raíz fijan el SDK y las versiones con que compila la solución, y las tres imágenes de base (el SDK, el runtime de ASP.NET Core y PostGIS) van con etiqueta fija.

**Cómo se comprueba.** Las órdenes son las de la `SALIDA-I1.md`, sección 5. Primero, desde la raíz del clon, pararse en la etiqueta, y compilar y correr las pruebas dentro del contenedor del SDK, con el repositorio de sólo lectura:

```bash
git switch --detach id1-i1      # la carpeta como quedó en I1
docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp -v "$PWD":/repo:ro mcr.microsoft.com/dotnet/sdk:10.0.403 \
  bash /repo/Integracion/ID-1-Compromiso-Desde-Cero/pruebas/compilar.sh
```

Después, desde esta carpeta, el sistema, con las claves en `../../../viales.env`, que es una copia de `.env.example` completada fuera del clon:

```bash
docker compose --env-file ../../../viales.env build --no-cache
docker compose --env-file ../../../viales.env up -d --wait
bash pruebas/probar.sh 8080 8081 ../../../viales.env
docker compose --env-file ../../../viales.env down -v     # -v borra también el volumen: la próxima vez, desde cero
git switch -                                              # de vuelta a la rama
```

`up --wait` informa `Healthy` también para la API y el panel, pero esos servicios no tienen `healthcheck`: el único estado probado es el de la base. Por eso `probar.sh` espera hasta 30 segundos a que `/capas` conteste antes de probar.

**El terminado, punto por punto.** El Plan de Trabajo de la práctica profesional supervisada (PPS) fija dos referencias para esta etapa. La primera es el esqueleto completo de la tarea 5, que detalla el Anexo D.4, «Previsiones de ajuste»: «El esqueleto debe tener, al terminar, […]». Cada fila de la tabla cita una de sus partes. La segunda son los puntos 2, 4 y 5 de la definición de terminado, en el Anexo B. A eso el caso suma dos condiciones sobre las capas: que sus referencias sigan la regla de dependencia, con la prueba en verde, y que el panel use la API por HTTP, como cualquier cliente, sin llamar a sus capas dentro del mismo proceso. «Cumple» quiere decir que la salida lo muestra; «No está» quiere decir que esta etapa no lo tiene y lo declara.

| Lo que se pide | En I1 | Dónde se ve |
| --- | --- | --- |
| «la solución con las capas de la arquitectura y sus proyectos de prueba» | Cumple | Paso 1: `Build succeeded`, 0 avisos y 0 errores, con los seis proyectos y los cuatro de pruebas |
| «el sistema completo —base, interfaz de programación y panel— que se levanta con contenedores desde cero» | Cumple, en el mismo equipo donde se construyeron las imágenes | Antes de empezar, 0 contenedores y 0 volúmenes (paso 2). `up -d --wait` crea la red y el volumen y levanta los tres servicios, con la base `healthy` (paso 4). `down -v` vuelve a dejar 0 y 0 (paso 9). Desde otra computadora es la prueba de I5 |
| «con la preparación de la base versionada» | En parte | Lo versionado en esta etapa son las cuentas (`db/20-cuentas.sh`). El registro de la base muestra que la imagen corrió `10_postgis.sh` y `20-cuentas.sh` una sola vez, con el volumen vacío (paso 6). No hay esquema que preparar: todavía no hay tablas |
| «el ingreso con usuarios iniciales de los niveles 1 y 2» | No está | Diferencia declarada (sección 3 de la salida) |
| «con las cuentas de la aplicación separadas de los datos del negocio» | No está: sin ingreso no hay cuentas de usuarios | La corrida muestra otra separación, la de la base: la base es de `tramos_duenio`, y `tramos_app` no puede crear tablas, `permission denied for schema public` (paso 5) |
| «una entidad sencilla implementada de punta a punta, con su interfaz, su pantalla y su prueba de integración contra la base real» | No está | En ID-1 la primera entidad es el tramo, en I2 |
| «el registro de fecha y autor funcionando para esa entidad por la vía de la aplicación» | No está | Sin entidad no hay escrituras. El autor tomado de la identidad es de I4 (marco, sección 5) |
| «la interfaz de programación documentada» | No está | La API del esqueleto tiene un solo punto, `GET /capas`, y no publica un documento OpenAPI. El contrato documentado lo enseña EJ-N3.6 |
| «integración continua que ejecute las pruebas», «si el organismo o la facultad proveen el servicio» | Condicional; no está en esta etapa | Las pruebas corren con `pruebas/compilar.sh`, dentro del contenedor del SDK. La integración continua condicionada es opcional en el caso (marco, sección 5, fila X) |
| Punto 2: «Su regla de negocio está implementada en la capa de aplicación, con pruebas unitarias» | No aplica: el esqueleto no tiene regla | Las 5 pruebas en verde del paso 1 miran las referencias de cada capa y la superficie de la API, no una regla |
| Punto 4: «Fue revisada por un compañero […] e integrada a la rama principal, y el sistema completo levanta con contenedores desde cero» | Levanta desde cero: cumple (la segunda fila). La revisión y la integración son actos del equipo, y ninguna salida las muestra | El estado integrado de esta etapa es la etiqueta `id1-i1` |
| Punto 5: «Toda escritura que produce queda con fecha y autor» | No aplica: esta etapa no escribe nada | Se comprueba desde I4, cuando hay escrituras y una identidad |
| Las referencias entre capas siguen la regla, con la prueba en verde | Cumple, para las capas y para el panel | Las capas: paso 1, 5 pruebas en verde (Domain 1, Application 1, Infrastructure 1, WebAPI 2). El panel: PdC-4, sobre el mismo código, suma sus dos pruebas y las ve fallar. Con el esqueleto tal cual, 7 de 7 en verde; con cada una de las tres referencias prohibidas, al menos una en rojo, aunque todas compilan; al quitarlas, 7 de 7 otra vez (pasos 1 a 5 de su salida). Lo que impide el compilador y lo que sólo ve la prueba, con sus fallas provocadas, está en la salida de EJ-N1.11, pasos 5 a 7 |
| El panel usa la API por HTTP | No está | El panel no tiene cliente HTTP (sección 3 de la salida). La parte 1 de PdC-2 lo confirma: sin ninguna API corriendo, el panel responde `GET /` con 200. Llega en I2, y lo prueba la parte 2 de PdC-2 |
| Además: las claves fuera del repositorio y de las imágenes | Cumple | Paso 7: las variables de las dos imágenes y del contenedor de la API no traen ninguna clave, y cada una de las tres aparece 0 veces en el historial de las imágenes. `tramos_app` entra con la suya, que está sólo en el entorno del servicio, y ve PostGIS 3.7.0 (paso 5) |

**La carpeta en esta etapa.** La sección «Antes de I1» describe la carpeta como la dejó EJ-N6.11, el ejemplo de U-N6.5 de la guía de Entorno. En la etiqueta `id1-i1`, I1 usa `ID-1-Compromiso-Desde-Cero.slnx`, `compose.yaml`, `.env.example`, `.gitignore`, `db/20-cuentas.sh`, `pruebas/compilar.sh`, `pruebas/probar.sh` y su salida, que en la etiqueta se llama `SALIDA.md` y en la rama, `SALIDA-I1.md`. No usa `db/30-esquema.sh`, `db/esquema.sql`, `db/generar-esquema.sh` ni `pruebas/sin-espera.yaml`, que preparan y prueban un esquema que esta etapa todavía no tiene. Tampoco cambian `INSTALACION.md` ni `THIRD-PARTY-NOTICES.md`.

**Lo que I1 no muestra.** Las cuatro diferencias de arriba, y que el sistema levante en otra computadora: la corrida fue en el mismo equipo donde se construyeron las imágenes.

### I2 · La porción A: el tramo con su superficie

**Estado:** construido y corrido el 2026-12-09; la salida es la `SALIDA-I2.md` de esta carpeta. La de I1 es `SALIDA-I1.md`, y la de EJ-N6.11, `SALIDA.md`. **Etiqueta de git:** `id1-i2`. Las imágenes de esta etapa llevan la etiqueta `i2` (`ETIQUETA_ID1=i2` en `.env.example`): `tramos-api:i2` y `tramos-panel:i2`.

**Qué demuestra.** Que un caso de uso, el tramo con su superficie, atraviesa todas las capas: de la entidad en `Domain` al panel, con la API probada antes que la pantalla. Es el escenario E1, «Alta de un tramo con superficie y consulta de sólo lectura» (marco, sección 2), en su parte de carga, y cierra las historias HC-1 a HC-4 del caso de estudio, con la salvedad de HC-1 que se explica abajo <!-- etapa 6: enlace a 01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias -->. En concreto:
- la entidad `Tramo` lleva sus reglas adentro, y el alta y la modificación son casos de uso de `Application`; las dos cosas se prueban sin base;
- la base nace una sola vez, con el volumen vacío: sus dos cuentas, el esquema de las migraciones y el conjunto de datos de ejemplo;
- la API da de alta, modifica y consulta tramos en PostgreSQL con PostGIS, y rechaza sin guardar nada lo que el diccionario no admite;
- las pruebas de integración corren contra el servidor PostGIS del sistema levantado;
- el panel lee de la API por HTTP: con la API detenida no lee, y cuando la API vuelve, lee otra vez;
- la cuenta de la API puede dar de alta y modificar tramos, y no puede borrarlos.

El código es el de EJ-N4.20, el ABM de tramos de la guía 1, tomado por su ruta: `ID-1-Compromiso-Desde-Cero.slnx` lista sus siete proyectos (las cinco capas, la biblioteca de componentes y el panel) y sus cinco proyectos de pruebas, y no copia ninguno. EJ-N4.20 es el último paso de la cadena del tramo: EJ-N3.16, más el panel de EJ-N4.19, más el ABM. Sus migraciones son las de EJ-N3.16 (`Inicial` y `Bacheos`), así que `db/esquema.sql` sirve sin cambios.

Las imágenes se construyen con los Dockerfile de `imagenes/`, que son de esta carpeta. Los de EJ-N6.10, que usó I1, no sirven para este paso: su lista de permitidos (`Dockerfile.dockerignore`) deja entrar sólo EJ-N1.11 y EJ-N3.16, y el del panel no copia la biblioteca de componentes que referencia el panel de EJ-N4.20. Los de `imagenes/` tienen la misma forma: dos etapas, una lista de permitidos y la imagen final sólo con el runtime. Los datos son el `sembrar.sql` de EJ-N4.20, montado por su ruta: 2 zonas, 3 rutas, los 2 tramos del caso, 21 tramos de `RN9998` para que la lista tenga tres páginas y un bacheo. Todo es ILUSTRATIVO.

La teoría está en cada tema: la entidad y sus reglas, en U-N1.4; el caso de uso, en U-N1.5; el modelo desde el diccionario, el proveedor y las migraciones, en U-N2.1 a U-N2.3; el endpoint, sus códigos y el contrato de salida, en U-N3.1; la pantalla, en U-N4.1 a U-N4.3; la prueba unitaria de una regla, en U-N5.2, y la prueba de la API en proceso, en U-N5.3.

**El orden: modelo y base, API, pantalla.** El Plan de Trabajo de la práctica profesional supervisada (PPS) pone un hito dentro de esta etapa: el tramo integrado en el modelo y la base, todavía «sin pantalla». Es un punto de paso, no el final de I2. La etapa termina con la pantalla, y la regla es que cada caso de uso se expone y se prueba en la API antes de construir su pantalla. La cadena de la guía 1 sigue ese orden: el modelo y la base en EJ-N2.7, la API en EJ-N3.3 y EJ-N3.16, y la pantalla en EJ-N4.20. La corrida también: primero los pedidos a la API (secciones 1 a 5 de `probar.sh`) y después la pantalla (6 y 7).

**Lo que esta etapa todavía no tiene.** La salida lo declara porque no lo prueba (`SALIDA-I2.md`, sección 3):
- **la consulta de zonas y rutas por la API.** Los datos están en la base, pero la API no publica esa consulta: `GET /api/rutas` responde 404. El panel tiene una pantalla de zonas, pero sus datos están escritos en el propio panel y llevan la marca «datos de ejemplo». Esa pantalla no cuenta para HC-1, porque no pasa por la API;
- **el ingreso:** ni la API ni el panel piden una cuenta, así que no hay niveles, ni 401, ni 403. Llega con los niveles 1 y 2, en I4;
- **la fecha y el autor** de cada escritura, que también son de I4;
- **la API documentada:** la API no publica un documento OpenAPI. Ese contrato lo enseña EJ-N3.6, en U-N3.2;
- **la baja:** EJ-N4.20 trae `DELETE /api/tramos/{id}` y su botón en el panel, pero en este sistema la cuenta de la API no puede borrar (paso 7). Qué responde la API a esa baja no se corrió: SIN VERIFICAR. La baja del caso es lógica y llega en I6.

**Qué junta.** Los ejemplos van por su carpeta. La columna «En `id1-i2`» dice si la pieza es parte del código de la etiqueta o si se lee en esta etapa. Las seis primeras son los pasos de la cadena que llega a EJ-N4.20: cada uno es una copia del anterior que crece, y su código sigue en el de la etiqueta.

| Pieza | Qué es | Dónde | En `id1-i2` | La enseña |
| --- | --- | --- | --- | --- |
| EJ-N1.12 | La entidad `Tramo` con sus reglas adentro, y el código del tramo como objeto de valor | [`EJ-N1.12-Entidad-Tramo/`](../../Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/) | En la cadena: `Tramo`, `CodigoDeTramo` y `Superficie` siguen en el `Domain` de la etiqueta | U-N1.4 (T-N1.4.1 a T-N1.4.4) |
| EJ-N1.13 | El alta como caso de uso, que pregunta por puertos si la ruta existe y si el código está libre, probado sin base | [`EJ-N1.13-Alta-De-Tramo/`](../../Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/) | En la cadena: `AltaDeTramo`, en `Application` | U-N1.5 (T-N1.5.1 a T-N1.5.3) |
| EJ-N2.7 | Zona, ruta y tramo desde el diccionario: primero el modelo, sin base; después el proveedor de PostgreSQL y la primera migración | [`EJ-N2.7-Esquema-Desde-Diccionario/`](../../Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/) | En la cadena: la configuración de las entidades y la migración `Inicial` | U-N2.1; U-N2.2 (T-N2.2.1); U-N2.3 (T-N2.3.1) |
| EJ-N2.14 | El bacheo sobre un tramo, y los estados del seguimiento de cambios | [`EJ-N2.14-Seguimiento-Y-Relaciones/`](../../Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/) | En la cadena: el bacheo y la migración `Bacheos`. En esta etapa el bacheo no tiene API: es de I3 | U-N2.7 |
| EJ-N3.3 | La API del tramo con un controlador: 201, 400 y 422 con ProblemDetails | [`EJ-N3.3-Endpoints-Tramo/`](../../Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/) | En la cadena: `TramosController` | U-N3.1 (T-N3.1.2, T-N3.1.3) |
| EJ-N3.16 | El contrato propio de la API: entra un pedido, sale una respuesta, y nadie de afuera ve la entidad | [`EJ-N3.16-DTO-Y-Mapeo/`](../../Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/) | En la cadena: es la base de EJ-N4.20, y sus migraciones generan `db/esquema.sql` | U-N3.1 (T-N3.1.5) |
| EJ-N4.20 | El ABM de tramos en el panel, sobre la API: la lista con la página cortada en la base, el alta, la modificación y la baja | [`EJ-N4.20-ABM-Tramos/`](../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/) | Es el código de la etiqueta | U-N4.3 (T-N4.3.1 a T-N4.3.5) |
| EJ-N2.8 | La superficie como migración aditiva, sobre una base que ya tiene datos | [`EJ-N2.8-Migracion-Aditiva/`](../../Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/) | Se lee: es una rama aparte de la cadena | U-N2.3 (T-N2.3.1, T-N2.3.2) |
| EJ-N2.13 | Contraejemplo: crear la base con `EnsureCreated` y después migrar da `42P07` | [`EJ-N2.13-EnsureCreated-Y-Migrar/`](../../Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/) | Se lee. Aquí la base nace sólo por el script de las migraciones | U-N2.3 (T-N2.3.3) |
| EJ-N4.10 | El flujo del alta en el panel, con sus estados y sus mensajes de error | [`EJ-N4.10-Flujo-Alta-Tramo/`](../../Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo/) | Se lee: EJ-N4.20 retoma el alta dentro del ABM | U-N4.2 (T-N4.2.1 a T-N4.2.3) |
| EJ-N5.7 | La prueba unitaria de una sola regla del tramo, vista en rojo con la regla rota | [`EJ-N5.7-Tramo-Incompleto/`](../../Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/) | Se lee. Corre aparte, sobre el `Domain` de EJ-N3.16 | U-N5.2 (T-N5.2.1) |
| PdC-2 | El panel pasa por la API: qué ensamblados lleva el panel, qué pasa con la API detenida y quién decide el «sin permiso» | [`PdC-2-El-Panel-Pasa-Por-La-API/`](../Pruebas-De-Concepto/PdC-2-El-Panel-Pasa-Por-La-API/) | Su paso 2 usa el panel de EJ-N4.20, el de esta etapa, y le habla a la API por loopback. El «sin permiso» lo prueba sobre otros ejemplos de la guía 1, porque esta etapa no tiene ingreso | U-N4.1; U-N3.1 |

Las demás unidades de I2 se estudian en esta etapa y no suman una pieza propia. U-N4.1, lo básico de Blazor, ya está en el panel de EJ-N4.20, y sus ejemplos son los del capítulo. U-N3.2, el contrato OpenAPI, se lee con EJ-N3.6, que no es parte de la cadena (ver arriba). U-N5.3 en su parte del alta, 201 y 400: las pruebas de `WebAPI` de EJ-N4.20 levantan la API en el mismo proceso, sin red, y miran esas respuestas. En esta etapa corren en el paso 8, contra el PostGIS del sistema.

**Cómo se comprueba.** Las órdenes son las de la `SALIDA-I2.md`, sección 5. Primero, desde la raíz del clon, pararse en la etiqueta, y compilar y correr las pruebas que no piden base ni API, dentro del contenedor del SDK y con el repositorio de sólo lectura:

```bash
git switch --detach id1-i2      # la carpeta como quedó en I2
docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp -v "$PWD":/repo:ro mcr.microsoft.com/dotnet/sdk:10.0.403 \
  bash /repo/Integracion/ID-1-Compromiso-Desde-Cero/pruebas/compilar.sh
```

Después, desde esta carpeta, el sistema. Las claves van en `../../../viales.env`, una copia de `.env.example` completada fuera del clon. Si el usuario del equipo no es `1000:1000`, en ese archivo va también `UID_GID`, con el valor de `$(id -u):$(id -g)`: con ese usuario corren las pruebas de integración.

```bash
docker compose --env-file ../../../viales.env build --no-cache
docker compose --env-file ../../../viales.env up -d --wait
bash pruebas/probar.sh 8080 8081 ../../../viales.env
docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/integracion.yaml run --rm integracion
docker compose --env-file ../../../viales.env down -v     # -v borra también el volumen: la próxima vez, desde cero
git switch -                                              # de vuelta a la rama
```

`probar.sh` escribe en la base: da de alta `RN99990040` y cambia `RN99990030`. Para repetirlo, `down -v` y otra vez `up`. Las pruebas de integración entran con la cuenta de administración, porque cada una crea y borra su propia base de pruebas en el mismo servidor; la base `tramos` del sistema no se toca. Como en I1, `up --wait` informa `Healthy` para la API y el panel, que no tienen `healthcheck`: por eso `probar.sh` espera a que la API conteste antes de probar.

**El terminado, punto por punto.** El terminado de esta etapa son los puntos 1 a 4 de la definición de terminado del Plan, en su Anexo B, sobre el alta, la modificación y la consulta del tramo. «Cumple» quiere decir que la salida lo muestra; «No está» quiere decir que esta etapa no lo tiene y lo declara. El punto 1 pide que la historia «Cumple sus criterios de aceptación». Esta tabla toma cada criterio de HC-1 a HC-4, con los datos del conjunto de ejemplo, y dice qué paso de la salida lo muestra.

| Historia | Criterio | En I2 | Dónde se ve (paso 7, salvo que se diga otro) |
| --- | --- | --- | --- |
| HC-1 | Las rutas de la zona 1 son `RN9999` y `RN9998`, y no `RH0001` | En parte: el dato sí, la consulta por la API no | Con la cuenta de la API, la base devuelve `RN9998` y `RN9999`. `GET /api/rutas` → 404: la API no publica la consulta |
| HC-1 | Crear, cambiar o borrar una zona o una ruta se rechaza, porque la operación no existe | Cumple para el alta de una zona. Cambiar y borrar no se probaron | `POST /api/zonas` → 404, y siguen 2 zonas. La matriz del caso dice «No existe (405)» y aclara que 405 vale si la dirección existe para leer, y 404 si ni siquiera existe. En esta etapa no hay ninguna dirección de zonas ni de rutas, así que, por esa misma regla, la respuesta es 404 |
| HC-2 | `RN99990040`, pavimentado, de 20 a 31,5 km, queda registrado y se puede consultar | Cumple | 201 con `Location`, y la consulta por esa ubicación lo trae |
| HC-2 | El código repetido se rechaza diciendo que ya existe | Cumple | 422, «Ya existe un tramo con el código RN99990040.» |
| HC-2 | `RX12` se rechaza diciendo el formato esperado | Cumple | 422, con el formato: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden |
| HC-2 | Un destino igual o menor que el origen se rechaza | Cumple | En el alta, destino igual al origen → 422. El destino menor se ve en la modificación (HC-4) |
| HC-2 | Sin un dato, o con una superficie fuera del catálogo, se rechaza sin guardar nada | Cumple | Sin superficie → 400; `Ripio` → 400. Había 23 tramos antes y hay 24 después: sólo entró el alta buena |
| HC-2 | Una ruta que no existe se rechaza como una regla más del alta | Cumple | `RN12340010` → 422, «La ruta RN1234 no existe.», como el código repetido |
| HC-3 | `RN99990020` muestra su identificador, su código, la superficie como palabra y las dos progresivas, y nada más | Cumple | 200, con esos cinco campos |
| HC-3 | Un identificador que no existe da «no encontrado» | Cumple | 404 |
| HC-3 | Los tramos de `RN9999` son `RN99990020` y `RN99990030` | Cumple | Los dos, más el `RN99990040` del alta, y ninguno de `RN9998` |
| HC-4 | `RN99990030` pasa a pavimentada y la consulta muestra la superficie nueva | Cumple | 204, y la consulta dice `Pavimentada`. El panel muestra lo mismo en el detalle (paso 7, sección 6) |
| HC-4 | Un destino menor que el origen se rechaza y el tramo queda como estaba | Cumple | 422, y la consulta sigue mostrando pavimentada, de 12,5 a 20 km |

Los cuatro puntos, y las condiciones que el caso suma:

| Lo que se pide | En I2 | Dónde se ve |
| --- | --- | --- |
| Punto 1: «Cumple sus criterios de aceptación, lo que se demuestra ante un compañero» | Cumple en HC-2, HC-3 y HC-4; en parte en HC-1 (la tabla de arriba). Demostrarlo ante un compañero es un acto del equipo, y ninguna salida lo muestra | `probar.sh`: 34 comprobaciones bien, 0 mal |
| Punto 2: «Su regla de negocio está implementada en la capa de aplicación, con pruebas unitarias» | Cumple. Las reglas que son del tramo mismo (formato del código, progresivas, superficie) viven en `Domain`, como fija el diccionario. Las que preguntan por otros datos (la ruta existe, el código no se repite) viven en `Application` | Paso 1: 138 pruebas en verde, sin base ni API: `Domain` 50, `Application` 15, `Infrastructure` 17, el panel 54 y `WebAPI` 2 |
| Punto 3: «Está expuesta en la interfaz de programación y, si es una escritura, tiene una prueba de integración contra PostgreSQL + PostGIS que pasa; recién entonces se construye su pantalla» | Cumple para el alta, la modificación y la consulta del tramo | Expuesta: paso 7, secciones 2 a 4. Integración: paso 8, 53 en verde contra el PostGIS del sistema (`Infrastructure` 22 y `WebAPI` 31). El orden, API y después pantalla: ver «El orden», arriba |
| Punto 4: «Fue revisada por un compañero […] e integrada a la rama principal, y el sistema completo levanta con contenedores desde cero» | Levanta desde cero: cumple, en el mismo equipo donde se construyeron las imágenes. La revisión y la integración son actos del equipo | Antes, 0 contenedores y 0 volúmenes (paso 3); imágenes con `--no-cache` (paso 4); `up -d --wait` crea la red y el volumen (paso 5); `down -v` deja 0 y 0 (paso 12). El estado integrado de esta etapa es la etiqueta `id1-i2` |
| La parte de la porción A en el compromiso: «carga inicial mínima de catálogos, zonas, rutas y tramos» | Cumple para zonas, rutas y tramos | Paso 6: la imagen corrió `50-datos.sql` una sola vez, con 2 zonas, 3 rutas, 2 + 21 tramos y 1 bacheo. El catálogo de superficie no se siembra: sus dos valores están fijos en el código y en una restricción de la base, que llega con EJ-N3.3 |
| La base preparada desde lo versionado | Cumple | Paso 6: `20-cuentas.sh` crea los 2 roles y `30-esquema.sh` aplica el script de las migraciones como la dueña, más los 2 `GRANT` de la cuenta de la API |
| El panel usa la API por HTTP, como cualquier cliente | Cumple | Paso 1: el panel referencia sólo `Contracts` y la biblioteca de componentes. Paso 7, secciones 6 y 7: la lista y el detalle salen de la API; con la API detenida, «No se pudo leer el tramo: el servidor no respondió.», y cuando vuelve, lee otra vez. En el sistema, el panel llama a la API por el nombre del servicio (`http://api:8080/`), dentro de la red de Compose: cada contenedor tiene su propio loopback, y `localhost` dentro del panel sería el panel mismo. Lo que pide el caso es que la llamada sea por HTTP, no una dirección en particular. La misma prueba por loopback, con todo en un mismo contenedor, está en PdC-2 |
| Las referencias entre capas siguen la regla, con la prueba en verde | Cumple, para las capas y para el panel | Las pruebas de referencias de `Domain`, `Application` e `Infrastructure` están entre las 138 del paso 1. Las del panel son las de PdC-4, que corrió sobre EJ-N4.20, el código de esta etapa, el 2026-12-10: en verde con el caso tal cual, con `Contracts` y la biblioteca de componentes, y en rojo con cada una de las cuatro referencias prohibidas, también con un proyecto nuevo sin el prefijo `Tramos.` (su `SALIDA.md`, sección 2) |
| Además: la cuenta de la API no puede más de lo que necesita | Cumple | Paso 7, sección 5: `tramos_app` tiene `INSERT` y `UPDATE` sobre `Tramos`, y no `DELETE` |
| Además: las claves fuera del repositorio y de las imágenes | Cumple | Paso 10: cada una de las tres claves aparece 0 veces en la configuración y el historial de `tramos-api:i2` y `tramos-panel:i2` |

**La carpeta en esta etapa.** En la etiqueta `id1-i2`, I2 usa `ID-1-Compromiso-Desde-Cero.slnx`, `compose.yaml`, `.env.example`, `.gitignore`, `db/20-cuentas.sh`, `db/30-esquema.sh`, `db/esquema.sql`, `imagenes/api/` e `imagenes/panel/`, `pruebas/compilar.sh`, `pruebas/probar.sh`, `pruebas/integracion.yaml`, `pruebas/integracion.sh` y `SALIDA-I2.md`. No usa `db/generar-esquema.sh`, porque el esquema no cambió desde EJ-N3.16, ni `pruebas/sin-espera.yaml`, la falla provocada del arranque ordenado, que esta corrida no repitió. La sección «Antes de I1» describe la carpeta como la dejó EJ-N6.11. Las tres diferencias con I2 son estas: aquel código es el de EJ-N3.16, que en I2 es el de EJ-N4.20; aquellas imágenes salen de los Dockerfile de EJ-N6.10, que en I2 son los de `imagenes/`; y aquellos datos son el `sql/datos.sql` de EJ-N2.12, que en I2 es el `sembrar.sql` de EJ-N4.20. `INSTALACION.md` y `THIRD-PARTY-NOTICES.md` no cambian en esta etapa.

**Lo que I2 no muestra.** Las cinco diferencias de arriba. Tampoco muestra las escrituras hechas desde la pantalla contra esta API: `curl` ve el HTML que manda el panel, pero no maneja sus formularios. El alta y la modificación desde el panel están probadas en las 54 pruebas del panel, contra una API falsa (paso 1), y contra la API de verdad en la salida de EJ-N4.20, no en esta. No se abrió ningún navegador. Y el sistema no se levantó en otra computadora: eso es de I5.

### I3 · La porción B: el bacheo sobre el tramo

**Estado:** construido y corrido el 2026-12-09; la salida es `SALIDA-I3.md`. **Etiqueta de git:** `id1-i3`. Las imágenes de esta etapa llevan la etiqueta `i3` (`ETIQUETA_ID1=i3`): `tramos-api:i3` y `tramos-panel:i3`.

**Qué demuestra.** Que la segunda porción no empieza de cero: el bacheo reusa la fila que dejó el tramo y el mismo patrón, del dominio a la pantalla, con la API probada antes que la pantalla. Es el escenario E2, «Alta de un bacheo sobre un tramo» (marco, sección 2), y cierra las historias HC-5 y HC-6 del caso de estudio <!-- etapa 6: enlace a 01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias -->. En concreto:
- el bacheo cuelga de un tramo que existe, y sus reglas (la progresiva dentro del tramo, el área mayor que cero, el estado) viven en el centro: en `Domain` y en el caso de uso de `Application`, y se prueban sin base;
- la API da de alta, consulta y modifica bacheos en PostgreSQL con PostGIS, y lo que el diccionario no admite lo rechaza sin guardar nada, con un 422 que nombra el dato que falló (`"dato": "progresivaKm"`, `"areaM2"`, `"tramo"` o `"estado"`);
- la modificación son dos operaciones: corregir el área y marcar el bacheo reparado. Uno ya reparado no se marca reparado otra vez;
- el panel lista los bacheos, muestra su detalle y trae el formulario del alta, todo leyendo de la API;
- la cuenta de la API puede dar de alta y modificar bacheos, y no puede borrarlos.

**Cómo se compone, sin copiar.** Desde esta etapa, la solución tiene proyectos propios en `src/` y `tests/`, y cada `.csproj` compila por su ruta los archivos de dos ejemplos de la guía 1: el ABM del tramo (EJ-N4.20) y el alta del bacheo (EJ-N4.11), que trae las reglas del bacheo de EJ-N2.14 con las precisiones del diccionario. `Directory.Build.props` nombra las dos carpetas una sola vez. ¿Por qué no listar en la solución los `.csproj` de los dos ejemplos, como en I2? Porque cada ejemplo trae sus propias capas, de `Domain` al panel, con los mismos tipos: con los dos, `Tramo` existiría dos veces. En la carpeta viven sólo los archivos que juntan los dos ejemplos (los dos puertos, los dos repositorios, el `Program.cs` de la API y el del panel) y lo que ningún ejemplo tiene todavía: la modificación del bacheo (HC-6), con su caso de uso, sus dos direcciones en la API, su pantalla y sus pruebas. Un archivo es la excepción: `ListaDeBacheos.razor` es el de EJ-N4.11 con un cambio, el enlace al detalle de cada bacheo, y lo dice en su cabecera.

Las direcciones nuevas de la API son `PUT /api/bacheos/{id}/area`, que corrige el área, y `POST /api/bacheos/{id}/reparacion`, que marca el bacheo reparado. Las dos responden 204 si cambian algo, 404 si el bacheo no existe y 422 si una regla lo impide; sin área, 400, porque lo rechaza el contrato antes de llegar al caso de uso.

La teoría está en cada tema: la relación entre el bacheo y el tramo, y el seguimiento de cambios, en U-N2.7; el catálogo, en U-N2.4; el formulario que anticipa y el centro que decide, en U-N4.3 (T-N4.3.1 y T-N4.3.3); cómo se escriben las historias HC-5 y HC-6, en la guía 3, U-N7.3.

**Lo que esta etapa todavía no tiene.** La salida lo declara (`SALIDA-I3.md`, sección 3):
- **la consulta de zonas y rutas por la API,** como en I2;
- **el ingreso, los niveles, la fecha y el autor.** La API y el panel no piden cuenta, y ni el tramo ni el bacheo guardan quién ni cuándo. Es lo que suma I4;
- **el catálogo de estado en la base.** El estado del bacheo se guarda como su código (1, detectado; 2, reparado), que sale del dominio, y la API lo publica como palabra. La base no tiene la tabla del catálogo ni restringe sus valores, que es lo que el diccionario pide para el estado. Las tablas del catálogo con su semilla (EJ-N2.9) no entran aquí, porque su migración siembra las mismas zonas, rutas y tramos que el conjunto de ejemplo de esta carpeta, y las dos cargas chocarían. Llegan en I5, con el esquema por migraciones y semilla de EJ-N2.I;
- **las escrituras desde la pantalla contra la API de verdad.** El alta y la modificación desde el panel están probadas contra una API falsa (paso 1). Contra la API de verdad se ve que el formulario está, y que la lista y el detalle muestran lo que se escribió por la API;
- **la baja.** El bacheo no tiene baja, y la cuenta de la API no puede borrar bacheos. Que un tramo con bacheos no se pueda borrar, como dice el diccionario, no se corrió en este sistema: SIN VERIFICAR aquí.

**Qué junta.** Los ejemplos van por su carpeta. La columna «En `id1-i3`» dice si la pieza es parte del código de la etiqueta o si se lee en esta etapa.

| Pieza | Qué es | Dónde | En `id1-i3` | La enseña |
| --- | --- | --- | --- | --- |
| EJ-N4.20 | El ABM de tramos sobre la API, el código de I2 | [`EJ-N4.20-ABM-Tramos/`](../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/) | Compilado por su ruta: toda la porción A | U-N4.3 (T-N4.3.1 a T-N4.3.5) |
| EJ-N4.11 | El alta de un bacheo: el formulario anticipa, el centro decide | [`EJ-N4.11-Alta-Bacheo/`](../../Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/) | Compilado por su ruta: el dominio del bacheo, el caso de uso del alta, su endpoint, su pantalla y sus pruebas | U-N4.3 (T-N4.3.1, T-N4.3.3, T-N4.3.5) |
| EJ-N2.14 | El bacheo sobre un tramo, y los estados del seguimiento de cambios | [`EJ-N2.14-Seguimiento-Y-Relaciones/`](../../Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/) | En la cadena: sus reglas llegan dentro de EJ-N4.11, y su migración `Bacheos` ya estaba en el esquema | U-N2.7 |
| EJ-N2.9 | El catálogo v1 y la semilla repetible, dentro de una migración | [`EJ-N2.9-Catalogo-Y-Semilla/`](../../Ejemplos/01-Clean/EJ-N2.9-Catalogo-Y-Semilla/) | Se lee. Sus tablas entran en I5, por EJ-N2.I | U-N2.4 (T-N2.4.1 a T-N2.4.3) |
| EJ-N7.6 | El descenso de la guía 3 sobre E1 → E2, del problema al compromiso validado | [`EJ-N7.6-Descenso-Vial/`](../../Ejemplos/03-Tradicional/EJ-N7.6-Descenso-Vial/) | Se lee: de ahí salen HC-5 y HC-6 como historias | U-N7.3 (T-N7.3.3, T-N7.3.4) |

**Cómo se comprueba.** Las órdenes son las de `SALIDA-I3.md`, sección 5. Primero, desde la raíz del clon, pararse en la etiqueta, compilar y correr las pruebas que no piden base ni API, dentro del contenedor del SDK y con el repositorio de sólo lectura:

```bash
git switch --detach id1-i3      # la carpeta como quedó en I3
docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp -v "$PWD":/repo:ro mcr.microsoft.com/dotnet/sdk:10.0.403 \
  bash /repo/Integracion/ID-1-Compromiso-Desde-Cero/pruebas/compilar.sh
```

Después, desde esta carpeta, el sistema, con las claves en `../../../viales.env` (una copia de `.env.example` completada fuera del clon, con `UID_GID` si el usuario del equipo no es `1000:1000`):

```bash
docker compose --env-file ../../../viales.env build --no-cache
docker compose --env-file ../../../viales.env up -d --wait
bash pruebas/probar.sh 8080 8081 ../../../viales.env
docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/integracion.yaml run --rm integracion
docker compose --env-file ../../../viales.env down -v     # -v borra también el volumen: la próxima vez, desde cero
git switch -                                              # de vuelta a la rama
```

`probar.sh` escribe en la base: además de lo de I2, da de alta un bacheo en el km 3,75 de `RN99990020`, y al del km 3,25 le corrige el área y lo marca reparado. Para repetirlo, `down -v` y otra vez `up`. Primero prueba la API (secciones 1 a 7) y después la pantalla (8 y 9); para el bacheo, la API se prueba por sí sola (secciones 5 y 6) y contra la base (las pruebas de integración).

**El terminado, punto por punto.** El de esta etapa son los puntos 1 a 4 de la definición de terminado del Plan (Anexo B) sobre el alta, la consulta y la modificación del bacheo, con el rechazo de lo inválido según el diccionario. «Cumple» quiere decir que la salida lo muestra. Las tablas del terminado de I3 a I5 se leen igual: una fila por criterio o por punto; la tercera columna dice si la etapa lo cumple, en parte o todavía no; la cuarta, en qué paso de la salida o en qué prueba se ve, para que se pueda comprobar sin creerle a la tabla. Primero, cada criterio de HC-5 y HC-6, con los datos del conjunto de ejemplo:

| Historia | Criterio | En I3 | Dónde se ve (paso 7, salvo que se diga otro) |
| --- | --- | --- | --- |
| HC-5 | En el tramo `RN99990020`, un bacheo con su progresiva y su área queda registrado como detectado y colgado de ese tramo | Cumple | El alta en el km 3,75 con 2,40 m² da 201 con `Location`, y la consulta lo trae colgado de `RN99990020` y `Detectado`. El caso pide el km 3,25 con 1,80 m², que es el bacheo que ya trae el conjunto de ejemplo: el alta se probó en otro punto del mismo tramo |
| HC-5 | Una progresiva fuera del tramo (km 13) se rechaza diciendo entre qué progresivas tiene que estar | Cumple | 422, «El bacheo tiene que estar dentro del tramo: entre 0.000 y 12.500 km.», con `"dato":"progresivaKm"` |
| HC-5 | Un área de cero o negativa se rechaza | Cumple | 422 cada una, con `"dato":"areaM2"`. También un área con tres decimales: «admite hasta dos decimales» |
| HC-5 | Un tramo que no existe se rechaza | Cumple | `RN99990099` → 422, «No existe el tramo RN99990099.», con `"dato":"tramo"` |
| HC-5 | Los rechazos no guardan nada | Cumple | 1 bacheo antes y 2 después: sólo entró el alta buena. Sin área, 400 |
| HC-6 | El área del bacheo del caso se corrige a 2,10 m², y la consulta la muestra | Cumple | 204, y la consulta dice 2.10. El detalle del panel muestra «2,10 m²» |
| HC-6 | Un bacheo detectado, marcado reparado, pasa a reparado | Cumple | 204, y la consulta dice `Reparado` |
| HC-6 | Uno ya reparado no se marca reparado otra vez | Cumple | 422, «El bacheo ya está reparado.», con `"dato":"estado"` |

Además: corregir el área a cero da 422, y en la base el área sigue en 2,10 y el estado en reparado; un bacheo que no existe da 404 en las dos operaciones.

Los cuatro puntos, y lo que el caso suma:

| Lo que se pide | En I3 | Dónde se ve |
| --- | --- | --- |
| Punto 1: «Cumple sus criterios de aceptación, lo que se demuestra ante un compañero» | Cumple en HC-5 y HC-6 (la tabla de arriba). Demostrarlo ante un compañero es un acto del equipo | `probar.sh`: 65 comprobaciones bien, 0 mal |
| Punto 2: «Su regla de negocio está implementada en la capa de aplicación, con pruebas unitarias» | Cumple. Las reglas del bacheo mismo viven en `Domain`; la que pregunta por otro dato (que el tramo exista) y la modificación, en los casos de uso de `Application` | Paso 1: 176 pruebas en verde, sin base ni API (`Domain` 57, `Application` 31, `Infrastructure` 17, el panel 69, `WebAPI` 2). Entre ellas, 9 del caso de uso de la modificación y 4 de su pantalla |
| Punto 3: «Está expuesta en la interfaz de programación y, si es una escritura, tiene una prueba de integración contra PostgreSQL + PostGIS que pasa; recién entonces se construye su pantalla» | Cumple para el alta, la consulta y la modificación del bacheo | Paso 8: 67 en verde contra el PostGIS del sistema (`Infrastructure` 22 y `WebAPI` 45). De las de `WebAPI`, 7 son del alta del bacheo y 7 de su modificación, con su nombre en la salida |
| Punto 4: «Fue revisada por un compañero […] e integrada a la rama principal, y el sistema completo levanta con contenedores desde cero» | Levanta desde cero: cumple, en el mismo equipo. La revisión y la integración son actos del equipo | Antes, 0 contenedores y 0 volúmenes (paso 3); imágenes con `--no-cache` (paso 4); `down -v` deja 0 y 0 (paso 12). El estado integrado es la etiqueta `id1-i3` |
| La parte de la porción B en el compromiso: el bacheo «con los valores de sus catálogos y lo modifica, y el sistema rechaza uno con datos inválidos según las reglas del diccionario de datos» | El alta, la modificación y el rechazo: cumple. Los valores del catálogo: en parte | El estado sale del catálogo de estado, pero como código del dominio, sin tabla en la base (ver arriba). La tabla llega en I5 |
| Además: la cuenta de la API no puede más de lo que necesita | Cumple | Paso 7: `tramos_app` tiene `INSERT` y `UPDATE` en `Tramos` y en `Bacheos`, y `DELETE` en ninguna |
| Además: el panel lee de la API, y sin ella no lee | Cumple | Paso 7: `/bacheos` muestra «2 bacheos», cada uno con el enlace a su detalle, y el detalle del bacheo del caso muestra los cambios hechos por la API. Con la API detenida, «No se pudo leer el tramo: el servidor no respondió.»; cuando vuelve, lee otra vez |
| Además: las claves fuera de las imágenes | Cumple | Paso 10: cada clave aparece 0 veces en la configuración y el historial de `tramos-api:i3` y `tramos-panel:i3` |

**La carpeta en esta etapa.** Sobre lo de I2, I3 suma `Directory.Build.props`, `src/` y `tests/`, y la solución pasa a listar esos proyectos. Cambian `compose.yaml`, `.env.example` (la etiqueta `i3`), `db/30-esquema.sh` (un permiso más: la cuenta de la API escribe en `Bacheos`), los Dockerfile de `imagenes/` y su lista de permitidos, que ahora compilan los proyectos de ID-1, y los guiones de `pruebas/`. `db/esquema.sql` no cambia: la tabla `Bacheos` ya estaba desde EJ-N3.16. La salida de I1 pasa a llamarse `SALIDA-I1.md`, y `SALIDA.md` vuelve a ser la de EJ-N6.11; `INSTALACION.md` sólo suma la línea que dice qué estado describe.

**Lo que I3 no muestra.** Lo de arriba. Tampoco abrió un navegador, ni corrió sobre este panel la prueba que vigila sus referencias: el paso 1 muestra que el panel referencia sólo `Contracts` y la biblioteca de componentes, pero la prueba que fallaría si eso cambia es la de PdC-4, que corrió sobre otro estado. Y el sistema no se levantó en otra computadora: eso es de I5.

### I4 · La porción C: los niveles en el servidor y el autor sin suplantación

**Estado:** construido y corrido el 2026-12-09; la salida es `SALIDA-I4.md`. **Etiqueta de git:** `id1-i4`. Las imágenes de esta etapa llevan la etiqueta `i4` (`ETIQUETA_ID1=i4`): `tramos-api:i4` y `tramos-panel:i4`.

**Qué demuestra.** Que lo que cada persona puede hacer lo decide el servidor, y que nadie puede registrar a nombre de otro. Es la porción C del compromiso, sobre el tramo y el bacheo de E1 y E2, y cierra las historias HC-7 y HC-8 del caso de estudio <!-- etapa 6: enlace a 01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias -->. En concreto:
- **el ingreso.** La API emite la sesión, una cookie cifrada, y el panel la pide a través de ella. Sin sesión, la API responde 401 y el panel manda a ingresar;
- **los niveles 1 y 2 como políticas.** Cada operación de la API tiene la política que le da la matriz nivel × operación del caso <!-- etapa 6: enlace a 01-Marco-De-Referencia/Caso-De-Estudio.md#cde-matriz -->: el nivel 1, consulta, lee (200) y no escribe (403); el nivel 2, carga, lee y escribe. Un 403 no deja filas;
- **el autor y la fecha.** En el tramo y en el bacheo, el alta y la modificación guardan el nombre de la cuenta de la sesión y la fecha que pone la base. Un autor que venga en el cuerpo del pedido no cuenta, y la modificación no reescribe al autor del alta;
- **la trazabilidad, sólo con sesión.** El autor es un dato personal: no entra en la respuesta de la consulta, que no cambia, y se lee en una dirección aparte, `GET /api/tramos/{id}/trazabilidad` o `GET /api/bacheos/{id}/trazabilidad`, que sin sesión responde 401;
- **una sola sesión para dos servicios.** El anillo de claves es el juego de claves con que ASP.NET Core cifra la cookie de la sesión: sólo quien tiene las mismas claves puede leerla (U-N3.3). La API y el panel salen de la solución de ID-1 y comparten el anillo de claves en un volumen del compose, `claves`: la cookie emitida a través del panel vale en la API, y la API reiniciada acepta la cookie de antes;
- **la base también cuida al autor.** La cuenta con que escribe la API está dentro de un rol de la aplicación; un disparador en la base hace firmar con su propio nombre a cualquier otra cuenta. Una suite de pruebas escribe con esa cuenta, `tramos_app`, y no con la de administración.

**Cómo se compone, sin copiar.** Sobre lo de I3, la solución compila por su ruta dos ejemplos más de la guía 1: el autor sin suplantación de EJ-N3.15, que es el último paso de la cadena del ingreso (EJ-N3.9, la cookie; EJ-N3.11, los niveles como políticas; EJ-N3.15, el autor de la sesión), y el panel con sesión de EJ-N4.12. Lo propio de esta etapa:
- **la matriz como convención,** en `src/ID-1.Tramos.WebAPI/Cuentas/PoliticasDeLaMatriz.cs`: las lecturas (`GET`) piden la política de lectura, y las escrituras (`POST`, `PUT`, `DELETE`), la de alta y modificación. Así el controlador del tramo de EJ-N4.20 se compila tal cual, sin copiarlo para ponerle atributos. La baja va con la carga porque la matriz no la fija todavía (I6);
- **el interceptor del autor, extendido al bacheo** (un interceptor de Entity Framework Core es código que corre justo antes de guardar los cambios; éste pone el autor de la sesión), con sus columnas y la migración `TrazabilidadDelBacheo`. El de EJ-N3.15 sólo conocía el tramo;
- **la lectura de la trazabilidad** y los `Program.cs`;
- **la siembra como la dueña de las tablas** (`db/50-datos.sh`): con la cuenta de administración no se puede, porque la base la trata como a la aplicación y un alta sin autor se rechaza. Lo sembrado queda a nombre de `tramos_duenio`, con la fecha de la base;
- **los roles de la trazabilidad en `db/20-cuentas.sh`,** porque la dueña, que aplica el esquema, no puede crear roles;
- **la suite con la cuenta de la aplicación** (`tests/ID-1.Tramos.PostGIS.Tests`), con la forma de EJ-N5.8 y ahora también con el bacheo. No compila EJ-N5.8 por su ruta: sus pruebas dan de alta los mismos tramos que el conjunto de ejemplo de esta carpeta ya trae, y éstas usan la ruta `RH0001`, que queda sin tramos.

Salen las pruebas con base de `Infrastructure` de EJ-N4.20, que escriben sin autor: la base ya no lo deja. Las reemplazan las de las migraciones de esta etapa.

La teoría está en cada tema: el ingreso con la cookie, en U-N3.3; los niveles como políticas y la matriz, en U-N3.4; el autor desde la identidad, en U-N3.6; la fecha y el autor en la base, en U-N2.5; la vista por nivel y el «sin permiso» del panel, en U-N4.5; la prueba de cada celda de la matriz, en U-N5.3; la prueba contra la base con la cuenta de la aplicación, en U-N5.4; las imágenes y el compose, en U-N6.4 y U-N6.5.

**Las cuentas de prueba.** «consulta», de nivel 1, y «carga», de nivel 2, las crea la API al arrancar en el entorno de desarrollo, con la clave `CUENTAS_DE_PRUEBA_CLAVE` del archivo de variables. Ese entorno lo pone `pruebas/cuentas-de-prueba.yaml`, que se suma al compose sólo para probar: un sistema en uso no lo lleva. La primera cuenta de administración, de nivel 4, es opcional: la crea la API en su primer arranque si `ADMINISTRADOR_USUARIO` y `ADMINISTRADOR_CLAVE` traen algo. Cómo ingresar con ellas está en `INSTALACION.md`, sección 7.

**Lo que esta etapa todavía no tiene.** La salida lo declara (`SALIDA-I4.md`, sección 3):
- **el panel interactivo con el nivel 1.** El alta y la modificación desde el panel son componentes interactivos, y la corrida no maneja un navegador. Que el nivel 1 «recibe la misma negativa en el panel» se apoya en que el panel escribe sólo por la API, con la cookie de quien pide, y la API responde 403: SIN VERIFICAR en un navegador. El panel tampoco esconde los botones del alta al nivel 1: sus páginas son las de EJ-N4.20;
- **las filas de zonas y rutas de la matriz:** la API todavía no publica esa consulta;
- **la trazabilidad en el panel:** se lee por la API, y ninguna página la muestra;
- **la pata de QGIS** de PdC-3, el técnico que firma con su propia cuenta, es de I6.

**Qué junta.** Los ejemplos van por su carpeta. La columna «En `id1-i4`» dice si la pieza es parte del código de la etiqueta o si se lee en esta etapa.

| Pieza | Qué es | Dónde | En `id1-i4` | La enseña |
| --- | --- | --- | --- | --- |
| EJ-N3.9 | El ingreso al panel, con la cookie de la plataforma | [`EJ-N3.9-Ingreso-Panel/`](../../Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/) | En la cadena: el ingreso llega dentro de EJ-N3.15 | U-N3.3 |
| EJ-N3.11 | Los niveles 1 y 2 como políticas, con la política de respaldo y el 403 | [`EJ-N3.11-Politicas-Por-Nivel/`](../../Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/) | En la cadena: las políticas llegan dentro de EJ-N3.15 | U-N3.4 |
| EJ-N3.15 | El autor de cada alta sale de la sesión, nunca del cuerpo | [`EJ-N3.15-Autor-Sin-Suplantacion/`](../../Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/) | Compilado por su ruta: el ingreso, los niveles, el autor y sus pruebas | U-N3.6 (T-N3.6.1) |
| EJ-N4.12 | La vista por nivel y el estado «sin permiso» en el panel | [`EJ-N4.12-Consulta-Sin-Permiso/`](../../Ejemplos/01-Clean/EJ-N4.12-Consulta-Sin-Permiso/) | Compilado por su ruta: el ingreso del panel y el reenvío de la sesión a la API | U-N4.5 |
| EJ-N2.11 | La fecha, el autor y la baja lógica del tramo, por la aplicación y por QGIS | [`EJ-N2.11-Fecha-Autor-Baja/`](../../Ejemplos/01-Clean/EJ-N2.11-Fecha-Autor-Baja/) | Se lee: la fecha y el autor en la base. La baja lógica es de I6 | U-N2.5 (T-N2.5.1) |
| EJ-N3.14 | Los secretos fuera del repositorio | [`EJ-N3.14-Secretos-Fuera-Del-Repo/`](../../Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/) | Se lee: las claves, también la de las cuentas de prueba y la del administrador, llegan por variables desde un archivo fuera del clon | U-N3.5 |
| EJ-N5.8 | Las pruebas contra PostGIS con la cuenta de la aplicación: fecha, autor y suplantación | [`EJ-N5.8-PostGIS-Cuenta-App/`](../../Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/) | Su forma, en `tests/ID-1.Tramos.PostGIS.Tests` (ver arriba) | U-N5.4 (T-N5.4.1 a T-N5.4.3) |
| EJ-N6.10 | Las imágenes de la API y del panel | [`EJ-N6.10/`](../../Ejemplos/Complementos/Entorno/EJ-N6.10/) | Su forma, en `imagenes/`: desde I4 cada imagen trae la carpeta del anillo de claves | U-N6.4 |
| EJ-N6.11 | La base, la API y el panel con Compose | Esta carpeta (sección «Antes de I1») | Su forma, en `compose.yaml`: desde I4, el volumen `claves` | U-N6.5 |
| PdC-3 | Autor sin suplantación: la prueba del autor contra una API que lo toma del cuerpo | [`PdC-3-Autor-Sin-Suplantacion/`](../Pruebas-De-Concepto/PdC-3-Autor-Sin-Suplantacion/) | Corrió sobre el sistema de esta etapa | U-N3.6; U-N5.4 |
| PdC-2 | El panel pasa por la API | [`PdC-2-El-Panel-Pasa-Por-La-API/`](../Pruebas-De-Concepto/PdC-2-El-Panel-Pasa-Por-La-API/) | Se lee: prueba el «sin permiso» sobre EJ-N4.12, el panel que esta etapa compone | U-N4.5; U-N3.4 |

U-N5.3, la prueba de cada celda de la matriz, no suma una pieza propia: es `MatrizDelCompromisoTests`, en las pruebas de la API de esta carpeta.

**Cómo se comprueba.** Las órdenes son las de `SALIDA-I4.md`, sección 5. Desde la raíz del clon, pararse en la etiqueta y compilar con la orden de I3 (`pruebas/compilar.sh`). Después, desde esta carpeta, con `../../../viales.env` completo, `CUENTAS_DE_PRUEBA_CLAVE` incluida:

```bash
git switch --detach id1-i4      # la carpeta como quedó en I4
docker volume ls --filter name=guias-id1-                                  # antes: nada
docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml build --no-cache
docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml up -d --wait
bash pruebas/probar.sh 8080 8081 ../../../viales.env                         # o los puertos de API_PUERTO y PANEL_PUERTO
UID_GID=$(id -u):$(id -g) docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/integracion.yaml run --rm integracion
docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml down -v
git switch -                                                               # de vuelta a la rama
```

`probar.sh` corre sus secciones 1 a 9, las de I3, con la sesión de «carga», y en la 10 prueba la porción C: da de alta `RN99990050` y un bacheo en el km 5,5 de `RN99990020`, los dos con un autor falso en el cuerpo. `run --rm integracion` corre dos grupos de pruebas: las de la categoría `Base`, que crean y borran su propia base de pruebas con la cuenta de administración, y las de `CuentaDeLaApp`, que escriben en la base del sistema con `tramos_app`. Las dos escriben: para repetir, `down -v` y otra vez `up`.

**El terminado, punto por punto.** El de esta etapa es el punto 5 de la definición de terminado del Plan (Anexo B), «Toda escritura que produce queda con fecha y autor», más dos cláusulas del cierre del compromiso: «Un usuario de consulta ve todo lo anterior y no puede modificarlo, ni desde el panel ni desde la interfaz de programación» y «Cada alta y cada modificación quedan con su fecha y su autor correctos, y una prueba automatizada demuestra que nadie puede registrar desde la aplicación una escritura a nombre de otra persona». Primero, cada criterio de HC-7 y HC-8:

| Historia | Criterio | En I4 | Dónde se ve |
| --- | --- | --- | --- |
| HC-7 | El nivel 1 consulta un tramo y lo ve | Cumple | Paso 4, sección 10: 200, también un bacheo. Paso 5: las celdas de lectura del nivel 1 en `MatrizDelCompromisoTests` |
| HC-7 | El nivel 1 intenta dar de alta un tramo o un bacheo por la API, y el sistema responde que no tiene permiso | Cumple | Paso 4, sección 10: 403 en el alta y la modificación del tramo y del bacheo, y los 403 no dejaron filas. Paso 5: las mismas celdas, con el 403 como ProblemDetails (el cuerpo de error de la API, ver EJ-N3.3 y U-N3.1) y sin redirección |
| HC-7 | El nivel 1 en el panel recibe la misma negativa, porque el panel pasa por la API | En parte: por la API. En el panel, pendiente de corrida | El ingreso del nivel 1 por el panel pasa por la API, y su cookie vale en los dos (paso 4, sección 10). La negativa dentro del formulario interactivo no se vio en un navegador: SIN VERIFICAR (ver arriba) |
| HC-7 | Quien no se identificó, intente lo que intente, debe identificarse | Cumple para lo que la API publica en I4 | Paso 4: sin sesión, 401 al consultar y al dar de alta un tramo, y el panel manda a ingresar. Paso 5: `MatrizDelCompromisoTests`, 11 filas de la matriz con sus tres celdas (nivel 1, nivel 2 y sin identificar), todas en verde. Las filas de zonas y rutas son de I5 |
| HC-8 | El alta de un tramo guarda el nombre de la cuenta como autor y la fecha del servidor | Cumple | Paso 5: `El_alta_del_tramo_queda_a_nombre_de_la_sesion_y_no_del_cuerpo`. Paso 6: la fecha la pone la base |
| HC-8 | Un alta que trae otro autor en el cuerpo guarda el de la identidad | Cumple | Paso 4, sección 10: `RN99990050`, con «otra.persona» en el cuerpo, queda a nombre de «carga», en la trazabilidad y en la base |
| HC-8 | Un tramo modificado, consultado con sesión, muestra la fecha y el autor de la última modificación | Cumple | Paso 5: `La_modificacion_del_tramo_queda_a_nombre_de_la_sesion_y_no_reescribe_el_alta`. Sin sesión, la trazabilidad responde 401 |
| HC-8 | El bacheo guarda el autor y la fecha como el tramo, y un autor en el cuerpo no cuenta | Cumple | Paso 4, sección 10: el bacheo del km 5,5, con autor falso, queda a nombre de «carga»; el del km 3,25, sembrado por la dueña y modificado por «carga», guarda los dos. Paso 5: las dos pruebas del bacheo en `AutorDelCompromisoTests` |

Los puntos y las cláusulas:

| Lo que se pide | En I4 | Dónde se ve |
| --- | --- | --- |
| Punto 5: «Toda escritura que produce queda con fecha y autor» | Cumple para las cuatro escrituras del compromiso: alta y modificación del tramo y del bacheo | Paso 5: las cuatro de `AutorDelCompromisoTests`. Paso 6: con `tramos_app`, la fecha la pone la base, un bacheo sin autor no se escribe (`23502`) y la cuenta no puede borrar ni apagar el disparador (`42501`) |
| «Un usuario de consulta ve todo lo anterior y no puede modificarlo, ni desde el panel ni desde la interfaz de programación» | Por la API: cumple. Por el panel: en parte | La tabla de HC-7. Que el panel no tiene otro camino a los datos que la API lo prueba PdC-2 |
| «Una prueba automatizada demuestra que nadie puede registrar desde la aplicación una escritura a nombre de otra persona» | Cumple | Paso 5, `AutorDelCompromisoTests`. PdC-3 corre esas mismas pruebas contra una API que toma el autor del cuerpo, y las ve fallar |
| Los puntos 1 a 4 sobre lo de I2 y I3 | Siguen cumpliendo, ahora con sesión | Paso 4: 92 comprobaciones bien, 0 mal, que incluyen las de I3. Paso 1: 186 pruebas en verde sin base (`Domain` 57, `Application` 31, `Infrastructure` 18, el panel 69, `WebAPI` 11). Paso 5: 90 en verde en `Base`; paso 6: 8 en `CuentaDeLaApp`. Antes, ningún volumen; después de `down -v`, 0 contenedores y 0 volúmenes |
| Además: una sola sesión para la API y el panel | Cumple | Paso 4, sección 10: la cookie emitida a través del panel vale en la API, y la API y el panel ven el mismo anillo de claves |

**La carpeta en esta etapa.** Sobre lo de I3, I4 suma `db/50-datos.sh`, `db/cuentas.sql` y `pruebas/cuentas-de-prueba.yaml`. Cambian `compose.yaml` (el volumen `claves` y la siembra por `50-datos.sh`), `.env.example` (la clave de las cuentas de prueba y la del administrador), `db/20-cuentas.sh`, `db/30-esquema.sh`, `db/esquema.sql` (cuatro migraciones), `db/generar-esquema.sh`, los Dockerfile de `imagenes/` y los guiones de `pruebas/`. En la rama, `INSTALACION.md` suma la sección 7, que describe esta etapa; en la etiqueta todavía no está.

**Lo que I4 no muestra.** Lo de arriba. Tampoco la salida completa de la construcción de las imágenes: `SALIDA-I4.md` guarda las últimas 40 líneas. Y el sistema no se levantó en otra computadora: eso es de I5.

### I5 · El cierre del compromiso: desde cero

**Estado:** construido y compilado el 2026-12-09, y corrido desde cero el 2026-12-10 (`SALIDA-I5.md`). La primera corrida, de la 01:01, dejó en rojo la prueba del recorrido de HC-9, que leía el id del cuerpo del 201 (la API lo manda en `Location`). Corregida la prueba, la corrida de las 04:54, cada cosa sobre su base nueva, da `probar.sh` con 96 bien y 0 mal y, en la aceptación, **las 309 pruebas en verde**: HC-1 a HC-6 aceptadas, y HC-9.2 y HC-1.1 cumplen. El informe sale con 1 por cuatro criterios que la matriz no cubre entera, ninguno por una prueba en rojo: HC-7.3 no tiene caso, y HC-8.3, HC-9.1 y RNF-M.1 son parciales. PdC-1 corrió desde un clon limpio, con `DesdeCero` 5 de 5 (su `SALIDA.md`). Por esos cuatro criterios, el punto 1 del terminado sigue sin cumplirse entero. **Etiqueta de git:** `id1-i5`. Las imágenes de esta etapa llevan la etiqueta `i5` (`ETIQUETA_ID1=i5`).

**Qué demuestra, cuando corra.** Que el sistema no depende de la máquina de nadie: con un clon limpio y contenedores, la base se crea, se migra y se siembra sin pasos a mano, y todo lo que el compromiso pide funciona sobre ese sistema recién levantado. Es el escenario E4, «Desde cero en otra computadora» (marco, sección 2), y cierra la historia HC-9 del caso de estudio, más lo que le faltaba a HC-1: la consulta de zonas y rutas por la API <!-- etapa 6: enlace a 01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias -->. Lo que esta etapa suma:
- **el catálogo v1 por la migración.** Las tablas del catálogo (tipos de activo, superficie y estado del bacheo), con sus filas y las claves foráneas del tramo y del bacheo hacia ellas, llegan con la migración `CatalogoV1`, que compila por su ruta el catálogo de EJ-N2.I (que lo trae de EJ-N2.9). Así la semilla del catálogo viaja con el esquema. La red de ejemplo (zonas, rutas, tramos y el bacheo) sigue en el `sembrar.sql` de EJ-N4.20: llevarla también a la migración chocaría con esa siembra y con el disparador del autor;
- **la consulta de zonas y rutas por la API** (HC-1), con código propio, porque ningún ejemplo la tiene: un controlador con cinco lecturas (las zonas, una zona, las rutas de una zona, las rutas y una ruta) y su política, que sigue la matriz. Crear, cambiar o borrar una zona o una ruta no existe: el verbo responde 405, «método no permitido», porque la dirección existe para leer y no para escribir;
- **la aceptación del compromiso.** `aceptacion/criterios.psv` copia, sin cambiarlos, los criterios de HC-1 a HC-9 del caso, más un requisito que ninguna historia nombra y el Plan pide: la dirección de las dependencias entre capas (RNF-M). `aceptacion/matriz.psv` le pone a cada criterio los casos que lo prueban, y dice si cubren todo su «entonces» o sólo una parte. `pruebas/aceptacion.sh` corre todas las pruebas y, con la herramienta de EJ-N5.9, compilada por su ruta, arma la matriz y el informe de aceptación con el veredicto de cada criterio;
- **dos pruebas nuevas del sistema.** `SinSesionTodaOperacionTests` recorre cada dirección de la API sin sesión y espera 401 (HC-7, cuarto criterio). `SistemaDesdeCeroTests` mira la base recién creada con la cuenta de la aplicación, sin escribir: las migraciones aplicadas en orden, la semilla, que la base sea PostGIS de verdad, y el recorrido de HC-9 por la API.

Sale `ModeloSinBaseTests` de EJ-N4.20, que describe su modelo de cuatro entidades. Con el catálogo, el de ID-1 tiene siete tablas, y la reemplaza `ModeloDeI5Tests`.

**Lo que «otra computadora» quiere decir aquí.** La prueba de esta etapa, PdC-1, es un clon limpio en el mismo equipo: un directorio nuevo, otro nombre de proyecto de Compose, imágenes construidas sin caché, sin volumen ni imagen del sistema previos. Ése es su límite, y se declara: las imágenes base (el SDK, el runtime y PostGIS) ya están en el equipo y no se bajan, así que tampoco prueba la descarga. La prueba en otra máquina queda para el ensayo de E4 entre pares que propone U-N6.5: otro practicante levanta el sistema con la guía de instalación.

La teoría está en cada tema: las imágenes y el compose desde cero, en U-N6.4 y U-N6.5; el proveedor, las migraciones y la semilla del catálogo, en U-N2.2 a U-N2.4, reunidos en EJ-N2.I; la matriz criterio → caso y la aceptación, en U-N5.6; el plan de pruebas y su criterio de salida, en U-N5.7; la usabilidad del alta, en U-N4.7.

**Qué junta.** Los ejemplos van por su carpeta. La columna «En `id1-i5`» dice si la pieza es parte del código de la etiqueta o si se lee en esta etapa.

| Pieza | Qué es | Dónde | En `id1-i5` | La enseña |
| --- | --- | --- | --- | --- |
| EJ-N2.I | Migrar, sembrar y levantar desde cero en otra computadora | [`EJ-N2.I-Migrar-Sembrar-Levantar/`](../../Ejemplos/01-Clean/EJ-N2.I-Migrar-Sembrar-Levantar/) | Compilado por su ruta: el catálogo v1 con sus filas | U-N2.2 (T-N2.2.1); U-N2.3; U-N2.4 |
| EJ-N5.9 | Del criterio al caso: la matriz, la definición de terminado y el informe de aceptación | [`EJ-N5.9-Matriz-Y-Aceptacion/`](../../Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/) | Compilado por su ruta: sus casos de HC-2 y HC-5 y la herramienta del informe | U-N5.6 (T-N5.6.1, T-N5.6.3, T-N5.6.4); U-N5.7 (T-N5.7.1) |
| EJ-N6.11 | La base, la API y el panel con Compose | Esta carpeta (sección «Antes de I1») | Su forma, en `compose.yaml`, ahora levantada desde un clon limpio | U-N6.5 |
| EJ-N4.14 | La usabilidad del alta de un tramo: la prueba con un usuario y dos requisitos de accesibilidad | [`EJ-N4.14-Usabilidad-Alta/`](../../Ejemplos/01-Clean/EJ-N4.14-Usabilidad-Alta/) | Se lee: no se porta | U-N4.7 |
| EJ-N5.10 | La usabilidad breve y el registro de defectos | [`EJ-N5.10-Usabilidad-Defectos/`](../../Ejemplos/02-Pruebas/EJ-N5.10-Usabilidad-Defectos/) | Se lee: no se porta | U-N5.7 |
| EJ-N5.14 | La prueba de arquitectura: lo que el compilador no impide | [`EJ-N5.14-Prueba-De-Arquitectura/`](../../Ejemplos/02-Pruebas/EJ-N5.14-Prueba-De-Arquitectura/) | Se lee. En ID-1, la dirección de las dependencias la prueban las pruebas de referencias de cada capa, que vienen de EJ-N4.20 (RNF-M) | U-N5.7 (T-N5.7.3) |
| EJ-N6.12 | Respaldo y restauración sobre el servicio y el volumen del sistema | [`EJ-N6.12/`](../../Ejemplos/Complementos/Entorno/EJ-N6.12/) | Se lee: antes de un `down -v` sobre datos que importan | U-N6.5 |
| PdC-1 | Desde cero: el sistema levantado desde un clon limpio, con las tres cláusulas de HC-9 | [`PdC-1-Desde-Cero/`](../Pruebas-De-Concepto/PdC-1-Desde-Cero/) | Corrida el 2026-12-10 desde un clon limpio, con la prueba corregida: levanta, `probar.sh` 96 de 96 y `DesdeCero` 5 de 5, cada una sobre su base; el paso 0 detiene un volumen cargado (su `SALIDA.md`) | U-N6.5; U-N2.4 |
| H-1 | La guía de usuario por nivel | — | A CONSTRUIR | Ninguna unidad: sus insumos son los flujos del panel y la vista por nivel (guía 1) |
| H-2 | El manual técnico | — | A CONSTRUIR | Ninguna unidad: va junto a la guía de instalación (guía de Entorno, U-N6.5) |

**Cómo se comprueba.** Estas órdenes corrieron el 2026-12-10 a las 04:54 (`SALIDA-I5.md`, sección 6), con la prueba del recorrido corregida y cada cosa sobre su base: `probar.sh` 96 de 96, y la aceptación con todas sus pruebas en verde. `probar.sh` y la aceptación escriben en la base, y cada una necesita la suya, recién levantada. Desde la raíz del clon, pararse en la etiqueta y compilar con la orden de I3 (`pruebas/compilar.sh`). Para volver a generar el esquema con la migración `CatalogoV1`, la orden está en la cabecera de `db/generar-esquema.sh`. Después, desde esta carpeta, con `../../../viales.env` completo, como en I4:

```bash
git switch --detach id1-i5      # la carpeta como quedó en I5
docker volume ls --filter name=guias-id1-                                  # antes: nada
docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml build --no-cache
docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml up -d --wait
bash pruebas/probar.sh 8080 8081 ../../../viales.env
docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml down -v      # otra base para la aceptación
docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml up -d --wait
docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml \
  -f pruebas/integracion.yaml run --rm -v "$PWD/../../../informe":/salida integracion \
  bash /repo/Integracion/ID-1-Compromiso-Desde-Cero/pruebas/aceptacion.sh
docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml down -v
git switch -                                                               # de vuelta a la rama
```

`probar.sh` suma en su sección 1 la consulta de zonas y rutas por la API. `aceptacion.sh` escribe en la base del sistema, como las pruebas de integración: se corre una vez por base nueva, y no sobre la que ya usó `probar.sh`. Sobre la misma base falla `HC9_el_conjunto_de_ejemplo_esta_en_la_base_sin_pasos_a_mano`, que encuentra los cambios de `probar.sh`; y `probar.sh` después de la aceptación da 2 mal, porque cuenta los tramos y los bacheos (`SALIDA-I5.md`, sección 2). Si el primer `up -d --wait` dice que la base quedó `unhealthy` con el equipo cargado, la base termina sola sus guiones de inicio y un segundo `up -d --wait` levanta el resto. Deja la matriz y el informe en `../../../informe`, fuera del repositorio, y sale con 0 sólo si todas las historias quedan aceptadas: hoy sale con 1, sin pruebas en rojo, por HC-7.3 (sin caso) y por HC-8.3, HC-9.1 y RNF-M.1 (parciales en la matriz). Las pruebas de integración solas (`run --rm integracion`, sobre otra base nueva) salen con 1 si falla alguna. Dos `probar.sh` a la vez en el mismo equipo se pisan la respuesta, porque la escriben en `/tmp/respuesta.txt`: se corre uno por vez. La prueba desde un clon limpio es la de PdC-1, con sus propias órdenes en su `README.md`.

**El terminado, punto por punto.** El de esta etapa son los seis puntos de la definición de terminado del Plan (Anexo B) y las cinco cláusulas del cierre del compromiso. Lo que dice cada fila salió de la corrida del 2026-12-10 (`SALIDA-I5.md` y la `SALIDA.md` de PdC-1); la columna «Dónde se verá» dice qué prueba lo muestra.

| Lo que se pide | En I5 | Dónde se verá |
| --- | --- | --- |
| Cláusula A: «Desde otra computadora, con el sistema levantado con contenedores desde cero, un usuario de carga de datos consulta la zona y la ruta cargadas como datos iniciales, da de alta un tramo con su tipo de superficie, lo modifica y lo consulta» | Cumple, con el límite de «otra computadora» dicho arriba. Desde un clon limpio, el sistema levanta y `probar.sh` hace la consulta de zonas y rutas por la API, el alta, la modificación y la consulta (96 de 96); la prueba automática del recorrido, en verde (PdC-1 y la aceptación) | `probar.sh`, sección 1; `SistemaDesdeCeroTests`; PdC-1, con el límite de «otra computadora» dicho arriba |
| Cláusula B: el bacheo «con los valores de sus catálogos», su modificación y el rechazo de lo inválido | El alta, la modificación y el rechazo corrieron en I3 y en I4. Los valores del catálogo en la base: corrió (PdC-1, paso 4; `HC9_la_semilla_del_catalogo_v1_esta_en_la_base`, en verde) | La migración `CatalogoV1` se generó, y `MigracionesDeI5Tests` y `ModeloDeI5Tests`, sin base, están en verde (`SALIDA-I5.md`, pasos 1 y 3). Con base: la aceptación |
| Cláusulas C: el usuario de consulta y la fecha y el autor | Corrieron sobre I5: la aceptación da HC-7.1, 7.2 y 7.4 y HC-8.1, 8.2 y 8.4; HC-7.3 (el panel) sin caso y HC-8.3 parcial | La aceptación, HC-7 y HC-8. `SinSesionTodaOperacionTests` suma la cuarta de HC-7 para toda dirección |
| «Las pruebas de integración de cada escritura pasan contra una base PostgreSQL con PostGIS real» | Corrieron sobre I5: WebAPI 121 y las de la cuenta de la aplicación, en verde; PostGIS 13 de 13, con PostGIS real (`HC9_la_base_es_PostgreSQL_con_PostGIS_y_no_una_simulada`, en verde) | `run --rm integracion` o la aceptación, y `SistemaDesdeCeroTests`, que mira que la base sea PostGIS |
| Punto 1: los criterios de aceptación | No cumple entero: HC-1 a HC-6 aceptadas, con todas las pruebas en verde; HC-7.3 sin caso, y HC-8.3, HC-9.1 y RNF-M.1 parciales por la matriz | El informe de aceptación, criterio por criterio (`aceptacion/matriz.psv`). La matriz declara qué criterios cubre sólo en parte: HC-9.1 (el clon limpio lo mira PdC-1), HC-8.3 y RNF-M, entre otros; el número después del punto es el orden del criterio en la historia del caso (HC-9.1, el primero de HC-9). HC-7.3, el panel con el nivel 1, no tiene caso: se cumple por la API, y en el panel sigue SIN VERIFICAR en un navegador |
| Punto 2: la regla en la capa de aplicación, con pruebas unitarias | Cumple | `SALIDA-I5.md`, paso 3: `Domain` 57 y `Application` 31 en verde |
| Punto 3: expuesta en la API, con su prueba de integración, y después la pantalla | Corrió: las suites de la API (121), del panel (69) y de PostGIS (13), en verde | La aceptación, suites de la API y de PostGIS |
| Punto 4: revisada, integrada y «el sistema completo levanta con contenedores desde cero» | Levanta desde cero (PdC-1, pasos 0 a 5). La revisión y la integración, del equipo | PdC-1. La revisión y la integración son actos del equipo; el estado integrado es la etiqueta `id1-i5` |
| Punto 5: fecha y autor | Corrió sobre I5: HC-8.1, 8.2 y 8.4; HC-8.3 parcial | La aceptación, HC-8 |
| Punto 6: «Su documentación y el registro de avance están actualizados» | En parte | Este `README.md`, `INSTALACION.md` (sección 8) y las salidas. La guía de usuario (H-1) y el manual técnico (H-2) no están. El registro de avance es del equipo |

**La carpeta en esta etapa.** Sobre lo de I4, I5 suma `aceptacion/` y `pruebas/aceptacion.sh`. Cambian `db/esquema.sql` (cinco migraciones), `db/generar-esquema.sh`, `.env.example` (la etiqueta `i5`), la lista de permitidos de la imagen de la API, `pruebas/compilar.sh`, `pruebas/probar.sh`, `pruebas/integracion.sh` y `pruebas/integracion.yaml`. En la rama, `INSTALACION.md` suma la sección 8, que describe esta etapa.

**Lo que I5 no muestra.** HC-7.3, el panel con el nivel 1, que no tiene caso; y la parte de HC-8.3, HC-9.1 y RNF-M.1 que la matriz declara sin cubrir. Además: la descarga de las imágenes base y otra máquina, que quedan para el ensayo entre pares; el panel con un navegador; y H-1 y H-2.

## De la historia a la prueba

Cada historia del caso, en qué etapa se cierra y qué la prueba. Las secciones son las de `pruebas/probar.sh`; las clases, las de `tests/` (las que vienen de un ejemplo se compilan por su ruta). La matriz completa, criterio por criterio y con lo que cada caso cubre, está en `aceptacion/matriz.psv`.

| Historia | Se cierra en | El sistema levantado (`probar.sh`) | Las pruebas automatizadas | Última corrida |
| --- | --- | --- | --- | --- |
| HC-1 · Zonas y rutas | I2 el dato; I5 la consulta por la API | Sección 1 | `ZonasYRutasDelCompromisoTests` (API con base); `SistemaDesdeCeroTests` (HC-9.2) | I4, con el dato en la base y sin consulta por la API. I5: por la API, `probar.sh` sección 1, la prueba de la API y la del recorrido, en verde (`SALIDA-I5.md`, sección 6) |
| HC-2 · Alta de un tramo | I2 | Sección 2 | Las de la API del tramo de EJ-N4.20; desde I5, los casos de criterio de EJ-N5.9 | I4 (`SALIDA-I4.md`) |
| HC-3 · Consulta de un tramo | I2 | Sección 3 | Las de la API del tramo de EJ-N4.20 | I4 |
| HC-4 · Modificación de un tramo | I2 | Sección 4 | Las de la API del tramo de EJ-N4.20 | I4 |
| HC-5 · Alta de un bacheo | I3 | Sección 5 | `AltaDeBacheoTests` (EJ-N4.11); desde I5, los casos de criterio de EJ-N5.9 | I4 |
| HC-6 · Modificación de un bacheo | I3 | Sección 6 | `ModificarBacheoHandlerTests` (sin base), `ModificacionDelBacheoTests` (API con base, y panel con API falsa) | I4 |
| HC-7 · Quien consulta no modifica | I4, por la API; el panel, pendiente de corrida | Sección 10 | `MatrizDelCompromisoTests`, `IngresoTests` (EJ-N3.15); desde I5, `SinSesionTodaOperacionTests` | I4 e I5, por la API. El panel con el nivel 1, sin caso |
| HC-8 · Fecha y autor sin suplantación | I4 | Sección 10 | `AutorDelCompromisoTests`; `EscriturasConLaCuentaDeLaAppTests`, con `tramos_app`; PdC-3 | I4 |
| HC-9 · Desde cero | I5 | Todas, sobre un sistema recién levantado | `SistemaDesdeCeroTests`; PdC-1 | I5: levanta desde un clon limpio (PdC-1); `SistemaDesdeCeroTests`, 5 de 5 sobre una base nueva (`SALIDA-I5.md`, sección 6) |
