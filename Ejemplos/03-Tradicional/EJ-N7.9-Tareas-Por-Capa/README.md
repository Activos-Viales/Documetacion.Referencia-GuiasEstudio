# EJ-N7.9 · De la historia a la tarea técnica: las tareas por capa de HC-2

**Qué demuestra.** Cómo se baja una historia del caso a tareas técnicas: una por capa (dominio, aplicación, infraestructura, API y panel), todas colgadas de la misma historia, ordenadas por la definición de terminado (la regla con sus pruebas unitarias, después la API con su prueba de integración y recién entonces la pantalla) y a cargo de una sola persona, que es lo que las vuelve una porción vertical. También separa las tareas de la historia del trabajo técnico sin historia (el esqueleto, la base en contenedor) y muestra el contraejemplo: repartir las capas entre personas.

**Temas.** T-N7.4.1 (análisis funcional y técnico), T-N7.4.2 (tarea técnica) y T-N7.4.3 (porción vertical), del capítulo U-N7.4 de la guía 3. El contenido de cada capa es de la guía 1 (U-N1.2): aquí sólo se remite.

**Escenario.** E1, el tramo con superficie (etapa I2 del caso). La historia es HC-2 del caso de estudio, tomada sin cambios.

## Qué hay en la carpeta

| Archivo | Qué es |
| --- | --- |
| `TAREAS-HC-2.md` | El documento: la historia, el análisis en paralelo, las tareas por capa con su criterio, su punto de terminado y su remisión, la porción vertical y la lista de verificación |
| `SALIDA.md` | La verificación del documento contra su lista y contra el campo «Tareas por capa» de la plantilla de historia de usuario de la guía 3 |

Es un documento, no código: no tiene `src/` ni `tests/`, y no entra en `Ejemplos.sln` como proyecto.

## Cómo se usa

1. Leé HC-2 y sus seis criterios en `TAREAS-HC-2.md`, sección 1.
2. Antes de mirar la sección 3, escribí vos las tareas de HC-2, una por capa, cada una con el criterio que sirve y cómo se sabe que está hecha.
3. Revisá tu lista con la de la sección 5 (V1 a V8) y después comparala con la sección 3.
4. Repetí con otra historia del caso, por ejemplo HC-5 (el alta de un bacheo, escenario E2).

## Precondiciones

- El caso de estudio (`01-Marco-De-Referencia/Caso-De-Estudio.md`): HC-2, el diccionario del tramo y el conjunto de ejemplo.
- Haber leído U-N7.3 de la guía 3 (historia y criterio de aceptación). La guía 1 (U-N1.2) se puede leer en paralelo.

## Resultado esperado

Una lista de tareas que pasa V1 a V8: cinco tareas por capa y tres de cierre, cada criterio de HC-2 servido por al menos una tarea, la pantalla después de la API probada, y el trabajo técnico sin historia aparte. `SALIDA.md` muestra esa verificación sobre `TAREAS-HC-2.md`.

## Lo que no se comprobó

- Que el `mermaid` de la sección 4 se dibuje sin errores (SIN VERIFICAR: no se pasó por un intérprete de `mermaid`).
- La revisión de un compañero: la verificación de `SALIDA.md` la hizo quien construyó el ejemplo.
