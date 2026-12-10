# Listas de verificación · Guía 5, SDD (Spec Kit)

Estas listas **no enseñan**: son las de la guía, copiadas tal como están para tenerlas a mano al producir o revisar un artefacto. Cada una remite a su tema, donde está qué significa cada casilla y por qué. Se usan después de haber leído el tema, no en su lugar.

La guía 5 no tiene anexo propio y manda aquí sus listas de verificación: la de cada tema, que cierra su parte 7.

**Índice.**
- [T-N8.0.1 De una funcionalidad a la spec](#t-n8-0-1-lista)
- [T-N8.0.5 Las capas de la estructura](#t-n8-0-5-lista)
- [T-N8.0.6 Quién orquesta: las variantes](#t-n8-0-6-lista)
- [T-N8.0.4 Quién hace qué en cada paso](#t-n8-0-4-lista)
- [T-N8.0.3 Ubicarse: qué paso aplico](#t-n8-0-3-lista)
- [T-N8.1.1 SDD y sus vecinos](#t-n8-1-1-lista)
- [T-N8.1.3 El ciclo estándar](#t-n8-1-3-lista)
- [T-N8.1.2 Los tres niveles](#t-n8-1-2-lista)
- [T-N8.2.1 Constitución](#t-n8-2-1-lista)
- [T-N8.2.2 Specify](#t-n8-2-2-lista)
- [T-N8.2.3 Clarify](#t-n8-2-3-lista)
- [T-N8.3.1 Plan](#t-n8-3-1-lista)
- [T-N8.3.2 Tareas](#t-n8-3-2-lista)
- [T-N8.3.4 Checklist y analyze](#t-n8-3-4-lista)
- [T-N8.3.3 Implementar con un agente](#t-n8-3-3-lista)
- [T-N8.4.4 Converge](#t-n8-4-4-lista)
- [T-N8.4.1 Verificación de conformidad](#t-n8-4-1-lista)
- [T-N8.4.3 Revisión humana y firma](#t-n8-4-3-lista)
- [T-N8.4.2 Deriva: el cambio entra por la spec](#t-n8-4-2-lista)

## El mapa de la estructura: de una funcionalidad al código (U-N8.0)

<a id="t-n8-0-1-lista"></a>
### De una funcionalidad a la spec (T-N8.0.1)

Tema: [T-N8.0.1](../../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-0-1), parte 7.

- [ ] La frase nombra a quién la usa, qué hace y para qué.
- [ ] No nombra tablas, endpoints, bibliotecas ni capas.
- [ ] Describe un cambio, no todo el sistema.
- [ ] Hay una persona que va a revisar la spec antes del plan.

<a id="t-n8-0-5-lista"></a>
### Las capas de la estructura (T-N8.0.5)

Tema: [T-N8.0.5](../../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-0-5), parte 7; la lista después del paso 0.

- [ ] `specify version` informa la versión que fijaste.
- [ ] `.specify/` tiene `memory/constitution.md`, las plantillas y los guiones.
- [ ] El agente tiene un comando o skill por paso del ciclo.
- [ ] Revisaste lo que agregó `specify init` antes de confirmarlo, también la carpeta del agente.
- [ ] La constitución todavía tiene marcadores: la completa el paso 1 ([T-N8.2.1](../../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-1)).

<a id="t-n8-0-6-lista"></a>
### Quién orquesta: las variantes (T-N8.0.6)

Tema: [T-N8.0.6](../../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-0-6), parte 7; la lista frente a una herramienta de SDD nueva.

- [ ] Sé quién decide el paso siguiente.
- [ ] Sé en qué puntos se detiene para que yo apruebe.
- [ ] Sé qué pasos del ciclo no corre.
- [ ] Lo saqué de su documentación, con la versión.

<a id="t-n8-0-4-lista"></a>
### Quién hace qué en cada paso (T-N8.0.4)

Tema: [T-N8.0.4](../../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-0-4), parte 7; la lista antes de pasar de paso.

- [ ] Leí el artefacto, no sólo el informe del agente.
- [ ] Revisé cada decisión que el agente tomó por su cuenta.
- [ ] Lo que no acepto tiene un paso donde se corrige.
- [ ] Sé cuál es el paso siguiente y si es opcional.

<a id="t-n8-0-3-lista"></a>
### Ubicarse: qué paso aplico (T-N8.0.3)

Tema: [T-N8.0.3](../../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-0-3), parte 7; la lista para ubicarse.

- [ ] Decidí si el cambio pasa por el ciclo.
- [ ] Miré los artefactos en el repositorio, no el historial de comandos.
- [ ] Para cada artefacto, sé si alguien lo aprobó.
- [ ] El paso elegido es el que produce el primer artefacto que falta.

## Qué es SDD y por qué existe (U-N8.1)

<a id="t-n8-1-1-lista"></a>
### SDD y sus vecinos (T-N8.1.1)

Tema: [T-N8.1.1](../../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-1), parte 7.

- [ ] Cada fila tiene su ancla en las dos columnas.
- [ ] Ninguna fila dice que una línea se convierte en la otra.
- [ ] Las analogías y las inferencias están rotuladas.
- [ ] Toda ausencia dice qué se buscó, dónde y con qué palabras.
- [ ] Ninguna celda dice que converge «valida» o «verifica».

<a id="t-n8-1-3-lista"></a>
### El ciclo estándar (T-N8.1.3)

Tema: [T-N8.1.3](../../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-3), parte 7.

- [ ] Sé qué pasos son de una vez y cuáles por funcionalidad.
- [ ] Sé cuáles son opcionales y cuándo conviene correrlos.
- [ ] La vuelta de implement y converge terminó en «Converged».
- [ ] Un cambio de requisito empezó por la spec.

<a id="t-n8-1-2-lista"></a>
### Los tres niveles (T-N8.1.2)

Tema: [T-N8.1.2](../../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-2), parte 7.

- [ ] El modelo está escrito en la constitución o en las notas del equipo.
- [ ] Las tres preguntas tienen respuesta.
- [ ] Alguien es responsable de mantener lo que se conserva.

## Constitución y especificación (U-N8.2)

<a id="t-n8-2-1-lista"></a>
### Constitución (T-N8.2.1)

Tema: [T-N8.2.1](../../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-1), parte 7.

- [ ] Cada principio vale para todas las funcionalidades.
- [ ] Cada principio es comprobable y tiene su razón.
- [ ] Se sabe de dónde sale cada principio.
- [ ] No quedan marcadores `[…]` ni el comentario de borrador del agente.
- [ ] Las deducciones del informe del agente están confirmadas o corregidas.
- [ ] La versión y las fechas están puestas.

<a id="t-n8-2-2-lista"></a>
### Specify (T-N8.2.2)

Tema: [T-N8.2.2](../../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-2), parte 7.

- [ ] La frase trae rol, acción, para qué y las pruebas pedidas.
- [ ] Cada historia tiene prioridad, su prueba independiente y sus escenarios.
- [ ] Ningún requisito nombra lenguaje, marco ni estructura de código, salvo una excepción anotada.
- [ ] Están los requisitos de pruebas.
- [ ] Cada dato del caso coincide con la hoja de requisitos, o está anotado para clarify.
- [ ] Lo que queda afuera está en los supuestos.

<a id="t-n8-2-3-lista"></a>
### Clarify (T-N8.2.3)

Tema: [T-N8.2.3](../../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-3), parte 7.

- [ ] Cada respuesta salió de la hoja de requisitos, no de lo que propuso el agente.
- [ ] `## Clarifications` tiene una línea por respuesta, con la fecha de la sesión.
- [ ] Los requisitos y escenarios que contradecían una respuesta están corregidos.
- [ ] El informe no deja pendientes, o hay otra vuelta de clarify para ellos.
- [ ] Lo que queda afuera está completo en los supuestos.

## Del plan al código sobre Clean (U-N8.3)

<a id="t-n8-3-1-lista"></a>
### Plan (T-N8.3.1)

Tema: [T-N8.3.1](../../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-3-1), parte 7.

- [ ] La consigna dio el stack con versiones y las restricciones de entorno.
- [ ] `Technical Context` no deja `NEEDS CLARIFICATION`.
- [ ] Cada fila del chequeo de la constitución se comparó con el diseño.
- [ ] Cada decisión de `research.md` que agrega algo está aceptada o devuelta.
- [ ] Ningún comportamiento nuevo quedó en el plan sin pasar por la spec.
- [ ] `Project Structure` usa los proyectos reales.

<a id="t-n8-3-2-lista"></a>
### Tareas (T-N8.3.2)

Tema: [T-N8.3.2](../../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-3-2), parte 7.

- [ ] Si se pidieron pruebas, cada criterio de la spec aparece en una tarea de prueba.
- [ ] Una fase por historia, en orden de prioridad, con su prueba independiente.
- [ ] Dentro de cada historia, las pruebas antes del código.
- [ ] La pantalla espera a la tarea que prueba la API del mismo caso de uso.
- [ ] Cada tarea tiene ruta de archivo; ninguna es de muestra.
- [ ] Las tareas `[P]` tocan archivos distintos.

<a id="t-n8-3-4-lista"></a>
### Checklist y analyze (T-N8.3.4)

Tema: [T-N8.3.4](../../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-3-4), parte 7.

- [ ] La lista de control tiene un foco, y cada ítem pregunta por la spec, no por el código.
- [ ] Cada ítem de la lista está contestado: marcado, o devuelto a clarify o a specify.
- [ ] El informe de analyze se leyó entero, empezando por los críticos.
- [ ] Cada hallazgo tiene una decisión escrita.
- [ ] Las correcciones empiezan por la spec.
- [ ] Quien aplica las decisiones tiene el informe.
- [ ] Lo que queda abierto antes de implementar está escrito.

<a id="t-n8-3-3-lista"></a>
### Implementar con un agente (T-N8.3.3)

Tema: [T-N8.3.3](../../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-3-3), parte 7.

- [ ] `tasks.md` estaba revisado y las decisiones sobre analyze, aplicadas.
- [ ] Las listas de control estaban contestadas, o se dejó escrito por qué se sigue.
- [ ] La corrida se acotó a una fase o a una historia, o se justificó hacerla entera.
- [ ] Cada tarea marcada se hizo en el entorno; las que no, quedaron sin marcar.
- [ ] Cada desvío del plan está en `plan.md`.
- [ ] La falla provocada que pide la spec se corrió.
- [ ] Las pruebas se corrieron aparte del agente, con la orden del lector.

## Verificar contra la spec (U-N8.4)

<a id="t-n8-4-4-lista"></a>
### Converge (T-N8.4.4)

Tema: [T-N8.4.4](../../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-4), parte 7.

- [ ] Implement corrió sobre el `tasks.md` actual antes de converge.
- [ ] Cada tarea que agregó converge la hizo implement, en otra vuelta.
- [ ] Se repitió hasta «Converged», y `tasks.md` quedó sin cambios en la última vuelta.
- [ ] Cada hallazgo CRITICAL está corregido, o queda escrito por qué no.
- [ ] Lo que dejó abierto analyze y converge no devolvió está anotado para la revisión.
- [ ] Nadie leyó «Converged» como «las pruebas pasan».

<a id="t-n8-4-1-lista"></a>
### Verificación de conformidad (T-N8.4.1)

Tema: [T-N8.4.1](../../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-1), parte 7.

- [ ] La spec pide las pruebas, y cada prueba nombra su criterio.
- [ ] La matriz sale de una corrida con fecha, no de leer el código.
- [ ] Ninguna fila está vacía, y cada una tiene las clases de prueba que pide la spec.
- [ ] Cada fila tiene un mutante que la puso en rojo, o un «—» que la revisión va a mirar.
- [ ] La «vista en rojo» de cada fila es de una prueba de ese criterio, en la capa que pide.
- [ ] Los `SC-###` que se pueden probar tienen su fila; los demás dicen «demostración».

<a id="t-n8-4-3-lista"></a>
### Revisión humana y firma (T-N8.4.3)

Tema: [T-N8.4.3](../../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-3), parte 7.

- [ ] La matriz está armada desde una corrida con fecha.
- [ ] Cada fila sin rojo y cada fila con un mutante ajeno tiene un pedido o un motivo.
- [ ] Las tareas sin marcar están hechas, o hay un motivo escrito.
- [ ] Lo que dejaron abierto analyze y converge está mirado.
- [ ] Cada punto de la definición de terminado tiene su evidencia.
- [ ] Firma la persona, con el compañero; no el agente.

<a id="t-n8-4-2-lista"></a>
### Deriva: el cambio entra por la spec (T-N8.4.2)

Tema: [T-N8.4.2](../../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-2), parte 7.

- [ ] Se decidió si es un defecto o un cambio de intención, y quedó escrito por qué.
- [ ] El cambio está registrado en la spec, con fecha y origen.
- [ ] El requisito y los criterios nuevos tienen id y clase de prueba.
- [ ] El plan, el contrato y las tareas bajan el cambio; las tareas, con las pruebas primero.
- [ ] Analyze corrió, y sus hallazgos se aplicaron o tienen motivo.
- [ ] Implement y converge llegaron a «Converged», y la matriz tiene las filas nuevas.
- [ ] Ningún texto de los artefactos contradice el cambio.
