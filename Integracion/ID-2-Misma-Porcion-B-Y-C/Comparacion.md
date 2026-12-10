# ID-2 · La misma porción con B y con C: la comparación (EJ-N8.10)

**Qué es.** Dos tablas que ponen lado a lado dos caminos para construir lo mismo. La primera compara el escenario E1 hecho con el método tradicional (línea B, [`B-Tradicional/`](B-Tradicional/)) y con desarrollo guiado por especificaciones (línea C, [`C-Con-SDD/`](C-Con-SDD/)): los artefactos, los tiempos declarados y los defectos. La segunda pone «C a mano», como se arman las piezas en la guía 4, frente a «C con Spec Kit», como las trae la guía 5.

**Estado:** escrita el 2026-12-09 con lo registrado en las piezas que enlaza. Ninguna cifra de esta página sale de una corrida hecha para ella, salvo las de [PdC-6](../Pruebas-De-Concepto/PdC-6-Dos-Metodos/), que se corrió para esta comparación: las pruebas de caja negra y los cotejos del esqueleto y del contrato.

**Cómo se lee.** Es un contraste, no un ranking: ninguna fila dice que una línea sea mejor que la otra ni que una «baje» a la otra. Los tiempos son de agentes de código, no de practicantes, y las dos líneas no se midieron igual (sección [Lo que esta comparación no puede decir](#lo-que-esta-comparación-no-puede-decir)). Por eso esta página **no dice cuál de los dos caminos es más rápido.**

Los datos de todas las piezas (zonas, rutas, códigos, progresivas) son ILUSTRATIVO: inventados, el conjunto de ejemplo del caso.

## Índice

- [Las siglas](#las-siglas)
- [Qué se compara](#qué-se-compara)
- [Tabla 1 · E1 con B y con C](#tabla-1--e1-con-b-y-con-c)
- [Los tiempos de C, paso por paso](#los-tiempos-de-c-paso-por-paso)
- [Lo que quedó fijo y lo que no](#lo-que-quedó-fijo-y-lo-que-no)
- [Tabla 2 · C a mano frente a C con Spec Kit](#tabla-2--c-a-mano-frente-a-c-con-spec-kit)
- [Lo que esta comparación no puede decir](#lo-que-esta-comparación-no-puede-decir)
- [Cómo se usa](#cómo-se-usa)
- [Fuentes](#fuentes)

## Las siglas

- **E1 y E2** son escenarios del caso (marco de referencia, sección 2) <!-- etapa 6: enlace a 01-Marco-De-Referencia/Marco-De-Referencia.md, sección 2 -->. E1: el alta de un tramo con su superficie y su consulta. E2: el alta de un bacheo sobre un tramo.
- **HC-1 a HC-9** son las historias del caso, con sus criterios «dado, cuando, entonces» (caso de estudio, sección 3) <!-- etapa 6: enlace a 01-Marco-De-Referencia/Caso-De-Estudio.md, sección 3 -->.
- **Líneas B y C** (marco, sección 7): B es el desarrollo tradicional con Scrum de la guía 3; C, el desarrollo guiado por especificaciones con Spec Kit de la guía 5. Las dos construyen la misma arquitectura de la guía 1.
- **Spec Kit** es la herramienta de GitHub que usa la guía 5, fijada en la versión 1.4.9. Sus pasos se nombran SK-0 a SK-9: SK-2 es `/speckit-specify`, SK-3 `/speckit-clarify`, SK-8 `/speckit-implement` y SK-9 `/speckit-converge` <!-- etapa 6: enlace a T-N8.1.3 -->.
- **Converge** compara el código con la spec, el plan y las tareas, y agrega tareas si encuentra diferencias. «Converged» quiere decir que no agregó ninguna.
- **Mutante:** una copia del código con un cambio chico hecho a propósito, para ver qué pruebas fallan con él (EJ-N8.9, sección 10).
- **∥** en las tablas: dos pasos que corrieron a la vez; «85 ∥ 337» son sus duraciones.

## Qué se compara

**La porción: HC-2 y HC-3**, el alta de un tramo y su consulta, las dos historias de E1 que tienen las dos líneas. En B, E1 son cuatro historias (HC-1 a HC-4); la spec 001 de C deja fuera la modificación del tramo (HC-4) y el alta de rutas, y no trae la consulta de zonas de HC-1 (`grep -i zona` en su `spec.md` no da nada). Esas historias de B van «sin par».

**Qué código es cada lado:**
- **B:** ID-1 en la etiqueta `id1-i2` (`09991a8`), cuyo código de E1 es el de EJ-N4.20 de la guía 1. Los artefactos del método son EJ-N7.6 a EJ-N7.9 (guía 3), EJ-N5.9 (guía 2) y EJ-N6.3 (complemento de Entorno), como los reúne [`B-Tradicional/README.md`](B-Tradicional/README.md).
- **C:** `C-Con-SDD/` en la etiqueta `id2c-i2` (`af27cb3`), que es el estado en que la cadena de la guía 5 dejó E1 (EJ-N8.5 a EJ-N8.9): la spec `specs/001-alta-tramo/` llevada hasta «Converged». E1 no se volvió a correr para esta comparación.

## Tabla 1 · E1 con B y con C

| Qué | B · tradicional | C · SDD con Spec Kit 1.4.9 |
| --- | --- | --- |
| **Punto de partida** | Las historias del caso con sus criterios: HC-2 con seis y HC-3 con tres ([EJ-N7.7](../../Ejemplos/03-Tradicional/EJ-N7.7-Historias-Tramo-Bacheo/)) | Una frase de la funcionalidad, escrita antes de la sesión ([EJ-N8.6](../../Ejemplos/05-SDD/EJ-N8.6-Spec-E1/)) |
| **Artefactos del método** | El descenso del problema al compromiso (EJ-N7.6); las historias (EJ-N7.7); el ítem en la lista (EJ-N7.8); las tareas por capa, sólo de HC-2: cinco por capa y tres de cierre (EJ-N7.9); la matriz criterio → caso y el informe de aceptación (EJ-N5.9); la integración por rama corta (EJ-N6.3) | La constitución, nueve principios (EJ-N8.5); `spec.md`, que nace en EJ-N8.6 y queda con tres historias y 28 criterios; dos vueltas de clarify, integradas en la spec (EJ-N8.7 y EJ-N8.8, sección 1); `plan.md`, `research.md`, `data-model.md`, el contrato y `quickstart.md`; el checklist; `tasks.md`; dos informes de analyze (EJ-N8.8); la matriz criterio → prueba con mutantes (EJ-N8.9) |
| **Tareas** | Ocho, escritas a mano, para HC-2. HC-3 no tiene tareas escritas | 91 en `tasks.md`, del agente: 80 de tasks, T081 de converge y las del cambio de E2. 88 marcadas; T066, T080 y T091 sin marcar: piden levantar contenedores |
| **Lo que falta del método** | El pull request revisado: la `SALIDA.md` de EJ-N6.3 dice que «se captura con la publicación del repo de guías» | La revisión firmada que enseña la guía 5 <!-- etapa 6: enlace a T-N8.4.3 -->: `grep -i firmad` en `C-Con-SDD/` y en EJ-N8.9 sólo trae «token firmado» y textos de plantillas. En lo buscado no aparece como archivo |
| **Pruebas en verde** | 138 en la solución, 53 contra PostGIS y 34 de 34 en `pruebas/probar.sh` con el sistema levantado (`SALIDA-I2.md` de ID-1, en la etiqueta) | 118 de 118 contra PostGIS (EJ-N8.9, sección 9). En `id2c-i2` no se volvieron a correr: `SALIDA-I2.md` de C lo dice |
| **Criterios con prueba** | La matriz de EJ-N5.9, por caso escrito a mano | 28 de 28 por nombre de método (`CA_x_y_…`); con un mutante por criterio, 21 se vieron en rojo y 7 no tienen mutante (EJ-N8.9, sección 10) |
| **Tiempo declarado** | **No se midió para comparar.** Lo que quedó registrado: el código de E1 (EJ-N4.20) entró al repositorio el 9/12 a las 09:11, y las historias y las tareas (EJ-N7.7 y EJ-N7.9) a las 15:23 (`git log --diff-filter=A`); la integración en ID-1 corrió de 16:03 a 16:05 y de 16:16 a 16:22 (`SALIDA-I2.md`, «Fecha»), y la etiqueta es de las 16:33 | **3.651 s de reloj** (60 min 51 s) en doce sesiones del agente, de specify al segundo converge, contando el checklist y las tareas, que corrieron a la vez, una sola vez. Aparte: 114 s para iniciar Spec Kit y escribir la constitución, y 622 s para el cambio de E2. El detalle, [abajo](#los-tiempos-de-c-paso-por-paso) |
| **Quién y cómo** | Agentes de código, en tres trabajos separados: el código, los artefactos y la integración. Nadie hizo B de punta a punta como un practicante | Un agente de código, Claude Code 2.1.310 con el modelo `claude-opus-5-5`, sin interfaz interactiva: una sesión por comando, con la frase y las respuestas de clarify escritas antes |
| **Vueltas de converge** | No aplica: B no tiene ese paso | 2 en E1 (la primera agregó T081; la segunda dio «Converged») y 1 más tras el cambio de E2 |
| **Defectos que aparecieron** | Al integrar: dos expectativas mal escritas en la prueba de sistema, no en el código (32 de 34 en la primera corrida; 34 de 34 con la prueba corregida). Al pasar el contrato de EJ-N3.6 por HTTP (PdC-6, paso 7): 6 MAL, cinco porque I2 todavía no pide credencial (llega en I4) y uno porque acepta `"50"` como número. Los defectos de la construcción de EJ-N4.20 no se registraron para comparar | SK-2 inventó cuatro reglas que el caso no tiene (código de hasta 20 caracteres, ruta como texto libre, cinco superficies, tramos sin superponerse), y su checklist aprobó 16 de 16 (EJ-N8.6, sección 3); las corrigió clarify, que dejó tres puntos abiertos y pidió otra vuelta. Analyze no se cerró: 23 hallazgos y después 24, con uno crítico. Un `error CS0234` en el primer `build`, corregido en una vuelta. Converge vio que el panel sacaba la ruta del código con un recorte fijo (T081, crítico por la constitución), y ninguna prueba lo había visto. El mutante M12 (no mirar si el código ya existe) no lo vio ninguna prueba de su criterio. Ninguna prueba se vio en rojo antes de su código, salvo la falla provocada |
| **Lo que no se puede contar con la misma vara** | — | Con las pruebas de caja negra de PdC-6, C da 3 bien y 19 MAL, pero todas las MAL son un 404: C publica el tramo en otras rutas (`/tramos`, no `/api/tramos`). Esas cuentas miden la forma del contrato, no el comportamiento de C, y no son defectos de C |
| **Orden** | Sólo el código de E1 (EJ-N4.20) fue primero: entró el 9/12 a las 09:11. Las historias y las tareas (15:23) y la integración en ID-1 (corridas de 16:03 a 16:22; la etiqueta, a las 16:33) se hicieron mientras corría la cadena de C | La cadena de C corrió el 9/12 desde las 15:37 (el `init` de EJ-N8.5) hasta las 19:55, la hora de su último registro: después del código de B y a la vez que sus historias, sus tareas y su integración. Su agente recibió sólo el repositorio de trabajo, el comando y la consigna; en los 46 archivos de sesiones copiados al clon no aparece ningún término de B (PdC-6, paso 4; su control positivo, una lectura de B plantada por ruta relativa, da positivo: `SALIDA.md` §4). Es una búsqueda por texto, y la copia cambió las rutas locales por un marcador, así que una lectura de B por su ruta quedaría tapada; en los registros crudos de las sesiones, que no se publican, tampoco aparece ninguno |

**Cómo leer la fila de defectos.** Las dos columnas no salen del mismo instrumento. En C, cada paso de Spec Kit deja un informe y la cadena se registró sesión por sesión; en B, lo que quedó son las corridas de la integración y la de PdC-6. Una columna con más filas no es una línea con más defectos: es una línea que dejó más a la vista.

## Los tiempos de C, paso por paso

Duración de cada sesión del agente, en segundos de reloj. Cada `SALIDA.md` trae la suya; las de EJ-N8.5 a EJ-N8.7 registran la que informa el agente, que difiere en uno o dos segundos (63, 87 y 141).

| Paso | Ejemplo | Reloj | Lo que dejó |
| --- | --- | --- | --- |
| SK-0 `init` y SK-1 constitución | EJ-N8.5 | 49 + 65 | `.specify/`, las nueve skills y la constitución |
| SK-2 specify | EJ-N8.6 | 88 | `spec.md`, con las cuatro reglas inventadas |
| SK-3 clarify, 1.ª y 2.ª vuelta | EJ-N8.7; EJ-N8.8 §1 | 142 + 116 | La spec corregida; cuatro puntos del contrato, al plan |
| SK-4 plan | EJ-N8.8 §2 | 395 | `plan.md` y sus anexos |
| SK-5 checklist ∥ SK-6 tasks | EJ-N8.8 §3 y §4 | 85 ∥ 337 | El checklist y 80 tareas, a la vez |
| SK-7 analyze, 1.ª vuelta | EJ-N8.8 §5 | 209 | 23 hallazgos |
| Aplicar las decisiones sobre el informe | EJ-N8.8 §6 | 365 | Las decisiones las escribió la persona; el agente las aplicó |
| SK-7 analyze, 2.ª vuelta | EJ-N8.8 §7 | 312 | 24 hallazgos |
| SK-8 implement | EJ-N8.9 §1 | 1.340 | El código y las pruebas, en 246 vueltas del agente |
| SK-9 converge, 1.ª vuelta | EJ-N8.9 §5 | 117 | T081 |
| SK-8 implement, 2.ª vuelta | EJ-N8.9 §6 | 147 | T081 hecha |
| SK-9 converge, 2.ª vuelta | EJ-N8.9 §7 | 83 | «Converged» |
| El cambio de E2: spec, plan y tareas; analyze; implement; converge | EJ-N8.9 §8 | 201 + 109 + 245 + 67 | La consulta por código; «Converged» |

De SK-2 al segundo converge suman 3.651 s si el checklist y las tareas cuentan una vez (corrieron a la vez), y 3.736 s si se suman las dos. **No entra:** el tiempo de quien escribió la frase, las respuestas y las decisiones; las esperas entre sesiones; las corridas de las pruebas aparte del agente.

## Lo que quedó fijo y lo que no

Una comparación de métodos cambia un solo eje, el proceso, y declara los demás. PdC-6 cotejó dos de ellos con un guion; los otros se leen en las salidas.

| Eje | B | C | ¿Quedó fijo? |
| --- | --- | --- | --- |
| Esqueleto | EJ-N1.11 | EJ-N1.11, copiado con Spec Kit encima | **Sí:** 10 proyectos y 10 referencias de cada lado (PdC-6, paso 1) |
| Contrato | El de EJ-N3.6 (sin documento publicado: `/openapi/v1.json` da 404) | El que escribió la spec 001 | **No:** las tres operaciones del tramo tienen otra ruta, y hay 34 diferencias más en nombres y campos (PdC-6, pasos 3 y 15). El cotejo se vio fallar una vez a propósito (paso 2) |
| Entorno | PostGIS `18-3.7`, SDK 10.0.403, ASP.NET 10.0.14 | Las mismas imágenes | Sí |
| Datos de partida | El conjunto de ejemplo de EJ-N4.20 | Dos rutas, cargadas como dice su `quickstart.md` | No: el esquema de C es otro |
| Proceso | Historia → tareas por capa → código → pruebas | Frase → spec → clarify → plan y tareas → implement → converge | Es el eje que cambia |

## Tabla 2 · C a mano frente a C con Spec Kit

En la guía 4 se escriben a mano una skill, un agente y el archivo de memoria del proyecto <!-- etapa 6: enlaces a T-N11.2.1, T-N11.3.1 y T-N11.3.2 -->. Spec Kit trae esas mismas ideas empaquetadas, una por paso del ciclo. La tabla dice dónde queda cada pieza en `C-Con-SDD/`. Es una correspondencia, no una aplicación: nadie construyó C a mano para compararla.

| Pieza (guía 4) | A mano, en la guía 4 | En C, con Spec Kit 1.4.9 |
| --- | --- | --- |
| Skill (T-N11.3.1) | Una carpeta con su `SKILL.md`, que escribe quien desarrolla: `redactar-historia-de-usuario/` de [EJ-N11.8](../../Ejemplos/04-Agentes/07-Skill-Del-Caso/), en `.claude/skills/<nombre>/` | Nueve skills en `.claude/skills/speckit-*/`, una por comando (specify, clarify, plan, checklist, tasks, analyze, implement, converge y constitution). Cada `SKILL.md` declara su origen (`metadata.source: "templates/commands/<comando>.md"`) y su versión (`"1.4.9"`). Las deja `specify init`: no se escriben |
| Formato de la salida | Una sección del cuerpo de la skill | Las plantillas de `.specify/templates/`: `spec-template.md`, `plan-template.md`, `tasks-template.md`, `checklist-template.md` y `constitution-template.md` |
| Memoria del proyecto (T-N11.3.2) | `CLAUDE.md` en la raíz del repositorio, escrito a mano | No hay `CLAUDE.md` en `C-Con-SDD/` (`find`). Las reglas de siempre están en la constitución, `.specify/memory/constitution.md`, que las skills leen al correr. No es el archivo de memoria del agente: se parece en lo que guarda, no en cómo se carga |
| Agente y subagente (T-N11.2.1) | Un agente definido en `.claude/agents/<nombre>.md` | No hay `.claude/agents/` en `C-Con-SDD/` (`find`). Cada comando corre en una sesión nueva del agente de código |
| Orquestación (T-N11.2.3) | Quien desarrolla decide qué agente actúa y en qué orden | El orden lo fija el ciclo. Spec Kit deja además `.specify/workflows/speckit/workflow.yml` («specify → plan → tasks → implement with review gates»), que en C no se usó: las sesiones se lanzaron una por comando |
| Comprobar la forma | `verificar_skill.py`, escrito para EJ-N11.8 | Los guiones de `.specify/scripts/bash/`; `check-prerequisites.sh` se presenta como el que comprueba los requisitos de cada paso |
| Un método ya empaquetado (T-N11.5.1) | BMad Method: se instala y se mira lo que deja (EJ-N11.13) | Lo mismo con Spec Kit: `specify init` deja `.specify/` y `.claude/skills/`, y la versión queda en `.specify/integration.json` |

## Lo que esta comparación no puede decir

- **Cuál es más rápido.** C tiene la duración de cada sesión del agente; B no tiene una medida equivalente, y sus piezas las hicieron agentes distintos en momentos distintos. Además, son agentes y no practicantes.
- **Cuánto pesa el orden.** En una comparación con una sola persona, quien hace B primero llega a C conociendo el dominio, y C parece más rápida por eso. Aislarlo pide otra pareja de corridas en el orden inverso: queda como pregunta para la prueba piloto.
- **Cuántos defectos de comportamiento tiene cada línea.** Las mismas pruebas no llegan al comportamiento de C, porque el contrato no quedó fijo. Lo que lo permitiría es pasar las mismas comprobaciones con un mapa declarado de rutas y campos; eso no se corrió.
- **Que B se haya hecho «de la historia al código».** El código de E1 existía antes que sus historias y sus tareas. Las tareas de B se pueden ubicar en el código ([`B-Tradicional/`](B-Tradicional/README.md), «De la tarea al código»), pero no lo produjeron.

## Cómo se usa

1. Leé la línea B en [`B-Tradicional/`](B-Tradicional/README.md) y la línea C en [`C-Con-SDD/`](C-Con-SDD/README.md).
2. Para HC-2, poné lado a lado los seis criterios de EJ-N7.7 y los criterios de la historia 1 y la historia 2 de `C-Con-SDD/specs/001-alta-tramo/spec.md`. Anotá qué regla aparece en uno y no en el otro.
3. Recorré la fila «Defectos» de la tabla 1 y, para cada defecto de C, buscá qué paso del ciclo lo vio.
4. Corré PdC-6 o leé su `SALIDA.md`, sección 2, y explicá con tus palabras por qué las 19 MAL de C no cuentan como defectos.

**Para pensar.**
- ¿Qué paso de B cumple el papel que en C cumple clarify, y en qué se parecen sólo por analogía? *Pista:* la fila «Dudas» de la tabla B ↔ C de la guía 5, en `03-Metodos-Y-Marcos/Tradicional-Frente-A-SDD.md`.
- ¿Por qué la matriz de C mira además si cada prueba se vio en rojo, y no sólo que exista? *Pista:* EJ-N8.9, sección 10.
- Si quisieras que el contrato quedara fijo, ¿en qué paso de C lo pondrías? *Pista:* los archivos que deja cada paso, de specify a plan (EJ-N8.6 a EJ-N8.8), y qué decía la frase de EJ-N8.6 sobre las rutas.

## Fuentes

Todas las piezas son de este repositorio: `B-Tradicional/` y `C-Con-SDD/`; EJ-N7.6 a EJ-N7.9, EJ-N5.9, EJ-N6.3, EJ-N4.20 y EJ-N1.11; EJ-N8.5 a EJ-N8.9; EJ-N11.8 y EJ-N11.13; ID-1 en las etiquetas `id1-i1` e `id1-i2`; C en `id2c-i1` e `id2c-i2`; PdC-6. Las cifras de tiempo y de defectos de C son las de los registros de construcción de la cadena de la guía 5, que coinciden con las de cada `SALIDA.md`; las de B, las de los registros de la integración de ID-1 en I1 e I2, que no se publican, y las de `SALIDA-I2.md` de ID-1. El marco de referencia y el caso de estudio son los de las guías (versión 0.2.0 del caso). Spec Kit 1.4.9, de GitHub: https://github.com/github/spec-kit, etiqueta `v1.4.9`, como lo instala EJ-N8.5.
