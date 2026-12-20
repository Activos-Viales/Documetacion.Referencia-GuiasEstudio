# EJ-N13.14 · El envío a la API: un receptor de ASP.NET Core, idempotente y con autor

**Qué demuestra.** Que el mismo envío dos veces deja un solo registro en el servidor, y que el autor de cada envío sale del token, nunca del cuerpo. Es el servidor que recibe lo que la app de UICascaron saca de su outbox cuando vuelve la señal. La app no trae un receptor propio: toma su dirección al compilar (`FcReceptorUrl`) y llama tres rutas:

| Ruta | Qué recibe o devuelve | Respuestas |
| --- | --- | --- |
| `POST /acciones/{accion}` | una acción de la app («hallazgos.alta»), con su clave de idempotencia | 201 nuevo · 200 repetido · 400 · 401 · 403 · 409 |
| `POST /respuestas` | la respuesta a un formulario del framework, con su clave | las mismas |
| `GET /referencias/{conjunto}` | un conjunto de datos de referencia: `{ version, datos }` | 200 · 400 · 404 |

Las rutas y la forma de los cuerpos son las del diseño de red de UICascaron (`Demo/DISENO-RED-Y-AUTENTICACION.md` §4.2, L408-L418, y §6.6, en el commit `b5a215a`) y las de su cliente (`Demo/src/UICascaron.Shell/Sync/ClienteDelReceptor.cs`, en `v0.1.3`, `c7b7ff4`). Repositorio: https://github.com/UICascaron-Framework/UICascaron.

Se suman dos rutas que la app no llama: `GET /salud`, libre, y `GET /envios`, que lista lo que llegó de quien pregunta. Sirven para ver cuántos registros dejó un envío doble.

**Temas.** T-N13.6.3 (idempotencia y carta muerta), del capítulo U-N13.6. Lo usa T-N13.8.3 (la API como servidor), en U-N13.8.

**Cómo decide el receptor** (`src/EJ-N13.14.Hallazgos.Receptor/Envios/RegistroDeEnvios.cs`):

| Llega una clave… | Responde | En el teléfono (según `ClienteDelReceptor.cs`, L72-L78) |
| --- | --- | --- |
| nueva | 201 y la guarda | la fila sale del outbox |
| ya guardada, del mismo autor y con el mismo cuerpo | 200 «repetido», sin escribir | la fila sale del outbox |
| ya guardada, de otro autor | 403 | carta muerta: otro 4xx |
| ya guardada, con otro cuerpo | 409 | carta muerta |
| sin token, o con uno vencido | 401 | se reintenta: la sesión dejó de valer, la fila no tiene la culpa |

La clave no se repite porque lo garantiza la base: un índice único sobre la columna `Clave` (`Envios/EnviosDbContext.cs`). La búsqueda previa es el camino corto. Si dos pedidos con la misma clave llegan a la vez, los dos pasan la búsqueda, el índice frena el segundo `INSERT` y el receptor lo trata como un reenvío.

El receptor de prueba de UICascaron responde 428 cuando la misma clave llega con otro cuerpo (`Demo/tools/UICascaron.Receptor/RecepcionDeAcciones.cs`, L52-L57, en `v0.1.3`). Este ejemplo responde 409 (Conflict). Para el teléfono no hay diferencia, porque los dos son un 4xx y van a carta muerta.

**El autor** (`src/EJ-N13.14.Hallazgos.Receptor/Identidad/AutorDelToken.cs`). Es el `sub` del token que validó la autenticación. Sigue la misma regla que el autor de la sesión de la guía 1, `../../01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.WebAPI/Cuentas/AutorDeLaSesion.cs`: el contrato no tiene campo de autor, y lo que sobra en el JSON no cuenta. Allá la identidad viene en la cookie del panel; acá, en el token Bearer del teléfono.

**Los tokens de prueba.** Los emite `dotnet user-jwts`, la herramienta de desarrollo del SDK. La clave que los firma queda en los secretos de usuario de la máquina, fuera del repositorio. El emisor y la audiencia van en `appsettings.Development.json`, que es lo que la herramienta escribe. Son tokens de desarrollo: en producción, el token lo emite el proveedor de identidad y el receptor valida su firma contra él.

**Datos.** El hallazgo (un bache en `RN99990020`, km 3,25), la respuesta del formulario, el conjunto `plan` y las cuentas `agente.norte` y `agente.sur` son inventados. ILUSTRATIVOS. Los cuerpos están en `pedidos/`.

**Versiones.** El SDK de `global.json` (10.0.403) o la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`. Los paquetes, sin versión en cada proyecto, salen de `../Directory.Packages.props`, el de la guía 7, que importa el de la raíz: `Microsoft.AspNetCore.Authentication.JwtBearer` 10.0.16 y `Microsoft.EntityFrameworkCore.Sqlite` 10.0.11. Desde la tercera corrida de `SALIDA.md` (2026-12-11), ese archivo sigue a la versión de UICascaron que instala el lector: entonces la `v0.1.5` (`492255b`), hoy la `v0.5.3` (`48fd43b`); y el receptor referencia directo `Microsoft.Bcl.Cryptography` 10.0.16: sin esa referencia, la restauración da `NU1903` por la 10.0.2 que llega con JwtBearer. La base se crea al arrancar (`EnsureCreated`), sin migraciones: las migraciones las enseña la guía 1. Con UICascaron `v0.2.0` (`252f9ca`) estas versiones no cambian, y las 10 pruebas siguen en verde (`SALIDA.md`, «Cuarta corrida»); con la `v0.5.0` (`e91bd96`), tampoco: 10 de 10 (`SALIDA.md`, «Corrida con UICascaron 0.5.0»). Hasta la `v0.5.3`, el receptor de UICascaron y los paquetes no cambian, así que esa corrida sigue valiendo. Desde la 0.4.0, el envío de UICascaron suma `Fotos`, opcional, y el receptor de UICascaron recibe las fotos por separado, con `PUT /respuestas/{clave}/fotos/{id}`. Este receptor suma esa ruta (`Fotos/RecepcionDeFotos.cs`), con el contrato de `Demo/tools/UICascaron.Receptor/RecepcionDeFotos.cs` de la `v0.5.3`: 413 si la foto pasa de 10 MB, 415 si no va como `image/jpeg` y 422 si el cuerpo no es un JPEG entero; 201 «recibida» y 200 «repetida». No revisa, como sí el de UICascaron, que la respuesta haya llegado antes y nombre la foto, ni que la foto venga sin ubicación. El envío desde la app, con la foto, sigue SIN VERIFICAR: la corrida manda la foto con `curl` (`SALIDA.md`, «La ruta de fotos»). Este receptor valida un JWT con `sub`, el caso de un emisor OIDC; el ingreso `Api` de la 0.2.0 emite un token opaco, y que este receptor lo acepte queda SIN VERIFICAR.

**Cómo se corre** (desde esta carpeta, o en el contenedor del SDK abierto en ella):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API \
  --user "$(id -u):$(id -g)" -e HOME=/tmp mcr.microsoft.com/dotnet/sdk:10.0.403 bash   # opcional: desde la raíz del repo

dotnet test EJ-N13.14-Envio-A-La-API.slnx                       # 14 pruebas

cd src/EJ-N13.14.Hallazgos.Receptor
TOKEN=$(dotnet user-jwts create --name agente.norte --output token)
dotnet run --launch-profile http &                               # escucha en http://localhost:5080

curl -i -X POST http://localhost:5080/acciones/hallazgos.alta \
  -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" \
  -H "Idempotency-Key: 3f6c2a9e-0b1d-4c7a-9e2f-5d8b1a4c7e01" -d @../../pedidos/hallazgo.json
# la misma orden otra vez: 200 «repetido»
curl http://localhost:5080/envios -H "Authorization: Bearer $TOKEN"   # un solo registro

curl -i -X PUT http://localhost:5080/respuestas/3f6c2a9e-0b1d-4c7a-9e2f-5d8b1a4c7e01/fotos/f-1 \
  -H "Authorization: Bearer $TOKEN" -H "Content-Type: image/jpeg" --data-binary @foto.jpg
# 201 «recibida»; otra vez, 200 «repetida»; como image/png, 415; más de 10 MB, 413; no JPEG, 422
```

**Resultado esperado.** 14 pruebas en verde: las 10 del envío y las 4 de la ruta de fotos. El primer `curl` responde 201 «nuevo», y el segundo, igual, 200 «repetido», con la misma hora de recepción. `GET /envios` lista un solo registro. Dos fallas provocadas:
- sin la búsqueda previa, todo sigue en verde, porque el índice único frena el segundo `INSERT`;
- sin la búsqueda y sin el índice, fallan 5 de las 10 pruebas del envío, y los dos `curl` iguales dejan dos registros.

Todo, con la salida, en `SALIDA.md`.

**Lo que queda para después.** El receptor dentro de la API de la guía 1, sobre su base PostgreSQL y con su identidad, es la integración de U-N13.8. Una app real contra este receptor, con su outbox, también queda para entonces.
