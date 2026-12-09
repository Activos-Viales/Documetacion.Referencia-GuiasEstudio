# EJ-N9.4 · QGIS con dos cuentas

Ejemplo de integración del complemento de Mapas y GIS, capítulo U-N9.3 (T-N9.3.1 y T-N9.3.2). Estado: A CONSTRUIR, construido y corrido el 2026-12-09.

## Qué demuestra

- Que QGIS se integra **por los datos**: abre la tabla `"Tramos"` de PostGIS con una conexión directa, sin plugin ni API de por medio, y lo que puede hacer lo decide la cuenta de la conexión.
- Con la cuenta del técnico, `tramos_tecnico`: completa la línea de dos tramos y la base deja **fecha y autor** de la modificación, sin tocar el autor del alta.
- **Fallas provocadas:** el técnico intenta borrar un tramo, cambiar una progresiva y firmar a nombre de otra persona; la cuenta de consulta, `tramos_consulta`, intenta mover una línea y borrar un tramo; la cuenta de la aplicación, `tramos_app`, intenta mover una línea. Se ve qué ofrece QGIS con cada cuenta y qué rechaza la base.
- La tabla de «qué puede cada cuenta», leída de la base, para registrar qué puede cada una.
- Que el proyecto `.qgs` no guarda ninguna credencial: el mismo archivo sirve para las dos cuentas.

El mecanismo de fecha y autor es uno de los dos que discute el ADR abierto de la guía 1 (U-N1.7, «la base los pone»): es ILUSTRATIVO, porque esa decisión sigue abierta. Aquí se comprueba el autor; no se elige su mecanismo. Los tramos, las líneas, las cuentas y los autores (`ana.carga`, `beto.carga`) son ILUSTRATIVOS; el sistema de referencia (EPSG:4326) también. La capa publicada y la regla de la provincia son de EJ-N9.5.

## La base, por su ruta y sin copiarla

| Paso | Archivo | De dónde |
| --- | --- | --- |
| 20 | `20-cuentas.sh`: la dueña, la cuenta de la aplicación y los roles `tramos_aplicacion` y `tramos_qgis` | `../../../02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/db/` |
| 30 | `30-esquema.sh` y `esquema.sql`: las tablas del caso y el disparador de fecha y autor (migraciones de EJ-N3.15) | ídem |
| 40 | `db/40-cuentas-qgis.sh` y `db/geometria-y-permisos.sql`: las cuentas del técnico y de consulta, la geometría y los permisos por columna | esta carpeta |
| 50 | `datos.sql`: zonas y rutas del conjunto de ejemplo | `../../../01-Clean/EJ-N2.12-Volcado-Y-Restauracion/sql/` |
| 60 | `db/60-tramos.sql`: dos tramos dados de alta por la aplicación, sin línea | esta carpeta |

EJ-N9.5 levanta la misma base con estos archivos, por su ruta.

## Qué hay en la carpeta

| Ruta | Qué es |
| --- | --- |
| `correr.sh` | Lo del anfitrión: la base, QGIS con cada cuenta, la consulta, las fallas por SQL y el cierre |
| `paso-qgis.sh` | Dentro de QGIS: `tecnico` (versión, proyecto y edición) o `consulta` |
| `.env.example` | Las claves que hacen falta. La copia con valores va **fuera** del repositorio |
| `db/` | Lo que la base corre al crearse (pasos 40 y 60) y los permisos |
| `src/comun.py` | Lo común de PyQGIS: arrancar sin pantalla, la capa, intentar un cambio |
| `src/armar-proyecto.py` | Arma `src/tramos.qgs` |
| `src/editar-como-tecnico.py` | La edición del técnico, tres fallas y la captura |
| `src/intentar-como-consulta.py` | Dos fallas con la cuenta de consulta |
| `src/tramos.qgs`, `src/tramos_attachments.zip` | El proyecto que dejó la corrida, sin credenciales (QGIS escribe los dos) |
| `tests/que-puede-cada-una.sql` | Qué puede cada cuenta sobre `"Tramos"`, según la base |
| `tests/comprobar.sql` | Capa, autor y fecha, y las comprobaciones |
| `capturas/tramos-en-qgis.png` | El mapa que exportó QGIS después de la edición, sin fondo de calles |
| `SALIDA.md` | La salida capturada |

## Precondiciones

- Docker Engine y las imágenes `qgis/qgis:3.44.16-noble` (unos 3,8 GB) y `postgis/postgis:18-3.7`, con esas etiquetas (nunca `latest`).
- No hace falta QGIS instalado, ni .NET, ni red: la base corre sin red y QGIS sólo ve el `127.0.0.1` de la base.

## Cómo se corre

```bash
cp .env.example ../../../../pruebas-mapas.env     # fuera del repositorio; completá las claves
CLAVES=../../../../pruebas-mapas.env bash correr.sh
```

Sin `CLAVES`, `correr.sh` inventa claves para esa corrida y no las muestra. Al terminar para la base y no queda ningún contenedor ni volumen.
