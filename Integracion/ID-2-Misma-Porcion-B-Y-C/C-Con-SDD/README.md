# ID-2 · Línea C: el caso con desarrollo guiado por especificaciones (ID-2C)

**Qué es.** La mitad SDD de ID-2, «la misma porción con B y con C». La línea C construye el caso como enseña la guía 5: una funcionalidad por vez, cada una con su spec, llevada por el ciclo de Spec Kit 1.4.9 hasta que converge da «Converged». La línea B hace E1 por el método tradicional en [`../B-Tradicional/`](../B-Tradicional/), y [`../Comparacion.md`](../Comparacion.md) pone las dos lado a lado.

**Estado:**
- `id2c-i1`, el punto de partida (el esqueleto con Spec Kit y la constitución): compila y pasa sus pruebas ([`SALIDA-I1.md`](SALIDA-I1.md)).
- `id2c-i2`, E1 con la spec 001 convergida: copia declarada del estado de EJ-N8.9; sus pruebas no se volvieron a correr en esta carpeta ([`SALIDA-I2.md`](SALIDA-I2.md)).
- `id2c-i3`, E2 por la spec 002, el bacheo: ciclo hasta «Converged», con las pruebas corridas ([`SALIDA-I3.md`](SALIDA-I3.md)). «Converged» no es «terminada»: según su constitución no lo está, porque analyze dejó abierto un hallazgo crítico (D1) sin ronda de decisiones y no hubo revisión. Queda así a propósito: es lo que pasó.
- Los niveles y el autor (HC-7 y HC-8, spec 003) y el sistema desde cero (HC-9, spec 004): A CONSTRUIR.

Los datos (zonas, rutas, códigos, progresivas) son ILUSTRATIVO: inventados, el conjunto de ejemplo del caso. Las claves de los archivos de configuración son de desarrollo y están rotuladas así.

## Índice

- [Las siglas](#las-siglas)
- [Las funcionalidades, por etiqueta](#las-funcionalidades-por-etiqueta)
- [Qué hay en la carpeta](#qué-hay-en-la-carpeta)
- [Por qué los proyectos se llaman EJ-N1.11](#por-qué-los-proyectos-se-llaman-ej-n111)
- [Cómo se trabajó con el agente](#cómo-se-trabajó-con-el-agente)
- [Cómo se mira y cómo se corre](#cómo-se-mira-y-cómo-se-corre)
- [Lo que esta carpeta no muestra](#lo-que-esta-carpeta-no-muestra)
- [Cómo se usa](#cómo-se-usa)
- [Precondiciones](#precondiciones)
- [Fuentes](#fuentes)

## Las siglas

- **E1 y E2** son escenarios del caso (marco de referencia, sección 2) <!-- etapa 6: enlace a 01-Marco-De-Referencia/Marco-De-Referencia.md, sección 2 -->. E1: el alta de un tramo con su superficie y su consulta. E2: el alta de un bacheo sobre un tramo que ya existe.
- **HC-1 a HC-9** son las historias del caso (caso de estudio, sección 3) <!-- etapa 6: enlace a 01-Marco-De-Referencia/Caso-De-Estudio.md, sección 3 -->.
- **SDD** es el desarrollo guiado por especificaciones, la línea C del marco (sección 7). **Spec Kit** es la herramienta de GitHub que lo implementa en la guía 5; sus pasos se nombran SK-0 a SK-9 <!-- etapa 6: enlace a T-N8.1.3 -->.
- **Spec** es la carpeta `specs/NNN-…/` de una funcionalidad: `spec.md` (qué), `plan.md` (cómo), `tasks.md` (las tareas) y sus anexos.
- **Converge** (SK-9) compara el código con la spec, el plan y las tareas; si encuentra una diferencia, agrega una tarea. «Converged» quiere decir que no agregó ninguna.

## Las funcionalidades, por etiqueta

Hay una etiqueta de git por funcionalidad cerrada. La carpeta en la rama muestra la última; las anteriores se leen en su etiqueta.

| Etiqueta | Commit | Spec | Historias | Cómo se hizo | Salida |
| --- | --- | --- | --- | --- | --- |
| `id2c-i1` | `13ee442` | La constitución, una sola vez | — | Copia declarada de EJ-N8.5: el esqueleto EJ-N1.11 con `specify init` y la constitución del caso | `SALIDA-I1.md`: 10 proyectos, `build` sin avisos, 5 pruebas en verde |
| `id2c-i2` | `af27cb3` | `specs/001-alta-tramo/` | HC-2 y HC-3 | Copia declarada del estado final de EJ-N8.9: la spec 001 convergida, más el cambio de E2 que entró por la spec (la consulta de un tramo por su código) | `SALIDA-I2.md`: la copia es igual al origen; 28 criterios, ninguno sin prueba. Las 118 pruebas en verde son las de EJ-N8.9 |
| `id2c-i3` | `025baa0` | `specs/002-alta-bacheo/` | HC-5 y HC-6, en cinco historias | Ciclo entero de Spec Kit sobre `id2c-i2`: specify, tres vueltas de clarify, plan, checklist, tasks, analyze (sin ronda de decisiones), implement y una vuelta de converge. «Converged»; no terminada según su constitución (D1 abierto, sin revisión) | `SALIDA-I3.md`: 246 pruebas en verde, 38 criterios con prueba, 8 escenarios del quickstart contra el sistema levantado |

**Por qué E1 no se volvió a correr.** La cadena de la guía 5 ya llevó E1 de punta a punta, con sus sesiones, sus informes y sus mutantes, en EJ-N8.5 a EJ-N8.9. Correrla otra vez habría dejado dos specs de E1 que podían diferir. `id2c-i2` copia ese estado y lo declara; la funcionalidad nueva empieza en E2.

**Lo que C no cubre de E1.** La spec 001 deja fuera la modificación del tramo (HC-4) y el alta de rutas (`spec.md`, «Clarifications» y «Assumptions»), y no trae la consulta de zonas de HC-1. Las rutas de partida se cargan con `psql`, como dice `specs/001-alta-tramo/quickstart.md`.

## Qué hay en la carpeta

| Ruta | Qué es |
| --- | --- |
| `.specify/` | Lo que dejó `specify init` (Spec Kit 1.4.9, `integration.json`): las plantillas, los guiones y el flujo de trabajo |
| `.specify/memory/constitution.md` | La constitución del caso: nueve principios (código abierto, .NET 10, arquitectura limpia, regla → API → pantalla, PostGIS, pruebas contra PostGIS real, trazabilidad, historias «dado, cuando, entonces», contenedores) |
| `.claude/skills/speckit-*/` | Las nueve skills de Spec Kit para el agente, una por comando |
| `specs/001-alta-tramo/` | E1: la spec, el plan, el contrato (`contracts/`), el modelo de datos, el quickstart, los checklists y las tareas |
| `specs/002-alta-bacheo/` | E2: lo mismo para el bacheo |
| `src/`, `tests/` | Seis proyectos (Domain, Application, Infrastructure, WebAPI, Contracts y Panel) y cuatro de pruebas |
| `ID-2C-Con-SDD.slnx` | La solución de esta carpeta: los diez proyectos, la constitución y las specs como archivos |
| `EJ-N1.11-Esqueleto.slnx` | La solución con la que trabajó el agente: los mismos diez proyectos |
| `compose.yaml`, `.dockerignore` | La base PostGIS, la API y el panel en contenedores |
| `global.json`, `Directory.Packages.props`, `.config/dotnet-tools.json` | El SDK, los paquetes y `dotnet-ef`, con versión fija |
| `sesiones/002-alta-bacheo/` | La frase de la spec y las respuestas de clarify, escritas antes de cada sesión (ILUSTRATIVO); las consignas que recibió el agente; la transcripción de cada sesión. Las de E1 están en las carpetas de EJ-N8.6 a EJ-N8.9 |
| `SALIDA-I1.md` a `SALIDA-I3.md` | La salida de cada etiqueta. Cada una queda al lado de las anteriores |

## Por qué los proyectos se llaman EJ-N1.11

Los proyectos conservan el nombre del esqueleto del que salen (`EJ-N1.11.Tramos.*`), y `EJ-N1.11-Esqueleto.slnx` sigue en la carpeta. El motivo: el plan de la spec 001 los nombra así (la orden `dotnet test EJ-N1.11-Esqueleto.slnx` y el árbol de carpetas de `plan.md`). Si se renombraran, la copia de `id2c-i2` dejaría de coincidir con su spec. `ID-2C-Con-SDD.slnx` es la solución propia de la carpeta y lista los mismos proyectos.

## Cómo se trabajó con el agente

- **El agente:** Claude Code 2.1.310, con el modelo informado `claude-opus-5-5`, sin interfaz interactiva: `claude -p`, una sesión por comando de Spec Kit. Es la herramienta de quien desarrolla; la aplicación no usa ningún modelo.
- **Lo que se escribió antes:** la frase de la spec, que pide las pruebas (unitarias para las reglas, de integración contra PostGIS real), y las respuestas para clarify, un archivo por vuelta. Quien redacta la salida copia la sesión, no la reescribe.
- **Lo que recibió el agente:** el repositorio de trabajo, el comando y la consigna. Trabajó en un repositorio aparte, con un commit por paso; esta carpeta es su último commit, sin `.git`.
- **Las pruebas y el sistema:** en contenedores, con `mcr.microsoft.com/dotnet/sdk:10.0.403`, `postgis/postgis:18-3.7` y `mcr.microsoft.com/dotnet/aspnet:10.0.14`.

Lo que pasó en cada paso de la spec 002, con su duración, lo que el agente informó por su cuenta y lo que converge no vio, está en `SALIDA-I3.md`, secciones 3 y 6.

## Cómo se mira y cómo se corre

Para mirar una etiqueta sin cambiar de rama, desde la raíz del clon:

```bash
git ls-tree --name-only id2c-i2 Integracion/ID-2-Misma-Porcion-B-Y-C/C-Con-SDD/specs/   # qué specs había en i2
git show id2c-i2:Integracion/ID-2-Misma-Porcion-B-Y-C/C-Con-SDD/SALIDA-I2.md
```

Para compilar, probar y levantar el estado actual, las órdenes son las de `SALIDA-I3.md`, sección 7: se levanta la base, se fija `TRAMOS_PRUEBAS_DB`, se corre `dotnet test ID-2C-Con-SDD.slnx` y después el sistema con `docker compose up -d --build`. Se baja con `docker compose down -v`.

Para rehacer el ciclo de la spec 002 con un agente, las consignas están en `sesiones/002-alta-bacheo/consignas/`, en el orden de `SALIDA-I3.md`, sección 3, sobre el estado de `id2c-i2`.

## Lo que esta carpeta no muestra

- **Que `id2c-i2` pase sus pruebas en esta carpeta: ya no es una deducción, se midió.** El 2026-12-10, `dotnet test` sobre `git archive id2c-i2`, fuera del repositorio, con las imágenes de `SALIDA-I3.md` (sección 2) y PostGIS real, dio 118 en verde y ninguna falla, las mismas 118 de EJ-N8.9 (`SALIDA-I2.md`, sección 7). Las pruebas de los dos archivos de la 001 a los que el agente subió la espera en `id2c-i3` pasaron acá con la espera de antes, en este equipo y esa noche.
- **Que cada prueba proteja su criterio.** La matriz de las dos specs se arma por nombres de métodos. Los mutantes se corrieron sólo para la spec 001 (EJ-N8.9, sección 10).
- **Los hallazgos de analyze, aplicados.** En la spec 002 quedó abierto uno crítico (D1: falta la tarea del registro de avance), no hubo ronda de decisiones sobre el informe, como sí la hubo en E1 (EJ-N8.8, sección 6), y aun así converge dio «Converged».
- **El mismo contrato que EJ-N3.6.** La spec 001 escribió el suyo: el tramo vive en `/tramos`, no en `/api/tramos`, con otros nombres de campo. PdC-6 lo muestra.
- **Lo que piden HC-7 a HC-9:** las specs 003 y 004 no se escribieron.

## Cómo se usa

1. Leé la frase de E2 (`sesiones/002-alta-bacheo/frase-specify.md`) y escribí vos tres historias con sus criterios antes de abrir `specs/002-alta-bacheo/spec.md`.
2. Compará las tuyas con las cinco de la spec. Anotá qué preguntó clarify que vos no habías previsto (`respuestas-clarify*.md`).
3. Tomá dos criterios de la spec y buscá su prueba en `tests/` por el nombre (`CA_x_y_…`). Leé si la prueba mira lo que el criterio dice.
4. Abrí `SALIDA-I3.md`, sección 3, y buscá lo que el agente hizo fuera de las tareas.
5. Recién después, la comparación: [`../Comparacion.md`](../Comparacion.md).

**Para pensar.**
- ¿Por qué converge dio «Converged» con un hallazgo crítico de analyze abierto? *Pista:* `SALIDA-I3.md`, sección 6, qué lee converge.
- ¿Qué principio de la constitución pide que cada escritura guarde fecha y autor, y qué cambió en la spec 001 cuando entró el bacheo? *Pista:* `.specify/memory/constitution.md`, principio VII, y `SALIDA-I3.md`, sección 1, «Qué cambia respecto de `id2c-i2`».

## Precondiciones

- La guía 1 (el esqueleto EJ-N1.11 y sus capas), la guía 4 hasta U-N11.3 (agente, skill y memoria) y la guía 5.
- Para mirar las etiquetas: `git` y un clon con sus etiquetas.
- Para correr: Docker con Compose, o el SDK de .NET de `global.json` y la base en un contenedor.
- Para rehacer el ciclo: Python 3.11 o más, `uv`, Spec Kit 1.4.9 (como lo instala EJ-N8.5) y un agente de código con su clave.

## Fuentes

Las piezas que esta carpeta reúne son de este repositorio: EJ-N1.11, EJ-N8.5 a EJ-N8.9 y EJ-N3.6, y las etiquetas `id2c-i1` a `id2c-i3`. Spec Kit 1.4.9, de GitHub: https://github.com/github/spec-kit, etiqueta `v1.4.9`. El marco de referencia y el caso de estudio son los de las guías (versión 0.2.0 del caso). Cada `SALIDA` lista sus versiones e imágenes.
