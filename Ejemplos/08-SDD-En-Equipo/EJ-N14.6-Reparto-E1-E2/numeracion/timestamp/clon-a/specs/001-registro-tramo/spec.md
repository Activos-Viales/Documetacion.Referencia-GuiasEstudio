# Feature Specification: Registro de tramo

**Feature Branch**: `20261210-010324-registro-tramo`

**Created**: 2026-12-10

**Status**: Draft

**Input**: User description: "Como persona de carga, quiero registrar un tramo con su código, su superficie y sus progresivas, para que quede en la red y se pueda consultar."

> Los datos de los ejemplos (códigos, progresivas, personas) son ILUSTRATIVOS.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Registrar un tramo (Priority: P1)

Como persona de carga, quiero registrar un tramo indicando su código, su tipo de superficie y sus
progresivas de inicio y de fin, para que el tramo quede incorporado a la red vial.

**Why this priority**: Sin el alta no hay tramos en la red; es la puerta de entrada de todos los
datos y la condición previa de cualquier consulta.

**Independent Test**: Se registra un tramo con datos válidos y el sistema confirma el alta
devolviendo los datos guardados, incluida la fecha y el autor del registro. Se registran además
casos inválidos y se comprueba que cada uno se rechaza sin guardar nada.

**Acceptance Scenarios**:

1. **Dado** que no existe un tramo con código `T-0001`, **cuando** la persona de carga registra el
   tramo `T-0001` con superficie «asfalto», progresiva de inicio 12+350 y de fin 18+000,
   **entonces** el tramo queda registrado y la confirmación muestra esos mismos datos, la longitud
   de 5,650 km, la fecha y hora del registro y el autor.
2. **Dado** que ya existe un tramo con código `T-0001`, **cuando** la persona de carga intenta
   registrar otro tramo con código `T-0001` (o `t-0001`), **entonces** el alta se rechaza con un
   mensaje que indica que el código ya está en uso y la red no cambia.
3. **Dado** un alta en la que la progresiva de fin (10+000) es menor o igual que la de inicio
   (10+000), **cuando** la persona de carga la envía, **entonces** se rechaza con un mensaje que
   indica que la progresiva de fin debe ser mayor que la de inicio y no se guarda nada.
4. **Dado** un alta a la que le falta el código, la superficie o alguna de las progresivas,
   **cuando** la persona de carga la envía, **entonces** se rechaza indicando cada dato faltante y
   no se guarda nada.
5. **Dado** un alta con una superficie que no pertenece al catálogo (por ejemplo «adoquín
   dorado»), **cuando** la persona de carga la envía, **entonces** se rechaza indicando los
   valores admitidos y no se guarda nada.
6. **Dado** un alta en la que quien carga informa por su cuenta una fecha o un autor,
   **cuando** el tramo se registra, **entonces** se guardan la fecha del sistema y la identidad de
   quien está autenticado, y los valores informados se ignoran.

---

### User Story 2 - Consultar un tramo por su código (Priority: P2)

Como persona que usa la red, quiero consultar un tramo por su código para ver su superficie, sus
progresivas y quién lo registró y cuándo.

**Why this priority**: Es la razón de registrar: el dato cargado tiene que poder leerse. Depende
de que exista al menos un tramo registrado.

**Independent Test**: Con un tramo ya registrado, se consulta por su código y se comparan los
datos devueltos con los cargados; se consulta un código inexistente y se comprueba el aviso.

**Acceptance Scenarios**:

1. **Dado** que el tramo `T-0001` está registrado, **cuando** se consulta el código `T-0001`,
   **entonces** se muestran su código, superficie, progresivas de inicio y de fin, longitud, fecha
   de registro y autor, idénticos a los del alta.
2. **Dado** que el tramo `T-0001` está registrado, **cuando** se consulta `t-0001`, **entonces**
   se obtiene el mismo tramo.
3. **Dado** que no existe ningún tramo con código `T-9999`, **cuando** se consulta ese código,
   **entonces** se informa que el tramo no existe.

---

### User Story 3 - Ver los tramos de la red (Priority: P3)

Como persona que usa la red, quiero ver el listado de los tramos registrados para saber qué
contiene la red.

**Why this priority**: Facilita la verificación de la carga y la búsqueda de códigos, pero la
consulta individual (P2) ya cubre la necesidad mínima.

**Independent Test**: Con varios tramos registrados, se pide el listado y se comprueba que
aparecen todos, ordenados por código.

**Acceptance Scenarios**:

1. **Dado** que están registrados los tramos `T-0002` y `T-0001`, **cuando** se pide el listado,
   **entonces** aparecen ambos, ordenados por código (`T-0001`, `T-0002`), cada uno con su
   superficie y sus progresivas.
2. **Dado** que la red no tiene tramos, **cuando** se pide el listado, **entonces** se informa
   que no hay tramos registrados.

---

### Edge Cases

- Código con espacios al principio o al final (` T-0001 `): se quitan antes de validar y de
  comparar con los existentes.
- Dos altas simultáneas con el mismo código: sólo una queda registrada; la otra se rechaza por
  código en uso.
- Progresiva de inicio 0+000: es válida (inicio de la ruta).
- Progresiva negativa: se rechaza.
- Progresiva con más precisión que el metro (por ejemplo 12+350,4): se rechaza indicando que la
  precisión es el metro.
- Código más largo que el máximo admitido o con caracteres no permitidos: se rechaza indicando la
  regla del código.
- Un alta rechazada nunca deja datos parciales en la red.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: El sistema DEBE permitir a una persona con rol de carga registrar un tramo con
  código, tipo de superficie, progresiva de inicio y progresiva de fin.
- **FR-002**: El código DEBE ser obligatorio, tener entre 1 y 20 caracteres (letras, dígitos y
  guiones), se guarda en mayúsculas sin espacios al principio ni al final, y DEBE ser único en la
  red sin distinguir mayúsculas de minúsculas.
- **FR-003**: La superficie DEBE ser obligatoria y tomar uno de los valores del catálogo:
  asfalto, hormigón, ripio o tierra.
- **FR-004**: Las progresivas DEBEN ser obligatorias, expresarse en kilómetros con precisión de
  metro (formato km+metros, por ejemplo 12+350), ser mayores o iguales que cero, y la de fin DEBE
  ser estrictamente mayor que la de inicio.
- **FR-005**: El sistema DEBE informar la longitud del tramo como la diferencia entre la
  progresiva de fin y la de inicio; la longitud no se carga.
- **FR-006**: Ante un alta inválida, el sistema DEBE rechazarla completa, sin guardar nada, e
  indicar cada dato que no cumple su regla.
- **FR-007**: Todo alta DEBE registrar la fecha y hora y el autor, asignados por el sistema (reloj
  del sistema e identidad autenticada); los valores que informe quien carga se ignoran.
- **FR-008**: El sistema DEBE permitir consultar un tramo por su código, sin distinguir
  mayúsculas de minúsculas, mostrando todos sus datos, incluidos fecha y autor del registro.
- **FR-009**: El sistema DEBE informar explícitamente cuando el código consultado no existe.
- **FR-010**: El sistema DEBE permitir listar los tramos registrados ordenados por código.
- **FR-011**: Sólo las personas autenticadas con rol de carga pueden registrar tramos; cualquier
  persona autenticada puede consultarlos y listarlos.
- **FR-012**: Las reglas de validación del tramo DEBEN comportarse igual sin importar por qué
  medio se haga el alta.

### Key Entities *(include if feature involves data)*

- **Tramo**: segmento de la red vial. Atributos: código (identificador único en la red), tipo de
  superficie, progresiva de inicio, progresiva de fin, longitud (derivada), fecha y hora de
  registro, autor del registro.
- **Tipo de superficie**: catálogo cerrado del material de la calzada (asfalto, hormigón, ripio,
  tierra).
- **Red vial**: conjunto de todos los tramos registrados; es lo que se consulta y se lista.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Una persona de carga completa el alta de un tramo en menos de 1 minuto desde que
  abre el formulario.
- **SC-002**: Un tramo recién registrado puede consultarse por su código de inmediato (en menos de
  2 segundos tras la confirmación del alta).
- **SC-003**: El 100 % de las altas inválidas de los escenarios de aceptación se rechazan, sin
  dejar datos guardados, y el mensaje identifica el dato en falta o incorrecto.
- **SC-004**: La red nunca contiene dos tramos con el mismo código, incluso con altas
  simultáneas.
- **SC-005**: El 100 % de los tramos registrados tienen fecha y autor asignados por el sistema.
- **SC-006**: Al menos 9 de cada 10 personas de carga completan su primera alta sin ayuda.

## Assumptions

- «Superficie» se interpreta como el tipo de superficie de rodadura (material de la calzada), no
  como un área. El catálogo inicial es asfalto, hormigón, ripio y tierra.
- Las progresivas se miden en kilómetros desde el origen de la ruta, con precisión de metro, en el
  formato habitual km+metros.
- En esta historia el tramo no se asocia a una ruta ni lleva geometría (trazado); por eso no se
  controla la superposición de progresivas entre tramos. La geometría y la pertenencia a una ruta
  quedan para historias posteriores.
- Modificar y dar de baja tramos queda fuera del alcance de esta historia.
- La identificación de personas y los roles (carga, consulta) los provee el mecanismo de
  autenticación del sistema; esta historia no lo define.
- Fecha y hora se registran con la hora del sistema; se muestran en la zona horaria del
  organismo.
