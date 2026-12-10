# Informe de la prueba de usabilidad

Es el apartado de usabilidad del informe de pruebas de aceptación y de usabilidad; el de aceptación es `Informe-De-Aceptacion.md` de EJ-N5.9. Generado por `src/EJ-N5.10.Registro` desde `sesiones.psv` y `defectos.psv`: no se edita a mano.

> **ILUSTRATIVO.** Las sesiones y los defectos de este documento muestran el formato: con este ejemplo no se condujo ninguna sesión con un usuario. Sólo DEF-004 sale de una corrida (la falla provocada C de EJ-N5.9).

## 1. Datos

- **La tarea, una sola:** dar de alta un tramo y un bacheo, con un usuario de carga (`Guion-De-Usabilidad.md`).
- **Participantes:** 1.
- **Versión del código:** 68cd7e2, con EJ-N5.10 sin confirmar.
- **Fecha:** 2026-12-09.

## 2. La tarea y su resultado

**Tarea completada sin ayuda: 0 de 1.** Cuenta sólo quien completó sus dos partes sin ayuda.

| Participante | Parte | Resultado | Tiempo | Ayuda |
| --- | --- | --- | --- | --- |
| P1 | tramo | sin ayuda | 03:40 | — |
| P1 | bacheo | con ayuda | 05:10 | a los 02:30, tras dos pedidos: «el tramo es el que acabás de cargar» |

Por parte: tramo, 1 de 1; bacheo, 0 de 1.

## 3. Lo que se observó

| Id | Participante | Pantalla | Lo observado | Traza | Severidad | Estado |
| --- | --- | --- | --- | --- | --- | --- |
| DEF-001 | P1 | `/tramos/nuevo` | dudó en voz alta entre coma y punto y tardó unos 20 s en seguir | heurística 10 | menor | abierto |
| DEF-002 | P1 | `/bacheos/nuevo` | no supo qué escribir en «Tramo» y pidió ayuda dos veces | heurística 6 | mayor | abierto |
| DEF-003 | P1 | `/bacheos/nuevo` | el sistema lo rechazó y dijo entre qué progresivas; corrigió sin ayuda | heurística 5 | menor | rechazado |

## 4. Defectos abiertos, de todos los orígenes

| Severidad | Abiertos o corregidos sin cerrar | Cerrados | Rechazados |
| --- | --- | --- | --- |
| crítico | 0 | 1 | 0 |
| mayor | 1 | 0 | 0 |
| menor | 1 | 0 | 1 |

Cuántos abiertos admite la salida lo dice el criterio de salida del plan de pruebas, no este informe. El detalle de cada uno está en `Registro-De-Defectos.md`.

## 5. Lo que este informe no dice

- Cuántas personas podrían completar la tarea: con 1 participante, dice lo que pasó con esa persona, no más.
- Si la pantalla gusta: la satisfacción (SUS) es opcional y va aparte, con su fuente.
- Si las reglas se cumplen: eso lo dice el informe de aceptación.

## 6. Conformidad

| Quién | Papel | Fecha | Firma |
| --- | --- | --- | --- |
| | Condujo la sesión | | |
| | Observó y registró | | |
