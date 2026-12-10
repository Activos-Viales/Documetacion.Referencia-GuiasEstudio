# EJ-N14.3 · El issue de entrada

**Qué demuestra.** Cómo queda escrito un pedido para que un equipo pueda decidir qué hace con él: el problema, los casos de uso y los criterios de aceptación, en los campos del formulario `requerimiento.yml`. Y, al lado, el mismo pedido como llega cuando nadie lo ordena: un título y una línea.

**Tema.** T-N14.3.2 (el issue de entrada), del capítulo U-N14.3 de la guía 8, «SDD en equipo».

**Los datos son ILUSTRATIVO.** El tramo, la progresiva y el área son el conjunto de ejemplo del caso de estudio (su historia HC-5). Las personas y el número de issue son inventados.

**No hay código del caso.** Es un ejemplo de documento: no tiene `src/` ni `tests/`. Su `SALIDA.md` registra la comprobación del formulario y de los pedidos, no una ejecución contra GitHub.

## Qué hay en la carpeta

| Archivo | Qué es |
| --- | --- |
| `requerimiento.yml` | El formulario de issue de la guía. Es una copia de la plantilla de la guía 8 (`Plantillas/requerimiento.yml`), para que la carpeta se compruebe sola |
| `issue-de-entrada.md` | El pedido del alta de bacheo, con todos los campos |
| `pedido-en-una-linea.md` | La versión mala: el pedido en una línea |
| `pedido-vago.md` | Un pedido con todos los apartados, que no dice nada que se pueda comprobar |
| `comprobar.py` | La orden que comprueba el formulario y un pedido |
| `SALIDA.md` | La salida de la orden sobre los tres pedidos, y lo que no dice |

## Precondiciones

- Haber leído T-N14.2.1 (qué es un issue y qué es un formulario de issue).
- Para la comprobación: Python 3 con PyYAML. La salida registrada se obtuvo con Python 3.13.5 y PyYAML 6.0.2. No hace falta una cuenta de GitHub ni un contenedor.

## Cómo se usa

1. Escribí tu pedido en un archivo, con un título (`# …`) y un apartado (`### Rótulo`) por cada campo del formulario, sin mirar `issue-de-entrada.md`.
2. Corré `python3 comprobar.py requerimiento.yml tu-pedido.md`.
3. Compará tu pedido con `issue-de-entrada.md`, campo por campo, con la lista de verificación de T-N14.3.2: ¿el problema dice a quién le pasa? ¿Cada criterio describe un caso que otra persona puede mostrar, con un dato o con una situación sin dudas?

## Resultado esperado

El de `SALIDA.md`: el pedido completo no tiene faltas; al de una línea le faltan los cuatro campos obligatorios; el vago pasa la orden y no pasa la lectura de una persona.

## Lo que este ejemplo no muestra

El formulario dentro de un repositorio de GitHub: la pantalla del formulario, el issue que resulta y su etiqueta. Eso se captura con la publicación del repositorio de guías (EJ-N14.7).
