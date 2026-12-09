# ID-1 · El compromiso desde cero: la base, la API y el panel con un solo comando

**Qué es.** La integración del caso de estudio: una sola aplicación, la del compromiso, que crece por incrementos, de I0 a I7, y en cada uno junta lo que enseñan las guías. Cada incremento con código queda en una etiqueta de git y tiene su salida. La carpeta, tal como está en la rama, es la del último incremento construido.

**Estado:** I0, I1 e I2, construidos y corridos el 2026-12-09. A CONSTRUIR: los incrementos siguientes, entre ellos la identidad (I4) y «desde cero en otra computadora» (I5), que suman a esta carpeta sin reescribirla.

## Los estados de la carpeta

Antes de I1, esta carpeta fue EJ-N6.11, el ejemplo de U-N6.5 de la guía de Entorno: la base, la API y el panel de EJ-N3.16 con Compose. EJ-N6.12 usa ese estado. Cada estado tiene su código, sus imágenes, sus datos y su salida:

| Estado | Dónde queda | Código | Imágenes | Datos | Salida |
| --- | --- | --- | --- | --- | --- |
| EJ-N6.11, antes de I1 | El commit `95c5fdd` | EJ-N3.16 | Los Dockerfile de EJ-N6.10 | El `sql/datos.sql` de EJ-N2.12 | `SALIDA.md` |
| I1 · El esqueleto | La etiqueta `id1-i1` | EJ-N1.11 | Los Dockerfile de EJ-N6.10, con `EJ` y `PREFIJO` | Ninguno: la base tiene sólo sus cuentas | `SALIDA-I1.md` |
| I2 · La porción A | La etiqueta `id1-i2` | EJ-N4.20 | Los de `imagenes/` | El `sembrar.sql` de EJ-N4.20 | `SALIDA-I2.md` |

I0 no tiene estado propio, porque no agrega archivos (ver su sección). En las etiquetas `id1-i1` e `id1-i2`, la salida de I1 se llama `SALIDA.md`, y la de EJ-N6.11 no está: se lee en `95c5fdd` o en la rama.

Las órdenes de cada estado se corren con la carpeta en ese estado. Desde la raíz del clon, con los cambios propios guardados antes:

```bash
git switch --detach id1-i1     # o id1-i2, o 95c5fdd para EJ-N6.11
# … las órdenes de la sección de ese estado …
git switch -                   # de vuelta a la rama
```

## Qué hay en la carpeta

| Ruta | Qué es | La usa |
| --- | --- | --- |
| `compose.yaml` | Los servicios, el volumen nombrado y el arranque ordenado. Cambia en cada estado | Todos |
| `.env.example` | La plantilla de las variables, sin claves. Su copia con claves va fuera del repositorio | Todos |
| `.gitignore` | Por si alguien deja la copia con claves en esta carpeta: no entra | Todos |
| `ID-1-Compromiso-Desde-Cero.slnx` | La solución: los proyectos del paso de la cadena, por su ruta | I1, I2 |
| `db/20-cuentas.sh` | Las cuentas `tramos_duenio` y `tramos_app`, con las claves del entorno del servicio | Todos |
| `db/30-esquema.sh` | El esquema, aplicado como la dueña, y los permisos de la API | EJ-N6.11, I2 |
| `db/esquema.sql` | El script idempotente de las migraciones de EJ-N3.16, generado con `dotnet ef` y sin editar | EJ-N6.11, I2 |
| `db/generar-esquema.sh` | Lo que vuelve a generar `db/esquema.sql`, dentro del contenedor del SDK | EJ-N6.11 |
| `imagenes/api/`, `imagenes/panel/` | Los Dockerfile de la API y del panel de EJ-N4.20, con su lista de permitidos | I2 |
| `pruebas/compilar.sh` | Compila la solución y corre las pruebas que no piden base ni API | I1, I2 |
| `pruebas/probar.sh` | Las pruebas del sistema levantado. Cambia en cada estado | Todos |
| `pruebas/sin-espera.yaml` | La falla provocada del arranque ordenado (T-N6.5.2) | EJ-N6.11 |
| `pruebas/integracion.yaml`, `pruebas/integracion.sh` | Las pruebas de integración contra el PostGIS del sistema levantado | I2 |
| `INSTALACION.md` | La guía de instalación: lo que lee quien instala sin los practicantes al lado | EJ-N6.11 |
| `THIRD-PARTY-NOTICES.md` | Los avisos de terceros de lo que este sistema usa y entrega | Todos; no cambia |
| `SALIDA.md`, `SALIDA-I1.md`, `SALIDA-I2.md` | Las salidas de EJ-N6.11, de I1 y de I2 | Cada estado, la suya |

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
| PdC-4 | Dirección de dependencias: las pruebas de las capas y la del panel en verde, y tres referencias prohibidas que compilan, cada una vista en rojo | [`PdC-4-Direccion-De-Dependencias/`](../Pruebas-De-Concepto/PdC-4-Direccion-De-Dependencias/) | Corre sobre EJ-N1.11, el código de la etiqueta, y suma la prueba del panel: 7 de 7 en verde con el esqueleto tal cual, rojo con cada referencia prohibida y otra vez 7 de 7 al quitarlas (su `SALIDA.md`, sección 2) | U-N1.6; T-N5.7.3 |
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
| Las referencias entre capas siguen la regla, con la prueba en verde | Cumple para las capas | Las pruebas de referencias de `Domain`, `Application` e `Infrastructure` están entre las 138 del paso 1. Ninguna prueba vigila todavía las referencias del panel en esta etapa. La de PdC-4 corrió sobre `id1-i1`, y en I2 el panel suma la biblioteca de componentes |
| Además: la cuenta de la API no puede más de lo que necesita | Cumple | Paso 7, sección 5: `tramos_app` tiene `INSERT` y `UPDATE` sobre `Tramos`, y no `DELETE` |
| Además: las claves fuera del repositorio y de las imágenes | Cumple | Paso 10: cada una de las tres claves aparece 0 veces en la configuración y el historial de `tramos-api:i2` y `tramos-panel:i2` |

**La carpeta en esta etapa.** En la etiqueta `id1-i2`, I2 usa `ID-1-Compromiso-Desde-Cero.slnx`, `compose.yaml`, `.env.example`, `.gitignore`, `db/20-cuentas.sh`, `db/30-esquema.sh`, `db/esquema.sql`, `imagenes/api/` e `imagenes/panel/`, `pruebas/compilar.sh`, `pruebas/probar.sh`, `pruebas/integracion.yaml`, `pruebas/integracion.sh` y `SALIDA-I2.md`. No usa `db/generar-esquema.sh`, porque el esquema no cambió desde EJ-N3.16, ni `pruebas/sin-espera.yaml`, la falla provocada del arranque ordenado, que esta corrida no repitió. La sección «Antes de I1» describe la carpeta como la dejó EJ-N6.11. Las tres diferencias con I2 son estas: aquel código es el de EJ-N3.16, que en I2 es el de EJ-N4.20; aquellas imágenes salen de los Dockerfile de EJ-N6.10, que en I2 son los de `imagenes/`; y aquellos datos son el `sql/datos.sql` de EJ-N2.12, que en I2 es el `sembrar.sql` de EJ-N4.20. `INSTALACION.md` y `THIRD-PARTY-NOTICES.md` no cambian en esta etapa.

**Lo que I2 no muestra.** Las cinco diferencias de arriba. Tampoco muestra las escrituras hechas desde la pantalla contra esta API: `curl` ve el HTML que manda el panel, pero no maneja sus formularios. El alta y la modificación desde el panel están probadas en las 54 pruebas del panel, contra una API falsa (paso 1), y contra la API de verdad en la salida de EJ-N4.20, no en esta. No se abrió ningún navegador. Y el sistema no se levantó en otra computadora: eso es de I5.
