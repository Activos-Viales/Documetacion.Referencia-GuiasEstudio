# EJ-N12.I · El asistente de inspección dentro de la aplicación vial

La consola conversacional de EJ-N12.26 deja de correr sola y entra al sistema del caso: la base PostGIS, la API y el panel que ID-1 levanta con un comando. Es una integración parcial: el asistente vive en el panel, con respuestas fijas y la redacción con IA apagada, y todo lo demás es el sistema de ID-1.

**Este ejemplo no copia la aplicación.** Parte de ID-1 en una revisión fija del repositorio (`95c5fdd`) y en esta carpeta queda sólo lo que se suma. La tabla de delta, más abajo, nombra cada pieza tocada.

Datos ILUSTRATIVOS: los tramos `RN9999…` son inventados.

## Qué hay en la carpeta

| Archivo | Qué es |
| --- | --- |
| `preparar-base.sh` | Extrae ID-1 de la revisión `95c5fdd` con `git archive` y la deja en `base/`. Trae también `datos.sql` de EJ-N2.12, que el `compose.yaml` de ID-1 monta por ruta relativa. `base/` no se versiona. |
| `compose.ia.yaml` | Lo que cambia en el sistema. Se aplica encima del `compose.yaml` de ID-1 y no lo reemplaza. |
| `imagenes/api/` | La imagen de la API con el ABM de tramos (EJ-N4.20), con su `.dockerignore`. |
| `imagenes/panel/` | La imagen del panel con la consola (EJ-N12.26), con su `.dockerignore`. |
| `db/31-permiso-de-baja.sh` | El permiso de baja que pide el ABM. |
| `pruebas/navegador.sh` y `pruebas/navegador.mjs` | La prueba en el navegador: la consola sobre la API y la base de verdad, a 1280, 768 y 390 px. |
| `pruebas/integracion.sh` | La API del ABM contra la base, y la baja sin su permiso (la falla provocada). |
| `capturas/` | Lo que dejó la corrida: las capturas `n12.i-*.png` y las salidas de texto. |
| `SALIDA.md` | Las órdenes y la salida completa. |

## Cómo se corre

Desde esta carpeta, con Docker y Compose. Las claves van en un archivo fuera del clon, copia de `.env.example` de ID-1: el mismo que usa ID-1 (`../../../../viales.env` desde aquí). Si ID-1 está levantada en los puertos 8080 y 8081, en ese archivo se ponen otros, por ejemplo `API_PUERTO=8180` y `PANEL_PUERTO=8181`.

```bash
# 1. ID-1 tal como quedó en la revisión 95c5fdd, en base/
bash preparar-base.sh 95c5fdd

# 2. Las dos imágenes. El contexto es la raíz del repositorio
(cd ../../.. && docker build -f Ejemplos/06-Capa-IA/EJ-N12.I-Asistente-Inspeccion/imagenes/api/Dockerfile -t guias-g6-api:local .)
(cd ../../.. && docker build -f Ejemplos/06-Capa-IA/EJ-N12.I-Asistente-Inspeccion/imagenes/panel/Dockerfile -t guias-g6-panel:local .)

# 3. El sistema: el compose de ID-1 más el de esta carpeta, en un proyecto propio (guias-g6-id1)
docker compose -f base/Integracion/ID-1-Compromiso-Desde-Cero/compose.yaml -f compose.ia.yaml \
  --env-file ../../../../viales.env up -d --wait

# 4. Las pruebas: primero el navegador, que da de alta RN99990040 desde la consola
docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp --network host -v "$PWD":/trabajo \
  mcr.microsoft.com/playwright:v1.62.1-noble bash /trabajo/pruebas/navegador.sh 8180 8181
bash pruebas/integracion.sh ../../../../viales.env 8180 8181
# y las de ID-1, que tienen que seguir pasando con el delta
(cd base/Integracion/ID-1-Compromiso-Desde-Cero && bash pruebas/probar.sh 8180 8181)

# 5. Bajar. Sin -v queda el volumen guias-g6-id1_datos; con -v se borra
docker compose -f base/Integracion/ID-1-Compromiso-Desde-Cero/compose.yaml -f compose.ia.yaml \
  --env-file ../../../../viales.env down
```

Si el archivo de claves no está en esa ruta, Compose se detiene antes de crear nada y nombra el archivo que no encuentra («couldn't find env file», en `SALIDA.md`, I). Con la copia de `.env.example` sin completar, nombra las claves que faltan: lo midió ID-1.

## La tabla de delta

Cada pieza del sistema que se agregó o se modificó, con su motivo: la IA u otro. También dice qué prueba sigue en verde después del cambio. Lo que no está en la tabla queda como en ID-1 (`95c5fdd`).

| Pieza | Capa | Agregada o modificada | Motivo | Prueba que sigue en verde |
| --- | --- | --- | --- | --- |
| La imagen del servicio `api`: la API de EJ-N4.20 en lugar de la de EJ-N3.16 (`imagenes/api/Dockerfile`) | WebAPI (con Application, Domain e Infrastructure de EJ-N4.20) | Modificada por otro motivo | El ABM del panel pide la página, la modificación y la baja, que la API de EJ-N3.16 no tenía. Con o sin asistente, el ABM las necesita. | `probar.sh` de ID-1, leído al lado de su salida en `95c5fdd`: las mismas consultas, y el alta repetida rechazada con 422. `integracion.sh`: página, alta, modificación y consulta. |
| El esquema de la base | Infrastructure (migraciones) | Sin cambios | Alguien podría creer que la API nueva cambió la base. Las migraciones de EJ-N4.20 y de EJ-N3.16 son las mismas, y la instantánea del modelo es igual. Por eso sirve el `esquema.sql` de ID-1. | `up --wait`: la base queda sana con los guiones de ID-1. |
| `db/31-permiso-de-baja.sh`: `GRANT DELETE ON "Tramos"` a la cuenta de la API | Base de datos | Agregada, por otro motivo | ID-1 le dio a la API sólo `SELECT`, `INSERT` y `UPDATE`, y la baja del ABM usa `DELETE`. El sistema no tiene ingreso: cualquiera que llegue al panel puede dar de baja un tramo (un riesgo que trata U-N12.7, en la guía 6). | `integracion.sh`, pasos 4 y 5: sin el permiso, la baja falla; con él, responde 204. |
| La imagen del servicio `panel`, primera parte: las pantallas del ABM de EJ-N4.20 en lugar de las de EJ-N3.16 (`imagenes/panel/Dockerfile`) | Presentación | Modificada por otro motivo | El mismo de la API: el ABM existiría sin asistente. | `navegador.mjs`: la lista viene de la API; el acuse sale del servidor; el mismo alta otra vez queda rechazada en el formulario, y el tramo, una sola vez en la base. |
| La imagen del servicio `panel`, segunda parte: la consola de EJ-N12.26 en el layout (mismo `Dockerfile`) | Presentación | Modificada por la IA | Sin asistente no habría consola. Usa el puerto de EJ-N12.20 y la raíz de proveedores de EJ-N12.25, que sólo se cargan en el proceso del panel. | `navegador.mjs`: «Revisar y registrar» arma el destino sin escribir en la base y abre el alta con el código y la superficie puestos; la respuesta fija lleva a la lista. A 1280, 768 y 390 px. |
| `Api__BaseUrl=http://api:8080/` y `depends_on: api` en el panel | Configuración | Agregadas, por otro motivo | El panel de ID-1 no llamaba a la API. El de ahora lee la lista de la API por la red del proyecto, y arranca después de ella. | `integracion.sh`, paso 2: la lista del panel muestra el tramo de la base. |
| `build: !reset null`, `image` y `pull_policy: never` en `api` y `panel` | Despliegue | Modificadas por otro motivo | Las imágenes se construyen antes, con etiquetas propias, para no pisar las de ID-1. | `up --wait`: los tres servicios, arriba, con `guias-g6-api:local` y `guias-g6-panel:local` (`SALIDA.md`, A). |
| `Consola__Rol` y `Consola__Redaccion` en el panel | Configuración | Agregadas, por la IA | El rol decide qué propone la consola. Es ILUSTRATIVO mientras el sistema no tenga ingreso. La redacción vacía deja la IA apagada, con su motivo a la vista. | `navegador.mjs`: la cabecera dice «Redacción con IA apagada». |
| `compose.ia.yaml`, con el proyecto `guias-g6-id1` | Despliegue | Agregada, por otro motivo | La forma de trabajo: juntar los cambios sin tocar el `compose.yaml` de ID-1. Lleva cambios de los dos motivos, cada uno en su fila. Tiene su propia red y su propio volumen, `guias-g6-id1_datos`, para que la base corra los guiones de inicio y llegue el permiso de baja. | `up --wait`: los tres servicios, arriba. |
| El dominio y los casos de uso que trae la API de EJ-N4.20, el alta incluida | Application y Domain | Sin cambios (frente a EJ-N4.20) | Alguien podría creer que la consola guarda tramos por su cuenta. La API no sabe que existe el asistente: la consola arma el alta, y la persona la confirma en el formulario del ABM. | `navegador.mjs`: con el alta armada, el tramo todavía no está en la base. Está después de «Dar de alta», y el mismo alta otra vez la rechaza el servidor. |

## Lo que la corrida mostró

En `SALIDA.md` está cada caso con su salida.

- **La respuesta fija no lee la base.** A «¿Qué tramos tiene la RN9999?» la consola contesta con dos tramos que no existen en la base, `RN99990020` y `RN99990030`. En la base hay uno solo, `RN99990040`, el que dio de alta la persona. Su enlace lleva a la lista, y la lista sí viene de la base.
- **La baja sin permiso.** Sin el `GRANT DELETE`, la API responde 500 con un mensaje genérico, y el motivo, `permission denied for table Tramos`, queda sólo en el registro de la API.
- **La imagen del panel y el guion de Blazor.** Con `dotnet publish --no-restore` la imagen se construye, pero `_framework/blazor.web.js` responde 404 y la página nunca pasa a interactiva. Ver «Decisiones».

## Decisiones de este ejemplo

1. **ID-1 se extrae de git, no de la carpeta `Integracion/`** del clon, que puede estar cambiando. La revisión va en `preparar-base.sh`. Si se cambia, la tabla de delta se vuelve a medir.
2. **Proyecto, puertos y etiquetas de imagen propios** (`guias-g6-id1`, `guias-g6-api:local` y `guias-g6-panel:local`). Así el ejemplo no pisa las imágenes ni el volumen de ID-1.
3. **En la imagen del panel, el `publish` restaura otra vez.** El primer `restore` corre con sólo los `.csproj`, sin ningún `.razor`, y en esta corrida no sumó el paquete que trae `_framework/blazor.web.js`. La imagen de la API no tiene componentes y sigue con `--no-restore`.
4. **La redacción con IA queda apagada.** La consola contesta con sus respuestas fijas. La redacción con el servidor Ollama local está probada en EJ-N12.26 («Con modelo») y no se corrió dentro de este sistema: SIN VERIFICAR. Para correrla, el panel necesita `Consola__Redaccion=modelo` y las variables `IA__…` de EJ-N12.25, y tiene que llegar al servidor por la red.
5. **Fuera del ejemplo:** el autor desde la identidad, porque el sistema todavía no tiene ingreso y el rol es ILUSTRATIVO; las herramientas con aprobación (EJ-N12.22); la batería (EJ-N12.23); y la telemetría.
