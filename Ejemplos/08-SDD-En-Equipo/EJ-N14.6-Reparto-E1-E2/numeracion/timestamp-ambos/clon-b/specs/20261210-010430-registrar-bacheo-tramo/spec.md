# Feature Specification: Registrar un bacheo sobre un tramo existente

**Feature Branch**: `20261210-010430-registrar-bacheo-tramo`

**Created**: 2026-12-10

**Status**: Draft

**Input**: User description: "Como persona de carga, quiero registrar un bacheo sobre un tramo que ya existe, con su progresiva y su área, para que quede en el inventario de ese tramo."

> Los datos de los ejemplos (tramos, progresivas, áreas, personas) son ILUSTRATIVOS.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Registrar un bacheo en un tramo (Priority: P1)

Como persona de carga, quiero registrar un bacheo sobre un tramo que ya existe, indicando la
progresiva donde está y su área, para que quede en el inventario de ese tramo.

**Why this priority**: Es el objetivo de la historia. Sin el registro no hay inventario de
bacheos; todo lo demás depende de que el bacheo quede guardado y asociado a su tramo.

**Independent Test**: Se prueba eligiendo un tramo existente, cargando un bacheo con una
progresiva dentro del tramo y un área positiva, y comprobando que el sistema lo acepta, lo
asocia a ese tramo y registra fecha y autor.

**Acceptance Scenarios**:

1. **Dado** un tramo existente que va de la progresiva 10+000 a la 25+000, **cuando** la persona
   de carga registra un bacheo en la progresiva 12+350 con un área de 4,50 m², **entonces** el
   bacheo queda registrado en ese tramo con esa progresiva y esa área, y el sistema confirma el
   alta.
2. **Dado** un bacheo recién registrado, **cuando** se consulta su registro, **entonces** figuran
   la fecha y hora del alta tomadas del reloj del servidor y como autor la persona autenticada
   que lo cargó, aunque el pedido haya informado otra fecha u otro autor.
3. **Dado** un tramo que ya tiene un bacheo en la progresiva 12+350, **cuando** se registra otro
   bacheo en la misma progresiva, **entonces** el sistema lo acepta como un bacheo distinto.
4. **Dado** un tramo que va de la progresiva 10+000 a la 25+000, **cuando** se registra un bacheo
   exactamente en la 10+000 o en la 25+000, **entonces** el sistema lo acepta.

---

### User Story 2 - Rechazar un bacheo con datos inválidos (Priority: P1)

Como persona de carga, quiero que el sistema rechace un bacheo cuyo tramo no existe, cuya
progresiva queda fuera del tramo o cuya área no es válida, para que el inventario no tenga
datos imposibles.

**Why this priority**: Un inventario con bacheos fuera de su tramo o con áreas imposibles no
sirve para planificar; la validación es parte inseparable del alta.

**Independent Test**: Se prueba intentando cada alta inválida y comprobando que el sistema la
rechaza con un mensaje que dice qué dato está mal, y que el inventario no cambia.

**Acceptance Scenarios**:

1. **Dado** un identificador de tramo que no existe, **cuando** se intenta registrar un bacheo
   sobre él, **entonces** el sistema rechaza el alta indicando que el tramo no existe y no
   registra nada.
2. **Dado** un tramo que va de la progresiva 10+000 a la 25+000, **cuando** se intenta registrar
   un bacheo en la 9+999 o en la 25+001, **entonces** el sistema rechaza el alta indicando que la
   progresiva está fuera del tramo y cuál es el rango válido.
3. **Dado** un tramo existente, **cuando** se intenta registrar un bacheo con área cero, negativa
   o sin área, **entonces** el sistema rechaza el alta indicando que el área debe ser mayor
   que cero.
4. **Dado** un tramo existente, **cuando** se intenta registrar un bacheo sin progresiva,
   **entonces** el sistema rechaza el alta indicando que la progresiva es obligatoria.
5. **Dado** un pedido con varios datos inválidos a la vez, **cuando** se intenta registrar,
   **entonces** el sistema informa todos los errores en una sola respuesta.
6. **Dado** un tramo dado de baja, **cuando** se intenta registrar un bacheo sobre él,
   **entonces** el sistema rechaza el alta indicando que el tramo no está vigente.

---

### User Story 3 - Ver los bacheos en el inventario del tramo (Priority: P2)

Como persona de carga, quiero ver los bacheos registrados de un tramo, ordenados por
progresiva, para comprobar que lo que cargué quedó en su inventario.

**Why this priority**: Cierra el «para que quede en el inventario»: permite verificar el alta.
Es secundaria porque el valor principal (el dato guardado) ya existe con la historia 1.

**Independent Test**: Se prueba con un tramo que tiene bacheos cargados, pidiendo su inventario
y comprobando que aparecen todos, con progresiva, área, fecha y autor, ordenados por progresiva.

**Acceptance Scenarios**:

1. **Dado** un tramo con bacheos en las progresivas 18+200, 12+350 y 15+000, **cuando** se
   consulta el inventario de bacheos del tramo, **entonces** aparecen los tres, ordenados
   12+350, 15+000, 18+200, cada uno con su área, fecha de alta y autor.
2. **Dado** un tramo sin bacheos, **cuando** se consulta su inventario de bacheos, **entonces**
   el sistema muestra que no hay bacheos registrados.
3. **Dado** dos tramos con bacheos, **cuando** se consulta el inventario de uno, **entonces** no
   aparece ningún bacheo del otro.

---

### Edge Cases

- Progresiva en el límite exacto del tramo: se acepta (inicio y fin incluidos).
- Progresiva con formato inválido (por ejemplo, «12+3500» o texto): se rechaza indicando el
  formato esperado (kilómetros + metros, por ejemplo 12+350).
- Área con más de dos decimales: se rechaza indicando que se admiten hasta dos decimales.
- Dos bacheos en la misma progresiva del mismo tramo: se aceptan como registros distintos.
- El tramo se da de baja entre que la persona lo elige y confirma el alta: el alta se rechaza
  porque el tramo ya no está vigente.
- Pedido sin identidad autenticada o de una persona sin permiso de carga: se rechaza y no se
  registra nada.
- Fecha o autor informados por el cliente: se ignoran; valen los que asigna el servidor.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: El sistema DEBE permitir a una persona con rol de carga registrar un bacheo
  asociado a un tramo existente y vigente.
- **FR-002**: Cada bacheo DEBE tener una progresiva, expresada en kilómetros + metros
  (por ejemplo, 12+350), y un área en metros cuadrados; ambos datos son obligatorios.
- **FR-003**: El sistema DEBE rechazar el bacheo si la progresiva no está dentro del rango
  del tramo, con el inicio y el fin incluidos, e informar el rango válido.
- **FR-004**: El sistema DEBE rechazar el bacheo si el área no es mayor que cero o tiene más
  de dos decimales.
- **FR-005**: El sistema DEBE rechazar el bacheo si el tramo no existe o no está vigente.
- **FR-006**: Ante datos inválidos, el sistema DEBE informar todos los errores encontrados en
  una sola respuesta, cada uno asociado al dato que lo causó, y no DEBE registrar nada.
- **FR-007**: El sistema DEBE admitir más de un bacheo en la misma progresiva de un mismo tramo.
- **FR-008**: Todo bacheo registrado DEBE guardar la fecha y hora del alta, tomada del reloj
  del servidor, y como autor la identidad autenticada que lo cargó; los valores de fecha o
  autor que envíe el cliente DEBEN ignorarse.
- **FR-009**: El sistema DEBE rechazar el alta si quien la pide no está autenticado o no tiene
  el rol de carga.
- **FR-010**: El sistema DEBE permitir consultar los bacheos de un tramo, ordenados por
  progresiva ascendente, mostrando para cada uno su progresiva, área, fecha de alta y autor.
- **FR-011**: Las reglas de validación del bacheo DEBEN comportarse igual sea cual sea el
  medio por el que se cargue (panel o acceso directo al servicio).

### Key Entities *(include if feature involves data)*

- **Tramo**: segmento de la red vial ya existente en el sistema. Para esta historia importan
  su identificador, su rango de progresivas (inicio y fin) y si está vigente. Un tramo tiene
  cero o más bacheos.
- **Bacheo**: reparación puntual del pavimento registrada en el inventario de un tramo.
  Atributos: tramo al que pertenece, progresiva (km + m), área en m² (mayor que cero, hasta dos
  decimales), fecha y hora de alta y autor del alta.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Una persona de carga registra un bacheo válido en menos de 1 minuto desde que
  tiene el tramo elegido.
- **SC-002**: El 100 % de los bacheos con tramo inexistente o no vigente, progresiva fuera del
  tramo o área no válida es rechazado; ninguno llega al inventario.
- **SC-003**: El 100 % de los bacheos registrados tiene fecha y autor asignados por el servidor,
  verificable comparándolos con la identidad y la hora del alta.
- **SC-004**: Un bacheo recién registrado aparece en el inventario de su tramo en la consulta
  inmediatamente posterior, sin pasos adicionales.
- **SC-005**: Ante un rechazo, la persona de carga identifica qué dato corregir a partir del
  mensaje, sin ayuda externa, en el 90 % de los casos de la demostración.

## Assumptions

- El alta de tramos existe o se especifica aparte (EJ-N8.6); esta historia sólo usa tramos ya
  registrados, con su rango de progresivas y su estado de vigencia.
- El bacheo se ubica por una sola progresiva (es puntual); los bacheos que abarcan un rango de
  progresivas quedan fuera de esta historia.
- El área se expresa en metros cuadrados con hasta dos decimales; no se fija un máximo.
- El bacheo no lleva geometría propia en esta historia: su ubicación es el tramo más la
  progresiva.
- Quedan fuera de esta historia: la fecha de ejecución de la obra, el tipo de material, el
  estado del bacheo, y la modificación o baja de bacheos (serán historias aparte).
- La autenticación y el rol de carga los provee el sistema; esta historia no los define.
