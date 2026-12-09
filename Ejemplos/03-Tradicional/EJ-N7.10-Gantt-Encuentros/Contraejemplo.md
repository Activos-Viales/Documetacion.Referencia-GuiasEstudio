# Contraejemplo: el mismo plan, mal armado

Ejemplo EJ-N7.10 de la guía 3, la falla a propósito. Es el plan de la porción B de `Plan-Por-Horas-Porcion-B.md`, escrito con los tres errores que la unidad enseña a evitar. Sirve para comparar y para probar la verificación de `SALIDA.md`, que tiene que encontrar los tres. No se copia. Las fechas son inventadas (ILUSTRATIVO): el Plan no tiene fechas.

```mermaid
gantt
    dateFormat YYYY-MM-DD
    axisFormat %d/%m
    section Porción B
    Tareas 1 y 2                                  :f1, 2027-03-01, 4d
    Encuentro 1                                   :milestone, m1, after f1, 1d
    Tarea 5 y tareas 3 y 4                        :f2, after m1, 5d
    Encuentro 2                                   :milestone, m2, after f2, 1d
    Riesgo · el tramo de A llega tarde            :r1, after m2, 2d
    Bacheo por capas                              :b1, after r1, 3d
    Encuentro 3                                   :milestone, m3, after b1, 1d
```

| # | Error | Cómo se ve | Por qué está mal |
| --- | --- | --- | --- |
| 1 | Un calendario por fechas | `dateFormat YYYY-MM-DD` y días (`4d`) | El Plan fija hitos y Encuentros en horas acumuladas de cada practicante, no en fechas: la fecha queda en el registro de avance |
| 2 | Un hito con duración | Encuentros de `1d` | Un hito es un instante: no es trabajo y no tiene duración (`0s` en el plan bueno) |
| 3 | Un riesgo como tarea | La barra «Riesgo · el tramo de A llega tarde», de dos días, en la que el bacheo espera | Un riesgo no se ejecuta: se declara y se vigila en un hito. La espera por el tramo es una dependencia, y se dibuja con `after` sobre el hito de A |
