# Plantilla · Registro de una decisión de arquitectura (ADR)

Es la plantilla de ADR de la guía 1 (U-N1.7, T-N1.7.2), sin cambios: la capa de IA registra sus decisiones en el mismo registro del proyecto y con la misma forma. Si la guía 1 publica una versión nueva de la plantilla, rige la de la guía 1.

Cada comentario es la pregunta que completa el campo. Para una decisión de la capa de IA, dos preguntas más ayudan en «Deja de valer si»: ¿la decisión sobrevive a un cambio de modelo o de proveedor? ¿Depende de una conducta del modelo, o de algo que hace el código?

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

