# EJ-N3.12 · Salida

La autorización por recurso sobre la carpeta completa: EJ-N3.11 más una regla ILUSTRATIVA (el caso de estudio no la tiene): una cuenta de carga da de alta tramos sólo en las rutas de su zona.

## Qué se corrió

- **Fecha:** 2026-12-09, de 08:22:37 a 08:23:32 (hora de Argentina; 11:22:37 a 11:23:32 UTC, como la muestra el contenedor).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (la salida de `dotnet --version` dice `10.0.403`) y `postgis/postgis:18-3.7`, como en EJ-N3.11. Su digest no se midió: SIN VERIFICAR.
- **Paquetes:** ninguno nuevo. **Migraciones:** ninguna nueva; la zona de la cuenta es un reclamo de Identity (la tabla `AspNetUserClaims`, que ya venía en la migración `Cuentas`).
- **Contenedores:** los de EJ-N3.11, con el SDK abierto en `Ejemplos/01-Clean/EJ-N3.12-Autorizacion-Por-Recurso` y `dotnet tool restore` antes de empezar.
- **Las bases:** las de EJ-N3.11. «operador» (nivel 2) trabaja en la zona 1; las pruebas de este ejemplo crean además, con claves inventadas en la corrida, una cuenta de nivel 2 sin zona («sin-zona») y una de nivel 4 («admin»). En el conjunto de ejemplo, RN9999 es de la zona 1 y RH0001, de la zona 2.
- **La falla provocada** (paso 6) borra con `sed` las dos líneas que devuelven el 403 cuando `AuthorizeAsync` dice que no; la acción sigue preguntando. `cp` lo deshace (`cmp`, rc 0).
- **Sin corrida de punta a punta:** el ejemplo es opcional; el recorrido con `curl` es el de EJ-N3.11.
- **Las líneas `$`** muestran cada orden sin las comillas.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | compilación de la solución (11 proyectos) | 0 | 0 avisos, 0 errores |
| 2 | `has-pending-model-changes`, en los dos contextos | 0 y 0 | ningún cambio sin migrar |
| 3 | pruebas sin base | 0 | 126 en verde y 71 ignoradas (las de base): 10, 45, 17, 47 y 7 |
| 4 | pruebas con base | 0 | 197 en verde: 10, 45, 34, 47 y 61 |
| 5 | lo que imprimen las seis pruebas de la autorización por recurso | 0 | nivel 2 de la zona 1: en RN9999 (zona 1), 201; en RH0001 (zona 2), **403**, sin escribir. Nivel 2 sin zona, 403. Nivel 4, sin zona, 201 en la zona 2. Nivel 1, 403 (lo frena la política de nivel, antes de la acción). Una ruta que no existe, 422: no hay recurso y responde el caso de uso |
| 6 | **falla provocada:** la acción pregunta y no hace caso de la respuesta | **1** | 2 de 6 en rojo: la cuenta de la zona 1 **da de alta en la zona 2** (201) y la cuenta sin zona también (201). Compila con 0 errores |
| 7 | estado final | 0 | el controlador, igual al original (`cmp`); compila |

## Lo que sirve a quien escribe

- **El `[Authorize]` no alcanza para el recurso:** se evalúa antes de la acción, cuando todavía no se sabe a qué ruta va el tramo. La acción lee la zona de la ruta y después pregunta, con `IAuthorizationService.AuthorizeAsync(User, recurso, "MismaZona")`.
- **Las dos autorizaciones conviven:** la del nivel (atributo, antes de la acción) y la del recurso (en la acción). El nivel 1 no llega a la segunda: recibe 403 antes.
- **Preguntar no basta** (paso 6): si la acción no devuelve `Forbid()` cuando la respuesta es no, la regla no existe, y nada avisa. Lo detecta la prueba que usa la zona de otra cuenta.
- **Sin recurso, decide el caso de uso:** con una ruta que no existe no hay zona que comparar, y el pedido sigue hasta el 422 de siempre.
- **La regla es ILUSTRATIVA:** ni la matriz del caso ni las historias fijan una zona por cuenta. EJ-N3.15 y EJ-N4.12 parten de EJ-N3.11, no de este ejemplo.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera línea es la hora de inicio, y la última, la de fin.

```text
2026-12-09T11:22:37+00:00
$ dotnet --version
10.0.403
[rc=0]

### 1. Compilación
$ dotnet build EJ-N3.12-Autorizacion-Por-Recurso.slnx -v q -nologo

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:05.21
[rc=0]

### 2. Ningún cambio del modelo sin migrar, en los dos contextos
$ dotnet ef migrations has-pending-model-changes --context TramosDbContext --project src/EJ-N3.12.Tramos.Infrastructure --startup-project src/EJ-N3.12.Tramos.WebAPI --no-build
No changes have been made to the model since the last migration.
[rc=0]
$ dotnet ef migrations has-pending-model-changes --context CuentasDbContext --project src/EJ-N3.12.Tramos.Infrastructure --startup-project src/EJ-N3.12.Tramos.WebAPI --no-build
No changes have been made to the model since the last migration.
[rc=0]

### 3. Pruebas sin base
$ dotnet test EJ-N3.12-Autorizacion-Por-Recurso.slnx --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N3.12-Autorizacion-Por-Recurso/tests/EJ-N3.12.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.12-Autorizacion-Por-Recurso/tests/EJ-N3.12.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 57 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.12-Autorizacion-Por-Recurso/tests/EJ-N3.12.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)

Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 26 ms - Tramos.Domain.Tests.dll (net10.0)
A total of 1 test files matched the specified pattern.
Test run for /repo/Ejemplos/01-Clean/EJ-N3.12-Autorizacion-Por-Recurso/tests/EJ-N3.12.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Skipped Contraste_leida_con_seguimiento_el_mismo_cambio_sale_en_un_UPDATE [14 ms]
  Skipped El_alta_con_el_caso_de_uso_pregunta_por_la_ruta_y_por_el_codigo_y_confirma_un_INSERT [14 ms]
  Skipped El_alta_con_una_ruta_que_no_existe_se_rechaza_sin_escribir [14 ms]
  Skipped Falla_las_rutas_leidas_sin_seguimiento_no_se_guardan_si_cambian [14 ms]
  Skipped Falla_sin_migrar_la_base_vacia_no_tiene_tablas_y_el_primer_INSERT_da_42P01 [14 ms]
  Skipped Falla_una_superficie_fuera_del_catalogo_escrita_por_SQL_la_rechaza_la_base_con_23514 [14 ms]
  Skipped Migrar_crea_la_base_le_aplica_Inicial_y_Bacheos_y_una_segunda_vez_no_aplica_nada [14 ms]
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
Test run for /repo/Ejemplos/01-Clean/EJ-N3.12-Autorizacion-Por-Recurso/tests/EJ-N3.12.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Skipped Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200 [12 ms]
  Skipped Destino_menor_que_el_origen_422_lo_rechaza_el_dominio [12 ms]
  Skipped El_mismo_codigo_otra_vez_422_lo_rechaza_el_caso_de_uso [12 ms]
  Skipped Falta_un_dato_400_sin_llegar_a_la_accion [12 ms]
  Skipped La_ruta_de_la_consulta_se_busca_en_mayusculas_y_sin_espacios("rn9999") [13 ms]
  Skipped La_ruta_de_la_consulta_se_busca_en_mayusculas_y_sin_espacios("%20RN9999%20") [13 ms]
  Skipped Mas_de_tres_decimales_422_lo_rechaza_el_dominio_sin_escribir [13 ms]
  Skipped Sin_codigo_422_lo_rechaza_el_caso_de_uso("{\"codigo\":\"\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [13 ms]
  Skipped Sin_codigo_422_lo_rechaza_el_caso_de_uso("{\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [13 ms]
  Skipped Un_codigo_con_otro_formato_422_lo_rechaza_el_dominio [13 ms]
  Skipped Un_cuerpo_que_no_es_JSON_400 [13 ms]
  Skipped Un_id_que_no_existe_404 [13 ms]
  Skipped Un_verbo_que_el_controlador_no_tiene_405 [13 ms]
  Skipped Una_progresiva_fuera_de_rango_422_lo_rechaza_el_dominio_sin_escribir [13 ms]
  Skipped Una_ruta_que_no_existe_422_lo_rechaza_el_caso_de_uso_sin_escribir [13 ms]
  Skipped Una_superficie_fuera_del_catalogo_400("Ripio") [13 ms]
  Skipped Una_superficie_fuera_del_catalogo_400("pavimentada") [13 ms]
  Skipped Alta_en_una_ruta_de_otra_zona_403_sin_escribir [< 1 ms]
  Skipped Alta_en_una_ruta_de_su_zona_201 [< 1 ms]
  Skipped El_administrador_no_tiene_zona_y_da_de_alta_en_cualquiera [< 1 ms]
  Skipped El_nivel_1_recibe_403_antes_de_mirar_el_recurso [< 1 ms]
  Skipped Una_cuenta_de_carga_sin_zona_403 [< 1 ms]
  Skipped Una_ruta_que_no_existe_no_es_un_recurso_y_responde_el_caso_de_uso_422 [< 1 ms]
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

Passed!  - Failed:     0, Passed:    47, Skipped:     0, Total:    47, Duration: 1 s - Tramos.Panel.Tests.dll (net10.0)
  Skipped Las_cuentas_de_ejemplo_se_crean_con_su_nivel_y_una_sola_vez [< 1 ms]
  Skipped Sin_configuracion_no_hace_nada [< 1 ms]
  Skipped Sin_cuentas_crea_la_primera_y_despues_ya_no [< 1 ms]
  Skipped Una_clave_que_no_cumple_la_politica_no_crea_la_cuenta [< 1 ms]

Passed!  - Failed:     0, Passed:     7, Skipped:    54, Total:    61, Duration: 1 s - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

### 4. Pruebas con base
$ export ConnectionStrings__TramosPruebas="Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias"
$ dotnet test EJ-N3.12-Autorizacion-Por-Recurso.slnx --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N3.12-Autorizacion-Por-Recurso/tests/EJ-N3.12.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.12-Autorizacion-Por-Recurso/tests/EJ-N3.12.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 24 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.12-Autorizacion-Por-Recurso/tests/EJ-N3.12.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)

Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 48 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.12-Autorizacion-Por-Recurso/tests/EJ-N3.12.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    47, Skipped:     0, Total:    47, Duration: 1 s - Tramos.Panel.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.12-Autorizacion-Por-Recurso/tests/EJ-N3.12.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    34, Skipped:     0, Total:    34, Duration: 3 s - Tramos.Infrastructure.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    61, Skipped:     0, Total:    61, Duration: 17 s - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

### 5. Lo que imprimen las pruebas de la autorización por recurso
$ dotnet test tests/EJ-N3.12.Tramos.WebAPI.Tests --no-build --filter FullyQualifiedName~AutorizacionPorRecursoTests --logger console;verbosity=normal
Test run for /repo/Ejemplos/01-Clean/EJ-N3.12-Autorizacion-Por-Recurso/tests/EJ-N3.12.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.12-Autorizacion-Por-Recurso/tests/EJ-N3.12.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 6 of 6 NUnit test cases using Current Discovery mode, Non-Explicit run
# operador (nivel 2, zona 1) · RH0001 es de la zona 2
> POST /api/tramos
> {"codigo":"RH00010010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 403 Forbidden
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-9787953b59fbf956440ca5b7e2b03396-bbc7eebab390bebc-00"}


# operador (nivel 2, zona 1) · RN9999 es de la zona 1
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 201 Created
< Location: http://localhost/api/tramos/607c0aa7-b7f5-4cef-8d48-0a210fd15883


# admin (nivel 4) · RH0001, zona 2
> POST /api/tramos
> {"codigo":"RH00010010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 201 Created
< Location: http://localhost/api/tramos/edb62cf1-d4c1-45fa-954b-b402ee1f7f37


  Passed Alta_en_una_ruta_de_otra_zona_403_sin_escribir [1 s]
  Passed Alta_en_una_ruta_de_su_zona_201 [289 ms]
  Passed El_administrador_no_tiene_zona_y_da_de_alta_en_cualquiera [477 ms]
# consulta (nivel 1) · RN9999, zona 1
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 403 Forbidden
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-2a1ce0f14969836d4025cbe568b28fcc-7e8af0daa83c0a86-00"}


# sin-zona (nivel 2, sin zona) · RN9999
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 403 Forbidden
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-c31b65b1ec68818c8e992e272a13ae06-f62711cd686f12ac-00"}


# operador (nivel 2, zona 1) · RN1234 no existe
> POST /api/tramos
> {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La ruta RN1234 no existe.","traceId":"00-6265323d51fcbf3fcb8b005637f8facf-62ad3a46792f79ee-00"}


NUnit Adapter 5.0.0.0: Test execution complete
  Passed El_nivel_1_recibe_403_antes_de_mirar_el_recurso [301 ms]
  Passed Una_cuenta_de_carga_sin_zona_403 [348 ms]
  Passed Una_ruta_que_no_existe_no_es_un_recurso_y_responde_el_caso_de_uso_422 [233 ms]

Test Run Successful.
Total tests: 6
     Passed: 6
 Total time: 4.1344 Seconds
[rc=0]

### 6. Falla provocada: la acción pregunta y no hace caso de la respuesta
$ sed -i /if (!permiso.Succeeded)/,+1d src/EJ-N3.12.Tramos.WebAPI/Controllers/TramosController.cs
[rc=0]
$ diff /tmp/TramosController.cs.original src/EJ-N3.12.Tramos.WebAPI/Controllers/TramosController.cs
56,57d55
<             if (!permiso.Succeeded)
<                 return Forbid();   // identificado, con el nivel, y sin permiso sobre este recurso: 403
[rc=1]
$ dotnet test tests/EJ-N3.12.Tramos.WebAPI.Tests --filter FullyQualifiedName~AutorizacionPorRecursoTests --logger console;verbosity=normal -v q
Test run for /repo/Ejemplos/01-Clean/EJ-N3.12-Autorizacion-Por-Recurso/tests/EJ-N3.12.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.12-Autorizacion-Por-Recurso/tests/EJ-N3.12.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 6 of 6 NUnit test cases using Current Discovery mode, Non-Explicit run
# operador (nivel 2, zona 1) · RH0001 es de la zona 2
> POST /api/tramos
> {"codigo":"RH00010010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 201 Created
< Location: http://localhost/api/tramos/b488cd75-c370-4bc5-8e38-c9b49580cdc7


# operador (nivel 2, zona 1) · RN9999 es de la zona 1
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 201 Created
< Location: http://localhost/api/tramos/063cf089-ae14-41f0-a966-44d35e296d26


  Failed Alta_en_una_ruta_de_otra_zona_403_sin_escribir [1 s]
  Error Message:
     Assert.That((int)estado, Is.EqualTo(403))
  Expected: 403
  But was:  201

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AutorizacionPorRecursoTests.Alta_en_una_ruta_de_otra_zona_403_sin_escribir() in /repo/Ejemplos/01-Clean/EJ-N3.12-Autorizacion-Por-Recurso/tests/EJ-N3.12.Tramos.WebAPI.Tests/Api/AutorizacionPorRecursoTests.cs:line 44
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AutorizacionPorRecursoTests.Alta_en_una_ruta_de_otra_zona_403_sin_escribir() in /repo/Ejemplos/01-Clean/EJ-N3.12-Autorizacion-Por-Recurso/tests/EJ-N3.12.Tramos.WebAPI.Tests/Api/AutorizacionPorRecursoTests.cs:line 44


  Standard Output Messages:
 # operador (nivel 2, zona 1) · RH0001 es de la zona 2
 > POST /api/tramos
 > {"codigo":"RH00010010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 201 Created
 < Location: http://localhost/api/tramos/b488cd75-c370-4bc5-8e38-c9b49580cdc7
 


  Passed Alta_en_una_ruta_de_su_zona_201 [290 ms]
# admin (nivel 4) · RH0001, zona 2
> POST /api/tramos
> {"codigo":"RH00010010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 201 Created
< Location: http://localhost/api/tramos/5c7c06b0-5f78-46b6-a3de-c4bc42590275


# consulta (nivel 1) · RN9999, zona 1
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 403 Forbidden
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-5a13d3559a80eba4443c45f64073e89a-e6eec68b9368e380-00"}


# sin-zona (nivel 2, sin zona) · RN9999
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 201 Created
< Location: http://localhost/api/tramos/116a20cf-8819-4cac-b5be-dec6ab835e27


# operador (nivel 2, zona 1) · RN1234 no existe
> POST /api/tramos
> {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La ruta RN1234 no existe.","traceId":"00-09afd177e0e3c14c3646fe688eb0d2e8-f8fa967b792330b3-00"}


NUnit Adapter 5.0.0.0: Test execution complete
  Passed El_administrador_no_tiene_zona_y_da_de_alta_en_cualquiera [381 ms]
  Passed El_nivel_1_recibe_403_antes_de_mirar_el_recurso [368 ms]
  Failed Una_cuenta_de_carga_sin_zona_403 [364 ms]
  Error Message:
     Assert.That((int)estado, Is.EqualTo(403))
  Expected: 403
  But was:  201

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AutorizacionPorRecursoTests.Una_cuenta_de_carga_sin_zona_403() in /repo/Ejemplos/01-Clean/EJ-N3.12-Autorizacion-Por-Recurso/tests/EJ-N3.12.Tramos.WebAPI.Tests/Api/AutorizacionPorRecursoTests.cs:line 58
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AutorizacionPorRecursoTests.Una_cuenta_de_carga_sin_zona_403() in /repo/Ejemplos/01-Clean/EJ-N3.12-Autorizacion-Por-Recurso/tests/EJ-N3.12.Tramos.WebAPI.Tests/Api/AutorizacionPorRecursoTests.cs:line 58


  Standard Output Messages:
 # sin-zona (nivel 2, sin zona) · RN9999
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 201 Created
 < Location: http://localhost/api/tramos/116a20cf-8819-4cac-b5be-dec6ab835e27
 


  Passed Una_ruta_que_no_existe_no_es_un_recurso_y_responde_el_caso_de_uso_422 [236 ms]

Test Run Failed.
Total tests: 6
     Passed: 4
     Failed: 2
 Total time: 4.4033 Seconds
[rc=1]
$ cp /tmp/TramosController.cs.original src/EJ-N3.12.Tramos.WebAPI/Controllers/TramosController.cs
[rc=0]
$ cmp /tmp/TramosController.cs.original src/EJ-N3.12.Tramos.WebAPI/Controllers/TramosController.cs
[rc=0]

### 7. Estado final: el controlador como el original, compila
$ dotnet build EJ-N3.12-Autorizacion-Por-Recurso.slnx -v q -nologo

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.34
[rc=0]

2026-12-09T11:23:32+00:00
```
