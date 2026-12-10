# Registro de defectos

Generado por `src/EJ-N5.10.Registro` desde `defectos.psv`: no se edita a mano.

> **ILUSTRATIVO.** Las sesiones y los defectos de este documento muestran el formato: con este ejemplo no se condujo ninguna sesión con un usuario. Sólo DEF-004 sale de una corrida (la falla provocada C de EJ-N5.9).

- **Versión del código:** 68cd7e2, con EJ-N5.10 sin confirmar.
- **Fecha:** 2026-12-09.

| Id | Origen | Pantalla | Severidad | Traza | Estado | Responsable |
| --- | --- | --- | --- | --- | --- | --- |
| DEF-001 | usabilidad P1 | `/tramos/nuevo` | menor | heurística 10 | abierto | practicante A |
| DEF-002 | usabilidad P1 | `/bacheos/nuevo` | mayor | heurística 6 | abierto | practicante C |
| DEF-003 | usabilidad P1 | `/bacheos/nuevo` | menor | heurística 5 | rechazado | practicante B |
| DEF-004 | prueba automática | `POST /api/bacheos` | crítico | HC-5.2 | cerrado | practicante C |

## DEF-001 · menor · abierto

- **Visto:** 2026-12-09, en usabilidad P1, en `/tramos/nuevo`.
- **Pasos para volver a verlo:** escribir la progresiva de destino 31,5.
- **Esperado:** saber cómo se escribe un decimal.
- **Obtenido:** dudó en voz alta entre coma y punto y tardó unos 20 s en seguir.
- **Traza:** heurística 10; no rompe ningún criterio de aceptación.
- **Responsable:** practicante A.

## DEF-002 · mayor · abierto

- **Visto:** 2026-12-09, en usabilidad P1, en `/bacheos/nuevo`.
- **Pasos para volver a verlo:** dar de alta un bacheo en el tramo recién cargado.
- **Esperado:** elegir el tramo sin recordar su código.
- **Obtenido:** no supo qué escribir en «Tramo» y pidió ayuda dos veces.
- **Traza:** heurística 6; no rompe ningún criterio de aceptación.
- **Responsable:** practicante C.

## DEF-003 · menor · rechazado

- **Visto:** 2026-12-09, en usabilidad P1, en `/bacheos/nuevo`.
- **Pasos para volver a verlo:** dar de alta un bacheo en el km 35 del tramo de 20 a 31,5.
- **Esperado:** saber el rango antes de guardar.
- **Obtenido:** el sistema lo rechazó y dijo entre qué progresivas; corrigió sin ayuda.
- **Traza:** heurística 5; no rompe ningún criterio de aceptación.
- **Responsable:** practicante B.
- **Rechazado porque:** HC-5.2 se cumple: el rechazo dice el rango. Anticipar el rango es una historia nueva, va a la lista priorizada.

## DEF-004 · crítico · cerrado

- **Visto:** 2026-12-09, en prueba automática, en `POST /api/bacheos`.
- **Pasos para volver a verlo:** alta de un bacheo en el km 13 del tramo RN99990020, de 0 a 12,5 km.
- **Esperado:** rechazo que dice entre qué progresivas tiene que estar (HC-5.2).
- **Obtenido:** 201: el bacheo quedó guardado fuera del tramo.
- **Traza:** el criterio HC-5.2. Lo instrumentan en la matriz: TC-502.
- **Responsable:** practicante C.
- **Solución:** se restituyó en Bacheo.Crear la regla «el bacheo tiene que estar dentro del tramo».
- **Verificado con:** TC-502.
