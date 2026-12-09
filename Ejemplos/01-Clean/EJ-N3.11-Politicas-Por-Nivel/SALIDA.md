# EJ-N3.11 · Salida

Los niveles 1 y 2 como políticas sobre la carpeta completa: EJ-N3.9 (el ingreso con la cookie de la plataforma) más los niveles como roles de Identity, las políticas `Lectura` y `AltaYModificacion`, la política de respaldo y el 403.

## Qué se corrió

- **Fecha:** 2026-12-09, de 08:20:45 a 08:22:37 (hora de Argentina; 11:20:45 a 11:22:37 UTC, como la muestra el contenedor).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (la salida de `dotnet --version` dice `10.0.403`) y `postgis/postgis:18-3.7`, la misma de EJ-N3.9. Su digest no se midió en esta corrida: SIN VERIFICAR.
- **Paquetes:** ninguno nuevo. Los roles de Identity (`AddRoles<IdentityRole>()`), las políticas y `IAuthorizationService` vienen con el framework y con `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.12, que ya estaba.
- **Ninguna migración nueva:** las tablas de roles (`AspNetRoles`, `AspNetUserRoles`) ya venían en la migración `Cuentas` de EJ-N3.9; el paso 2 lo comprueba.
- **Contenedores**, como en EJ-N3.9: la base y el SDK en la misma red, el SDK abierto en esta carpeta:

```bash
docker run -d --rm --name ej-n3-11-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

docker run --rm -it --network container:ej-n3-11-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

dotnet tool restore      # dotnet ef, la versión del .config de la raíz
docker stop ej-n3-11-pg  # al terminar
```

- **Las bases:** las de EJ-N3.9. Cada prueba con base borra su base, aplica las migraciones del caso y la de las cuentas, siembra el conjunto de ejemplo, crea los roles de los niveles y dos cuentas con claves inventadas en la corrida: `operador`, de nivel 2 (Carga), y `consulta`, de nivel 1 (Consulta). El cliente de las pruebas ingresa con `operador`; las de la matriz ingresan con la cuenta de cada columna.
- **De punta a punta** (paso 10): la API sola, en `localhost:5071`, con `ASPNETCORE_ENVIRONMENT=Development`, `--no-launch-profile` y `curl`. El primer arranque crea `admin` (nivel 4) y, por estar en Development, las cuentas de ejemplo `consulta` (nivel 1) y `carga` (nivel 2). Las claves se inventaron en la corrida y se guardaron fuera del repositorio. La base de la aplicación se migra vacía, sin el conjunto de ejemplo: por eso el alta aceptada por la autorización termina en el 422 del caso de uso («La ruta RN9999 no existe»). El 201 está medido en las pruebas con base (pasos 4 y 5).
- **Lo tapado:** las claves y el valor de cada cookie de sesión.
- **Las fallas provocadas** cambian el código con `sed`; el `diff` muestra el cambio y `cp` lo deshace (`cmp` lo confirma, rc 0). Paso 6: se borra la línea `[Authorize(Policy = Politicas.AltaYModificacion)]` del alta. Paso 7: se borra la línea `.SetFallbackPolicy(…)` de `Program.cs`. Paso 8: se pasa `app.UseAuthentication();` después de `app.UseAuthorization();`.
- **Del registro de la API** (paso 10.5) se muestran las líneas de las cuentas, los avisos y el arranque; el registro completo trae además cada orden SQL que EF Core escribe en Development.
- **Las líneas `$`** muestran cada orden sin las comillas; en el paso 10, las órdenes `dotnet ef` van resumidas.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | compilación de la solución (11 proyectos) | 0 | 0 avisos, 0 errores |
| 2 | `has-pending-model-changes`, con `--context` para cada contexto | 0 y 0 | ningún cambio sin migrar en `TramosDbContext` ni en `CuentasDbContext` |
| 3 | pruebas sin base | 0 | 126 en verde y 65 ignoradas (las de base): 10 de Application, 45 de Domain, 17 de Infrastructure, 47 del panel y 7 de la API |
| 4 | pruebas con base | 0 | 191 en verde: 10, 45, 34, 47 y 55 |
| 5 | lo que imprimen las pruebas de la matriz (14), del seguro por defecto (3), del primer administrador (6) y del documento (2) | 0 | 25 de 25. La matriz: consultar un tramo y los tramos de una ruta, 200, 200 y 401; dar de alta un tramo, 403 (nivel 1), 201 (nivel 2) y 401 (sin identificar), y sólo el 201 escribe. El 403 sale en `application/problem+json`, sin `Location`. Con un cuerpo inválido, el nivel 1 recibe 403 y el nivel 2, su 422 o su 400. La política de respaldo: `DenyAnonymousAuthorizationRequirement`; los públicos a propósito: `GET /capas`, `GET /openapi/{documentName}.json` y `POST /api/cuentas/ingreso`. `admin` tiene el rol `Administrador` y da de alta (201). El documento declara el 403 en `POST /api/tramos` y no en `GET /api/cuentas/sesion` |
| 6 | **falla provocada:** el alta sin su política de nivel | **1** | 4 de 6 en rojo: el nivel 1 **da de alta** (201, y el tramo queda escrito); con un cuerpo inválido, el nivel 1 llega a la validación y recibe 422, 422 y 400 en lugar de 403 |
| 7 | **falla provocada:** sin política de respaldo | **1** | 2 de 3 en rojo: `FallbackPolicy` es `null`, y `GET /api/cuentas/sesion`, que nadie marcó, **responde 200** a quien no se identificó, con `{"usuario":null}`. La lista de públicos a propósito sigue en verde: los metadatos no cambiaron |
| 8 | **falla provocada:** la autorización antes que la autenticación | **1** | 10 de 14 en rojo: todo lo que pide política responde **401**, aun a las cuentas con nivel (el nivel 2 no da de alta, el nivel 1 recibe 401 y no 403, y las consultas dan 401). Las 4 en verde son las tres de quien no se identificó, que esperan 401, y la del formato del rechazo |
| 9 | estado final | 0 | los dos archivos, iguales al original (`cmp`); compila |
| 10.1 | la API, sin identificar | 0 | la consulta y el alta, 401 |
| 10.2 | `consulta` (nivel 1) | 0 | ingreso 204 con la cookie; la sesión, `{"usuario":"consulta"}`; la consulta, 200; el alta, **403** |
| 10.3 | `carga` (nivel 2) | 0 | ingreso 204; la consulta, 200; el alta pasa la autorización y llega al caso de uso: 422, «La ruta RN9999 no existe.» (la base de la aplicación está vacía) |
| 10.4 | `admin` (nivel 4) | 0 | lo mismo que `carga`: 200 y 422 |
| 10.5 | el registro de la API | — | «Se creó la primera cuenta, «admin», con el nivel Administrador.» y una línea por cada cuenta de ejemplo |

## Lo que sirve a quien escribe

- **401 frente a 403, medido entero.** El 401 es «no sé quién sos» (sin cookie); el 403, «sé quién sos y tu nivel no alcanza» (la cuenta de nivel 1 en el alta). Los dos salen en ProblemDetails y sin redirección: los eventos de la cookie de EJ-N3.9 sirven también para el 403.
- **Dos `[Authorize]` se suman.** El controlador pide `Lectura` y el alta pide además `AltaYModificacion`: una acción tiene que cumplir los dos. Los niveles acumulativos no se resuelven dándole dos roles a una cuenta: cada política lista los roles que la cumplen.
- **La autorización corre antes que la validación** (paso 5, medido): al nivel 1 se le responde 403 sin mirar el cuerpo. Una ruta inexistente o un código fuera del diccionario dan 422 sólo a quien tiene permiso: la autorización no es validación de negocio. Sin la política del alta (paso 6), el mismo pedido del nivel 1 llega al caso de uso.
- **Sin la política del alta, nada avisa** (paso 6): compila, arranca y el nivel 1 escribe. Es el «muestra acciones deshabilitadas que igual se ejecutan» del sistema anterior, del lado del servidor. Lo detecta sólo la prueba de la celda del 403.
- **Sin la política de respaldo, la falla abre** (paso 7): un endpoint que nadie marcó responde a cualquiera. **Con la autorización antes que la autenticación, la falla cierra** (paso 8): todo lo que pide política da 401, y desaparece el 403. Es el tercer caso de EJ-N1.22, con identidad de verdad.
- **Development no avisa ninguna de las tres:** las tres compilan con 0 errores.
- **El registro no dice los 403:** la categoría `Microsoft.AspNetCore` está en `Warning` en `appsettings.json`, y los rechazos de la autorización no aparecen.
- **El panel recibe el rol en la cookie** (el ingreso lo emite la API), pero todavía no lo usa: el «sin permiso» del panel y la vista por nivel son de EJ-N4.12. El tercer criterio de HC-7 (el nivel 1 en el panel recibe la misma negativa) no se midió aquí: el panel de esta cadena todavía no tiene alta.
- El ruido que no es del ejemplo: los avisos de Data Protection en las pruebas que no configuran el directorio de claves.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera línea es la hora de inicio, y la última, la de fin.

```text
2026-12-09T11:20:45+00:00
$ dotnet --version
10.0.403
[rc=0]

### 1. Compilación
$ dotnet build EJ-N3.11-Politicas-Por-Nivel.slnx -v q -nologo

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:16.59
[rc=0]

### 2. Ningún cambio del modelo sin migrar, en los dos contextos
$ dotnet ef migrations has-pending-model-changes --context TramosDbContext --project src/EJ-N3.11.Tramos.Infrastructure --startup-project src/EJ-N3.11.Tramos.WebAPI --no-build
No changes have been made to the model since the last migration.
[rc=0]
$ dotnet ef migrations has-pending-model-changes --context CuentasDbContext --project src/EJ-N3.11.Tramos.Infrastructure --startup-project src/EJ-N3.11.Tramos.WebAPI --no-build
No changes have been made to the model since the last migration.
[rc=0]

### 3. Pruebas sin base
$ dotnet test EJ-N3.11-Politicas-Por-Nivel.slnx --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 38 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)

Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 25 ms - Tramos.Domain.Tests.dll (net10.0)
A total of 1 test files matched the specified pattern.
Test run for /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Skipped Contraste_leida_con_seguimiento_el_mismo_cambio_sale_en_un_UPDATE [19 ms]
  Skipped El_alta_con_el_caso_de_uso_pregunta_por_la_ruta_y_por_el_codigo_y_confirma_un_INSERT [20 ms]
  Skipped El_alta_con_una_ruta_que_no_existe_se_rechaza_sin_escribir [20 ms]
  Skipped Falla_las_rutas_leidas_sin_seguimiento_no_se_guardan_si_cambian [20 ms]
  Skipped Falla_sin_migrar_la_base_vacia_no_tiene_tablas_y_el_primer_INSERT_da_42P01 [20 ms]
  Skipped Falla_una_superficie_fuera_del_catalogo_escrita_por_SQL_la_rechaza_la_base_con_23514 [20 ms]
  Skipped Migrar_crea_la_base_le_aplica_Inicial_y_Bacheos_y_una_segunda_vez_no_aplica_nada [20 ms]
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
Test run for /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    47, Skipped:     0, Total:    47, Duration: 1 s - Tramos.Panel.Tests.dll (net10.0)
  Skipped Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200 [15 ms]
  Skipped Destino_menor_que_el_origen_422_lo_rechaza_el_dominio [15 ms]
  Skipped El_mismo_codigo_otra_vez_422_lo_rechaza_el_caso_de_uso [15 ms]
  Skipped Falta_un_dato_400_sin_llegar_a_la_accion [15 ms]
  Skipped La_ruta_de_la_consulta_se_busca_en_mayusculas_y_sin_espacios("rn9999") [16 ms]
  Skipped La_ruta_de_la_consulta_se_busca_en_mayusculas_y_sin_espacios("%20RN9999%20") [16 ms]
  Skipped Mas_de_tres_decimales_422_lo_rechaza_el_dominio_sin_escribir [16 ms]
  Skipped Sin_codigo_422_lo_rechaza_el_caso_de_uso("{\"codigo\":\"\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [16 ms]
  Skipped Sin_codigo_422_lo_rechaza_el_caso_de_uso("{\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [16 ms]
  Skipped Un_codigo_con_otro_formato_422_lo_rechaza_el_dominio [16 ms]
  Skipped Un_cuerpo_que_no_es_JSON_400 [16 ms]
  Skipped Un_id_que_no_existe_404 [16 ms]
  Skipped Un_verbo_que_el_controlador_no_tiene_405 [16 ms]
  Skipped Una_progresiva_fuera_de_rango_422_lo_rechaza_el_dominio_sin_escribir [16 ms]
  Skipped Una_ruta_que_no_existe_422_lo_rechaza_el_caso_de_uso_sin_escribir [16 ms]
  Skipped Una_superficie_fuera_del_catalogo_400("Ripio") [16 ms]
  Skipped Una_superficie_fuera_del_catalogo_400("pavimentada") [16 ms]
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
  Skipped Consultar_los_tramos_de_una_ruta(Nivel1,200) [< 1 ms]
  Skipped Consultar_los_tramos_de_una_ruta(Nivel2,200) [< 1 ms]
  Skipped Consultar_los_tramos_de_una_ruta(SinIdentificar,401) [< 1 ms]
  Skipped Consultar_un_tramo(Nivel1,200) [< 1 ms]
  Skipped Consultar_un_tramo(Nivel2,200) [< 1 ms]
  Skipped Consultar_un_tramo(SinIdentificar,401) [< 1 ms]
  Skipped Dar_de_alta_un_tramo(Nivel1,403) [< 1 ms]
  Skipped Dar_de_alta_un_tramo(Nivel2,201) [< 1 ms]
  Skipped Dar_de_alta_un_tramo(SinIdentificar,401) [< 1 ms]
  Skipped El_403_es_un_ProblemDetails_sin_redireccion [< 1 ms]
  Skipped La_autorizacion_va_antes_que_la_validacion(ruta que no existe) [< 1 ms]
  Skipped La_autorizacion_va_antes_que_la_validacion(código fuera del diccionario) [< 1 ms]
  Skipped La_autorizacion_va_antes_que_la_validacion(falta un dato) [< 1 ms]
  Skipped La_sesion_no_pide_nivel_la_cubre_la_politica_de_respaldo [< 1 ms]
  Skipped Con_cuentas_no_crea_otra [< 1 ms]
  Skipped La_primera_cuenta_tiene_el_nivel_4_y_como_es_acumulativo_da_de_alta [< 1 ms]
  Skipped Las_cuentas_de_ejemplo_se_crean_con_su_nivel_y_una_sola_vez [< 1 ms]
  Skipped Sin_configuracion_no_hace_nada [< 1 ms]
  Skipped Sin_cuentas_crea_la_primera_y_despues_ya_no [< 1 ms]
  Skipped Una_clave_que_no_cumple_la_politica_no_crea_la_cuenta [< 1 ms]

Passed!  - Failed:     0, Passed:     7, Skipped:    48, Total:    55, Duration: 647 ms - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

### 4. Pruebas con base
$ export ConnectionStrings__TramosPruebas="Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias"
$ dotnet test EJ-N3.11-Politicas-Por-Nivel.slnx --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 39 ms - Tramos.Domain.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 65 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    47, Skipped:     0, Total:    47, Duration: 1 s - Tramos.Panel.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    34, Skipped:     0, Total:    34, Duration: 4 s - Tramos.Infrastructure.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    55, Skipped:     0, Total:    55, Duration: 16 s - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

### 5. Lo que imprimen las pruebas de la matriz, del seguro por defecto, del primer administrador y del documento
$ dotnet test tests/EJ-N3.11.Tramos.WebAPI.Tests --no-build --filter FullyQualifiedName~MatrizNivelPorOperacionTests|FullyQualifiedName~SeguroPorDefectoTests|FullyQualifiedName~PrimerAdministradorTests|FullyQualifiedName~DocumentoDeLaSesionTests --logger console;verbosity=normal
Test run for /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 25 of 25 NUnit test cases using Current Discovery mode, Non-Explicit run
# Consultar los tramos de una ruta · Nivel1
> GET /api/tramos?ruta=RN9999
< 200 OK
< Content-Type: application/json; charset=utf-8
< [{"id":"4bdcc85b-01cc-426d-8f19-0f5fd711132d","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"fede5cb1-d209-4207-bb83-467463c53e88","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}]


# Consultar los tramos de una ruta · Nivel2
> GET /api/tramos?ruta=RN9999
< 200 OK
< Content-Type: application/json; charset=utf-8
< [{"id":"e2d74043-0d95-4702-8e1a-0631898e3e21","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"a9a5cce9-6776-4825-ad9a-946cacd3d375","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}]


# Consultar los tramos de una ruta · SinIdentificar
> GET /api/tramos?ruta=RN9999
< 401 Unauthorized
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-92d7f4a9439683d5b0eab57a230a0b23-e1c9ca42502569ee-00"}


  Passed Consultar_los_tramos_de_una_ruta(Nivel1,200) [1 s]
  Passed Consultar_los_tramos_de_una_ruta(Nivel2,200) [410 ms]
  Passed Consultar_los_tramos_de_una_ruta(SinIdentificar,401) [294 ms]
# Consultar un tramo · Nivel1
> GET /api/tramos/f231ef40-99b6-4ed5-9fbb-6cd478427a1c
< 200 OK
< Content-Type: application/json; charset=utf-8
< {"id":"f231ef40-99b6-4ed5-9fbb-6cd478427a1c","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500}


# Consultar un tramo · Nivel2
> GET /api/tramos/539793ba-2ec5-4bdb-ab1b-01de491e7d7f
< 200 OK
< Content-Type: application/json; charset=utf-8
< {"id":"539793ba-2ec5-4bdb-ab1b-01de491e7d7f","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500}


# Consultar un tramo · SinIdentificar
> GET /api/tramos/4c64145d-dda5-462d-ab50-5030d3a1dab7
< 401 Unauthorized
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-bf4d5b77746b090460149a75987ebbc0-070979a26dabc853-00"}


# Dar de alta un tramo · Nivel1
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 403 Forbidden
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-82d7b5e473a9714c4333b08a682a8120-b2864c87334de593-00"}


  Passed Consultar_un_tramo(Nivel1,200) [343 ms]
  Passed Consultar_un_tramo(Nivel2,200) [370 ms]
  Passed Consultar_un_tramo(SinIdentificar,401) [251 ms]
  Passed Dar_de_alta_un_tramo(Nivel1,403) [340 ms]
# Dar de alta un tramo · Nivel2
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 201 Created
< Location: http://localhost/api/tramos/cfc0ba10-90d6-4808-82bc-4db94d264e78


# Dar de alta un tramo · SinIdentificar
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 401 Unauthorized
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-6d0b096ebb2d6998d8c2a20dc3a59f4a-0c6027d2000ca20c-00"}


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 403 Forbidden
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-b175eef1a8ce9e0d73d9069d08d38269-a312202f3f894202-00"}


# Nivel1
> POST /api/tramos
> {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 403 Forbidden
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-646f33125b7a96dde54d05e46299c7fa-82bc6c0f15ba33cf-00"}

# Nivel2
> POST /api/tramos
> {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La ruta RN1234 no existe.","traceId":"00-d07fc85873a531e535788d2a6ee5ad85-818466b4aed60fbc-00"}


# Nivel1
> POST /api/tramos
> {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 403 Forbidden
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-f0d349bc89c9d165c1f33f154fa797f9-947e749a88002664-00"}

# Nivel2
> POST /api/tramos
> {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).","traceId":"00-27ab8a487b03385073818d4125f68128-2a52eec305358d16-00"}


  Passed Dar_de_alta_un_tramo(Nivel2,201) [328 ms]
  Passed Dar_de_alta_un_tramo(SinIdentificar,401) [267 ms]
  Passed El_403_es_un_ProblemDetails_sin_redireccion [284 ms]
  Passed La_autorizacion_va_antes_que_la_validacion(ruta que no existe) [411 ms]
  Passed La_autorizacion_va_antes_que_la_validacion(código fuera del diccionario) [375 ms]
# Nivel1
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
< 403 Forbidden
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-91d33e00217ee8979534e00a0d77993d-8ecf5295d1b2d57f-00"}

# Nivel2
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ProgresivaDestinoKm":["The ProgresivaDestinoKm field is required."]},"traceId":"00-74f71c4144c208353004977c6b87a01b-aa7a566fce23a34d-00"}


> GET /api/cuentas/sesion
< 200 OK
< Content-Type: application/json; charset=utf-8
< {"usuario":"consulta"}


roles de «admin»: Administrador
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 201 Created
< Location: http://localhost/api/tramos/6169ce7e-31a9-4a2a-b670-e27194b5a96a


  Passed La_autorizacion_va_antes_que_la_validacion(falta un dato) [403 ms]
  Passed La_sesion_no_pide_nivel_la_cubre_la_politica_de_respaldo [270 ms]
  Passed Con_cuentas_no_crea_otra [285 ms]
  Passed La_primera_cuenta_tiene_el_nivel_4_y_como_es_acumulativo_da_de_alta [351 ms]
«consulta»: Consulta
«carga»: Carga

No se pudo crear la cuenta «admin»: Passwords must be at least 6 characters. Passwords must have at least one non alphanumeric character. Passwords must have at least one digit ('0'-'9'). Passwords must have at least one uppercase ('A'-'Z').

warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://*:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/src/EJ-N3.11.Tramos.WebAPI
POST /api/tramos, 403: {
            "description": "Identificado, sin permiso: el nivel de la cuenta no cumple Lectura y AltaYModificacion."
          }
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...

warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://*:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/src/EJ-N3.11.Tramos.WebAPI
securitySchemes.Sesion: {
        "type": "apiKey",
        "description": "La cookie de sesión que emite POST /api/cuentas/ingreso. El panel la reenvía en cada pedido.",
        "name": ".Tramos.Sesion",
        "in": "cookie"
      }
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...

warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://*:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/src/EJ-N3.11.Tramos.WebAPI
GET /api/cuentas/sesion          sin marcar: la política de respaldo
GET /api/tramos                  Lectura
GET /api/tramos/{id:guid}        Lectura
GET /capas                       público, a propósito
GET /openapi/{documentName}.json público, a propósito
POST /api/cuentas/ingreso        público, a propósito
POST /api/cuentas/salida         sin marcar: la política de respaldo
POST /api/tramos                 Lectura + AltaYModificacion
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...

warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://*:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/src/EJ-N3.11.Tramos.WebAPI
FallbackPolicy: DenyAnonymousAuthorizationRequirement
DefaultPolicy:  DenyAnonymousAuthorizationRequirement
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...

warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://*:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/src/EJ-N3.11.Tramos.WebAPI
GET /api/cuentas/sesion, sin cookie -> 401
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-830ab421d26374b7015e2100678f1dc7-322af8b9e7b544f3-00"}
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Las_cuentas_de_ejemplo_se_crean_con_su_nivel_y_una_sola_vez [319 ms]
  Passed Sin_configuracion_no_hace_nada [231 ms]
  Passed Sin_cuentas_crea_la_primera_y_despues_ya_no [347 ms]
  Passed Una_clave_que_no_cumple_la_politica_no_crea_la_cuenta [294 ms]
  Passed El_documento_declara_el_403_en_las_operaciones_con_politica_de_nivel [348 ms]
  Passed El_documento_declara_la_cookie_y_la_pide_en_cada_operacion_salvo_el_ingreso [17 ms]
  Passed Cada_endpoint_publico_lo_es_a_proposito [22 ms]
  Passed La_politica_de_respaldo_pide_usuario_identificado [21 ms]
  Passed Un_endpoint_que_nadie_marco_responde_401_sin_cookie [14 ms]

Test Run Successful.
Total tests: 25
     Passed: 25
 Total time: 9.3640 Seconds
[rc=0]

### 6. Falla provocada: el alta sin su política de nivel
$ sed -i /\[Authorize(Policy = Politicas.AltaYModificacion)\]/d src/EJ-N3.11.Tramos.WebAPI/Controllers/TramosController.cs
[rc=0]
$ diff /tmp/TramosController.cs.original src/EJ-N3.11.Tramos.WebAPI/Controllers/TramosController.cs
39d38
<     [Authorize(Policy = Politicas.AltaYModificacion)]
[rc=1]
$ dotnet test tests/EJ-N3.11.Tramos.WebAPI.Tests --filter FullyQualifiedName~Dar_de_alta_un_tramo|FullyQualifiedName~La_autorizacion_va_antes_que_la_validacion --logger console;verbosity=normal -v q
Test run for /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 6 of 6 NUnit test cases using Current Discovery mode, Non-Explicit run
# Dar de alta un tramo · Nivel1
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 201 Created
< Location: http://localhost/api/tramos/82c91d03-a38b-4dd1-b896-3676c98e21e1


  Failed Dar_de_alta_un_tramo(Nivel1,403) [2 s]
  Error Message:
     Assert.That((int)estado, Is.EqualTo(esperado))
  Expected: 403
  But was:  201

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.MatrizNivelPorOperacionTests.Dar_de_alta_un_tramo(Quien quien, Int32 esperado) in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs:line 75
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.MatrizNivelPorOperacionTests.Dar_de_alta_un_tramo(Quien quien, Int32 esperado) in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs:line 75


  Standard Output Messages:
 # Dar de alta un tramo · Nivel1
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 201 Created
 < Location: http://localhost/api/tramos/82c91d03-a38b-4dd1-b896-3676c98e21e1
 


# Dar de alta un tramo · Nivel2
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 201 Created
< Location: http://localhost/api/tramos/8a4673a4-0777-4cee-b35d-40fed19cdeb5


# Dar de alta un tramo · SinIdentificar
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 401 Unauthorized
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-c2a790a2cfb41d38fa8ee7296979295b-936ae5a91a9666e1-00"}


# Nivel1
> POST /api/tramos
> {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La ruta RN1234 no existe.","traceId":"00-6ebe0fec9f4aabaa7a4e3622bc7b89af-1bd17e55532f3c3b-00"}

# Nivel2
> POST /api/tramos
> {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La ruta RN1234 no existe.","traceId":"00-6214afb7614bd5525b9a6f0e40efb980-186e867809cfde7a-00"}


# Nivel1
> POST /api/tramos
> {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).","traceId":"00-269b2b1422f737fe1cbf1f4fe509e51f-8b87d9b4fc0cf661-00"}

# Nivel2
> POST /api/tramos
> {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).","traceId":"00-825a2094749919cf4aa9e3a87444388e-c6d69924e234148f-00"}


  Passed Dar_de_alta_un_tramo(Nivel2,201) [340 ms]
  Passed Dar_de_alta_un_tramo(SinIdentificar,401) [290 ms]
  Failed La_autorizacion_va_antes_que_la_validacion(ruta que no existe) [374 ms]
  Error Message:
     Assert.That((int)estado1, Is.EqualTo(403))
  Expected: 403
  But was:  422

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.MatrizNivelPorOperacionTests.La_autorizacion_va_antes_que_la_validacion(String cuerpo, Int32 delNivel2) in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs:line 109
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.MatrizNivelPorOperacionTests.La_autorizacion_va_antes_que_la_validacion(String cuerpo, Int32 delNivel2) in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs:line 109


  Standard Output Messages:
 # Nivel1
 > POST /api/tramos
 > {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La ruta RN1234 no existe.","traceId":"00-6ebe0fec9f4aabaa7a4e3622bc7b89af-1bd17e55532f3c3b-00"}
 
 # Nivel2
 > POST /api/tramos
 > {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La ruta RN1234 no existe.","traceId":"00-6214afb7614bd5525b9a6f0e40efb980-186e867809cfde7a-00"}
 


  Failed La_autorizacion_va_antes_que_la_validacion(código fuera del diccionario) [413 ms]
  Error Message:
     Assert.That((int)estado1, Is.EqualTo(403))
  Expected: 403
  But was:  422

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.MatrizNivelPorOperacionTests.La_autorizacion_va_antes_que_la_validacion(String cuerpo, Int32 delNivel2) in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs:line 109
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.MatrizNivelPorOperacionTests.La_autorizacion_va_antes_que_la_validacion(String cuerpo, Int32 delNivel2) in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs:line 109


  Standard Output Messages:
 # Nivel1
 > POST /api/tramos
 > {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).","traceId":"00-269b2b1422f737fe1cbf1f4fe509e51f-8b87d9b4fc0cf661-00"}
 
 # Nivel2
 > POST /api/tramos
 > {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).","traceId":"00-825a2094749919cf4aa9e3a87444388e-c6d69924e234148f-00"}
 


# Nivel1
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ProgresivaDestinoKm":["The ProgresivaDestinoKm field is required."]},"traceId":"00-0aa07ec79f62037d6776c4b8f5b14e50-0df589c66549ef22-00"}

# Nivel2
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ProgresivaDestinoKm":["The ProgresivaDestinoKm field is required."]},"traceId":"00-20e4008b4e7e9482ef69502713b002f8-0c4c59d340eeffd7-00"}


NUnit Adapter 5.0.0.0: Test execution complete
  Failed La_autorizacion_va_antes_que_la_validacion(falta un dato) [409 ms]
  Error Message:
     Assert.That((int)estado1, Is.EqualTo(403))
  Expected: 403
  But was:  400

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.MatrizNivelPorOperacionTests.La_autorizacion_va_antes_que_la_validacion(String cuerpo, Int32 delNivel2) in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs:line 109
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.MatrizNivelPorOperacionTests.La_autorizacion_va_antes_que_la_validacion(String cuerpo, Int32 delNivel2) in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs:line 109


  Standard Output Messages:
 # Nivel1
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ProgresivaDestinoKm":["The ProgresivaDestinoKm field is required."]},"traceId":"00-0aa07ec79f62037d6776c4b8f5b14e50-0df589c66549ef22-00"}
 
 # Nivel2
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ProgresivaDestinoKm":["The ProgresivaDestinoKm field is required."]},"traceId":"00-20e4008b4e7e9482ef69502713b002f8-0c4c59d340eeffd7-00"}
 



Test Run Failed.
Total tests: 6
     Passed: 2
     Failed: 4
 Total time: 5.3075 Seconds
[rc=1]
$ cp /tmp/TramosController.cs.original src/EJ-N3.11.Tramos.WebAPI/Controllers/TramosController.cs
[rc=0]
$ cmp /tmp/TramosController.cs.original src/EJ-N3.11.Tramos.WebAPI/Controllers/TramosController.cs
[rc=0]

### 7. Falla provocada: sin política de respaldo
$ sed -i /\.SetFallbackPolicy(/d src/EJ-N3.11.Tramos.WebAPI/Program.cs
[rc=0]
$ diff /tmp/Program.cs.original src/EJ-N3.11.Tramos.WebAPI/Program.cs
70d69
<     .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
[rc=1]
$ dotnet test tests/EJ-N3.11.Tramos.WebAPI.Tests --filter FullyQualifiedName~SeguroPorDefectoTests --logger console;verbosity=normal -v q
Test run for /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 3 of 3 NUnit test cases using Current Discovery mode, Non-Explicit run
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://*:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/src/EJ-N3.11.Tramos.WebAPI
GET /api/cuentas/sesion          sin marcar: la política de respaldo
GET /api/tramos                  Lectura
GET /api/tramos/{id:guid}        Lectura
GET /capas                       público, a propósito
GET /openapi/{documentName}.json público, a propósito
POST /api/cuentas/ingreso        público, a propósito
POST /api/cuentas/salida         sin marcar: la política de respaldo
POST /api/tramos                 Lectura + AltaYModificacion
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...

warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://*:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/src/EJ-N3.11.Tramos.WebAPI
FallbackPolicy: null
DefaultPolicy:  DenyAnonymousAuthorizationRequirement
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...

warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://*:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/src/EJ-N3.11.Tramos.WebAPI
GET /api/cuentas/sesion, sin cookie -> 200
{"usuario":null}
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Cada_endpoint_publico_lo_es_a_proposito [402 ms]
  Failed La_politica_de_respaldo_pide_usuario_identificado [105 ms]
  Error Message:
     sin política de respaldo, lo que nadie marcó queda público
Assert.That(opciones.FallbackPolicy, Is.Not.Null)
  Expected: not null
  But was:  null

  Stack Trace:
     at Tramos.WebAPI.Tests.SeguroPorDefectoTests.La_politica_de_respaldo_pide_usuario_identificado() in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/SeguroPorDefectoTests.cs:line 26
   at Tramos.WebAPI.Tests.SeguroPorDefectoTests.La_politica_de_respaldo_pide_usuario_identificado() in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/SeguroPorDefectoTests.cs:line 27
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.GetResult()
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.WebAPI.Tests.SeguroPorDefectoTests.La_politica_de_respaldo_pide_usuario_identificado() in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/SeguroPorDefectoTests.cs:line 26
   at System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[TStateMachine](TStateMachine& stateMachine)
   at Tramos.WebAPI.Tests.SeguroPorDefectoTests.La_politica_de_respaldo_pide_usuario_identificado()


  Standard Output Messages:
 warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
       Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
 info: Microsoft.Hosting.Lifetime[14]
       Now listening on: http://*:8080
 info: Microsoft.Hosting.Lifetime[0]
       Application started. Press Ctrl+C to shut down.
 info: Microsoft.Hosting.Lifetime[0]
       Hosting environment: Development
 info: Microsoft.Hosting.Lifetime[0]
       Content root path: /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/src/EJ-N3.11.Tramos.WebAPI
 FallbackPolicy: null
 DefaultPolicy:  DenyAnonymousAuthorizationRequirement
 info: Microsoft.Hosting.Lifetime[0]
       Application is shutting down...


  Failed Un_endpoint_que_nadie_marco_responde_401_sin_cookie [235 ms]
  Error Message:
     Assert.That((int)respuesta.StatusCode, Is.EqualTo(401))
  Expected: 401
  But was:  200

  Stack Trace:
     at Tramos.WebAPI.Tests.SeguroPorDefectoTests.Un_endpoint_que_nadie_marco_responde_401_sin_cookie() in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/SeguroPorDefectoTests.cs:line 44
   at Tramos.WebAPI.Tests.SeguroPorDefectoTests.Un_endpoint_que_nadie_marco_responde_401_sin_cookie() in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/SeguroPorDefectoTests.cs:line 44
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.WebAPI.Tests.SeguroPorDefectoTests.Un_endpoint_que_nadie_marco_responde_401_sin_cookie() in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/SeguroPorDefectoTests.cs:line 44


  Standard Output Messages:
 warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
       Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
 info: Microsoft.Hosting.Lifetime[14]
       Now listening on: http://*:8080
 info: Microsoft.Hosting.Lifetime[0]
       Application started. Press Ctrl+C to shut down.
 info: Microsoft.Hosting.Lifetime[0]
       Hosting environment: Development
 info: Microsoft.Hosting.Lifetime[0]
       Content root path: /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/src/EJ-N3.11.Tramos.WebAPI
 GET /api/cuentas/sesion, sin cookie -> 200
 {"usuario":null}
 info: Microsoft.Hosting.Lifetime[0]
       Application is shutting down...



Test Run Failed.
Total tests: 3
     Passed: 1
     Failed: 2
 Total time: 1.8558 Seconds
[rc=1]
$ cp /tmp/Program.cs.original src/EJ-N3.11.Tramos.WebAPI/Program.cs
[rc=0]
$ cmp /tmp/Program.cs.original src/EJ-N3.11.Tramos.WebAPI/Program.cs
[rc=0]

### 8. Falla provocada: la autorización antes que la autenticación
$ sed -i /^app.UseAuthentication();/{h;d};/^app.UseAuthorization();/G src/EJ-N3.11.Tramos.WebAPI/Program.cs
[rc=0]
$ diff /tmp/Program.cs.original src/EJ-N3.11.Tramos.WebAPI/Program.cs
87d86
< app.UseAuthentication();     // lee la cookie, si viene: arma quién es, con su rol
88a88
> app.UseAuthentication();     // lee la cookie, si viene: arma quién es, con su rol
[rc=1]
$ dotnet test tests/EJ-N3.11.Tramos.WebAPI.Tests --filter FullyQualifiedName~MatrizNivelPorOperacionTests --logger console;verbosity=normal -v q
Test run for /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 14 of 14 NUnit test cases using Current Discovery mode, Non-Explicit run
# Consultar los tramos de una ruta · Nivel1
> GET /api/tramos?ruta=RN9999
< 401 Unauthorized
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-560b7d052b7398570305c38a9717050b-94c53f2148c6d465-00"}


  Failed Consultar_los_tramos_de_una_ruta(Nivel1,200) [2 s]
  Error Message:
     Assert.That((int)estado, Is.EqualTo(esperado))
  Expected: 200
  But was:  401

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.MatrizNivelPorOperacionTests.Consultar_los_tramos_de_una_ruta(Quien quien, Int32 esperado) in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs:line 62
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.MatrizNivelPorOperacionTests.Consultar_los_tramos_de_una_ruta(Quien quien, Int32 esperado) in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs:line 62


  Standard Output Messages:
 # Consultar los tramos de una ruta · Nivel1
 > GET /api/tramos?ruta=RN9999
 < 401 Unauthorized
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-560b7d052b7398570305c38a9717050b-94c53f2148c6d465-00"}
 


# Consultar los tramos de una ruta · Nivel2
> GET /api/tramos?ruta=RN9999
< 401 Unauthorized
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-ce01b70a63b471f5d90ef9858c125edd-b10ca347b72e2796-00"}


# Consultar los tramos de una ruta · SinIdentificar
> GET /api/tramos?ruta=RN9999
< 401 Unauthorized
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-39dcf6c05335cbe1c41fd270ff95cb82-2631b2b7d8e84075-00"}


# Consultar un tramo · Nivel1
> GET /api/tramos/3b2547aa-04e6-4f95-bbe0-9d909ad6bcd0
< 401 Unauthorized
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-5a246ec4f601a29ef9c5a9fbc7c33353-494353e9f6588126-00"}


  Failed Consultar_los_tramos_de_una_ruta(Nivel2,200) [479 ms]
  Error Message:
     Assert.That((int)estado, Is.EqualTo(esperado))
  Expected: 200
  But was:  401

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.MatrizNivelPorOperacionTests.Consultar_los_tramos_de_una_ruta(Quien quien, Int32 esperado) in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs:line 62
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.MatrizNivelPorOperacionTests.Consultar_los_tramos_de_una_ruta(Quien quien, Int32 esperado) in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs:line 62


  Standard Output Messages:
 # Consultar los tramos de una ruta · Nivel2
 > GET /api/tramos?ruta=RN9999
 < 401 Unauthorized
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-ce01b70a63b471f5d90ef9858c125edd-b10ca347b72e2796-00"}
 


  Passed Consultar_los_tramos_de_una_ruta(SinIdentificar,401) [374 ms]
  Failed Consultar_un_tramo(Nivel1,200) [373 ms]
  Error Message:
     Assert.That((int)estado, Is.EqualTo(esperado))
  Expected: 200
  But was:  401

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.MatrizNivelPorOperacionTests.Consultar_un_tramo(Quien quien, Int32 esperado) in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs:line 49
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.MatrizNivelPorOperacionTests.Consultar_un_tramo(Quien quien, Int32 esperado) in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs:line 49


  Standard Output Messages:
 # Consultar un tramo · Nivel1
 > GET /api/tramos/3b2547aa-04e6-4f95-bbe0-9d909ad6bcd0
 < 401 Unauthorized
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-5a246ec4f601a29ef9c5a9fbc7c33353-494353e9f6588126-00"}
 


# Consultar un tramo · Nivel2
> GET /api/tramos/2eff9453-f593-4037-8c5f-03333e9d99f8
< 401 Unauthorized
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-decf9e2811105abefc6a69eba8ce93a2-408047f498a2ef1a-00"}


# Consultar un tramo · SinIdentificar
> GET /api/tramos/b19be0ee-25fc-4eb9-9dbe-6ac2665eb373
< 401 Unauthorized
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-4d960df9cdebf796bced27394d91315f-c0a2577485c15909-00"}


# Dar de alta un tramo · Nivel1
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 401 Unauthorized
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-2eb6079ba19ef92ec36a921b170789f3-06b3eee951e89b6a-00"}


# Dar de alta un tramo · Nivel2
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 401 Unauthorized
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-88048389837493ecaf751be95c68f333-bc01420d166be183-00"}


  Failed Consultar_un_tramo(Nivel2,200) [366 ms]
  Error Message:
     Assert.That((int)estado, Is.EqualTo(esperado))
  Expected: 200
  But was:  401

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.MatrizNivelPorOperacionTests.Consultar_un_tramo(Quien quien, Int32 esperado) in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs:line 49
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.MatrizNivelPorOperacionTests.Consultar_un_tramo(Quien quien, Int32 esperado) in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs:line 49


  Standard Output Messages:
 # Consultar un tramo · Nivel2
 > GET /api/tramos/2eff9453-f593-4037-8c5f-03333e9d99f8
 < 401 Unauthorized
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-decf9e2811105abefc6a69eba8ce93a2-408047f498a2ef1a-00"}
 


  Passed Consultar_un_tramo(SinIdentificar,401) [359 ms]
  Failed Dar_de_alta_un_tramo(Nivel1,403) [408 ms]
  Error Message:
     Assert.That((int)estado, Is.EqualTo(esperado))
  Expected: 403
  But was:  401

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.MatrizNivelPorOperacionTests.Dar_de_alta_un_tramo(Quien quien, Int32 esperado) in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs:line 75
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.MatrizNivelPorOperacionTests.Dar_de_alta_un_tramo(Quien quien, Int32 esperado) in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs:line 75


  Standard Output Messages:
 # Dar de alta un tramo · Nivel1
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 401 Unauthorized
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-2eb6079ba19ef92ec36a921b170789f3-06b3eee951e89b6a-00"}
 


  Failed Dar_de_alta_un_tramo(Nivel2,201) [412 ms]
  Error Message:
     Assert.That((int)estado, Is.EqualTo(esperado))
  Expected: 201
  But was:  401

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.MatrizNivelPorOperacionTests.Dar_de_alta_un_tramo(Quien quien, Int32 esperado) in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs:line 75
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.MatrizNivelPorOperacionTests.Dar_de_alta_un_tramo(Quien quien, Int32 esperado) in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs:line 75


  Standard Output Messages:
 # Dar de alta un tramo · Nivel2
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 401 Unauthorized
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-88048389837493ecaf751be95c68f333-bc01420d166be183-00"}
 


# Dar de alta un tramo · SinIdentificar
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 401 Unauthorized
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-9d8abc3465ab8f4724bf22e1599b3baa-29751194960edb04-00"}


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 401 Unauthorized
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-adff3f675024d11dd7a53c55029c66e9-e1bd718b486c1d7e-00"}


# Nivel1
> POST /api/tramos
> {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 401 Unauthorized
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-f1d8c04285076aa3a8aedcf4fb591f85-ac356c10e1e7a2d8-00"}

# Nivel2
> POST /api/tramos
> {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 401 Unauthorized
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-6cb55fe4dd9cd6dc2b8af888b72c7afe-c91076929f50d58d-00"}


  Passed Dar_de_alta_un_tramo(SinIdentificar,401) [295 ms]
  Passed El_403_es_un_ProblemDetails_sin_redireccion [435 ms]
  Failed La_autorizacion_va_antes_que_la_validacion(ruta que no existe) [526 ms]
  Error Message:
     Assert.That((int)estado1, Is.EqualTo(403))
  Expected: 403
  But was:  401

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.MatrizNivelPorOperacionTests.La_autorizacion_va_antes_que_la_validacion(String cuerpo, Int32 delNivel2) in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs:line 109
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.MatrizNivelPorOperacionTests.La_autorizacion_va_antes_que_la_validacion(String cuerpo, Int32 delNivel2) in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs:line 109


  Standard Output Messages:
 # Nivel1
 > POST /api/tramos
 > {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 401 Unauthorized
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-f1d8c04285076aa3a8aedcf4fb591f85-ac356c10e1e7a2d8-00"}
 
 # Nivel2
 > POST /api/tramos
 > {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 401 Unauthorized
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-6cb55fe4dd9cd6dc2b8af888b72c7afe-c91076929f50d58d-00"}
 


# Nivel1
> POST /api/tramos
> {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 401 Unauthorized
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-bab060ecccdffb04ff3123e30ce82115-6eeb7035b39df50d-00"}

# Nivel2
> POST /api/tramos
> {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 401 Unauthorized
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-2861748ee2214dd2a87abb1a6598a292-3e0135e2a14f79be-00"}


# Nivel1
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
< 401 Unauthorized
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-348ca8841fb553c7205692be458227b1-af444e43e01c9ca0-00"}

# Nivel2
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
< 401 Unauthorized
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-3f3a30017bba95420302726673ee62aa-9c462cddecc12f63-00"}


> GET /api/cuentas/sesion
< 401 Unauthorized
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-1c6e701f048b5fdcd234f1d78a2d1a66-0864d71570d931ec-00"}


NUnit Adapter 5.0.0.0: Test execution complete
  Failed La_autorizacion_va_antes_que_la_validacion(código fuera del diccionario) [497 ms]
  Error Message:
     Assert.That((int)estado1, Is.EqualTo(403))
  Expected: 403
  But was:  401

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.MatrizNivelPorOperacionTests.La_autorizacion_va_antes_que_la_validacion(String cuerpo, Int32 delNivel2) in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs:line 109
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.MatrizNivelPorOperacionTests.La_autorizacion_va_antes_que_la_validacion(String cuerpo, Int32 delNivel2) in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs:line 109


  Standard Output Messages:
 # Nivel1
 > POST /api/tramos
 > {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 401 Unauthorized
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-bab060ecccdffb04ff3123e30ce82115-6eeb7035b39df50d-00"}
 
 # Nivel2
 > POST /api/tramos
 > {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 401 Unauthorized
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-2861748ee2214dd2a87abb1a6598a292-3e0135e2a14f79be-00"}
 


  Failed La_autorizacion_va_antes_que_la_validacion(falta un dato) [489 ms]
  Error Message:
     Assert.That((int)estado1, Is.EqualTo(403))
  Expected: 403
  But was:  401

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.MatrizNivelPorOperacionTests.La_autorizacion_va_antes_que_la_validacion(String cuerpo, Int32 delNivel2) in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs:line 109
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.MatrizNivelPorOperacionTests.La_autorizacion_va_antes_que_la_validacion(String cuerpo, Int32 delNivel2) in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs:line 109


  Standard Output Messages:
 # Nivel1
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
 < 401 Unauthorized
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-348ca8841fb553c7205692be458227b1-af444e43e01c9ca0-00"}
 
 # Nivel2
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
 < 401 Unauthorized
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-3f3a30017bba95420302726673ee62aa-9c462cddecc12f63-00"}
 


  Failed La_sesion_no_pide_nivel_la_cubre_la_politica_de_respaldo [400 ms]
  Error Message:
     Assert.That((int)estado, Is.EqualTo(200))
  Expected: 200
  But was:  401

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.MatrizNivelPorOperacionTests.La_sesion_no_pide_nivel_la_cubre_la_politica_de_respaldo() in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs:line 121
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.MatrizNivelPorOperacionTests.La_sesion_no_pide_nivel_la_cubre_la_politica_de_respaldo() in /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs:line 121


  Standard Output Messages:
 > GET /api/cuentas/sesion
 < 401 Unauthorized
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-1c6e701f048b5fdcd234f1d78a2d1a66-0864d71570d931ec-00"}
 



Test Run Failed.
Total tests: 14
     Passed: 4
     Failed: 10
 Total time: 9.5166 Seconds
[rc=1]
$ cp /tmp/Program.cs.original src/EJ-N3.11.Tramos.WebAPI/Program.cs
[rc=0]
$ cmp /tmp/Program.cs.original src/EJ-N3.11.Tramos.WebAPI/Program.cs
[rc=0]

### 9. Estado final: los archivos como el original, compila
$ dotnet build EJ-N3.11-Politicas-Por-Nivel.slnx -v q -nologo

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.10
[rc=0]

### 10. De punta a punta: la API con una cuenta de cada nivel
$ dotnet ef database drop --force --context TramosDbContext …   (la base de la aplicación, desde cero)
Successfully dropped database 'tramos'.
[rc=0]
$ dotnet ef database update --context TramosDbContext …
Done.
[rc=0]
$ dotnet ef database update --context CuentasDbContext …
Done.
[rc=0]
$ ASPNETCORE_ENVIRONMENT=Development Sesion__DirectorioDeClaves=/tmp/claves AdministradorInicial__Usuario=admin AdministradorInicial__Clave=<tapada> CuentasDeEjemplo__Clave=<tapada> dotnet run --project src/EJ-N3.11.Tramos.WebAPI --no-build --no-launch-profile --urls http://localhost:5071 &
(la API responde en http://localhost:5071)

### 10.1 Sin identificar: la consulta y el alta
$ curl -s -i "http://localhost:5071/api/tramos?ruta=RN9999"
HTTP/1.1 401 Unauthorized
Content-Type: application/problem+json; charset=utf-8
Date: Wed, 09 Dec 2026 11:22:35 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-4ed561692e8957da5b2f28d584326913-fe33c19105ed1ceb-00"}
[rc=0]

$ curl -s -i -X POST -H "Content-Type: application/json" -d '{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}' http://localhost:5071/api/tramos
HTTP/1.1 401 Unauthorized
Content-Type: application/problem+json; charset=utf-8
Date: Wed, 09 Dec 2026 11:22:36 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-ef2017460d769bf2a543662e126067be-17263f81725a2099-00"}
[rc=0]

### 10.2 «consulta»: el ingreso, la sesión, la consulta y el alta
$ curl -s -i -c consulta.txt -H "Content-Type: application/json" -d '{"usuario":"consulta","clave":"<tapada>"}' http://localhost:5071/api/cuentas/ingreso
HTTP/1.1 204 No Content
Date: Wed, 09 Dec 2026 11:22:36 GMT
Server: Kestrel
Cache-Control: no-cache,no-store
Expires: Thu, 01 Jan 1970 00:00:00 GMT
Pragma: no-cache
Set-Cookie: .Tramos.Sesion=<tapada>; path=/; samesite=lax; httponly


[rc=0]

$ curl -s -b consulta.txt http://localhost:5071/api/cuentas/sesion
{"usuario":"consulta"}
[rc=0]

$ curl -s -o /dev/null -w "%{http_code}" -b consulta.txt "http://localhost:5071/api/tramos?ruta=RN9999"
200
[rc=0]

$ curl -s -i -b consulta.txt -X POST -H "Content-Type: application/json" -d '{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}' http://localhost:5071/api/tramos
HTTP/1.1 403 Forbidden
Content-Type: application/problem+json; charset=utf-8
Date: Wed, 09 Dec 2026 11:22:36 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-1420aaccb70e989d8fd6461bad653a14-8af4f19a9fa892f1-00"}
[rc=0]

### 10.3 «carga»: el ingreso, la sesión, la consulta y el alta
$ curl -s -i -c carga.txt -H "Content-Type: application/json" -d '{"usuario":"carga","clave":"<tapada>"}' http://localhost:5071/api/cuentas/ingreso
HTTP/1.1 204 No Content
Date: Wed, 09 Dec 2026 11:22:36 GMT
Server: Kestrel
Cache-Control: no-cache,no-store
Expires: Thu, 01 Jan 1970 00:00:00 GMT
Pragma: no-cache
Set-Cookie: .Tramos.Sesion=<tapada>; path=/; samesite=lax; httponly


[rc=0]

$ curl -s -b carga.txt http://localhost:5071/api/cuentas/sesion
{"usuario":"carga"}
[rc=0]

$ curl -s -o /dev/null -w "%{http_code}" -b carga.txt "http://localhost:5071/api/tramos?ruta=RN9999"
200
[rc=0]

$ curl -s -i -b carga.txt -X POST -H "Content-Type: application/json" -d '{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}' http://localhost:5071/api/tramos
HTTP/1.1 422 Unprocessable Entity
Content-Type: application/problem+json; charset=utf-8
Date: Wed, 09 Dec 2026 11:22:36 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La ruta RN9999 no existe.","traceId":"00-15b5e0f268dc2e5f71da493eac0ec85a-150e49d368842dab-00"}
[rc=0]

### 10.4 «admin»: el ingreso, la sesión, la consulta y el alta
$ curl -s -i -c admin.txt -H "Content-Type: application/json" -d '{"usuario":"admin","clave":"<tapada>"}' http://localhost:5071/api/cuentas/ingreso
HTTP/1.1 204 No Content
Date: Wed, 09 Dec 2026 11:22:36 GMT
Server: Kestrel
Cache-Control: no-cache,no-store
Expires: Thu, 01 Jan 1970 00:00:00 GMT
Pragma: no-cache
Set-Cookie: .Tramos.Sesion=<tapada>; path=/; samesite=lax; httponly


[rc=0]

$ curl -s -b admin.txt http://localhost:5071/api/cuentas/sesion
{"usuario":"admin"}
[rc=0]

$ curl -s -o /dev/null -w "%{http_code}" -b admin.txt "http://localhost:5071/api/tramos?ruta=RN9999"
200
[rc=0]

$ curl -s -i -b admin.txt -X POST -H "Content-Type: application/json" -d '{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}' http://localhost:5071/api/tramos
HTTP/1.1 422 Unprocessable Entity
Content-Type: application/problem+json; charset=utf-8
Date: Wed, 09 Dec 2026 11:22:36 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La ruta RN9999 no existe.","traceId":"00-ae613282c57efb933833929074e7cfe4-bec8311465475f2b-00"}
[rc=0]

### 10.5 El registro de la API
$ grep -A1 -E "Tramos.Cuentas|^warn|Microsoft.Hosting.Lifetime" /tmp/api.log   (el registro completo trae además cada orden SQL de EF Core: 339 líneas)
info: Tramos.Cuentas[0]
      Se creó la primera cuenta, «admin», con el nivel Administrador.
info: Tramos.Cuentas[0]
      Cuenta de ejemplo «consulta», con el nivel Consulta.
info: Tramos.Cuentas[0]
      Cuenta de ejemplo «carga», con el nivel Carga.
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/claves' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
warn: Microsoft.AspNetCore.DataProtection.KeyManagement.XmlKeyManager[35]
      No XML encryptor configured. Key {1b86bb6d-2e01-4c75-9418-34a3c7f2493d} may be persisted to storage in unencrypted form.
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5071'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5071
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/src/EJ-N3.11.Tramos.WebAPI
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
[rc=0]

2026-12-09T11:22:37+00:00

```
