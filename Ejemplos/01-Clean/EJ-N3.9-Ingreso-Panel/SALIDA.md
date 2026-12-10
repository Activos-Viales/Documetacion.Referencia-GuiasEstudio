# EJ-N3.9 · Salida

El ingreso al panel sobre la carpeta completa: EJ-N3.16 con el panel de EJ-N4.19, más las cuentas con ASP.NET Core Identity, la cookie de sesión que emite la API y que el panel lee con el mismo anillo de claves, el reenvío de la cookie a la API y el esquema de la cookie en el documento OpenAPI.

## Qué se corrió

- **Fecha:** 2026-12-09, de 07:48:22 a 07:49:42 (hora de Argentina; 10:48:22 a 10:49:42 UTC, como la muestra el contenedor).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (la salida de `dotnet --version` dice `10.0.403`) y `postgis/postgis:18-3.7`, la misma de EJ-N3.3. Su digest no se volvió a medir en esta corrida: SIN VERIFICAR.
- **Paquete nuevo:** `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.12, la versión de EF Core (la 10.0.16 pide EF Core Relational 10.0.16). `Microsoft.AspNetCore.OpenApi` 10.0.16 ya estaba en la raíz. Lo demás, como en EJ-N3.16.
- **La migración `Cuentas`** se generó con `dotnet ef migrations add Cuentas --context CuentasDbContext --project src/EJ-N3.9.Tramos.Infrastructure --startup-project src/EJ-N3.9.Tramos.WebAPI --output-dir Persistence/Cuentas/Migrations`, en una corrida anterior del mismo día; aquí se comprueba que no falta nada por migrar (paso 2).
- **Contenedores**, como en EJ-N3.3: la base y el SDK en la misma red, el SDK abierto en esta carpeta:

```bash
docker run -d --rm --name ej-n3-9-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

docker run --rm -it --network container:ej-n3-9-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

docker stop ej-n3-9-pg   # al terminar
```

- **Las bases:** las de EJ-N3.16 (`tramos_pruebas` y `tramos_pruebas_api` para las pruebas, que leen `ConnectionStrings__TramosPruebas`; `tramos` para la aplicación). Las cuentas van en la misma base, en el esquema `identidad`. Cada prueba con base borra su base, aplica las dos migraciones del caso y la de las cuentas, siembra el conjunto de ejemplo, crea la cuenta `operador` con una clave inventada en la corrida e ingresa con ella.
- **De punta a punta** (paso 7): la API y el panel en el mismo contenedor, en `localhost:5071` y `localhost:5256`, con `ASPNETCORE_ENVIRONMENT=Development`, `ASPNETCORE_URLS` y `--no-launch-profile`, el directorio de claves `/tmp/claves` para los dos y `curl` como navegador. La clave del primer administrador se inventó en la corrida y se guardó fuera del repositorio. **Lo tapado:** la clave, el valor de cada cookie de sesión y de la cookie antifalsificación, y el token del formulario; de las cookies se muestra el largo.
- **Las fallas provocadas:** la del paso 6 borra cinco líneas de `Program.cs` de la API (el `diff` las muestra; `cp` lo deshace) y la del paso 7.7 arranca el panel con otro directorio de claves.
- **Las líneas `$`** muestran cada orden sin las comillas; en el paso 7, las órdenes `dotnet ef` y `dotnet run` van resumidas.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | compilación de la solución (11 proyectos) | 0 | 0 avisos, 0 errores |
| 2 | `has-pending-model-changes`, con `--context` para cada contexto | 0 y 0 | ningún cambio sin migrar en `TramosDbContext` ni en `CuentasDbContext` |
| 3 | pruebas sin base | 0 | 122 en verde y 49 ignoradas (las de base): 10 de Application, 45 de Domain, 17 de Infrastructure, 47 del panel y 3 de la API |
| 4 | pruebas con base | 0 | 171 en verde: 10, 45, 34, 47 y 35 |
| 5 | lo que imprimen las pruebas del ingreso (API, 12) y del panel (11) | 0 | sin cookie, 401 con `application/problem+json` y sin `Location`; el ingreso, 204 con `Set-Cookie: .Tramos.Sesion=…; path=/; samesite=lax; httponly`; con la cookie, 200; un carácter cambiado en la cookie, 401; el usuario o la clave equivocados, 401 con el mismo mensaje y sin cookie; la salida, la cookie vencida (1970); el documento declara `type: apiKey`, `in: cookie`, `name: .Tramos.Sesion`; en el panel, sin sesión 302 a `/ingreso?ReturnUrl=…`, y con una cookie de otras claves, también 302 |
| 6 | **falla provocada:** la API sin `OnRedirectToLogin` | **1** | 1 de 1 en rojo: la API **sigue respondiendo 401**, pero con `Location: http://localhost/Account/Login?ReturnUrl=…`, una página que no existe |
| 7.1 | la API, sin cookie | 0 | 401, `application/problem+json` |
| 7.2 | el panel, sin cookie | 0 | 302 a `/ingreso?ReturnUrl=%2F` |
| 7.3 | ingreso con una clave equivocada | 0 | 302 a `/ingreso?estado=rechazado…`, sin cookie |
| 7.4 | ingreso con la clave del primer arranque | 0 | 302 a `/` y `Set-Cookie: .Tramos.Sesion=…; path=/; samesite=lax; httponly`; la cookie mide 624 caracteres |
| 7.5 | el panel con la cookie | 0 | 200; el inicio dice «La API te reconoce como «admin».» y el menú muestra `admin` |
| 7.6 | la API con la misma cookie | 0 | 200, `{"usuario":"admin"}` |
| 7.7 | **falla provocada:** el panel con otro directorio de claves | 0 | con la misma cookie, 302 a `/ingreso`: el panel no la puede descifrar |
| 7.8 | la salida y la cookie copiada antes | 0 | `POST /cuenta/salida`, 302 a `/ingreso?estado=salida` con la cookie vencida; el panel vuelve a mandar a ingresar; **la copia de la cookie sigue valiendo en la API: 200** |
| 7.9 | el registro de la API | — | «Se creó la primera cuenta, «admin».»; en `/tmp/claves`, un archivo de clave |
| 8 | aparte: una página interactiva llama a la API desde un botón, con el circuito abierto | — | con WebSocket, 200 y `admin`, y sigue en 200 después de borrar las cookies del navegador (la cookie es la de la apertura del circuito); **sin WebSocket, `HttpContext` es `null` y la API responde 401** |
| 9 | el ingreso con el panel en HTTPS y en HTTP | 0 | por HTTPS, `Set-Cookie: …; httponly; secure`; por HTTP, como en 7.4; en los dos, la API reconoce a `admin` |

## Lo que sirve a quien escribe

- **401 frente a 403, medido sólo en su mitad.** El 401 es «no sé quién sos»: sin cookie, con una cookie alterada o con una cookie de otras claves. El 403, «sé quién sos y no podés», queda configurado (`OnRedirectToAccessDenied`), pero ninguna operación lo pide todavía: llega con los niveles (EJ-N3.11).
- **.NET 10 ya no redirige en una API**, medido en el paso 6: sin el evento, el controlador con `[ApiController]` da 401 igual, con un `Location` hacia `/Account/Login`. El evento deja el código solo. Coincide con el aviso de cambio de Microsoft «Cookie login redirects are disabled for known API endpoints».
- **La cookie, como un JWT, no se revoca sola** (paso 7.8): la salida le pide al navegador que la borre, pero una copia sigue valiendo en la API hasta que vence (8 h, renovables). En esta corrida no se midió cuándo la invalida el sello de seguridad de Identity: SIN VERIFICAR.
- **El ingreso no dice qué falló:** usuario inexistente y clave equivocada dan el mismo 401 y el mismo texto. El bloqueo por intentos está activo (`lockoutOnFailure: true`), pero no se probó: SIN VERIFICAR.
- **Identity rechaza una clave débil** con sus mensajes en inglés (paso 5, `Una_clave_que_no_cumple_la_politica…`).
- **El panel nunca ve la clave guardada ni la base de cuentas:** la manda una vez a la API y después viaja la cookie. El panel sigue referenciando sólo `Contracts`.
- El ruido que no es del ejemplo: las advertencias de Data Protection («Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys'…») en las pruebas que no configuran el directorio de claves.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera línea es la hora de inicio, y la última, la de fin.

```text
2026-12-09T10:48:22+00:00
$ dotnet --version
10.0.403
[rc=0]

### 1. Compilación
$ dotnet build EJ-N3.9-Ingreso-Panel.slnx -v q -nologo

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:12.17
[rc=0]

### 2. Ningún cambio del modelo sin migrar, en los dos contextos
$ dotnet ef migrations has-pending-model-changes --context TramosDbContext --project src/EJ-N3.9.Tramos.Infrastructure --startup-project src/EJ-N3.9.Tramos.WebAPI --no-build
No changes have been made to the model since the last migration.
[rc=0]
$ dotnet ef migrations has-pending-model-changes --context CuentasDbContext --project src/EJ-N3.9.Tramos.Infrastructure --startup-project src/EJ-N3.9.Tramos.WebAPI --no-build
No changes have been made to the model since the last migration.
[rc=0]

### 3. Pruebas sin base
$ dotnet test EJ-N3.9-Ingreso-Panel.slnx --no-build
Test run for /rg/Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/tests/EJ-N3.9.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /rg/Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/tests/EJ-N3.9.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 65 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /rg/Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/tests/EJ-N3.9.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)

Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 88 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /rg/Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/tests/EJ-N3.9.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.
  Skipped Contraste_leida_con_seguimiento_el_mismo_cambio_sale_en_un_UPDATE [90 ms]
  Skipped El_alta_con_el_caso_de_uso_pregunta_por_la_ruta_y_por_el_codigo_y_confirma_un_INSERT [91 ms]
  Skipped El_alta_con_una_ruta_que_no_existe_se_rechaza_sin_escribir [91 ms]
  Skipped Falla_las_rutas_leidas_sin_seguimiento_no_se_guardan_si_cambian [91 ms]
  Skipped Falla_sin_migrar_la_base_vacia_no_tiene_tablas_y_el_primer_INSERT_da_42P01 [91 ms]
  Skipped Falla_una_superficie_fuera_del_catalogo_escrita_por_SQL_la_rechaza_la_base_con_23514 [91 ms]
  Skipped Migrar_crea_la_base_le_aplica_Inicial_y_Bacheos_y_una_segunda_vez_no_aplica_nada [91 ms]
  Skipped La_lista_de_una_ruta_proyecta_solo_las_columnas_del_modelo_de_lectura_y_no_sigue_nada [< 1 ms]
  Skipped Por_id_se_carga_la_entidad_con_todas_sus_columnas_y_el_contexto_la_sigue [< 1 ms]
  Skipped Alta_el_bacheo_pasa_de_Detached_a_Added_y_a_Unchanged_con_un_INSERT [< 1 ms]
  Skipped Baja_el_bacheo_pasa_a_Deleted_con_un_DELETE_y_despues_el_contexto_lo_suelta [< 1 ms]
  Skipped Edicion_dos_cambios_de_la_misma_propiedad_salen_en_un_solo_UPDATE_y_el_tramo_no_cambia [< 1 ms]
  Skipped Falla_borrar_un_tramo_con_bacheos_lo_rechaza_la_base_y_no_EF_Core [< 1 ms]
  Skipped Falla_si_se_olvida_el_Add_SaveChanges_devuelve_cero_y_el_bacheo_no_llega_a_la_base [< 1 ms]
  Skipped Falla_sin_Include_la_navegacion_queda_en_null_aunque_la_clave_tenga_valor [< 1 ms]
  Skipped Include_trae_cada_bacheo_con_su_tramo_en_un_JOIN_y_el_contexto_sigue_todo [< 1 ms]
  Skipped La_proyeccion_trae_el_tramo_con_sus_bacheos_sin_seguir_ninguna_entidad [< 1 ms]

Passed!  - Failed:     0, Passed:    17, Skipped:    17, Total:    34, Duration: 1 s - Tramos.Infrastructure.Tests.dll (net10.0)
Test run for /rg/Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/tests/EJ-N3.9.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Skipped Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200 [69 ms]
  Skipped Destino_menor_que_el_origen_422_lo_rechaza_el_dominio [70 ms]
  Skipped El_mismo_codigo_otra_vez_422_lo_rechaza_el_caso_de_uso [70 ms]
  Skipped Falta_un_dato_400_sin_llegar_a_la_accion [70 ms]
  Skipped La_ruta_de_la_consulta_se_busca_en_mayusculas_y_sin_espacios("rn9999") [70 ms]
  Skipped La_ruta_de_la_consulta_se_busca_en_mayusculas_y_sin_espacios("%20RN9999%20") [70 ms]
  Skipped Mas_de_tres_decimales_422_lo_rechaza_el_dominio_sin_escribir [70 ms]
  Skipped Sin_codigo_422_lo_rechaza_el_caso_de_uso("{\"codigo\":\"\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [70 ms]
  Skipped Sin_codigo_422_lo_rechaza_el_caso_de_uso("{\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [70 ms]
  Skipped Un_codigo_con_otro_formato_422_lo_rechaza_el_dominio [70 ms]
  Skipped Un_cuerpo_que_no_es_JSON_400 [70 ms]
  Skipped Un_id_que_no_existe_404 [70 ms]
  Skipped Un_verbo_que_el_controlador_no_tiene_405 [70 ms]
  Skipped Una_progresiva_fuera_de_rango_422_lo_rechaza_el_dominio_sin_escribir [70 ms]
  Skipped Una_ruta_que_no_existe_422_lo_rechaza_el_caso_de_uso_sin_escribir [70 ms]
  Skipped Una_superficie_fuera_del_catalogo_400("Ripio") [70 ms]
  Skipped Una_superficie_fuera_del_catalogo_400("pavimentada") [70 ms]
  Skipped La_consulta_por_id_publica_solo_los_campos_decididos_con_su_tipo [< 1 ms]
  Skipped Los_tramos_de_una_ruta_publican_solo_los_campos_decididos_con_su_tipo [< 1 ms]
  Skipped Sin_la_ruta_400 [< 1 ms]
  Skipped Una_ruta_sin_tramos_da_una_lista_vacia [< 1 ms]
  Skipped Con_la_cookie_del_ingreso_la_misma_consulta_responde_200 [< 1 ms]
  Skipped La_salida_le_pide_al_navegador_que_borre_la_cookie [< 1 ms]
  Skipped La_sesion_dice_a_quien_reconoce_la_API [< 1 ms]
  Skipped Sin_cookie_la_consulta_responde_401_y_no_redirige [< 1 ms]
  Skipped Un_ingreso_rechazado_da_401_sin_cookie_y_sin_decir_que_fallo("operador","Clave-equivocada-1") [< 1 ms]
  Skipped Un_ingreso_rechazado_da_401_sin_cookie_y_sin_decir_que_fallo("nadie","Clave-equivocada-1") [< 1 ms]
  Skipped Una_cookie_alterada_da_401 [< 1 ms]
  Skipped Con_cuentas_no_crea_otra [< 1 ms]
  Skipped Sin_configuracion_no_hace_nada [< 1 ms]

Passed!  - Failed:     0, Passed:    47, Skipped:     0, Total:    47, Duration: 1 s - Tramos.Panel.Tests.dll (net10.0)
  Skipped Sin_cuentas_crea_la_primera_y_despues_ya_no [< 1 ms]
  Skipped Una_clave_que_no_cumple_la_politica_no_crea_la_cuenta [< 1 ms]

Passed!  - Failed:     0, Passed:     3, Skipped:    32, Total:    35, Duration: 737 ms - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

### 4. Pruebas con base
$ dotnet test EJ-N3.9-Ingreso-Panel.slnx --no-build
Test run for /rg/Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/tests/EJ-N3.9.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /rg/Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/tests/EJ-N3.9.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 25 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /rg/Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/tests/EJ-N3.9.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)

Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 28 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /rg/Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/tests/EJ-N3.9.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    47, Skipped:     0, Total:    47, Duration: 1 s - Tramos.Panel.Tests.dll (net10.0)
Test run for /rg/Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/tests/EJ-N3.9.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    34, Skipped:     0, Total:    34, Duration: 4 s - Tramos.Infrastructure.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    35, Skipped:     0, Total:    35, Duration: 8 s - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

### 5. Lo que imprimen las pruebas del ingreso, del primer administrador y del documento
$ dotnet test tests/EJ-N3.9.Tramos.WebAPI.Tests --no-build --filter FullyQualifiedName~IngresoTests|FullyQualifiedName~PrimerAdministradorTests|FullyQualifiedName~DocumentoDeLaSesionTests --logger console;verbosity=normal
Test run for /rg/Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/tests/EJ-N3.9.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /rg/Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/tests/EJ-N3.9.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 12 of 12 NUnit test cases using Current Discovery mode, Non-Explicit run
< 204; Set-Cookie: .Tramos.Sesion=<624 caracteres>; path=/; samesite=lax; httponly
GET /api/tramos?ruta=RN9999, con la cookie -> 200
[{"id":"4f36793e-43eb-4e72-ad4d-51d015607814","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"ac2b7eb1-64f2-4dd0-bd24-14ff1b235216","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}]

POST salida -> 204; Set-Cookie: .Tramos.Sesion=; expires=Thu, 01 Jan 1970 00:00:00 GMT; path=/; samesite=lax; httponly

> GET /api/cuentas/sesion
< 200 OK
< Content-Type: application/json; charset=utf-8
< {"usuario":"operador"}


GET /api/tramos?ruta=RN9999, sin cookie -> 401 application/problem+json; charset=utf-8
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-5585f3f8824930a34abf1fc5be07e64c-e6aa05a00ff84a69-00"}

POST ingreso (operador) -> 401 {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Usuario o clave incorrectos.","status":401,"traceId":"00-131aacb6f2173bb40382250f12ccad2b-6019682baa56f358-00"}

POST ingreso (nadie) -> 401 {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Usuario o clave incorrectos.","status":401,"traceId":"00-ad05c4eea57eda3367bd7c571c54f98e-7a13c748197acbcc-00"}

  Passed Con_la_cookie_del_ingreso_la_misma_consulta_responde_200 [1 s]
  Passed La_salida_le_pide_al_navegador_que_borre_la_cookie [203 ms]
  Passed La_sesion_dice_a_quien_reconoce_la_API [194 ms]
  Passed Sin_cookie_la_consulta_responde_401_y_no_redirige [205 ms]
  Passed Un_ingreso_rechazado_da_401_sin_cookie_y_sin_decir_que_fallo("operador","Clave-equivocada-1") [284 ms]
  Passed Un_ingreso_rechazado_da_401_sin_cookie_y_sin_decir_que_fallo("nadie","Clave-equivocada-1") [196 ms]
< 204; Set-Cookie: .Tramos.Sesion=<624 caracteres>; path=/; samesite=lax; httponly
GET /api/tramos?ruta=RN9999, con un carácter cambiado en la cookie -> 401

No se pudo crear el administrador inicial: Passwords must be at least 6 characters. Passwords must have at least one non alphanumeric character. Passwords must have at least one digit ('0'-'9'). Passwords must have at least one uppercase ('A'-'Z').

warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://*:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /rg/Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/src/EJ-N3.9.Tramos.WebAPI
securitySchemes.Sesion: {
        "type": "apiKey",
        "description": "La cookie de sesión que emite POST /api/cuentas/ingreso. El panel la reenvía en cada pedido.",
        "name": ".Tramos.Sesion",
        "in": "cookie"
      }
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Una_cookie_alterada_da_401 [243 ms]
  Passed Con_cuentas_no_crea_otra [274 ms]
  Passed Sin_configuracion_no_hace_nada [192 ms]
  Passed Sin_cuentas_crea_la_primera_y_despues_ya_no [360 ms]
  Passed Una_clave_que_no_cumple_la_politica_no_crea_la_cuenta [191 ms]
  Passed El_documento_declara_la_cookie_y_la_pide_en_cada_operacion_salvo_el_ingreso [102 ms]

Test Run Successful.
Total tests: 12
     Passed: 12
 Total time: 4.6488 Seconds
[rc=0]
$ dotnet test tests/EJ-N3.9.Tramos.Panel.Tests --no-build --filter FullyQualifiedName~IngresoTests --logger console;verbosity=normal
Test run for /rg/Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/tests/EJ-N3.9.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /rg/Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/tests/EJ-N3.9.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
   NUnit3TestExecutor discovered 11 of 11 NUnit test cases using Current Discovery mode, Non-Explicit run
GET / -> 302 http://localhost/ingreso?ReturnUrl=%2F

GET /tramos -> 302 http://localhost/ingreso?ReturnUrl=%2Ftramos

  Passed Con_la_cookie_la_pagina_responde_200 [246 ms]
  Passed Despues_de_ingresar_solo_se_vuelve_a_una_pagina_del_panel("/tramos","/tramos") [< 1 ms]
  Passed Despues_de_ingresar_solo_se_vuelve_a_una_pagina_del_panel("https://otro.sitio/","/") [< 1 ms]
  Passed Despues_de_ingresar_solo_se_vuelve_a_una_pagina_del_panel("//otro.sitio/","/") [< 1 ms]
  Passed Despues_de_ingresar_solo_se_vuelve_a_una_pagina_del_panel(null,"/") [< 1 ms]
  Passed La_pagina_de_ingreso_es_publica_y_trae_el_formulario [111 ms]
  Passed Las_hojas_de_estilo_son_publicas [21 ms]
  Passed Sin_sesion_cada_pagina_manda_a_ingresar("/") [4 ms]
  Passed Sin_sesion_cada_pagina_manda_a_ingresar("/tramos") [< 1 ms]
GET /bacheos -> 302 http://localhost/ingreso?ReturnUrl=%2Fbacheos

GET / con otra clave -> 302 http://localhost/ingreso?ReturnUrl=%2F

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Sin_sesion_cada_pagina_manda_a_ingresar("/bacheos") [< 1 ms]
  Passed Una_cookie_cifrada_con_otras_claves_no_abre_sesion [2 ms]

Test Run Successful.
Total tests: 11
     Passed: 11
 Total time: 1.3218 Seconds
[rc=0]

### 6. Falla provocada: la API sin la línea que cambia la redirección por 401
51,55d50
<     opciones.Events.OnRedirectToLogin = contexto =>
<     {
<         contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;   // no sé quién sos
<         return Task.CompletedTask;
<     };
[rc=1]
$ dotnet test tests/EJ-N3.9.Tramos.WebAPI.Tests --filter FullyQualifiedName~Sin_cookie_la_consulta_responde_401_y_no_redirige --logger console;verbosity=normal -v q
Test run for /rg/Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/tests/EJ-N3.9.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /rg/Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/tests/EJ-N3.9.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
GET /api/tramos?ruta=RN9999, sin cookie -> 401 application/problem+json; charset=utf-8
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-e13cdf5acee5f52021cf44ccf4038ec9-657c7a1dd3ac1352-00"}

NUnit Adapter 5.0.0.0: Test execution complete
  Failed Sin_cookie_la_consulta_responde_401_y_no_redirige [2 s]
  Error Message:
     una API no manda a una página de ingreso
Assert.That(respuesta.Headers.Location, Is.Null)
  Expected: null
  But was:  <http://localhost/Account/Login?ReturnUrl=%2Fapi%2Ftramos%3Fruta%3DRN9999>

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.IngresoTests.Sin_cookie_la_consulta_responde_401_y_no_redirige() in /rg/Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/tests/EJ-N3.9.Tramos.WebAPI.Tests/Api/IngresoTests.cs:line 43
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.IngresoTests.Sin_cookie_la_consulta_responde_401_y_no_redirige() in /rg/Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/tests/EJ-N3.9.Tramos.WebAPI.Tests/Api/IngresoTests.cs:line 43


  Standard Output Messages:
 GET /api/tramos?ruta=RN9999, sin cookie -> 401 application/problem+json; charset=utf-8
 {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-e13cdf5acee5f52021cf44ccf4038ec9-657c7a1dd3ac1352-00"}



Test Run Failed.
Total tests: 1
     Failed: 1
 Total time: 3.5606 Seconds
[rc=1]
$ dotnet build EJ-N3.9-Ingreso-Panel.slnx -v q -nologo

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.19
[rc=0]

### 7. De punta a punta: la API y el panel, con el anillo de claves compartido
$ dotnet ef database drop --force --context TramosDbContext …   (la base de la aplicación, desde cero)
Successfully dropped database 'tramos'.
[rc=0]
$ dotnet ef database update --context TramosDbContext …
Done.
[rc=0]
$ dotnet ef database update --context CuentasDbContext …
Done.
[rc=0]
$ Sesion__DirectorioDeClaves=/tmp/claves AdministradorInicial__Usuario=admin AdministradorInicial__Clave=<tapada> dotnet run --project src/EJ-N3.9.Tramos.WebAPI --urls http://localhost:5071 &
[api: rc=0]
$ Sesion__DirectorioDeClaves=/tmp/claves Api__Direccion=http://localhost:5071/ dotnet run --project src/EJ-N3.9.Tramos.Panel --urls http://localhost:5256 &
[panel: rc=0]

### 7.1 La API, sin cookie
$ curl -s -i http://localhost:5071/api/cuentas/sesion
HTTP/1.1 401 Unauthorized
Content-Type: application/problem+json; charset=utf-8
Date: Wed, 09 Dec 2026 10:49:33 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-fa07496363d622153c2064eae7e4e816-f90a9c947debf9e8-00"}
[rc=0]

### 7.2 El panel, sin cookie
$ curl -s -i http://localhost:5256/
HTTP/1.1 302 Found
Location: http://localhost:5256/ingreso?ReturnUrl=%2F
[rc=0]

### 7.3 La página de ingreso y un ingreso rechazado
$ curl -s -c sesion.txt http://localhost:5256/ingreso?ReturnUrl=%2F   (se guarda la cookie antifalsificación y se lee el token del formulario)
token del formulario: 155 caracteres
$ curl -s -i -b sesion.txt -c sesion.txt -d "__RequestVerificationToken=<token>&usuario=admin&clave=Otra-clave-1&returnUrl=/" http://localhost:5256/cuenta/ingreso
HTTP/1.1 302 Found
Location: /ingreso?estado=rechazado&ReturnUrl=%2F
[rc=0]

### 7.4 El ingreso aceptado
$ curl -s -i -b sesion.txt -c sesion.txt -d "__RequestVerificationToken=<token>&usuario=admin&clave=<la del primer arranque>&returnUrl=/" http://localhost:5256/cuenta/ingreso
HTTP/1.1 302 Found
Location: /
Set-Cookie: .Tramos.Sesion=<tapado>; path=/; samesite=lax; httponly
[rc=0]
cookie de sesión guardada: 624 caracteres

### 7.5 El panel con la cookie: la página y lo que la API le contestó al panel
$ curl -s -i -b sesion.txt http://localhost:5256/
HTTP/1.1 200 OK
Content-Type: text/html; charset=utf-8
<p id="sesion-en-la-api">La API te reconoce como &#xAB;admin&#xBB;.</p>
<div class="user-menu__name">admin</div>
[rc=0]

### 7.6 La API, con la misma cookie
$ curl -s -i --cookie ".Tramos.Sesion=<la del navegador>" http://localhost:5071/api/cuentas/sesion
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Server: Kestrel
Transfer-Encoding: chunked

{"usuario":"admin"}

[rc=0]

### 7.7 Falla provocada: el panel con otro directorio de claves
$ Sesion__DirectorioDeClaves=/tmp/otras-claves … dotnet run --project src/EJ-N3.9.Tramos.Panel --urls http://localhost:5256 &
$ curl -s -i -b sesion.txt http://localhost:5256/
HTTP/1.1 302 Found
Location: http://localhost:5256/ingreso?ReturnUrl=%2F
[rc=0]
$ Sesion__DirectorioDeClaves=/tmp/claves … dotnet run --project src/EJ-N3.9.Tramos.Panel --urls http://localhost:5256 &   (de vuelta)

### 7.8 La salida, y la cookie copiada antes de salir
$ curl -s -b sesion.txt http://localhost:5256/   (el token del formulario de salida, en el menú de usuario)
token del formulario: 198 caracteres
$ curl -s -i -b sesion.txt -c sesion.txt -d "__RequestVerificationToken=<token>" http://localhost:5256/cuenta/salida
HTTP/1.1 302 Found
Location: /ingreso?estado=salida
Set-Cookie: .Tramos.Sesion=; expires=Thu, 01 Jan 1970 00:00:00 GMT; path=/; samesite=lax; httponly
[rc=0]
$ curl -s -i -b sesion.txt http://localhost:5256/
HTTP/1.1 302 Found
Location: http://localhost:5256/ingreso?ReturnUrl=%2F
[rc=0]
$ curl -s -i --cookie ".Tramos.Sesion=<la copiada en 7.4>" http://localhost:5071/api/cuentas/sesion
HTTP/1.1 200 OK
{"usuario":"admin"}

[rc=0]

### 7.9 El registro de la API: el primer arranque
info: Tramos.Cuentas[0]
      Se creó la primera cuenta, «admin».
$ ls /tmp/claves
key-cbd29cc1-0d37-4969-9f0b-0dbb30baf63f.xml
2026-12-09T10:49:42+00:00
```

## 8. Aparte: el reenvío desde el circuito de Blazor

**Qué se quiso ver.** El paso 7.5 mide el reenvío de la cookie en una página que se dibuja en el servidor, dentro del pedido del navegador. Aquí se mide desde el evento de un componente interactivo, con el circuito ya abierto. La página de prueba no queda en el ejemplo: se copió la carpeta, se le sumó este archivo y se corrió la copia.

- **Fecha:** 2026-12-09, de 13:03:33 a 13:03:58 UTC.
- **Imágenes:** las de arriba para la base, la API y el panel; el navegador, `mcr.microsoft.com/playwright:v1.62.1-noble` (Chromium 151.0.7922.34), en la misma red, manejado con el núcleo de Playwright que trae el paquete `Microsoft.Playwright` 1.62.0 de `Directory.Packages.props`.
- **El guion del navegador:** ingresa por `/ingreso` con la cuenta del primer arranque, abre `/sonda-circuito`, espera que el circuito esté abierto y aprieta el botón. Lo hace tres veces: (1) con WebSocket, el transporte por omisión; (1b) en el mismo circuito, después de borrar las cookies del navegador; (2) en un navegador nuevo sin WebSocket (`window.WebSocket = undefined` antes de cargar la página), para que SignalR use otro transporte.

**`src/EJ-N3.9.Tramos.Panel/Components/Pages/SondaCircuito.razor`** (sólo en la copia):

```razor
@page "/sonda-circuito"
@rendermode @(new InteractiveServerRenderMode(prerender: false))
@inject IHttpClientFactory Clientes
@inject IHttpContextAccessor Contexto

<p id="estado">@(listo ? "circuito-abierto" : "")</p>
<button id="llamar" @onclick="Llamar">Llamar a la API</button>
<p id="resultado">@resultado</p>
<p id="contexto">@contexto</p>

@code {
    private bool listo;
    private string resultado = "";
    private string contexto = "";

    protected override void OnAfterRender(bool primera)
    {
        if (primera) { listo = true; StateHasChanged(); }
    }

    private async Task Llamar()
    {
        var http = Contexto.HttpContext;
        contexto = http is null
            ? "HttpContext: null"
            : $"HttpContext: {http.Request.Method} {http.Request.Path}; WebSockets={http.WebSockets.IsWebSocketRequest}; cookie de sesión presente={http.Request.Cookies.ContainsKey(Sesion.Cookie)}";
        try
        {
            var api = Clientes.CreateClient(ApiDeTramos.Nombre);
            using var respuesta = await api.GetAsync("api/cuentas/sesion");
            resultado = respuesta.IsSuccessStatusCode
                ? $"{(int)respuesta.StatusCode} {(await respuesta.Content.ReadFromJsonAsync<SesionResponse>())?.Usuario}"
                : $"{(int)respuesta.StatusCode}";
        }
        catch (Exception e)
        {
            resultado = $"excepción: {e.GetType().Name}: {e.Message}";
        }
    }
}
```

**Lo que imprimió el navegador**, tal cual:

```text
navegador: 151.0.7922.34
1. circuito por WebSocket, con la sesión
  resultado de la API: 200 admin
  HttpContext: GET /_blazor; WebSockets=True; cookie de sesión presente=True
  conexiones WebSocket abiertas: websocket /_blazor
1b. mismo circuito, después de borrar las cookies del navegador
  resultado de la API: 200 admin
  HttpContext: GET /_blazor; WebSockets=True; cookie de sesión presente=True
2. circuito sin WebSocket (window.WebSocket = undefined), con la sesión
  resultado de la API: 401
  HttpContext: null
  pedidos a /_blazor: GET /_blazor/initializers, POST /_blazor/negotiate, GET /_blazor, POST /_blazor
```

**Qué dice.** Con WebSocket, el manejador ve el pedido que abrió el circuito (`GET /_blazor`) y la API reconoce a la persona; pero la cookie es la de ese momento: borrada en el navegador, la API sigue respondiendo 200. Sin WebSocket no hay `HttpContext` y la API responde 401. Por eso el panel llama a la API sólo desde páginas sin `@rendermode` y desde endpoints, como dice el comentario de `ReenvioDeLaSesion`.

## 9. El ingreso con el panel en HTTPS: la cookie con `Secure`

**Qué se quiso ver.** La API arma la cookie en un pedido HTTP por *loopback*, y su `Secure` depende de ese pedido: el `Set-Cookie` del paso 7.4 sale sin `Secure`. El panel ahora se lo pone cuando el navegador llegó por HTTPS (`Cuentas/EndpointsDeSesion.cs`). Antes de ese cambio, con el panel en HTTPS, el ingreso daba `set-cookie: .Tramos.Sesion=…; path=/; samesite=lax; httponly`, sin `Secure`, y el 401 de la API sin cookie no traía `WWW-Authenticate`, como en el paso 7.1.

- **Fecha:** 2026-12-09, de 13:14:51 a 13:14:56 UTC; la carpeta del ejemplo, tal cual, con la API y el panel en el mismo contenedor, como en el paso 7.
- **HTTPS:** el certificado de desarrollo (`dotnet dev-certs https`), sin confiarlo; `curl -k`. El panel, primero con `--urls https://localhost:7256` y después con `--urls http://localhost:5256`.
- **Antes**, en la misma corrida y con la misma carpeta: compilación y pruebas con base de EJ-N3.9, 171 en verde (10, 45, 34, 47 y 35).

```text
### El panel por HTTPS
$ curl -sk -c sesion.txt https://localhost:7256/ingreso?ReturnUrl=%2F
token del formulario: 155 caracteres
$ curl -sk -i -b sesion.txt -c sesion.txt -d "__RequestVerificationToken=<token>&usuario=admin&clave=<la del primer arranque>&returnUrl=/" https://localhost:7256/cuenta/ingreso
HTTP/2 302 
location: /
set-cookie: .Tramos.Sesion=<tapado>; path=/; samesite=lax; httponly; secure
[rc=0]
$ curl -sk -i -b sesion.txt https://localhost:7256/
HTTP/2 200 
<p id="sesion-en-la-api">La API te reconoce como &#xAB;admin&#xBB;.</p></div></div>

### El panel por HTTP
$ curl -sk -c sesion.txt http://localhost:5256/ingreso?ReturnUrl=%2F
token del formulario: 155 caracteres
$ curl -sk -i -b sesion.txt -c sesion.txt -d "__RequestVerificationToken=<token>&usuario=admin&clave=<la del primer arranque>&returnUrl=/" http://localhost:5256/cuenta/ingreso
HTTP/1.1 302 Found
Location: /
Set-Cookie: .Tramos.Sesion=<tapado>; path=/; samesite=lax; httponly
[rc=0]
$ curl -sk -i -b sesion.txt http://localhost:5256/
HTTP/1.1 200 OK
<p id="sesion-en-la-api">La API te reconoce como &#xAB;admin&#xBB;.</p></div></div>
```

**Qué dice.** Por HTTPS la cookie llega con `Secure`, y el panel sigue reenviándola a la API; por HTTP no cambia nada respecto del paso 7.4. Detrás de un proxy que termina el TLS, el panel ve HTTP: ahí `Secure` depende de que reciba el esquema original (SIN VERIFICAR en este ejemplo).

## 10. Las órdenes que provocan y deshacen las fallas de los pasos 6 y 7.7 (2026-12-10, de 06:16:31 a 06:17:28, hora de Argentina)

Los pasos 6 y 7.7 mostraban el cambio y su efecto, pero no cómo se vuelve atrás. Aquí se repiten con todas las órdenes: la que provoca la falla, la que la deshace y la que comprueba que todo volvió a verde.

- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (10.0.403) y `postgis/postgis:18-3.7`, como en «Qué se corrió», la base en su contenedor y el SDK en la red de ese contenedor.
- **Dónde:** sobre una copia de la carpeta (con `global.json`, `Directory.Packages.props` y `.config` de la raíz), con el repositorio montado en sólo lectura; el último paso compara la copia con el original.
- **Paso 6:** antes de borrar, `cp` guarda `Program.cs` en `/tmp`; `sed` borra el bloque del evento, de `opciones.Events.OnRedirectToLogin` hasta su `};`, y el mismo `cp`, al revés, lo deshace. Las líneas son 52 a 56: el comentario del anillo de claves, más arriba, creció una línea desde la primera corrida.
- **Paso 7.7:** no cambia ningún archivo. La falla es arrancar el panel con otro directorio de claves, y se deshace deteniéndolo (`kill` del `dotnet run` guardado en `PANEL`) y arrancándolo con el directorio de la API. Las órdenes `dotnet ef` y `dotnet run` van completas; el ingreso es el de 7.3 y 7.4, con la clave tapada.
- **Ruido que no es del ejemplo:** la compilación da 16 avisos, 0 en la primera corrida. Son de la restauración (`obj/project.assets.json`): `NU1902` por vulnerabilidades conocidas de severidad moderada en `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.12 y `Microsoft.Extensions.Identity.Core` 10.0.12, y `NU1903` por `Microsoft.Extensions.Validation` 10.0.13, que llega a las pruebas por bUnit. En esos archivos hay 8 entradas; la compilación muestra 16 (la cuenta doble no se investigó).

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 10.1 | la falla del paso 6, provocada y deshecha | 1 y 0 | sin el evento, la prueba del 401 en rojo con `Location: http://localhost/Account/Login?…`; después del `cp`, el `diff` da 0 y la prueba, 1 de 1 en verde |
| 10.2 | la falla del paso 7.7, provocada y deshecha | 0 | con `/tmp/otras-claves`, la misma cookie da 302 a `/ingreso`; con el panel otra vez en `/tmp/claves`, 200 y «La API te reconoce como «admin».» |
| 10.3 | la copia, igual al original | 0 | `iguales` |

```text
2026-12-10T09:16:31+00:00
$ dotnet tool restore 2>&1 | tail -n 2

Restore was successful.
[rc=0]

$ dotnet --version
10.0.403
[rc=0]

$ dotnet build EJ-N3.9-Ingreso-Panel.slnx -v q -nologo 2>&1 | tail -n 4
    16 Warning(s)
    0 Error(s)

Time Elapsed 00:00:10.82
[rc=0]

### 6. Falla provocada: la API sin el evento que cambia la redirección por 401
$ cp src/EJ-N3.9.Tramos.WebAPI/Program.cs /tmp/Program.cs.orig
[rc=0]

$ sed -i '/opciones.Events.OnRedirectToLogin/,/};/d' src/EJ-N3.9.Tramos.WebAPI/Program.cs
[rc=0]

$ diff /tmp/Program.cs.orig src/EJ-N3.9.Tramos.WebAPI/Program.cs
52,56d51
<     opciones.Events.OnRedirectToLogin = contexto =>
<     {
<         contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;   // no sé quién sos
<         return Task.CompletedTask;
<     };
[rc=1]

$ dotnet test tests/EJ-N3.9.Tramos.WebAPI.Tests --filter FullyQualifiedName~Sin_cookie_la_consulta_responde_401_y_no_redirige 2>&1 | grep -E '^\s+Failed |Expected|But was|Failed!|Passed!|^\s+(Total|Passed|Failed)'
  Failed Sin_cookie_la_consulta_responde_401_y_no_redirige [1 s]
  Expected: null
  But was:  <http://localhost/Account/Login?ReturnUrl=%2Fapi%2Ftramos%3Fruta%3DRN9999>
Failed!  - Failed:     1, Passed:     0, Skipped:     0, Total:     1, Duration: 1 s - Tramos.WebAPI.Tests.dll (net10.0)
[rc=1]

(se deshace)
$ cp /tmp/Program.cs.orig src/EJ-N3.9.Tramos.WebAPI/Program.cs
[rc=0]

$ diff /tmp/Program.cs.orig src/EJ-N3.9.Tramos.WebAPI/Program.cs
[rc=0]

$ dotnet test tests/EJ-N3.9.Tramos.WebAPI.Tests --filter FullyQualifiedName~Sin_cookie_la_consulta_responde_401_y_no_redirige 2>&1 | grep -E '^\s+Failed |Failed!|Passed!|^\s+(Total|Passed|Failed)'
Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 1 s - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

### 7. La API y el panel, con el anillo de claves compartido
$ dotnet ef database drop --force --context TramosDbContext --project src/EJ-N3.9.Tramos.Infrastructure --startup-project src/EJ-N3.9.Tramos.WebAPI 2>&1 | tail -n 1
Database 'tramos' did not exist, no action was taken.
[rc=0]

$ dotnet ef database update --context TramosDbContext --project src/EJ-N3.9.Tramos.Infrastructure --startup-project src/EJ-N3.9.Tramos.WebAPI 2>&1 | tail -n 1
Done.
[rc=0]

$ dotnet ef database update --context CuentasDbContext --project src/EJ-N3.9.Tramos.Infrastructure --startup-project src/EJ-N3.9.Tramos.WebAPI 2>&1 | tail -n 1
Done.
[rc=0]

$ ASPNETCORE_ENVIRONMENT=Development Sesion__DirectorioDeClaves=/tmp/claves AdministradorInicial__Usuario=admin AdministradorInicial__Clave='<tapada>' dotnet run --project src/EJ-N3.9.Tramos.WebAPI --no-launch-profile --urls http://localhost:5071 &
(responde a los 5 s)
$ ASPNETCORE_ENVIRONMENT=Development Sesion__DirectorioDeClaves=/tmp/claves Api__Direccion=http://localhost:5071/ dotnet run --project src/EJ-N3.9.Tramos.Panel --no-launch-profile --urls http://localhost:5256 &
$ PANEL=$!
(responde a los 4 s)
### el ingreso (como en 7.3 y 7.4)
$ curl -s -c sesion.txt http://localhost:5256/ingreso?ReturnUrl=%2F   (token del formulario: 155 caracteres)
$ curl -s -i -b sesion.txt -c sesion.txt -d "__RequestVerificationToken=<token>&usuario=admin&clave=<la del primer arranque>&returnUrl=/" http://localhost:5256/cuenta/ingreso
HTTP/1.1 302 Found
Location: /
Set-Cookie: .Tramos.Sesion=<tapado>; path=/; samesite=lax; httponly
[rc=0]
$ curl -s -i -b sesion.txt http://localhost:5256/ | grep -E '^HTTP|^Location|sesion-en-la-api'
HTTP/1.1 200 OK
        <p id="sesion-en-la-api">La API te reconoce como &#xAB;admin&#xBB;.</p></div></div>
[rc=0]

### 7.7 Falla provocada: el panel con otro directorio de claves
$ kill $PANEL
(el panel dejó de responder a los 1 s)
$ ASPNETCORE_ENVIRONMENT=Development Sesion__DirectorioDeClaves=/tmp/otras-claves Api__Direccion=http://localhost:5071/ dotnet run --project src/EJ-N3.9.Tramos.Panel --no-launch-profile --urls http://localhost:5256 &
$ PANEL=$!
(responde a los 4 s)
$ curl -s -i -b sesion.txt http://localhost:5256/ | grep -E '^HTTP|^Location|sesion-en-la-api'
HTTP/1.1 302 Found
Location: http://localhost:5256/ingreso?ReturnUrl=%2F
[rc=0]

(se deshace)
$ kill $PANEL
(el panel dejó de responder a los 1 s)
$ ASPNETCORE_ENVIRONMENT=Development Sesion__DirectorioDeClaves=/tmp/claves Api__Direccion=http://localhost:5071/ dotnet run --project src/EJ-N3.9.Tramos.Panel --no-launch-profile --urls http://localhost:5256 &
$ PANEL=$!
(responde a los 4 s)
$ curl -s -i -b sesion.txt http://localhost:5256/ | grep -E '^HTTP|^Location|sesion-en-la-api'
HTTP/1.1 200 OK
        <p id="sesion-en-la-api">La API te reconoce como &#xAB;admin&#xBB;.</p></div></div>
[rc=0]

$ ls /tmp/claves /tmp/otras-claves
/tmp/claves:
key-071b2b9a-44ef-4733-9828-6aa8edf37d94.xml

/tmp/otras-claves:
key-13b9d614-b7ba-4194-91c6-dce8328979a3.xml
[rc=0]

$ kill $PANEL
(el panel dejó de responder a los 1 s)
$ diff -r -q --exclude=bin --exclude=obj /rg/Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel . -x sesion.txt && echo iguales
iguales
[rc=0]

2026-12-10T09:17:28+00:00
```

