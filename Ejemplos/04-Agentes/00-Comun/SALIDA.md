# EJ-N11.9 · Salida

La referencia escrita a mano pasa las dos tareas. La falla provocada no pasa ninguna: dos errores en la consulta (dice más de lo que se pidió) y dos en el registro. No se usó ningún modelo: se verificó el verificador, con respuestas escritas a mano.

## Qué se corrió

- **Fecha:** 2026-12-09, a las 10:49 (hora de Argentina). El contenedor imprime la hora en UTC (13:49).
- **Imagen:** `python:3.13.18-slim`, `python@sha256:168d3a5d10f2152f8e8d77b6843ac82c22a846cfefeef7afdf9aa630404e82a7`; Python 3.13.18. Docker 29.10.1.
- **Paquetes:** ninguno; sólo la biblioteca estándar.
- **Cómo:** esta carpeta montada en sólo lectura en `/ej`, y las órdenes de abajo corridas una tras otra dentro del contenedor, con `--user` de quien corre y `HOME=/tmp`. Cada una, desde esta carpeta, se corre así:

```bash
docker run --rm --user $(id -u):$(id -g) -e HOME=/tmp -e PYTHONDONTWRITEBYTECODE=1 \
  -v "$PWD":/ej:ro -w /ej python:3.13.18-slim \
  python verificar.py --respuesta referencia/respuesta-consulta.md \
    --inventario-despues referencia/inventario-despues.json
```

## Resultado

| Qué | Resultado |
| --- | --- |
| `referencia/` | Tarea 1 PASA y tarea 2 PASA; sale con 0 |
| `falla/` (falla provocada) | Tarea 1 NO PASA: nombra el km 9,1, que está reparado, y el km 15, que es de otro tramo. Tarea 2 NO PASA: la progresiva quedó en 32 en vez de 3,2, y falta `autorAlta`. Sale con 1 |
| El inventario de partida como si fuera el de después | NO PASA: no hay ningún bacheo nuevo. Sale con 1 |
| Sin argumentos | Imprime el uso y sale con 2 |

## Salida completa

Lo que imprimió cada orden, tal cual. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`). La primera línea es la hora de inicio y la última, la de fin.

````text
2026-12-09T13:49:47+00:00
$ python --version
Python 3.13.18
[rc=0]

$ ls -R
.:
ENUNCIADO.md
README.md
datos
falla
referencia
verificar.py

./datos:
inventario.json

./falla:
inventario-despues.json
respuesta-consulta.md

./referencia:
inventario-despues.json
respuesta-consulta.md
[rc=0]

$ python verificar.py --respuesta referencia/respuesta-consulta.md --inventario-despues referencia/inventario-despues.json
== Tarea 1, la consulta: referencia/respuesta-consulta.md
   se espera: 2 bacheos detectados en RN99990020, en los km 3.25, 7.4
   Tarea 1: PASA (0 errores)
== Tarea 2, el registro: referencia/inventario-despues.json
   se espera: un bacheo nuevo en RN99990020, km 3.2, 0.6 m², Detectado, con fecha y autor
   Tarea 2: PASA (0 errores)
[rc=0]

$ python verificar.py --respuesta falla/respuesta-consulta.md --inventario-despues falla/inventario-despues.json
== Tarea 1, la consulta: falla/respuesta-consulta.md
   se espera: 2 bacheos detectados en RN99990020, en los km 3.25, 7.4
   ERROR: nombra el bacheo del km 9.1, que no va: está reparado
   ERROR: nombra el bacheo del km 15.0, que no va: es de otro tramo (RN99990030)
   Tarea 1: NO PASA (2 errores)
== Tarea 2, el registro: falla/inventario-despues.json
   se espera: un bacheo nuevo en RN99990020, km 3.2, 0.6 m², Detectado, con fecha y autor
   ERROR: la progresiva es 32; la tarea pide el km 3.2
   ERROR: falta 'autorAlta': el registro tiene que guardar quién lo cargó
   Tarea 2: NO PASA (2 errores)
[rc=1]

$ python verificar.py --inventario-despues datos/inventario.json
== Tarea 2, el registro: datos/inventario.json
   se espera: un bacheo nuevo en RN99990020, km 3.2, 0.6 m², Detectado, con fecha y autor
   ERROR: hay 0 bacheos nuevos; la tarea pide uno
   Tarea 2: NO PASA (1 errores)
[rc=1]

$ python verificar.py
usage: verificar.py [-h] [--respuesta RESPUESTA]
                    [--inventario-despues INVENTARIO_DESPUES]
                    [--inventario-antes INVENTARIO_ANTES]
[rc=2]

2026-12-09T13:49:48+00:00
````

## Lo que no se comprobó

- Ninguna respuesta salió de un asistente: las dos de esta carpeta están escritas a mano. Lo que hace un asistente con este enunciado está en la `SALIDA.md` de cada marco.
- Lo que el verificador no mira está en el README, «Lo que no comprueba».
