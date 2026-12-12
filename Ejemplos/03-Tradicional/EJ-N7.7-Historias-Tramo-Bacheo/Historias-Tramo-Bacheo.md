# Historias del tramo y del bacheo (EJ-N7.7)

Las nueve historias del caso de estudio, HC-1 a HC-9, escritas con los campos de la plantilla de historia de usuario de la guía 3. Cada historia trae primero su texto, copiado palabra por palabra de `Caso-De-Estudio.md` (sección 3.2), y después la ficha con los campos de la plantilla.

**Los datos son ILUSTRATIVO:** zonas, rutas, códigos de tramo, progresivas y áreas son inventados; salen del conjunto de ejemplo del caso (sección 3.1), no del organismo.

## Índice

- [Cómo se lee cada historia](#cómo-se-lee-cada-historia)
- [Las épicas y sus historias](#las-épicas-y-sus-historias)
- [HC-1 · Consultar zonas y rutas](#hc-1)
- [HC-2 · Dar de alta un tramo con su superficie](#hc-2)
- [HC-3 · Consultar un tramo y los tramos de una ruta](#hc-3)
- [HC-4 · Modificar un tramo](#hc-4)
- [HC-5 · Dar de alta un bacheo sobre un tramo](#hc-5)
- [HC-6 · Modificar un bacheo](#hc-6)
- [HC-7 · Quien consulta ve todo y no modifica](#hc-7)
- [HC-8 · Fecha y autor sin suplantación](#hc-8)
- [HC-9 · Levantar el sistema desde cero en otra computadora](#hc-9)

## Cómo se lee cada historia

- **El texto de la historia** es el del caso, sin cambios: la línea «Como…, quiero…, para…» y sus criterios «dado, cuando, entonces». Lo único que no se copia son los enlaces internos del caso (formato, diccionario, matriz): queda la palabra, sin el enlace. Tampoco se copia la línea «Estado del código» del caso, que dice qué ejemplo de la guía 1 ya la cumple: no es un campo de la historia.
- **El criterio pertenece a la historia.** Se numera por su lugar: HC-2.3 es el tercer «dado, cuando, entonces» de HC-2. Es el `CA-3` de la plantilla, con el número que ya usa la guía 2 (EJ-N5.9). Un criterio no se cambia para que algo pase.
- **La ficha** tiene los campos de la plantilla. Los que enseña el capítulo 3 (T-N7.3.3 y T-N7.3.4) están completos; los de capítulos posteriores dicen en qué capítulo se completan.
- **El escenario, el contexto y la etapa** son los del marco de referencia y del caso: E1 es el tramo con superficie, E2 el bacheo y E4 el arranque desde cero; C4, el contexto que lleva HC-2; I2 a I5, las etapas en que cada historia se cierra.

## Las épicas y sus historias

Una épica es una capacidad del producto que no cabe en un período. No toda historia cuelga de una épica: una regla que vale para toda escritura, o un entregable de operación, no es una capacidad del producto.

| Épica | Historias |
| --- | --- |
| Red vial e inventario: el objetivo de producto 1 del Plan de Trabajo de la PPS, «Zonas y rutas como datos iniciales, tramos con tipo de superficie y los seis tipos prioritarios en el orden del organismo» | HC-1 a HC-4 (tramo con superficie, E1) y HC-5 y HC-6 (bacheo, el primer tipo de activo, E2) |
| Ninguna: regla de permisos que vale para toda escritura | HC-7 |
| Ninguna: requisito transversal, el objetivo de producto 2 del Plan de Trabajo, «Fecha y autor automáticos de toda escritura» | HC-8 |
| Ninguna: entregable de operación, parte del objetivo de producto 5 del Plan de Trabajo, «Contenedores, respaldo y restauración probados» | HC-9 |

```mermaid
flowchart LR
  EP1["Épica: red vial e inventario"] --> HC1[HC-1] & HC2[HC-2] & HC3[HC-3] & HC4[HC-4] & HC5[HC-5] & HC6[HC-6]
  TR["Sin épica: valen para toda escritura"] --> HC7[HC-7] & HC8[HC-8]
  OP["Sin épica: operación"] --> HC9[HC-9]
```

<a id="hc-1"></a>
## HC-1 · Consultar zonas y rutas

**HC-1 · Consultar zonas y rutas** (E1; etapa I2). Como persona de consulta, quiero ver las zonas y las rutas de cada una, para ubicar un tramo antes de cargarlo o de buscarlo.
- Dado el conjunto de ejemplo, cuando pido las rutas de la zona 1, entonces veo `RN9999` y `RN9998`, y no veo `RH0001`.
- Dado cualquier usuario, de consulta o de carga, cuando intenta crear, cambiar o borrar una zona o una ruta, entonces el sistema lo rechaza porque esa operación no existe: en esta versión, zonas y rutas son de sólo lectura para todos y la API no publica su alta, su cambio ni su baja (matriz).

| Campo de la plantilla | HC-1 |
| --- | --- |
| Id y título | HC-1 · Consultar zonas y rutas |
| Épica | Red vial e inventario (objetivo de producto 1 del Plan de Trabajo) |
| Escenario, contexto y etapa | E1; etapa I2 |
| Rol | persona de consulta |
| Acción («quiero…») | ver las zonas y las rutas de cada una |
| Beneficio («para…») | ubicar un tramo antes de cargarlo o de buscarlo |
| Criterios «dado, cuando, entonces» | HC-1.1, HC-1.2, en el orden del texto de arriba (2 criterios) |
| Tareas por capa | se completa en el capítulo 4 |
| Lugar en el backlog | se completa en el capítulo 5 |
| Refinamiento | se completa en el capítulo 5 |
| Casos que demuestran cada criterio | se completa en el capítulo 8 |
| Estado frente al terminado | se completa en el capítulo 8 |

<a id="hc-2"></a>
## HC-2 · Dar de alta un tramo con su superficie

**HC-2 · Dar de alta un tramo con su superficie** (E1, C4; etapa I2). Como persona de carga, quiero registrar un tramo con su código, su superficie y sus progresivas, para que quede en la red y se pueda consultar.
- Dado que la ruta `RN9999` existe y el código `RN99990040` no está usado, cuando doy de alta ese tramo, pavimentado, de 20 a 31,5 km, entonces queda registrado y puedo consultarlo.
- Dado que `RN99990040` ya existe, cuando intento darlo de alta otra vez, entonces el sistema lo rechaza y dice que el código ya existe.
- Dado un código que no respeta el formato, como `RX12`, cuando intento el alta, entonces el sistema lo rechaza y dice cuál es el formato esperado.
- Dada una progresiva de destino igual o menor que la de origen, cuando intento el alta, entonces el sistema la rechaza.
- Dado un pedido al que le falta un dato, o con una superficie que no está en el catálogo, cuando intento el alta, entonces el sistema lo rechaza sin guardar nada.
- Dado un código cuya ruta no existe, como `RN12340010`, cuando intento el alta, entonces el sistema lo rechaza como una regla más del alta, igual que el código repetido.

| Campo de la plantilla | HC-2 |
| --- | --- |
| Id y título | HC-2 · Dar de alta un tramo con su superficie |
| Épica | Red vial e inventario (objetivo de producto 1 del Plan de Trabajo) |
| Escenario, contexto y etapa | E1, C4; etapa I2 |
| Rol | persona de carga |
| Acción («quiero…») | registrar un tramo con su código, su superficie y sus progresivas |
| Beneficio («para…») | que quede en la red y se pueda consultar |
| Criterios «dado, cuando, entonces» | HC-2.1, HC-2.2, HC-2.3, HC-2.4, HC-2.5, HC-2.6, en el orden del texto de arriba (6 criterios) |
| Tareas por capa | se completa en el capítulo 4 |
| Lugar en el backlog | se completa en el capítulo 5 |
| Refinamiento | se completa en el capítulo 5 |
| Casos que demuestran cada criterio | se completa en el capítulo 8 |
| Estado frente al terminado | se completa en el capítulo 8 |

<a id="hc-3"></a>
## HC-3 · Consultar un tramo y los tramos de una ruta

**HC-3 · Consultar un tramo y los tramos de una ruta** (E1; etapa I2). Como persona de consulta, quiero ver un tramo y la lista de los tramos de una ruta, para saber qué hay registrado.
- Dado el tramo `RN99990020`, cuando lo pido, entonces veo su identificador, su código, su superficie como palabra del catálogo y sus dos progresivas, y nada más.
- Dado un identificador que no existe, cuando lo pido, entonces el sistema responde que no lo encontró.
- Dada la ruta `RN9999`, cuando pido sus tramos, entonces veo `RN99990020` y `RN99990030`.

| Campo de la plantilla | HC-3 |
| --- | --- |
| Id y título | HC-3 · Consultar un tramo y los tramos de una ruta |
| Épica | Red vial e inventario (objetivo de producto 1 del Plan de Trabajo) |
| Escenario, contexto y etapa | E1; etapa I2 |
| Rol | persona de consulta |
| Acción («quiero…») | ver un tramo y la lista de los tramos de una ruta |
| Beneficio («para…») | saber qué hay registrado |
| Criterios «dado, cuando, entonces» | HC-3.1, HC-3.2, HC-3.3, en el orden del texto de arriba (3 criterios) |
| Tareas por capa | se completa en el capítulo 4 |
| Lugar en el backlog | se completa en el capítulo 5 |
| Refinamiento | se completa en el capítulo 5 |
| Casos que demuestran cada criterio | se completa en el capítulo 8 |
| Estado frente al terminado | se completa en el capítulo 8 |

<a id="hc-4"></a>
## HC-4 · Modificar un tramo

**HC-4 · Modificar un tramo** (E1; etapa I2). Como persona de carga, quiero corregir la superficie o las progresivas de un tramo, para que el registro siga al camino.
- Dado el tramo `RN99990030`, cuando cambio su superficie a pavimentada, entonces la consulta muestra la superficie nueva.
- Dado un cambio que rompe una regla del diccionario, como un destino menor que el origen, cuando lo guardo, entonces el sistema lo rechaza y el tramo queda como estaba.

| Campo de la plantilla | HC-4 |
| --- | --- |
| Id y título | HC-4 · Modificar un tramo |
| Épica | Red vial e inventario (objetivo de producto 1 del Plan de Trabajo) |
| Escenario, contexto y etapa | E1; etapa I2 |
| Rol | persona de carga |
| Acción («quiero…») | corregir la superficie o las progresivas de un tramo |
| Beneficio («para…») | que el registro siga al camino |
| Criterios «dado, cuando, entonces» | HC-4.1, HC-4.2, en el orden del texto de arriba (2 criterios) |
| Tareas por capa | se completa en el capítulo 4 |
| Lugar en el backlog | se completa en el capítulo 5 |
| Refinamiento | se completa en el capítulo 5 |
| Casos que demuestran cada criterio | se completa en el capítulo 8 |
| Estado frente al terminado | se completa en el capítulo 8 |

<a id="hc-5"></a>
## HC-5 · Dar de alta un bacheo sobre un tramo

**HC-5 · Dar de alta un bacheo sobre un tramo** (E2; etapa I3). Como persona de carga, quiero registrar un bacheo sobre un tramo que ya existe, con su progresiva y su área, para que quede en el inventario de ese tramo.
- Dado el tramo `RN99990020`, de 0 a 12,5 km, cuando doy de alta un bacheo en el km 3,25 con 1,80 m², entonces queda registrado como detectado y colgado de ese tramo.
- Dada una progresiva fuera del tramo, como el km 13, cuando intento el alta, entonces el sistema la rechaza y dice entre qué progresivas tiene que estar.
- Dada un área de cero o negativa, cuando intento el alta, entonces el sistema la rechaza.
- Dado un tramo que no existe, cuando intento el alta, entonces el sistema la rechaza.

| Campo de la plantilla | HC-5 |
| --- | --- |
| Id y título | HC-5 · Dar de alta un bacheo sobre un tramo |
| Épica | Red vial e inventario (objetivo de producto 1 del Plan de Trabajo) |
| Escenario, contexto y etapa | E2; etapa I3 |
| Rol | persona de carga |
| Acción («quiero…») | registrar un bacheo sobre un tramo que ya existe, con su progresiva y su área |
| Beneficio («para…») | que quede en el inventario de ese tramo |
| Criterios «dado, cuando, entonces» | HC-5.1, HC-5.2, HC-5.3, HC-5.4, en el orden del texto de arriba (4 criterios) |
| Tareas por capa | se completa en el capítulo 4 |
| Lugar en el backlog | se completa en el capítulo 5 |
| Refinamiento | se completa en el capítulo 5 |
| Casos que demuestran cada criterio | se completa en el capítulo 8 |
| Estado frente al terminado | se completa en el capítulo 8 |

<a id="hc-6"></a>
## HC-6 · Modificar un bacheo

**HC-6 · Modificar un bacheo** (E2; etapa I3). Como persona de carga, quiero corregir el área de un bacheo y marcarlo reparado, para que el inventario diga su estado.
- Dado el bacheo del conjunto de ejemplo, cuando corrijo su área a 2,10 m², entonces la consulta muestra el área nueva.
- Dado un bacheo detectado, cuando lo marco reparado, entonces su estado pasa a reparado.
- Dado un bacheo ya reparado, cuando intento marcarlo reparado otra vez, entonces el sistema lo rechaza.

| Campo de la plantilla | HC-6 |
| --- | --- |
| Id y título | HC-6 · Modificar un bacheo |
| Épica | Red vial e inventario (objetivo de producto 1 del Plan de Trabajo) |
| Escenario, contexto y etapa | E2; etapa I3 |
| Rol | persona de carga |
| Acción («quiero…») | corregir el área de un bacheo y marcarlo reparado |
| Beneficio («para…») | que el inventario diga su estado |
| Criterios «dado, cuando, entonces» | HC-6.1, HC-6.2, HC-6.3, en el orden del texto de arriba (3 criterios) |
| Tareas por capa | se completa en el capítulo 4 |
| Lugar en el backlog | se completa en el capítulo 5 |
| Refinamiento | se completa en el capítulo 5 |
| Casos que demuestran cada criterio | se completa en el capítulo 8 |
| Estado frente al terminado | se completa en el capítulo 8 |

<a id="hc-7"></a>
## HC-7 · Quien consulta ve todo y no modifica

**HC-7 · Quien consulta ve todo y no modifica** (E1, E2; etapa I4). Como organismo, quiero que un usuario de consulta pueda leer toda la información y no pueda cambiar nada, ni desde el panel ni llamando a la API, para que los datos sólo los cargue quien tiene ese permiso.
- Dado un usuario de nivel 1, cuando consulta un tramo, entonces lo ve.
- Dado un usuario de nivel 1, cuando intenta dar de alta un tramo o un bacheo por la API, entonces el sistema responde que no tiene permiso.
- Dado un usuario de nivel 1 en el panel, cuando intenta la misma operación, entonces recibe la misma negativa, porque el panel pasa por la API.
- Dado alguien que no se identificó, cuando intenta cualquier operación, entonces el sistema le pide que se identifique.

| Campo de la plantilla | HC-7 |
| --- | --- |
| Id y título | HC-7 · Quien consulta ve todo y no modifica |
| Épica | Ninguna: regla de permisos que vale para toda escritura |
| Escenario, contexto y etapa | E1, E2; etapa I4 |
| Rol | organismo |
| Acción («quiero…») | que un usuario de consulta pueda leer toda la información y no pueda cambiar nada, ni desde el panel ni llamando a la API |
| Beneficio («para…») | que los datos sólo los cargue quien tiene ese permiso |
| Criterios «dado, cuando, entonces» | HC-7.1, HC-7.2, HC-7.3, HC-7.4, en el orden del texto de arriba (4 criterios) |
| Tareas por capa | se completa en el capítulo 4 |
| Lugar en el backlog | se completa en el capítulo 5 |
| Refinamiento | se completa en el capítulo 5 |
| Casos que demuestran cada criterio | se completa en el capítulo 8 |
| Estado frente al terminado | se completa en el capítulo 8 |

<a id="hc-8"></a>
## HC-8 · Fecha y autor sin suplantación

**HC-8 · Fecha y autor sin suplantación** (E1, E2; etapa I4). Como organismo, quiero saber quién dio de alta y quién modificó por última vez cada tramo y cada bacheo, y cuándo, sin que nadie pueda registrar a nombre de otro.
- Dado un usuario de carga identificado, cuando da de alta un tramo, entonces el tramo guarda su nombre de cuenta como autor del alta y la fecha del servidor.
- Dado un pedido de alta que trae en el cuerpo otro autor, cuando se guarda, entonces el autor que queda es el de la identidad, no el del cuerpo.
- Dado un tramo modificado, cuando lo consulto con sesión, entonces veo la fecha y el autor de la última modificación; los valores anteriores no se guardan.
- Dado un usuario de carga identificado, cuando da de alta o modifica un bacheo, entonces el bacheo guarda su nombre de cuenta y la fecha del servidor, como el tramo, y un autor que venga en el cuerpo no cuenta.

| Campo de la plantilla | HC-8 |
| --- | --- |
| Id y título | HC-8 · Fecha y autor sin suplantación |
| Épica | Ninguna: requisito transversal (objetivo de producto 2 del Plan de Trabajo) |
| Escenario, contexto y etapa | E1, E2; etapa I4 |
| Rol | organismo |
| Acción («quiero…») | saber quién dio de alta y quién modificó por última vez cada tramo y cada bacheo, y cuándo, sin que nadie pueda registrar a nombre de otro |
| Beneficio («para…») | la historia no lo escribe: no tiene la parte «para…» (ver la nota de HC-8) |
| Criterios «dado, cuando, entonces» | HC-8.1, HC-8.2, HC-8.3, HC-8.4, en el orden del texto de arriba (4 criterios) |
| Tareas por capa | se completa en el capítulo 4 |
| Lugar en el backlog | se completa en el capítulo 5 |
| Refinamiento | se completa en el capítulo 5 |
| Casos que demuestran cada criterio | se completa en el capítulo 8 |
| Estado frente al terminado | se completa en el capítulo 8 |

**Nota de HC-8.** La historia, tal como la da el caso, no tiene la parte «para…»: lo que sigue a «quiero…» («sin que nadie pueda registrar a nombre de otro») es una condición, no el beneficio. Aquí no se completa, porque el texto se copia sin cambios. Es un buen ejercicio del capítulo 3: ¿qué gana el organismo con saber quién cargó qué y cuándo? Quien la reescriba compara su versión con esta y deja la del caso como está.

<a id="hc-9"></a>
## HC-9 · Levantar el sistema desde cero en otra computadora

**HC-9 · Levantar el sistema desde cero en otra computadora** (E4; etapa I5). Como tutor, quiero ver el sistema funcionando en una computadora que nunca lo tuvo, sólo con contenedores, para comprobar que no depende de la máquina de nadie.
- Dado un clon limpio del repositorio y una computadora con contenedores y sin datos previos, cuando sigo los pasos del README, entonces la base se crea, se migra y se siembra con el conjunto de ejemplo, sin pasos a mano.
- Dado el sistema recién levantado, cuando consulto las rutas de la zona 1, doy de alta un tramo con su superficie, lo modifico y lo consulto, entonces todo funciona como en HC-1 a HC-4.
- Dado el sistema recién levantado, cuando corro las pruebas de integración, entonces cada escritura (alta y modificación de un tramo y de un bacheo) se prueba contra PostgreSQL con PostGIS real, no contra una base simulada.

| Campo de la plantilla | HC-9 |
| --- | --- |
| Id y título | HC-9 · Levantar el sistema desde cero en otra computadora |
| Épica | Ninguna: entregable de operación (objetivo de producto 5 del Plan de Trabajo) |
| Escenario, contexto y etapa | E4; etapa I5 |
| Rol | tutor |
| Acción («quiero…») | ver el sistema funcionando en una computadora que nunca lo tuvo, sólo con contenedores |
| Beneficio («para…») | comprobar que no depende de la máquina de nadie |
| Criterios «dado, cuando, entonces» | HC-9.1, HC-9.2, HC-9.3, en el orden del texto de arriba (3 criterios) |
| Tareas por capa | se completa en el capítulo 4 |
| Lugar en el backlog | se completa en el capítulo 5 |
| Refinamiento | se completa en el capítulo 5 |
| Casos que demuestran cada criterio | se completa en el capítulo 8 |
| Estado frente al terminado | se completa en el capítulo 8 |
