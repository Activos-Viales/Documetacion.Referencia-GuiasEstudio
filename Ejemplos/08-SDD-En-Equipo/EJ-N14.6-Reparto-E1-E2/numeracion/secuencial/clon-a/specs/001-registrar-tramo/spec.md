# Feature Specification: Registrar un tramo de la red

**Feature Branch**: `001-registrar-tramo`

**Created**: 2026-12-10

**Status**: Draft

**Input**: User description: "Como persona de carga, quiero registrar un tramo con su código, su superficie y sus progresivas, para que quede en la red y se pueda consultar."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Dar de alta un tramo válido (Priority: P1)

Como persona de carga, quiero registrar un tramo indicando su código, su tipo de superficie y
sus progresivas inicial y final, para que el tramo quede incorporado a la red vial del organismo.

**Why this priority**: sin el alta no hay tramos en la red; es la primera capacidad del sistema
y la base de todas las demás.

**Independent Test**: se registra un tramo con datos válidos y se comprueba que el sistema lo
acepta y devuelve el tramo con los mismos datos, más la fecha y el autor del alta.

**Acceptance Scenarios**:

1. **Dado** que no existe ningún tramo con el código «T-0001», **cuando** la persona de carga
   registra el tramo «T-0001» con superficie «pavimento flexible», progresiva inicial 12,000 km
   y progresiva final 18,500 km, **entonces** el sistema lo registra y confirma el alta
   mostrando el código, la superficie, ambas progresivas y la longitud resultante (6,500 km).
2. **Dado** un alta exitosa, **cuando** se revisa el tramo registrado, **entonces** figura la
   fecha y hora del alta según el reloj del servidor y como autor la persona autenticada que lo
   cargó, aunque el pedido haya informado otros valores.

---

### User Story 2 - Rechazar un alta con datos inválidos (Priority: P1)

Como persona de carga, quiero que el sistema rechace un tramo con datos incompletos o
incoherentes y me diga qué corregir, para que la red no acumule tramos erróneos.

**Why this priority**: la calidad del inventario vial depende de que ningún tramo inválido
entre a la red; es inseparable del alta.

**Independent Test**: se intenta registrar cada caso inválido y se comprueba que el sistema lo
rechaza, indica el motivo por campo y no agrega ningún tramo a la red.

**Acceptance Scenarios**:

1. **Dado** que ya existe el tramo «T-0001», **cuando** la persona de carga registra otro tramo
   con el código «T-0001» (o «t-0001»), **entonces** el sistema rechaza el alta indicando que el
   código ya está en uso, y la red sigue teniendo un solo tramo «T-0001».
2. **Dado** un alta en curso, **cuando** la progresiva final es menor o igual que la inicial
   (por ejemplo, inicial 18,500 km y final 12,000 km), **entonces** el sistema rechaza el alta
   indicando que la progresiva final debe ser mayor que la inicial.
3. **Dado** un alta en curso, **cuando** falta el código, la superficie o alguna de las
   progresivas, **entonces** el sistema rechaza el alta e indica cada campo faltante.
4. **Dado** un alta en curso, **cuando** la superficie no pertenece a la lista de superficies
   admitidas, **entonces** el sistema rechaza el alta e informa los valores admitidos.
5. **Dado** un alta en curso, **cuando** alguna progresiva es negativa o tiene más de tres
   decimales, **entonces** el sistema rechaza el alta indicando el formato admitido.

---

### User Story 3 - Consultar los tramos de la red (Priority: P2)

Como persona de carga, quiero consultar un tramo por su código y ver el listado de tramos de la
red, para comprobar lo que se cargó.

**Why this priority**: completa el propósito de la historia («que se pueda consultar»), pero
depende de que antes exista el alta.

**Independent Test**: con tramos ya registrados, se consulta uno por código y se pide el
listado, y se comprueba que los datos coinciden con los cargados.

**Acceptance Scenarios**:

1. **Dado** que existe el tramo «T-0001», **cuando** se lo consulta por su código,
   **entonces** el sistema devuelve su código, superficie, progresivas, longitud, fecha y autor
   del alta.
2. **Dado** que no existe el tramo «T-9999», **cuando** se lo consulta por su código,
   **entonces** el sistema informa que el tramo no existe.
3. **Dado** que hay varios tramos registrados, **cuando** se pide el listado de la red,
   **entonces** el sistema devuelve todos los tramos ordenados por código.

---

### Edge Cases

- Código con espacios al principio o al final: se recortan antes de validar y de comparar.
- Código que sólo difiere en mayúsculas y minúsculas de uno existente: se considera repetido.
- Dos altas simultáneas con el mismo código: sólo una se registra; la otra se rechaza por
  código repetido.
- Progresivas iguales (tramo de longitud cero): se rechazan.
- Progresiva inicial 0,000 km: es válida.
- Listado de la red sin tramos: devuelve una lista vacía, no un error.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: El sistema DEBE permitir a una persona de carga autenticada registrar un tramo con
  código, superficie, progresiva inicial y progresiva final.
- **FR-002**: El código DEBE ser obligatorio, de 1 a 20 caracteres (letras, dígitos y guiones),
  y único en la red sin distinguir mayúsculas de minúsculas; se guarda en mayúsculas y sin
  espacios en los extremos.
- **FR-003**: La superficie DEBE ser obligatoria y tomarse de una lista cerrada: pavimento
  flexible, pavimento rígido, ripio, tierra.
- **FR-004**: Las progresivas DEBEN ser obligatorias, expresarse en kilómetros con hasta tres
  decimales (precisión de un metro), ser mayores o iguales a cero, y la final DEBE ser
  estrictamente mayor que la inicial.
- **FR-005**: El sistema DEBE calcular la longitud del tramo como la diferencia entre la
  progresiva final y la inicial y mostrarla en el alta y en la consulta.
- **FR-006**: Ante datos inválidos, el sistema DEBE rechazar el alta completa, no registrar
  nada e informar cada motivo de rechazo asociado al campo correspondiente.
- **FR-007**: El sistema DEBE registrar en cada alta la fecha y hora (reloj del servidor) y el
  autor (identidad autenticada), ignorando cualquier valor de fecha o autor enviado por quien
  carga.
- **FR-008**: El sistema DEBE garantizar la unicidad del código aun ante altas simultáneas.
- **FR-009**: El sistema DEBE permitir consultar un tramo por su código e informar
  explícitamente cuando no existe.
- **FR-010**: El sistema DEBE permitir listar todos los tramos de la red ordenados por código.
- **FR-011**: El alta y la consulta DEBEN estar disponibles tanto para otros sistemas
  (servicio documentado) como para la persona de carga (pantalla del panel), con las mismas
  reglas en ambos casos.

### Key Entities

- **Tramo**: porción de la red vial identificada por un código único. Atributos: código,
  superficie, progresiva inicial, progresiva final, longitud (derivada), fecha de alta y autor
  del alta.
- **Superficie**: tipo de capa de rodamiento del tramo; valor de una lista cerrada (pavimento
  flexible, pavimento rígido, ripio, tierra).
- **Red vial**: el conjunto de todos los tramos registrados; en esta funcionalidad es la
  colección consultable de tramos, sin estructura adicional.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Una persona de carga registra un tramo válido en menos de 1 minuto desde que abre
  el formulario de alta.
- **SC-002**: El 100 % de los casos inválidos de los escenarios de aceptación se rechazan y
  ninguno deja un tramo registrado.
- **SC-003**: El 100 % de los tramos registrados tienen fecha y autor asignados por el sistema.
- **SC-004**: Un tramo registrado se puede consultar por código inmediatamente después del
  alta, y la consulta responde en menos de 2 segundos con hasta 10 000 tramos en la red.
- **SC-005**: Ante 10 intentos simultáneos de alta con el mismo código, queda exactamente un
  tramo registrado.

## Assumptions

- El tramo no se asocia todavía a una ruta ni se controla el solapamiento de progresivas entre
  tramos; eso queda para una funcionalidad posterior.
- El alta no incluye la geometría (trazado en el mapa) del tramo; se agregará en una
  funcionalidad posterior.
- La modificación y la baja de tramos quedan fuera de alcance; sólo se cubren alta y consulta.
- La lista de superficies es fija en esta versión; no se administra desde el sistema.
- La identidad autenticada la provee el mecanismo de autenticación del organismo; esta
  funcionalidad sólo la usa para registrar el autor. Toda persona autenticada con rol de carga
  puede dar altas, y cualquier persona autenticada puede consultar.
- Los datos de los ejemplos (códigos, progresivas) son ILUSTRATIVOS.
