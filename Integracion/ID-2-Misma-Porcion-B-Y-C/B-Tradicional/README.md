# ID-2 · Línea B: el alta del tramo por el método tradicional

**Qué es.** La mitad tradicional de ID-2, «la misma porción con B y con C». La porción es el escenario E1 del caso: el alta de un tramo con su superficie y su consulta. Esta carpeta reúne sobre E1 los artefactos de la guía 3: la historia con sus criterios, las tareas por capa, el código y las pruebas. El código es anterior a las historias y a las tareas (ver [la comparación](../Comparacion.md)), y el pull request revisado todavía falta ([más abajo](#lo-que-la-línea-b-todavía-no-muestra-en-e1)). La línea C hace la misma porción con desarrollo guiado por especificaciones (guía 5), en [`../C-Con-SDD/`](../C-Con-SDD/), y [`../Comparacion.md`](../Comparacion.md) pone las dos lado a lado.

**Estado:** compuesta el 2026-12-09, sin código propio y sin `SALIDA.md` propia: cada pieza que esta carpeta enlaza trae la suya.

**Por qué aquí no hay código.** El código de la línea B es el de ID-1, la integración del caso, y queda guardado en sus etiquetas de git. Esta carpeta lo enlaza y no lo copia: hay un solo código de la línea B, y lo que se corrija en ID-1 no queda desparejo en una copia.

Los datos de todas las piezas (zonas, rutas, códigos, progresivas) son ILUSTRATIVO: inventados, el conjunto de ejemplo del caso.

## Índice

- [Las siglas](#las-siglas)
- [Qué historias entran](#qué-historias-entran)
- [Los artefactos del método](#los-artefactos-del-método)
- [El código, por etiqueta](#el-código-por-etiqueta)
- [De la tarea al código](#de-la-tarea-al-código)
- [Lo que la línea B todavía no muestra en E1](#lo-que-la-línea-b-todavía-no-muestra-en-e1)
- [Cómo se usa](#cómo-se-usa)
- [Precondiciones](#precondiciones)
- [Fuentes](#fuentes)

## Las siglas

- **E1 y E2** son escenarios del caso (marco de referencia, sección 2) <!-- etapa 6: enlace a 01-Marco-De-Referencia/Marco-De-Referencia.md, sección 2 -->. E1: «Alta de un tramo con superficie y consulta de sólo lectura». E2: «Alta de un activo (bacheo) con valores de catálogo», que usa el tramo que dejó E1.
- **HC-1 a HC-9** son las historias del caso, con sus criterios «dado, cuando, entonces» (caso de estudio, sección 3) <!-- etapa 6: enlace a 01-Marco-De-Referencia/Caso-De-Estudio.md, sección 3 -->. Un criterio se nombra por su historia y su orden: HC-2.1 es el primero de HC-2.
- **ÉP-1** es una épica del caso, «Red vial e inventario». Una épica es un objetivo del producto que no cabe en un período y se parte en historias: ÉP-1 agrupa HC-1 a HC-6 ([EJ-N7.6](../../../Ejemplos/03-Tradicional/EJ-N7.6-Descenso-Vial/)).
- **Líneas A, B y C** (marco, sección 7): A es la arquitectura Clean de la guía 1; B, el desarrollo tradicional con Scrum de la guía 3; C, el desarrollo guiado por especificaciones de la guía 5. B y C construyen la misma arquitectura: difieren en el camino de la historia al código.
- **ID-1** es la integración del caso: una sola aplicación que crece por incrementos (I1, I2…), con una etiqueta de git por incremento. Está en [`../../ID-1-Compromiso-Desde-Cero/`](../../ID-1-Compromiso-Desde-Cero/).

## Qué historias entran

E1 son cuatro historias de la épica ÉP-1, «Red vial e inventario»: HC-1 (consultar zonas y rutas), HC-2 (dar de alta un tramo con su superficie), HC-3 (consultar un tramo y los tramos de una ruta) y HC-4 (modificar un tramo). En ID-1 las cierra el incremento I2, en la etiqueta `id1-i2`, con la salvedad de HC-1 que se explica [más abajo](#lo-que-la-línea-b-todavía-no-muestra-en-e1).

La comparación con C toma **HC-2 y HC-3**, las que tienen las dos líneas. HC-1 y HC-4 están en B y quedan sin par.

## Los artefactos del método

Cada artefacto está en su ejemplo, con su `SALIDA.md`. Se enlaza la carpeta; la columna «Lo que tiene de E1» dice dónde mirar.

| Paso del método | Artefacto | Pieza | Lo que tiene de E1 | La enseña |
| --- | --- | --- | --- | --- |
| Del problema al compromiso | El descenso en quince pasos, sobre E1 → E2 | [EJ-N7.6](../../../Ejemplos/03-Tradicional/EJ-N7.6-Descenso-Vial/) | Pasos 5 y 6: la tabla que pone HC-1 a HC-4 en ÉP-1 y en E1. Paso 7: remite a EJ-N7.9. Paso 13: remite a EJ-N5.9 | T-N7.2.1 a T-N7.2.3, T-N7.3.1, T-N7.5.3 |
| La historia con sus criterios | Las nueve historias del caso, cada una con la ficha de la plantilla de historia de usuario | [EJ-N7.7](../../../Ejemplos/03-Tradicional/EJ-N7.7-Historias-Tramo-Bacheo/) | Las secciones de HC-2 (seis criterios) y de HC-3 (tres criterios) | T-N7.3.3, T-N7.3.4 |
| El lugar en la lista | El Product Backlog: compromiso, Bloques y horizonte | [EJ-N7.8](../../../Ejemplos/03-Tradicional/EJ-N7.8-Backlog-Priorizado/) | Ítems 2 y 3 del compromiso: HC-2 y HC-3, en el primer incremento | T-N7.5.1 |
| Las tareas por capa | HC-2 bajada a cinco tareas por capa y tres de cierre | [EJ-N7.9](../../../Ejemplos/03-Tradicional/EJ-N7.9-Tareas-Por-Capa/) | Sólo HC-2: su sección 3 | T-N7.4.1 a T-N7.4.3 |
| Los casos de prueba | La matriz criterio → caso, la definición de terminado y el informe de aceptación | [EJ-N5.9](../../../Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/) (guía 2) | Los criterios de HC-2. La otra historia de la matriz, HC-5, es de E2 | T-N5.6.1, T-N5.6.3, T-N5.6.4 |
| La integración | Una rama corta y su integración con un commit de merge | [EJ-N6.3](../../../Ejemplos/Complementos/Entorno/EJ-N6.3/) (complemento de Entorno) | Ninguna historia del tramo: muestra la forma de integrar un cambio, que es la misma | T-N6.1.2 |

## El código, por etiqueta

El código se lee en el estado que guarda cada etiqueta, no en la rama: la carpeta de ID-1 sigue creciendo después de I2.

| Etiqueta | Commit | Qué trae | De qué ejemplo sale el código | Su salida, dentro de la etiqueta |
| --- | --- | --- | --- | --- |
| `id1-i1` | `fd95a76` | El esqueleto de punta a punta: la API y el panel en contenedores, sin datos del caso | EJ-N1.11, por su ruta | `SALIDA.md` |
| `id1-i2` | `09991a8` | E1: el tramo con su superficie, de la entidad al panel, con la API probada antes que la pantalla | EJ-N4.20, por su ruta (la solución lista sus siete proyectos y sus cinco de pruebas, y no copia ninguno) | `SALIDA-I2.md`; la `SALIDA.md` de esa etiqueta es la de I1 |
| `id1-i3` | `f8b1f82` | E2: el bacheo sobre el tramo, de punta a punta (dominio, API, panel y pruebas) | Ver «I3 · La porción B: el bacheo sobre el tramo» en el `README.md` de ID-1 | `SALIDA-I3.md` |
| `id1-i4` | `987e043` | Los niveles de la matriz se aplican en el servidor, y el autor del cambio sale de la identidad | Ver «I4 · La porción C: los niveles en el servidor y el autor sin suplantación» | `SALIDA-I4.md` |
| `id1-i5` | `00047e9` | El cierre del compromiso: el sistema se levanta desde cero, y toda operación exige sesión | Ver «I5 · El cierre del compromiso: desde cero» | `SALIDA-I5.md` |

La comparación con C usa sólo E1, es decir, `id1-i1` e `id1-i2`. Las tres etiquetas siguientes sirven para seguir B más allá: E2 en B es `id1-i3`, y en C es `id2c-i3`.

Qué demuestra cada incremento, qué ejemplos de las guías junta y cómo se comprueba, está en el [`README.md` de ID-1](../../ID-1-Compromiso-Desde-Cero/README.md), secciones «I1 · El esqueleto de punta a punta» e «I2 · La porción A: el tramo con su superficie».

Para mirar una etiqueta sin cambiar de rama, desde la raíz del clon:

```bash
git ls-tree --name-only id1-i2 Integracion/ID-1-Compromiso-Desde-Cero/     # qué archivos tiene ID-1 en I2
git show id1-i2:Integracion/ID-1-Compromiso-Desde-Cero/SALIDA-I2.md         # la salida de I2
```

Para trabajar con el repositorio entero como quedó en I2, con los cambios propios guardados antes:

```bash
git switch --detach id1-i2
# … leer el código o correr las órdenes de la sección 5 de SALIDA-I2.md …
git switch -                   # de vuelta a la rama
```

Las órdenes que levantan el sistema y corren sus pruebas están en la sección 5 de `SALIDA-I2.md`, «Cómo se reproduce». Piden Docker y una copia de `.env.example` con las claves, fuera del clon.

## De la tarea al código

La tabla toma las tareas de HC-2 de EJ-N7.9 y dice dónde quedó cada una en `id1-i2`. Las rutas son de `Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/`, leídas en la etiqueta. Los números son de `SALIDA-I2.md`, sección 2.

| Tarea (EJ-N7.9) | Capa | Proyecto | Sus pruebas | Qué dice la salida |
| --- | --- | --- | --- | --- |
| HC-2-t1 | Dominio | `src/EJ-N4.20.Tramos.Domain` | `tests/EJ-N4.20.Tramos.Domain.Tests` | Paso 1: 50 pruebas en verde, sin base |
| HC-2-t2 | Aplicación | `src/EJ-N4.20.Tramos.Application` | `tests/EJ-N4.20.Tramos.Application.Tests` | Paso 1: 15 en verde, sin base |
| HC-2-t3 | Infraestructura | `src/EJ-N4.20.Tramos.Infrastructure` | `tests/EJ-N4.20.Tramos.Infrastructure.Tests`; las de `ConBase/` piden la base | Paso 1: 17 sin base. Paso 8: 22 contra PostgreSQL con PostGIS |
| HC-2-t4 | API | `src/EJ-N4.20.Tramos.WebAPI` y `src/EJ-N4.20.Tramos.Contracts` | `tests/EJ-N4.20.Tramos.WebAPI.Tests` | Paso 7: el alta de `RN99990040` da 201, y cada rechazo da 422 o 400 sin guardar nada (23 tramos antes, 24 después). Paso 8: 31 en verde contra la base |
| HC-2-t5 | Panel | `src/EJ-N4.20.Tramos.Panel` y `src/EJ-N4.20.Componentes` | `tests/EJ-N4.20.Tramos.Panel.Tests` | Paso 1: 54 en verde, contra una API falsa. Paso 7: la pantalla lee de la API |
| HC-2-t6 | Cierre | La matriz de EJ-N5.9, no la etiqueta | Los casos de EJ-N5.9 | La salida de EJ-N5.9 |
| HC-2-t7 | Cierre | `compose.yaml` de ID-1 | `pruebas/probar.sh` de ID-1 | Paso 5: levanta desde cero. Paso 12: al terminar, 0 contenedores y 0 volúmenes |
| HC-2-t8 | Cierre | El `README.md` de ID-1, sección I2 | — | — |

HC-3 no tiene tareas escritas: EJ-N7.9 baja sólo HC-2, y su «Cómo se usa» deja la otra historia como ejercicio. Lo que la salida muestra de HC-3 está en el paso 7: `RN99990020` por su id da 200 con sus cinco campos; un id que no existe, 404; los tramos de `RN9999` son tres, ninguno de `RN9998`.

## Lo que la línea B todavía no muestra en E1

- **HC-1 por la API.** En I2 la API no publica la consulta de zonas y rutas: `GET /api/rutas` responde 404. Los datos están en la base, y el panel muestra zonas como «datos de ejemplo» propios (`SALIDA-I2.md`, sección 3).
- **El contrato publicado.** La API de I2 no publica un documento OpenAPI. El contrato de la API lo enseña EJ-N3.6 (`README.md` de ID-1, sección I2).
- **La fecha y el autor** de cada escritura, punto 5 de la definición de terminado: los pide HC-8, que no es de E1. Por eso HC-2 puede quedar aceptada y todavía no terminada (EJ-N7.9, sección 3; EJ-N5.9).
- **El pull request revisado.** EJ-N6.3 muestra en git la rama corta y su merge. El paso del PR revisado, dice su `SALIDA.md`, «se captura con la publicación del repo de guías».

## Cómo se usa

1. Leé HC-2 en EJ-N7.7 y escribí vos sus tareas, una por capa, antes de abrir EJ-N7.9.
2. Compará tu lista con la sección 3 de EJ-N7.9.
3. Para cada tarea, abrí su proyecto en `id1-i2` (la tabla de arriba) y buscá el criterio que sirve.
4. Buscá en `SALIDA-I2.md`, sección 2, la fila que muestra ese criterio.
5. Repetí con HC-3: escribí sus tareas y ubicalas en el código de la etiqueta.
6. Recién después abrí la línea C, [`../C-Con-SDD/`](../C-Con-SDD/), y la comparación, [`../Comparacion.md`](../Comparacion.md).

**Para pensar.**
- ¿Por qué la pantalla del alta (HC-2-t5) empieza recién cuando la API (HC-2-t4) está hecha? *Pista:* el punto 3 de la definición de terminado, citado en EJ-N7.9, sección 3.
- ¿Qué criterio de HC-2 verifica el paso «23 tramos antes, 24 después»? *Pista:* leé los criterios de HC-2 en EJ-N7.7 y buscá el que habla de lo que queda guardado.

## Precondiciones

- La guía 3 hasta U-N7.4 (la historia, sus criterios y las tareas por capa) y, para el código, la guía 1 hasta U-N4.3 (el ABM de tramos).
- Para mirar las etiquetas: `git` y un clon del repositorio con sus etiquetas.
- Para correr el sistema: Docker con Compose. Las imágenes y las versiones son las de `SALIDA-I2.md`.

## Fuentes

Las piezas que esta carpeta reúne son de este repositorio: EJ-N7.6 a EJ-N7.9, EJ-N5.9, EJ-N6.3 e ID-1 en las etiquetas `id1-i1` e `id1-i2` (y, para seguir más allá de E1, `id1-i3` a `id1-i5`). El marco de referencia y el caso de estudio son los de las guías (versión 0.2.0 del caso). Cada pieza lista sus propias fuentes.
