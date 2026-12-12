# Clasificación apurada de los mismos tres pedidos

<!-- ILUSTRATIVO. Es la versión mala: copia la clase que propuso quien hizo el pedido, o manda a la spec todo lo que suena a funcionalidad.
     Tiene dos errores. La orden encuentra uno. -->

## pedido-1-defecto.md

- Issue: #31
- Clase: defecto
- Lo acordado: HC-2 · «Dada una progresiva de destino igual o menor que la de origen, cuando intento el alta, entonces el sistema la rechaza.»
- Por qué: el sistema hizo lo contrario de un criterio aceptado.
- Camino: extensión bug, sin el ciclo, con su issue y su PR
- Decide que entra: no hay nada nuevo que decidir.
- Se anota: tipo `bug`, etiqueta `tramos`

## pedido-2-idea.md

- Issue: #32
- Clase: cambio de intención
- Lo acordado: ninguno
- Por qué: es una funcionalidad nueva.
- Camino: spec nueva
- Decide que entra: Bruno, que la propuso.
- Se anota: tipo `feature`

## pedido-3-cambio-de-intencion.md

- Issue: #33
- Clase: defecto
- Lo acordado: «El sistema tiene que dejar corregir un bacheo.»
- Por qué: lo dice quien lo pidió: es una falla.
- Camino: extensión bug
- Decide que entra: no hay nada que decidir.
- Se anota: tipo `bug`, etiqueta `bacheos`
