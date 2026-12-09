# EJ-N9.3 · El KMZ en QGIS

Ejemplo puntual del complemento de Mapas y GIS, capítulo U-N9.2 (T-N9.2.4). Estado: A CONSTRUIR, construido y corrido el 2026-12-09.

## Qué demuestra

- Que un KMZ es un ZIP con un KML adentro, en WGS 84, y que QGIS lo abre **sin convertirlo**: se anotan su SRC, sus tipos de geometría, la altura y los atributos.
- Lo que el KMZ trae y la capa de la base no guarda: altura, estilo, nombre, descripción y elementos de otro tipo en el mismo archivo.
- El pegado de la línea en el tramo que no tiene dibujo, con la cuenta del técnico, y la consulta que muestra capa, autor y fecha. **Falla provocada:** la línea con altura no entra en la columna sin altura.
- Que QGIS 3.44.16 corre sin pantalla en un contenedor: abre el proyecto `.qgs`, edita contra PostGIS y exporta el mapa a PNG.

El KMZ y las líneas son ILUSTRATIVOS; los tramos son los del caso. El mecanismo de autor y fecha (un disparador) es ILUSTRATIVO: en el caso lo decide el registro de decisión de la guía 1. Las cuentas y la capa publicada se tratan en U-N9.3.

## Qué hay en la carpeta

| Ruta | Qué es |
| --- | --- |
| `correr.sh` | Lo del anfitrión: la base en segundo plano, QGIS en su red, la consulta y el cierre |
| `paso-base.sh` | Dentro de la base: arranca PostgreSQL, carga `src/base.sql` y queda sirviendo hasta `docker stop` |
| `paso-qgis.sh` | Dentro de QGIS: la versión y los cuatro guiones de Python |
| `src/doc.kml` | El KML sintético: una línea con altura y un punto |
| `src/armar-kmz.py` | Arma `src/red-sintetica.kmz` (siempre igual, byte a byte) |
| `src/red-sintetica.kmz` | El KMZ, como lo exportaría Google Earth. Lo lee también EJ-N9.10 |
| `src/base.sql` | La capa `tramo`, el autor y la fecha, y la cuenta `tecnico` |
| `src/comun.py` | Lo común de PyQGIS: arrancar sin pantalla y armar las capas |
| `src/abrir-kmz.py` | Abre el KMZ y anota lo que trae |
| `src/armar-proyecto.py` | Arma `src/red.qgs` con las capas del KMZ y la de PostGIS |
| `src/pegar-linea.py` | Abre `red.qgs`, pega la línea como técnico y exporta el PNG |
| `src/red.qgs`, `src/red_attachments.zip` | El proyecto de QGIS que dejó la corrida (sin credenciales) |
| `tests/comprobar.sql` | La consulta de capa, autor y fecha, y las comprobaciones |
| `capturas/red-en-qgis.png` | El mapa exportado por QGIS |
| `SALIDA.md` | La salida capturada, con las imágenes, sus digests y la fecha |

## Precondiciones

- Docker Engine y las imágenes `qgis/qgis:3.44.16-noble` (unos 3,8 GB) y `postgis/postgis:18-3.7` (etiquetas fijas, nunca `latest`).
- No hace falta QGIS instalado ni .NET.

## Cómo se corre

Desde la raíz del repo de guías:

```bash
bash Ejemplos/Complementos/Mapas/EJ-N9.3-KMZ-En-QGIS/correr.sh
```

En un QGIS de escritorio, el mismo recorrido es: abrir `src/red-sintetica.kmz` como capa vectorial, anotar su SRC y su tipo, conectar la base con la cuenta del técnico, copiar la línea y pegarla en el tramo `RN99990030`. Ese recorrido por menús no se capturó y sus nombres de menú quedan SIN VERIFICAR: la corrida usa los mismos objetos de QGIS desde Python.

## Resultado

Ver `SALIDA.md`.
