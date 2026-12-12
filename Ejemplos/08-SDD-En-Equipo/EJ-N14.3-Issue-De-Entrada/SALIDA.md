# SALIDA · EJ-N14.3

La comprobación del formulario `requerimiento.yml` y de tres pedidos escritos con sus campos. **No hay ejecución contra GitHub:** el ejemplo es un documento. Lo que se corrió es `comprobar.py`, y su salida se pega entera.

**Fecha:** 2026-12-09. **Herramientas:** Python 3.13.5 y PyYAML 6.0.2, en Linux. **Quién:** quien escribió el capítulo, con asistencia de IA. La revisión de un compañero, con la misma orden, queda para la revisión del capítulo.

## 1. Qué se comprueba

- **Parte A, el formulario,** contra las reglas de GitHub Docs para los formularios de issue («Syntax for issue forms» y «Syntax for GitHub's form schema», consultadas el 2026-12-09): las tres claves obligatorias; que no haya una clave que la página no nombra; que cada elemento sea de uno de los seis tipos; que cada campo tenga su rótulo; que los `id` usen sólo letras, números, `-` y `_`, y no se repitan; que el desplegable tenga opciones y no repita ninguna.
- **Parte B, el pedido,** contra el formulario: que tenga título y que cada campo obligatorio tenga su apartado (`### Rótulo`), con texto; que la respuesta del desplegable sea una de sus opciones.

Los tres pedidos:

| Archivo | Qué es |
| --- | --- |
| `issue-de-entrada.md` | El pedido del alta de bacheo (la historia HC-5 del caso de estudio), con todos los campos |
| `pedido-en-una-linea.md` | El mismo pedido, como llega cuando nadie lo ordena: un título y una línea. Es la falla provocada |
| `pedido-vago.md` | Un pedido con todos los apartados, que no dice nada que se pueda comprobar |

## 2. Las órdenes

Desde la carpeta del ejemplo:

```bash
python3 comprobar.py requerimiento.yml issue-de-entrada.md
python3 comprobar.py requerimiento.yml pedido-en-una-linea.md
python3 comprobar.py requerimiento.yml pedido-vago.md
```

## 3. La salida completa

```text
### fecha: 2026-12-09T23:50:34Z
### $ python3 --version
Python 3.13.5
### $ python3 -c "import yaml; print(yaml.__version__)"
6.0.2
### $ sha256sum requerimiento.yml issue-de-entrada.md pedido-en-una-linea.md pedido-vago.md comprobar.py
3c02c13ca0fce8e57ec22d86c5c4ba26c26f24877d47fe2ed87754e76c881c2b  requerimiento.yml
c17c6f521a6d94972ed6d6e202b953008b52f186a7f166d9460b7762f64601a6  issue-de-entrada.md
1e510d5c6ae0823c1554e2424fae471051a07c900cb0c6a6cb571b6b0eaa7ccc  pedido-en-una-linea.md
74fab8ec4f705b678863b20c4eb5723910979d36bcd9782c494b9346a29c04f8  pedido-vago.md
0eb8d0464a767c993d8403cdbc5ee57bb26e7b1134e02ce3d97574da340a9ab4  comprobar.py
### $ python3 comprobar.py requerimiento.yml issue-de-entrada.md
formulario: requerimiento.yml   pedido: issue-de-entrada.md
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
  OK     título: «Alta de un bacheo sobre un tramo que ya existe» (10 palabras)
  OK     «Problema» (obligatorio): 55 palabras
  OK     «Casos de uso» (obligatorio): 87 palabras
  OK     «Criterios de aceptación» (obligatorio): 94 palabras
  OK     «Clase de pedido (propuesta)» (obligatorio): 11 palabras
  OK     «De dónde sale» (opcional): 28 palabras
  OK     «Contexto» (opcional): 36 palabras
faltas: 0
### (salida: 0)
### $ python3 comprobar.py requerimiento.yml pedido-en-una-linea.md
formulario: requerimiento.yml   pedido: pedido-en-una-linea.md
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
  OK     título: «Bacheos» (1 palabras)
  FALTA  «Problema» (obligatorio): sin apartado o vacío
  FALTA  «Casos de uso» (obligatorio): sin apartado o vacío
  FALTA  «Criterios de aceptación» (obligatorio): sin apartado o vacío
  FALTA  «Clase de pedido (propuesta)» (obligatorio): sin apartado o vacío
  AVISO  «De dónde sale» (opcional): sin completar
  AVISO  «Contexto» (opcional): sin completar
faltas: 4
### (salida: 1)
### $ python3 comprobar.py requerimiento.yml pedido-vago.md
formulario: requerimiento.yml   pedido: pedido-vago.md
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
  OK     título: «Mejorar lo de los bacheos» (5 palabras)
  OK     «Problema» (obligatorio): 6 palabras
  OK     «Casos de uso» (obligatorio): 5 palabras
  OK     «Criterios de aceptación» (obligatorio): 6 palabras
  OK     «Clase de pedido (propuesta)» (obligatorio): 3 palabras
  AVISO  «De dónde sale» (opcional): sin completar
  AVISO  «Contexto» (opcional): sin completar
faltas: 0
### (salida: 0)
```

## 4. Lo que mostró

- **El formulario cumple las reglas leídas:** tres claves obligatorias, una opcional (`labels`), siete elementos de tres tipos (`markdown`, `textarea` y `dropdown`) y seis `id` distintos.
- **`issue-de-entrada.md` no tiene faltas** (salida 0): los cuatro campos obligatorios y los dos opcionales tienen texto, y la clase elegida es una opción del desplegable.
- **`pedido-en-una-linea.md` tiene cuatro faltas** (salida 1): le faltan los cuatro campos obligatorios. Es el pedido que obliga a preguntar todo de nuevo.
- **`pedido-vago.md` no tiene faltas** (salida 0), y es un mal pedido. La orden cuenta apartados y palabras; no lee lo que dicen. Que un criterio se pueda mostrar con un dato lo juzga una persona, con la lista de verificación del capítulo.

## 5. Lo que esta comprobación no dice

- **Que GitHub acepte el formulario.** No se subió a ningún repositorio. Las reglas de la parte A son las que se leyeron en las dos páginas; si GitHub exige otra, la comprobación no la ve. El formulario en un repositorio se captura con la publicación (EJ-N14.7).
- **Cómo arma GitHub el cuerpo del issue** a partir de las respuestas. Los apartados `### Rótulo` de los tres archivos son la forma que eligió este ejemplo para escribir un pedido campo por campo; no son una captura de un issue.
- **Que la etiqueta `needs-triage` exista** en el repositorio: se mira a mano.
- **Que el pedido sea bueno.** Arriba, `pedido-vago.md`.
- **Otros sistemas.** Se corrió sólo en Linux, con las versiones de arriba.
