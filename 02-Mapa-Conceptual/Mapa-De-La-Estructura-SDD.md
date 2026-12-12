# El mapa de la estructura SDD: de una funcionalidad al código (EJ-N8.18)

Este documento **resume y remite**. El mapa lo enseña la guía 5, «SDD (Spec Kit)», en su primer capítulo, U-N8.0: las capas (T-N8.0.5), quién orquesta (T-N8.0.6), quién hace qué en cada paso (T-N8.0.4) y cómo ubicarse (T-N8.0.3). Aquí quedan sólo las tablas, para tenerlas a mano frente a una funcionalidad nueva, y un ejercicio para comprobar que el mapa se entendió.

Todo vale para **Spec Kit `v1.4.9`** (la etiqueta del 8/12/2026), la herramienta abierta de GitHub para el desarrollo guiado por especificaciones (SDD, *spec-driven development*). La funcionalidad de ejemplo es **E1**, la del caso de estudio de las guías: dar de alta un tramo de la red vial con su código, su superficie y sus progresivas. La carpeta de E1, `specs/001-alta-tramo/`, es la que dejó la cadena de la guía 5 (EJ-N8.6); el estado de cada artefacto del ejercicio (§5) es ILUSTRATIVO.

## Índice

1. [Las capas de la estructura](#1-las-capas-de-la-estructura)
2. [Quién orquesta: las variantes](#2-quién-orquesta-las-variantes)
3. [El ciclo en un solo nivel](#3-el-ciclo-en-un-solo-nivel)
4. [Ubicarse: qué paso aplico](#4-ubicarse-qué-paso-aplico)
5. [Ejercicio: cinco artefactos de E1 sobre el mapa](#5-ejercicio-cinco-artefactos-de-e1-sobre-el-mapa)
6. [Dónde se ve con E1](#6-dónde-se-ve-con-e1)
7. [Respuestas del ejercicio](#7-respuestas-del-ejercicio)
8. [Fuentes](#8-fuentes)

## 1. Las capas de la estructura

Entre «quiero que el sistema haga esto» y el código hay seis capas. No son pasos: están todas a la vez, y cada paso del ciclo (§3) las usa. La de arriba decide el orden de las demás.

| Capa | En Spec Kit 1.4.9 | Dónde vive | La construye a mano la guía 4 |
| --- | --- | --- | --- |
| **Quién orquesta** | La persona: corre los comandos en el chat del agente, «one at a time, reviewing each result before continuing» [SK-README] | En la cabeza de la persona; o en `.specify/workflows/speckit/workflow.yml`, si corre el workflow (§2) [SK-INIT] | T-N11.2.3, orquestación |
| La persona | Trae la funcionalidad, responde las preguntas de clarify y revisa cada artefacto antes de seguir | — | — |
| El agente | Uno solo, el agente de código que la persona eligió al preparar el repo (`--integration <clave>`) | Su editor o su terminal | T-N11.2.1, agente |
| Prompts estructurados y skills | Cada paso del ciclo es un prompt empaquetado como comando o skill del agente; los deja `specify init` | Con Claude Code, `.claude/skills/speckit-<comando>/SKILL.md` [SK-CLAUDE]; otro agente, su carpeta | T-N11.3.1, skill |
| Memoria | La constitución: los principios del proyecto, una por proyecto | `.specify/memory/constitution.md` [SK-CONST] | T-N11.3.2, memoria |
| Artefactos en el repo | Una carpeta por funcionalidad, con la spec, el plan y las tareas; y el código | `specs/NNN-nombre/` [SK-SPECIFY]; para E1, `specs/001-alta-tramo/` (la de EJ-N8.6) | — |

Qué deja `specify init` en el repo, archivo por archivo, se ve en EJ-N8.5 (§6) y en el árbol de la lámina de la guía 5.

## 2. Quién orquesta: las variantes

La pregunta que separa las variantes es una sola: **¿quién decide el paso siguiente?**

| Variante | Quién decide el paso siguiente | Cómo | Fuente |
| --- | --- | --- | --- |
| Spec Kit | La persona, paso a paso | Corre cada comando en el chat del agente, de a uno, y revisa el resultado | [SK-README] |
| Spec Kit, con su workflow | El CLI de Spec Kit | `specify workflow run speckit`: «Full SDD delivery cycle with specification and plan review gates». Corre specify, plan, tasks e implement, con una revisión después de la spec y otra después del plan; converge no está entre sus pasos | [SK-WF], [SK-WFYML] |
| Kiro | El producto | «All specs follow a three-phase workflow»: requisitos, diseño y tareas. Las tareas las corre Kiro: «Run tasks individually or all at once». En cada fase la persona puede revisar los documentos con el botón «Review»; el modo «Quick Spec» los genera «without approval gates» (sin compuertas de aprobación) | [KIRO] |
| BMAD 7.2.1 | La persona, con un agente guía | El agente `bmad` aconseja el paso siguiente («ask "What's next?"») y la persona llama a cada especialista: analista, PM, PO, UX, arquitecto y dev | [BMAD-HOW], [BMAD-AG] |

Un SDD propio, con su orquestador y sus reglas, es otra variante más: lo nombra T-N8.0.6 y no se enseña en la guía 5.

## 3. El ciclo en un solo nivel

Los pasos 0 y 1 se hacen **una vez por proyecto**; del 2 al 9, **por funcionalidad**: «Create a constitution once per project and repeat the remaining steps for each feature» [SK-README]. Los opcionales están marcados. El nombre del comando cambia con el agente: en Claude Code y en GitHub Copilot es `/speckit-plan`, con guion; en Codex, `$speckit-plan`. La forma con punto, `/speckit.plan`, es la notación de la documentación de referencia, «Dotted slash-command notation used in the references», y la regla es «Use the form exposed by your agent» (usá la forma que expone tu agente) [SK-CLI]. Las tablas de este documento nombran cada paso por su comando, sin la barra. La lámina de la guía 5 numera los pasos SK-0 a SK-9.

| Paso | Comando | Pregunta | Lo que deja | La persona | El agente | Tema de la guía 5 |
| --- | --- | --- | --- | --- | --- | --- |
| 0 | `specify init`, en la terminal | ¿Con qué agente voy a trabajar, y qué le deja Spec Kit en el repo? | `.specify/` y los comandos o skills del agente | Elige el agente y corre el comando | Recibe los comandos como prompts o skills | T-N8.0.5 |
| 1 | constitution (constitución) | ¿Qué principios valen para todas las funcionalidades del proyecto? | `.specify/memory/constitution.md` | Fija los principios y los revisa | La redacta desde la plantilla | T-N8.2.1 |
| 2 | specify (especificar) | ¿Qué debe hacer la funcionalidad, y por qué, sin decir con qué? | `specs/NNN-nombre/spec.md` | Describe la funcionalidad y revisa la spec | La redacta desde la plantilla | T-N8.2.2 |
| 3 | clarify (aclarar), opcional | ¿Qué quedó sin decidir en la spec antes de planificar? | `spec.md` corregida | Responde y decide | Hace hasta cinco preguntas por vuelta; se puede volver a correr | T-N8.2.3 |
| 4 | plan (planificar) | ¿Con qué stack y con qué diseño se construye, sin romper la constitución? | `plan.md`, con `research.md`, `data-model.md`, `contracts/` y `quickstart.md` | Da el stack y revisa el plan | Investiga y diseña | T-N8.3.1 |
| 5 | checklist (revisar los requisitos), opcional | ¿Los requisitos están bien escritos: claros, completos y medibles? | `checklists/*.md` | Pide la lista y corrige la spec | Genera la lista | T-N8.3.4 |
| 6 | tasks (tareas) | ¿En qué tareas, y en qué orden, se construye? | `tasks.md` | Revisa el orden | Las deriva del plan | T-N8.3.2 |
| 7 | analyze (analizar), opcional | ¿La spec, el plan y las tareas dicen lo mismo? | Un informe; no cambia archivos | Aprueba qué se corrige | Lee los tres y señala | T-N8.3.4 |
| 8 | implement (implementar) | ¿Cómo se pasa de las tareas al código? | El código, y `tasks.md` marcado | Revisa el resultado | Escribe el código y corre lo que pide cada tarea | T-N8.3.3 |
| 9 | converge (contrastar y completar) | ¿El código hace lo que dicen la spec, el plan y las tareas? | «Converged», o tareas nuevas al final de `tasks.md` | Decide si sigue | Compara y agrega tareas | T-N8.4.4 |

Las columnas «La persona» y «El agente» son las de la lámina de la guía 5; lo que deja cada paso, el de la referencia de comandos [SK-REF] y las plantillas de cada comando (las marcas de implement: [SK-IMPL]). Lo que se repite:
- **Implement y converge**, hasta que converge diga «Converged»: «Repeat implement and converge until convergence reports `Converged`» [SK-README].
- **Si cambia un requisito, primero la spec**, y después lo que sigue (T-N8.4.2).

Converge no corre pruebas. Contrasta el código con la spec, el plan y las tareas, y lo que falta lo agrega como tareas: «Assess the current codebase against the feature's spec, plan, and tasks, then append any remaining unbuilt work as new tasks to tasks.md so implement can complete it» [SK-CONV]. Las pruebas se piden en la spec y se corren en la parte 2 de la guía (U-N8.4).

**Las dos partes de la guía** cortan el ciclo así: la parte 1, el diseño, va del paso 0 al 8; la parte 2, las pruebas, empieza en el 9.

## 4. Ubicarse: qué paso aplico

**Primero, si el cambio lleva spec.** No todo cambio la necesita: «A small change can stay in an issue and PR» [SK-SDLC]. Cuándo conviene la spec y cuándo no, lo discute T-N8.0.3.

**Después, el artefacto que falta decide el paso.** La pregunta es: *¿qué artefacto de esta funcionalidad todavía no existe, o no está aprobado?* Se busca de arriba abajo en la columna «Lo que deja» de §3, y el primero que falta da el paso.

| Lo que hay | Lo que falta, o no está aprobado | Paso |
| --- | --- | --- |
| Nada: el repo sin `.specify/` | La preparación | 0, `specify init` |
| `.specify/`, con la constitución todavía con marcadores | La constitución completa | 1, constitution |
| La constitución | La spec de la funcionalidad | 2, specify |
| `spec.md` con decisiones abiertas | Las respuestas a esas decisiones | 3, clarify |
| `spec.md` aprobada | El plan | 4, plan |
| `plan.md` aprobado | Las tareas | 6, tasks (antes, el 5 si se quiere revisar los requisitos) |
| `tasks.md` aprobado | El código | 8, implement (antes, el 7 si se quiere ver que los tres digan lo mismo) |
| El código | El contraste con la spec | 9, converge |
| `tasks.md` con tareas nuevas de converge | El código de esas tareas | 8, implement, y otra vez el 9 |
| «Converged» | Las pruebas corridas y su matriz | La parte 2 de la guía (U-N8.4) |

Dos filas piden cuidado. «Aprobado» no es «existe»: lo aprueba la persona, y un archivo que el agente dejó y nadie leyó cuenta como no aprobado. Y «decisiones abiertas» no son sólo las marcas `[NEEDS CLARIFICATION]` que admite la plantilla de la spec: en la cadena de E1, la spec salió sin ninguna marca y con cuatro decisiones que el agente tomó solo (EJ-N8.6). «Converged» no termina la funcionalidad: después siguen las pruebas (T-N8.0.3).

## 5. Ejercicio: cinco artefactos de E1 sobre el mapa

Los cinco salen del ciclo de E1 en un repo con Spec Kit y Claude Code. Para cada uno, contestá: **en qué capa** de §1 está, **qué paso** de §3 lo dejó, **qué paso sigue** y **qué decide la persona** en ese paso.

1. `.claude/skills/speckit-plan/SKILL.md`.
   *Pista:* la columna «Dónde vive» de §1 y la fila del paso 0 de §3.
2. `.specify/memory/constitution.md`, ya completa, en un repo donde `specs/` está vacía.
   *Pista:* la tabla de §4, de arriba abajo.
3. `specs/001-alta-tramo/spec.md`, con dos marcas `[NEEDS CLARIFICATION]`: una sobre qué pasa si el código del tramo ya existe y otra sobre el formato del código.
   *Pista:* la fila de `spec.md` en §4 y la del paso 3 en §3.
4. `specs/001-alta-tramo/plan.md`, aprobado, sin `tasks.md` al lado.
   *Pista:* §4; mirá también cuáles pasos son opcionales en §3.
5. `specs/001-alta-tramo/tasks.md`, con todas las tareas marcadas y una sección nueva al final con dos tareas sin marcar.
   *Pista:* el párrafo sobre converge de §3 y las dos últimas filas de §4.

Las respuestas están en §7. Si una no coincide, la sección de la guía 5 que la explica es la de la columna «Tema» de §3.

## 6. Dónde se ve con E1

Los artefactos de E1 se construyen en la guía 5, en cadena, sobre el esqueleto de la guía 1 (EJ-N1.11):

| Ejemplo | Qué muestra | Carpeta |
| --- | --- | --- |
| EJ-N8.5 | Spec Kit fijado en `v1.4.9`, `specify init` sobre el esqueleto, lo que deja en el repo y la constitución del proyecto vial (pasos 0 y 1) | `Ejemplos/05-SDD/EJ-N8.5-Constitucion/` |
| EJ-N8.6 | La spec de E1 desde una frase, con el pedido suelto como versión mala (paso 2) | `Ejemplos/05-SDD/EJ-N8.6-Spec-E1/` |
| EJ-N8.7 | Clarify sobre esa spec (paso 3) | `Ejemplos/05-SDD/EJ-N8.7-Clarify-E1/` |
| EJ-N8.8 | El plan, el checklist, las tareas y el informe de analyze (pasos 4 a 7) | `Ejemplos/05-SDD/EJ-N8.8-Plan-Y-Tareas-E1/` |
| EJ-N8.9 | Implement y converge hasta «Converged» (pasos 8 y 9) | `Ejemplos/05-SDD/EJ-N8.9-Converge-Y-Matriz-E1/` |

Cada carpeta trae su `README.md` y su `SALIDA.md`, con las órdenes y lo que salió. Para preparar el repo, la versión se fija al instalar [SK-INSTALL]:

```bash
uv tool install specify-cli --from git+https://github.com/github/spec-kit.git@v1.4.9
specify init --here --force --integration <clave>
```

`<clave>` es el nombre de la integración del agente, no una credencial; `--here` inicia en la carpeta actual y `--force` lo permite aunque no esté vacía [SK-EXIST]. Pide Python 3.11 o más y `uv` [SK-INSTALL].

## 7. Respuestas del ejercicio

1. **Capa:** prompts estructurados y skills. **Lo dejó** el paso 0, `specify init`, con la integración de Claude Code. **Sigue** el paso 1 si el proyecto no tiene constitución; si ya la tiene, es una pieza que se usa en el paso 4, no un paso pendiente. **La persona** eligió el agente al preparar el repo.
2. **Capa:** memoria. **La dejó** el paso 1 (el 0 copia la plantilla [SK-INIT]; constitution la completa [SK-CONST]). **Sigue** el paso 2, specify: falta la spec de la funcionalidad. **La persona** describe E1 en una frase y revisa la spec antes de seguir.
3. **Capa:** artefactos en el repo. **La dejó** el paso 2. **Sigue** el paso 3, clarify: las dos marcas son decisiones abiertas. **La persona** responde y decide; el agente vuelca las respuestas en la spec.
4. **Capa:** artefactos en el repo. **Lo dejó** el paso 4. **Sigue** el paso 6, tasks, o antes el 5 si se quiere revisar los requisitos. **La persona** revisa el orden de las tareas.
5. **Capa:** artefactos en el repo. **Lo dejaron** el paso 6 (las tareas), el 8 (las marcas) y el 9 (la sección nueva: converge encontró trabajo sin hacer). **Sigue** el paso 8, implement, y después otra vez el 9. **La persona** decide si sigue. Cuando converge diga «Converged», la funcionalidad todavía no terminó: siguen las pruebas corridas y su matriz, en la parte 2 de la guía (U-N8.4).

## 8. Fuentes

Spec Kit, etiqueta `v1.4.9` (commit `37ab63b`, 8/12/2026), https://github.com/github/spec-kit/tree/v1.4.9, consultado el 9/12/2026:
- [SK-README] `README.md`, líneas 105 a 121 («Spec-Driven Development»).
- [SK-INSTALL] `docs/installation.md`, líneas 10 y 31.
- [SK-CLI] `docs/integrations/cli.md`, líneas 21 a 31 (cómo se escribe el comando en cada agente).
- [SK-REF] `docs/reference/agentic-sdd.md`: clarify (línea 63), analyze (línea 115) y converge (líneas 149 a 158).
- [SK-INIT] `src/specify_cli/command_init.py`: la constitución inicial (línea 231) y el workflow que se copia a `.specify/workflows/speckit/` (líneas 877 a 885).
- [SK-IMPL] `templates/commands/implement.md`, línea 169 (cada tarea hecha se marca `[X]`).
- [SK-EXIST] `docs/how-to/existing-projects.md`, líneas 16 a 20.
- [SK-WF] `docs/workflows/overview.md`, línea 77; [SK-WFYML] `workflows/speckit/workflow.yml`.
- [SK-CLAUDE] `docs/integrations/claude.md`, línea 22.
- [SK-CONST] `templates/commands/constitution.md`, línea 77.
- [SK-SPECIFY] `templates/commands/specify.md`, líneas 86 a 94.
- [SK-CONV] `templates/commands/converge.md`, campo `description`.
- [SK-SDLC] `docs/guides/agentic-sdlc.md`, línea 284.
- Licencia MIT, «Copyright GitHub, Inc.» (`LICENSE`).

BMAD Method, etiqueta `v7.2.1` (commit `5b9138e`, 6/12/2026), https://github.com/bmad-code-org/BMAD-METHOD/tree/v7.2.1, consultado el 9/12/2026:
- [BMAD-HOW] `docs/start/how-bmad-works.md`, línea 45.
- [BMAD-AG] `docs/agents/`: un archivo por especialista.

[KIRO] Kiro, «Specs», https://kiro.dev/docs/specs/ («Page updated: November 15, 2026»), consultada el 9/12/2026: sección «Three-Phase Workflow», el botón «Review» y el modo «Quick Spec».

La comprobación de lo que este documento cita está en `Mapa-De-La-Estructura-SDD.SALIDA.md`, al lado.
