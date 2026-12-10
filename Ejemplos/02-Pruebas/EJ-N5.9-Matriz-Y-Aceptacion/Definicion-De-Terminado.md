# Definición de terminado: HC-2 y HC-5

Los seis puntos son los de la definición de terminado del Plan de Trabajo de la PPS, con su texto tal cual: «Una historia de usuario se considera terminada cuando» cumple los seis. *The Scrum Guide* es la referencia de la idea: la definición de terminado describe el estado que tiene que alcanzar cada incremento.

Cada fila dice qué evidencia hay hoy en el repositorio, y si alcanza. «No se puede mostrar desde el repo» no quiere decir que no se haya hecho, sino que este ejemplo no lo demuestra.

| # | El punto | HC-2 · alta del tramo | HC-5 · alta del bacheo |
| --- | --- | --- | --- |
| 1 | Cumple sus criterios de aceptación, lo que se demuestra ante un compañero. | Los 6 criterios cumplen (`Informe-De-Aceptacion.md`). La demostración ante un compañero no se puede mostrar desde el repo: la hace una persona, con el informe en la mano. **Pendiente** | Los 4 criterios cumplen (ídem). La demostración: **pendiente** |
| 2 | Su regla de negocio está implementada en la capa de aplicación, con pruebas unitarias. | `AltaDeTramoHandler` en Application y las reglas del tramo en Domain; 17 unitarias de Application y 52 de Domain en verde (`SALIDA.md`, paso 1). «La capa de aplicación» se lee como el centro de la arquitectura, Domain y Application juntos: con la lectura literal, sólo las reglas del caso de uso (que la ruta exista, que el código no se repita) estarían en ella. **Cumple** | `AltaDeBacheoHandler` (el tramo tiene que existir) y las reglas del bacheo en Domain, en las mismas suites. **Cumple** |
| 3 | Está expuesta en la interfaz de programación y, si es una escritura, tiene una prueba de integración contra PostgreSQL + PostGIS que pasa; recién entonces se construye su pantalla. | `POST /api/tramos`; 28 pruebas de la API contra `postgis/postgis:18-3.7` en verde, más las 4 de TC-201, TC-203, TC-206 y TC-207 (paso 1). La API y su prueba con base nacen en EJ-N3.3, y la pantalla del alta, después, en EJ-N4.10. **Cumple** | `POST /api/bacheos`, en las mismas 28, más TC-502. La API y el formulario nacen juntos, en EJ-N4.11: el orden no se ve en un solo paso, lo muestra el historial de la rama de quien lo hizo. **Cumple la prueba; el orden, sin evidencia aquí** |
| 4 | Fue revisada por un compañero —por los dos, cuando corresponde (Anexo D.3)— e integrada a la rama principal, y el sistema completo levanta con contenedores desde cero. | La revisión y la integración son del equipo. Levantar desde cero es HC-9, y lo cierra la integración del caso. **No se puede mostrar desde el repo** | Ídem. **No se puede mostrar desde el repo** |
| 5 | Toda escritura que produce queda con fecha y autor. | EJ-N4.11 no guarda fecha ni autor. Los suma EJ-N3.15 para el tramo, y la integración los junta con el alta en su incremento de identidad (HC-8). **No cumple en este paso** | El bacheo tampoco los guarda, y HC-8 los pide también para el bacheo. **No cumple en este paso** |
| 6 | Su documentación y el registro de avance están actualizados. | `README.md` y `SALIDA.md` de cada paso, este informe y esta lista. El registro de avance es del equipo. **Parcial** | Ídem. **Parcial** |

**Lo que dice la tabla.** Las dos historias quedan **aceptadas** y **no terminadas**. La aceptación es el punto 1 sin la demostración. Faltan la demostración ante un compañero (1), la revisión, la integración y el arranque desde cero (4), y la fecha y el autor (5). El 6 queda a medias.

**Las dos preguntas que esta lista responde:**
- ¿Qué caso falla si el criterio no se cumple? Ver la falla provocada C de `SALIDA.md`: sin la regla del rango del bacheo fallan los casos de TC-502, y HC-5 deja de estar aceptada.
- ¿Qué punto de terminado no puedo mostrar hoy? El 1 (sin la demostración), el 4 y el 5.
