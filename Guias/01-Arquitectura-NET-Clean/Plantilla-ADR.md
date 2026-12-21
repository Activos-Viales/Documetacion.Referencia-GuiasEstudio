# Plantilla · Registro de una decisión de arquitectura (ADR)

**Para qué sirve.** Para dejar una decisión de arquitectura propia con su contexto, sus alternativas y sus consecuencias, de modo que otro la pueda revisar antes de construir y que quien llegue después sepa por qué se tomó y cuándo deja de valer. Se copia como `docs/adr/<número>-<decisión>.md` en el repositorio del proyecto y se adapta. Cómo se escribe, en [T-N1.7.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2); cómo se lee una heredada para seguirla o reemplazarla, en [T-N1.7.4](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-4). La capa de IA (guía 6, EJ-N12.24) usa esta misma plantilla.

Cada comentario es la pregunta que completa el campo. Un ADR aceptado no se edita: si cambia la decisión, se escribe uno nuevo que lo reemplaza y el viejo sólo cambia su estado.

~~~markdown
---
adr: <número correlativo; no se reutiliza>
titulo: <la decisión, en pocas palabras>
estado: <abierta | aceptada | reemplazada por el ADR n>
fecha: <AAAA-MM-DD>
vence: <sólo si está abierta: ¿antes de qué incremento o de qué hecho hay que decidir?>
---

# ADR <n> · <la decisión, como frase>

## Contexto
<!-- ¿Qué problema obliga a decidir, con qué señales (T-N1.7.1), y qué dice el Plan, con su ancla? -->
<!-- ¿Es una decisión propia? Si la fijó el organismo, no va en un ADR. -->

<!-- Si el estado es «abierta», estas cuatro secciones reemplazan a Decisión y Alternativas
     (como el ADR 0002 de T-N1.7.2):
## Pregunta
     ¿Qué hay que decidir, dicho en una pregunta?
## Opciones
     ¿Qué opciones hay, y qué cuesta cada una?
## Lo que falta para decidir
     ¿Qué dato, qué corrida o qué respuesta falta, y quién la da?
## Consecuencias de dejarla abierta
     ¿Qué frena, y qué no, mientras no se decida?
-->

## Decisión
<!-- ¿Qué se decidió, dicho para que se pueda comprobar (una tabla, una regla)? -->

## Alternativas
<!-- ¿Qué otras opciones había, y por qué se descartó cada una? ¿Qué corrida o fuente lo muestra? -->
<!-- En el ADR del panel: variante 1, el panel usa Application en el mismo proceso; variante 2, el panel
     consume la API. Criterio: ¿el panel corre en el mismo proceso y es el único cliente? (ARQ L2424) -->

## Consecuencias
<!-- ¿Qué se gana, qué se paga y qué queda sin cubrir? -->

## Deja de valer si
<!-- ¿Qué señal obligaría a revisar esta decisión? -->

## Pruebas que la sostienen
<!-- ¿Qué prueba o qué salida fallaría si alguien rompe la decisión? -->

## Fuentes
<!-- ¿Qué fuentes oficiales y qué salidas se citan, con su revisión y su fecha? -->
~~~

## Lista de verificación
- [ ] La decisión es propia: no repite algo fijado por el organismo.
- [ ] El contexto nombra las señales, con ancla.
- [ ] Hay al menos una alternativa, con su motivo de descarte comprobable.
- [ ] Las consecuencias dicen también lo que la decisión no cubre.
- [ ] «Deja de valer si» y «Pruebas que la sostienen» están completos.
- [ ] Si falta un dato, el estado es «abierta» y dice qué falta y cuándo vence.
- [ ] Lo revisó un compañero.

