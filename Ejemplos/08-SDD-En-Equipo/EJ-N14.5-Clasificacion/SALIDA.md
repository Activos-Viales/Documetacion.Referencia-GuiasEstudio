# SALIDA · EJ-N14.5

La comprobación de tres pedidos del caso y de su clasificación. **No hay ejecución contra GitHub ni con un agente:** el ejemplo es un documento. Lo que se corrió son dos órdenes de texto, y su salida se pega entera.

**Fecha:** 2026-12-10 (la salida trae la hora en UTC). Se volvió a correr después de cambiar dos frases de `clasificacion.md`: quién decide que entra el pedido 2 y por qué el pedido 3 no es un defecto. **Herramientas:** Python 3.13.5 y PyYAML 6.0.2, en Linux. **Quién:** quien escribió el capítulo, con asistencia de IA. La revisión de un compañero, con las mismas órdenes, queda para la revisión del capítulo.

## 1. Qué se comprueba

- **Los tres pedidos, contra el formulario** `requerimiento.yml`, con la orden `comprobar.py` del ejemplo EJ-N14.3 (la carpeta de al lado): que cada uno tenga su título y los cuatro campos obligatorios.
- **La clasificación, contra lo acordado,** con `cotejar.py`: que cada pedido clasificado exista; que su clase sea una de las cuatro; que el camino nombre el de su clase; que toda cita de «Lo acordado» esté, literal, en `lo-acordado.md`, y que un defecto traiga por lo menos una; que diga quién decide que entra.
- **La falla provocada:** `clasificacion-apurada.md`, la misma clasificación hecha de apuro. Tiene dos errores.

## 2. Las órdenes

Desde la carpeta del ejemplo:

```bash
python3 ../EJ-N14.3-Issue-De-Entrada/comprobar.py ../EJ-N14.3-Issue-De-Entrada/requerimiento.yml pedido-1-defecto.md
python3 ../EJ-N14.3-Issue-De-Entrada/comprobar.py ../EJ-N14.3-Issue-De-Entrada/requerimiento.yml pedido-2-idea.md
python3 ../EJ-N14.3-Issue-De-Entrada/comprobar.py ../EJ-N14.3-Issue-De-Entrada/requerimiento.yml pedido-3-cambio-de-intencion.md
python3 cotejar.py lo-acordado.md clasificacion.md
python3 cotejar.py lo-acordado.md clasificacion-apurada.md
```

## 3. La salida completa

```text
### fecha: 2026-12-10T04:03:54Z
### $ python3 --version
Python 3.13.5
### sale con 0
### $ python3 -c "import yaml; print(yaml.__version__)"
6.0.2
### sale con 0
### $ sha256sum lo-acordado.md pedido-1-defecto.md pedido-2-idea.md pedido-3-cambio-de-intencion.md clasificacion.md clasificacion-apurada.md cotejar.py ../EJ-N14.3-Issue-De-Entrada/comprobar.py ../EJ-N14.3-Issue-De-Entrada/requerimiento.yml
5e0bfb9b4bc6a59cf23b276d2f7968787b56f012ae97eb26c76d0143a04121b4  lo-acordado.md
3827ddb11584d9ee147693b42a12e3aa842008c10d72a85cb245e5adcf5e9af3  pedido-1-defecto.md
412399422ab0f4ed2c4a0a1715bdc852c1e62f648a9ab53fea055570cffc9307  pedido-2-idea.md
5e1a6f4e4b6ad01200e07ecc06e4cfaaa6f8930c8b873c46dfdb553ec3c20838  pedido-3-cambio-de-intencion.md
a99324e2da1c5a63944f1a57881eef0832e530760b15e5cccba23537775058e9  clasificacion.md
8b61f93e53265a1a9cdccd12f2892b9c11c8ca3185730f33967f3c1f03957f67  clasificacion-apurada.md
55bf2897d52dd831b6550c6360356805cd7bf264a6e8496519349a218ee0ee86  cotejar.py
0eb8d0464a767c993d8403cdbc5ee57bb26e7b1134e02ce3d97574da340a9ab4  ../EJ-N14.3-Issue-De-Entrada/comprobar.py
3c02c13ca0fce8e57ec22d86c5c4ba26c26f24877d47fe2ed87754e76c881c2b  ../EJ-N14.3-Issue-De-Entrada/requerimiento.yml
### sale con 0
### $ python3 ../EJ-N14.3-Issue-De-Entrada/comprobar.py ../EJ-N14.3-Issue-De-Entrada/requerimiento.yml pedido-1-defecto.md
formulario: ../EJ-N14.3-Issue-De-Entrada/requerimiento.yml   pedido: pedido-1-defecto.md
A. El formulario
  OK     tiene la clave obligatoria «name»
  OK     tiene la clave obligatoria «description»
  OK     tiene la clave obligatoria «body»
  OK     todas sus claves son las ocho que nombra la página
  OK     7 elementos, 6 campos, 6 id distintos
  OK     campos obligatorios (4): Problema · Casos de uso · Criterios de aceptación · Clase de pedido (propuesta)
  AVISO  etiquetas que nombra: needs-triage. Que existan en el repositorio se mira a mano.
  AVISO  «required» sólo se hace cumplir en repositorios públicos (GitHub Docs).
B. El pedido, contra el formulario
  OK     título: «El alta acepta un tramo que termina donde empieza» (9 palabras)
  OK     «Problema» (obligatorio): 58 palabras
  OK     «Casos de uso» (obligatorio): 23 palabras
  OK     «Criterios de aceptación» (obligatorio): 22 palabras
  OK     «Clase de pedido (propuesta)» (obligatorio): 9 palabras
  OK     «De dónde sale» (opcional): 28 palabras
  OK     «Contexto» (opcional): 43 palabras
faltas: 0
### sale con 0
### $ python3 ../EJ-N14.3-Issue-De-Entrada/comprobar.py ../EJ-N14.3-Issue-De-Entrada/requerimiento.yml pedido-2-idea.md
formulario: ../EJ-N14.3-Issue-De-Entrada/requerimiento.yml   pedido: pedido-2-idea.md
A. El formulario
  OK     tiene la clave obligatoria «name»
  OK     tiene la clave obligatoria «description»
  OK     tiene la clave obligatoria «body»
  OK     todas sus claves son las ocho que nombra la página
  OK     7 elementos, 6 campos, 6 id distintos
  OK     campos obligatorios (4): Problema · Casos de uso · Criterios de aceptación · Clase de pedido (propuesta)
  AVISO  etiquetas que nombra: needs-triage. Que existan en el repositorio se mira a mano.
  AVISO  «required» sólo se hace cumplir en repositorios públicos (GitHub Docs).
B. El pedido, contra el formulario
  OK     título: «Puntaje de prioridad de reparación por tramo» (7 palabras)
  OK     «Problema» (obligatorio): 30 palabras
  OK     «Casos de uso» (obligatorio): 16 palabras
  OK     «Criterios de aceptación» (obligatorio): 15 palabras
  OK     «Clase de pedido (propuesta)» (obligatorio): 10 palabras
  OK     «De dónde sale» (opcional): 20 palabras
  OK     «Contexto» (opcional): 21 palabras
faltas: 0
### sale con 0
### $ python3 ../EJ-N14.3-Issue-De-Entrada/comprobar.py ../EJ-N14.3-Issue-De-Entrada/requerimiento.yml pedido-3-cambio-de-intencion.md
formulario: ../EJ-N14.3-Issue-De-Entrada/requerimiento.yml   pedido: pedido-3-cambio-de-intencion.md
A. El formulario
  OK     tiene la clave obligatoria «name»
  OK     tiene la clave obligatoria «description»
  OK     tiene la clave obligatoria «body»
  OK     todas sus claves son las ocho que nombra la página
  OK     7 elementos, 6 campos, 6 id distintos
  OK     campos obligatorios (4): Problema · Casos de uso · Criterios de aceptación · Clase de pedido (propuesta)
  AVISO  etiquetas que nombra: needs-triage. Que existan en el repositorio se mira a mano.
  AVISO  «required» sólo se hace cumplir en repositorios públicos (GitHub Docs).
B. El pedido, contra el formulario
  OK     título: «Falta poder corregir un bacheo y marcarlo reparado» (8 palabras)
  OK     «Problema» (obligatorio): 57 palabras
  OK     «Casos de uso» (obligatorio): 42 palabras
  OK     «Criterios de aceptación» (obligatorio): 54 palabras
  OK     «Clase de pedido (propuesta)» (obligatorio): 9 palabras
  OK     «De dónde sale» (opcional): 48 palabras
  OK     «Contexto» (opcional): 27 palabras
faltas: 0
### sale con 0
### $ python3 cotejar.py lo-acordado.md clasificacion.md
lo acordado: lo-acordado.md   clasificación: clasificacion.md
pedido-1-defecto.md · defecto
  OK     el pedido está en la carpeta
  OK     la clase es una de las cuatro
  OK     el camino nombra «bug»
  OK     1 cita(s) de lo acordado, literal(es)
  OK     dice quién decide que entra
pedido-2-idea.md · idea a evaluar
  OK     el pedido está en la carpeta
  OK     la clase es una de las cuatro
  OK     el camino nombra «assess»
  OK     1 cita(s) de lo acordado, literal(es)
  OK     dice quién decide que entra
pedido-3-cambio-de-intencion.md · cambio de intención
  OK     el pedido está en la carpeta
  OK     la clase es una de las cuatro
  OK     el camino nombra «spec»
  OK     1 cita(s) de lo acordado, literal(es)
  OK     dice quién decide que entra
pedidos: 3   faltas: 0
### sale con 0
### $ python3 cotejar.py lo-acordado.md clasificacion-apurada.md
lo acordado: lo-acordado.md   clasificación: clasificacion-apurada.md
pedido-1-defecto.md · defecto
  OK     el pedido está en la carpeta
  OK     la clase es una de las cuatro
  OK     el camino nombra «bug»
  OK     1 cita(s) de lo acordado, literal(es)
  OK     dice quién decide que entra
pedido-2-idea.md · cambio de intención
  OK     el pedido está en la carpeta
  OK     la clase es una de las cuatro
  OK     el camino nombra «spec»
  AVISO  sin cita de lo acordado
  OK     dice quién decide que entra
pedido-3-cambio-de-intencion.md · defecto
  OK     el pedido está en la carpeta
  OK     la clase es una de las cuatro
  OK     el camino nombra «bug»
  FALTA  la cita no está en lo acordado: «El sistema tiene que dejar corregir un bacheo.»
  OK     dice quién decide que entra
pedidos: 3   faltas: 1
### sale con 1
```

## 4. Lo que se ve

- **Los tres pedidos pasan el formulario.** El de la idea también: en «Criterios de aceptación» dice «No los tengo», y la orden cuenta palabras, no criterios. Que un pedido no traiga criterios es un dato para clasificarlo, no una falta de forma.
- **La clasificación del ejemplo no tiene faltas.** Las tres citas de «Lo acordado» están, letra por letra, en `lo-acordado.md`.
- **La falla provocada.** La clasificación apurada sale con 1. Al pedido 3 lo llama «defecto», como propuso quien lo pidió, y la frase que cita («El sistema tiene que dejar corregir un bacheo.») no está en lo acordado: nadie aceptó nunca ese criterio. Sin un criterio acordado que el sistema no cumple, no hay defecto.

## 5. Lo que la orden no dice

- **No dice si la clasificación es la correcta.** En la misma clasificación apurada, el pedido 2 (la idea del puntaje) va derecho a una spec nueva, sin evaluarse y con quien la propuso decidiendo que entra. La orden lo deja pasar, con un aviso: la clase es una de las cuatro y el camino es el de esa clase. Ese error lo ve una persona, con las preguntas de T-N14.4.1.
- **No lee el pedido.** No compara lo que el pedido cuenta con el criterio citado: mira que la cita exista.
- **No habla con GitHub.** El tipo, la etiqueta y el comentario de clasificación de cada issue se capturan con la publicación del repositorio de guías (EJ-N14.7).
- **No corre nada del caso.** El pedido 1 es inventado: ninguna orden de esta carpeta carga un tramo, y este ejemplo no dice que el alta de tramo de las guías tenga ese defecto.
