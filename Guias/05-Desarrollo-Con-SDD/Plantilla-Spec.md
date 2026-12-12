# Plantilla de spec (guía 5)

**Para qué sirve.** Para escribir, o para revisar, la spec de una funcionalidad: qué debe hacer el sistema y por qué, sin decir con qué tecnología. Cada sección trae la pregunta que la completa.

**De dónde sale.** Es la plantilla de Spec Kit, `templates/spec-template.md`, en la etiqueta `v1.4.9` (commit `37ab63b`): https://github.com/github/spec-kit/blob/v1.4.9/templates/spec-template.md, consultada el 9/12/2026. El bloque de abajo la copia sin cambios, en inglés, como la usa la herramienta. Los comentarios en español son de esta guía. La licencia de Spec Kit va al pie.

**Cómo se usa.** No se llena a mano. El comando `/speckit.specify` (en Claude Code, `/speckit-specify`) copia esta plantilla a `specs/NNN-nombre/spec.md` y la llena a partir de la frase que le das. La plantilla te sirve dos veces:
- **antes,** para escribir una frase que le dé al agente con qué llenar cada sección: quién, qué quiere, para qué y qué pruebas pedís;
- **después,** para revisar la spec que devolvió, sección por sección, con las preguntas de la tabla y la lista de verificación del final.

Se presenta en la guía, en T-N8.2.2, parte 7. El modelo terminado es la spec del alta de tramo: la de EJ-N8.6 (`Ejemplos/05-SDD/EJ-N8.6-Spec-E1/specs/001-alta-tramo/spec.md`) y, aclarada con clarify, la de EJ-N8.7 (`Ejemplos/05-SDD/EJ-N8.7-Clarify-E1/specs/001-alta-tramo/spec.md`).

## La plantilla original

Los marcadores entre corchetes (`[FEATURE NAME]`, `[DATE]`…) los reemplaza el agente. `$ARGUMENTS` es la frase que escribiste después del comando. Los comentarios `<!-- … -->` son instrucciones para el agente.

```markdown
# Feature Specification: [FEATURE NAME]

**Feature Branch**: `[###-feature-name]`

**Created**: [DATE]

**Status**: Draft

**Input**: User description: "$ARGUMENTS"

## User Scenarios & Testing *(mandatory)*

<!--
  IMPORTANT: User stories should be PRIORITIZED as user journeys ordered by importance.
  Each user story/journey must be INDEPENDENTLY TESTABLE - meaning if you implement just ONE of them,
  you should still have a viable MVP (Minimum Viable Product) that delivers value.

  Assign priorities (P1, P2, P3, etc.) to each story, where P1 is the most critical.
  Think of each story as a standalone slice of functionality that can be:
  - Developed independently
  - Tested independently
  - Deployed independently
  - Demonstrated to users independently
-->

### User Story 1 - [Brief Title] (Priority: P1)

[Describe this user journey in plain language]

**Why this priority**: [Explain the value and why it has this priority level]

**Independent Test**: [Describe how this can be tested independently - e.g., "Can be fully tested by [specific action] and delivers [specific value]"]

**Acceptance Scenarios**:

1. **Given** [initial state], **When** [action], **Then** [expected outcome]
2. **Given** [initial state], **When** [action], **Then** [expected outcome]

---

### User Story 2 - [Brief Title] (Priority: P2)

[Describe this user journey in plain language]

**Why this priority**: [Explain the value and why it has this priority level]

**Independent Test**: [Describe how this can be tested independently]

**Acceptance Scenarios**:

1. **Given** [initial state], **When** [action], **Then** [expected outcome]

---

### User Story 3 - [Brief Title] (Priority: P3)

[Describe this user journey in plain language]

**Why this priority**: [Explain the value and why it has this priority level]

**Independent Test**: [Describe how this can be tested independently]

**Acceptance Scenarios**:

1. **Given** [initial state], **When** [action], **Then** [expected outcome]

---

[Add more user stories as needed, each with an assigned priority]

### Edge Cases

<!--
  ACTION REQUIRED: The content in this section represents placeholders.
  Fill them out with the right edge cases.
-->

- What happens when [boundary condition]?
- How does system handle [error scenario]?

## Requirements *(mandatory)*

<!--
  ACTION REQUIRED: The content in this section represents placeholders.
  Fill them out with the right functional requirements.
-->

### Functional Requirements

- **FR-001**: System MUST [specific capability, e.g., "allow users to create accounts"]
- **FR-002**: System MUST [specific capability, e.g., "validate email addresses"]
- **FR-003**: Users MUST be able to [key interaction, e.g., "reset their password"]
- **FR-004**: System MUST [data requirement, e.g., "persist user preferences"]
- **FR-005**: System MUST [behavior, e.g., "log all security events"]

*Example of marking unclear requirements:*

- **FR-006**: System MUST authenticate users via [NEEDS CLARIFICATION: auth method not specified - email/password, SSO, OAuth?]
- **FR-007**: System MUST retain user data for [NEEDS CLARIFICATION: retention period not specified]

### Key Entities *(include if feature involves data)*

- **[Entity 1]**: [What it represents, key attributes without implementation]
- **[Entity 2]**: [What it represents, relationships to other entities]

## Success Criteria *(mandatory)*

<!--
  ACTION REQUIRED: Define measurable success criteria.
  These must be technology-agnostic and measurable.
-->

### Measurable Outcomes

- **SC-001**: [Measurable metric, e.g., "Users can complete account creation in under 2 minutes"]
- **SC-002**: [Measurable metric, e.g., "System handles 1000 concurrent users without degradation"]
- **SC-003**: [User satisfaction metric, e.g., "90% of users successfully complete primary task on first attempt"]
- **SC-004**: [Business metric, e.g., "Reduce support tickets related to [X] by 50%"]

## Assumptions

<!--
  ACTION REQUIRED: The content in this section represents placeholders.
  Fill them out with the right assumptions based on reasonable defaults
  chosen when the feature description did not specify certain details.
-->

- [Assumption about target users, e.g., "Users have stable internet connectivity"]
- [Assumption about scope boundaries, e.g., "Mobile support is out of scope for v1"]
- [Assumption about data/environment, e.g., "Existing authentication system will be reused"]
- [Dependency on existing system/service, e.g., "Requires access to the existing user profile API"]
```

## Qué pregunta completa cada sección

«Obligatoria» es lo que marca la plantilla con *(mandatory)*. La última columna muestra cómo quedó cada sección en la spec del alta de tramo (E1), con sus datos ILUSTRATIVOS.

| Sección de la plantilla | ¿Obligatoria? | Pregunta que la completa | En el alta de tramo (EJ-N8.6 → EJ-N8.7) |
| --- | --- | --- | --- |
| Encabezado: `Feature Specification`, `Feature Branch`, `Created`, `Status`, `Input` | La llena el comando | ¿Cómo se llama la funcionalidad, cuándo se escribió y con qué frase se pidió? | «Alta de tramo de ruta», carpeta `001-alta-tramo`, la frase literal en `Input`. `Feature Branch` dice `001-alta-tramo` aunque no se creó ninguna rama (ver T-N8.2.2, parte 4) |
| `User Story n - [título] (Priority: Pn)` | Sí, dentro de «User Scenarios & Testing» | ¿Qué recorrido de un usuario entrega valor por sí solo, y cuál importa más? | Tres historias: P1 «Dar de alta un tramo válido», P1 «Rechazar un tramo inválido», P2 consultar |
| `Why this priority` | Sí | ¿Por qué esta historia va antes que las otras? | P1 del alta: «sin alta no hay red» |
| `Independent Test` | Sí | ¿Cómo se prueba esta historia sola, sin construir las demás? | Dar de alta un tramo válido y ver que queda guardado igual, con fecha y autor del sistema |
| `Acceptance Scenarios` (**Given**, **When**, **Then**) | Sí | ¿Qué dato de partida, qué acción y qué resultado se puede ver? Uno por regla | 20 escenarios en EJ-N8.6, numerados `CA-1.1` a `CA-3.4`, cada uno con la clase de prueba que lo cubre |
| `Edge Cases` | Sí | ¿Qué pasa en los bordes: límites, errores, dos pedidos a la vez? | Progresiva de origen 0 se acepta; destino igual a origen se rechaza; dos altas simultáneas con el mismo código |
| `Functional Requirements` (`FR-###`, «System MUST…») | Sí, dentro de «Requirements» | ¿Qué capacidad DEBE tener el sistema, dicha sin tecnología? | `FR-001` a `FR-016` en EJ-N8.6; clarify sumó `FR-017` (permisos) y `FR-018` (respuestas de la API) |
| `[NEEDS CLARIFICATION: …]` | No: hasta tres en toda la spec | ¿Qué no puede decidir el agente solo? El comando marca sólo lo que cumple tres condiciones: cambia mucho el alcance o la experiencia del usuario, admite varias lecturas razonables con consecuencias distintas y no tiene un valor por defecto razonable (`templates/commands/specify.md:128-131`). Lo demás lo supone y lo anota en `Assumptions` | Ninguna en EJ-N8.6 (el agente supuso); tres en la versión mala |
| `Key Entities` | Sólo si la funcionalidad tiene datos | ¿Qué cosas del dominio aparecen, y con qué atributos, sin tablas ni tipos? | Tramo, Ruta, Superficie y Red vial |
| `Success Criteria` (`SC-###`) | Sí | ¿Cómo se mide que la funcionalidad sirve, sin nombrar tecnología? | `SC-001`: el 100 % de los criterios con una prueba, todas en verde con un solo comando |
| `Assumptions` | No lo marca | ¿Qué se dio por supuesto, y qué queda fuera de alcance? | En EJ-N8.6, «La ruta se informa como dato del tramo (su designación) y no requiere un catálogo de rutas», que clarify corrigió; fuera de alcance: el trazado, la modificación y la baja |
| `## Clarifications` | No está en la plantilla: la agrega clarify | ¿Qué se preguntó, qué se respondió y cuándo? | `### Session 2026-12-09`, con cinco preguntas y sus respuestas |

## Lo que esta guía pide además (criterio de esta guía)

- **Las pruebas, pedidas en la frase.** La plantilla de tareas de Spec Kit dice «Tests are OPTIONAL - only include them if explicitly requested in the feature specification» (`templates/tasks-template.md:12`), y el comando de tareas suma una sola salida más: «Only generate test tasks if explicitly requested in the feature specification or if user requests TDD approach» (`templates/commands/tasks.md:148`). Si nadie las pide, en la spec o como TDD, no aparecen tareas de prueba. Por eso la frase las pide, y la spec las vuelve requisitos (`FR-013` a `FR-016` en EJ-N8.6).
- **Un id por criterio.** Numerar los escenarios (`CA-1.1`…) y anotar qué clase de prueba cubre cada uno permite armar después la matriz criterio → prueba (T-N8.4.1). La plantilla los numera por historia; el id lo agregó el agente porque la frase pedía que cada prueba nombrara su criterio.
- **Los datos del caso, contra el caso.** Formatos, catálogos y permisos se comparan con la hoja de requisitos (`01-Marco-De-Referencia/Caso-De-Estudio.md`). Lo que el agente completó por su cuenta y no coincide se corrige en clarify, con la respuesta de la hoja: clarify pregunta por lo que encuentra incompleto, y una regla supuesta con firmeza puede no parecerle una duda (T-N8.2.3).

## Lista de verificación

- [ ] `Input` trae la frase entera: quién, qué quiere, para qué y qué pruebas se piden.
- [ ] Cada historia tiene prioridad, el porqué, su prueba independiente y sus escenarios.
- [ ] Cada escenario tiene dato de partida, acción y resultado que se puede ver; hay uno por regla.
- [ ] Ningún requisito nombra lenguaje, marco ni estructura de código. Si uno lo hace porque se pidió (las pruebas contra la base real, por ejemplo), la excepción está anotada.
- [ ] Si se pidieron pruebas, están como requisitos.
- [ ] Los criterios de éxito se pueden medir y no nombran tecnología.
- [ ] Lo que queda afuera está en `Assumptions`.
- [ ] Cada dato del caso coincide con la hoja de requisitos; lo que el agente supuso está anotado para clarify.
- [ ] No hay más de tres `[NEEDS CLARIFICATION]`, y cada uno tiene respuesta antes del plan.
- [ ] La lista `checklists/requirements.md` está leída, pero no se toma como aprobación: en EJ-N8.6 dio 16 de 16 con cuatro reglas que no salen del caso.

## Aviso de licencia

La plantilla original de este archivo (el bloque de «La plantilla original») es parte de Spec Kit, de GitHub, etiqueta `v1.4.9`, y se distribuye con esta licencia (`LICENSE`, https://github.com/github/spec-kit/blob/v1.4.9/LICENSE). Los comentarios en español no son parte de Spec Kit.

```text
MIT License

Copyright GitHub, Inc.

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```
