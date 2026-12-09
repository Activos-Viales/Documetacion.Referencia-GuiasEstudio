# Revisión heurística · La pantalla de alta de un tramo

La pantalla `/tramos/nuevo` mirada contra las diez heurísticas de Nielsen, **sin participantes**. La hizo quien construyó el ejemplo, leyendo el código y las salidas medidas: es la opinión de un revisor, con su evidencia al lado, y puede tener falsos positivos. No reemplaza la prueba con un usuario ([`Guion.md`](Guion.md)); sirve para llegar a ella sin los problemas que se ven sin nadie.

Fuente de las heurísticas: Jakob Nielsen, «10 Usability Heuristics for User Interface Design», Nielsen Norman Group, publicado el 24/4/1994 y revisado el 30/1/2024 (https://www.nngroup.com/articles/ten-usability-heuristics/), consultado el 2026-12-09. Los nombres en castellano son traducción de este ejemplo; entre paréntesis, el original.

**Evidencia:** «EJ-N4.10, paso n» es un paso de `../EJ-N4.10-Flujo-Alta-Tramo/SALIDA.md`; «paso n» a secas, de `SALIDA.md` de esta carpeta. Lo que pide un navegador y no se miró dice «no revisado».

| N.º | Heurística | Lo que hace la pantalla | Evidencia | Hallazgo |
| --- | --- | --- | --- | --- |
| 1 | Que se vea el estado del sistema (Visibility of System Status) | Mientras espera a la API, el botón dice «Guardando…» y queda deshabilitado; al guardar, «Tramo RN99990040 guardado.» con los datos que publicó la API | EJ-N4.10, paso 4 | — |
| 2 | Que hable como el mundo real (Match Between the System and the Real World) | Los rótulos son los del diccionario del caso: código, superficie, progresiva de origen y de destino en km. El 400 del framework, en inglés, no se muestra: el panel pone su texto | EJ-N4.10, pasos 4 y 7 | — |
| 3 | Control y libertad (User Control and Freedom) | «Cancelar» vuelve a la lista sin guardar; después del alta, «Cargar otro tramo» y «Ver los tramos» | `AltaDeTramo.razor` | H1: un alta guardada por error no se deshace desde esta pantalla (la baja es otro tema) |
| 4 | Consistencia y estándares (Consistency and Standards) | Botón primario y secundario con las clases de la hoja del panel; el formulario usa controles nativos | `AltaDeTramo.razor`, `panel.css` | no revisado en navegador |
| 5 | Prevenir errores (Error Prevention) | La guarda de `Enviando` impide un segundo alta con un doble envío. Las reglas (ruta que existe, rango de progresivas, formato) se conocen recién al guardar | EJ-N4.10, paso 12 | H2: el rango de las progresivas no se dice antes de guardar |
| 6 | Reconocer antes que recordar (Recognition Rather than Recall) | La superficie se elige de una lista. El código hay que escribirlo, y la ruta tiene que existir: la persona tiene que recordar qué rutas hay | `AltaDeTramo.razor`; el 422 «La ruta RN1234 no existe.», EJ-N4.10, paso 9 | H3: no hay lista ni ayuda de las rutas existentes |
| 7 | Flexibilidad y eficiencia (Flexibility and Efficiency of Use) | Una sola tarea, de cuatro campos: no hay atajos que evaluar | — | no aplica a esta prueba |
| 8 | Diseño estético y mínimo (Aesthetic and Minimalist Design) | Cuatro campos, una ayuda y dos botones | `AltaDeTramo.razor` | no revisado en navegador |
| 9 | Reconocer, diagnosticar y recuperarse de los errores (Help Users Recognize, Diagnose, and Recover from Errors) | Cada rechazo va debajo de su campo, con el texto de la regla; lo cargado queda; al corregir, el mensaje se va. Si el 422 se tratara como un error cualquiera, la persona leería «…(respuesta 422)…» sin saber qué campo cambiar | EJ-N4.10, pasos 9 y 11; pasos 3 y 5 de esta carpeta | — |
| 10 | Ayuda y documentación (Help and Documentation) | Sólo el código tiene un ejemplo («Por ejemplo, RN99990040.»); las progresivas no dicen su formato decimal | `AltaDeTramo.razor` | H4: ¿coma o punto en «31,5»? Lo dirá la prueba con usuario |

**Las dos preguntas del tema.** Si el alta no avisara que espera al servidor, fallaría la 1. Si un rechazo del servicio se mostrara sólo como «Error», fallaría la 9: es la falla 1 de EJ-N4.10 (paso 11).

**Lo que sigue.** H2, H3 y H4 son lo que la prueba con un usuario de carga tiene que mirar: si la persona tropieza ahí, el hallazgo pasa de opinión a observación, y va a `Registro.md`.
