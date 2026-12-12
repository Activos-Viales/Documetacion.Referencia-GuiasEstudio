# Clasificación de los tres pedidos

<!-- ILUSTRATIVO. Un bloque por pedido, con los campos del comentario de clasificación (T-N14.4.1, parte 7).
     En «Lo acordado», lo que va entre « » es una cita literal de lo-acordado.md. -->

## pedido-1-defecto.md

- Issue: #31
- Clase: defecto
- Lo acordado: HC-2 · «Dada una progresiva de destino igual o menor que la de origen, cuando intento el alta, entonces el sistema la rechaza.»
- Por qué: hay un criterio aceptado y el sistema hizo lo contrario. Lo que se quiere no cambió.
- Camino: extensión bug, sin el ciclo, con su issue y su PR
- Decide que entra: no hay nada nuevo que decidir: el criterio ya estaba aprobado. Quien coordina dice cuándo se repara.
- Se anota: tipo `bug`, etiqueta `tramos` y el comentario de clasificación

## pedido-2-idea.md

- Issue: #32
- Clase: idea a evaluar
- Lo acordado: ninguno. Del alcance: «el Plan acota el proyecto a la red vial y el inventario»
- Por qué: cambiaría lo que hace el sistema, pero nadie del organismo lo pidió, no trae criterios y cae fuera del alcance.
- Camino: assess (EJ-N14.4), si quien decide resuelve evaluarla; después, lo que diga el veredicto
- Decide que entra: los tutores que aprueban la lista (un rol); responde por ellos el tutor responsable que anotó el equipo, con el veredicto a la vista
- Se anota: tipo `feature`, etiqueta `idea` y el comentario de clasificación; sin asignar

## pedido-3-cambio-de-intencion.md

- Issue: #33
- Clase: cambio de intención
- Lo acordado: HC-5 · «Dado el tramo `RN99990020`, de 0 a 12,5 km, cuando doy de alta un bacheo en el km 3,25 con 1,80 m², entonces queda registrado como detectado y colgado de ese tramo.»
- Por qué: ninguna spec validada dice que un bacheo se corrige o cambia de estado. HC-6 está aprobada en la lista y todavía no tiene spec. Es comportamiento nuevo, con tres criterios propios. Que falte no lo vuelve un defecto.
- Camino: spec, nueva o revisada (T-N14.4.3)
- Decide que entra: ya entró: es la historia HC-6 de la lista aprobada. Falta decir cuándo y quién la lleva.
- Se anota: tipo `feature`, etiqueta `bacheos` y el comentario de clasificación
