# EJ-N11.9 · El ejemplo común: datos, enunciado y verificación

**Qué es.** La base de los ejemplos de la guía 4. Tiene el enunciado del asistente de inspección (dos tareas: consultar y registrar), los datos sobre los que trabaja y un verificador que dice si las dos tareas salieron bien. No tiene ningún agente ni usa ningún modelo: cada marco arma su asistente en su propia carpeta y lo verifica contra esta. Todos los datos son ILUSTRATIVOS.

**Lo usan:** los ejemplos de los marcos para construir agentes (`01-LangChain/`, `02-Agents-SDK/`, `03-Agent-Framework/`) y los de los marcos para organizar (`04-BMAD/`, `05-Agent-OS/`, `06-Agent-Skills/`).

## Qué hay en la carpeta

| Ruta | Qué es |
| --- | --- |
| `ENUNCIADO.md` | Las dos tareas, los datos en una tabla y el resultado esperado |
| `datos/inventario.json` | El inventario de partida: dos tramos y cuatro bacheos |
| `verificar.py` | El verificador, sólo con la biblioteca estándar de Python |
| `referencia/` | Una respuesta y un inventario escritos a mano que cumplen el enunciado |
| `falla/` | Una respuesta y un inventario con errores a propósito, para la falla provocada |
| `SALIDA.md` | Las órdenes y lo que imprimieron |

## Cómo se usa desde un ejemplo

1. El ejemplo copia `datos/inventario.json` a su carpeta de trabajo; el original no se toca.
2. Corre la tarea 1 y guarda la respuesta del asistente en un archivo de texto.
3. Corre la tarea 2 sobre la copia del inventario.
4. Pasa los dos archivos por el verificador:

```bash
python verificar.py --respuesta <respuesta.md> --inventario-despues <copia-del-inventario.json>
```

## Cómo se corre aquí

Desde esta carpeta, con Docker, sobre la referencia escrita a mano:

```bash
docker run --rm --user $(id -u):$(id -g) -e HOME=/tmp -e PYTHONDONTWRITEBYTECODE=1 \
  -v "$PWD":/ej:ro -w /ej python:3.13.18-slim \
  python verificar.py --respuesta referencia/respuesta-consulta.md \
    --inventario-despues referencia/inventario-despues.json
```

La falla provocada, con la misma orden y la carpeta `falla/`:

```bash
docker run --rm --user $(id -u):$(id -g) -e HOME=/tmp -e PYTHONDONTWRITEBYTECODE=1 \
  -v "$PWD":/ej:ro -w /ej python:3.13.18-slim \
  python verificar.py --respuesta falla/respuesta-consulta.md \
    --inventario-despues falla/inventario-despues.json
```

Con Python 3.13 instalado, alcanza con `python verificar.py …`. El verificador sale con 0 si todo pasa, con 1 si algo falla y con 2 si la orden está mal escrita.

## Qué comprueba el verificador

- **Tarea 1:** calcula de los datos qué bacheos tiene que nombrar la respuesta (los detectados de `RN99990020`) y cuáles no (el reparado y el del otro tramo), y busca sus progresivas entre los números del texto, con coma o con punto decimal.
- **Tarea 2:** que haya un bacheo nuevo y sólo uno, con el tramo, la progresiva, el área y el estado que pide la tarea, un `id` con forma de GUID, una `fechaAlta` ISO 8601 y un `autorAlta` no vacío; y que los tramos y los otros bacheos sigan iguales.

## Lo que no comprueba

- **Cómo se llegó a la respuesta.** Un asistente que contestara de memoria, sin leer el inventario, pasaría la tarea 1 si acierta los números. Qué herramienta pidió el modelo y qué ejecutó el código se ve en la corrida de cada marco, no aquí.
- **El sentido del texto.** La tarea 1 se juzga por los números que aparecen. Una respuesta que nombrara el km 9,1 para decir que lo deja afuera por estar reparado no pasaría, aunque sea correcta. Una que pusiera sólo «3,25 y 7,4», sin una palabra más, pasaría.
- **Que el autor sea el verdadero.** El verificador mira que `autorAlta` no esté vacío, no de dónde salió.
