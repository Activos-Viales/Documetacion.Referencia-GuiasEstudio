# EJ-N5.10 · La usabilidad breve y el registro de defectos

**Qué demuestra.** Cómo se conduce la prueba de usabilidad breve que pide el plan (una tarea, dar de alta un tramo y un bacheo, con un usuario de carga) y cómo se registra lo que se ve, de modo que otra persona pueda volver a verlo, sepa qué criterio rompe y sepa cómo se cerró. Una herramienta chica revisa el registro, rechaza el defecto mal escrito y arma dos documentos: el registro legible y el apartado de usabilidad del informe de aceptación.

**Tema.** T-N5.7.2 (usabilidad breve), en el capítulo de U-N5.7. T-N5.6.4 nombra el apartado de usabilidad del informe y remite aquí.

**Datos ILUSTRATIVOS.** Con este ejemplo no se condujo ninguna sesión con un usuario. La sesión de P1 y los defectos DEF-001 a DEF-003 muestran el formato: son las dudas que la revisión heurística de EJ-N4.14 anticipa (H2, H3 y H4), escritas como si una sesión las hubiera observado, y no describen lo que hace el panel. Sólo DEF-004 sale de una corrida: es la falla provocada C de EJ-N5.9, en la que, sin la regla del rango, la API guardó un bacheo en el km 13 de un tramo de 0 a 12,5 km.

**De dónde parte.**
- **De EJ-N4.14** (`../../01-Clean/EJ-N4.14-Usabilidad-Alta/`): el guion de la prueba del alta del tramo, la planilla de la sesión y la revisión heurística. No se copian: `Guion-De-Usabilidad.md` remite a ellos y dice sólo lo que cambia.
- **De EJ-N5.9** (`../EJ-N5.9-Matriz-Y-Aceptacion/`): `criterios.psv` y `matriz.psv`, que la herramienta lee por ruta relativa. Un defecto que rompe un criterio tiene que nombrar un criterio que exista, y uno cerrado, el caso de la matriz que lo verifica.

## Qué hay en la carpeta

| Archivo | Qué es | Quién lo escribe |
| --- | --- | --- |
| `Guion-De-Usabilidad.md` | La sesión: antes, la consigna, qué cuenta como resultado y qué se hace después | quien prueba, a mano |
| `sesiones.psv` | Una fila por participante y por parte de la tarea: el resultado, el tiempo y la ayuda | quien observa, a mano |
| `defectos.psv` | El registro de defectos: una fila por defecto, con los campos de abajo | quien observa o revisa, a mano |
| `src/EJ-N5.10.Registro/` | Revisa el registro y las sesiones; si están bien, escribe los dos documentos | herramienta de apoyo |
| `tests/EJ-N5.10.Registro.Tests/` | Las reglas del registro y de la tasa de éxito, probadas | — |
| `Registro-De-Defectos.md` | El registro, legible, con la traza de cada defecto a sus casos | `src/EJ-N5.10.Registro` |
| `Informe-De-Usabilidad.md` | El apartado de usabilidad del informe: la tasa de éxito, lo observado y los defectos abiertos por severidad | `src/EJ-N5.10.Registro` |
| `SALIDA.md` | Las órdenes y la salida de la corrida, con dos fallas provocadas | — |

## El registro de defectos

| Campo | Para qué |
| --- | --- |
| id | `DEF-nnn`, único y estable |
| fecha, origen | cuándo y dónde se vio: `usabilidad Pn`, `revisión cruzada` o `prueba automática` |
| pantalla, pasos | dónde, y lo necesario para volver a verlo |
| esperado, obtenido | lo que dice el criterio, o lo que la persona esperaba, y lo que pasó, sin proponer el arreglo |
| severidad | `crítico`, `mayor` o `menor` (la escala, abajo) |
| traza | el criterio que no se cumple (`HC-x.y`), o `heurística n` si no rompe ninguno |
| estado | `abierto`, `corregido`, `cerrado` o `rechazado` |
| responsable | quién lo arregla o decide |
| solución | qué se cambió; si se rechaza, por qué |
| verificación | lo que muestra que está resuelto: el caso `TC-` de la matriz, o la sesión `Pn` que lo volvió a mirar |

**Las reglas que revisa la herramienta** (`Registro.cs`): ningún campo de lo visto vacío; la severidad y el estado, de su lista; la traza, un criterio de `criterios.psv` o una de las diez heurísticas; lo corregido y lo rechazado dicen qué se hizo, y lo cerrado, además, con qué se verificó; si la traza es un criterio, el caso que lo verifica tiene que estar en la matriz y ser de ese criterio. En las sesiones, el resultado es uno de tres, la ayuda dice qué se dijo, y cada participante tiene las dos partes.

**La escala.** Los nombres de las severidades son los del criterio de salida del plan de pruebas modelo de Lab-Documentos («Defectos abiertos críticos o mayores» y «Defectos abiertos menores»). Lo que significa cada una es un criterio de este ejemplo:
- **crítico:** impide completar la tarea, o guarda un dato equivocado;
- **mayor:** la tarea se completa sólo con ayuda, o un criterio de aceptación no se cumple;
- **menor:** una demora o una duda de la que la persona sale sola.

**La tasa de éxito** cuenta a quien completó **las dos partes** sin ayuda, y se informa como «k de n». Cuántos defectos abiertos admite la salida no lo dice este ejemplo: lo dice el criterio de salida del plan de pruebas.

## Cómo se corre

Precondiciones: el SDK que fija `global.json` en la raíz del repo (10.0.403), o Docker con `mcr.microsoft.com/dotnet/sdk:10.0.403`. No hace falta base, panel ni navegador. Desde esta carpeta:

```bash
dotnet test EJ-N5.10-Usabilidad-Defectos.slnx
dotnet run --project src/EJ-N5.10.Registro -- --version "$(git rev-parse --short HEAD)" --fecha "$(date +%F)"
```

`dotnet run` lee `sesiones.psv`, `defectos.psv` y los dos `.psv` de EJ-N5.9, y escribe `Registro-De-Defectos.md` e `Informe-De-Usabilidad.md` en esta carpeta. Sale con 0 si el registro cumple sus reglas, y con 1, sin escribir nada, si no las cumple.

**Las fallas provocadas** (las dos están en `SALIDA.md`, con su salida):
- **A. Un criterio que no existe:** DEF-004 con la traza `HC-5.5`.
- **B. Cerrado sin lo que lo verifica:** DEF-004 sin su caso `TC-502`.

## Lo que este ejemplo no hace

- **La sesión con un usuario.** El guion está; la sesión, no. Ninguna tasa ni observación de aquí sale de una persona.
- **El gestor de incidencias.** El plan pide registrar los defectos en un gestor de incidencias. Aquí el registro es un archivo para ver sus campos y sus reglas; en el proyecto, cada fila es una incidencia, con los mismos campos.
- **Una pantalla con las dos altas.** Hoy el alta del tramo y la del bacheo están en dos pasos distintos de la cadena (EJ-N4.14 y EJ-N4.11); el guion dice cómo hacer la sesión en dos partes hasta que la integración las junte.

## Fuentes

- La tarea, el participante y el entregable («informe de pruebas de aceptación y de usabilidad; registro de defectos», y registrar «los defectos encontrados y su solución»): el Plan de Trabajo de la PPS, tarea 8.
- La prueba de usabilidad como método en que se observa a personas intentando una tarea realista: Nielsen Norman Group, https://www.nngroup.com/articles/usability-testing-101/.
- Los nombres de las severidades del criterio de salida y la regla «cada defecto de producción deja un caso»: `Guides/Documentacion-Tecnica/Creacion-Guias-Tecnicas/60-Desarrollo/Test-Plan.md` y `Test-Cases.md`, del repositorio público [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), revisión `82b2fe1`.
- Las diez heurísticas: las de la revisión heurística de EJ-N4.14, con su fuente.
- NUnit, con las versiones de `Directory.Packages.props` (NUnit 4.3.2, NUnit3TestAdapter 5.0.0, Microsoft.NET.Test.Sdk 17.14.0).
