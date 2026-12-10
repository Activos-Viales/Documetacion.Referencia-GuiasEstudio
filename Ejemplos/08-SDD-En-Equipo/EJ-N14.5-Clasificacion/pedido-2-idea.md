# Puntaje de prioridad de reparación por tramo

<!-- Issue #32. ILUSTRATIVO: la idea es inventada. Es la misma que evalúa EJ-N14.4. -->

### Problema

Que el sistema calcule solo un puntaje de prioridad para cada tramo, según la cantidad y el área de los bacheos sin reparar, y ordene qué tramo conviene reparar primero.

### Casos de uso

1. Alguien de planeamiento abre la lista de tramos y la ve ordenada por ese puntaje.

### Criterios de aceptación

No los tengo. No sé cómo tendría que calcularse el puntaje ni quién lo usaría.

### Clase de pedido (propuesta)

Idea a evaluar: no está claro que valga la pena

### De dónde sale

Se le ocurrió a Bruno, del equipo, mientras escribía la spec del alta de bacheo. Nadie del organismo lo pidió.

### Contexto

Usaría los bacheos que carga el alta de bacheo (`#15`, en curso). Priorizar no está entre lo que el caso construye.
