# Feature Specification: Alta de bacheo sobre un tramo

**Feature Branch**: `002-alta-bacheo`

**Created**: 2026-12-09

**Status**: Draft

**Input**: User description: "Como persona de carga, quiero dar de alta un bacheo sobre un tramo que ya existe, con su progresiva y su área, consultarlo, corregir su área y marcarlo reparado, para que el inventario de cada tramo diga qué bacheos tiene y en qué estado están; cada criterio de aceptación tiene que quedar cubierto por una prueba automatizada que se pueda correr (unitaria para las reglas del bacheo, y de integración contra PostgreSQL con PostGIS real para lo que se guarda y se consulta), y la spec tiene que pedir esas pruebas."

> Los datos de ejemplo de esta especificación (rutas, códigos de tramo, progresivas, áreas) son
> ILUSTRATIVOS: sirven para ejercitar las reglas y no representan activos reales.

## Clarifications

### Session 2026-12-09

- Q: ¿Cómo se llama el estado con el que nace todo bacheo, `Detectado` o `Detectado`? → A: `Detectado`; el catálogo de estado es `Detectado` / `Reparado` y el alta no recibe el estado.
- Q: ¿Se registran en esta versión la fecha y el autor del alta y de las modificaciones del bacheo? → A: ~~No; quedan fuera de alcance~~ — Sustituida en la 2.ª vuelta (contradecía el principio VII de la constitución); ver la respuesta de la 2.ª vuelta más abajo.
- Q: Al marcar reparado un bacheo, ¿la persona de carga informa la fecha en que se reparó en el campo? → A: No; las únicas modificaciones son corregir el área y marcarlo reparado, «y nada más», y la consulta no muestra esa fecha (respuestas 5, 6 y 10).
- Q: ¿Entra en esta versión la pantalla del panel para el bacheo, o sólo la API? → A: Sólo la API; el panel, los otros tipos de activo, la baja, la geometría y la carga desde QGIS quedan fuera de alcance.

2.ª vuelta:

- Q: ¿El bacheo registra la fecha y el autor del alta y de la última modificación, como pide el principio VII de la constitución? → A: Sí, como el tramo: guarda la fecha y hora del alta y de la última modificación, y el nombre de la cuenta que hizo cada una. Los asigna el servidor al guardar; nunca salen del cuerpo del pedido (un autor o una fecha informados en el cuerpo se ignoran). La consulta los muestra a todo usuario identificado (en esta API, todo el que consulta). No se guardan los valores anteriores. Se restituyen CA-1.2, CA-4.2, CA-5.2 y FR-012.
- Q: ¿Se acepta corregir el área de un bacheo que ya está `Reparado`? (CA-4.5, FR-009) → A: Sí, con la misma regla del área (mayor que cero); el estado no cambia.
- Q: Al marcar reparado un bacheo, ¿se informa la fecha en que se reparó en el campo? → A: No; marcar reparado sólo cambia el estado, y la fecha que queda es la de la última modificación.
- Q: ¿Se mantiene SC-002, que mide los tiempos de una persona en una pantalla? → A: No; se retira, porque en esta funcionalidad no hay pantalla.
- Q: ¿Cuántos decimales y qué máximo admite el área, y qué respuesta recibe un área con más decimales? → A: Hasta dos decimales; más decimales es un pedido mal formado (400). El máximo es el de la columna, 9.999.999,99 m².

3.ª vuelta:

- Q: En un bacheo que nunca se modificó, ¿la consulta muestra la última modificación vacía o repite la fecha y el autor del alta? (CA-3.1) → A: Vacía, sin fecha ni autor: la última modificación sólo existe después de una modificación (corrección del área o marcado reparado).
- Q: ¿Una progresiva con más de tres decimales sigue siendo una regla que no se cumple (422), aunque un área con más de dos decimales sea un pedido mal formado (400)? (CA-2.4, CA-2.6) → A: Sí, queda como está: la progresiva con más de tres decimales es 422, como en el alta del tramo (`001-alta-tramo`, CA-2.6); el área con más de dos decimales sigue siendo 400.

## User Scenarios & Testing *(mandatory)*

Cada criterio de aceptación lleva un identificador (`CA-x.y`) y la clase de prueba automatizada
que lo cubre: **[U]** prueba unitaria de las reglas del bacheo, sin base de datos ni pantalla;
**[I]** prueba de integración contra la base real del sistema (ver FR-020 a FR-023).

En todos los ejemplos existe el tramo `RN99990020`, de la ruta `RN9999`, con progresiva inicial
0,000 km y progresiva final 12,500 km, dado de alta con la funcionalidad `001-alta-tramo`.

### User Story 1 - Dar de alta un bacheo sobre un tramo existente (Priority: P1)

Como persona de carga, quiero dar de alta un bacheo sobre un tramo que ya existe, nombrando el
tramo por su código e indicando la progresiva y el área del bacheo, para que quede registrado en
el inventario de ese tramo.

**Why this priority**: sin alta no hay bacheos que consultar, corregir ni reparar; es la pieza de
la que dependen todas las demás historias.

**Independent Test**: se da de alta un bacheo válido sobre `RN99990020` y se verifica que queda
guardado con los mismos datos, como `Detectado`, asociado a ese tramo y con un identificador
asignado por el sistema.

**Acceptance Scenarios**:

1. **CA-1.1** [U][I] — **Dado** el tramo `RN99990020`, **cuando** la persona de carga da de alta
   un bacheo sobre ese tramo en la progresiva 4,250 km con un área de 3,75 m², **entonces** el
   alta se acepta (201), el sistema le asigna un identificador y el bacheo queda guardado en el
   tramo `RN99990020` con exactamente esa progresiva y esa área, en estado `Detectado`.
2. **CA-1.2** [I] — **Dado** una persona de carga identificada con la cuenta `carga.demo`,
   **cuando** da de alta un bacheo válido con un pedido que además informa otra fecha y otro
   autor, **entonces** el bacheo queda con la fecha y hora del alta tomada del reloj del servidor
   y con `carga.demo` como autor del alta, sin fecha ni autor de la última modificación; la
   fecha y el autor del cuerpo se ignoran.
3. **CA-1.3** [U][I] — **Dado** que la persona de carga escribe el código del tramo con espacios
   alrededor o en minúsculas (`  rn99990020 `), **cuando** da de alta el bacheo, **entonces** el
   bacheo queda asociado al tramo `RN99990020`.
4. **CA-1.4** [U][I] — **Dado** un pedido de alta que informa un estado (por ejemplo, `Reparado`),
   **cuando** se da de alta el bacheo, **entonces** el estado informado se ignora y el bacheo
   queda `Detectado`.
5. **CA-1.5** [U][I] — **Dado** el tramo `RN99990020`, **cuando** se da de alta un bacheo en la
   progresiva 0,000 km o en la 12,500 km (los extremos del tramo), **entonces** el alta se
   acepta.
6. **CA-1.6** [I] — **Dado** que ya existe un bacheo en la progresiva 4,250 km del tramo
   `RN99990020`, **cuando** se da de alta otro bacheo en la misma progresiva, **entonces** el alta
   se acepta y el tramo pasa a tener los dos bacheos.
7. **CA-1.7** [I] — **Dado** un usuario de consulta, **cuando** intenta dar de alta un bacheo
   válido, **entonces** se rechaza con «sin permiso» (403) y no se guarda nada.
8. **CA-1.8** [I] — **Dado** un pedido de alta de bacheo sin usuario identificado, **cuando** se
   procesa, **entonces** se rechaza con «no identificado» (401) y no se guarda nada.

---

### User Story 2 - Rechazar un bacheo inválido (Priority: P1)

Como persona de carga, quiero que el sistema rechace un bacheo con datos incorrectos y me diga
qué está mal, para que el inventario de los tramos no quede con bacheos inconsistentes.

**Why this priority**: un bacheo mal cargado (fuera del tramo, sin área o sobre un tramo que no
existe) falsea el inventario; las reglas son parte del mismo alta.

**Independent Test**: se intenta dar de alta un bacheo que viola cada regla y se verifica que el
alta se rechaza con un motivo claro y que no se guarda nada.

**Acceptance Scenarios**:

1. **CA-2.1** [U] — **Dado** un pedido sin código de tramo (falta, vacío o sólo espacios), sin
   progresiva o sin área, **cuando** se intenta dar de alta el bacheo, **entonces** se rechaza
   (400) indicando cada dato obligatorio que falta.
2. **CA-2.2** [I] — **Dado** que no existe ningún tramo con el código `RN99990099`, **cuando** se
   intenta dar de alta un bacheo sobre `RN99990099`, **entonces** se rechaza (422) indicando que
   el tramo no existe; y **dado** un código de tramo con formato inválido (por ejemplo, `RX12`),
   **cuando** se intenta dar de alta un bacheo sobre él, **entonces** también se rechaza (422)
   indicando que el tramo no existe.
3. **CA-2.3** [U][I] — **Dado** el tramo `RN99990020` (0,000 a 12,500 km), **cuando** se intenta
   dar de alta un bacheo en la progresiva 12,501 km, o en una progresiva negativa, **entonces**
   se rechaza (422) indicando que la progresiva debe estar dentro del tramo e informando las
   progresivas inicial y final del tramo.
4. **CA-2.4** [U] — **Dado** un bacheo con una progresiva de más de tres decimales (precisión
   menor al metro), **cuando** se intenta darlo de alta, **entonces** se rechaza (422) indicando
   la precisión admitida, como en `001-alta-tramo`; a diferencia del área (CA-2.6), no es un
   pedido mal formado.
5. **CA-2.5** [U] — **Dado** un bacheo con área igual a cero o negativa, **cuando** se intenta
   darlo de alta, **entonces** se rechaza (422) indicando que el área debe ser mayor que cero.
6. **CA-2.6** [U] — **Dado** un pedido con un área de más de dos decimales (por ejemplo,
   3,755 m²), **cuando** se intenta dar de alta el bacheo, **entonces** se rechaza como pedido
   mal formado (400) indicando la precisión admitida.
7. **CA-2.7** [U] — **Dado** un bacheo con un área mayor que 9999999,99 m², **cuando** se intenta
   darlo de alta, **entonces** se rechaza (422) indicando el máximo admitido.
8. **CA-2.8** [U] — **Dado** un pedido bien formado que viola varias reglas del alta a la vez
   (por ejemplo, progresiva fuera del tramo y área negativa), **cuando** se intenta darlo de
   alta, **entonces** se rechaza (422) informando todos los motivos de las reglas juntos, no
   sólo el primero.
9. **CA-2.9** [I] — **Dado** un pedido con errores de forma (por ejemplo, sin área) que además
   viola reglas del alta (por ejemplo, progresiva fuera del tramo), **cuando** se intenta darlo
   de alta, **entonces** se rechaza (400) informando todos los motivos de forma y ninguno de las
   reglas, porque las reglas no llegan a evaluarse.
10. **CA-2.10** [I] — **Dado** cualquier alta de bacheo rechazada, **cuando** se consulta el
    inventario del tramo, **entonces** no quedó guardado ningún dato de ese bacheo (ni parcial).

---

### User Story 3 - Consultar un bacheo y el inventario de un tramo (Priority: P2)

Como usuario de consulta o de carga, quiero consultar un bacheo por su identificador y ver el
inventario de bacheos de un tramo con el estado de cada uno, para saber qué bacheos tiene cada
tramo y cuáles siguen sin reparar.

**Why this priority**: es el «para qué» de la funcionalidad (que el inventario diga qué bacheos
hay y en qué estado), pero sólo tiene valor una vez que el alta existe.

**Independent Test**: con bacheos ya dados de alta en distintos estados, se consulta uno por
identificador y el inventario de su tramo, y se verifica que los datos devueltos coinciden con
los guardados y que no se muestra nada más.

**Acceptance Scenarios**:

1. **CA-3.1** [I] — **Dado** el bacheo dado de alta en CA-1.1, **cuando** se lo consulta por el
   identificador que le asignó el sistema, **entonces** se obtienen su identificador, el código
   de su tramo (`RN99990020`), su progresiva (4,250), su área (3,75), su estado como palabra
   del catálogo (`Detectado`), la fecha y hora y el autor del alta, y la fecha y hora y el autor
   de la última modificación, y ningún otro dato. Como ese bacheo nunca se modificó, la fecha y
   hora y el autor de la última modificación vienen vacíos (no repiten los del alta).
2. **CA-3.2** [I] — **Dado** que no existe ningún bacheo con un identificador dado, **cuando** se
   lo consulta, **entonces** se responde «no encontrado» (404).
3. **CA-3.3** [I] — **Dado** que el tramo `RN99990020` tiene tres bacheos cargados en cualquier
   orden, uno de ellos reparado, **cuando** se consulta el inventario de bacheos de ese tramo por
   su código, **entonces** se obtienen los tres ordenados por progresiva ascendente (y, a igual
   progresiva, por orden de alta), cada uno con los mismos datos que en CA-3.1 y su estado
   actual.
4. **CA-3.4** [I] — **Dado** el tramo `RN99990020` sin bacheos, **cuando** se consulta su
   inventario, **entonces** se obtiene una lista vacía (no un error).
5. **CA-3.5** [U][I] — **Dado** que no existe ningún tramo con el código `RN99990099`, o un código
   con formato inválido (`RX12`), **cuando** se consulta su inventario, **entonces** se responde
   «no encontrado» (404); el código se normaliza como en el alta (`  rn99990020 ` encuentra el
   inventario de `RN99990020`).
6. **CA-3.6** [I] — **Dado** un usuario de consulta o un usuario de carga, **cuando** consulta un
   bacheo existente o el inventario de un tramo, **entonces** obtiene la respuesta (200).
7. **CA-3.7** [I] — **Dado** un pedido de consulta de bacheo o de inventario sin usuario
   identificado, **cuando** se procesa, **entonces** se rechaza con «no identificado» (401).

---

### User Story 4 - Corregir el área de un bacheo (Priority: P2)

Como persona de carga, quiero corregir el área de un bacheo ya cargado, para que el inventario
refleje la medida correcta cuando la primera carga tuvo un error o el bacheo se midió de nuevo.

**Why this priority**: las mediciones de campo se corrigen; sin corrección habría que dejar un
dato erróneo, pero el inventario ya es útil sin ella.

**Independent Test**: se corrige el área de un bacheo `Detectado` y se verifica que el nuevo valor
queda guardado y que no cambia nada más del bacheo.

**Acceptance Scenarios**:

1. **CA-4.1** [U][I] — **Dado** el bacheo `Detectado` de CA-1.1 (área 3,75 m²), **cuando** la
   persona de carga corrige su área a 4,10 m², **entonces** la corrección se acepta (200) y el
   bacheo queda con área 4,10 m², con el mismo identificador, tramo, progresiva y estado.
2. **CA-4.2** [I] — **Dado** el bacheo de CA-1.1, **cuando** una persona de carga identificada
   con la cuenta `carga.demo2` corrige su área, **entonces** la fecha y hora de la última
   modificación pasa a ser la del reloj del servidor y su autor `carga.demo2`; la fecha y el
   autor del alta no cambian, una fecha o un autor informados en el cuerpo se ignoran y no se
   guardan los valores anteriores.
3. **CA-4.3** [U] — **Dado** una corrección con área cero, negativa o mayor que 9999999,99 m²,
   **cuando** se intenta aplicar, **entonces** se rechaza (422) con el mismo motivo que en el
   alta (CA-2.5, CA-2.7); **dado** una corrección con área de más de dos decimales, se rechaza
   como pedido mal formado (400), como en CA-2.6. En ningún caso cambia lo guardado.
4. **CA-4.4** [U] — **Dado** un pedido de corrección sin área, **cuando** se procesa, **entonces**
   se rechaza (400) indicando que el área es obligatoria.
5. **CA-4.5** [U][I] — **Dado** un bacheo en estado `Reparado`, **cuando** se intenta corregir su
   área a un valor válido, **entonces** la corrección se acepta (200) con las mismas reglas del
   área que en un bacheo `Detectado`, y el bacheo sigue `Reparado`.
6. **CA-4.6** [I] — **Dado** que no existe ningún bacheo con un identificador dado, **cuando** se
   intenta corregir su área, **entonces** se responde «no encontrado» (404).
7. **CA-4.7** [I] — **Dado** un usuario de consulta, **cuando** intenta corregir el área de un
   bacheo, **entonces** se rechaza con «sin permiso» (403) y el bacheo no cambia; **dado** un
   pedido sin usuario identificado, se rechaza con «no identificado» (401).

---

### User Story 5 - Marcar un bacheo como reparado (Priority: P2)

Como persona de carga, quiero marcar un bacheo como reparado, para que el inventario del tramo
muestre que ya fue reparado.

**Why this priority**: es la otra mitad del «en qué estado están»; sin ella todos los bacheos
quedarían `Detectado` para siempre.

**Independent Test**: se marca reparado un bacheo `Detectado` y se verifica que su estado cambia,
y que el inventario del tramo lo muestra reparado.

**Acceptance Scenarios**:

1. **CA-5.1** [U][I] — **Dado** el bacheo `Detectado` de CA-1.1, **cuando** la persona de carga lo
   marca como reparado, **entonces** el cambio se acepta (200) y el bacheo queda en estado
   `Reparado`, con el mismo identificador, tramo, progresiva y área; el inventario del tramo lo
   muestra `Reparado`.
2. **CA-5.2** [I] — **Dado** el bacheo `Detectado` de CA-1.1, **cuando** una persona de carga
   identificada con la cuenta `carga.demo2` lo marca reparado, **entonces** la fecha y hora de
   la última modificación pasa a ser la del reloj del servidor y su autor `carga.demo2`, y la
   fecha y el autor del alta no cambian. Marcar reparado no recibe la fecha en que se reparó el
   bacheo en el campo: el cambio es sólo de estado, y la fecha que queda es la de la última
   modificación.
3. **CA-5.3** [U][I] — **Dado** un bacheo ya `Reparado`, **cuando** se intenta marcarlo reparado
   otra vez, **entonces** se rechaza (422) indicando que el bacheo ya está reparado, y no cambia
   nada de lo guardado.
4. **CA-5.4** [I] — **Dado** que dos personas de carga marcan reparado al mismo tiempo el mismo
   bacheo `Detectado`, **cuando** ambos pedidos se procesan, **entonces** exactamente uno se acepta
   y el otro se rechaza porque el bacheo ya está reparado.
5. **CA-5.5** [I] — **Dado** que no existe ningún bacheo con un identificador dado, **cuando** se
   intenta marcarlo reparado, **entonces** se responde «no encontrado» (404).
6. **CA-5.6** [I] — **Dado** un usuario de consulta, **cuando** intenta marcar reparado un bacheo,
   **entonces** se rechaza con «sin permiso» (403) y el bacheo no cambia; **dado** un pedido sin
   usuario identificado, se rechaza con «no identificado» (401).

---

### Edge Cases

- Progresiva del bacheo en el límite: los extremos del tramo (0,000 y 12,500 km en el ejemplo)
  se aceptan (CA-1.5); 12,501 km o una progresiva negativa se rechazan (CA-2.3).
- Área en el límite: 0,01 m² y 9999999,99 m² se aceptan; 0,00 m² y 10000000,00 m² se rechazan
  (422, CA-2.5, CA-2.7); 3,755 m² se rechaza como pedido mal formado (400, CA-2.6).
- Corregir el área de un bacheo `Reparado` se acepta con las mismas reglas y no cambia su estado
  (CA-4.5).
- La fecha y el autor que informe el cliente en el cuerpo se ignoran siempre (CA-1.2, CA-4.2,
  CA-5.2); un pedido rechazado no cambia la fecha ni el autor de la última modificación.
- Un bacheo que nunca se modificó muestra la fecha y el autor de la última modificación vacíos;
  se llenan con la primera corrección del área o marcado reparado aceptados (CA-1.2, CA-3.1).
- Precisión: una progresiva con más de tres decimales se rechaza como regla que no se cumple
  (422, CA-2.4), como en `001-alta-tramo`; un área con más de dos decimales, como pedido mal
  formado (400, CA-2.6).
- Dos bacheos en la misma progresiva del mismo tramo se admiten: no se controla superposición
  entre bacheos (CA-1.6).
- El tramo se nombra por su código y se normaliza como en `001-alta-tramo` (CA-1.3, CA-3.5). Un
  código sin tramo y un código con formato inválido se tratan igual: en el alta, 422 «el tramo
  no existe» (CA-2.2); en el inventario, 404 (CA-3.5).
- El estado no se carga en el alta: todo bacheo nace `Detectado` (CA-1.4). El único cambio de
  estado es de `Detectado` a `Reparado`; no se vuelve atrás en esta versión.
- Marcar reparado dos veces se rechaza (CA-5.3), también cuando los dos pedidos llegan al mismo
  tiempo (CA-5.4).
- Un pedido con errores de forma y de reglas a la vez recibe sólo el 400 con los motivos de forma
  (CA-2.9).
- Corregir el área no cambia ni el tramo, ni la progresiva, ni el estado (CA-4.1).
- Un identificador de bacheo que no existe se responde con «no encontrado» (404) en la consulta,
  la corrección y el cambio de estado (CA-3.2, CA-4.6, CA-5.5).

## Requirements *(mandatory)*

### Functional Requirements

**Alta y reglas del bacheo**

- **FR-001**: El sistema DEBE permitir a una persona de carga autenticada dar de alta un bacheo
  indicando el código del tramo sobre el que está, su progresiva y su área. Al aceptar el alta,
  el sistema DEBE asignarle un identificador propio.
- **FR-002**: El tramo se nombra por su código, que se normaliza como en `001-alta-tramo` (se
  quitan los espacios del principio y del final y se pasa a mayúsculas). Que el código falte (o
  quede vacío tras recortarlo) es un error de forma (400). El tramo DEBE existir; si no hay
  ningún tramo con ese código, o el código no tiene el formato de un código de tramo, el alta se
  rechaza (422) indicando que el tramo no existe.
- **FR-003**: La progresiva del bacheo se expresa en kilómetros con hasta tres decimales y DEBE
  estar dentro del tramo: mayor o igual que su progresiva inicial y menor o igual que su
  progresiva final. Si no lo está, el alta se rechaza (422) indicando las progresivas del tramo.
  Que tenga más de tres decimales es una regla que no se cumple (422), como en `001-alta-tramo`.
  Que falte es un error de forma (400).
- **FR-004**: El área del bacheo se expresa en metros cuadrados con hasta dos decimales, DEBE ser
  mayor que cero y como máximo 9999999,99 m² (el máximo de la columna). Que falte o que tenga más
  de dos decimales es un error de forma (400); que no sea mayor que cero o supere el máximo es
  una regla del bacheo que no se cumple (422).
- **FR-005**: Todo bacheo DEBE nacer en estado `Detectado`; si el pedido de alta informa un
  estado, se ignora.
- **FR-006**: En esta versión NO se controla que dos bacheos del mismo tramo estén en la misma
  progresiva o se superpongan.
- **FR-007**: Ante un alta, corrección o cambio de estado inválido, el sistema DEBE rechazarlo de
  forma comprensible para la persona de carga y NO DEBE guardar ningún dato (ni parcial). La
  validación es en dos pasos, como en `001-alta-tramo`: primero la forma del pedido; si falla,
  400 con todos los motivos de forma y no se evalúan las reglas. Si la forma está bien, se
  evalúan las reglas y, si alguna falla, 422 con todos los motivos de las reglas juntos.

**Corrección del área**

- **FR-008**: El sistema DEBE permitir a una persona de carga corregir el área de un bacheo
  existente, identificado por su identificador. La nueva área cumple las mismas reglas que en el
  alta (FR-004). La corrección NO cambia el tramo, la progresiva ni el estado del bacheo.
- **FR-009**: La corrección del área de un bacheo `Reparado` DEBE aceptarse con las mismas reglas
  que la de un bacheo `Detectado` (FR-004, FR-008); el bacheo sigue `Reparado`.

**Estado y reparación**

- **FR-010**: Los estados de un bacheo son `Detectado` y `Reparado`. El sistema DEBE permitir a
  una persona de carga marcar reparado un bacheo `Detectado`. Marcar reparado un bacheo que ya
  está `Reparado` DEBE rechazarse (422) indicando que ya está reparado, sin cambiar nada de lo
  guardado. Marcar reparado sólo cambia el estado: no recibe la fecha de reparación en el
  campo ni ningún otro dato; la fecha que queda es la de la última modificación (FR-012). No se admite volver de `Reparado` a `Detectado` en esta versión.
- **FR-011**: La regla de FR-010 DEBE cumplirse también ante pedidos simultáneos sobre el mismo
  bacheo: exactamente uno se acepta.

**Trazabilidad y permisos**

- **FR-012**: Como el tramo (principio VII de la constitución), el bacheo DEBE registrar la fecha
  y hora del alta y el nombre de la cuenta que la hizo, y la fecha y hora de la última
  modificación (corrección del área o marcado reparado) y el nombre de la cuenta que la hizo. El
  servidor los asigna al guardar: la fecha, de su reloj; el autor, de la identidad autenticada.
  Nunca se toman del cuerpo del pedido: una fecha o un autor informados en él se ignoran. No se
  guardan los valores anteriores; un pedido rechazado no los cambia. Un bacheo que nunca se
  modificó no tiene última modificación: su fecha y su autor quedan vacíos hasta la primera
  corrección del área o marcado reparado aceptados.
- **FR-013**: Sólo el usuario de carga DEBE poder dar de alta, corregir y marcar reparado un
  bacheo. Un usuario de consulta DEBE recibir «sin permiso» (403) y uno no identificado, «no
  identificado» (401). En esta versión el bacheo se opera sólo por la API; el panel queda fuera
  de alcance.
- **FR-014**: La API DEBE responder: al alta, 201 si se acepta; a la corrección y al cambio de
  estado, 200 si se aceptan; 400 si el pedido está mal formado (falta un dato obligatorio, área
  con más de dos decimales); 422 si no se cumple una regla (tramo que no existe, progresiva fuera
  del tramo o con más de tres decimales, área no positiva o mayor que el máximo, bacheo ya
  reparado); 404 si el bacheo a corregir o reparar no existe. En ningún
  rechazo se guarda nada.

**Consulta e inventario**

- **FR-015**: El sistema DEBE permitir consultar un bacheo por su identificador; si no existe,
  DEBE responder «no encontrado» (404).
- **FR-016**: El sistema DEBE permitir consultar el inventario de bacheos de un tramo, nombrado
  por su código (normalizado como en FR-002), ordenado por progresiva ascendente y, a igual
  progresiva, por orden de alta. Un tramo sin bacheos devuelve una lista vacía; un código sin
  tramo o con formato inválido responde «no encontrado» (404).
- **FR-017**: La consulta DEBE mostrar de cada bacheo sólo su identificador, el código de su
  tramo, su progresiva, su área, su estado como palabra del catálogo, y la fecha y hora y el
  autor del alta y de la última modificación (FR-012). Esos datos se muestran sólo a un usuario
  identificado; en esta API todo usuario que consulta lo está (FR-018).
- **FR-018**: Pueden consultar el usuario de consulta y el usuario de carga (200); un pedido sin
  usuario identificado DEBE recibir «no identificado» (401).
- **FR-019**: Un bacheo dado de alta, corregido o marcado reparado DEBE verse así en la consulta
  y en el inventario inmediatamente después de aceptado el cambio.

**Verificación automatizada** (pedida explícitamente por quien solicita la funcionalidad)

- **FR-020**: Cada criterio de aceptación de esta especificación (`CA-1.1` a `CA-5.6`) DEBE
  quedar cubierto por al menos una prueba automatizada que se pueda ejecutar con un único
  comando, el mismo que ya corre las pruebas de `001-alta-tramo`, y cada prueba DEBE nombrar el
  criterio que cubre para poder trazarla.
- **FR-021**: Las reglas del bacheo (progresiva dentro del tramo y su precisión, área positiva,
  su precisión y su máximo, estado inicial, transición de `Detectado` a `Reparado`, corrección
  del área) y la validación de forma de los pedidos (datos obligatorios, decimales del área) DEBEN tener pruebas
  unitarias que se ejecuten sin base de datos ni pantalla; los criterios marcados **[U]** se
  cubren así.
- **FR-022**: Todo lo que se guarda y se consulta (alta aceptada, fecha y autor del alta y de la
  última modificación, permisos, tramo que existe, progresiva contra el tramo guardado, corrección,
  cambio de estado, pedidos simultáneos, ausencia de datos parciales, consulta e inventario)
  DEBE tener pruebas de integración contra PostgreSQL con PostGIS real, la misma base que usa
  el sistema, levantada para la prueba; NO se admite una base en memoria ni un sustituto. Los
  criterios marcados **[I]** se cubren así.
- **FR-023**: Una prueba que falla DEBE bloquear la integración del cambio: el comando único de
  FR-020 termina con error si alguna prueba falla, y el cambio no se integra por la revisión de
  la definición de terminado de la constitución. La funcionalidad no se considera terminada
  mientras algún criterio no tenga su prueba en verde. Las pruebas de `001-alta-tramo` DEBEN
  seguir en verde.

### Key Entities *(include if feature involves data)*

- **Bacheo**: reparación puntual de la calzada sobre un tramo. Atributos: identificador
  (asignado por el sistema en el alta), tramo al que pertenece, progresiva (km, dentro del
  tramo), área (m², hasta dos decimales), estado, fecha y hora y autor (nombre de la cuenta) del
  alta, y fecha y hora y autor de la última modificación (vacíos mientras no se modifique); los
  asigna el servidor y no guarda los valores anteriores.
- **Estado del bacheo**: catálogo cerrado `Detectado` / `Reparado`; sólo se pasa de `Detectado`
  a `Reparado`.
- **Tramo** (de `001-alta-tramo`): existe antes del bacheo, se nombra por su código y aporta las
  progresivas que limitan dónde puede estar un bacheo. Esta funcionalidad no lo modifica.
- **Inventario de bacheos de un tramo**: la lista de los bacheos de un tramo, con su estado,
  ordenada por progresiva.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: El 100 % de los criterios de aceptación (`CA-1.1` a `CA-5.6`) tienen al menos una
  prueba automatizada asociada, y todas pasan, junto con las de `001-alta-tramo`, en una
  ejecución completa lanzada con un único comando desde un entorno recién levantado.
- **SC-002**: Retirado: medía tiempos de una persona en una pantalla, y en esta funcionalidad no
  hay pantalla (ver Clarifications).
- **SC-003**: Un bacheo dado de alta, corregido o reparado se ve con su nuevo estado en el
  inventario del tramo inmediatamente después del cambio, sin esperas ni pasos adicionales.
- **SC-004**: Cero bacheos inválidos en el inventario: ninguna combinación de entradas o de
  pedidos simultáneos deja bacheos sobre tramos inexistentes, fuera de las progresivas de su
  tramo, con área no positiva o reparados dos veces.
- **SC-005**: En cada rechazo, la persona de carga puede identificar qué corregir a partir del
  mensaje, sin ayuda externa, en el 100 % de los motivos de rechazo definidos.
- **SC-006**: Para cualquier tramo, el inventario permite saber en una sola consulta cuántos
  bacheos tiene y cuáles están detectados y cuáles reparados.

## Assumptions

- La «persona de carga» es el usuario de carga, el único con permiso para escribir bacheos; la
  consulta está disponible para el usuario de consulta y el de carga, como en `001-alta-tramo`.
- El tramo ya existe y se nombra por su código; la consulta de un tramo por código ya la entrega
  `001-alta-tramo` (su FR-021, sumado por un cambio de intención pedido desde esta
  funcionalidad).
- El área se carga en metros cuadrados con hasta dos decimales (0,01 m²) y un máximo de 9999999,99 m² (un decimal 9,2, análogo al 9,3 de las progresivas);
  la progresiva usa la misma precisión y unidad que las del tramo.
- Al alta el bacheo queda `Detectado`; el estado sólo pasa a `Reparado` y no vuelve atrás en
  esta versión.
- La fecha y el autor del alta y de la última modificación del bacheo se registran como en el
  tramo, según el principio VII de la constitución (FR-012); no hay desviación que justificar.
- El bacheo se ubica sólo por progresiva sobre su tramo; no tiene geometría propia en esta
  versión.
- Fuera de alcance: la baja de bacheos, cambiar el tramo o la progresiva de un bacheo (se
  resolvería con una baja que no está en esta versión), volver un bacheo a `Detectado`, la
  geometría, el alta desde QGIS, el panel (pantallas de carga y de consulta del bacheo), los
  otros tipos de activo, filtros del inventario por estado y la integración continua.
  Las pruebas de integración corren igualmente contra la base real con su extensión espacial,
  como exige la constitución.
- El orden de entrega sigue la constitución: regla con pruebas unitarias, luego su exposición
  en la API con pruebas. La pantalla de carga, que la constitución pone después, queda para una
  funcionalidad posterior.
