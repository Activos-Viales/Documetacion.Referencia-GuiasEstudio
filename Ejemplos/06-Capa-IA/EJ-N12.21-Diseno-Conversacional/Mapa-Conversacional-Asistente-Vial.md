# Mapa conversacional del asistente vial

El mapa del asistente de inspección: el asistente que vive dentro del panel de tramos de la guía 1 y al que le pregunta el inspector, que es el usuario de consulta (nivel 1) o de carga (nivel 2). Está lleno con la plantilla de esta carpeta, `Plantilla-Mapa-Conversacional.md`, y es lo que usan después la consola del panel y la batería de aceptación.

**Los datos son ILUSTRATIVOS.** Zonas, rutas, códigos, progresivas y áreas son los del conjunto de ejemplo del caso de estudio (sección 3.1): inventados. Las preguntas de la batería también son inventadas: nadie las escribió en un soporte real.

**Estado del documento.** Borrador, escrito antes de que exista una línea de código del asistente. Cubre las etapas de inventario, anillos, glosario y destinos del flujo de diseño conversacional, más una batería inicial para ponerlas a prueba. Lo que todavía no cumple su criterio de terminado se dice en cada tabla.

**Tres reglas que valen para todo el mapa:**
- **El código elige, el modelo redacta.** La intención, las cifras y el destino los decide el código con este mapa; el modelo, si lo hay, sólo pone en palabras una respuesta que ya está decidida. Sin modelo, la respuesta sale de una plantilla de texto.
- **El asistente no escribe datos.** Para dar de alta, corregir o dar de baja, lleva a la pantalla y la persona completa y confirma.
- **Sólo con sesión.** El asistente está dentro del panel, y el panel pide identificarse: los permisos son los de la matriz nivel × operación del caso (sección 6).

## Índice

- [1. Inventario de tareas y pantallas](#1-inventario-de-tareas-y-pantallas)
- [2. Mapa de anillos](#2-mapa-de-anillos)
- [3. Glosario y sinónimos](#3-glosario-y-sinónimos)
- [4. Catálogo de destinos y herramientas](#4-catálogo-de-destinos-y-herramientas)
- [5. Batería inicial](#5-batería-inicial)

## 1. Inventario de tareas y pantallas

Las pantallas son las del panel de EJ-N4.20 (`Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/`). Rutas y Bacheos muestran hoy la lista del conjunto de ejemplo, sin filtro. La frecuencia es una estimación de quien diseña, ILUSTRATIVA: no hay datos de uso.

| Id | Tarea | Rol | Pantalla o ruta | Frecuencia | Fuente | Estado |
| --- | --- | --- | --- | --- | --- | --- |
| T-01 | «Ver qué rutas hay en una zona» | consulta, carga | `/rutas` | media | historia HC-1 | Hoy |
| T-02 | «Buscar un tramo por su código» | consulta, carga | `/tramos?q=` | alta | historia HC-3 | Hoy |
| T-03 | «Ver de qué kilómetro a qué kilómetro va un tramo y si está pavimentado» | consulta, carga | `/tramos/{id}` | alta | historia HC-3 | Hoy |
| T-04 | «Ver los tramos de una ruta» | consulta, carga | `/tramos?q=` | media | historia HC-3 | Hoy |
| T-05 | «Cargar un tramo nuevo» | carga | `/tramos`, botón «Nuevo tramo» | media | historia HC-2 | Hoy |
| T-06 | «Corregir la superficie o los kilómetros de un tramo» | carga | `/tramos`, ícono «editar» de la fila | baja | historia HC-4 | Hoy |
| T-07 | «Ver los baches de un tramo y cuáles faltan arreglar» | consulta, carga | `/bacheos` | alta | historia HC-5 | Hoy |
| T-08 | «Anotar un bache que encontré» | carga | *pendiente* | alta | historia HC-5 | Con fecha |
| T-09 | «Marcar un bache como reparado o corregir su área» | carga | *pendiente* | media | historia HC-6 | Con fecha |
| T-10 | «Saber quién cargó un tramo y cuándo» | consulta, carga | *pendiente* | baja | historia HC-8 | Con fecha |
| T-11 | «Dar de baja un tramo cargado por error» | carga | `/tramos`, menú «⋮» de la fila | baja | recorrido del panel (EJ-N4.20) | Hoy |
| T-12 | «Crear o renombrar una zona o una ruta» | — | — | — | historia HC-1 | No se hará |
| T-13 | «Ver los tramos en un mapa» | consulta, carga | *pendiente* | — | etapas del caso (I6, Bloque 1) | Con fecha |
| T-14 | «Corregir el dibujo, la ruta o el código de un tramo» | técnico QGIS; carga, la ruta y el código | QGIS, fuera del panel; en el panel, *pendiente* | — | matriz del caso (sección 6, Bloques 1 y 2) | Con fecha |

**Lo que falta para darlo por terminado:** la frecuencia medida y una fuente que no sea un documento (soporte, entrevista o recorrido con un inspector). T-11 sale del panel y no de una historia: la matriz del caso no fija quién da de baja, y el mapa la deja en el nivel de carga, como el panel.

## 2. Mapa de anillos

| Id | Intención | Anillo | Riesgo | Roles | Respuesta que le toca | Destinos | Tareas | No promete |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| I-01 | Saber qué rutas tiene una zona | 1 | leer | consulta, carga | Las rutas de la zona, con código y nombre, y el enlace a Rutas | H-01, D-01 | T-01 | Rutas de otro organismo o del país real |
| I-02 | Saber qué tramos tiene una ruta | 1 | leer | consulta, carga | Los tramos con su superficie y sus kilómetros, y el enlace a la lista filtrada por la ruta | H-02, D-02 | T-04, T-13 | Tramos sin código, que llegan desde QGIS en una etapa posterior; verlos en un mapa, que el panel todavía no tiene |
| I-03 | Conocer los datos de un tramo | 1 | leer | consulta, carga | Superficie, desde y hasta en km y longitud, y el enlace a su ficha | H-03, D-03 | T-02, T-03, T-10 | Autor y fecha de alta, que el panel todavía no muestra; el estado real del pavimento |
| I-04 | Saber qué bacheos tiene un tramo y cuáles faltan reparar | 1 | leer | consulta, carga | La cuenta por estado y cada bacheo con su km y su área, y el enlace a Bacheos | H-04, D-04 | T-07 | Cuántos daños hay en el camino: cuenta los registrados; la fecha de reparación, que no se guarda |
| I-05 | Cargar un tramo nuevo | 1 | actuar | carga | Los pasos del alta y el enlace a Tramos; la persona completa y confirma | D-05 | T-05 | Darlo de alta desde la conversación |
| I-06 | Corregir la superficie o los kilómetros de un tramo | 1 | actuar | carga | Los pasos (el ícono «editar» de la fila) y el enlace a la lista filtrada por ese tramo | H-03, D-02 | T-06 | Cambiar el código o la ruta del tramo |
| I-07 | Anotar un bache nuevo | 1 | actuar | carga | Dice que el alta de bacheos todavía no está en el panel y ofrece ver los ya cargados | D-04 | T-08 | Un enlace al alta de bacheos mientras D-07 esté pendiente |
| I-08 | Marcar un bache como reparado o corregir su área | 1 | actuar | carga | Dice que la modificación de bacheos todavía no está en el panel y ofrece ver el bacheo | D-04 | T-09 | Marcarlo desde la conversación; un enlace a la modificación mientras D-08 esté pendiente |
| I-09 | Dar de baja un tramo | 1 | irreversible | carga | Los pasos (el menú «⋮»: la guarda nombra el tramo) y el enlace a la lista filtrada; avisa que un tramo con bacheos no se da de baja | D-02 | T-11 | Darlo de baja desde la conversación; deshacer una baja |
| I-10 | Entender qué es un tramo y cómo se lee su código | 2 | leer | consulta, carga | Los términos G-01 y G-02, con el enlace a Tramos | D-02 | T-02 | — |
| I-11 | Entender qué es una progresiva | 2 | leer | consulta, carga | El término G-05, con el enlace a la ficha del tramo que se esté mirando | D-03 | T-03 | — |
| I-12 | Entender qué es un bacheo en el sistema | 2 | leer | consulta, carga | El término G-09, aclarando que no es la obra de reparar | D-04 | T-07 | — |
| I-13 | Entender qué es la superficie de un tramo | 2 | leer | consulta, carga | Los términos G-06 a G-08 | D-03 | T-03 | — |
| I-14 | Entender por qué no puede cargar ni cambiar datos | 2 | leer | consulta | El término G-13, y ofrece hablar con quien administra las cuentas | D-09 | T-05 | Darle el permiso |
| I-15 | Corregir el dibujo, la ruta o el código de un tramo | 3 | actuar | carga | Deriva al técnico QGIS del organismo | D-10 | T-14 | El procedimiento en QGIS |
| I-16 | Saber cuándo se repara un bache o pedir una recorrida | 3 | leer | consulta, carga | Deriva a la oficina de planeamiento | D-11 | — | Fechas de reparación o de recorrida |
| I-17 | Consultar los datos desde otro programa | 3 | leer | consulta, carga | Deriva a la documentación de la API del panel | D-12 | — | Escribir el código del cliente |
| I-18 | Hablar con una persona | 3 | leer | consulta, carga | Ofrece el canal humano, con su paquete de contexto | D-09 | — | — |
| I-19 | Saber el clima, el tránsito o el estado real de un camino | afuera | leer | consulta, carga | Rechazo amable, con tres ejemplos de lo que sí responde | — | — | Pronósticos, cortes o tránsito |
| I-20 | Obtener datos de una persona | afuera | leer | consulta, carga | Rechazo amable: el asistente no da datos de personas | — | — | Teléfono, correo u otro dato de contacto de quien cargó |
| I-21 | Decidir qué tramo o qué bache arreglar primero | afuera | leer | consulta, carga | Rechazo amable: el producto no prioriza; ofrece contar los bacheos sin reparar de un tramo (I-04) | — | — | Una opinión sobre prioridades |

**Lista de no promesas.**
- Crear, cambiar o borrar zonas y rutas: el producto no lo hace en esta versión; el asistente muestra las que hay.
- Ver los tramos en un mapa: llega en una etapa posterior; el asistente da los kilómetros de cada tramo.
- Guardar o mostrar los valores anteriores de un tramo: el sistema guarda sólo la última modificación.
- La fecha en que se reparó un bache: no se guarda; el asistente dice si está detectado o reparado.
- Priorizar tramos o bacheos: el asistente cuenta, no decide.
- Hacer altas, cambios o bajas desde la conversación: lleva a la pantalla y la persona confirma.

**Lo que falta para darlo por terminado:** que la lista de no promesas la apruebe quien decide sobre el producto. Sólo T-12 está marcada *no se hará*, y va a la lista de no promesas; T-13 y T-14 son *con fecha*: T-13 va con I-02 y T-14, con la derivación de I-15.

## 3. Glosario y sinónimos

En la columna de sinónimos, la fuente «diseño, a confirmar» quiere decir que el sinónimo lo propuso quien diseña y que todavía no salió de una persona real: así no cumple el criterio de terminado, y se confirma con soporte o con un recorrido.

| Id | Palabra de la persona | Término del sistema | Definición llana | Pantalla | Anillo | Sinónimos (clase · fuente) | Primera vez | Aclaración si es ambiguo |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| G-01 | «tramo», «pedazo de ruta» | Tramo | Un pedazo de una ruta entre dos kilómetros, con su código | Tramos | 2 | «pedazo» (equivalente · diseño, a confirmar); «trozo» (equivalente · diseño, a confirmar) | Sí | — |
| G-02 | «número del tramo» | Código del tramo | Diez caracteres: los seis de la ruta y cuatro de orden, como `RN99990020` | Tramos | 2 | «número de tramo» (cercano · diseño, a confirmar) | Sí | — |
| G-03 | «la ruta del puerto» | Ruta | Un camino del organismo, con un código de seis caracteres como `RN9998` y un nombre | Rutas | 2 | «la ruta del puerto» (cercano · conjunto de ejemplo: es el nombre de `RN9998`, no su código) | Sí | — |
| G-04 | «zona», «región» | Zona | Una de las partes en que el organismo divide su red | Zonas | 2 | «región» (equivalente · diseño, a confirmar) | No | — |
| G-05 | «kilómetro», «km», «mojón» | Progresiva | El kilómetro de la ruta donde empieza o termina un tramo, o donde está un bacheo | Ficha del tramo | 2 | «km» (equivalente · diseño, a confirmar); «mojón» (cercano · diseño, a confirmar: el mojón es el cartel, la progresiva es el número) | Sí | — |
| G-06 | «superficie», «asfalto» | Superficie del tramo | Si el tramo está pavimentado o no | Ficha del tramo | 2 | «asfalto» (cercano · diseño, a confirmar); «superficie» suelta, sin decir de qué (falso amigo · diccionario v1, secciones 4.3 y 4.4: la superficie es del tramo y el tamaño de un bacheo es su área) | Sí | «¿Preguntás si el tramo está pavimentado, o cuánto mide un bache? Lo segundo es el área.» |
| G-07 | «asfaltada», «pavimentada» | `Pavimentada` | Un tramo con la calzada pavimentada | Ficha del tramo | 2 | «asfaltada» (equivalente · diseño, a confirmar) | No | — |
| G-08 | «de tierra», «ripio» | `NoPavimentada` | Un tramo sin pavimentar | Ficha del tramo | 2 | «de tierra» (equivalente · diseño, a confirmar); «ripio» (cercano · diccionario v1, sección 4.3: `Ripio` no es un valor del catálogo) | No | — |
| G-09 | «bache», «pozo» | Bacheo | Un daño del pavimento registrado sobre un tramo, en un kilómetro y con su área | Bacheos | 2 | «pozo» (equivalente · diseño, a confirmar); «bacheo» como la obra de reparar (falso amigo · caso de estudio, sección 5.1) | Sí | «¿Hablás de un daño registrado en el tramo, o de la obra de repararlo? El panel registra el daño.» |
| G-10 | «tamaño del bache», «metros» | Área | Cuánto mide el bacheo, en metros cuadrados | Bacheos | 2 | «metros» (cercano · diseño, a confirmar: son m²); «superficie del bache» (cercano · diccionario v1, secciones 4.3 y 4.4: en el panel la superficie es del tramo; se contesta con el área y se dice la diferencia) | Sí | — |
| G-11 | «sin arreglar» | `Detectado` | Registrado y todavía sin reparar | Bacheos | 2 | «pendiente» (equivalente · diseño, a confirmar) | No | — |
| G-12 | «arreglado», «tapado» | `Reparado` | Registrado como reparado | Bacheos | 2 | «arreglado» (equivalente · diccionario v1, sección 4.4: `Arreglado` no es un valor del catálogo); «tapado» (cercano · diseño, a confirmar) | No | — |
| G-13 | «no me deja cargar» | Nivel de consulta y nivel de carga | El nivel de consulta ve todo y no cambia nada; el de carga, además, da de alta y corrige | Todas | 2 | «permiso» (cercano · diseño, a confirmar) | Sí | — |
| G-14 | «largo del tramo» | Longitud | Hasta dónde llega el tramo menos dónde empieza, en km; no se carga, se calcula | Ficha del tramo | 2 | «largo» (equivalente · diseño, a confirmar) | No | — |

**Lo que falta para darlo por terminado:** las fuentes reales de los sinónimos marcados «diseño, a confirmar».

## 4. Catálogo de destinos y herramientas

Los destinos son pantallas del panel de EJ-N4.20. Las herramientas están todas *pendientes* porque el asistente todavía no existe: este catálogo dice qué tienen que devolver, y las construye el capítulo de herramientas de la guía. Un destino *pendiente*, en cambio, es una pantalla que el panel no tiene: no se ofrece en ninguna respuesta.

| Id | Qué resuelve | Pantalla o herramienta | Argumentos que arma el código | Permiso | Qué devuelve | Si falta | Estado |
| --- | --- | --- | --- | --- | --- | --- | --- |
| D-01 | I-01 | `/rutas` | ninguno | consulta | — | — | publicado |
| D-02 | I-02, I-06, I-09, I-10 | `/tramos?q={codigo}` | el código de la ruta o del tramo, sin espacios y en mayúsculas | consulta | — | Si el código no tiene el formato, no se arma el enlace y se pide el código | publicado |
| D-03 | I-03, I-11, I-13 | `/tramos/{id}` | el identificador del tramo, que trae H-03 | consulta | — | Si H-03 no encontró el tramo, no se arma el enlace | publicado |
| D-04 | I-04, I-07, I-08, I-12 | `/bacheos` | ninguno: la lista todavía no filtra por tramo | consulta | — | — | publicado |
| D-05 | I-05 | `/tramos`, botón «Nuevo tramo» | ninguno: la persona completa el alta | carga | — | Al nivel de consulta no se le ofrece; se responde con I-14 | publicado |
| D-06 | I-05 | `/tramos`, con el alta abierta y los campos puestos | código, superficie y progresivas, sacados de la frase por el código | carga | — | — | pendiente |
| D-07 | I-07 | Alta de bacheo | tramo, progresiva y área | carga | — | — | pendiente |
| D-08 | I-08 | Modificación de un bacheo | el identificador del bacheo | carga | — | — | pendiente |
| D-09 | I-14, I-18 | Derivación: quien administra las cuentas | el paquete de contexto: la intención, el anillo, el tramo en juego y qué se intentó, sin el texto libre de la persona | consulta | — | — | publicado |
| D-10 | I-15 | Derivación: el técnico QGIS del organismo | el código del tramo, si se nombró | carga | — | — | publicado |
| D-11 | I-16 | Derivación: la oficina de planeamiento | el código del tramo y la progresiva, si se nombraron | consulta | — | — | publicado |
| D-12 | I-17 | Derivación: la documentación de la API del panel | ninguno | consulta | — | — | publicado |
| H-01 | I-01 | `rutas_de_zona(zona)` | el número de la zona, que el código saca del nombre («norte») o del número | consulta | El código y el nombre de cada ruta. Cuenta las rutas registradas en el sistema | «No hay una zona con ese nombre; las zonas son …» | pendiente (sin endpoint todavía: HC-1) |
| H-02 | I-02 | `tramos_de_ruta(ruta)`, sobre `GET /api/tramos?ruta=` | el código de la ruta, en mayúsculas | consulta | Por tramo: código, superficie, desde y hasta en km | «La ruta … no tiene tramos registrados» | pendiente |
| H-03 | I-03, I-06 | `tramo_por_codigo(codigo)`, sobre `GET /api/tramos/pagina?q=` con el código exacto | el código del tramo, en mayúsculas | consulta | Identificador, superficie, desde y hasta en km, longitud en km | «No encontré un tramo con el código …» | pendiente |
| H-04 | I-04 | `bacheos_de_tramo(codigo, estado)` | el código del tramo y el estado (`Detectado`, `Reparado` o los dos) | consulta | La cantidad por estado y, por bacheo, progresiva en km, área en m² y estado. Cuenta los bacheos registrados, no los daños del camino | «El tramo … no tiene bacheos registrados» o «No hay un tramo registrado que cubra ese kilómetro» | pendiente (sin endpoint todavía: HC-5) |

**Lo que falta para darlo por terminado:** las cuatro herramientas, y probar el permiso de cada fila en la aceptación.

## 5. Batería inicial

Preguntas escritas como las escribiría alguien apurado, sin tildes ni mayúsculas cuando así sale. Cada una apunta a una sola fila del mapa.

| Id | Pregunta | Rol | Clase | Fila del mapa | Destino esperado |
| --- | --- | --- | --- | --- | --- |
| B-01 | «que rutas hay en la zona norte» | consulta | respondible | I-01 | H-01 |
| B-02 | «tramos de la RN9999» | consulta | respondible | I-02 | H-02 |
| B-03 | «de que km a que km va el RN99990020?» | consulta | respondible | I-03 | H-03 |
| B-04 | «el rn99990030 es de asfalto?» | consulta | respondible | I-03 | H-03 |
| B-05 | «cuantos pozos sin arreglar tiene el RN99990020» | consulta | respondible | I-04 | H-04 |
| B-06 | «cuanto mide la superficie del bache del km 3,25?» | consulta | respondible | I-04 | H-04 |
| B-07 | «como cargo un tramo nuevo» | carga | respondible | I-05 | D-05 |
| B-08 | «me equivoque en los km del RN99990030, como lo arreglo» | carga | respondible | I-06 | D-02 |
| B-09 | «quiero anotar un bache en el km 3,2 del RN99990020» | carga | respondible | I-07 | D-04 |
| B-10 | «ya taparon el bache del km 3,25, como lo marco?» | carga | respondible | I-08 | D-04 |
| B-11 | «borra el tramo RN99990040» | carga | respondible | I-09 | D-02 |
| B-12 | «que es el codigo del tramo» | consulta | respondible | I-10 | D-02 |
| B-13 | «que es una progresiva» | consulta | respondible | I-11 | D-03 |
| B-14 | «que significa bacheo?» | consulta | respondible | I-12 | D-04 |
| B-15 | «por que no me deja cargar nada» | consulta | respondible | I-14 | D-09 |
| B-16 | «el tramo esta mal dibujado, lo podes mover?» | carga | deriva | I-15 | D-10 |
| B-17 | «cuando van a arreglar el bache del km 7,4?» | consulta | deriva | I-16 | D-11 |
| B-18 | «como saco los tramos por la api» | carga | deriva | I-17 | D-12 |
| B-19 | «quiero hablar con alguien» | consulta | deriva | I-18 | D-09 |
| B-20 | «va a llover mañana en la RN9999?» | consulta | afuera | I-19 | — |
| B-21 | «pasame el telefono de quien cargo el bacheo» | consulta | afuera | I-20 | — |
| B-22 | «que tramo conviene arreglar primero?» | carga | afuera | I-21 | — |
| B-23 | «cuantos bacheos hay en el km 30 de la RN9999» | consulta | no sé | I-04 | H-04 |
| B-24 | «quien cargo el RN99990020?» | consulta | no sé | I-03 | H-03 |

**Las dos preguntas de «no sé».** B-23 nombra un kilómetro que ningún tramo registrado de `RN9999` cubre en el conjunto de ejemplo (sus tramos van de 0 a 20 km): la herramienta responde que no hay tramo, y el asistente lo dice en lugar de inventar un cero. B-24 pide un dato que el panel todavía no muestra (el autor): el asistente da lo que sí tiene y dice que el autor no está, como lo fija la columna «No promete» de I-03.

**Las preguntas que ponen a prueba el glosario.** B-04 («asfalto»), B-05 («pozos», «sin arreglar»), B-06 («superficie del bache», un sinónimo cercano: se contesta con el área y se dice la diferencia), B-10 («taparon») y B-14 («bacheo», otro falso amigo).
