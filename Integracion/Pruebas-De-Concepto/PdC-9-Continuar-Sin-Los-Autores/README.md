# PdC-9 · Continuar sin los autores

**Estado:** corrida el 2026-12-22 (`SALIDA.md`). Un grupo que no construyó el sistema recibió la etiqueta `id1-i5` con el traspaso de EJ-N7.14 como única ayuda. Desde un clon limpio levantó el sistema con PdC-1 (sale con 0, `probar.sh` 96 de 96), corrió la aceptación sobre una base nueva (0 en rojo, 304 en verde y 5 ignoradas) y sumó una pieza de I6, el primer criterio de HC-10, con su prueba vista en rojo y después en verde, sin romper lo anterior. Hizo 13 preguntas que el traspaso no respondía. **Veredicto: pasa con fallas.** Las cinco preguntas que eran un dato que faltaba o estaba mal ya están corregidas en el traspaso.

**Qué valida.** La tarea 9 del Plan: que el sistema siga sin quienes lo escribieron. En la guía 3, el traspaso de U-N7.8 «El traspaso: entregar y recibir un sistema» y su ejemplo, EJ-N7.14 (`Ejemplos/03-Tradicional/EJ-N7.14-Traspaso-Desde-I5/TRASPASO.md`): que con ese documento, el repositorio y el archivo de variables alcance para levantar el sistema, comprobar lo que el traspaso afirma y seguir construyendo. **Cada pregunta que el traspaso no responde cuenta como una falla del traspaso**, aunque el grupo la haya resuelto leyendo el código.

**Qué la pasaría sin validar.** Que la corra quien escribió el código. Esa persona sabe qué rutas son desde la raíz, dónde están las historias de I6, que casi todo se compila por ruta desde `Ejemplos/` y cómo toma su política un controlador nuevo: no le hace falta leer el traspaso, y la prueba pasaría siempre. Por eso la hace otro grupo, que anota cada pregunta con la hora, dónde buscó, cómo la resolvió y qué línea le faltaba, y una evaluación aparte clasifica cada una contra el traspaso:

| Clase | Qué es | Qué se hace |
| --- | --- | --- |
| a | El dato falta o está mal en el traspaso | Se corrige en el traspaso |
| b | El dato está en un archivo que el traspaso cita | Ninguna corrección; a lo sumo, nombrar el archivo mejor |
| c | La pregunta es de la prueba o del equipo, no del sistema | Ninguna |

**El límite.** La prueba la hizo un asistente de programación con IA que no participó en la construcción, que tuvo sólo el traspaso, el repositorio y el archivo de variables, en el mismo equipo donde se escribió el sistema y con las imágenes base ya bajadas. Prueba que el traspaso alcanza para quien sólo tiene el repositorio. No prueba cómo le va a un estudiante; eso lo mide el ensayo entre pares.

**De qué se compone.** No construye el sistema: usa el de ID-1 en la etiqueta `id1-i5`, desde un clon, y le suma una pieza.

| Parte | De dónde | Temas |
| --- | --- | --- |
| El traspaso que se recibe | EJ-N7.14, con la plantilla de traspaso de la guía 3 | U-N7.8 |
| Levantar desde cero | PdC-1 (`Integracion/Pruebas-De-Concepto/PdC-1-Desde-Cero/`) y `INSTALACION.md` de ID-1, sección 8 | U-N6.5 |
| La aceptación sobre una base nueva | La matriz de aceptación de ID-1, I5 | U-N5.6; U-N7.5 |
| La pieza de I6: `GET /api/capa` en GeoJSON, sin el tramo recién dado de alta y con el aviso `X-Tramos-Sin-Dibujo` | HC-10, primer criterio (`01-Marco-De-Referencia/Caso-De-Estudio.md`, sección 3.3); la forma de las consultas de ID-1 | U-N5.4 |

**La pieza** está en `pieza/`, como parche de Git sobre `id1-i5`. Se aplica desde la raíz de un clon en esa etiqueta, en una rama nueva: `git switch -c i6-pieza id1-i5 && git am <ruta>/pieza/0001-*.patch` (o `git apply --check` para sólo comprobarla). Su límite: sin la columna de la línea, todos los tramos van «sin dibujo» y la capa sale vacía; una capa siempre vacía también pasaría esta prueba, y la que la delata es el segundo criterio de HC-10.

**Cómo se repite.** Con un grupo que no haya escrito el sistema y sin hablar con quienes lo escribieron:

1. Leer `TRASPASO.md` entero, sin tocar código.
2. Clonar el repositorio en un directorio nuevo, `git switch --detach id1-i5`, y comprobar las etiquetas, D2 y D3 y cada fuente de las secciones 2 y 3.
3. Levantar con PdC-1 y, aparte, con `INSTALACION.md`, sección 8; correr la aceptación sobre otra base nueva.
4. Sumar una pieza de I6 con su prueba en rojo antes que en verde, y volver a correr `probar.sh` y la aceptación sobre la rama.
5. Anotar cada pregunta (hora, qué necesitaba, dónde buscó, cómo lo resolvió, qué línea faltaba) y que otro la clasifique en a, b o c contra el traspaso.

**Datos.** Los del conjunto de ejemplo del caso de estudio, que siembra ID-1. ILUSTRATIVOS.
