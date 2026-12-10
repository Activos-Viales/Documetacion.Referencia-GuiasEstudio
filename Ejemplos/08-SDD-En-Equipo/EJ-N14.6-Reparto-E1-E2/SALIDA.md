# SALIDA · EJ-N14.6

**Parte (a): la tabla de reparto.** La comprobación de `reparto.md` y de `reparto-malo.md` contra la convención de la guía 8 (T-N14.5.1). **No hay ejecución contra GitHub:** el ejemplo es un documento. Lo que se corrió es `comprobar.py`, y su salida se pega entera.

**Parte (b): la corrida de la numeración. A CONSTRUIR: no se corrió.** Su salida se suma a este archivo cuando se corra (§5).

**Fecha:** 2026-12-09. **Herramientas:** Python 3.13.5, sin paquetes, en Linux. **Quién:** quien escribió el capítulo, con asistencia de IA. La revisión de un compañero, con la misma orden, queda para la revisión del capítulo.

## 1. Qué se comprueba

Una tabla de reparto, contra las siete reglas de la convención. Las reglas son **convención de la guía**: no las prescriben Spec Kit ni GitHub.

| Regla | Qué mira la orden |
| --- | --- |
| A. Una spec, un dueño | Que el dueño sea una sola persona: no vacío, no «el equipo», no dos nombres |
| B. Una spec, un issue padre | Que cada spec tenga un número de issue, y que no se repita |
| C. Una spec, una rama | Que cada spec tenga su rama y que no se repita; avisa si no se llama como la carpeta |
| D. Una spec, un PR, que revisa otra persona | Que el PR no se repita y que quien revisa no sea el dueño; avisa si todavía no hay PR |
| E. Lo que espera a otra spec | Que «Espera a» nombre el issue padre de otra spec de la tabla |
| F. Los issues de tarea | Que cuelguen de un issue padre de la tabla; avisa si no nombran una tarea, si nadie los tomó o si los toma el propio dueño |
| G. Los números | Que un mismo número no nombre dos cosas: en GitHub, issues y PR comparten la numeración |

Las dos tablas:

| Archivo | Qué es |
| --- | --- |
| `reparto.md` | El alta de tramo (E1) y el alta de bacheo (E2), repartidas con la convención |
| `reparto-malo.md` | El mismo trabajo, repartido «de palabra». Es la falla provocada |

## 2. Las órdenes

Desde la carpeta del ejemplo:

```bash
python3 comprobar.py reparto.md
python3 comprobar.py reparto-malo.md
```

Las dos últimas órdenes de la salida cuentan las tareas del `tasks.md` de E1, que es el de la guía 5, y muestran las dos que nombra el issue `#18`.

## 3. La salida completa

```text
### fecha: 2026-12-10T00:12:08Z
### $ python3 --version
Python 3.13.5
### $ sha256sum reparto.md reparto-malo.md comprobar.py
7ab3d06103f8e1330d44a13c9426d9aa1593986b7796d1411900384a57f2aae3  reparto.md
33247654a2b4586025206d17d02f9ceef9fa97ec15e26cdef951987bd7c73f01  reparto-malo.md
967586562ce866ac24f20eb5572b84d77fee8c33c92accabd9fbe6e2a01391ed  comprobar.py
### $ python3 comprobar.py reparto.md
reparto: reparto.md
  specs: 2   issues de tarea: 2
A. Una spec, un dueño
  OK     specs/001-alta-tramo: la lleva Ana
  OK     specs/002-alta-bacheo: la lleva Bruno
B. Una spec, un issue padre
  OK     specs/001-alta-tramo: issue padre #12
  OK     specs/002-alta-bacheo: issue padre #15
C. Una spec, una rama
  OK     specs/001-alta-tramo: rama 001-alta-tramo, con el nombre de su carpeta
  OK     specs/002-alta-bacheo: rama 002-alta-bacheo, con el nombre de su carpeta
D. Una spec, un PR, que revisa otra persona
  OK     specs/001-alta-tramo: PR #24
  OK     specs/001-alta-tramo: revisa Bruno, que no es quien la lleva
  OK     specs/002-alta-bacheo: PR #25
  OK     specs/002-alta-bacheo: revisa Ana, que no es quien la lleva
E. Lo que espera a otra spec
  OK     specs/001-alta-tramo: no espera a ninguna
  OK     specs/002-alta-bacheo: espera a #12, que está en la tabla
F. Los issues de tarea
  OK     #18: T075, T076, de #12; lo toma Carla
  AVISO  #19: no dice qué tarea de tasks.md es
  AVISO  #19: no lo tomó nadie
G. Los números
  OK     6 números, y ninguno nombra dos cosas distintas
resultado: 0 faltas, 2 avisos
### código de salida: 0
### $ python3 comprobar.py reparto-malo.md
reparto: reparto-malo.md
  specs: 2   issues de tarea: 2
A. Una spec, un dueño
  FALTA  specs/001-alta-tramo: el dueño es «Ana y Carla», y tiene que ser una sola persona
  FALTA  specs/002-alta-bacheo: el dueño es «el equipo», y tiene que ser una sola persona
B. Una spec, un issue padre
  OK     specs/001-alta-tramo: issue padre #12
  FALTA  specs/002-alta-bacheo: no tiene issue padre («—»)
C. Una spec, una rama
  AVISO  specs/001-alta-tramo: la rama «desarrollo» no se llama como la carpeta «001-alta-tramo»
  AVISO  specs/002-alta-bacheo: la rama «desarrollo» no se llama como la carpeta «002-alta-bacheo»
  FALTA  la rama «desarrollo» está en más de una spec
D. Una spec, un PR, que revisa otra persona
  OK     specs/001-alta-tramo: PR #24
  FALTA  specs/001-alta-tramo: revisa Ana, que figura como quien la lleva
  OK     specs/002-alta-bacheo: PR #24
  OK     specs/002-alta-bacheo: revisa Bruno, que no es quien la lleva
  FALTA  el PR #24 está en más de una spec
E. Lo que espera a otra spec
  OK     specs/001-alta-tramo: no espera a ninguna
  FALTA  specs/002-alta-bacheo: espera a #40, que no es el issue padre de ninguna spec de la tabla
F. Los issues de tarea
  AVISO  #18: lo toma Ana, que ya lleva la spec: esa tarea no necesita un issue
  FALTA  #24: cuelga de #31, que no es el issue padre de ninguna spec de la tabla
G. Los números
  FALTA  #24 es a la vez PR e issue de tarea: en GitHub, issues y PR comparten la numeración
resultado: 9 faltas, 3 avisos
### código de salida: 1
### $ grep -c "^- \[ \] T[0-9]" ../../05-SDD/EJ-N8.8-Plan-Y-Tareas-E1/specs/001-alta-tramo/tasks.md
80
### $ grep -n "^- \[ \] T07[56]" ../../05-SDD/EJ-N8.8-Plan-Y-Tareas-E1/specs/001-alta-tramo/tasks.md | cut -c1-150
199:- [ ] T075 [P] [US3] Crear la página `src/EJ-N1.11.Tramos.Panel/Components/Pages/Tramo.razor` (`/tramos/{id:guid}`) con los cinco datos, «no enc
200:- [ ] T076 [P] [US3] Crear la página `src/EJ-N1.11.Tramos.Panel/Components/Pages/TramosDeRuta.razor` (`/rutas/{codigo?}`) con buscador de ruta y 
```

## 4. Qué dice y qué no dice

**Qué dice.**
- `reparto.md` cumple las siete reglas. Los dos avisos son del issue `#19`: nadie lo tomó y no dice qué tarea de `tasks.md` es. No rompen la convención; son lo que quien coordina tiene que mirar.
- `reparto-malo.md` tiene nueve faltas. Las que más pesan: ninguna spec tiene una persona que responda por ella, las dos comparten la rama y el PR, y Ana revisaría un PR que es suyo.
- El `tasks.md` de E1 tiene 80 tareas. El issue `#18` nombra dos, T075 y T076, que son las dos pantallas de la consulta.

**Qué no dice.**
- **No mira GitHub.** Que el issue `#12` exista, que esté asignado a Ana o que el PR `#24` lleve su línea `Closes #12` no lo comprueba esta orden: se captura con la publicación (EJ-N14.7).
- **No mira el repositorio.** Que la rama `002-alta-bacheo` exista, o que T075 esté en el `tasks.md`, se mira a mano.
- **No dice si el reparto es bueno.** Una tabla con dos specs que tocan los mismos archivos pasa las siete reglas igual. Tampoco dice si un solo dueño por spec le conviene al equipo: eso es de T-N14.5.2.
- **Los números de las carpetas, `001` y `002`, no salen de una corrida.** En la tabla, la carpeta y la rama de cada spec las fija el equipo al repartir. Si las numera Spec Kit, que dos specs abiertas a la vez no reciban el mismo número es lo que mide la parte (b).

## 5. Parte (b) · la corrida de la numeración

**A CONSTRUIR: no se corrió.** Qué va a traer esta sección cuando se corra: las órdenes, la versión de Spec Kit, de git y del agente, y la salida completa de dos clones de un remoto local que abren cada uno su spec sin `push` entre ellos, primero con la numeración secuencial y después con `branch_numbering: timestamp`. Hasta entonces, ningún número de esta carpeta sale de esa corrida.
