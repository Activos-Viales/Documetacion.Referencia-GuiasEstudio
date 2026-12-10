<!--
pull_request_template.md · plantilla de la descripción de un PR

Dónde va: .github/pull_request_template.md, en la rama por defecto del repositorio.
Qué hace: GitHub pone este texto en la descripción de cada PR nuevo. Vale desde que el archivo
está fusionado en la rama por defecto.
Los comentarios como éste no se ven en la descripción publicada: son instrucciones para quien
escribe. Se pueden dejar o borrar.

Qué viene de dónde (GitHub Docs, consultada el 2026-12-09): pedir la referencia al issue, la
descripción del cambio y quién revisa es lo que sugiere GitHub; «Spec», «Qué quedó afuera»,
«Cómo se probó», «Qué mirar primero» y «Uso de IA» son convención de esta guía, con la plantilla
del proyecto Spec Kit (v1.4.9) como modelo; «Avisos de terceros» viene de la plantilla del
complemento de Entorno.
-->

## Qué cambia y por qué
<!-- ¿Qué cambia para quien usa el sistema, en una o dos frases? ¿Por qué hace falta? -->

## Issue
<!-- ¿Qué pedido cumple? La palabra de cierre sólo vale si este PR apunta a la rama por defecto.
     Un renglón por issue, cada uno con su palabra: «Closes #12», «Closes #18». -->
Closes #

## Spec
<!-- ¿De qué spec es? Si el cambio no lleva spec (un defecto o un cambio chico), escribí «sin spec» y por qué. -->
- Carpeta: `specs/NNN-nombre/`
- Criterios que cubre:
- Tareas de `tasks.md` que quedan sin marcar, y por qué:

## Qué quedó afuera
<!-- ¿Qué apareció de paso y no entra en este PR? ¿En qué issue quedó anotado? -->

## Cómo se probó
<!-- ¿Qué orden corriste y qué dio? ¿Qué tiene que hacer quien revisa para verlo andar? -->

## Qué mirar primero
<!-- ¿Por dónde conviene empezar la revisión? ¿Hay algo de lo que no estés seguro? -->

## Uso de IA
<!-- ¿Con qué agente y qué modelo? ¿Trabajó solo o lo fuiste revisando paso a paso?
     ¿Qué hizo: documentos, código, pruebas? Si no usaste, escribí «no». -->

## Avisos de terceros
<!-- ¿Agrega un componente de otro? ¿Está su fila en el archivo de avisos de terceros? Si no agrega, escribí «no». -->

## Quién revisa
<!-- ¿Quién, que no sea el autor? Si el equipo sigue el Plan de Trabajo de la PPS y el cambio toca
     el esquema de datos, la seguridad o las capas, o es del primer incremento: dos personas,
     una de ellas el referente del tema. -->
