# Feature Specification: Alta de tramos

**Feature Branch**: `001-alta-tramos` (sin rama propia; se trabaja sobre `main`)

**Created**: 2026-12-09

**Status**: Draft

**Input**: User description: "Agregá el alta de tramos."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Registrar un tramo nuevo (Priority: P1)

Como operador del inventario vial, quiero registrar un tramo nuevo con sus datos y su trazado,
para que forme parte del inventario de activos viales y pueda consultarse y gestionarse después.

**Why this priority**: es la operación mínima que crea un activo; sin tramos registrados no hay
inventario sobre el cual trabajar. Por el orden que fija la constitución (regla, después API,
después pantalla), esta historia se entrega y demuestra primero a través de la API.

**Independent Test**: se envía un tramo válido a la API y se verifica que queda registrado, que
la respuesta devuelve su identificación y sus datos, y que tiene fecha y autor del alta.

**Acceptance Scenarios**:

1. **Given** un operador autenticado y autorizado, y ningún tramo con el código `T-0001`,
   **When** registra el tramo `T-0001` con todos sus datos obligatorios válidos,
   **Then** el tramo queda registrado y la respuesta devuelve sus datos tal como quedaron guardados.
2. **Given** un tramo recién registrado,
   **When** se consulta su registro,
   **Then** figuran la fecha y hora del alta tomadas del reloj del servidor y como autor el
   operador autenticado que lo registró.
3. **Given** un operador que en su solicitud informa una fecha de alta o un autor distintos,
   **When** registra el tramo,
   **Then** el sistema ignora esos valores y registra la fecha del servidor y el operador autenticado.

---

### User Story 2 - Rechazar un tramo inválido con un motivo claro (Priority: P1)

Como operador del inventario vial, quiero que el sistema rechace un tramo con datos inválidos y
me diga qué está mal, para corregirlo sin cargar información incorrecta en el inventario.

**Why this priority**: un alta que acepta datos incoherentes contamina el inventario; la
validación es parte inseparable de la regla del alta.

**Independent Test**: se envían a la API tramos con cada tipo de error y se verifica que ninguno
queda registrado y que cada respuesta indica el campo y el motivo del rechazo.

**Acceptance Scenarios**:

1. **Given** un tramo ya registrado con el código `T-0001`,
   **When** se intenta registrar otro tramo con el código `T-0001`,
   **Then** el alta se rechaza indicando que el código ya existe, y el inventario no cambia.
2. **Given** un tramo cuya progresiva final es menor o igual a la inicial,
   **When** se intenta registrar,
   **Then** el alta se rechaza indicando que la progresiva final debe ser mayor que la inicial.
3. **Given** un tramo sin trazado, con un trazado de un solo punto o con un trazado que se corta
   a sí mismo,
   **When** se intenta registrar,
   **Then** el alta se rechaza indicando que el trazado no es una línea válida.
4. **Given** un tramo al que le falta un dato obligatorio,
   **When** se intenta registrar,
   **Then** el alta se rechaza indicando cada dato faltante.
5. **Given** un tramo ya registrado en la ruta `RN-3` entre las progresivas 10,000 y 20,000,
   **When** se intenta registrar otro tramo de la ruta `RN-3` entre 15,000 y 25,000,
   **Then** [NEEDS CLARIFICATION: ¿qué pasa si el nuevo tramo se superpone con otro de la misma
   ruta? ¿se rechaza, se acepta con advertencia o se acepta sin más?]
6. **Given** un usuario no autenticado, o autenticado sin permiso para dar altas,
   **When** intenta registrar un tramo,
   **Then** el alta se rechaza y el inventario no cambia.

---

### User Story 3 - Dar de alta un tramo desde el panel (Priority: P2)

Como operador del inventario vial, quiero cargar un tramo desde una pantalla del panel, para
registrarlo sin depender de otra herramienta que llame a la API.

**Why this priority**: aporta comodidad de uso, pero depende de que el alta esté expuesta y
probada en la API (historias 1 y 2), como exige la constitución.

**Independent Test**: desde el panel se completa el formulario de alta con un tramo válido y se
verifica que queda registrado; luego con uno inválido y se verifica que se muestran los motivos.

**Acceptance Scenarios**:

1. **Given** un operador autorizado en la pantalla de alta de tramos,
   **When** completa los datos y el trazado de un tramo válido y confirma,
   **Then** ve la confirmación con el código del tramo registrado.
2. **Given** un operador autorizado en la pantalla de alta de tramos,
   **When** confirma un tramo con datos inválidos,
   **Then** ve, junto a cada dato, el mismo motivo de rechazo que devuelve la API, y los datos que
   ya cargó se conservan para corregirlos.

---

### Edge Cases

- Dos operadores registran al mismo tiempo tramos con el mismo código: sólo uno queda
  registrado; el otro recibe el rechazo por código duplicado.
- El código se informa con espacios al principio o al final, o con distinta combinación de
  mayúsculas y minúsculas que uno existente: se recortan los espacios y la comparación de
  duplicados no distingue mayúsculas de minúsculas.
- Progresivas negativas: se rechazan.
- Trazado con coordenadas fuera del rango válido de latitud y longitud: se rechaza.
- La longitud del trazado no coincide con la diferencia de progresivas: se acepta (la
  progresiva es una referencia de ruta, no una medición del trazado).
- La conexión con el panel se corta antes de confirmar: no se registra nada parcial.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: El sistema DEBE permitir registrar un tramo con estos datos obligatorios: código,
  ruta a la que pertenece, progresiva inicial, progresiva final y trazado geográfico (una línea).
- **FR-002**: El sistema DEBE permitir registrar además estos datos opcionales: denominación
  (nombre descriptivo) y observaciones.
- **FR-003**: El sistema DEBE rechazar el alta si el código ya existe, sin distinguir mayúsculas
  de minúsculas y sin contar espacios al principio o al final.
- **FR-004**: El sistema DEBE rechazar el alta si la progresiva final no es mayor que la inicial,
  o si alguna es negativa.
- **FR-005**: El sistema DEBE rechazar el alta si el trazado no es una línea válida: menos de dos
  puntos distintos, cortes consigo misma o coordenadas fuera de rango.
- **FR-006**: Ante un tramo de la misma ruta cuyas progresivas se superponen con las de otro
  registrado, el sistema DEBE [NEEDS CLARIFICATION: rechazar el alta, aceptarla con advertencia o
  aceptarla sin más].
- **FR-007**: Cada rechazo DEBE indicar el dato afectado y el motivo, y DEBE informar todos los
  errores de validación juntos, no de a uno.
- **FR-008**: Un alta rechazada NO DEBE dejar ningún registro, ni siquiera parcial.
- **FR-009**: El sistema DEBE registrar en cada alta la fecha y hora (del reloj del servidor) y
  el autor (la identidad autenticada), ignorando cualquier valor de fecha o autor que informe
  quien la solicita.
- **FR-010**: Sólo DEBEN poder dar de alta tramos [NEEDS CLARIFICATION: ¿cualquier usuario
  autenticado o sólo quienes tengan un permiso específico de edición del inventario?]; el resto
  de los pedidos se rechaza.
- **FR-011**: El alta DEBE estar disponible a través de la API, documentada con sus datos de
  entrada, de salida y sus respuestas de error.
- **FR-012**: El panel DEBE ofrecer una pantalla de alta de tramos que use la misma regla que la
  API y muestre los mismos motivos de rechazo.
- **FR-013**: Tras un alta exitosa, el sistema DEBE devolver el tramo tal como quedó registrado,
  incluyendo su fecha y autor de alta.

### Key Entities

- **Tramo**: porción continua de una ruta que se inventaría como activo vial. Atributos: código
  (único), ruta, progresiva inicial y final (en kilómetros), trazado geográfico (línea),
  denominación y observaciones opcionales, fecha y autor del alta.
- **Ruta**: vía a la que pertenece el tramo, identificada por su designación (por ejemplo,
  `RN-3`). En esta funcionalidad es un dato informado en el alta, no un registro gestionado
  aparte.
- **Registro de auditoría del alta**: fecha y hora del servidor y autor autenticado asociados a
  cada tramo registrado.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Un operador registra un tramo válido desde el panel en menos de 2 minutos,
  partiendo de tener los datos y el trazado a mano.
- **SC-002**: El 100 % de los tramos registrados tiene fecha y autor del alta asignados por el
  sistema; ninguno conserva valores informados por quien lo cargó.
- **SC-003**: El 100 % de los intentos con cada tipo de dato inválido enumerado en FR-003 a FR-006
  se rechaza sin dejar registro.
- **SC-004**: En cada rechazo, el operador identifica qué corregir sin ayuda externa: cada motivo
  nombra el dato afectado.
- **SC-005**: Cada criterio de aceptación de las historias 1 a 3 tiene al menos una prueba o una
  demostración que lo verifica.

## Assumptions

- Esta funcionalidad cubre sólo el alta; la consulta, modificación y baja de tramos quedan para
  funcionalidades posteriores (salvo la respuesta del alta, que devuelve el tramo registrado).
- Las progresivas se expresan en kilómetros con hasta tres decimales (precisión de metro).
- El trazado se expresa en coordenadas geográficas de latitud y longitud (WGS 84).
- La ruta es un dato de texto del tramo; no existe todavía un catálogo de rutas que validar.
- El trazado se carga ingresando sus puntos (o pegándolos en un formato de texto estándar); el
  dibujo sobre un mapa interactivo queda fuera del alcance de esta funcionalidad.
- Existe o se incorporará un mecanismo de autenticación que identifique al operador; su diseño
  no es parte de esta especificación, pero el alta depende de él para registrar al autor.
- Los datos de prueba y demostración son ilustrativos y no representan activos reales.
