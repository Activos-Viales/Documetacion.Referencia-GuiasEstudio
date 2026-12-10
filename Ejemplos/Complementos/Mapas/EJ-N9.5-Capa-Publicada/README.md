# EJ-N9.5 · La capa publicada y la regla en la base

Ejemplo de integración del complemento de Mapas y GIS, capítulo U-N9.3 (T-N9.3.3 y T-N9.3.4). Estado: A CONSTRUIR, construido y corrido el 2026-12-09.

## Qué demuestra

- **La capa publicada** (`capa_tramos`, una vista): lo que abre quien sólo consulta y lo que muestra el mapa. Sin bajas, con los catálogos legibles (ruta, zona, superficie) y las claves de cruce (código de ruta, código de tramo, progresivas). El tramo sin ruta o sin código sale marcado como incompleto.
- **La regla de la provincia en la base:** una línea que no queda entera dentro del límite de la provincia no se guarda, venga de QGIS, de la aplicación o de la cuenta de administración. La frena un disparador con `ST_CoveredBy`.
- **Fallas provocadas:** abrir la tabla `"Tramos"` en lugar de la capa (aparece la baja); la regla apagada dentro de una transacción que se deshace (la línea de afuera entra); la cuenta de consulta que intenta deshacer una baja o escribir en la capa.
- En QGIS, sin pantalla: la capa publicada frente a la tabla, con la cuenta de consulta, y el mapa en PNG; con la cuenta del técnico, el guardado que la base rechaza, y dos ediciones del mismo tramo a la vez, donde **prevalece la última que guarda**.

**Lo que no hace:** la prueba automatizada de acceso de consulta y de provincia. Vive en la guía 2 (T-N5.4.2, EJ-N5.13), que lee `src/capa-y-reglas.sql` por su ruta. Aquí se comprueba con las consultas de `SALIDA.md`.

El límite de la provincia es un rectángulo ILUSTRATIVO, no el límite real; los tramos, las líneas, los autores y el sistema de referencia (EPSG:4326) también son ILUSTRATIVOS.

## La base

La de EJ-N9.4, con sus archivos por su ruta (`../EJ-N9.4-QGIS-Dos-Cuentas/`; ver su `README.md`), más el paso 70:

| Paso | Archivo | Qué hace |
| --- | --- | --- |
| 70 | `db/70-capa-y-reglas.sh` | Aplica `src/capa-y-reglas.sql` como la dueña de las tablas |

`src/capa-y-reglas.sql` se puede volver a aplicar y es lo que reusan EJ-N5.13 (guía 2) y la integración ID-3:
1. la baja lógica, `"DadoDeBaja"`, si la base todavía no la tiene (la suma la guía 1, EJ-N2.11), y el permiso de la aplicación para darla;
2. el límite de la provincia, `limite_provincia`;
3. la regla: la función `tramos_dentro_de_la_provincia()` y el disparador `"TR_Tramos_Provincia"`, que rechazan con SQLSTATE 23514;
4. la capa publicada, `capa_tramos`, que leen la cuenta de consulta, la de QGIS y la de la aplicación.

Pide las cuentas y los roles de EJ-N9.4 (`tramos_consulta`, `tramos_qgis`, `tramos_aplicacion`) y la columna `"Geometria"`.

## Qué hay en la carpeta

| Ruta | Qué es |
| --- | --- |
| `correr.sh` | Lo del anfitrión: la base, los datos con la cuenta de cada vía, la regla, la capa, QGIS y el cierre |
| `paso-qgis.sh` | Dentro de QGIS: `consulta` o `tecnico`. Importa `comun.py` de EJ-N9.4 |
| `db/70-capa-y-reglas.sh` | El paso 70 de la base |
| `src/capa-y-reglas.sql` | La capa publicada y la regla |
| `src/armar-proyecto.py` | Arma `src/capa-publicada.qgs`: la capa publicada y la tabla |
| `src/ver-como-consulta.py` | La capa frente a la tabla, con la cuenta de consulta, y la captura |
| `src/editar-como-tecnico.py` | El guardado rechazado y la edición simultánea |
| `src/capa-publicada.qgs`, `src/capa-publicada_attachments.zip` | El proyecto que dejó la corrida, sin credenciales (QGIS escribe los dos) |
| `tests/capa-frente-a-tabla.sql` | Lo que lee la cuenta de consulta |
| `tests/sin-la-regla.sql` | La falla provocada con la regla apagada, con `ROLLBACK` |
| `tests/cambio-de-rol.sql` | El técnico toma otro rol dentro de la sesión: la base sigue firmando con su cuenta (`session_user`); con `ROLLBACK` |
| `tests/sin-estructura.sql` | Las cuentas de las vías intentan apagar la regla (`ALTER TABLE`): sólo puede la dueña de la tabla |
| `tests/comprobar.sql` | Las comprobaciones finales |
| `capturas/capa-publicada.png` | El mapa de la capa publicada que exportó QGIS, sin fondo de calles |
| `SALIDA.md` | La salida capturada |

## Precondiciones y cómo se corre

Las de EJ-N9.4: Docker Engine, `qgis/qgis:3.44.16-noble` y `postgis/postgis:18-3.7`, sin red. Las claves, en el mismo archivo fuera del repositorio:

```bash
CLAVES="$HOME/pruebas-mapas.env" bash correr.sh
```
