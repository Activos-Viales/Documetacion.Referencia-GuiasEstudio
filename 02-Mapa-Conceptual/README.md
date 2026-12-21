# Mapa conceptual

<a id="mc-que-es"></a>
## Qué es esta carpeta

Esta carpeta **ubica**: no enseña ningún tema. Cada tema de las guías tiene una sola sección dueña, en su guía, y aquí sólo se dice dónde está y por qué camino se llega a ella. Sirve para tres cosas:
- ver el conjunto de las guías de un vistazo (la lámina del conjunto, explicada en la [sección 2](#mc-conjunto));
- saber qué aplicar en la situación en que uno está (`Estoy-Aca-Que-Aplico.md`);
- llegar desde una pregunta concreta a la sección que la responde (`Preguntas-De-Consulta.md`).

**Para quién.** Para el desarrollador que recién empieza y todavía no sabe qué preguntas hacerse para decidir qué construir, y para quien vuelve a las guías a buscar un tema suelto.

**Qué hay que leer antes.** El [marco de referencia](../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-resumen). Define una sola vez el caso de estudio, los escenarios E1 a E7 (las situaciones típicas en que se aplica lo que enseñan las guías), los contextos C1 a C5 (las variantes que cambian la respuesta dentro de un escenario), los incrementos I0 a I7 (las etapas en que crece el caso) y las líneas A, B y C. Esta carpeta los usa por su id y no los vuelve a definir.

<a id="mc-indice"></a>
## Índice

1. [Los archivos de esta carpeta](#mc-archivos)
2. [El mapa del conjunto: la lámina explicada](#mc-conjunto)
   1. [Cómo se mira](#mc-como-se-mira)
   2. [El título y los tres focos](#mc-titulo)
   3. [La red: guías, complementos y rutas](#mc-red)
   4. [El tramo: el caso de estudio](#mc-tramo)
   5. [El método: dos descensos, lado a lado](#mc-metodo)
   6. [El corte: el stack](#mc-corte)
   7. [Cómo se construye y las piezas del repositorio](#mc-construccion)
   8. [La leyenda](#mc-leyenda)
3. [Por dónde seguir](#mc-seguir)
4. [Fuentes](#mc-fuentes)

---

<a id="mc-archivos"></a>
## 1. Los archivos de esta carpeta

| Archivo | Qué es | Cuándo se abre |
| --- | --- | --- |
| `README.md` | Este índice, y el mapa del conjunto contado en texto | Primero |
| `LC-00.png`, con su fuente `LC-00.def.json` al lado | La lámina del conjunto: todas las guías en una hoja | Para ver el conjunto de un vistazo, con la [sección 2](#mc-conjunto) al lado |
| [`Estoy-Aca-Que-Aplico.md`](Estoy-Aca-Que-Aplico.md) | Las tablas de entrada: por escenario, por contexto y por artefacto | Cuando uno sabe qué está haciendo, pero no qué guía aplicar |
| [`Preguntas-De-Consulta.md`](Preguntas-De-Consulta.md) | Las preguntas de consulta, cada una con su recorrido hasta las secciones que la responden | Cuando uno tiene una pregunta concreta (es la ruta de lectura RL-5) |
| [`Rutas-De-Lectura.md`](Rutas-De-Lectura.md) | Las rutas de lectura RL-1 a RL-8, y la de la práctica profesional supervisada (PPS) en detalle | Para saber en qué orden leer las guías |
| [`Mapa-Simple.md`](Mapa-Simple.md) y `mapa-simple.png` | El mapa del descenso del problema a las tareas: de dónde sale y cómo se lee | Antes de la guía 3, o para entender la forma de todas las láminas |
| [`Mapa-De-La-Estructura-SDD.md`](Mapa-De-La-Estructura-SDD.md) | Las tablas del mapa de la guía 5: las capas entre una funcionalidad y el código, quién orquesta y qué paso aplicar (EJ-N8.18). Su comprobación está en `Mapa-De-La-Estructura-SDD.SALIDA.md` | Frente a una funcionalidad nueva, con SDD |

SDD (*spec-driven development*) es el desarrollo guiado por especificaciones, la línea C del [marco, §7](../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lineas). El mapa de la estructura lo enseña la guía 5 en [U-N8.0](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-0); aquí sólo quedan sus tablas, para tenerlas a mano.

<a id="mc-conjunto"></a>
## 2. El mapa del conjunto: la lámina explicada

La lámina del conjunto, LC-00, es una sola hoja que muestra todas las guías a la vez. Cada guía tiene además su propia lámina; ésta es la del conjunto, y por eso vive en esta carpeta. Esta sección cuenta en texto lo que la lámina dibuja, zona por zona, para quien no la tiene a la vista o no la puede ver.

<a id="mc-como-se-mira"></a>
### 2.1 Cómo se mira

La lámina usa la imagen de un viaje por camino:
- cada **guía** es una ciudad;
- cada **complemento** es un parador, un alto en el camino que varias rutas usan;
- las **rutas de lectura** son las líneas que unen ciudades, cada una con su trazo;
- el **caso de estudio** es un tramo de camino, con sus mojones (los incrementos), sus señales (los escenarios) y sus peajes (las pruebas de concepto).

Se lee en siete zonas. Arriba a la izquierda, el título; debajo, la red de ciudades, que ocupa casi toda la hoja; abajo, bajo la red, el tramo del caso. La columna de la derecha tiene, de arriba abajo, cómo se construye, el método, el corte del stack y la leyenda.

<a id="mc-titulo"></a>
### 2.2 El título y los tres focos

El título es «El mapa de las guías», con el subtítulo «Material teórico y práctico para desarrolladores que recién empiezan, sobre un caso de estudio vial». Al lado están los tres focos, cada uno con su letra en un círculo:
- **A**, la arquitectura .NET Clean;
- **B**, el desarrollo tradicional;
- **C**, el desarrollo con SDD asistido por IA.

Son las líneas A, B y C del [marco, §7](../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lineas): una arquitectura y dos maneras de construirla. La cuenta del conjunto cierra el título: ocho guías, dos complementos y 98 unidades (una unidad es un capítulo de una guía).

<a id="mc-red"></a>
### 2.3 La red: guías, complementos y rutas

**La entrada.** En el borde izquierdo hay una franja con tres cosas: la lista de las rutas de lectura, la entrada «Estoy acá → ¿qué aplico?», que es la de esta carpeta (`Estoy-Aca-Que-Aplico.md`), y la ruta RL-5, «un tema suelto: por pregunta, a su sección dueña» (`Preguntas-De-Consulta.md`).

**Las ciudades.** Cada guía lleva su nombre, cuántas unidades tiene, su núcleo y su foco, y un cartel verde con la pregunta que la abre. Un núcleo es un bloque de temas del temario (N1, N2…); cada guía desarrolla uno o varios.

| Guía | Unidades y núcleo | La pregunta del cartel |
| --- | --- | --- |
| 1 · Arquitectura .NET Clean | 37 · N1, con N2, N3 y N4 · foco A | ¿Hacia dónde puede apuntar esa flecha sin que el negocio dependa de la base? |
| 2 · Pruebas: unitarias, de integración y E2E | 8 · N5 | ¿Qué prueba lleva cada capa? |
| 3 · Desarrollo tradicional | 7 · N7 · foco B · Scrum | ¿Qué problema queremos resolver? |
| 4 · Agentes, orquestación, skills y memoria | 6 · N11 | ¿El agente va a vivir dentro de mi aplicación o va a trabajar sobre mi proyecto? |
| 5 · SDD (Spec Kit) | 5 · N8 · foco C · Spec Kit | Una funcionalidad: ¿cómo la llevo, con mi agente, a un código que cumple la spec? |
| 6 · Capa de IA y aplicaciones conversacionales | 9 · N12 | ¿Hace falta un modelo, y dónde vive la capa de IA? |
| 7 · Aplicaciones móviles con UICascaron | 8 · N13 | ¿Cómo se registra un hallazgo sin señal y sin detenerse? |
| 8 · SDD en equipo, satélite de la 5 | 7 · N14 | Sin cartel en esta lámina: su pregunta y sus temas están en su lámina, la LG-08 |

Las preguntas de los carteles resumen la de cada guía; la pregunta completa está en la apertura de la guía.

- **La guía 1** es la ciudad más grande, y está partida en cuatro barrios, uno por capa: N1, Clean y dependencias; N2, persistencia y esquema versionado; N3, Web API, identidad y autorización; N4, interfaz Blazor y flujo de usuario. Su puerta de entrada es [U-N1.9](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-9), el comparativo del esquema vista, servicio y DAL (capa de acceso a datos) con Clean.
- **Debajo de la guía 1, el panel.** Un recuadro grande dibuja el panel de la aplicación con su sistema de diseño:
  - el menú lateral y una barra superior con filtros, orden y botones;
  - la grilla de tramos, con alta, baja y modificación;
  - el mapa, hecho con Leaflet (la biblioteca JavaScript que dibuja mapas en una página), integrado como paquete.

  A su derecha está la consola conversacional, donde el usuario le pregunta a la aplicación en lenguaje común. Tiene su cabecera, el chip de contexto, la lista del diálogo, la tarjeta de respuesta con su rótulo de origen, las sugerencias y el compositor, que es la caja donde se escribe. Su cartel pregunta «¿Qué va a preguntar, con qué palabras, y qué queda afuera?». El panel lo enseña la guía 1 ([U-N4.9](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-9) y [U-N4.10](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-10)) y la consola, la guía 6 ([U-N12.9](../Guias/06-Capa-IA/Capa-IA.md#u-n12-9)); una doble línea verde une la consola con la guía 6, porque es el mismo ejemplo.
- **La guía 4** separa sus seis marcos en dos familias: los que construyen agentes con código (LangChain, OpenAI Agents SDK y Semantic Kernel, con su sucesor, Microsoft Agent Framework) y los que organizan agentes de desarrollo (BMAD Method, Agent OS y Agent Skills). Su ejemplo común es el asistente de inspección de tramos.
- **La guía 5** lleva su lámina propia, la LG-05E, y sus cinco unidades, del mapa de la estructura a verificar contra la spec.
- **La guía 7** lleva el rótulo «nueva · espera a UICascaron»: depende de que el framework UICascaron publique lo que la guía usa.
- **Pegada a la guía 5**, debajo, está la guía 8, «SDD en equipo», como **ciudad satélite**: una guía con su cuerpo completo que especializa otra, en este caso la 5. Un camino corto la une con la 5. Muestra sólo su nombre, sus 7 unidades, su núcleo, N14, y la insignia N6; su cartel y sus temas están en su lámina, la LG-08.

**Los paradores.** Son los dos complementos, cada uno con sus unidades:
- **Entorno, contenedores, Git y CI** (N6, 6 unidades): Git, contenedores, Compose desde cero e integración continua (CI). Lo usan las guías 1, 2, 3, 5, 6, 7 y 8: todas, menos la 3, lo piden en la columna «Prerreq.» del temario (la 6, en [U-N12.3](../Guias/06-Capa-IA/Capa-IA.md#u-n12-3), para montar el ecosistema de IA local con Compose, T-N12.3.5); la 3 lo pide en sus prerrequisitos, U-N6.1, la rama corta y su revisión (`Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md`, L12).
- **Mapas y GIS** (N9, 5 unidades; GIS es sistema de información geográfica): QGIS, el programa de escritorio para editar mapas; PostGIS, la extensión geográfica de PostgreSQL; Leaflet, que muestra el mapa en el panel; y el tramo en el mapa. Lo usan la guía 3, sólo en un tema ([T-N7.3.2](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-3-2), que toma [U-N9.1](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-1) y [U-N9.2](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-2)), y la guía 7 ([U-N9.5](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-5)), y también la integración ID-3, el tramo en el mapa. La 7 lo pide en la columna «Prerreq.» del temario; la 3, en «Qué hay que saber antes» (`Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md`, L94).

Una ciudad lleva la insignia de un complemento, N6 o N9, si alguna unidad de su guía lo pide en la columna «Prerreq.» del temario, o si la guía lo pide en sus prerrequisitos con renglón citado, como la 3; va sobre el techo, y la satélite la lleva adentro, a la derecha.

**Las rutas.** Las líneas de colores unen las ciudades en el orden de cada ruta de lectura:
- RL-1, el novato: entra por el caso; lee las guías 1, 2 y 3, y después la 4 y la 5;
- RL-2, quien pasa de tradicional a SDD: 1, 2, 4 y 5;
- RL-3, quien integra IA: 1, 2, 4 y 6;
- RL-6, la aplicación móvil de la PPS: 1, 2, Entorno, Mapas y 7.

RL-1 y RL-2 llegan a la guía 8 por el camino corto de la 5.

RL-4, la ruta de la PPS, no se dibuja: depende de su plan, y cada unidad lleva su marca PPS. RL-5 no es un recorrido sino una consulta. RL-7, Entity Framework y Clean, toma capítulos sueltos de la guía 1 y tampoco se dibuja. Las siete rutas, con sus pasos, están en [`Rutas-De-Lectura.md`](Rutas-De-Lectura.md).

<a id="mc-tramo"></a>
### 2.4 El tramo: el caso de estudio

La franja de abajo es el caso de estudio: un organismo vial que «tiene que conocer el estado de sus caminos y puentes para planificar su mantenimiento» (el caso completo, en el [marco, §1](../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-caso)). La ruta RL-1 empieza aquí: «RL-1 entra por el caso».

- **Los mojones** son los incrementos I0 a I7, las etapas en que crece el caso ([marco, §5](../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)). Sobre ellos corre ID-1, «el compromiso desde cero, por incrementos», y ID-3, «el tramo en el mapa», cruza como un puente. ID-1, ID-2 e ID-3 son las integraciones demostrativas: juntan varios ejemplos en una aplicación ([marco, §6](../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-integraciones)).
- **Las señales** son los escenarios E1 a E7, cada una con su nombre corto: el alta del tramo, el alta del bacheo, la edición desde QGIS, la demostración en otra computadora, el relevamiento sin señal, la revisión en oficina y el paso del problema a las tareas.
- **Los peajes** son las ocho pruebas de concepto, PdC-1 a PdC-8: las que validan lo que ningún ejemplo prueba solo, como levantar el sistema desde cero o que el panel pase por la API.
- **ID-2**, al final del tramo, arriba del obrador, es una de las tres integraciones demostrativas: el caso completo recorrido por las dos líneas, B y C, con su `Comparacion.md` y la prueba de concepto PdC-6, «dos métodos». Una prueba de concepto valida algo que ningún ejemplo prueba solo. A ID-2 llegan las dos líneas de método que salen de las guías 3 y 5.
- **El obrador**, debajo de ID-2, resume el material práctico: los ejemplos puntuales, las integraciones demostrativas y las plantillas de cada guía. Dice «200 ejemplos; 117 con su salida»: 200 son los ejemplos distintos que nombra el temario, y 117, los que tienen en `Ejemplos/` o `Integracion/` de este repositorio su carpeta con la salida que dio al correr (`SALIDA.md`).

<a id="mc-metodo"></a>
### 2.5 El método: dos descensos, lado a lado

La zona del método se titula «El método: cada concepto es una pregunta», y aclara: «La respuesta deja el artefacto que lleva a la pregunta siguiente · N10 no es una guía: es el método con que se escriben todas». Es la forma de todas las guías: por eso el núcleo N10 no tiene una guía propia.

Spec Kit es la herramienta abierta de GitHub con que la guía 5 recorre el ciclo de SDD. La zona muestra dos descensos en columnas, con un número en un círculo para cada paso, su pregunta y, al costado, el artefacto que deja:

| Paso | Guía 3 · el mapa-simple | Guía 5 · SDD con Spec Kit |
| --- | --- | --- |
| 1 | ¿Qué problema queremos resolver? → Problema / Necesidad | ¿Qué principios valen para todas las funcionalidades del proyecto? → Constitución |
| 2 | ¿Qué producto imaginamos para resolverlo? → Visión del negocio | ¿Qué debe hacer la funcionalidad, y por qué, sin decir con qué? → Especificación, `spec.md` |
| 3 | ¿Cuál es el gran objetivo del producto en esta etapa? → Product Goal | ¿Con qué stack y con qué diseño se construye, sin romper la constitución? → Plan, `plan.md` |
| 4 | ¿Qué grandes capacidades necesita el producto? → Épicas | ¿En qué tareas, y en qué orden, se construye? → Tareas, `tasks.md` |
| 5 | ¿Qué puede hacer un usuario concreto? → Historias de usuario | ¿Cómo se pasa de las tareas al código? → Código · *implement*, el paso de Spec Kit que lo escribe |
| 6 | ¿Qué trabajo de implementación hace falta? → Tareas técnicas | ¿El código hace lo que dicen la spec, el plan y las tareas? → Converge: «Converged» o tareas nuevas |
| 7 | ¿Qué trabajo conocido existe para hacer evolucionar el producto? → Product Backlog | — |
| 8 | ¿Qué subconjunto de ese trabajo vamos a completar ahora? → Sprint Backlog | — |

Los nombres en inglés de la columna de la guía 3 son los de Scrum, el marco de trabajo que usa esa guía, y los explica ella misma. Cada columna cierra con una vuelta: en la guía 3, «se realimenta» (lo aprendido vuelve al backlog); en la guía 5, «deriva: vuelve a la spec» (un cambio entra por la especificación). Una placa abajo dice: «Lado a lado, sin puente: la guía 5 parte de una funcionalidad, no de una historia del Sprint». Las dos líneas no se encadenan: son dos maneras de llegar al mismo código. La comparación, fila por fila, está en `03-Metodos-Y-Marcos/Tradicional-Frente-A-SDD.md` (EJ-N8.12), y el tema que la enseña es [T-N8.1.1](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-1).

La lámina de la guía 3 numera estas cajas a su manera, y en ella el Sprint Backlog reúne el objetivo, los ítems y el plan; la equivalencia está en la apertura de la guía 3.

<a id="mc-corte"></a>
### 2.6 El corte: el stack

Un corte de camino muestra el stack, las tecnologías que usan las guías, como capas apiladas, de abajo arriba:
- .NET 10 y C#;
- EF Core, la biblioteca de .NET que guarda los objetos en la base de datos y los lee de ella, con PostgreSQL, la base de datos, y PostGIS;
- Web API REST con OpenAPI: el servicio por el que las aplicaciones piden y guardan datos por HTTP, y la descripción estándar de sus puntos de entrada;
- Blazor Interactive Server, para el panel: páginas web escritas en C#, que se ejecutan en el servidor.

A los costados, como banquinas, van:
- a la izquierda, los contenedores, Git y la CI. Un contenedor empaqueta un programa con todo lo que necesita, para que corra igual en cualquier computadora; Docker Engine los ejecuta y Compose levanta varios juntos desde un archivo. Git guarda la historia de los cambios del código;
- a la derecha, QGIS y Leaflet, con OpenStreetMap, el mapa libre y colaborativo que se usa de fondo.

Arriba, en un recuadro verde, la IA: `Microsoft.Extensions.AI`, la forma común de .NET de hablar con un modelo de lenguaje, con modelos locales o en la nube. Los locales corren con Ollama, un programa que ejecuta el modelo en la propia computadora. Debajo de la base, con borde punteado, una calzada auxiliar lleva el móvil de la guía 7: MAUI, con que .NET hace aplicaciones para el teléfono, y Blazor WebAssembly, la variante de Blazor que se ejecuta en el equipo del usuario y no en el servidor. Bajo el título: «Lo fija el Plan de Trabajo y las guías lo usan». Las versiones fijas de cada pieza están en cada guía, no en la lámina.

<a id="mc-construccion"></a>
### 2.7 Cómo se construye y las piezas del repositorio

Arriba a la derecha, la lámina muestra cómo se hace el conjunto, sin marcar avance: siete etapas (trazado y láminas, piloto, escritura, revisión por capítulo, integración del caso, piezas transversales y cohesión final) y, como pestañas, las siete piezas del repositorio: el marco de referencia, el mapa conceptual (esta carpeta), los métodos y marcos, las guías, los ejemplos, la integración y los anexos.

<a id="mc-leyenda"></a>
### 2.8 La leyenda

| Símbolo | Qué es |
| --- | --- |
| Ciudad | Una guía |
| Parador | Un complemento |
| Insignia N6 o N9 | La guía usa ese complemento |
| Cartel verde | La pregunta que abre la guía |
| Etiqueta con un rombo «2.1» | Lo que sumó la versión 2.1 del temario |
| Franjas | Algo en obra, todavía en construcción |
| Mojón | Un incremento |
| Señal | Un escenario |
| Peaje | Una prueba de concepto |
| Puente | Una integración demostrativa |
| Doble línea verde | El mismo ejemplo en dos lugares |
| Ícono de la PPS | RL-4, la ruta de la PPS: según su plan, con las marcas PPS; no se traza |
| Ícono «i» | RL-5, la consulta por pregunta |
| Ciudad satélite, chica y unida a otra por un camino corto | Una guía que especializa otra; la leyenda dice también que RL-1 y RL-2 llegan a la 8 por el camino corto de la 5 |

Debajo de los símbolos, la leyenda explica las siglas que aparecen en la hoja, y cierra con el rótulo de la lámina.

<a id="mc-seguir"></a>
## 3. Por dónde seguir

- **Si es la primera vez:** el [marco de referencia](../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-resumen), el [caso de estudio dado](../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-resumen) y, con eso, [`Estoy-Aca-Que-Aplico.md`](Estoy-Aca-Que-Aplico.md). Es el comienzo de la ruta RL-1.
- **Si ya se sabe qué ruta seguir:** [`Rutas-De-Lectura.md`](Rutas-De-Lectura.md).
- **Si hay una pregunta concreta:** [`Preguntas-De-Consulta.md`](Preguntas-De-Consulta.md).
- **Para las dos maneras de construir:** el mapa simple ([`Mapa-Simple.md`](Mapa-Simple.md)) para la línea tradicional, el mapa de la estructura ([`Mapa-De-La-Estructura-SDD.md`](Mapa-De-La-Estructura-SDD.md)) para SDD, y la comparación en `03-Metodos-Y-Marcos/Tradicional-Frente-A-SDD.md`.

<a id="mc-fuentes"></a>
## 4. Fuentes

- La lámina del conjunto LC-00, versión 2.2.1, y su definición `LC-00.def.json`, de donde salen los textos citados en la [sección 2](#mc-conjunto).
- El temario de las guías, versión 2.1.3 (`00-Temario/`): las guías y sus unidades, los complementos y quién los usa, las rutas de lectura y la cuenta de ejemplos.
- `01-Marco-De-Referencia/Marco-De-Referencia.md` y `01-Marco-De-Referencia/Caso-De-Estudio.md`, de este repositorio.
