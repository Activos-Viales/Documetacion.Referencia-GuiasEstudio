---
doc_id: marco-de-referencia
doc_type: reference-frame
title: Marco de referencia de las guías de estudio del proyecto de activos viales
version: 0.7.1
status: borrador
origin: ai-assisted
confidence: alta en lo citado de ART; media en lo rotulado PROPUESTA DEL REDACTOR
owner: <responsable del repo de guías>
last_review: 2026-12-22
audience: [desarrollador que recién empieza]
prerequisites: []
sdk_validado: "no aplica: el marco no tiene ejemplos con código"
traces: [E1, E2, E3, E4, E5, E6, E7, C1, C2, C3, C4, C5, CTX-EXISTENTE, I0, I1, I2, I3, I4, I5, I6, I7]
related: [Guias/, Integracion/, 02-Mapa-Conceptual/]
---

# Marco de referencia de las guías de estudio del proyecto de activos viales

Destino: `01-Marco-De-Referencia/` del repo de guías. Borrador; lo ajustan el trazado, el piloto y, en la versión 0.3, los nueve trazados. Marcas en [Fuentes y marcas](#mr-fuentes).

<a id="mr-resumen"></a>
## Resumen ejecutivo

Este documento se lee antes que cualquier guía. Fija, una sola vez, el vocabulario que todas usan después: el caso de estudio, los escenarios E1 a E7, los contextos C1 a C5, los actores, los incrementos I0 a I7, las integraciones, las líneas A, B y C y las rutas de lectura. Lo pide el Profile de guías de estudio: los escenarios, contextos y actores «se definen una sola vez, en documentos propios, y el resto de la guía los referencia», y un tema que no se cruza con ningún escenario ni contexto «sobra o está mal delimitado».

Quien lo lee es un desarrollador que recién empieza y todavía no sabe qué preguntas hacerse para decidir qué construir. El marco no enseña tecnología: ubica. Cuando una guía dice «en E1, con C4», este documento dice qué es eso, quién interviene y en qué momento del caso aparece.

**Qué se aprende:** qué problema resuelve el caso de estudio, en qué situaciones (escenarios) se aplica lo que enseñan las guías, qué variantes cambian las respuestas (contextos) y por dónde conviene entrar a las guías.
**Qué se necesita:** nada previo.

<a id="mr-indice"></a>
## Índice

1. [El caso de estudio](#mr-caso)
2. [Escenarios E1 a E7](#mr-escenarios)
3. [Contextos C1 a C5](#mr-contextos)
4. [Actores](#mr-actores)
5. [Incrementos I0 a I7](#mr-incrementos)
6. [Integraciones y pruebas de concepto](#mr-integraciones)
7. [Las tres líneas: A, B y C](#mr-lineas)
8. [Cómo se leen las guías](#mr-lectura)
9. [Glosario del caso](#mr-glosario)
10. [Fuentes y marcas](#mr-fuentes)

---

<a id="mr-caso"></a>
## 1. El caso de estudio

Un organismo vial «tiene que conocer el estado de sus caminos y puentes para planificar su mantenimiento». Su oficina de planeamiento organiza relevamientos: manda cuadrillas a recorrer los tramos y anotar los problemas que encuentran, y con eso decide qué reparar y dónde. El problema, en palabras de la idea, es que «lo relevado tiene que llegar a planeamiento completo, ubicado en el mapa y con su evidencia, para que se pueda valorar y convertir en tareas de reparación».

En las guías, este problema se llama siempre **«el caso de estudio»**. Es el vehículo de la cadena de razonamiento del novato: cada guía toma un paso del caso para mostrar un concepto. Los datos del caso son inventados y llevan la marca ILUSTRATIVO; ningún ejemplo usa datos reales del organismo ni del sistema de referencia.

**Qué alcance tiene.** El caso toma de la idea sólo lo que coincide con el Plan de Trabajo de la práctica profesional supervisada (PPS), la de los primeros lectores de estas guías: un compromiso partido en «tres incrementos (1.º sin datos espaciales = compromiso; 2.º y 3.º = Bloques 1 y 2)». Esos tres no son I0 a I7: el compromiso abarca I0 a I5, y los Bloques 1 y 2 son I6 e I7 ([sección 5](#mr-incrementos)). La idea es fuente de temas, no de alcance. Quedan afuera del compromiso, o en la extensión opcional `X`, la captura sin conexión, el depósito de evidencias, la revisión de lo relevado, la IA y los datos reales.

**El hilo conducido.** La única columna que se sigue de punta a punta es **E1 → E2**: el alta del tramo entrega la fila que usa el alta del bacheo, y los demás escenarios son variaciones.

**Los datos del caso.** Las historias, el conjunto de datos de ejemplo, el diccionario de datos v1, el catálogo v1 y la matriz nivel × operación están dados en [`Caso-De-Estudio.md`](Caso-De-Estudio.md), en esta misma carpeta. Las guías que los usan antes de que otra los enseñe los toman de ahí ([sección 8](#mr-lectura), «Dos dependencias invertidas»).

**La IA en el caso.** No forma parte del compromiso, pero sí de las guías: es el hilo de las guías 4 y 6, un asistente de inspección sobre la aplicación de la guía 1, fuera de I0 a I7 y con datos inventados. El modelo se elige por configuración: el servidor Ollama local, Gemini en su nivel gratuito o Claude por su API; ninguno es una suscripción de consumo, y todo ejemplo corre también sin modelo, con un cliente guionado, salvo EJ-N11.10 a 12.

**El sistema de referencia.** El relevamiento del sistema de referencia documenta por ingeniería inversa un sistema web del dominio; las guías lo usan como contraste, no como requisito, y lo nombran así, «el sistema de referencia».

<a id="mr-escenarios"></a>
## 2. Escenarios E1 a E7

Un escenario es una situación típica en la que se aplica lo que enseña una guía. Cada sección de cada guía declara en su línea de cabecera a qué escenarios sirve («Escenarios: E1, E2»), y su parte 3, «Aplicación por escenario», explica qué aporta en cada uno.

La columna «Pregunta» dice qué tiene que poder responder quien trabaja en ese escenario. **El temario no trae una pregunta por escenario:** las de esta tabla son redacción de este marco a partir del texto citado en la columna «Ancla», con las tres condiciones de una pregunta identificadora como meta (nombra una necesidad, discrimina, encadena). Son PROPUESTA DEL REDACTOR: que cumplan esas condiciones lo comprueba el trazado.

| Id | Escenario | Pregunta | Papel en el caso | Ancla de la pregunta (nota de trazado) |
| --- | --- | --- | --- | --- |
| E1 | Alta de un tramo con superficie y consulta de sólo lectura | ¿Cómo queda registrado un tramo con su tipo de superficie, y cómo lo ve quien sólo puede consultar, sin poder cambiarlo ni por el panel ni por la API? | Columna conducida; porción que se compara entre B y C | «alta, modificación y consulta de un tramo con superficie»; «ve todo y no modifica» |
| E2 | Alta de un activo (bacheo) con valores de catálogo | ¿Cómo se registra un bacheo sobre un tramo que ya existe, con valores del catálogo, y qué pasa cuando un dato no respeta el diccionario? | Usa la fila que dejó E1 | «rechazo de datos inválidos según el diccionario» |
| E3 | Edición de geometría desde QGIS con cuenta propia | ¿Cómo corrige un técnico la geometría de un tramo desde QGIS, con su propia cuenta, de modo que quede registrado quién la cambió y cuándo? | Variación de los Bloques 1 y 2 | «Técnico con cuenta propia», «fecha y autor correctos» |
| E4 | Demostración en otra computadora, contenedores desde cero | ¿Cómo se demuestra que el sistema levanta en una computadora que nunca lo tuvo, sólo con contenedores y sin pasos a mano? | Cierre del compromiso | «Desde otra computadora, sistema levantado con contenedores desde cero» |
| E5 | Relevamiento sin señal: un toque crea el hallazgo | ¿Cómo registra una persona de la cuadrilla, en el camino, un hallazgo ya clasificado, con un solo toque y sin señal? | Extensión opcional (`X`) | «Un toque crea el hallazgo ya clasificado» |
| E6 | Revisión en oficina: agrupamiento y tareas correctivas | ¿Cómo convierte planeamiento lo relevado en tareas correctivas cuando varias observaciones cercanas describen el mismo problema? | Extensión opcional (`X`) | «se ven agrupadas», «salen las tareas correctivas» |
| E7 | Del problema a las tareas del equipo | ¿Qué hay que construir, en qué orden y con qué criterio de terminado, partiendo del problema del organismo y antes de escribir código? | Abre el caso | Historias «dado, cuando, entonces», lista priorizada, terminado |

Los núcleos que usa cada escenario están en el temario; qué guía desarrolla cada núcleo, en la [sección 8](#mr-lectura). En la guía 4, E1 y E2 se recorren **sin la aplicación**, en un asistente de consola con datos inventados, y E7 la incluye. E4 lo usa también la guía 6, en U-N12.7.

**Lo que no es escenario.** Los escenarios ESC-02 a ESC-08 del sistema de referencia, que son los códigos con que su relevamiento numera sus escenarios (priorizar, contratar, ejecutar, entre otros) quedan como contexto de dominio, porque el Plan acota el proyecto a la red vial y el inventario. Un escenario conversacional propio (E8) no se adoptó: es la pregunta abierta PP-4 del piloto.

<a id="mr-contextos"></a>
## 3. Contextos C1 a C5

Un contexto es una variante dentro de un mismo escenario que cambia la respuesta: el alta de tramo (E1) no se resuelve igual con un método que con otro.

| Id | Contexto | Qué cambia | En el caso |
| --- | --- | --- | --- |
| C1 | Método: tradicional (B) o SDD (C), sobre la misma arquitectura | El camino del problema al código; la arquitectura no cambia, y el resultado esperado es el mismo: si lo es, lo compara EJ-N8.10 ([sección 7](#mr-lineas)) | En IC, la porción E1 hecha con SDD |
| C2 | Cliente: web Blazor Server, que no funciona sin conexión, o captura MAUI sin conexión | Si la aplicación puede trabajar sin red | Sólo en `X` |
| C3 | Alcance: el compromiso, los Bloques 1 y 2, o el Bloque 3 | Cuánto del sistema se construye; en el corte T-22 del Plan, el compromiso son 60 h | La partición I2–I5 frente a I6–I7 |
| C4 | Superficie del tramo | Es el único contexto que cambia el cálculo (CTX-02 del sistema de referencia) | En E1 |
| C5 | Estado de carga del dato | Datos parciales o desiguales: que falte un dato no prueba que falte la función (CTX-05) | El «tramo incompleto» de I7 |
| CTX-EXISTENTE | Aplicación que ya existe | La capa de IA se agrega a una aplicación en marcha, la de la guía 1; lo usa la guía 6 en todas sus unidades, las nueve con U-N12.9, junto con C1 y C2 | Fuera de I0–I7 |

CTX-02 y CTX-05 son los códigos de esos contextos en el relevamiento del sistema de referencia. Blazor Server es el modelo de Blazor en que la interfaz corre en el servidor; MAUI (*Multi-platform App UI*) es el marco de .NET para aplicaciones de teléfono y escritorio; SDD (*Spec-Driven Development*) es el desarrollo guiado por especificaciones.

<a id="mr-actores"></a>
## 4. Actores

Los actores ubican al lector: qué le toca decidir a cada uno y qué no. En este proyecto conviven cuatro grupos, y conviene no mezclarlos.

| Grupo | Actores | Qué hacen en las guías |
| --- | --- | --- |
| Lector | El practicante, perfiles A, B y C | Estudia las guías y construye el caso |
| Evaluadores | Los tutores | Evalúan lo que el practicante produce |
| Usuarios de los ejemplos | Consulta (nivel 1), carga (nivel 2), analista, administrador y técnico QGIS | Son las cuentas de la aplicación que construyen los ejemplos |
| Actores de la idea | Planeamiento, revisión, cuadrilla, consulta y administración | Son las personas del organismo en el relato del caso |



**Cómo entran los actores de la idea en el caso**: planeamiento entra como usuario de carga; consulta, como nivel 1; administración, por el primer arranque que crea el administrador. La cuadrilla de inspección sólo aparece en la extensión `X` (E5). El responsable de revisión, la cuadrilla de mantenimiento y el relevador automático quedan afuera.

**Qué decide cada usuario de los ejemplos**. El compromiso construye los niveles 1 y 2.
- **Consulta (nivel 1):** «Solo lectura»: ve todo y no modifica.
- **Carga (nivel 2):** «Alta y modificación» de los datos.
- **Analista de priorización (nivel 3):** el Plan lo prevé «sin funciones propias»; el compromiso no lo construye.
- **Administrador (nivel 4):** se crea en el primer arranque; el Plan lo resuelve «por datos iniciales y procedimiento».
- **Técnico QGIS:** corrige la geometría desde QGIS con su propia cuenta, que deja fecha y autor (E3).

Qué decide cada actor de la idea, más allá de cómo entra en el caso, no lo dicen las fuentes: SIN VERIFICAR.

**El inspector de la guía 6.** Es el usuario de consulta (nivel 1) o de carga (nivel 2) que habla con el asistente conversacional. El nombre es ILUSTRATIVO.

**Los roles de Scrum en el caso** (los usa U-N7.6 sin tema propio): los Developers son los practicantes; el Product Owner tiene un análogo parcial en los tutores que aprueban la lista; el Scrum Master no tiene análogo.

**Lo que no es actor.** Los roles RD-01 a RD-08 del sistema de referencia, los códigos con que su relevamiento numera sus roles (contratista, inspector de puente, empresa de mantenimiento, entre otros) son roles del dominio y no perfiles de seguridad: no se convierten en cuentas de la aplicación.

**Atención con A, B y C.** Las letras tienen tres usos distintos en el proyecto. Los **perfiles A, B y C** son los practicantes del Plan: A, red, mapa y respaldo; B, inventario; C, acceso y trazabilidad. Las **porciones A, B y C** son las partes del compromiso que demuestran los incrementos I2, I3 e I4 ([sección 5](#mr-incrementos)). Las **líneas A, B y C** son la arquitectura y los dos métodos ([sección 7](#mr-lineas)). Cuando una guía usa una de estas letras, dice cuál.

<a id="mr-incrementos"></a>
## 5. Incrementos I0 a I7

El caso crece por etapas. Cada incremento demuestra algo que se puede ver funcionando y reúne las unidades de las guías que hacen falta para llegar ahí. Los incrementos son etapas del caso; sus hitos en horas pertenecen a la ruta de la PPS y no se dan aquí.

```mermaid
flowchart LR
  I0["I0 · E7<br/>del problema a la lista"] --> I1["I1<br/>esqueleto de punta a punta"]
  I1 --> I2["I2 · E1<br/>porción A: tramo"]
  I2 --> I3["I3 · E2<br/>porción B: bacheo"]
  I3 --> I4["I4<br/>porción C: niveles y autor"]
  I4 --> I5["I5 · E4<br/>cierre desde cero"]
  I5 --> I6["I6 · E3<br/>Bloque 1: mapa y QGIS"]
  I6 --> I7["I7<br/>Bloque 2: tramo incompleto"]
  I2 -.-> IC["IC · ruta C sobre E1"]
  I5 -.-> X["X · E5, E6 y opcionales"]
```

| Inc. | Qué demuestra | Unidades |
| --- | --- | --- |
| I0 | Del problema a la lista, sin código (E7) | U-N1.0 (C#) y U-N6.1, desde el inicio; U-N7.1 a U-N7.5, U-N7.7 y lo esencial de U-N7.6; U-N9.1, U-N9.2; U-N1.1 a U-N1.4 en lo conceptual y U-N1.7 en su parte de ADR (T-N1.7.1, T-N1.7.2); U-N2.1 |
| I1 | Esqueleto de punta a punta, sin geometría; prueba de dirección de dependencias en verde | U-N1.1, U-N1.3, U-N1.5 (entidad de ejemplo), U-N1.6; T-N1.7.3; U-N5.1, U-N5.2 (entidad de ejemplo); U-N6.2, U-N6.3; U-N4.1 (entidad de ejemplo); U-N3.1 (entidad de ejemplo) → U-N3.3; U-N3.5 en su parte esencial |
| I2 | Porción A: tramo con superficie (E1) | U-N1.4, U-N1.5 (tramo); U-N2.1 a U-N2.3; U-N3.1 (tramo), U-N3.2; U-N5.2 (tramo), U-N5.3 en su parte de alta (201 y 400); U-N4.1 (tramo) a U-N4.3 |
| I3 | Porción B: bacheo con catálogo (E2) | U-N2.1, U-N2.4; U-N4.3; U-N7.3 |
| I4 | Porción C: niveles 1 y 2, autor sin suplantación | U-N3.3 (401 frente a 403) → U-N3.4 → U-N3.6; U-N2.5; U-N4.5; U-N5.3 (matriz nivel × operación); U-N6.4 → U-N6.5 → U-N5.4 |
| I5 | Cierre desde cero (E4) | U-N6.5 (en otra computadora); U-N5.6; U-N4.7 → U-N5.7; U-N2.2 a U-N2.4 vía EJ-N2.I; fichas H-1 y H-2, A CONSTRUIR |
| IC | Ruta C sobre E1 (porción de ID-2C) | U-N11.1 a U-N11.3 (guía 4); después, U-N8.0 a U-N8.4 |
| I6 | Bloque 1: geometría, mapa, QGIS con autor (E3) | U-N2.2 (geometría), U-N2.5 (baja lógica), U-N2.6; U-N9.3, U-N9.4; U-N4.4, U-N4.6; U-N5.4; U-N6.5 (restauración); orden: U-N9.3 → U-N4.6 → U-N9.4 |
| I7 | Bloque 2: tramo incompleto, KMZ en QGIS | U-N9.2 (T-N9.2.4, T-N9.2.5); U-N5.4 |
| X | E5, E6, pruebas de punta a punta, biblioteca Razor, digest, CI condicionada | Opcionales; E5 y PdC-8 son de la guía 7 (U-N13.8) |

En I1 las unidades repetidas trabajan sobre una «entidad de ejemplo»; en I2, sobre el tramo. Siglas: ADR, registro de una decisión de arquitectura; 201, 400, 401 y 403, respuestas HTTP (creado, pedido inválido, sin identificar, sin permiso); KMZ, archivo comprimido de capas geográficas; CI, integración continua.

Un grupo puede entrar por I5 y recibir lo anterior hecho: lo guía la [RL-8](../02-Mapa-Conceptual/Rutas-De-Lectura.md#10-rl-8--recibo-un-sistema-hecho) y el traspaso de [U-N7.8](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-8).

<a id="mr-integraciones"></a>
## 6. Integraciones y pruebas de concepto

Los ejemplos son de tres clases: los puntuales, uno por concepto; las integraciones, que juntan varios en una aplicación; y las pruebas de concepto, que validan lo que ningún puntual prueba solo. Las dos últimas viven en `Integracion/` del repo de guías y están A CONSTRUIR: ninguna se presenta como ejecutada.

**ID-1, el compromiso desde cero** (`Integracion/ID-1-Compromiso-Desde-Cero/`). Recorre E1 → E2 → E4: el tramo, el bacheo y la demostración en otra computadora. Crece de I1 a I5 con una etiqueta de git por incremento, y cada capítulo de las guías enlaza el estado del código en su punto, sin copiarlo.

**ID-2, la misma porción con B y con C** (`Integracion/ID-2-Misma-Porcion-B-Y-C/`). El caso se recorre completo dos veces. `B-Tradicional/` guarda los artefactos del método tradicional (historias, backlog, plan de pruebas), enlazados a las etiquetas de ID-1 sin copiar código. `Comparacion.md` (EJ-N8.10) compara las dos líneas sobre la porción E1, cambiando sólo el método.

**ID-2C, la línea C completa** (`Integracion/ID-2-Misma-Porcion-B-Y-C/C-Con-SDD/`). Aplicación propia con el alcance del compromiso (E7 → E1 → E2 → E4), que crece de I0 a I5 con sus etiquetas. Cada historia baja por el ciclo SDD, con la memoria, las skills y los subagentes de la guía 4.

**ID-3, el tramo en el mapa** (`Integracion/ID-3-Tramo-En-El-Mapa/`). Parte de ID-1 y recorre E1 → E3: el tramo que se dio de alta aparece en el mapa y su geometría se corrige desde QGIS.

**Las pruebas de concepto** (`Integracion/Pruebas-De-Concepto/`). Son nueve: PdC-1, desde cero; PdC-2, el panel pasa por la API; PdC-3, autor sin suplantación; PdC-4, dirección de dependencias; PdC-5, tramo en el mapa; PdC-6, dos métodos; PdC-7, CI condicionada; [PdC-8, captura sin conexión](../Integracion/Pruebas-De-Concepto/PdC-8-Captura-Sin-Conexion/README.md); [PdC-9, continuar sin los autores](../Integracion/Pruebas-De-Concepto/PdC-9-Continuar-Sin-Los-Autores/README.md). Cada una compone ejemplos ya listados y declara qué versión falsa la pasaría sin validar nada: PdC-1 no se cumple con una imagen o un volumen ya cargados, sino desde un clon limpio. Su condición es la compuerta G2: salida capturada y versionada, con el SDK fijo en un contenedor. PdC-7 y PdC-8 son de `X`. La unidad dueña de PdC-8 es U-N13.8, en la guía 7, con EJ-N13.12 a EJ-N13.14. PdC-9 prueba el traspaso de U-N7.8 con el de EJ-N7.14: un grupo que no construyó el sistema lo recibe en `id1-i5`, lo levanta y suma una pieza de I6, y cada pregunta que el traspaso no responde cuenta como falla.

<a id="mr-lineas"></a>
## 7. Las tres líneas: A, B y C

Las guías enseñan una arquitectura y dos maneras de construirla.

- **Línea A, Clean en .NET.** Es la arquitectura: capas con una regla de dependencia que apunta hacia el dominio. La enseña la guía 1. SDD es «otro proceso para construir la misma arquitectura Clean».
- **Línea B, tradicional.** Las disciplinas del desarrollo y Scrum, con el descenso del problema a la tarea: problema → visión → objetivo de producto → épica → historia → tarea → backlog → Sprint → incremento → hito. La enseña la guía 3.
- **Línea C, SDD (Spec Kit).** Parte de una funcionalidad dicha en una frase y la lleva por el ciclo de Spec Kit 1.4.9 (etiqueta `v1.4.9`, fijada): SK-0, preparar el repo (`specify init`); SK-1, la constitución, una vez por proyecto; y por funcionalidad, SK-2 specify, SK-3 clarify (opcional), SK-4 plan, SK-5 checklist (opcional), SK-6 tasks, SK-7 analyze (opcional), SK-8 implement y SK-9 converge, con los artefactos `spec.md`, `plan.md` y `tasks.md`. Spec Kit es la herramienta abierta (MIT) que creó y mantiene GitHub, con su personal y la comunidad; no es una norma de un organismo ni un consenso de la industria. La enseña la guía 5.

B y C se leen lado a lado, como contraste: ninguna de las dos baja a la otra. B parte de un problema y baja por la visión, el objetivo y las épicas hasta la historia «dado, cuando, entonces», que el practicante parte en tareas por capa; C parte de una funcionalidad en una frase, la fija en `spec.md` (historias, escenarios y requisitos) y la lleva a `plan.md` y `tasks.md`. Las equivalencias entre las dos son analogías; la tabla eje por eje es de la guía 5, en T-N8.1.1. Esqueleto, entorno, contrato de la API, terminado y datos sintéticos quedan fijos en las dos. Es el contexto C1 de la [sección 3](#mr-contextos).

<a id="mr-lectura"></a>
## 8. Cómo se leen las guías

**Las guías y sus núcleos**. Un núcleo es un bloque de temas del temario. Se dice «guía 1» a «guía 8» porque G1 a G5 son las compuertas de calidad.

| Guía | Núcleos | De qué trata |
| --- | --- | --- |
| 1 · Arquitectura .NET Clean | N1, con N2, N3 y N4 | Línea A |
| 2 · Pruebas | N5 | Unitarias, de integración y E2E (de punta a punta) |
| 3 · Desarrollo tradicional | N7 | Línea B |
| 4 · Agentes, orquestación, skills y memoria | N11 | Base de la 5 y la 6 |
| 5 · SDD (Spec Kit) | N8, con U-N8.0 | Línea C |
| 6 · Capa de IA y aplicaciones conversacionales | N12 | IA en la aplicación de la guía 1 |
| 7 · Aplicaciones móviles con UICascaron | N13 | Captura en campo con el framework UICascaron; 8 unidades; usa la 1, la 2 y los dos complementos |
| 8 · SDD en equipo | N14 | Especialización de la 5: SDD en un equipo, con issues, reparto y PR |
| Complemento · Entorno, contenedores, Git y CI | N6 | Lo usan las guías 1, 2, 3, 5, 6, 7 y 8 |
| Complemento · Mapas y GIS | N9 | Lo usan la guía 3, sólo en T-N7.3.2 (U-N9.1 y U-N9.2), y la 7 (U-N9.5); ni la 3 ni la 5 usan E3 |

N10 es el método con que se escriben todas, no una guía.

**Tres tipos de pieza.** Una **guía** enseña un tema con su cuerpo completo. Un **complemento** es transversal: lo usan varias guías. Una **especialización** es una guía con su cuerpo completo que especializa la temática de otra: la 8 especializa la 5. La 8 conserva su número y se cuenta entre las ocho guías. En el mapa del conjunto se dibuja como «ciudad satélite» de la 5.

**Las rutas de lectura**. El orden de las guías es por tema, de la 1 a la 8, y cada una se apoya en las anteriores; la 8 va después de la 5 y del complemento de entorno, que es lo que pide en el temario, y la 7 espera a UICascaron. Cada lector recorre sólo lo que necesita:

| Id | Para quién | Recorrido |
| --- | --- | --- |
| RL-1 | El novato | Entra por el caso y su problema (este marco, el caso de estudio y la tabla «estoy acá, qué aplico»); sigue con las guías 1, 2 y 3, y después la 4 y la 5 si va a trabajar con SDD, y la 8 si trabaja en equipo con SDD |
| RL-2 | Quien conoce el ciclo tradicional y pasa a SDD | 1, 2, 4 y 5; y 8, si trabaja en equipo con SDD |
| RL-3 | El grupo que integra IA en la aplicación | 1, 2, 4 y 6, más U-N7.3 de la guía 3 antes de U-N12.2, que la pide |
| RL-4 | La PPS | La que fija su plan, con las marcas PPS |
| RL-5 | Quien consulta un tema suelto | Por pregunta, desde `Preguntas-De-Consulta.md` y el mapa conceptual, hasta la sección dueña del tema |
| RL-6 | La extensión móvil de la PPS: la aplicación de captura | 1, 2, los complementos de Entorno (U-N6.1 a U-N6.6, que piden U-N13.5 y U-N13.7) y de Mapas, y 7. La fija la versión 2.1 del temario |

Los complementos se leen en el paso de cada ruta que los usa. RL-1 lee U-N9.1 y U-N9.2 del complemento de Mapas en el paso de la guía 3, antes de U-N7.3; RL-2 no lo usa. Las rutas están en `02-Mapa-Conceptual/Rutas-De-Lectura.md`.

**La marca PPS**. Cada unidad y cada tema llevan «Marca PPS» con uno de cuatro valores: esencial, complementario, opcional o sin fuente en el Plan. La marca dice qué usa la PPS, no cuánto se desarrolla el tema: toda guía va completa. Las guías 4, 5, 6 y 8 van «sin fuente en el Plan», porque el Plan de Trabajo no nombra SDD, agentes ni IA; en la 8, salvo T-N14.2.1, T-N14.2.4 y T-N14.6.1 a T-N14.6.3, que son «complementario». La ruta de la PPS está anclada al corte T-22 del Plan y es provisional: si rige otro plan, se rehace la ruta y las guías no cambian.

**Dos dependencias invertidas**. La guía 1 usa las historias, el diccionario y la matriz del caso desde el principio, y las tres piezas están dadas en [`Caso-De-Estudio.md`](Caso-De-Estudio.md). De las tres, sólo las historias las enseña a producir otra guía que va después, la 3 (U-N7.3): la guía 1 las usa como dato y remite a la 3. El diccionario y la matriz nivel × operación los enseña la propia guía 1, en U-N2.1 y U-N3.4. La misma inversión rige en la guía 2: U-N5.6 usa las historias como dato.

<a id="mr-glosario"></a>
## 9. Glosario del caso

| Término | Qué es en este proyecto | Qué no es |
| --- | --- | --- |
| Tramo | Segmento de una ruta entre dos progresivas (la progresiva es la distancia acumulada en kilómetros que ubica todo elemento sobre la ruta). Es la unidad central del dominio: sobre el tramo se ubica y se mide todo lo demás. Un valor de ejemplo, ILUSTRATIVO: `RN99990020`, ruta `RN9999`, con progresivas de origen y de destino | No es la ruta ni la zona, que lo agrupan. En la ruta de la PPS, «tramo» también se usa para un tramo de horas del Plan: son cosas distintas |
| Activo | Un elemento del inventario vial que cuelga de un tramo: una señal, un drenaje, una banquina, un bacheo o daño de pavimento. El sistema de referencia distingue 17 tipos; el Plan fija seis en orden, con el bacheo primero | En la idea, «bache» clasifica una observación de relevamiento; en el Plan, «bacheo o daño de pavimento» es un tipo de elemento de inventario. La correspondencia es parcial |
| Relevamiento | En el caso, el trabajo de campo: una cuadrilla recorre tramos y anota los problemas que encuentra | El «relevamiento del sistema de referencia» es la documentación por ingeniería inversa de ese sistema. En el compromiso del Plan, el «relevamiento (incluida la geometría)» es el de la información del organismo: entrevistas, planillas y geometría |
| Inspección | La recorrida de los tramos que planifica la oficina de planeamiento; la hace la cuadrilla de inspección | La cuadrilla de inspección sólo aparece en la extensión `X`. El «inspector» de la guía 6 es un nombre ILUSTRATIVO para el usuario de nivel 1 o 2 que usa el asistente |
| Superficie | El tipo de superficie del tramo (el sistema de referencia lo llama también «Tipo de calzada» y distingue vías pavimentadas y no pavimentadas). Es el contexto C4, el único que cambia el cálculo | No es un activo: es un atributo del tramo, y E1 lo exige en el alta |
| Catálogo | La lista cerrada de valores admitidos, con código estable. En el caso, el catálogo v1 fija los tipos de elemento y sus valores, y rechaza lo inválido según el diccionario de datos (E2) | No es texto libre. La idea tiene además un catálogo de rutas y tramos y otro de clasificaciones de problemas: el caso toma el cerrado con código estable |
| Diccionario de datos v1 | La definición de cada dato del caso (zona, ruta, tramo, bacheo): formato, reglas y obligatoriedad. Está dado en [`Caso-De-Estudio.md`](Caso-De-Estudio.md) §4; lo enseña a producir U-N2.1 (guía 1) | No es el catálogo, que fija los valores admitidos, ni el glosario con sinónimos del asistente de la guía 6 (T-N12.2.3) |
| Historia | Una necesidad del caso escrita como historia de usuario, con criterios «dado, cuando, entonces». Las del caso están dadas en `Caso-De-Estudio.md` §3; las enseña a producir U-N7.3 (guía 3) | No es la tarea, que la parte por capa, ni la especificación de la línea C |
| Matriz nivel × operación | La tabla que dice qué puede hacer cada nivel de usuario con cada operación de la API. Está dada en `Caso-De-Estudio.md` §6; la enseña U-N3.4 (guía 1) | No es la lista de actores de la [sección 4](#mr-actores) |
| Cuenta de la aplicación | La cuenta de la base de datos con que escribe la API | No es la persona que usa la aplicación, ni la cuenta de técnico (E3) ni la de consulta |
| Hallazgo | Lo que una persona de la cuadrilla registra en el camino, ya clasificado, en E5 | No es el activo del inventario ni una tarea correctiva, que sale después de la revisión (E6) |
| Porción vertical | Una funcionalidad que atraviesa todas las capas; en la guía 3, la forman las tareas por capa de una historia (U-N7.4) | No es repartir capas entre personas, ni las porciones A, B y C del compromiso (abajo). La guía 5 no la usa: la línea C parte de una funcionalidad dicha en una frase ([sección 7](#mr-lineas)) |
| Herramienta | La función que el modelo pide y la aplicación ejecuta: «el modelo pide, la aplicación ejecuta» | No es el **agente de código**, el programa que ejecuta al modelo, ni la skill |
| Asistente de inspección | El ejemplo común de las guías 4 y 6: un asistente conversacional sobre la aplicación de la guía 1, con datos inventados (ILUSTRATIVO) | No es parte del compromiso ni de I0 a I7 |
| Geometría frente a progresiva | La progresiva es el dato de negocio que ubica sobre la ruta; la geometría, el dibujo cartográfico del tramo. Si no coinciden, la regla va al diccionario | Ninguna de las dos reemplaza a la otra. Se enseña en T-N9.2.2 |
| SRC | El sistema de referencia de coordenadas: uno solo por proyecto, que da sentido a los números de una geometría | No es un detalle de cada capa: el proyecto usa uno solo, y el suyo es un parámetro ILUSTRATIVO. Se enseña en T-N9.2.3 |
| KML y KMZ | Formato estándar de capas geográficas sobre WGS84; KMZ es el KML comprimido | No es GeoJSON. Se enseña en T-N9.2.4 |
| Capa publicada | La capa que abre quien sólo consulta, sin las bajas y con claves de cruce | No es la tabla con bajas. Se enseña en T-N9.3.3 |

**Otros términos del proyecto:**
- **Compromiso:** el alcance de 60 h de la PPS en el corte T-22; es el 1.º de los tres incrementos del Plan, sin datos espaciales.
- **Bloques 1, 2 y 3:** las ampliaciones del compromiso en el Plan. Los Bloques 1 y 2 son I6 e I7; el Bloque 3 es opcional.
- **Porción:** la parte del compromiso que demuestra un incremento (A, B y C, en I2 a I4); «la porción E1» es la que se hace con los dos métodos para compararlos.
- **Corte T-22:** la versión del Plan de Trabajo sobre la que se arma la ruta de la PPS; sus horas valen sólo en ese corte.
- **Extensión `X`:** lo opcional, fuera del compromiso: E5, E6 y la fila X de la [sección 5](#mr-incrementos).
- **Núcleo, unidad y tema:** el núcleo es un bloque de temas del temario (N1, N2…); en cada guía, la unidad (`U-…`) es un capítulo y el tema (`T-…`), una sección.
- **Compuerta:** un control de calidad que el material pasa antes de seguir, de G1 a G5.
- **Encuentro:** un punto de control del Plan de Trabajo, fijado por horas acumuladas; **período** es el tramo hasta el próximo Encuentro.
- **Tarea n del Plan:** las tareas T1 a T10 del Plan de Trabajo. No es el tramo de horas «T1–T2» de la ruta de la PPS, ni los documentos T00 a T08 de UICascaron.
- **Contenedor nativo, contenido y OTA** (guía 7): el contenedor nativo es la aplicación MAUI que se instala en el teléfono; el contenido, la parte Blazor WebAssembly que corre dentro de él en un `HybridWebView`; OTA (*over the air*), la actualización del contenido por la red, firmada y con vuelta atrás.

**Los términos técnicos** que cada guía define en su primer uso (SDK, ensamblado, contenedor, digest…) no van aquí: van al glosario común del repo, `Anexos/Glosario.md`. Este glosario es sólo el del caso.

IRI, PCI y TMDA, índices del estado de un camino que aparecen en el dominio, no tienen una definición anclada en las fuentes y no se definen aquí.

<a id="mr-fuentes"></a>
## 10. Fuentes y marcas



**Cómo cita una guía el Plan de Trabajo de la PPS.** Como cualquier fuente, con el criterio de la calidad del material: se nombra y se cita textual cuando hace falta, aunque su repositorio sea privado (quien hizo el pedido); su ancla (`PA`, `PC`, `PM`) va como comentario, como las demás anclas. Lo peligroso sigue afuera: secretos, acceso a la infraestructura viva y datos personales de terceros.

**Marcas**: **ILUSTRATIVO**, dato inventado, que no sale de una fuente ni de una ejecución; **A CONSTRUIR**, lo produce la construcción; **SIN VERIFICAR**, no se pudo comprobar; **PROPUESTA DEL REDACTOR**, redacción propia que confirma el trazado.

## Control de cambios

| Versión | Fecha | Quién | Cambio |
| --- | --- | --- | --- |
| 0.1 | 2026-12-08 | Redactor del marco | Borrador inicial |
| 0.2 | 2026-12-08 | Aplicador de la refutación | Refutación 0a: frontmatter (H1), siglas como notas de trazado (H4), qué decide cada actor (H5), términos y los tres incrementos del Plan (H6), pregunta de E5 (H13), códigos ESC, RD y CTX (H14) |
| 0.2 · 2.1.1 | 2026-12-08 | Aplicador de la 2.1.1 | Nota fechada en §8 con las erratas E1 y E2 de `ART` 2.1.1; el texto de 0.2 no cambia |
| 0.3 | 2026-12-09 | Aplicador de los trazados | `doc_id`; los datos del caso remiten a `Caso-De-Estudio.md` (§1); la IA por configuración (§1); el sistema de referencia sin nombre propio (§1, §9); la guía 4 en E1, E2 y E7, y la 6 en E4 (§2); CTX-EXISTENTE en las nueve unidades (§3); roles de Scrum (§4); PdC-8 en U-N13.8 (§5, §6); nombres del curso en la línea C (§7); tabla de guías, orden 1 a 7 y RL-6 fijada (§8); erratas E1 y E2 redactadas en el cuerpo, que reemplazan la nota fechada, y la contradicción de L224 corregida: el diccionario y la matriz los enseña la guía 1 (§8); glosario del caso completo y remisión al glosario común (§9); `ART` 2.1.2, N13, `TR-…` y la cita del Plan de Trabajo (§10) |
| 0.3.1 | 2026-12-10 | Aplicador del marco | La línea C, como en el temario 2.1.3: Spec Kit desde una funcionalidad, y B y C como contraste (§7); la porción vertical, de la guía 3 (§9); el cliente guionado, salvo EJ-N11.10 a 12 (§1); las anclas, como notas que el repo no muestra; el historial dice versión y rol |
| 0.3.2 | 2026-12-12 | Revisión antes de publicar | La guía 8, SDD en equipo, como especialización de la 5: en la tabla de las guías, en las rutas de lectura (va después de la 5 y del complemento de entorno; RL-1 y RL-2) y en la marca PPS (§8). Los tres tipos de pieza: guía, complemento y especialización (§8). La guía 6 entre las que usan el complemento de entorno, como en las insignias del mapa (§8). Las guías 4, 5, 6 y 8, «sin fuente en el Plan», salvo cinco temas de la 8, «complementario» (§8). `ART` es el temario 2.1.3 (§10) |
| 0.4.0 | 2026-12-20 | Parte 2 de la guía 7 | PdC-8 enlaza a su carpeta en `Integracion/Pruebas-De-Concepto/` (§6) |
| 0.7.0 | 2026-12-21 | Temario 2.5 | Un grupo puede entrar por I5 y recibir lo anterior hecho, con la RL-8 y el traspaso de U-N7.8 (§5) |
| 0.7.1 | 2026-12-22 | PdC-9 | Son nueve pruebas de concepto: PdC-9, continuar sin los autores, prueba el traspaso (§6) |
