---
doc_id: <lo fija la etapa 6>
doc_type: case-study
title: El caso de estudio dado de las guías del proyecto de activos viales
version: 0.2.1
status: borrador
origin: ai-assisted
confidence: alta en los formatos, que salen del código de los ejemplos; media en lo rotulado ILUSTRATIVO o PROPUESTA DEL REDACTOR
owner: <responsable del repo de guías>
last_review: 2026-12-10
audience: [desarrollador que recién empieza]
prerequisites: ["Marco-De-Referencia.md"]
sdk_validado: "no aplica: el caso no trae código propio; los formatos remiten a los ejemplos de la guía 1"
traces: [E1, E2, E4, E7, C1, C4, C5, I0, I1, I2, I3, I4, I5, I6, I7]
related: [Marco-De-Referencia.md, Guias/01-Arquitectura-NET-Clean/, Guias/02-Pruebas/, Guias/03-Desarrollo-Tradicional/, Integracion/ID-1-Compromiso-Desde-Cero/]
---

# El caso de estudio dado

Destino: `01-Marco-De-Referencia/Caso-De-Estudio.md` del repo de guías. Versión 1 de los datos del caso: las historias, el diccionario, el catálogo y la matriz de permisos que las guías usan como dato.

<a id="cde-resumen"></a>
## Resumen ejecutivo

La guía 1 construye una aplicación para un organismo vial, pero empieza antes de que el lector sepa escribir una historia de usuario o un diccionario de datos: eso lo enseñan después la guía 3 y algunos capítulos de la propia guía 1. Para no frenar, este documento **da hechas** las piezas que esas guías necesitan como punto de partida: las historias del caso con sus criterios de aceptación, el diccionario de datos v1, el catálogo v1 y la matriz de permisos por nivel de usuario.

Es la «hoja de requisitos» del caso. Cuando un capítulo dice «según el diccionario» o «la historia HC-2», remite aquí. Cuando una guía enseña a producir una de estas piezas, la que se da aquí es el modelo terminado contra el que el lector compara la suya.

**Qué se aprende:** qué tiene que hacer la aplicación del caso (las historias), cómo es cada dato que guarda (el diccionario), qué valores cerrados admite (el catálogo) y quién puede hacer qué (la matriz).
**Qué se necesita:** haber leído el [marco de referencia](Marco-De-Referencia.md#mr-resumen), que define el caso, los escenarios E1 a E7 y los actores.

**Los datos son inventados.** Los códigos, nombres, progresivas y áreas de este documento son ILUSTRATIVOS: no salen del organismo ni del sistema de referencia, y una coincidencia con una ruta real sería casual. Los **formatos**, en cambio, son los que validan los ejemplos de código de la guía 1, y quedan congelados en esta versión 1: si cambiaran, habría que rehacer el código y sus salidas capturadas.

<a id="cde-indice"></a>
## Índice

1. [El problema y los actores](#cde-problema)
2. [Las etapas del caso: I0 a I7](#cde-etapas)
3. [Las historias del caso](#cde-historias)
4. [El diccionario de datos v1](#cde-diccionario)
5. [El catálogo v1](#cde-catalogo)
6. [La matriz nivel × operación](#cde-matriz)
7. [Qué guía enseña cada pieza y cuál la usa](#cde-piezas)
8. [Lo que este documento no decide](#cde-abierto)
9. [Marcas](#cde-marcas)

---

<a id="cde-problema"></a>
## 1. El problema y los actores

No se redefinen aquí. El problema del organismo, el alcance del compromiso y el hilo conducido E1 → E2 están en el [marco, sección 1](Marco-De-Referencia.md#mr-caso); los escenarios, en la [sección 2](Marco-De-Referencia.md#mr-escenarios); los contextos, en la [sección 3](Marco-De-Referencia.md#mr-contextos), y los actores y los niveles de usuario, en la [sección 4](Marco-De-Referencia.md#mr-actores). Los términos tramo, activo, superficie y catálogo están en el [glosario del caso](Marco-De-Referencia.md#mr-glosario).

En una frase: el organismo necesita registrar su red (zonas, rutas y tramos) y los elementos que cuelgan de cada tramo, empezando por el bacheo, con dos tipos de usuario, uno que consulta y otro que carga, y sabiendo siempre quién cargó qué y cuándo.

<a id="cde-etapas"></a>
## 2. Las etapas del caso: I0 a I7

El caso crece en etapas. Qué demuestra cada una y qué unidades de las guías reúne está en el [marco, sección 5](Marco-De-Referencia.md#mr-incrementos); aquí se agrega qué historias cierra cada etapa y qué piezas de este documento usa. Las etapas no llevan horas: las horas son de la ruta de lectura de la práctica profesional supervisada (PPS), no del caso.

| Etapa | Qué demuestra | Historias que cierra | Piezas que usa |
| --- | --- | --- | --- |
| I0 | Del problema a la lista, sin código (E7) | Ninguna: las escribe | Todas, como documento |
| I1 | Esqueleto de punta a punta, sin geometría | Ninguna: trabaja sobre una entidad de ejemplo | — |
| I2 | Porción A: el tramo con superficie (E1) | HC-1, HC-2, HC-3, HC-4 | Diccionario: zona, ruta, tramo; catálogo de superficie |
| I3 | Porción B: el bacheo con catálogo (E2) | HC-5, HC-6 | Diccionario: bacheo; catálogo de tipos y de estado |
| I4 | Porción C: niveles 1 y 2, autor sin suplantación | HC-7, HC-8 | Matriz; diccionario: trazabilidad |
| I5 | Cierre desde cero, en otra computadora (E4) | HC-9 | Todas, en la aceptación |
| I6 | Bloque 1: geometría, mapa, QGIS con autor | HC-10 a HC-14 | Diccionario: tramo, y la fecha, el autor y la baja lógica que la versión 1 todavía no fija ([4.5](#cde-diccionario)); matriz: el nivel 1 no escribe |
| I7 | Bloque 2: tramo incompleto, KMZ en QGIS | Fuera de esta versión | Diccionario: el código que falta |

Las historias de I6 están en la [sección 3.3](#cde-historias-i6). Las de I7 no se dan en esta versión: las guías que las usan llegan después de la guía 2.

<a id="cde-historias"></a>
## 3. Las historias del caso

**Quién las enseña a producir:** la guía 3, en U-N7.3 (T-N7.3.3, la historia, y T-N7.3.4, el criterio de aceptación). **Quién las usa como dato:** la guía 1, que las nombra en una línea y remite a la 3; la guía 2, en U-N5.6, que convierte cada criterio en un caso de prueba; y la integración ID-1, que las cierra en el orden de las etapas.

Cada historia dice quién la pide, qué quiere y para qué, y trae sus criterios con la forma «dado, cuando, entonces». La columna «Estado del código» dice qué ejemplo de la guía 1 ya la cumple, con su salida capturada, y qué está A CONSTRUIR. Los datos de los criterios son los del [conjunto de ejemplo](#cde-datos-ejemplo).

<a id="cde-datos-ejemplo"></a>
### 3.1 El conjunto de datos de ejemplo

Es el mismo que siembran y usan los ejemplos de la guía 1. ILUSTRATIVO.

| Dato | Valores |
| --- | --- |
| Zonas | 1 «Zona Norte»; 2 «Zona Sur» |
| Rutas | `RN9999` «Ruta de ejemplo», zona 1; `RN9998` «Ruta del puerto», zona 1; `RH0001` «Ruta del sur», zona 2 |
| Tramos | `RN99990020`, pavimentada, de 0 a 12,5 km; `RN99990030`, no pavimentada, de 12,5 a 20 km |
| Bacheo | Sobre `RN99990020`, en el km 3,25, de 1,80 m², detectado |

### 3.2 Las historias

**HC-1 · Consultar zonas y rutas** (E1; etapa I2). Como persona de consulta, quiero ver las zonas y las rutas de cada una, para ubicar un tramo antes de cargarlo o de buscarlo.
- Dado el conjunto de ejemplo, cuando pido las rutas de la zona 1, entonces veo `RN9999` y `RN9998`, y no veo `RH0001`.
- Dado cualquier usuario, de consulta o de carga, cuando intenta crear, cambiar o borrar una zona o una ruta, entonces el sistema lo rechaza porque esa operación no existe: en esta versión, zonas y rutas son de sólo lectura para todos y la API no publica su alta, su cambio ni su baja ([matriz](#cde-matriz)).

Estado del código: la consulta de sólo lectura existe en EJ-N2.7, sin API; el endpoint, A CONSTRUIR.

**HC-2 · Dar de alta un tramo con su superficie** (E1, C4; etapa I2). Como persona de carga, quiero registrar un tramo con su código, su superficie y sus progresivas, para que quede en la red y se pueda consultar.
- Dado que la ruta `RN9999` existe y el código `RN99990040` no está usado, cuando doy de alta ese tramo, pavimentado, de 20 a 31,5 km, entonces queda registrado y puedo consultarlo.
- Dado que `RN99990040` ya existe, cuando intento darlo de alta otra vez, entonces el sistema lo rechaza y dice que el código ya existe.
- Dado un código que no respeta el [formato](#cde-tramo), como `RX12`, cuando intento el alta, entonces el sistema lo rechaza y dice cuál es el formato esperado.
- Dada una progresiva de destino igual o menor que la de origen, cuando intento el alta, entonces el sistema la rechaza.
- Dado un pedido al que le falta un dato, o con una superficie que no está en el catálogo, cuando intento el alta, entonces el sistema lo rechaza sin guardar nada.
- Dado un código cuya ruta no existe, como `RN12340010`, cuando intento el alta, entonces el sistema lo rechaza como una regla más del alta, igual que el código repetido.

Estado del código: EJ-N1.12, EJ-N1.13 y EJ-N3.3. Una regla del alta responde 422, y la forma del pedido, 400. La ruta que no existe es una regla más: el caso de uso pregunta, por un puerto de Application, si la ruta existe antes de guardar, y responde 422, igual que el código repetido. La base la rechaza también, como segunda defensa (clave foránea).

**HC-3 · Consultar un tramo y los tramos de una ruta** (E1; etapa I2). Como persona de consulta, quiero ver un tramo y la lista de los tramos de una ruta, para saber qué hay registrado.
- Dado el tramo `RN99990020`, cuando lo pido, entonces veo su identificador, su código, su superficie como palabra del catálogo y sus dos progresivas, y nada más.
- Dado un identificador que no existe, cuando lo pido, entonces el sistema responde que no lo encontró.
- Dada la ruta `RN9999`, cuando pido sus tramos, entonces veo `RN99990020` y `RN99990030`.

Estado del código: EJ-N3.16 cumple los tres (la API publica un contrato propio, no la entidad).

**HC-4 · Modificar un tramo** (E1; etapa I2). Como persona de carga, quiero corregir la superficie o las progresivas de un tramo, para que el registro siga al camino.
- Dado el tramo `RN99990030`, cuando cambio su superficie a pavimentada, entonces la consulta muestra la superficie nueva.
- Dado un cambio que rompe una regla del [diccionario](#cde-tramo), como un destino menor que el origen, cuando lo guardo, entonces el sistema lo rechaza y el tramo queda como estaba.

Estado del código: A CONSTRUIR; el tramo de los ejemplos todavía no tiene una operación de cambio. Corregir el código o la ruta de un tramo es del Bloque 2 (I7) y no entra aquí.

**HC-5 · Dar de alta un bacheo sobre un tramo** (E2; etapa I3). Como persona de carga, quiero registrar un bacheo sobre un tramo que ya existe, con su progresiva y su área, para que quede en el inventario de ese tramo.
- Dado el tramo `RN99990020`, de 0 a 12,5 km, cuando doy de alta un bacheo en el km 3,25 con 1,80 m², entonces queda registrado como detectado y colgado de ese tramo.
- Dada una progresiva fuera del tramo, como el km 13, cuando intento el alta, entonces el sistema la rechaza y dice entre qué progresivas tiene que estar.
- Dada un área de cero o negativa, cuando intento el alta, entonces el sistema la rechaza.
- Dado un tramo que no existe, cuando intento el alta, entonces el sistema la rechaza.

Estado del código: las reglas del bacheo existen en EJ-N2.14, sin API; el caso de uso y el endpoint, A CONSTRUIR.

**HC-6 · Modificar un bacheo** (E2; etapa I3). Como persona de carga, quiero corregir el área de un bacheo y marcarlo reparado, para que el inventario diga su estado.
- Dado el bacheo del conjunto de ejemplo, cuando corrijo su área a 2,10 m², entonces la consulta muestra el área nueva.
- Dado un bacheo detectado, cuando lo marco reparado, entonces su estado pasa a reparado.
- Dado un bacheo ya reparado, cuando intento marcarlo reparado otra vez, entonces el sistema lo rechaza.

Estado del código: las reglas existen en EJ-N2.14; el endpoint, A CONSTRUIR.

**HC-7 · Quien consulta ve todo y no modifica** (E1, E2; etapa I4). Como organismo, quiero que un usuario de consulta pueda leer toda la información y no pueda cambiar nada, ni desde el panel ni llamando a la API, para que los datos sólo los cargue quien tiene ese permiso.
- Dado un usuario de nivel 1, cuando consulta un tramo, entonces lo ve.
- Dado un usuario de nivel 1, cuando intenta dar de alta un tramo o un bacheo por la API, entonces el sistema responde que no tiene permiso.
- Dado un usuario de nivel 1 en el panel, cuando intenta la misma operación, entonces recibe la misma negativa, porque el panel pasa por la API.
- Dado alguien que no se identificó, cuando intenta cualquier operación, entonces el sistema le pide que se identifique.

Estado del código: A CONSTRUIR (U-N3.3 y U-N3.4). Las respuestas esperadas están en la [matriz](#cde-matriz).

**HC-8 · Fecha y autor sin suplantación** (E1, E2; etapa I4). Como organismo, quiero saber quién dio de alta y quién modificó por última vez cada tramo y cada bacheo, y cuándo, sin que nadie pueda registrar a nombre de otro.
- Dado un usuario de carga identificado, cuando da de alta un tramo, entonces el tramo guarda su nombre de cuenta como autor del alta y la fecha del servidor.
- Dado un pedido de alta que trae en el cuerpo otro autor, cuando se guarda, entonces el autor que queda es el de la identidad, no el del cuerpo.
- Dado un tramo modificado, cuando lo consulto con sesión, entonces veo la fecha y el autor de la última modificación; los valores anteriores no se guardan.
- Dado un usuario de carga identificado, cuando da de alta o modifica un bacheo, entonces el bacheo guarda su nombre de cuenta y la fecha del servidor, como el tramo, y un autor que venga en el cuerpo no cuenta.

Estado del código: A CONSTRUIR (U-N2.5 y U-N3.6).

**HC-9 · Levantar el sistema desde cero en otra computadora** (E4; etapa I5). Como tutor, quiero ver el sistema funcionando en una computadora que nunca lo tuvo, sólo con contenedores, para comprobar que no depende de la máquina de nadie.
- Dado un clon limpio del repositorio y una computadora con contenedores y sin datos previos, cuando sigo los pasos del README, entonces la base se crea, se migra y se siembra con el conjunto de ejemplo, sin pasos a mano.
- Dado el sistema recién levantado, cuando consulto las rutas de la zona 1, doy de alta un tramo con su superficie, lo modifico y lo consulto, entonces todo funciona como en HC-1 a HC-4.
- Dado el sistema recién levantado, cuando corro las pruebas de integración, entonces cada escritura (alta y modificación de un tramo y de un bacheo) se prueba contra PostgreSQL con PostGIS real, no contra una base simulada.

Estado del código: A CONSTRUIR (integración ID-1 y su prueba de concepto PdC-1).

<a id="cde-historias-i6"></a>
### 3.3 Las historias de I6: el tramo en el mapa

Son las historias del Bloque 1, la etapa I6: la línea del tramo, el mapa, la edición desde QGIS con autor, la baja lógica y la cuenta de consulta. Se escriben a partir del criterio de cierre de la etapa base del Plan de Trabajo de la PPS; el organismo no las dio, y son ILUSTRATIVAS, como sus datos. **Quién las usa como dato:** la integración ID-3, que las corre criterio por criterio. Los criterios siguen al tramo `RN99990040` de HC-2, que la aplicación da de alta sin línea.

**HC-10 · El tramo con su línea** (E1, E3; etapa I6). Como organismo, quiero que cada tramo pueda tener la línea que recorre en el terreno, para ubicarlo en el mapa y conocer su largo dibujado.
- Dado `RN99990040` recién dado de alta desde la aplicación, cuando se publica la capa de tramos, entonces el tramo existe sin línea, la capa no lo trae y avisa que le falta el dibujo.
- Dado un tramo con su línea, cuando se publica la capa, entonces la línea va en coordenadas geográficas (longitud y latitud, EPSG:4326), con su largo dibujado en metros.

Estado del código: ID-3 cumple los dos. La columna de la línea es la de EJ-N2.10.

**HC-11 · Dibujar la línea desde QGIS, con cuenta propia** (E3; etapa I6). Como técnico, quiero dibujar o corregir la línea de un tramo desde QGIS con mi propia cuenta, para que quede registrado quién la cambió y cuándo.
- Dado `RN99990040` sin línea, cuando el técnico la dibuja desde QGIS y guarda, entonces el tramo guarda la línea, y la consulta con sesión muestra al técnico como autor de la última modificación, con la fecha del servidor.
- Dada una línea que sale de la provincia, cuando el técnico la guarda, entonces la base la rechaza, venga de donde venga, y el tramo conserva la línea anterior.
- Dada la cuenta con que escribe la aplicación, cuando intenta cambiar la línea de un tramo, entonces la base se lo niega: la línea la dibuja el técnico. La aplicación sigue modificando los demás datos del tramo, como en HC-4.

Estado del código: ID-3 cumple los tres, con QGIS sin pantalla. El límite de la provincia es ILUSTRATIVO.

**HC-12 · Ver la red en el mapa** (E1, E3; etapa I6). Como persona de consulta, quiero ver en un mapa los tramos que tienen línea, para ubicar la red sin leer coordenadas.
- Dado `RN99990040` con su línea, cuando abro el mapa del panel con mi cuenta, entonces veo su línea, y al tocarla el sistema reconoce su código.
- Dado un tramo sin línea, cuando abro el mapa, entonces no aparece en él, y la página dice qué tramos no tienen dibujo.
- Dado el mapa sin fondo de calles, cuando se abre, entonces no pide nada a otro servidor. Dado un fondo de calles configurado, entonces su atribución queda a la vista.
- Dado el autor de un tramo, cuando se publica la capa, entonces no va en ella: es un dato personal ([4.5](#cde-diccionario)).

Estado del código: ID-3 cumple todos, sin fondo de calles. El fondo con su atribución no se corrió en ID-3: lo corrió EJ-N9.I.

**HC-13 · Quien consulta ve el mapa y no lo cambia** (E1; etapa I6). Como organismo, quiero que el mapa y la capa publicada se lean con una cuenta que sólo lee, para que publicar la red no abra una puerta para cambiarla.
- Dado un usuario de nivel 1, cuando intenta dar de baja un tramo por la API, entonces el sistema responde que no tiene permiso, como en HC-7.
- Dada la cuenta de consulta de la base, con la que se lee la capa publicada, cuando intenta cambiar un tramo, entonces la base lo rechaza.

Estado del código: el primero, ID-3. El segundo, EJ-N9.5, donde esa cuenta intenta deshacer una baja y la base lo rechaza; en ID-3 la cuenta sólo lee, y su escritura no se prueba.

**HC-14 · Dar de baja un tramo sin perderlo** (E1; etapa I6). Como organismo, quiero que un tramo dado de baja deje de verse en las consultas y en el mapa pero se conserve en la base, para no perder que existió ni quién lo retiró.
- Dado `RN99990040` con su línea, cuando un usuario con permiso de baja lo da de baja, entonces deja de aparecer en las consultas, en la capa publicada y en el mapa.
- Dado ese tramo dado de baja, cuando se lo busca en la base, entonces sigue ahí, con su línea, marcado como dado de baja, con el autor y la fecha de la baja.
- Dado un respaldo tomado después de la baja, cuando se restaura en un sistema limpio, entonces el tramo vuelve dado de baja y sigue fuera de la capa.

Estado del código: ID-3 cumple los tres para el tramo; la baja de un bacheo no la corre. Qué nivel puede dar de baja no lo fija esta versión ([sección 6](#cde-matriz)).

<a id="cde-diccionario"></a>
## 4. El diccionario de datos v1

**Quién lo enseña a producir:** la guía 1, en U-N2.1, enseña a leerlo y a traducirlo a esquema (T-N2.1.4, del diccionario al esquema). Escribir un diccionario desde cero no lo enseña ningún tema: como el catálogo, se da hecho. **Quién lo usa como dato:** la guía 1 desde U-N1.4 (las reglas del tramo), que va antes de U-N2.1, y después U-N2.1, U-N2.4 y U-N3.1; la guía 2, en las pruebas de U-N5.2 y U-N5.3; la integración ID-1.

**Cómo se lee cada fila.** Nombre del dato, tipo, largo o precisión, formato con un ejemplo válido y uno inválido, si es obligatorio y la regla. La última columna dice **dónde lo valida el código** de la guía 1: el dominio (la entidad, al crearse), el caso de uso (el alta), el contrato de la API (la forma del pedido) o la base (una restricción). Una regla que se valida en más de un lugar es a propósito: la base es la segunda defensa para lo que no pasa por la aplicación, como una fila cargada desde QGIS, pero sólo para las reglas que tiene: las que no tiene están en la [sección 8](#cde-abierto).

**Dos reglas que valen para los códigos y los nombres:** se guardan sin espacios al principio ni al final, y los códigos se pasan a mayúsculas antes de validarse (`rn9999` se acepta y se guarda `RN9999`). La superficie no: va con la palabra exacta del catálogo, sin recortarla ni pasarla a mayúsculas, así que `pavimentada` se rechaza (SIN VERIFICAR: sale de leer el código, no de una corrida).

**Precisiones.** Una precisión «9,3» es un número de hasta 9 dígitos, 3 de ellos decimales: en kilómetros, hasta 999.999,999 km, con resolución de un metro. «7,2» es hasta 99.999,99. En el JSON de la API los decimales van con punto (`12.5`).

### 4.1 Zona

| Dato | Tipo | Largo o precisión | Válido / inválido | Obligatorio | Regla | Dónde se valida |
| --- | --- | --- | --- | --- | --- | --- |
| Número | Entero | — | `1` / `0` | Sí | Mayor que cero. Lo da el organismo: el sistema no lo genera. Identifica la zona | Dominio; la base no lo genera |
| Nombre | Texto | Hasta 60 | `Zona Norte` / vacío, o 61 caracteres | Sí | Único entre las zonas | Dominio (obligatorio y largo); la base (único) |

### 4.2 Ruta

| Dato | Tipo | Largo o precisión | Válido / inválido | Obligatorio | Regla | Dónde se valida |
| --- | --- | --- | --- | --- | --- | --- |
| Código | Texto | Exactamente 6 | `RN9999` / `RP9999` (prefijo fuera de la lista), `RN999` (5 caracteres) | Sí | Prefijo `RN`, `RH` o `RI` y cuatro dígitos. Identifica la ruta y no cambia | Dominio; la base (clave) |
| Nombre | Texto | Hasta 100 | `Ruta de ejemplo` / vacío, o 101 caracteres | Sí | — | Dominio; la base (largo) |
| Zona | Entero | — | `1` / `0` | Sí | El número de una zona que existe. Una zona con rutas no se puede borrar | Dominio (mayor que cero); la base (clave foránea) |

### 4.3 Tramo

<a id="cde-tramo"></a>

| Dato | Tipo | Largo o precisión | Válido / inválido | Obligatorio | Regla | Dónde se valida |
| --- | --- | --- | --- | --- | --- | --- |
| Identificador | Identificador único (GUID) | — | lo genera el sistema / — | Sí | Lo asigna el sistema al crear el tramo; quien carga no lo informa | Dominio |
| Código | Texto | Exactamente 10 | `RN99990020` / `RX12`, `RN9999002` (9 caracteres) | En el alta desde la aplicación, sí; en el tramo, no | Los 6 primeros caracteres son el código de su ruta y los 4 últimos, dígitos de orden. No se repite. Un tramo sin código está **incompleto**: sólo puede llegar desde QGIS (I7) | Dominio (formato); caso de uso (obligatorio en el alta y no repetido); la base (único) |
| Ruta del tramo | Texto | Exactamente 6 | `RN9999` (sale de `RN99990020`) / `RN1234`, si esa ruta no existe | No: falta si el tramo está incompleto | No se carga aparte: son los 6 primeros caracteres del código. La ruta tiene que existir | Caso de uso (422, HC-2); la base (clave foránea), segunda defensa |
| Superficie | Catálogo | — | `Pavimentada` / `Ripio` | Sí | Un valor del [catálogo de superficie](#cde-cat-superficie). En la API va la palabra; en la base, su número | Contrato de la API (400); dominio; la base (restricción de valores) |
| Progresiva de origen | Decimal, en km | 9,3 | `0` o `12.5` / `-0.5` | Sí | No negativa | Contrato (obligatoria); dominio |
| Progresiva de destino | Decimal, en km | 9,3 | `12.5` con origen `0` / `12.5` con origen `12.5` | Sí | Mayor que la de origen | Contrato (obligatoria); dominio |
| Longitud | Decimal, en km | — | `12.5` para 0 a 12,5 / — | No se carga | Se calcula: destino menos origen | Dominio |

El orden de los tramos de una ruta va de 10 en 10 en los ejemplos (`0020`, `0030`, `0040`): es costumbre del conjunto de ejemplo, no una regla, y el código no la exige.

### 4.4 Bacheo (el primer tipo de activo)

| Dato | Tipo | Largo o precisión | Válido / inválido | Obligatorio | Regla | Dónde se valida |
| --- | --- | --- | --- | --- | --- | --- |
| Identificador | Identificador único (GUID) | — | lo genera el sistema / — | Sí | Lo asigna el sistema al crear el bacheo | Dominio |
| Tramo | Identificador del tramo | — | el de `RN99990020` / uno que no existe | Sí | El tramo tiene que existir. Un tramo con bacheos no se puede borrar | La base (clave foránea). Comprobarlo en el alta: A CONSTRUIR (HC-5) |
| Progresiva | Decimal, en km | 9,3 | `3.25` en `RN99990020` / `13` en el mismo tramo | Sí | Entre la progresiva de origen y la de destino del tramo, ambas incluidas | Dominio |
| Área | Decimal, en m² | 7,2 | `1.80` / `0` | Sí | Mayor que cero, al crear y al corregir | Dominio |
| Estado | Catálogo | — | `Detectado` / `Arreglado` | Sí | Un valor del [catálogo de estado](#cde-cat-estado). Nace detectado; uno reparado no se marca reparado otra vez | Dominio. La base no restringe sus valores, a diferencia de la superficie |

### 4.5 Lo que el diccionario v1 todavía no fija

Estos datos los pide el compromiso, pero ningún ejemplo de código los tiene todavía. Se dan su tipo y su regla; el nombre de la columna y su formato los fija el capítulo que los construye, y entran al diccionario en su versión siguiente.

| Dato | De qué | Tipo | Regla | Lo construye |
| --- | --- | --- | --- | --- |
| Fecha de alta y de última modificación | Tramo y bacheo | Fecha y hora | La pone el servidor, nunca quien carga | U-N2.5 (HC-8) |
| Autor del alta y de la última modificación | Tramo y bacheo | Texto: el nombre de la cuenta | Sale de la identidad, nunca del cuerpo del pedido. Es un dato personal: no va en las capas publicadas y sólo se muestra con sesión. No se guardan los valores anteriores | U-N2.5 y U-N3.6 (HC-8) |
| Baja lógica | Tramo y bacheo | Sí o no | Lo dado de baja desaparece de las consultas y del mapa, pero queda en la base | U-N2.5 (I6) |
| Lado, condición y observaciones | Todo activo | — | Son parte del patrón común de los activos del sistema de referencia. Sin tipo ni regla en esta versión | Fuera de la guía 1 |

<a id="cde-catalogo"></a>
## 5. El catálogo v1

**Quién lo enseña a producir:** ninguna guía. Elegir los tipos de activo es trabajo de relevamiento con el organismo: en el Plan de Trabajo de la PPS, el catálogo v1 es un entregable de la primera tarea y lo valida el organismo en el primer encuentro. **Quién lo usa como dato:** la guía 1, en U-N2.4, que lo carga como semilla dentro de las migraciones, y en E2; la guía 2, en las pruebas de E2.

Un catálogo es una lista cerrada de valores, cada uno con un código estable que no cambia aunque cambie el nombre que se muestra. Fuera de la lista, el dato se rechaza.

### 5.1 Tipos de activo

El Plan de Trabajo de la PPS fija seis tipos, en este orden, y si no entran todos, salen los últimos. El sistema de referencia distingue 17 tipos: los cuatro primeros de la lista están entre ellos con el mismo nombre, y la alcantarilla y la defensa no. Lo que el Plan no elige queda para etapas posteriores del organismo.

| Orden | Tipo | Código | Naturaleza | En el caso |
| --- | --- | --- | --- | --- |
| 1 | Bacheo o daño de pavimento | 1 | Puntual | Compromiso (I3): el único que ya tiene código en los ejemplos (el bacheo del [diccionario, 4.4](#cde-diccionario)) |
| 2 | Señal horizontal | 2 | Lineal | Bloque 1 |
| 3 | Señal vertical | 3 | Puntual | Bloque 2 |
| 4 | Banquina | 4 | Lineal | Bloque 2 |
| 5 | Alcantarilla | 5 | SIN VERIFICAR | Bloque 2 |
| 6 | Defensa | 6 | SIN VERIFICAR | Bloque 2 |

Los códigos son ILUSTRATIVOS y empiezan en 1, como los de los otros catálogos, porque en los ejemplos el 0 quiere decir «nadie lo eligió». La naturaleza de los cuatro primeros es la que tienen esos tipos en el sistema de referencia; la alcantarilla y la defensa no tienen un tipo con ese nombre allí. Los más cercanos son «drenaje transversal», puntual, y «dispositivo de seguridad», lineal: PROPUESTA DEL REDACTOR, SIN VERIFICAR. Su naturaleza la decide el catálogo del organismo.

**Atención con «bacheo».** En el caso, el bacheo es un elemento del inventario: un daño de pavimento registrado sobre un tramo. No es una observación de una recorrida ni una tarea de reparación. La palabra se parece, pero el dato es otro.

### 5.2 Valores de los catálogos del caso

<a id="cde-cat-superficie"></a>
**Superficie del tramo** (contexto C4):

| Código | Palabra en la API | Qué es |
| --- | --- | --- |
| 1 | `Pavimentada` | Tramo con calzada pavimentada |
| 2 | `NoPavimentada` | Tramo sin pavimentar |

<a id="cde-cat-estado"></a>
**Estado del bacheo:**

| Código | Nombre | Qué es |
| --- | --- | --- |
| 1 | `Detectado` | Registrado, sin reparar |
| 2 | `Reparado` | Registrado como reparado |

Los dos catálogos son ILUSTRATIVOS en sus valores: el organismo no dio todavía los suyos. Sus códigos son los que guardan los ejemplos, y cambiarlos cambia la migración.

<a id="cde-matriz"></a>
## 6. La matriz nivel × operación

**Quién la enseña a producir:** la guía 1, en U-N3.4 (T-N3.4.3, los niveles como políticas). **Quién la usa como dato:** la guía 1, en U-N3.4, que convierte cada fila en una política y la prueba; la guía 2, en U-N5.3, que prueba cada celda con su respuesta; la integración ID-1.

Los niveles son acumulativos: el 2 puede todo lo del 1. El compromiso construye los niveles 1 y 2. La matriz vale igual para el panel y para la API, porque el panel pasa por la API. «Sí» es una respuesta correcta de la operación (200 al leer, 201 al crear); 403 es «identificado, sin permiso»; 401, «no identificado». «No existe» quiere decir que la API no publica esa operación en esta versión: no hay política que probar, y el verbo responde 405 si la dirección existe para leer (como el `DELETE` sobre un tramo en EJ-N3.3); si ni la dirección existe, 404. Lo fija el capítulo que construye el endpoint de consulta.

| Operación | Nivel 1 · Consulta | Nivel 2 · Carga | Sin identificar | Historia |
| --- | --- | --- | --- | --- |
| Consultar zonas y rutas | Sí (200) | Sí (200) | 401 | HC-1 |
| Crear, cambiar o borrar una zona o una ruta | No existe (405) | No existe (405) | SIN VERIFICAR | HC-1 |
| Consultar un tramo o los tramos de una ruta | Sí (200) | Sí (200) | 401 | HC-3 |
| Dar de alta un tramo | 403 | Sí (201) | 401 | HC-2, HC-7 |
| Modificar un tramo | 403 | Sí | 401 | HC-4 |
| Consultar un bacheo | Sí (200) | Sí (200) | 401 | HC-5 |
| Dar de alta un bacheo | 403 | Sí (201) | 401 | HC-5, HC-7 |
| Modificar un bacheo | 403 | Sí | 401 | HC-6 |

**Lo que la matriz no cubre en esta versión:**
- El **técnico QGIS** trabaja desde QGIS contra la base, no por la API: da de alta tramos y corrige su geometría, su ruta y su código, y nada más. La ruta y el código son los únicos datos con dos vías: también los corrige el nivel 2, desde el panel. Las dos cosas entran en los Bloques 1 y 2.
- El **alta, el cambio y la baja de zonas y rutas** quedan en ampliación: por eso su fila dice «No existe».
- El **nivel 3** (analista de priorización) está previsto sin funciones propias, y el **nivel 4** (administrador) se crea en el primer arranque, por datos iniciales: ninguno tiene filas aquí.
- Quién puede hacer una **baja lógica** no lo fija esta versión (I6).
- Si una modificación correcta responde 200 o 204 lo fija el capítulo que construye su endpoint (U-N3.1).

<a id="cde-piezas"></a>
## 7. Qué guía enseña cada pieza y cuál la usa

| Pieza | La enseña a producir | La usa como dato |
| --- | --- | --- |
| Historias HC-1 a HC-9 | Guía 3: U-N7.3 (T-N7.3.3 y T-N7.3.4) | Guía 1 (U-N1.5, U-N3.1, U-N3.4); guía 2 (U-N5.6); ID-1 |
| Diccionario v1 | Guía 1: U-N2.1 enseña a traducirlo a esquema (T-N2.1.4); escribirlo desde cero, ningún tema | Guía 1 (U-N1.4, U-N2.1, U-N2.4, U-N3.1); guía 2 (U-N5.2, U-N5.3); ID-1 |
| Catálogo v1 | Ninguna: es un dato del organismo | Guía 1 (U-N2.4); guía 2 (pruebas de E2); ID-1 |
| Matriz nivel × operación | Guía 1: U-N3.4 (T-N3.4.3) | Guía 1 (U-N3.4, U-N3.6); guía 2 (U-N5.3); ID-1 |
| Etapas I0 a I7 | — (las define el [marco](Marco-De-Referencia.md#mr-incrementos)) | Todas las guías, para ubicar cada capítulo |

Cuando la guía 3 enseña a escribir historias, el lector escribe las suyas y las compara con las de aquí; cuando U-N2.1 enseña a traducir el diccionario a esquema, compara su esquema con el de los ejemplos. Si lo suyo es distinto y mejor, este documento no cambia: el código de las guías está escrito contra esta versión.

<a id="cde-abierto"></a>
## 8. Lo que este documento no decide

- **La regla de codificación del organismo.** El Plan de Trabajo de la PPS deja la regla de codificación como un entregable del relevamiento y, para el alta desde QGIS, pide sólo un código «único en la ruta», elegido de una lista de rutas. Este caso fija una regla más estricta, con la ruta dentro del código. Las dos dicen lo mismo sobre la unicidad: como el código lleva la ruta adentro, que no se repita en todo el sistema es lo mismo que no se repita en su ruta, siempre que la ruta del tramo sea la de su código (ver el punto siguiente). Si el organismo fija otra regla, cambia esta versión y, con ella, el código.
- **Las reglas que no viven en la base.** El Plan de Trabajo de la PPS pide que las reglas del dato vivan en la base, porque QGIS escribe directo en ella. En esta versión la base comprueba que el código del tramo no se repita, que la superficie esté en el catálogo, que la ruta y la zona existan, los largos y que el nombre de la zona no se repita. No comprueba el formato del código, que la ruta del tramo sean los 6 primeros caracteres de su código (lo completa la aplicación al guardar), las progresivas del tramo, ni el área, la progresiva o el estado del bacheo. Una fila cargada desde QGIS con el código `RN99990050` y la ruta `RH0001` entra, y entonces la equivalencia del punto anterior deja de valer. Es un límite de la v1: llevar esas reglas a la base lo decide el capítulo que integra QGIS (Bloques 1 y 2).
- **El significado de los prefijos `RH` y `RI`.** Se toman del sistema de referencia, donde nombran rutas regionales; el caso no les da otro sentido.
- **El número de zona como texto.** El sistema de referencia numera sus zonas con dos caracteres (`01`, `02`); el caso usa un entero.
- **Qué hace la base con un número que excede la precisión** (por ejemplo, una progresiva de siete cifras enteras o con cuatro decimales): ningún ejemplo lo corrió. SIN VERIFICAR.
- **Las historias de los Bloques 1 y 2** (I6 e I7): geometría, baja lógica, el tramo incompleto y la corrección del código.

<a id="cde-marcas"></a>
## 9. Marcas

- **ILUSTRATIVO:** dato inventado, que no sale del organismo ni de una ejecución. Todos los valores de ejemplo de este documento lo son.
- **A CONSTRUIR:** lo produce un capítulo o una integración que todavía no se escribió.
- **SIN VERIFICAR:** no se pudo comprobar.
- **Congelado:** los formatos de las secciones 4 y 5 son los del código de los ejemplos de la guía 1 en esta versión. Cambiarlos obliga a rehacer ese código, sus migraciones y sus salidas capturadas.

## Control de cambios

| Versión | Fecha | Quién | Cambio |
| --- | --- | --- | --- |
| 0.1 | 2026-12-09 | Constructora del caso | Versión inicial: historias HC-1 a HC-9, diccionario v1 congelado con los formatos del código, catálogo v1 y matriz nivel × operación |
| 0.2 | 2026-12-09 | Aplicador del caso | Tras la refutación: la ruta inexistente se rechaza en el caso de uso (422); zonas y rutas sin alta, cambio ni baja en la API; HC-3, HC-8 y HC-9 completas; quién enseña el diccionario; la normalización no toca la superficie; reglas que no viven en la base; candidatos para alcantarilla y defensa; ruta y código con dos vías |
| 0.2.1 | 2026-12-10 | Escritor de la parte del caso de ID-3 | La etapa I6 cierra HC-10 a HC-14 (sección 2); nueva sección 3.3, con las historias de I6, ILUSTRATIVAS: la línea del tramo, el mapa, la edición desde QGIS con autor, la cuenta de consulta y la baja lógica. Sin cambios en el diccionario, el catálogo ni la matriz |
