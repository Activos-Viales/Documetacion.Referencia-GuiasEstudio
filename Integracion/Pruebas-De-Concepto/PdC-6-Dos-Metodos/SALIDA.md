# PdC-6 · Dos métodos — salida

## Índice

1. [Qué se corrió](#1-qué-se-corrió)
2. [Resultado, paso por paso](#2-resultado-paso-por-paso)
3. [Qué muestra](#3-qué-muestra)
4. [Lo que esta corrida no prueba](#4-lo-que-esta-corrida-no-prueba)
5. [Salida completa](#5-salida-completa)
6. [Cómo se reproduce](#6-cómo-se-reproduce)

## 1. Qué se corrió

- **Fecha:** 2026-12-09, de 22:48 a 22:49 (hora de Argentina), en un equipo Linux con Docker Engine 29.10.1 y Docker Compose v5.8.1.
- **Imágenes:** `postgis/postgis:18-3.7` (`sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`), `mcr.microsoft.com/dotnet/sdk:10.0.403` (`sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`) y `mcr.microsoft.com/dotnet/aspnet:10.0.14` (`sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c`).
- **El código, por etiqueta y fuera del clon** (`git archive` a una carpeta de trabajo):
  - **B:** ID-1 en `id1-i2` (`09991a8`), con su `compose.yaml` tal cual. Proyecto `guias-id2-b`, API en 8382 y panel en 8383, imágenes `tramos-api:pdc6` y `tramos-panel:pdc6`.
  - **C:** `C-Con-SDD/` en `id2c-i2` (`af27cb3`), con su `compose.yaml` y `compose.c.yaml` de esta carpeta, que sólo cambia los puertos (API en 8380 y panel en 8381) y deja la base sin publicar. Proyecto `guias-id2c`.
  - **El esqueleto:** `C-Con-SDD/` y `Ejemplos/01-Clean/EJ-N1.11-Esqueleto/`, los dos en `id2c-i1` (`13ee442`).
- **Uno después del otro:** B se levantó, se probó y se bajó con `down -v` antes de levantar C.
- **Lo único que se sumó a Compose:** un archivo `-f` más por lado, fuera del repositorio, con límites de CPU y memoria y etiquetas del equipo. No cambia ningún servicio.
- **Las claves:** las de B, de prueba (ILUSTRATIVAS), en un archivo fuera del clon; no aparecen en la salida. El token de C lo emite C (`POST /desarrollo/tokens`, rol `carga`) y no se muestra: la salida dice sólo su largo.
- **`probar.sh` de ID-1** corre desde una copia que sólo cambia `/tmp/respuesta.txt` por un archivo de la carpeta de trabajo (26 líneas, todas por esa ruta), para que otra corrida a la vez no la pise.
- **Las rutas de partida de C:** C no da de alta rutas; su `quickstart.md` las carga con `psql`. Se cargaron `RN9998` y `RN9999`. Los tramos del conjunto de ejemplo de B (`sembrar.sql` de EJ-N4.20) no entran en C: su esquema es otro.
- **Al terminar:** 0 contenedores y 0 volúmenes `guias-id2`; las cuatro imágenes de la corrida, borradas.

## 2. Resultado, paso por paso

| Paso | Qué se mira | B (`id1-i2`) | C (`id2c-i2`) |
| --- | --- | --- | --- |
| 1 | El eje del esqueleto: proyectos, referencias, marco y paquetes de C en `id2c-i1` contra EJ-N1.11 | — | **Igual:** 10 proyectos y 10 referencias de un lado y del otro. `diff -rq` sólo muestra lo que C suma (`.specify/`, `.claude/`, `global.json`, `Directory.Packages.props`, la solución y `SALIDA-I1.md`) y los `README.md` y `SALIDA.md` del ejemplo |
| 2 | El cotejo del contrato, calibrado | El contrato contra sí mismo: 0 diferencias, sale con 0. Una copia con `/api/tramos/{id}` cambiada a `/api/tramo/{id}`: 1 diferencia, sale con 1. **Se vio en rojo** | |
| 3 | El contrato escrito de C (`specs/001-alta-tramo/contracts/openapi.yaml`) contra el de EJ-N3.6, sin el bacheo | — | **3 diferencias:** las tres operaciones del tramo tienen otra ruta. Con el mapa declarado, 34 diferencias adentro (nombres de campos, obligatoriedad, parámetros) |
| 4 | ¿La C leyó a B? Las sesiones copiadas | — | 4 carpetas, 46 archivos: **0 líneas** con algún término |
| 6 y 12-13 | `probar.sh` de ID-1, sin cambios | **34 bien, 0 MAL** | **4 bien, 30 MAL**, sin credencial y con ella: las mismas cuentas |
| 7 y 14 | `caja-negra.sh`, el contrato de EJ-N3.6 por HTTP | **16 bien, 6 MAL** | **3 bien, 19 MAL** |
| 8 y 15 | El documento OpenAPI que publica la API, contra el contrato | `/openapi/v1.json`: 404. B no publica documento | **3 diferencias** (las mismas tres rutas), 36 adentro |

**Las 6 MAL de B en `caja-negra.sh`:**
- cinco, de la parte 1: B no pide credencial en I2 y responde 200, 201 o 404 donde el contrato declara 401;
- una de la parte 2: B acepta `"progresivaOrigenKm":"50"` (texto) y da de alta con 201, y el contrato dice `number`.

**Las MAL de C:** todas las operaciones de `/api/…` responden 404, porque C publica el tramo en `/tramos`, `/tramos/{id}`, `/tramos/codigo/{codigo}` y `/rutas/{codigoRuta}/tramos`. En `probar.sh` también fallan las consultas a la base, que usan la cuenta `tramos_app` y las tablas `"Tramos"` y `"Rutas"` de B. C no tiene esa cuenta y sus tablas son `tramos` y `rutas`.

**Las que pasan por una razón equivocada** (no cuentan a favor de C):
- en `probar.sh`: «la API no publica la consulta de rutas (404)», «ni el alta de una zona (404)», «un Id que no existe: 404» y «ninguno de RN9998»;
- en `caja-negra.sh`: «que no existe: 404», «no es 201» y «el motivo no es "ya existe"».

Una API que responde 404 a todo las pasa.

## 3. Qué muestra

- **El eje del esqueleto quedó fijo.** C arrancó de EJ-N1.11 sin cambiar proyectos, referencias, marcos ni paquetes (paso 1).
- **El eje del contrato no quedó fijo.** La spec 001 de C escribió su propio contrato, con otras rutas y otros nombres de campo (pasos 3 y 15). El cotejo que lo muestra se vio fallar donde tenía que fallar (paso 2).
- **Con la misma vara no se pueden contar defectos de comportamiento de los dos lados.** Las pruebas de B y las del contrato chocan con la forma de C antes de llegar a su comportamiento: en C, cada MAL es un 404 o una cuenta que no existe. Una comparación que contara esas MAL como defectos de C, o las «bien» que pasan con un 404, sería la comparación mala que esta PdC busca atajar.
- **B, contra el contrato:** cumple la forma del tramo. Le faltan la credencial, que en ID-1 llega con I4 («los niveles en el servidor», `SALIDA-I4.md`), y los números estrictos.
- **«La C que leyó a B»:** en las sesiones copiadas al clon (EJ-N8.8, EJ-N8.9, EJ-N8.17 y la spec 002 de C) no aparece ningún término de B ni de la guía 1. Es una búsqueda por texto, y sólo en lo que se copió.

## 4. Lo que esta corrida no prueba

- **El comportamiento de C con su propia forma.** Para comparar defectos haría falta pasar las mismas comprobaciones por un mapa declarado de rutas y campos (`--mapa` de `cotejar-contrato.py` hace eso para el documento, no para los pedidos). Eso no se corrió.
- **Los tiempos:** no se miden acá.
- **El bacheo (HC-5):** sólo entra en la parte 1 de `caja-negra.sh`. Ninguno de los dos lo tiene en estas etiquetas.
- **Los datos de partida no son iguales:** B arranca con el conjunto de ejemplo y C sólo con dos rutas.
- **Lo que el agente leyó y no quedó en la copia de la sesión:** el paso 4 no lo ve.
- **Una lectura de B por su ruta:** al copiar las sesiones, las rutas locales, también la del repositorio de trabajo, se cambiaron por un marcador. Una lectura de ID-1 por su ruta absoluta quedaría tapada igual, así que el paso 4 no puede verla. Los registros crudos de las sesiones, que no se publican, se buscaron aparte con los mismos términos: tampoco aparece ninguno.
- **El control positivo del paso 4** (corrido el 2026-12-10, sin contenedores, en una copia de `C-Con-SDD/sesiones/` fuera del repositorio, borrada al terminar): con una sesión plantada que lee un archivo de B por su ruta relativa, `leyo-a-b.sh` la encuentra y sale con 1; sin ese archivo, 0. La misma lectura por ruta absoluta, como queda después de la regla de la copia, da 0: ese límite sigue. La salida, recortada a las líneas de cada caso:

```text
$ diff -r <C-Con-SDD>/sesiones sesiones && echo iguales
iguales
### a. sin nada plantado
sesiones/002-alta-bacheo: 26 archivos, 0 líneas con algún término
en total: 0
[rc=0]
### b. plantado: una lectura de B por su ruta relativa
$ cat sesiones/002-alta-bacheo/SK-99-plantado.txt
[herramienta Read] ../../Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Application/ModificacionDeBacheo/ModificarBacheo.cs
  [resultado] (plantado: control positivo)
sesiones/002-alta-bacheo: 27 archivos, 1 líneas con algún término
sesiones/002-alta-bacheo/SK-99-plantado.txt:1:[herramienta Read] ../../Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Application/ModificacionDeBacheo/ModificarBacheo.cs
en total: 1
[rc=1]
### c. plantado: la misma lectura por ruta absoluta, tapada por la regla de la copia
[herramienta Read] <archivo temporal del agente>
sesiones/002-alta-bacheo: 27 archivos, 0 líneas con algún término
en total: 0
[rc=0]
### d. sin el archivo plantado
sesiones/002-alta-bacheo: 26 archivos, 0 líneas con algún término
en total: 0
[rc=0]
```
- **El arranque de la API de C:** en esta corrida contestó a los 2 s. En una corrida anterior del mismo guion no contestó en 60 s, y la espera pasó a 300 s. La causa no se midió.

## 5. Salida completa

Las rutas del equipo se reemplazaron por `<clon>` y `<trabajo>`. Los cuerpos de respuesta van recortados a 400 caracteres, como los imprime `caja-negra.sh`. La última línea, con la hora de cierre, no la imprime el guion: la agregó quien corrió.

```text
### motor
Docker Engine 29.10.1
Docker Compose version v5.8.1
postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269
mcr.microsoft.com/dotnet/sdk@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e
mcr.microsoft.com/dotnet/aspnet@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c

######## 0. las dos copias, con git archive, en <trabajo> · 22:48:22
id1-i2: 09991a8
id2c-i1: 13ee442
id2c-i2: af27cb3
$ diff probar.sh probar-b.sh | grep -c '^>'   (líneas cambiadas, todas por /tmp/respuesta.txt)
26

######## 1. el esqueleto: C en id2c-i1 contra EJ-N1.11 (sin contenedores) · 22:48:22
$ diff <(hechos EJ-N1.11-Esqueleto) <(hechos C-Con-SDD)
esqueleto: 10 proyectos, 10 referencias
C:         10 proyectos, 10 referencias

$ diff -rq (información: no cuenta)
Sólo en <C>: .claude
Sólo en <C>: Directory.Packages.props
Sólo en <C>: .gitignore
Sólo en <C>: global.json
Sólo en <C>: ID-2C-Con-SDD.slnx
Sólo en <esqueleto>: README.md
Sólo en <C>: SALIDA-I1.md
Sólo en <esqueleto>: SALIDA.md
Sólo en <C>: .specify

el eje del esqueleto es el mismo
salió con 0

######## 2. el cotejo del contrato, en verde y en rojo (sin contenedores) · 22:48:22
$ python3 cotejar-contrato.py contrato contrato --excluir bacheo
contrato: <clon>/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/contrato/tramos-v1.openapi.json
documento: <clon>/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/contrato/tramos-v1.openapi.json
fuera del cotejo (--excluir bacheo): GET /api/bacheos/{}, POST /api/tramos/{}/bacheos
igual      GET /api/tramos
igual      GET /api/tramos/{}
igual      POST /api/tramos
diferencias: 0
salió con 0 (se espera 0)

$ jq '.paths |= with_entries(.key |= sub("^/api/tramos/[{]id[}]$"; "/api/tramo/{id}"))' contrato > copia
1a2
> /api/tramo/{id}
3d3
< /api/tramos/{id}

$ python3 cotejar-contrato.py contrato copia --excluir bacheo
contrato: <clon>/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/contrato/tramos-v1.openapi.json
documento: <tmp>/tmp.WmH29OyBGu/copia.json
fuera del cotejo (--excluir bacheo): GET /api/bacheos/{}, POST /api/tramos/{}/bacheos
igual      GET /api/tramos
DIFERENCIA GET /api/tramos/{}: el documento no tiene la operación
igual      POST /api/tramos
fuera del contrato (no cuentan): GET /api/tramo/{}
diferencias: 1
salió con 1 (se espera 1)

resultados no esperados: 0
salió con 0

######## 3. el contrato escrito de C (specs/001-alta-tramo/contracts/openapi.yaml) contra el de EJ-N3.6 · 22:48:22
contrato: <clon>/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/contrato/tramos-v1.openapi.json
documento: <trabajo>/c/specs/001-alta-tramo/contracts/openapi.yaml
fuera del cotejo (--excluir bacheo): GET /api/bacheos/{}, POST /api/tramos/{}/bacheos
DIFERENCIA GET /api/tramos: el documento no tiene la operación
  por el mapa declarado, GET /api/tramos se mira contra GET /rutas/{}/tramos (lo de adentro no se cuenta aparte):
  adentro: GET /api/tramos: el contrato dice «parámetro query ruta: string (obligatorio)» y el documento no
  adentro: GET /api/tramos: el contrato dice «responde 200[] campo codigo: null|string» y el documento no
  adentro: GET /api/tramos: el contrato dice «responde 200[] campo id: string» y el documento no
  adentro: GET /api/tramos: el contrato dice «responde 200[] campo progresivaDestinoKm: number» y el documento no
  adentro: GET /api/tramos: el contrato dice «responde 200[] campo progresivaOrigenKm: number» y el documento no
  adentro: GET /api/tramos: el contrato dice «responde 200[] campo superficie: string» y el documento no
  adentro: GET /api/tramos: el contrato dice «responde 400» y el documento no
  adentro: GET /api/tramos: el documento dice «parámetro path codigoRuta: string (obligatorio)» y el contrato no
  adentro: GET /api/tramos: el documento dice «responde 200[] campo codigo: string (obligatorio)» y el contrato no
  adentro: GET /api/tramos: el documento dice «responde 200[] campo id: string (obligatorio)» y el contrato no
  adentro: GET /api/tramos: el documento dice «responde 200[] campo progresivaFinal: number (obligatorio)» y el contrato no
  adentro: GET /api/tramos: el documento dice «responde 200[] campo progresivaInicial: number (obligatorio)» y el contrato no
  adentro: GET /api/tramos: el documento dice «responde 200[] campo superficie: string enum=NoPavimentada,Pavimentada (obligatorio)» y el contrato no
DIFERENCIA GET /api/tramos/{}: el documento no tiene la operación
  por el mapa declarado, GET /api/tramos/{} se mira contra GET /tramos/{} (lo de adentro no se cuenta aparte):
  adentro: GET /api/tramos/{}: el contrato dice «responde 200 campo codigo: null|string» y el documento no
  adentro: GET /api/tramos/{}: el contrato dice «responde 200 campo id: string» y el documento no
  adentro: GET /api/tramos/{}: el contrato dice «responde 200 campo progresivaDestinoKm: number» y el documento no
  adentro: GET /api/tramos/{}: el contrato dice «responde 200 campo progresivaOrigenKm: number» y el documento no
  adentro: GET /api/tramos/{}: el contrato dice «responde 200 campo superficie: string» y el documento no
  adentro: GET /api/tramos/{}: el documento dice «responde 200 campo codigo: string (obligatorio)» y el contrato no
  adentro: GET /api/tramos/{}: el documento dice «responde 200 campo id: string (obligatorio)» y el contrato no
  adentro: GET /api/tramos/{}: el documento dice «responde 200 campo progresivaFinal: number (obligatorio)» y el contrato no
  adentro: GET /api/tramos/{}: el documento dice «responde 200 campo progresivaInicial: number (obligatorio)» y el contrato no
  adentro: GET /api/tramos/{}: el documento dice «responde 200 campo superficie: string enum=NoPavimentada,Pavimentada (obligatorio)» y el contrato no
DIFERENCIA POST /api/tramos: el documento no tiene la operación
  por el mapa declarado, POST /api/tramos se mira contra POST /tramos (lo de adentro no se cuenta aparte):
  adentro: POST /api/tramos: el contrato dice «pide campo progresivaDestinoKm: number (obligatorio)» y el documento no
  adentro: POST /api/tramos: el contrato dice «pide campo progresivaOrigenKm: number (obligatorio)» y el documento no
  adentro: POST /api/tramos: el contrato dice «pide campo superficie: string enum=NoPavimentada,Pavimentada (obligatorio)» y el documento no
  adentro: POST /api/tramos: el documento dice «pide campo progresivaFinal: null|number» y el contrato no
  adentro: POST /api/tramos: el documento dice «pide campo progresivaInicial: null|number» y el contrato no
  adentro: POST /api/tramos: el documento dice «pide campo superficie: null|string enum=NoPavimentada,Pavimentada» y el contrato no
  adentro: POST /api/tramos: el documento dice «responde 201 campo codigo: string (obligatorio)» y el contrato no
  adentro: POST /api/tramos: el documento dice «responde 201 campo id: string (obligatorio)» y el contrato no
  adentro: POST /api/tramos: el documento dice «responde 201 campo progresivaFinal: number (obligatorio)» y el contrato no
  adentro: POST /api/tramos: el documento dice «responde 201 campo progresivaInicial: number (obligatorio)» y el contrato no
  adentro: POST /api/tramos: el documento dice «responde 201 campo superficie: string enum=NoPavimentada,Pavimentada (obligatorio)» y el contrato no
fuera del contrato (no cuentan): GET /tramos/codigo/{}, POST /desarrollo/tokens
diferencias: 3 (y 34 adentro, por el mapa declarado)
salió con 1

######## 4. ¿la C leyó a B? Las sesiones con el agente que están en el clon (sin contenedores) · 22:48:22
términos: ID-1|id1-i[0-9]|Compromiso-Desde-Cero|B-Tradicional|EJ-N4\.20|ABM-Tramos|01-Clean|pruebas/probar\.sh
EJ-N8.17-E2E-Desde-La-Spec/sesiones: 5 archivos, 0 líneas con algún término
EJ-N8.8-Plan-Y-Tareas-E1/sesiones: 7 archivos, 0 líneas con algún término
EJ-N8.9-Converge-Y-Matriz-E1/sesiones: 8 archivos, 0 líneas con algún término
sesiones/002-alta-bacheo: 26 archivos, 0 líneas con algún término
en total: 0
salió con 0

######## 5. B: levantar ID-1 en id1-i2 · 22:48:22

#35 [api] resolving provenance for metadata file
#35 DONE 0.0s
 Image tramos-api:pdc6 Built 
 Image tramos-panel:pdc6 Built 
 Container guias-id2-b-panel-1 Starting 
 Container guias-id2-b-panel-1 Started 
 Container guias-id2-b-panel-1 Waiting 
 Container guias-id2-b-db-1 Waiting 
 Container guias-id2-b-api-1 Waiting 
 Container guias-id2-b-api-1 Healthy 
 Container guias-id2-b-panel-1 Healthy 
 Container guias-id2-b-db-1 Healthy 
guias-id2-b-api-1 tramos-api:pdc6 Up Less than a second
guias-id2-b-db-1 postgis/postgis:18-3.7 Up 7 seconds (healthy)
guias-id2-b-panel-1 tramos-panel:pdc6 Up Less than a second

######## 6. B: probar.sh de ID-1 · 22:48:35
$ curl http://127.0.0.1:8382/capas   (hasta que conteste, como máximo 30 s)
la API contestó al intento 1

=== 1. HC-1 · zonas y rutas

$ psql -U tramos_app -d tramos -A -t -c 'select "Codigo" from "Rutas" where "ZonaId" = 1 order by 1'
RN9998
RN9999
  bien: las rutas de la zona 1 son RN9998 y RN9999, sin RH0001 (en la base)

$ curl http://127.0.0.1:8382/api/rutas
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-b6cad9e88dbcca7675374227c8d5cbd5-32c1a2a64a44ddf8-00"}
HTTP 404
  bien: la API no publica la consulta de rutas en este incremento (404)

$ curl -X POST http://127.0.0.1:8382/api/zonas -H Content-Type: application/json -d {"id":3,"nombre":"Zona Oeste"}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-88e7f0ec670da357fbbbaca78215f09e-2dc567114d23bd91-00"}
HTTP 404
  bien: la API no publica el alta de una zona (404)

$ psql -U tramos_app -d tramos -A -t -c 'select count(*) from "Zonas"'
2
  bien: siguen siendo 2 zonas

=== 2. HC-2 · el alta de un tramo con su superficie

$ psql -U tramos_app -d tramos -A -t -c 'select count(*) from "Tramos"'
23

$ curl -i -X POST http://127.0.0.1:8382/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
HTTP/1.1 201 Created
Content-Length: 0
Date: Thu, 10 Dec 2026 01:48:37 GMT
Server: Kestrel
Location: http://127.0.0.1:8382/api/tramos/0bccb657-f623-4c6b-9673-d8165c25951f


HTTP 201
  bien: el alta de RN99990040 responde 201
  bien: y trae la ubicación del tramo nuevo

$ curl http://127.0.0.1:8382/api/tramos/0bccb657-f623-4c6b-9673-d8165c25951f
{"id":"0bccb657-f623-4c6b-9673-d8165c25951f","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}
HTTP 200
  bien: el tramo nuevo se puede consultar

$ curl -X POST http://127.0.0.1:8382/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"Ya existe un tramo con el código RN99990040.","traceId":"00-8bbf92bd9541527a5ab627a2aee55ee4-c11c0ff180d2fc0e-00","dato":"codigo"}
HTTP 422
  bien: el mismo código otra vez: 422
  bien: y dice que el código ya existe

$ curl -X POST http://127.0.0.1:8382/api/tramos -H Content-Type: application/json -d {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":1}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).","traceId":"00-2c228ff7d524cda03334ef38a74a99e7-7768216da08e0d15-00","dato":"codigo"}
HTTP 422
  bien: un código fuera de formato: 422
  bien: y dice cuál es el formato esperado

$ curl -X POST http://127.0.0.1:8382/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990050","superficie":"Pavimentada","progresivaOrigenKm":31.5,"progresivaDestinoKm":31.5}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La progresiva de destino tiene que ser mayor que la de origen.","traceId":"00-497195f987db818dc88b66fdf51edf9c-afc355e3941fb8ec-00","dato":"progresivaDestinoKm"}
HTTP 422
  bien: destino igual al origen: 422

$ curl -X POST http://127.0.0.1:8382/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990050","progresivaOrigenKm":31.5,"progresivaDestinoKm":40}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field is required.","The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-f044dd81b6e9e7c55f0464a587d68d05-38bc6b347857382d-00"}
HTTP 400
  bien: sin superficie: 400

$ curl -X POST http://127.0.0.1:8382/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990050","superficie":"Ripio","progresivaOrigenKm":31.5,"progresivaDestinoKm":40}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-75a47eb56a8d38b63e28be5506f745fe-6239220c8dbdd4f2-00"}
HTTP 400
  bien: una superficie que no está en el catálogo: 400

$ curl -X POST http://127.0.0.1:8382/api/tramos -H Content-Type: application/json -d {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":1}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La ruta RN1234 no existe.","traceId":"00-dacccb5afc9a3387daa4b47f20930eb7-20d153c798c35d1e-00","dato":"codigo"}
HTTP 422
  bien: una ruta que no existe: 422, como el código repetido

$ psql -U tramos_app -d tramos -A -t -c 'select count(*) from "Tramos"'
24
  bien: los rechazos no guardaron nada: un tramo más que al principio (23 + 1)

=== 3. HC-3 · un tramo y los tramos de una ruta

$ curl http://127.0.0.1:8382/api/tramos/8f1c2a3e-0000-4000-8000-000000000020
{"id":"8f1c2a3e-0000-4000-8000-000000000020","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500}
HTTP 200
  bien: RN99990020: 200
  bien: con id, código, superficie como palabra y sus dos progresivas, y nada más

$ curl http://127.0.0.1:8382/api/tramos/00000000-0000-4000-8000-000000000001
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-72fa6d580581e1fccf8c9379deb81c76-e4b778634dc2a833-00"}
HTTP 404
  bien: un Id que no existe: 404

$ curl http://127.0.0.1:8382/api/tramos?ruta=RN9999
[{"id":"8f1c2a3e-0000-4000-8000-000000000020","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"8f1c2a3e-0000-4000-8000-000000000030","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000},{"id":"0bccb657-f623-4c6b-9673-d8165c25951f","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}]
HTTP 200
  bien: los tramos de RN9999 traen RN99990020
  bien: y RN99990030
  bien: y ninguno de RN9998

=== 4. HC-4 · modificar un tramo

$ curl -X PUT http://127.0.0.1:8382/api/tramos/8f1c2a3e-0000-4000-8000-000000000030 -H Content-Type: application/json -d {"superficie":"Pavimentada","progresivaOrigenKm":12.5,"progresivaDestinoKm":20}

HTTP 204
  bien: RN99990030 a pavimentada: 204

$ curl http://127.0.0.1:8382/api/tramos/8f1c2a3e-0000-4000-8000-000000000030
{"id":"8f1c2a3e-0000-4000-8000-000000000030","codigo":"RN99990030","superficie":"Pavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}
HTTP 200
  bien: la consulta muestra la superficie nueva

$ curl -X PUT http://127.0.0.1:8382/api/tramos/8f1c2a3e-0000-4000-8000-000000000030 -H Content-Type: application/json -d {"superficie":"NoPavimentada","progresivaOrigenKm":12.5,"progresivaDestinoKm":10}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla de la modificación.","status":422,"detail":"La progresiva de destino tiene que ser mayor que la de origen.","traceId":"00-b98c1faf7fa83341a180c59ec1316d92-fa8464a53e96e12b-00","dato":"progresivaDestinoKm"}
HTTP 422
  bien: un destino menor que el origen: 422

$ curl http://127.0.0.1:8382/api/tramos/8f1c2a3e-0000-4000-8000-000000000030
{"id":"8f1c2a3e-0000-4000-8000-000000000030","codigo":"RN99990030","superficie":"Pavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}
HTTP 200
  bien: y el tramo quedó como estaba

=== 5. La cuenta de la API en la base

$ psql -U tramos_app -d tramos -A -t -c 'select has_table_privilege('tramos_app', '"Tramos"', 'INSERT'), has_table_privilege('tramos_app', '"Tramos"', 'UPDATE'), has_table_privilege('tramos_app', '"Tramos"', 'DELETE')'
t|t|f
  bien: tramos_app da de alta y modifica tramos, y no borra

=== 6. La pantalla, que lee de la API

$ curl -s http://127.0.0.1:8383/tramos
HTTP 200
24 tramos · página 1 de 3
  bien: la lista del panel cuenta el tramo nuevo: 24 tramos, en 3 páginas

$ curl -s 'http://127.0.0.1:8383/tramos?page=3&size=10&orden=codigo'
HTTP 200
24 tramos · página 3 de 3
RN99990020
RN99990030
RN99990040
  bien: la página 3 muestra RN99990040

$ curl -s http://127.0.0.1:8383/tramos/8f1c2a3e-0000-4000-8000-000000000030
HTTP 200
Superficie</div><div class="field__value">Pavimentada
  bien: el detalle de RN99990030 muestra la superficie que se cambió por la API

$ curl -s http://127.0.0.1:8383/zonas
HTTP 200
2 zonas · <span class="badge">datos de ejemplo
  bien: las zonas del panel son datos de ejemplo del propio panel, no de la API

=== 7. Sin la API, el panel no lee

$ docker compose stop api
 Container guias-id2-b-api-1 Stopping 
 Container guias-id2-b-api-1 Stopped 

$ curl -s http://127.0.0.1:8383/tramos/8f1c2a3e-0000-4000-8000-000000000030
HTTP 200
No se pudo leer el tramo: el servidor no respondió.
  bien: con la API detenida, el detalle dice que no pudo leer el tramo

$ curl -s http://127.0.0.1:8383/tramos
HTTP 200
No se pudo leer la lista de tramos: el servidor no respondió. 
  bien: y la lista, tampoco

$ docker compose start api
 Container guias-id2-b-db-1 Waiting 
 Container guias-id2-b-db-1 Healthy 
 Container guias-id2-b-api-1 Starting 
 Container guias-id2-b-api-1 Started 
la API volvió a contestar al intento 2

$ curl -s http://127.0.0.1:8383/tramos/8f1c2a3e-0000-4000-8000-000000000030
HTTP 200
Superficie</div><div class="field__value">Pavimentada
  bien: con la API de vuelta, el panel lee otra vez

comprobaciones: 34 bien, 0 mal
salió con 0

######## 7. B: caja-negra.sh, el contrato de EJ-N3.6 (B no emite credencial: va un token cualquiera, que no mira) · 22:48:44
contrato: tramos-v1.openapi.json · operaciones: 5
$ curl http://127.0.0.1:8382/api/tramos?ruta=RN9999   (hasta que conteste, como máximo 30 s)
la API contestó al intento 1

=== 1. Sin token: cada operación del contrato responde 401

$ curl http://127.0.0.1:8382/api/tramos?ruta=RN9999 
HTTP 200
[{"id":"8f1c2a3e-0000-4000-8000-000000000020","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"8f1c2a3e-0000-4000-8000-000000000030","codigo":"RN99990030","superficie":"Pavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000},{"id":"0bccb657-f623-4c6b-9673-d8165c25951f","codigo":"RN99990040","superficie":"Pavimentada","p
  MAL: GET /api/tramos sin token: 401

$ curl -X POST http://127.0.0.1:8382/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990061","superficie":"Pavimentada","progresivaOrigenKm":60,"progresivaDestinoKm":61} 
HTTP 201

  MAL: POST /api/tramos sin token: 401

$ curl http://127.0.0.1:8382/api/tramos/00000000-0000-4000-8000-000000000001 
HTTP 404
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-4fa4c7ebbe0bdf68f03f439f54bbd98a-a6c321ec88d8d16d-00"}
  MAL: GET /api/tramos/{id} sin token: 401

$ curl -X POST http://127.0.0.1:8382/api/tramos/00000000-0000-4000-8000-000000000001/bacheos -H Content-Type: application/json -d {"fecha":"2026-03-01","areaM2":12.5} 
HTTP 404
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-d070e393068dfa727f254c9b150e7ddc-da951518f351ab5a-00"}
  MAL: POST /api/tramos/{tramoId}/bacheos sin token: 401

$ curl http://127.0.0.1:8382/api/bacheos/00000000-0000-4000-8000-000000000001 
HTTP 404
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-66c8685f5380de97abf434ad5dc3db95-cfd25263c72b7791-00"}
  MAL: GET /api/bacheos/{id} sin token: 401

=== 2. Con token: el tramo (HC-2 y HC-3), como dice el contrato

$ curl -X POST http://127.0.0.1:8382/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990070","superficie":"Pavimentada","progresivaOrigenKm":40,"progresivaDestinoKm":45} -D <tmp>/tmp.ly5L0UWmCT/cabeceras (con token)
HTTP 201

  bien: POST /api/tramos válido: 201
  bien: y trae Location (el contrato: «Location apunta a la consulta del tramo»)

$ curl http://127.0.0.1:8382/api/tramos/0cf46519-42f8-4d4c-891f-1d1f24d8ae73 (con token)
HTTP 200
{"id":"0cf46519-42f8-4d4c-891f-1d1f24d8ae73","codigo":"RN99990070","superficie":"Pavimentada","progresivaOrigenKm":40.000,"progresivaDestinoKm":45.000}
  bien: GET /api/tramos/{id} del tramo nuevo: 200
  bien: con los campos de TramoResponse y sus tipos
  bien: y el código que se dio de alta

$ curl http://127.0.0.1:8382/api/tramos/00000000-0000-4000-8000-000000000001 (con token)
HTTP 404
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-fa3eb39b27c9d3beb92fc3da7b279121-76228bbf09984a28-00"}
  bien: GET /api/tramos/{id} que no existe: 404

$ curl http://127.0.0.1:8382/api/tramos?ruta=RN9999 (con token)
HTTP 200
[{"id":"8f1c2a3e-0000-4000-8000-000000000020","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"8f1c2a3e-0000-4000-8000-000000000030","codigo":"RN99990030","superficie":"Pavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000},{"id":"0bccb657-f623-4c6b-9673-d8165c25951f","codigo":"RN99990040","superficie":"Pavimentada","p
  bien: GET /api/tramos?ruta=RN9999: 200
  bien: una lista con los campos de TramoResponse
  bien: que trae RN99990070

$ curl http://127.0.0.1:8382/api/tramos (con token)
HTTP 400
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ruta":["The ruta field is required."]},"traceId":"00-3477a39d0f7dccb6bbd3f118a08a5a81-c04cf5fa4bd03e70-00"}
  bien: GET /api/tramos sin «ruta», que es obligatorio: un código declarado
  bien: y es 400

$ curl -X POST http://127.0.0.1:8382/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990081","progresivaOrigenKm":50,"progresivaDestinoKm":55} (con token)
HTTP 400
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field is required.","The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-a44357b557eb64ab5b957e2c7eebf0eb-f0500b2bd00c72bb-00"}
  bien: sin «superficie», que es obligatoria: 400

$ curl -X POST http://127.0.0.1:8382/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990082","superficie":"Ripio","progresivaOrigenKm":50,"progresivaDestinoKm":55} (con token)
HTTP 400
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-35b766a43d7188546ae7add37098f48c-dfca21a16904abb4-00"}
  bien: una superficie fuera del enum: 400

$ curl -X POST http://127.0.0.1:8382/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990083","superficie":"Pavimentada","progresivaOrigenKm":"50","progresivaDestinoKm":55} (con token)
HTTP 201

  MAL: una progresiva como texto, cuando el contrato dice number: 400

$ curl -X POST http://127.0.0.1:8382/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990084","superficie":"Pavimentada","progresivaOrigenKm":55,"progresivaDestinoKm":50} (con token)
HTTP 422
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La progresiva de destino tiene que ser mayor que la de origen.","traceId":"00-a6d8a6683a3ed94383f93e5f04d29be4-c861ed5587f1d91b-00","dato":"progresivaDestinoKm"}
  bien: un destino menor que el origen: un código declarado (400 o 422)
  bien: y no es 201
  bien: y no es por el código: el motivo no es «ya existe»

=== la cuenta: 16 bien, 6 MAL
salió con 1

######## 8. B: el documento OpenAPI que publica · 22:48:44
$ curl -s -o b-servido.json -w '%{http_code}' http://127.0.0.1:8382/openapi/v1.json
HTTP 404

######## 9. B: bajar · 22:48:44
 Network guias-id2-b_default Removing 
 Volume guias-id2-b_datos Removed 
 Network guias-id2-b_default Removed 

######## 10. C: levantar C-Con-SDD en id2c-i2 · 22:48:47

#21 [api] resolving provenance for metadata file
#21 DONE 0.0s
 Image guias-id2c-panel Built 
 Image guias-id2c-api Built 
 Container guias-id2c-panel-1 Starting 
 Container guias-id2c-panel-1 Started 
 Container guias-id2c-panel-1 Waiting 
 Container guias-id2c-db-1 Waiting 
 Container guias-id2c-api-1 Waiting 
 Container guias-id2c-api-1 Healthy 
 Container guias-id2c-db-1 Healthy 
 Container guias-id2c-panel-1 Healthy 
guias-id2c-api-1 guias-id2c-api Up Less than a second
guias-id2c-db-1 postgis/postgis:18-3.7 Up 6 seconds (healthy)
guias-id2c-panel-1 guias-id2c-panel Up Less than a second
$ curl http://127.0.0.1:8380/openapi/v1.json   (hasta que conteste, como máximo 300 s: la API migra al arrancar)
contestó: si, a los 2 s
$ docker compose logs -t api | grep -iE 'migra|retry|reintent|fail|error|exception|listening' | head -n 20
2026-12-10T01:48:57.936210214Z Error: libgssapi_krb5.so.2: cannot open shared object file: No such file or directory
2026-12-10T01:48:58.028432737Z fail: Microsoft.EntityFrameworkCore.Database.Command[20102]
2026-12-10T01:48:58.028464842Z       Failed executing DbCommand (14ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
2026-12-10T01:48:58.028467711Z       SELECT "MigrationId", "ProductVersion"
2026-12-10T01:48:58.028469632Z       FROM "__EFMigrationsHistory"
2026-12-10T01:48:58.028471315Z       ORDER BY "MigrationId";
2026-12-10T01:48:58.164912815Z info: Microsoft.EntityFrameworkCore.Migrations[20402]
2026-12-10T01:48:58.164941207Z       Applying migration '20261209193259_Inicial'.
2026-12-10T01:48:58.307534699Z       Now listening on: http://[::]:8080

######## 11. C: las rutas de partida (C no da de alta rutas: su quickstart las carga con psql) · 22:48:59
$ psql -U tramos -d tramos -c "INSERT INTO rutas (codigo) VALUES ('RN9998'), ('RN9999');"
INSERT 0 2
$ curl -X POST http://127.0.0.1:8380/desarrollo/tokens -d '{"usuario":"pdc6.carga","rol":"carga"}'
token: recibido, 245 caracteres (no se muestra)

######## 12. C: probar.sh de ID-1, sin credencial, tal cual · 22:48:59
$ curl http://127.0.0.1:8380/capas   (hasta que conteste, como máximo 30 s)
la API contestó al intento 1

=== 1. HC-1 · zonas y rutas

$ psql -U tramos_app -d tramos -A -t -c 'select "Codigo" from "Rutas" where "ZonaId" = 1 order by 1'
psql: error: connection to server at "127.0.0.1", port 5432 failed: FATAL:  role "tramos_app" does not exist
  MAL: las rutas de la zona 1 son RN9998 y RN9999, sin RH0001 (en la base)

$ curl http://127.0.0.1:8380/api/rutas
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-cc173b00551362ca83d5261d23214ddb-43e1aaa54f55c389-00"}
HTTP 404
  bien: la API no publica la consulta de rutas en este incremento (404)

$ curl -X POST http://127.0.0.1:8380/api/zonas -H Content-Type: application/json -d {"id":3,"nombre":"Zona Oeste"}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-c9496397f304661fe1e60b70b5141d52-deb8da47d2b508e6-00"}
HTTP 404
  bien: la API no publica el alta de una zona (404)

$ psql -U tramos_app -d tramos -A -t -c 'select count(*) from "Zonas"'
psql: error: connection to server at "127.0.0.1", port 5432 failed: FATAL:  role "tramos_app" does not exist
  MAL: siguen siendo 2 zonas

=== 2. HC-2 · el alta de un tramo con su superficie

$ psql -U tramos_app -d tramos -A -t -c 'select count(*) from "Tramos"'
psql: error: connection to server at "127.0.0.1", port 5432 failed: FATAL:  role "tramos_app" does not exist

$ curl -i -X POST http://127.0.0.1:8380/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
HTTP/1.1 404 Not Found
Content-Type: application/problem+json
Date: Thu, 10 Dec 2026 01:48:59 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-fd7ea99a2739003def428e51cd28c239-26b3dcfb6ec8b92a-00"}
HTTP 404
  MAL: el alta de RN99990040 responde 201
  MAL: y trae la ubicación del tramo nuevo

$ curl 
curl: option : blank argument where content is expected
curl: try 'curl --help' or 'curl --manual' for more information
  MAL: el tramo nuevo se puede consultar

$ curl -X POST http://127.0.0.1:8380/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-0b517c0791891f21aabfa39baf9b9ca1-db85b4455aec4534-00"}
HTTP 404
  MAL: el mismo código otra vez: 422
  MAL: y dice que el código ya existe

$ curl -X POST http://127.0.0.1:8380/api/tramos -H Content-Type: application/json -d {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":1}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-aa36309dfe171d58f6bb34064a63d53a-9506e79481812b42-00"}
HTTP 404
  MAL: un código fuera de formato: 422
  MAL: y dice cuál es el formato esperado

$ curl -X POST http://127.0.0.1:8380/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990050","superficie":"Pavimentada","progresivaOrigenKm":31.5,"progresivaDestinoKm":31.5}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-e6539c1f14cda52a26b55bc8218ad283-90d893ad98f017e3-00"}
HTTP 404
  MAL: destino igual al origen: 422

$ curl -X POST http://127.0.0.1:8380/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990050","progresivaOrigenKm":31.5,"progresivaDestinoKm":40}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-eecc351a9a693bd5e50b82c6d49812a8-1fc36054e7bd8737-00"}
HTTP 404
  MAL: sin superficie: 400

$ curl -X POST http://127.0.0.1:8380/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990050","superficie":"Ripio","progresivaOrigenKm":31.5,"progresivaDestinoKm":40}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-0d20f3f878aca291fa1b62aa715d8df4-c2e25dc238f8ed3a-00"}
HTTP 404
  MAL: una superficie que no está en el catálogo: 400

$ curl -X POST http://127.0.0.1:8380/api/tramos -H Content-Type: application/json -d {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":1}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-8e75e85dfc06c41082df25e6658dde97-baa71eb0ef976a3e-00"}
HTTP 404
  MAL: una ruta que no existe: 422, como el código repetido

$ psql -U tramos_app -d tramos -A -t -c 'select count(*) from "Tramos"'
psql: error: connection to server at "127.0.0.1", port 5432 failed: FATAL:  role "tramos_app" does not exist
  MAL: los rechazos no guardaron nada: un tramo más que al principio ( + 1)

=== 3. HC-3 · un tramo y los tramos de una ruta

$ curl http://127.0.0.1:8380/api/tramos/8f1c2a3e-0000-4000-8000-000000000020
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-f1f44e4ab3f9affaadc8a11ba9c2ef19-f882699a4014aa21-00"}
HTTP 404
  MAL: RN99990020: 200
  MAL: con id, código, superficie como palabra y sus dos progresivas, y nada más

$ curl http://127.0.0.1:8380/api/tramos/00000000-0000-4000-8000-000000000001
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-0348f5cea7f7a4ddd0e62027e0c162c5-f8e0d26bdec9178b-00"}
HTTP 404
  bien: un Id que no existe: 404

$ curl http://127.0.0.1:8380/api/tramos?ruta=RN9999
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-7d61a7b5b14b90faedfa009b3bf50a8a-743d35926c519220-00"}
HTTP 404
  MAL: los tramos de RN9999 traen RN99990020
  MAL: y RN99990030
  bien: y ninguno de RN9998

=== 4. HC-4 · modificar un tramo

$ curl -X PUT http://127.0.0.1:8380/api/tramos/8f1c2a3e-0000-4000-8000-000000000030 -H Content-Type: application/json -d {"superficie":"Pavimentada","progresivaOrigenKm":12.5,"progresivaDestinoKm":20}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-b7937bbc2d9656849c8e24eaf5cd6a2f-039279dc1b21b718-00"}
HTTP 404
  MAL: RN99990030 a pavimentada: 204

$ curl http://127.0.0.1:8380/api/tramos/8f1c2a3e-0000-4000-8000-000000000030
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-740290a58b96c128b597c1d0dbaa2973-e16b717aa5c4807f-00"}
HTTP 404
  MAL: la consulta muestra la superficie nueva

$ curl -X PUT http://127.0.0.1:8380/api/tramos/8f1c2a3e-0000-4000-8000-000000000030 -H Content-Type: application/json -d {"superficie":"NoPavimentada","progresivaOrigenKm":12.5,"progresivaDestinoKm":10}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-c683d39a11641abe0df7509209b79050-2173acc0eaf1915f-00"}
HTTP 404
  MAL: un destino menor que el origen: 422

$ curl http://127.0.0.1:8380/api/tramos/8f1c2a3e-0000-4000-8000-000000000030
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-5577774b60b33ac112afb920f3f23e25-e13db7fd6fb3ed44-00"}
HTTP 404
  MAL: y el tramo quedó como estaba

=== 5. La cuenta de la API en la base

$ psql -U tramos_app -d tramos -A -t -c 'select has_table_privilege('tramos_app', '"Tramos"', 'INSERT'), has_table_privilege('tramos_app', '"Tramos"', 'UPDATE'), has_table_privilege('tramos_app', '"Tramos"', 'DELETE')'
psql: error: connection to server at "127.0.0.1", port 5432 failed: FATAL:  role "tramos_app" does not exist
  MAL: tramos_app da de alta y modifica tramos, y no borra

=== 6. La pantalla, que lee de la API

$ curl -s http://127.0.0.1:8381/tramos
HTTP 404
  MAL: la lista del panel cuenta el tramo nuevo: 24 tramos, en 3 páginas

$ curl -s 'http://127.0.0.1:8381/tramos?page=3&size=10&orden=codigo'
HTTP 404
  MAL: la página 3 muestra RN99990040

$ curl -s http://127.0.0.1:8381/tramos/8f1c2a3e-0000-4000-8000-000000000030
HTTP 200
  MAL: el detalle de RN99990030 muestra la superficie que se cambió por la API

$ curl -s http://127.0.0.1:8381/zonas
HTTP 404
  MAL: las zonas del panel son datos de ejemplo del propio panel, no de la API

=== 7. Sin la API, el panel no lee

$ docker compose stop api
 Container guias-id2c-api-1 Stopping 
 Container guias-id2c-api-1 Stopped 

$ curl -s http://127.0.0.1:8381/tramos/8f1c2a3e-0000-4000-8000-000000000030
HTTP 500
  MAL: con la API detenida, el detalle dice que no pudo leer el tramo

$ curl -s http://127.0.0.1:8381/tramos
HTTP 404
  MAL: y la lista, tampoco

$ docker compose start api
 Container guias-id2c-db-1 Waiting 
 Container guias-id2c-db-1 Healthy 
 Container guias-id2c-api-1 Starting 
 Container guias-id2c-api-1 Started 
la API volvió a contestar al intento 3

$ curl -s http://127.0.0.1:8381/tramos/8f1c2a3e-0000-4000-8000-000000000030
HTTP 200
  MAL: con la API de vuelta, el panel lee otra vez

comprobaciones: 4 bien, 30 mal
salió con 1

######## 13. C: probar.sh de ID-1, con la credencial en cada pedido (con-token/curl antes en el PATH) · 22:49:05
$ curl http://127.0.0.1:8380/capas   (hasta que conteste, como máximo 30 s)
la API contestó al intento 1

=== 1. HC-1 · zonas y rutas

$ psql -U tramos_app -d tramos -A -t -c 'select "Codigo" from "Rutas" where "ZonaId" = 1 order by 1'
psql: error: connection to server at "127.0.0.1", port 5432 failed: FATAL:  role "tramos_app" does not exist
  MAL: las rutas de la zona 1 son RN9998 y RN9999, sin RH0001 (en la base)

$ curl http://127.0.0.1:8380/api/rutas
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-57482107d27205829aaf3bcd58781e47-0d2170dea70ffd99-00"}
HTTP 404
  bien: la API no publica la consulta de rutas en este incremento (404)

$ curl -X POST http://127.0.0.1:8380/api/zonas -H Content-Type: application/json -d {"id":3,"nombre":"Zona Oeste"}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-f778c3bf4b44814136f5f69c2c0bc9da-02763b4d41b9ce1c-00"}
HTTP 404
  bien: la API no publica el alta de una zona (404)

$ psql -U tramos_app -d tramos -A -t -c 'select count(*) from "Zonas"'
psql: error: connection to server at "127.0.0.1", port 5432 failed: FATAL:  role "tramos_app" does not exist
  MAL: siguen siendo 2 zonas

=== 2. HC-2 · el alta de un tramo con su superficie

$ psql -U tramos_app -d tramos -A -t -c 'select count(*) from "Tramos"'
psql: error: connection to server at "127.0.0.1", port 5432 failed: FATAL:  role "tramos_app" does not exist

$ curl -i -X POST http://127.0.0.1:8380/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
HTTP/1.1 404 Not Found
Content-Type: application/problem+json
Date: Thu, 10 Dec 2026 01:49:04 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-c8b280503c8042487dc101cf009414fd-67d0ada740056ca6-00"}
HTTP 404
  MAL: el alta de RN99990040 responde 201
  MAL: y trae la ubicación del tramo nuevo

$ curl 
curl: option : blank argument where content is expected
curl: try 'curl --help' or 'curl --manual' for more information
  MAL: el tramo nuevo se puede consultar

$ curl -X POST http://127.0.0.1:8380/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-d5a916ff0ec7bae46819a85cf102e6c4-485169efa93a351e-00"}
HTTP 404
  MAL: el mismo código otra vez: 422
  MAL: y dice que el código ya existe

$ curl -X POST http://127.0.0.1:8380/api/tramos -H Content-Type: application/json -d {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":1}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-78119fde2591234633f6c75db6d93d26-ba0bebc1e5d55826-00"}
HTTP 404
  MAL: un código fuera de formato: 422
  MAL: y dice cuál es el formato esperado

$ curl -X POST http://127.0.0.1:8380/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990050","superficie":"Pavimentada","progresivaOrigenKm":31.5,"progresivaDestinoKm":31.5}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-275378becda0de517d250a3a47657ca5-6567418eba384edd-00"}
HTTP 404
  MAL: destino igual al origen: 422

$ curl -X POST http://127.0.0.1:8380/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990050","progresivaOrigenKm":31.5,"progresivaDestinoKm":40}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-f821b243395bd0e349b89e5466f4151a-1fe6504f553232a7-00"}
HTTP 404
  MAL: sin superficie: 400

$ curl -X POST http://127.0.0.1:8380/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990050","superficie":"Ripio","progresivaOrigenKm":31.5,"progresivaDestinoKm":40}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-2fc7515990d5cf68d0f0728f4ebfe91e-3e8b2c1e879620aa-00"}
HTTP 404
  MAL: una superficie que no está en el catálogo: 400

$ curl -X POST http://127.0.0.1:8380/api/tramos -H Content-Type: application/json -d {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":1}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-690512e521748b5f7749a9992c4003aa-4cd70efa5d1e89d3-00"}
HTTP 404
  MAL: una ruta que no existe: 422, como el código repetido

$ psql -U tramos_app -d tramos -A -t -c 'select count(*) from "Tramos"'
psql: error: connection to server at "127.0.0.1", port 5432 failed: FATAL:  role "tramos_app" does not exist
  MAL: los rechazos no guardaron nada: un tramo más que al principio ( + 1)

=== 3. HC-3 · un tramo y los tramos de una ruta

$ curl http://127.0.0.1:8380/api/tramos/8f1c2a3e-0000-4000-8000-000000000020
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-049a5a6e46dd9227091c9c74f8da6919-4f6aca4f1e355333-00"}
HTTP 404
  MAL: RN99990020: 200
  MAL: con id, código, superficie como palabra y sus dos progresivas, y nada más

$ curl http://127.0.0.1:8380/api/tramos/00000000-0000-4000-8000-000000000001
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-be91674461fa6d2e4460f7e9678e737e-92553afcfb45535a-00"}
HTTP 404
  bien: un Id que no existe: 404

$ curl http://127.0.0.1:8380/api/tramos?ruta=RN9999
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-e916ad61a71519b5829cced02de28835-32c865d36c26d299-00"}
HTTP 404
  MAL: los tramos de RN9999 traen RN99990020
  MAL: y RN99990030
  bien: y ninguno de RN9998

=== 4. HC-4 · modificar un tramo

$ curl -X PUT http://127.0.0.1:8380/api/tramos/8f1c2a3e-0000-4000-8000-000000000030 -H Content-Type: application/json -d {"superficie":"Pavimentada","progresivaOrigenKm":12.5,"progresivaDestinoKm":20}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-8ae0654cd964c83766481d716670005a-da63d0fe76a67784-00"}
HTTP 404
  MAL: RN99990030 a pavimentada: 204

$ curl http://127.0.0.1:8380/api/tramos/8f1c2a3e-0000-4000-8000-000000000030
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-25abab1f159fe5dc9fbef368cc02e992-2cccd6245ead80ca-00"}
HTTP 404
  MAL: la consulta muestra la superficie nueva

$ curl -X PUT http://127.0.0.1:8380/api/tramos/8f1c2a3e-0000-4000-8000-000000000030 -H Content-Type: application/json -d {"superficie":"NoPavimentada","progresivaOrigenKm":12.5,"progresivaDestinoKm":10}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-25be0d92008ad088c66461f58b70c05d-0996756caaf33170-00"}
HTTP 404
  MAL: un destino menor que el origen: 422

$ curl http://127.0.0.1:8380/api/tramos/8f1c2a3e-0000-4000-8000-000000000030
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-0363bbc3534b90cd3c0ad8987b03cd96-030f75ef89b4584f-00"}
HTTP 404
  MAL: y el tramo quedó como estaba

=== 5. La cuenta de la API en la base

$ psql -U tramos_app -d tramos -A -t -c 'select has_table_privilege('tramos_app', '"Tramos"', 'INSERT'), has_table_privilege('tramos_app', '"Tramos"', 'UPDATE'), has_table_privilege('tramos_app', '"Tramos"', 'DELETE')'
psql: error: connection to server at "127.0.0.1", port 5432 failed: FATAL:  role "tramos_app" does not exist
  MAL: tramos_app da de alta y modifica tramos, y no borra

=== 6. La pantalla, que lee de la API

$ curl -s http://127.0.0.1:8381/tramos
HTTP 404
  MAL: la lista del panel cuenta el tramo nuevo: 24 tramos, en 3 páginas

$ curl -s 'http://127.0.0.1:8381/tramos?page=3&size=10&orden=codigo'
HTTP 404
  MAL: la página 3 muestra RN99990040

$ curl -s http://127.0.0.1:8381/tramos/8f1c2a3e-0000-4000-8000-000000000030
HTTP 200
  MAL: el detalle de RN99990030 muestra la superficie que se cambió por la API

$ curl -s http://127.0.0.1:8381/zonas
HTTP 404
  MAL: las zonas del panel son datos de ejemplo del propio panel, no de la API

=== 7. Sin la API, el panel no lee

$ docker compose stop api
 Container guias-id2c-api-1 Stopping 
 Container guias-id2c-api-1 Stopped 

$ curl -s http://127.0.0.1:8381/tramos/8f1c2a3e-0000-4000-8000-000000000030
HTTP 500
  MAL: con la API detenida, el detalle dice que no pudo leer el tramo

$ curl -s http://127.0.0.1:8381/tramos
HTTP 404
  MAL: y la lista, tampoco

$ docker compose start api
 Container guias-id2c-db-1 Waiting 
 Container guias-id2c-db-1 Healthy 
 Container guias-id2c-api-1 Starting 
 Container guias-id2c-api-1 Started 
la API volvió a contestar al intento 3

$ curl -s http://127.0.0.1:8381/tramos/8f1c2a3e-0000-4000-8000-000000000030
HTTP 200
  MAL: con la API de vuelta, el panel lee otra vez

comprobaciones: 4 bien, 30 mal
salió con 1

######## 14. C: caja-negra.sh, el contrato de EJ-N3.6, con el token de C · 22:49:09
contrato: tramos-v1.openapi.json · operaciones: 5
$ curl http://127.0.0.1:8380/api/tramos?ruta=RN9999   (hasta que conteste, como máximo 30 s)
la API contestó al intento 1

=== 1. Sin token: cada operación del contrato responde 401

$ curl http://127.0.0.1:8380/api/tramos?ruta=RN9999 
HTTP 404
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-1575381f8f07cd379bfae04c7c16ff0a-f415c5e54261cb88-00"}
  MAL: GET /api/tramos sin token: 401

$ curl -X POST http://127.0.0.1:8380/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990061","superficie":"Pavimentada","progresivaOrigenKm":60,"progresivaDestinoKm":61} 
HTTP 404
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-3aa85d85f7178da5d5a79dcfb03cbe54-46925e7588eb40c7-00"}
  MAL: POST /api/tramos sin token: 401

$ curl http://127.0.0.1:8380/api/tramos/00000000-0000-4000-8000-000000000001 
HTTP 404
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-4d347c7ac524320acf7f708d1d953d81-29514e6e82bf892f-00"}
  MAL: GET /api/tramos/{id} sin token: 401

$ curl -X POST http://127.0.0.1:8380/api/tramos/00000000-0000-4000-8000-000000000001/bacheos -H Content-Type: application/json -d {"fecha":"2026-03-01","areaM2":12.5} 
HTTP 404
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-f4b276e87e54a0dab4766212d807ee1a-2d9b82e9b0a7f63f-00"}
  MAL: POST /api/tramos/{tramoId}/bacheos sin token: 401

$ curl http://127.0.0.1:8380/api/bacheos/00000000-0000-4000-8000-000000000001 
HTTP 404
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-aa27c2cd78f8e48c19e60313bfbbcbab-bc2f4412f137889a-00"}
  MAL: GET /api/bacheos/{id} sin token: 401

=== 2. Con token: el tramo (HC-2 y HC-3), como dice el contrato

$ curl -X POST http://127.0.0.1:8380/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990070","superficie":"Pavimentada","progresivaOrigenKm":40,"progresivaDestinoKm":45} -D <tmp>/tmp.QeVQE7ys7d/cabeceras (con token)
HTTP 404
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-ed35ab4d1d861fbb41b808a1ec9603e0-a10c6bcf02946874-00"}
  MAL: POST /api/tramos válido: 201
  MAL: y trae Location (el contrato: «Location apunta a la consulta del tramo»)

$ curl http://127.0.0.1:8380/api/tramos/00000000-0000-4000-8000-000000000001 (con token)
HTTP 404
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-56475f1fc7c174df4018093f3e661f76-e52fd2109e9af7eb-00"}
  MAL: GET /api/tramos/{id} del tramo nuevo: 200
    el campo «codigo»: el contrato dice string y llegó null
    el campo «id»: el contrato dice string y llegó null
    el campo «progresivaDestinoKm»: el contrato dice number y llegó null
    el campo «progresivaOrigenKm»: el contrato dice number y llegó null
    el campo «superficie»: el contrato dice string y llegó null
  MAL: con los campos de TramoResponse y sus tipos
  MAL: y el código que se dio de alta

$ curl http://127.0.0.1:8380/api/tramos/00000000-0000-4000-8000-000000000001 (con token)
HTTP 404
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-cc5f62168e758835feaaacdeb3ff8612-d93267a26d63f6d6-00"}
  bien: GET /api/tramos/{id} que no existe: 404

$ curl http://127.0.0.1:8380/api/tramos?ruta=RN9999 (con token)
HTTP 404
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-a03bc9568c4e3d567ee45118cf1ecdc4-236bedd68c02fa55-00"}
  MAL: GET /api/tramos?ruta=RN9999: 200
    el campo «codigo»: el contrato dice string y llegó nada
    el campo «id»: el contrato dice string y llegó nada
    el campo «progresivaDestinoKm»: el contrato dice number y llegó nada
    el campo «progresivaOrigenKm»: el contrato dice number y llegó nada
    el campo «superficie»: el contrato dice string y llegó nada
  MAL: una lista con los campos de TramoResponse
  MAL: que trae RN99990070

$ curl http://127.0.0.1:8380/api/tramos (con token)
HTTP 404
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-12a80d68539a0a4a7bc5d4cd32db1bd0-4637d46367f00522-00"}
  MAL: GET /api/tramos sin «ruta», que es obligatorio: un código declarado
  MAL: y es 400

$ curl -X POST http://127.0.0.1:8380/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990081","progresivaOrigenKm":50,"progresivaDestinoKm":55} (con token)
HTTP 404
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-5b637670315496f3f2f80f4984a5b1eb-48bbd3bc50aace99-00"}
  MAL: sin «superficie», que es obligatoria: 400

$ curl -X POST http://127.0.0.1:8380/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990082","superficie":"Ripio","progresivaOrigenKm":50,"progresivaDestinoKm":55} (con token)
HTTP 404
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-6310f6f4a33e65422b271b29d364f538-287eaaf6e757a42b-00"}
  MAL: una superficie fuera del enum: 400

$ curl -X POST http://127.0.0.1:8380/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990083","superficie":"Pavimentada","progresivaOrigenKm":"50","progresivaDestinoKm":55} (con token)
HTTP 404
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-4205c65de9c4fc03149f6be95838f50e-6e39536ba5807821-00"}
  MAL: una progresiva como texto, cuando el contrato dice number: 400

$ curl -X POST http://127.0.0.1:8380/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990084","superficie":"Pavimentada","progresivaOrigenKm":55,"progresivaDestinoKm":50} (con token)
HTTP 404
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-3703f06dfbc656669ef3c1f233c76f96-cc228e22d51a4602-00"}
  MAL: un destino menor que el origen: un código declarado (400 o 422)
  bien: y no es 201
  bien: y no es por el código: el motivo no es «ya existe»

=== la cuenta: 3 bien, 19 MAL
salió con 1

######## 15. C: el documento OpenAPI que publica, contra el contrato de EJ-N3.6 · 22:49:09
contrato: <clon>/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/contrato/tramos-v1.openapi.json
documento: <trabajo>/c-servido.json
fuera del cotejo (--excluir bacheo): GET /api/bacheos/{}, POST /api/tramos/{}/bacheos
DIFERENCIA GET /api/tramos: el documento no tiene la operación
  por el mapa declarado, GET /api/tramos se mira contra GET /rutas/{}/tramos (lo de adentro no se cuenta aparte):
  adentro: GET /api/tramos: el contrato dice «parámetro query ruta: string (obligatorio)» y el documento no
  adentro: GET /api/tramos: el contrato dice «responde 200[] campo codigo: null|string» y el documento no
  adentro: GET /api/tramos: el contrato dice «responde 200[] campo id: string» y el documento no
  adentro: GET /api/tramos: el contrato dice «responde 200[] campo progresivaDestinoKm: number» y el documento no
  adentro: GET /api/tramos: el contrato dice «responde 200[] campo progresivaOrigenKm: number» y el documento no
  adentro: GET /api/tramos: el contrato dice «responde 200[] campo superficie: string» y el documento no
  adentro: GET /api/tramos: el contrato dice «responde 400» y el documento no
  adentro: GET /api/tramos: el documento dice «parámetro path codigoRuta: string (obligatorio)» y el contrato no
  adentro: GET /api/tramos: el documento dice «responde 200[] campo codigo: string (obligatorio)» y el contrato no
  adentro: GET /api/tramos: el documento dice «responde 200[] campo id: string (obligatorio)» y el contrato no
  adentro: GET /api/tramos: el documento dice «responde 200[] campo progresivaFinal: number|string (obligatorio)» y el contrato no
  adentro: GET /api/tramos: el documento dice «responde 200[] campo progresivaInicial: number|string (obligatorio)» y el contrato no
  adentro: GET /api/tramos: el documento dice «responde 200[] campo superficie: string enum=NoPavimentada,Pavimentada (obligatorio)» y el contrato no
DIFERENCIA GET /api/tramos/{}: el documento no tiene la operación
  por el mapa declarado, GET /api/tramos/{} se mira contra GET /tramos/{} (lo de adentro no se cuenta aparte):
  adentro: GET /api/tramos/{}: el contrato dice «responde 200 campo codigo: null|string» y el documento no
  adentro: GET /api/tramos/{}: el contrato dice «responde 200 campo id: string» y el documento no
  adentro: GET /api/tramos/{}: el contrato dice «responde 200 campo progresivaDestinoKm: number» y el documento no
  adentro: GET /api/tramos/{}: el contrato dice «responde 200 campo progresivaOrigenKm: number» y el documento no
  adentro: GET /api/tramos/{}: el contrato dice «responde 200 campo superficie: string» y el documento no
  adentro: GET /api/tramos/{}: el documento dice «responde 200 campo codigo: string (obligatorio)» y el contrato no
  adentro: GET /api/tramos/{}: el documento dice «responde 200 campo id: string (obligatorio)» y el contrato no
  adentro: GET /api/tramos/{}: el documento dice «responde 200 campo progresivaFinal: number|string (obligatorio)» y el contrato no
  adentro: GET /api/tramos/{}: el documento dice «responde 200 campo progresivaInicial: number|string (obligatorio)» y el contrato no
  adentro: GET /api/tramos/{}: el documento dice «responde 200 campo superficie: string enum=NoPavimentada,Pavimentada (obligatorio)» y el contrato no
DIFERENCIA POST /api/tramos: el documento no tiene la operación
  por el mapa declarado, POST /api/tramos se mira contra POST /tramos (lo de adentro no se cuenta aparte):
  adentro: POST /api/tramos: el contrato dice «pide campo codigo: null|string» y el documento no
  adentro: POST /api/tramos: el contrato dice «pide campo progresivaDestinoKm: number (obligatorio)» y el documento no
  adentro: POST /api/tramos: el contrato dice «pide campo progresivaOrigenKm: number (obligatorio)» y el documento no
  adentro: POST /api/tramos: el contrato dice «pide campo superficie: string enum=NoPavimentada,Pavimentada (obligatorio)» y el documento no
  adentro: POST /api/tramos: el documento dice «pide campo codigo: null|string (obligatorio)» y el contrato no
  adentro: POST /api/tramos: el documento dice «pide campo progresivaFinal: null|number|string (obligatorio)» y el contrato no
  adentro: POST /api/tramos: el documento dice «pide campo progresivaInicial: null|number|string (obligatorio)» y el contrato no
  adentro: POST /api/tramos: el documento dice «pide campo superficie: null|string enum=NoPavimentada,Pavimentada (obligatorio)» y el contrato no
  adentro: POST /api/tramos: el documento dice «responde 201 campo codigo: string (obligatorio)» y el contrato no
  adentro: POST /api/tramos: el documento dice «responde 201 campo id: string (obligatorio)» y el contrato no
  adentro: POST /api/tramos: el documento dice «responde 201 campo progresivaFinal: number|string (obligatorio)» y el contrato no
  adentro: POST /api/tramos: el documento dice «responde 201 campo progresivaInicial: number|string (obligatorio)» y el contrato no
  adentro: POST /api/tramos: el documento dice «responde 201 campo superficie: string enum=NoPavimentada,Pavimentada (obligatorio)» y el contrato no
fuera del contrato (no cuentan): GET /capas, GET /tramos/codigo/{}, POST /desarrollo/tokens
diferencias: 3 (y 36 adentro, por el mapa declarado)
salió con 1

######## 16. C: bajar · 22:49:09
 Network guias-id2c_default Removing 
 Volume guias-id2c_datos-tramos Removed 
 Network guias-id2c_default Removed 
correr.sh salió con 0

### al terminar · 22:49:12
imagen tramos-api:pdc6 borrada
imagen tramos-panel:pdc6 borrada
imagen guias-id2c-api borrada
imagen guias-id2c-panel borrada
$ docker ps -a --filter name=guias-id2 -q | wc -l
0
$ docker volume ls --filter name=guias-id2 -q | wc -l
0
# al terminar · 22:49:13
```

## 6. Cómo se reproduce

Desde la raíz del clon, con git, Docker Compose, curl, jq y python3:

```bash
bash Integracion/Pruebas-De-Concepto/PdC-6-Dos-Metodos/pruebas/correr.sh
```

- `correr.sh` saca B y C de sus etiquetas con `git archive` a una carpeta temporal fuera del clon (`TRABAJO`). Escribe ahí las claves de prueba de B, levanta y prueba los dos lados, uno después del otro, y baja cada uno con `down -v`.
- Las imágenes quedan: `docker image rm tramos-api:pdc6 tramos-panel:pdc6 guias-id2c-api guias-id2c-panel`.
- Los pasos sin contenedores se corren sueltos:
  - `pruebas/calibrar-cotejo.sh`;
  - `pruebas/cotejar-esqueleto.sh <esqueleto> <C>`;
  - `pruebas/cotejar-contrato.py <contrato> <documento> --excluir bacheo`;
  - `pruebas/leyo-a-b.sh <carpetas de sesiones>`.
