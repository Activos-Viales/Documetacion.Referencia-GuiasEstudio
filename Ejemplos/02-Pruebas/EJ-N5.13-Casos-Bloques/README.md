# EJ-N5.13 · Los casos de los Bloques 1 y 2 contra PostGIS real, con la cuenta de cada vía

**Qué demuestra.** Las pruebas de base de los Bloques 1 y 2, cada una con la cuenta con que entra su vía: la de consulta (`tramos_consulta`), la del técnico que edita desde QGIS (`tramos_tecnico`, en el rol `tramos_qgis`) y la de la aplicación (`tramos_app`). Una clase por caso:

| Clase | Caso | Lo que la base tiene que hacer |
| --- | --- | --- |
| `LaCuentaDeConsultaTests` | la cuenta de consulta no escribe; la capa publicada | rechaza con 42501 el alta, la baja deshecha, el borrado y el cambio de un bacheo; la capa publicada no muestra la baja (la tabla sí) y marca el tramo al que le falta el código o la ruta |
| `LaCuentaDeTecnicoTests` | los límites de la cuenta del técnico | rechaza con 42501 que borre, que dé de baja, que cambie la superficie, que firme por otro, que cargue bacheos y que apague la regla de la provincia |
| `QgisYLaAplicacionConvivenTests` | QGIS y la aplicación conviven | la línea que corrige el técnico queda firmada con su cuenta, y la aplicación no la puede pisar (42501) |
| `LaReglaDeLaProvinciaTests` | la geometría fuera de la provincia | rechaza con 23514 la línea que sale del límite, venga de QGIS o de la aplicación |
| `ElCodigoRepetidoTests` | el código repetido | rechaza con 23505 el código que ya existe, cuando llega por QGIS, que no pasa por el caso de uso del alta |

**La escritura de QGIS se simula.** Las pruebas no abren QGIS: escriben con la cuenta del técnico, por SQL, la misma orden que manda QGIS al guardar la línea. QGIS frente a la misma base se ve en EJ-N9.4 y EJ-N9.5 (complemento de Mapas y GIS).

**Temas.** T-N5.4.2 (los casos del Plan por alcance: los de los Bloques). Los criterios de la capa publicada y de la regla en la base son los de T-N9.3.3 y T-N9.3.4; EJ-N9.5 los deja comprobados con consultas y no repite estas pruebas.

**De dónde sale.** No copia nada: la base se arma con los archivos de otros ejemplos, por su ruta, en el mismo orden que EJ-N9.5.

| Pieza | De dónde |
| --- | --- |
| las cuentas `tramos_duenio` y `tramos_app`, el esquema del caso, el disparador de la fecha y del autor | `../EJ-N5.8-PostGIS-Cuenta-App/db/` (20, 30 y `esquema.sql`) |
| las cuentas `tramos_tecnico` y `tramos_consulta`, la geometría y los permisos por columna | `../../Complementos/Mapas/EJ-N9.4-QGIS-Dos-Cuentas/db/` (40 y `geometria-y-permisos.sql`) |
| las zonas, las rutas y los dos tramos del conjunto de ejemplo | `../../01-Clean/EJ-N2.12-Volcado-Y-Restauracion/sql/datos.sql` y `EJ-N9.4…/db/60-tramos.sql` |
| la baja lógica, el límite de la provincia, la regla y la capa publicada | `../../Complementos/Mapas/EJ-N9.5-Capa-Publicada/` (`db/70-capa-y-reglas.sh` y `src/capa-y-reglas.sql`) |
| el alta de la aplicación | el caso de uso de EJ-N3.15, por ruta relativa desde el proyecto de pruebas |
| la imagen de la base | `postgis/postgis:18-3.7` |

**Los archivos.**

| Archivo | Qué hace |
| --- | --- |
| `compose.yaml` | la base (`db`) y el contenedor de las pruebas (`pruebas`, con el SDK) en la misma red; la base no se publica en el equipo |
| `.env.example` | las variables: las cinco claves y el usuario del contenedor de las pruebas. La copia con las claves va fuera del repositorio |
| `tests/EJ-N5.13.Tramos.Bloques.Tests/` | las cinco clases de la tabla y `BaseDeLaPrueba.cs` (una conexión por cuenta; cada intento negativo, en una transacción que se deshace) |
| `pruebas/sin-las-reglas.sql` | la falla provocada: la misma base sin las reglas que estas pruebas miran |

**Las pruebas con base** llevan la categoría `Base` y leen una variable propia por cuenta, nunca la de la API: `ConnectionStrings__TramosPruebas` (la aplicación, la misma de EJ-N5.8), `ConnectionStrings__TramosPruebasTecnico` y `ConnectionStrings__TramosPruebasConsulta`. `compose.yaml` las arma. Sin la variable, la prueba queda ignorada.

**Datos.** Los del conjunto de ejemplo del caso de estudio. El límite de la provincia es un rectángulo ILUSTRATIVO, no el límite real; las líneas, los tramos `RN99980110`, `RN99990210`, `RN99990310` y `RH00010410` y los nombres de las personas (`ana.carga`, `beto.carga`) también son ILUSTRATIVOS.

**Precondiciones.** Docker con Compose y las imágenes `postgis/postgis:18-3.7` y `mcr.microsoft.com/dotnet/sdk:10.0.403`.

**Cómo se corre** (desde esta carpeta, con las claves en `../../../../pruebas-bloques.env`):

```bash
docker compose --env-file ../../../../pruebas-bloques.env up -d --wait db     # la base: cuentas, esquema, datos, capa y regla
docker compose --env-file ../../../../pruebas-bloques.env run --rm pruebas    # las pruebas, con las tres cuentas
docker compose --env-file ../../../../pruebas-bloques.env down -v             # todo abajo, también el volumen
```

**Verlas fallar primero.** Antes de dar las pruebas por buenas, cada una tiene que verse en rojo. Sobre una base nueva, antes de las pruebas:

```bash
docker compose --env-file ../../../../pruebas-bloques.env up -d --wait db
docker compose --env-file ../../../../pruebas-bloques.env exec -T db psql -U postgres -d tramos -f /pruebas/sin-las-reglas.sql
docker compose --env-file ../../../../pruebas-bloques.env run --rm pruebas    # todas en rojo
docker compose --env-file ../../../../pruebas-bloques.env down -v
```

`sin-las-reglas.sql` les da todos los permisos a las tres vías, mete al técnico en el rol de la dueña y en el de la aplicación, apaga la regla de la provincia, saca el índice único del código, y publica la capa como la tabla tal cual.

**Resultado esperado.** Sin las reglas, las 19 pruebas en rojo; con la base como la deja EJ-N9.5, las 19 en verde. La salida, en `SALIDA.md`.

**Lo que no prueba.** QGIS mismo (lo muestran EJ-N9.4 y EJ-N9.5); la edición simultánea de dos técnicos (EJ-N9.5: prevalece la última que guarda); y el tramo incompleto en el dominio de la aplicación (EJ-N5.7). El índice único de la base es sobre el código entero del tramo, que ya lleva la ruta adelante: no hay una regla aparte «dentro de la ruta».
