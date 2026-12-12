# Feature Specification: Registrar un bacheo sobre un tramo existente

**Feature Branch**: `20261210-010449-registrar-bacheo`

**Created**: 2026-12-10

**Status**: Draft

**Input**: User description: "Como persona de carga, quiero registrar un bacheo sobre un tramo que ya existe, con su progresiva y su área, para que quede en el inventario de ese tramo."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Registrar un bacheo en un tramo (Priority: P1)

Como persona de carga, quiero registrar un bacheo sobre un tramo que ya existe, indicando su
progresiva y su área, para que quede en el inventario de ese tramo.

**Why this priority**: Es el objetivo completo de la funcionalidad. Sin el alta del bacheo no hay
nada que inventariar.

**Independent Test**: Con un tramo ya cargado, se registra un bacheo con una progresiva dentro del
tramo y un área positiva; se verifica que el bacheo queda asociado a ese tramo con los valores
informados, la fecha y el autor.

**Acceptance Scenarios**:

1. **Dado** un tramo existente que va de la progresiva 10,000 km a la 25,000 km, **cuando** la
   persona de carga registra un bacheo en la progresiva 12,350 km con un área de 4,50 m²,
   **entonces** el bacheo queda registrado en el inventario de ese tramo con progresiva 12,350 km
   y área 4,50 m².
2. **Dado** un bacheo recién registrado, **cuando** se consulta el registro, **entonces** tiene la
   fecha y la hora en que se registró según el reloj del servidor y como autor a la persona
   autenticada que lo cargó, aunque quien lo envió haya informado otra fecha u otro autor.
3. **Dado** un tramo existente que va de la progresiva 10,000 km a la 25,000 km, **cuando** se
   registra un bacheo exactamente en la progresiva 10,000 km o en la 25,000 km, **entonces** el
   bacheo se acepta (los extremos pertenecen al tramo).
4. **Dado** un tramo que ya tiene un bacheo en la progresiva 12,350 km, **cuando** se registra
   otro bacheo en la misma progresiva, **entonces** se acepta y el tramo pasa a tener dos bacheos
   distintos.

---

### User Story 2 - Rechazar un bacheo con datos inválidos (Priority: P1)

Como persona de carga, quiero que el sistema rechace un bacheo cuyos datos no tienen sentido, y que
me diga por qué, para no ensuciar el inventario y poder corregir la carga.

**Why this priority**: El inventario sólo es útil si es confiable; la validación es parte
inseparable del alta.

**Independent Test**: Se intenta registrar bacheos con cada dato inválido y se verifica que ninguno
queda en el inventario y que cada rechazo indica el dato con problema.

**Acceptance Scenarios**:

1. **Dado** un identificador de tramo que no existe, **cuando** se intenta registrar un bacheo
   sobre él, **entonces** se rechaza indicando que el tramo no existe y no se registra nada.
2. **Dado** un tramo existente que va de la progresiva 10,000 km a la 25,000 km, **cuando** se
   intenta registrar un bacheo en la progresiva 9,999 km o en la 25,001 km, **entonces** se rechaza
   indicando que la progresiva está fuera del tramo y no se registra nada.
3. **Dado** un tramo existente, **cuando** se intenta registrar un bacheo con área 0 o negativa,
   **entonces** se rechaza indicando que el área debe ser mayor que cero y no se registra nada.
4. **Dado** un tramo existente, **cuando** se intenta registrar un bacheo sin progresiva o sin
   área, **entonces** se rechaza indicando el dato faltante y no se registra nada.
5. **Dado** un pedido con varios datos inválidos a la vez, **cuando** se intenta registrar,
   **entonces** el rechazo informa todos los datos con problema, no sólo el primero.

---

### User Story 3 - Ver los bacheos del tramo (Priority: P2)

Como persona de carga, quiero ver los bacheos registrados en un tramo, para confirmar que el que
cargué quedó en su inventario.

**Why this priority**: Confirma el resultado del alta, pero el alta tiene valor aunque la consulta
llegue después.

**Independent Test**: Con un tramo que tiene bacheos registrados, se consulta su inventario y se
verifica que aparecen todos, con su progresiva, área, fecha y autor.

**Acceptance Scenarios**:

1. **Dado** un tramo con tres bacheos registrados, **cuando** se consulta el inventario de
   bacheos del tramo, **entonces** se ven los tres, ordenados por progresiva ascendente, cada uno
   con su progresiva, área, fecha de registro y autor.
2. **Dado** un tramo sin bacheos, **cuando** se consulta su inventario de bacheos, **entonces** se
   obtiene una lista vacía, no un error.
3. **Dado** dos tramos con bacheos, **cuando** se consulta el inventario de uno, **entonces** no
   aparecen los bacheos del otro.

---

### Edge Cases

- Progresiva en el límite exacto del tramo: se acepta (escenario 1.3).
- Progresiva con más precisión que el metro (por ejemplo 12,3456 km): se rechaza indicando que la
  progresiva admite hasta tres decimales (metros).
- Área con más de dos decimales: se rechaza indicando que el área admite hasta dos decimales.
- El cliente envía fecha o autor propios: se ignoran y se usan los del servidor (escenario 1.2).
- Pedido sin identidad autenticada: se rechaza; no puede registrarse un bacheo sin autor.
- Dos personas registran a la vez bacheos sobre el mismo tramo: ambos quedan registrados, sin
  pérdida de ninguno.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: El sistema DEBE permitir a una persona de carga autenticada registrar un bacheo
  sobre un tramo existente, informando el tramo, la progresiva y el área.
- **FR-002**: El sistema DEBE rechazar el registro si el tramo indicado no existe.
- **FR-003**: El sistema DEBE rechazar el registro si la progresiva está fuera del rango del tramo
  (menor que su progresiva inicial o mayor que su progresiva final); los extremos son válidos.
- **FR-004**: El sistema DEBE expresar la progresiva en kilómetros con hasta tres decimales y
  rechazar valores con mayor precisión.
- **FR-005**: El sistema DEBE exigir un área mayor que cero, en metros cuadrados con hasta dos
  decimales, y rechazar el resto.
- **FR-006**: El sistema DEBE rechazar el registro si falta la progresiva o el área.
- **FR-007**: Ante un rechazo, el sistema DEBE informar todos los datos con problema y su motivo,
  y NO DEBE registrar nada.
- **FR-008**: El sistema DEBE registrar en cada bacheo la fecha y hora de registro, tomada del reloj
  del servidor, y el autor, tomado de la identidad autenticada, ignorando los valores que informe
  el cliente.
- **FR-009**: El sistema DEBE permitir más de un bacheo en la misma progresiva de un mismo tramo;
  cada registro es un bacheo distinto.
- **FR-010**: El sistema DEBE devolver, al registrar con éxito, el bacheo creado con su
  identificador, tramo, progresiva, área, fecha y autor.
- **FR-011**: El sistema DEBE permitir consultar los bacheos de un tramo, ordenados por progresiva
  ascendente, mostrando sólo los de ese tramo.

### Key Entities *(include if feature involves data)*

- **Tramo**: Segmento de la red vial ya existente en el inventario. Para esta funcionalidad
  importan su identificador y su rango de progresivas (inicial y final, en km).
- **Bacheo**: Intervención puntual de reparación sobre un tramo. Atributos: identificador, tramo al
  que pertenece, progresiva (km, hasta tres decimales, dentro del rango del tramo), área (m², mayor
  que cero, hasta dos decimales), fecha y hora de registro y autor. Un tramo tiene cero o más
  bacheos; un bacheo pertenece a exactamente un tramo.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Una persona de carga registra un bacheo válido en menos de 1 minuto desde que tiene
  los datos a mano.
- **SC-002**: El 100 % de los bacheos registrados tienen tramo existente, progresiva dentro del
  tramo, área mayor que cero, fecha y autor.
- **SC-003**: El 100 % de los intentos con datos inválidos se rechazan sin dejar ningún registro, y
  el mensaje permite a la persona identificar qué corregir sin ayuda.
- **SC-004**: Un bacheo registrado aparece en la consulta del inventario de su tramo de inmediato
  (en la consulta siguiente al alta).
- **SC-005**: Cada criterio de aceptación de esta especificación tiene al menos una prueba o una
  demostración asociada.

## Assumptions

- Los tramos ya existen y se cargan por otra funcionalidad; esta no crea, modifica ni da de baja
  tramos. Cada tramo tiene definido su rango de progresivas (inicial y final).
- El bacheo se ubica en un punto del tramo (una sola progresiva), no en un rango de progresivas.
- La progresiva es absoluta (la misma referencia que usa el tramo), en kilómetros, no relativa al
  inicio del tramo.
- El área es la superficie reparada, en metros cuadrados. No se valida contra el ancho de la
  calzada porque ese dato no forma parte de esta funcionalidad.
- La fecha que se registra es la del alta en el sistema; la fecha de ejecución en obra, el tipo de
  material, la profundidad y la geometría del bacheo quedan fuera de alcance.
- Modificar o dar de baja un bacheo queda fuera de alcance.
- «Persona de carga» es cualquier usuario autenticado con permiso de carga; la gestión de usuarios
  y permisos ya existe o se resuelve aparte.
- Los datos de los ejemplos son ILUSTRATIVOS.
