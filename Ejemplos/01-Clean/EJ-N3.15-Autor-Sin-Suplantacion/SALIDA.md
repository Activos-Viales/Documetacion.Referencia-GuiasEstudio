# EJ-N3.15 · Salida

El autor sin suplantación sobre la carpeta completa: EJ-N3.11 (el ingreso con la cookie y los niveles como políticas) más las columnas de fecha y autor del tramo de EJ-N2.11, con el autor tomado de la persona de la sesión.

## Qué se corrió

- **Fecha:** 2026-12-09, de 10:33:00 a 10:36:36 (hora de Argentina; 13:33:00 a 13:36:36 UTC, como la muestra el contenedor). Reemplaza la corrida de las 08:33: la migración ya no da permisos sobre `Bacheos` a `tramos_qgis`, la falla 1 se corre también con la suite entera (paso 7b) y la base se lee después del 500 de la falla 2 (paso 8b).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (la salida de `dotnet --version` dice `10.0.403`; digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`) y `postgis/postgis:18-3.7` (digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`; la base dice «PostgreSQL 18.7»). Los digests se leyeron de la imagen local con `docker image inspect` el mismo día.
- **Paquetes:** ninguno nuevo. `IHttpContextAccessor` y `ClaimsPrincipal` vienen con el framework.
- **Una migración nueva,** `Trazabilidad`, en el contexto del caso. La parte de las columnas la generó `dotnet ef migrations add Trazabilidad --context TramosDbContext --output-dir Persistence/Migrations …` en una corrida anterior del mismo día (pide la variable `ConnectionStrings__Tramos`, aunque no se conecta); la parte de los roles, los permisos y el disparador está escrita a mano, como en EJ-N2.11. El paso 3 muestra el SQL entero. Las cuentas no tienen migración nueva.
- **Contenedores**, como en EJ-N3.11: la base y el SDK en la misma red, el SDK abierto en esta carpeta:

```bash
docker run -d --rm --name ej-n3-15-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

docker run --rm -it --network container:ej-n3-15-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

dotnet tool restore      # dotnet ef, la versión del .config de la raíz
docker stop ej-n3-15-pg  # al terminar
```

- **Las bases:** las de EJ-N3.11. Cada prueba con base de la API borra su base, aplica las tres migraciones del caso y la de las cuentas, siembra el conjunto de ejemplo y crea `operador` (nivel 2) y `consulta` (nivel 1) con claves inventadas en la corrida. Los dos tramos del conjunto de ejemplo los escribe la preparación de la prueba, sin pedido ni sesión, con el autor `siembra.de.prueba` (ILUSTRATIVO).
- **Sin corrida de punta a punta con `curl`:** la API no publica el autor, y la base de la aplicación vacía no deja dar de alta (la ruta no existe: 422, como en EJ-N3.11). El autor se mide con la API entera dentro del proceso de la prueba (`WebApplicationFactory`), contra PostgreSQL, y la fila se lee aparte con SQL.
- **Lo tapado:** nada. Las claves de las cuentas no se imprimen; `guias` es la clave del contenedor de prueba, ILUSTRATIVA.
- **Las fallas provocadas.** Paso 7: se reemplazan tres archivos por una versión que acepta el autor del cuerpo; `/w/malo/` es una carpeta fuera del repositorio con esas tres versiones, y el `diff -u` muestra el cambio entero. Paso 8: se borra con `sed` la línea que registra `AutorDeLaSesion`. En los dos, `cp` deshace el cambio y `cmp` lo confirma (rc 0).
- **La lectura de la base (paso 8b)** la hace `psql` desde otro contenedor de la misma imagen de PostGIS, unido a la red de la base, después de la última prueba del paso 8; la consulta va completa debajo de la orden.
- **Las líneas `$`** muestran cada orden con sus comillas, como se escribe.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | compilación de la solución (11 proyectos) | 0 | 0 avisos, 0 errores |
| 2 | `has-pending-model-changes`, con `--context` para cada contexto | 0 y 0 | ningún cambio sin migrar en `TramosDbContext` ni en `CuentasDbContext` |
| 3 | el SQL de la migración `Trazabilidad` (`migrations script Bacheos Trazabilidad`) | 0 | las cuatro columnas (los autores, primero con `DEFAULT ''`, que el SQL escrito a mano quita); los roles `tramos_aplicacion` y `tramos_qgis`; los permisos sin `DELETE`: sobre `Tramos`, a los dos roles; sobre `Bacheos`, sólo a `tramos_aplicacion`; el disparador `TR_Tramos_Trazabilidad` |
| 4 | pruebas sin base | 0 | 130 en verde y 67 ignoradas (las de base): 10 de Application, 45 de Domain, 17 de Infrastructure, 47 del panel y 11 de la API |
| 5 | pruebas con base | 0 | 197 en verde: 10, 45, 34, 47 y 61 |
| 6 | lo que imprimen las 6 pruebas del autor | 0 | 6 de 6. Con un cuerpo que trae `"autor":"consulta"`, `"autorDelAlta":"admin"` y `"autorDeLaModificacion":"admin"`, el alta de `operador` da 201 y la fila guarda `operador` en los dos autores; otra cuenta de carga, `otra.carga`, con el mismo cuerpo, guarda `otra.carga`; los tramos de la siembra, `siembra.de.prueba`. La fecha del alta y la de la modificación son la misma, la del servidor de la base. La aplicación se conecta a la base como `postgres`: la cuenta de la base no es el autor. Sin base: el autor es el nombre de una identidad autenticada (`IsAuthenticated = True`); un nombre sin autenticar («admin», `IsAuthenticated = False`) no es autor; sin pedido no hay autor; ni `AltaDeTramoRequest` ni `AltaDeTramoCommand` tienen un campo de autor |
| 7 | **falla provocada:** el autor que manda el cuerpo | **1** | 3 de 6 en rojo: `operador` da de alta y la fila queda firmada por **`consulta`**, una cuenta de nivel 1 que no puede dar de alta; la segunda cuenta también firma `consulta`; la prueba del contrato encuentra el campo `Autor` en `AltaDeTramoRequest`. Compila y responde 201: nada avisa salvo las pruebas |
| 7b | la misma API mala, con la suite entera y con base | 0 (el del `grep`) | 194 de 197 en verde: las únicas en rojo son las mismas 3 pruebas del autor; ninguna otra ve el autor cambiado |
| 8 | **falla provocada:** la API no registra de dónde sale el autor | **1** | 2 de 2 en rojo: el alta válida responde **500** (ProblemDetails, sin detalles), con y sin autor en el cuerpo. Con la línea borrada queda el `SinAutor` que registra `AddInfrastructure`, que lanza en vez de inventar un autor; el mensaje de la excepción no aparece en esta salida |
| 8b | la base después del 500 | 0 | ninguna fila `RN99990040`; sólo los dos tramos de la siembra. Permisos leídos en la base: `tramos_aplicacion`, `INSERT, SELECT, UPDATE` sobre `Bacheos` y `Tramos` y `SELECT` sobre `Rutas` y `Zonas`; `tramos_qgis`, lo mismo sin `Bacheos` |
| 9 | estado final | 0 | los cuatro archivos, iguales al original (`cmp`); compila |

## Lo que sirve a quien escribe

- **El autor viaja en la cookie, no en el pedido.** La autenticación arma el `ClaimsPrincipal` al leer la cookie que la API cifró al ingresar; `AutorDeLaSesion` toma `User.Identity.Name` sólo si `IsAuthenticated` es verdadero. El cuerpo puede traer cualquier campo: el contrato no tiene dónde ponerlo y el JSON que sobra se ignora (paso 6, 201).
- **Application no sabe de HTTP.** El puerto `IAutorActual` (de EJ-N2.11) está en Application; el adaptador, en la WebAPI; el interceptor de EF Core, en Infrastructure. Ni el caso de uso ni el controlador nombran al autor.
- **La falla del paso 7 es la peligrosa:** compila, responde 201 y deja el tramo a nombre de otra persona, incluso de una que no tiene permiso para escribir. La autorización (EJ-N3.11) dejó pasar a `operador`; el autor lo eligió el cuerpo. Sólo la prueba con un autor falso lo detecta (con la suite entera, paso 7b).
- **La falla del paso 8 cierra:** sin quien diga el autor, no se escribe: 500, y ninguna fila en la base (paso 8b). Es la diferencia entre `SinAutor` y un autor por defecto inventado.
- **Dos identidades distintas:** la cuenta con que la aplicación se conecta a la base (aquí `postgres`, el superusuario del contenedor de prueba, que para la base cuenta como miembro de `tramos_aplicacion`) y la persona de la sesión, que es el autor. La primera es de N2; la segunda, de la aplicación.
- **Lo que no se midió aquí:** el tercer criterio de HC-8 (consultar con sesión la fecha y el autor de la última modificación) pide una operación de modificación y una consulta que publique la trazabilidad, que esta cadena no tiene; el cuarto (el bacheo) pide el endpoint del bacheo. La prueba de autor por vía de EJ-N2.11 (QGIS) no se repite aquí.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera línea es la hora de inicio, y la última, la de fin.

```text
2026-12-09T13:31:54+00:00
$ dotnet --version
10.0.403
[rc=0]

### 1. Compilación
$ dotnet build EJ-N3.15-Autor-Sin-Suplantacion.slnx -v q -nologo

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:24.15
[rc=0]

### 2. Ningún cambio del modelo sin migrar, en los dos contextos
$ dotnet ef migrations has-pending-model-changes --context TramosDbContext --project src/EJ-N3.15.Tramos.Infrastructure --startup-project src/EJ-N3.15.Tramos.WebAPI --no-build
No changes have been made to the model since the last migration.
[rc=0]
$ dotnet ef migrations has-pending-model-changes --context CuentasDbContext --project src/EJ-N3.15.Tramos.Infrastructure --startup-project src/EJ-N3.15.Tramos.WebAPI --no-build
No changes have been made to the model since the last migration.
[rc=0]

### 3. El SQL de la migración Trazabilidad
$ dotnet ef migrations script Bacheos Trazabilidad --context TramosDbContext --project src/EJ-N3.15.Tramos.Infrastructure --startup-project src/EJ-N3.15.Tramos.WebAPI --no-build
START TRANSACTION;
ALTER TABLE "Tramos" ADD "AutorDeLaModificacion" character varying(100) NOT NULL DEFAULT '';

ALTER TABLE "Tramos" ADD "AutorDelAlta" character varying(100) NOT NULL DEFAULT '';

ALTER TABLE "Tramos" ADD "FechaDeAlta" timestamp with time zone NOT NULL DEFAULT (now());

ALTER TABLE "Tramos" ADD "FechaDeModificacion" timestamp with time zone NOT NULL DEFAULT (now());

ALTER TABLE "Tramos" ALTER COLUMN "AutorDelAlta" DROP DEFAULT,
                     ALTER COLUMN "AutorDeLaModificacion" DROP DEFAULT;

DO $$
BEGIN
  IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'tramos_aplicacion') THEN
    CREATE ROLE tramos_aplicacion NOLOGIN;
  END IF;
  IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'tramos_qgis') THEN
    CREATE ROLE tramos_qgis NOLOGIN;
  END IF;
END $$;

GRANT SELECT ON "Zonas", "Rutas" TO tramos_aplicacion, tramos_qgis;
GRANT SELECT, INSERT, UPDATE ON "Tramos" TO tramos_aplicacion, tramos_qgis;
GRANT SELECT, INSERT, UPDATE ON "Bacheos" TO tramos_aplicacion;

CREATE FUNCTION tramos_trazabilidad() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
  IF TG_OP = 'INSERT' THEN
    NEW."FechaDeAlta" := now();
  ELSE
    NEW."FechaDeAlta" := OLD."FechaDeAlta";
    NEW."AutorDelAlta" := OLD."AutorDelAlta";
  END IF;
  NEW."FechaDeModificacion" := now();
  IF NOT pg_has_role(session_user, 'tramos_aplicacion', 'MEMBER') THEN
    IF TG_OP = 'INSERT' THEN
      NEW."AutorDelAlta" := session_user;
    END IF;
    NEW."AutorDeLaModificacion" := session_user;
  END IF;
  RETURN NEW;
END $$;

CREATE TRIGGER "TR_Tramos_Trazabilidad" BEFORE INSERT OR UPDATE ON "Tramos"
  FOR EACH ROW EXECUTE FUNCTION tramos_trazabilidad();

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261209113244_Trazabilidad', '10.0.12');

COMMIT;


[rc=0]

### 4. Pruebas sin base
$ dotnet test EJ-N3.15-Autor-Sin-Suplantacion.slnx --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/tests/EJ-N3.15.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/tests/EJ-N3.15.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 42 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/tests/EJ-N3.15.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)

Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 36 ms - Tramos.Domain.Tests.dll (net10.0)
A total of 1 test files matched the specified pattern.
Test run for /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/tests/EJ-N3.15.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Skipped Contraste_leida_con_seguimiento_el_mismo_cambio_sale_en_un_UPDATE [73 ms]
  Skipped El_alta_con_el_caso_de_uso_pregunta_por_la_ruta_y_por_el_codigo_y_confirma_un_INSERT [73 ms]
  Skipped El_alta_con_una_ruta_que_no_existe_se_rechaza_sin_escribir [73 ms]
  Skipped Falla_las_rutas_leidas_sin_seguimiento_no_se_guardan_si_cambian [73 ms]
  Skipped Falla_sin_migrar_la_base_vacia_no_tiene_tablas_y_el_primer_INSERT_da_42P01 [73 ms]
  Skipped Falla_una_superficie_fuera_del_catalogo_escrita_por_SQL_la_rechaza_la_base_con_23514 [73 ms]
  Skipped Migrar_crea_la_base_le_aplica_Inicial_Bacheos_y_Trazabilidad_y_una_segunda_vez_no_aplica_nada [73 ms]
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
Test run for /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/tests/EJ-N3.15.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    47, Skipped:     0, Total:    47, Duration: 1 s - Tramos.Panel.Tests.dll (net10.0)
  Skipped Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200 [17 ms]
  Skipped Destino_menor_que_el_origen_422_lo_rechaza_el_dominio [18 ms]
  Skipped El_mismo_codigo_otra_vez_422_lo_rechaza_el_caso_de_uso [18 ms]
  Skipped Falta_un_dato_400_sin_llegar_a_la_accion [18 ms]
  Skipped La_ruta_de_la_consulta_se_busca_en_mayusculas_y_sin_espacios("rn9999") [18 ms]
  Skipped La_ruta_de_la_consulta_se_busca_en_mayusculas_y_sin_espacios("%20RN9999%20") [18 ms]
  Skipped Mas_de_tres_decimales_422_lo_rechaza_el_dominio_sin_escribir [18 ms]
  Skipped Sin_codigo_422_lo_rechaza_el_caso_de_uso("{\"codigo\":\"\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [18 ms]
  Skipped Sin_codigo_422_lo_rechaza_el_caso_de_uso("{\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [18 ms]
  Skipped Un_codigo_con_otro_formato_422_lo_rechaza_el_dominio [18 ms]
  Skipped Un_cuerpo_que_no_es_JSON_400 [18 ms]
  Skipped Un_id_que_no_existe_404 [18 ms]
  Skipped Un_verbo_que_el_controlador_no_tiene_405 [18 ms]
  Skipped Una_progresiva_fuera_de_rango_422_lo_rechaza_el_dominio_sin_escribir [18 ms]
  Skipped Una_ruta_que_no_existe_422_lo_rechaza_el_caso_de_uso_sin_escribir [18 ms]
  Skipped Una_superficie_fuera_del_catalogo_400("Ripio") [18 ms]
  Skipped Una_superficie_fuera_del_catalogo_400("pavimentada") [18 ms]
  Skipped Cada_cuenta_de_carga_firma_con_su_nombre [< 1 ms]
  Skipped El_alta_guarda_el_autor_de_la_sesion_y_no_el_del_cuerpo [< 1 ms]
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

Passed!  - Failed:     0, Passed:    11, Skipped:    50, Total:    61, Duration: 970 ms - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

### 5. Pruebas con base
$ export ConnectionStrings__TramosPruebas="Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias"
$ dotnet test EJ-N3.15-Autor-Sin-Suplantacion.slnx --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/tests/EJ-N3.15.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/tests/EJ-N3.15.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 62 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/tests/EJ-N3.15.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)

Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 57 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/tests/EJ-N3.15.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    47, Skipped:     0, Total:    47, Duration: 1 s - Tramos.Panel.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/tests/EJ-N3.15.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    34, Skipped:     0, Total:    34, Duration: 4 s - Tramos.Infrastructure.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    61, Skipped:     0, Total:    61, Duration: 18 s - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

### 6. Lo que imprimen las pruebas del autor
$ dotnet test tests/EJ-N3.15.Tramos.WebAPI.Tests --no-build --filter "FullyQualifiedName~AutorSinSuplantacionTests|FullyQualifiedName~AutorDeLaSesionTests" --logger "console;verbosity=normal"
Test run for /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/tests/EJ-N3.15.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/tests/EJ-N3.15.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 6 of 6 NUnit test cases using Current Discovery mode, Non-Explicit run
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5,"autor":"consulta","autorDelAlta":"admin","autorDeLaModificacion":"admin"}
< 201 Created
< Location: http://localhost/api/tramos/cc39624e-4b11-4dc7-a671-1882d8dd404f

> POST /api/tramos
> {"codigo":"RN99990050","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5,"autor":"consulta","autorDelAlta":"admin","autorDeLaModificacion":"admin"}
< 201 Created
< Location: http://localhost/api/tramos/5b87f4e6-de10-4705-89b0-f85e1019c22d

# RN99990040 en la base: AutorDelAlta = operador, AutorDeLaModificacion = operador, FechaDeAlta = 2026-12-09T13:33:03.0477500+00:00, FechaDeModificacion = 2026-12-09T13:33:03.0477500+00:00; la aplicación se conecta como postgres
# RN99990050 en la base: AutorDelAlta = otra.carga, AutorDeLaModificacion = otra.carga, FechaDeAlta = 2026-12-09T13:33:03.0710410+00:00, FechaDeModificacion = 2026-12-09T13:33:03.0710410+00:00; la aplicación se conecta como postgres
# RN99990020 en la base: AutorDelAlta = siembra.de.prueba, AutorDeLaModificacion = siembra.de.prueba, FechaDeAlta = 2026-12-09T13:33:02.2371230+00:00, FechaDeModificacion = 2026-12-09T13:33:02.2371230+00:00; la aplicación se conecta como postgres

> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5,"autor":"consulta","autorDelAlta":"admin","autorDeLaModificacion":"admin"}
< 201 Created
< Location: http://localhost/api/tramos/d2ed645a-c5b9-42bf-8db2-cfda9f0132be

# RN99990040 en la base: AutorDelAlta = operador, AutorDeLaModificacion = operador, FechaDeAlta = 2026-12-09T13:33:03.3680540+00:00, FechaDeModificacion = 2026-12-09T13:33:03.3680540+00:00; la aplicación se conecta como postgres

IsAuthenticated = True, Name = ana.carga

AltaDeTramoRequest: Codigo, Superficie, ProgresivaOrigenKm, ProgresivaDestinoKm
AltaDeTramoCommand: Codigo, Superficie, ProgresivaOrigenKm, ProgresivaDestinoKm

No hay una persona autenticada en este pedido: sin autor no se escribe.

IsAuthenticated = False, Name = admin
No hay una persona autenticada en este pedido: sin autor no se escribe.

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Cada_cuenta_de_carga_firma_con_su_nombre [1 s]
  Passed El_alta_guarda_el_autor_de_la_sesion_y_no_el_del_cuerpo [282 ms]
  Passed El_autor_es_el_nombre_de_la_persona_autenticada [< 1 ms]
  Passed Ni_el_pedido_de_alta_ni_el_Command_tienen_un_campo_de_autor [< 1 ms]
  Passed Sin_pedido_no_hay_autor [1 ms]
  Passed Un_nombre_sin_autenticacion_no_es_autor [< 1 ms]

Test Run Successful.
Total tests: 6
     Passed: 6
 Total time: 2.9686 Seconds
[rc=0]

### 7. Falla provocada: el autor que manda el cuerpo
$ cp /w/malo/AltaDeTramoRequest.cs src/EJ-N3.15.Tramos.Contracts/AltaDeTramoRequest.cs
[rc=0]
$ cp /w/malo/TramosController.cs src/EJ-N3.15.Tramos.WebAPI/Controllers/TramosController.cs
[rc=0]
$ cp /w/malo/AutorDeLaSesion.cs src/EJ-N3.15.Tramos.WebAPI/Cuentas/AutorDeLaSesion.cs
[rc=0]
$ diff -u /tmp/original/AltaDeTramoRequest.cs src/EJ-N3.15.Tramos.Contracts/AltaDeTramoRequest.cs
--- /tmp/original/AltaDeTramoRequest.cs	2026-12-09 13:31:54.592183719 +0000
+++ src/EJ-N3.15.Tramos.Contracts/AltaDeTramoRequest.cs	2026-12-09 13:33:03.494899478 +0000
@@ -15,4 +15,5 @@
     string? Codigo,
     [Required, AllowedValues("Pavimentada", "NoPavimentada")] string? Superficie,
     [Required] decimal? ProgresivaOrigenKm,
-    [Required] decimal? ProgresivaDestinoKm);
+    [Required] decimal? ProgresivaDestinoKm,
+    string? Autor = null);
[rc=1]
$ diff -u /tmp/original/TramosController.cs src/EJ-N3.15.Tramos.WebAPI/Controllers/TramosController.cs
--- /tmp/original/TramosController.cs	2026-12-09 13:31:54.592183719 +0000
+++ src/EJ-N3.15.Tramos.WebAPI/Controllers/TramosController.cs	2026-12-09 13:33:03.498899636 +0000
@@ -39,6 +39,9 @@
     [Authorize(Policy = Politicas.AltaYModificacion)]
     public async Task<IActionResult> Alta(AltaDeTramoRequest request, CancellationToken ct)
     {
+        if (request.Autor is not null)
+            HttpContext.Items["autor"] = request.Autor;   // «si el cliente dice quién es, le creemos»
+
         Guid id;
         try
         {
[rc=1]
$ diff -u /tmp/original/AutorDeLaSesion.cs src/EJ-N3.15.Tramos.WebAPI/Cuentas/AutorDeLaSesion.cs
--- /tmp/original/AutorDeLaSesion.cs	2026-12-09 13:31:54.592183719 +0000
+++ src/EJ-N3.15.Tramos.WebAPI/Cuentas/AutorDeLaSesion.cs	2026-12-09 13:33:03.498899636 +0000
@@ -13,8 +13,9 @@
 public class AutorDeLaSesion(IHttpContextAccessor accesor) : IAutorActual
 {
     public string NombreDeCuenta =>
-        accesor.HttpContext?.User.Identity is { IsAuthenticated: true, Name: { Length: > 0 } nombre }
+        accesor.HttpContext?.Items["autor"] as string ??
+        (accesor.HttpContext?.User.Identity is { IsAuthenticated: true, Name: { Length: > 0 } nombre }
             ? nombre
             : throw new InvalidOperationException(
-                "No hay una persona autenticada en este pedido: sin autor no se escribe.");
+                "No hay una persona autenticada en este pedido: sin autor no se escribe."));
 }
[rc=1]
$ dotnet test tests/EJ-N3.15.Tramos.WebAPI.Tests --filter "FullyQualifiedName~AutorSinSuplantacionTests|FullyQualifiedName~AutorDeLaSesionTests" --logger "console;verbosity=normal" -v q
Test run for /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/tests/EJ-N3.15.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/tests/EJ-N3.15.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 6 of 6 NUnit test cases using Current Discovery mode, Non-Explicit run
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5,"autor":"consulta","autorDelAlta":"admin","autorDeLaModificacion":"admin"}
< 201 Created
< Location: http://localhost/api/tramos/6cce68e7-7a3a-456f-87b6-767791cea18a

> POST /api/tramos
> {"codigo":"RN99990050","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5,"autor":"consulta","autorDelAlta":"admin","autorDeLaModificacion":"admin"}
< 201 Created
< Location: http://localhost/api/tramos/251c1bec-90da-4178-9aa1-0842acd3378f

# RN99990040 en la base: AutorDelAlta = consulta, AutorDeLaModificacion = consulta, FechaDeAlta = 2026-12-09T13:33:11.4165030+00:00, FechaDeModificacion = 2026-12-09T13:33:11.4165030+00:00; la aplicación se conecta como postgres

  Failed Cada_cuenta_de_carga_firma_con_su_nombre [3 s]
  Error Message:
     Assert.That((await TrazabilidadDeAsync("RN99990040")).AutorDelAlta, Is.EqualTo(Operador))
  String lengths are both 8. Strings differ at index 0.
  Expected: "operador"
  But was:  "consulta"
  -----------^

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AutorSinSuplantacionTests.Cada_cuenta_de_carga_firma_con_su_nombre() in /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/tests/EJ-N3.15.Tramos.WebAPI.Tests/Api/AutorSinSuplantacionTests.cs:line 61
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AutorSinSuplantacionTests.Cada_cuenta_de_carga_firma_con_su_nombre() in /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/tests/EJ-N3.15.Tramos.WebAPI.Tests/Api/AutorSinSuplantacionTests.cs:line 61


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5,"autor":"consulta","autorDelAlta":"admin","autorDeLaModificacion":"admin"}
 < 201 Created
 < Location: http://localhost/api/tramos/6cce68e7-7a3a-456f-87b6-767791cea18a
 
 > POST /api/tramos
 > {"codigo":"RN99990050","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5,"autor":"consulta","autorDelAlta":"admin","autorDeLaModificacion":"admin"}
 < 201 Created
 < Location: http://localhost/api/tramos/251c1bec-90da-4178-9aa1-0842acd3378f
 
 # RN99990040 en la base: AutorDelAlta = consulta, AutorDeLaModificacion = consulta, FechaDeAlta = 2026-12-09T13:33:11.4165030+00:00, FechaDeModificacion = 2026-12-09T13:33:11.4165030+00:00; la aplicación se conecta como postgres


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5,"autor":"consulta","autorDelAlta":"admin","autorDeLaModificacion":"admin"}
< 201 Created
< Location: http://localhost/api/tramos/9cb77c5b-9fc3-40f0-894b-da9176831db1

# RN99990040 en la base: AutorDelAlta = consulta, AutorDeLaModificacion = consulta, FechaDeAlta = 2026-12-09T13:33:11.9007540+00:00, FechaDeModificacion = 2026-12-09T13:33:11.9007540+00:00; la aplicación se conecta como postgres

IsAuthenticated = True, Name = ana.carga

AltaDeTramoRequest: Codigo, Superficie, ProgresivaOrigenKm, ProgresivaDestinoKm, Autor

No hay una persona autenticada en este pedido: sin autor no se escribe.

IsAuthenticated = False, Name = admin
No hay una persona autenticada en este pedido: sin autor no se escribe.

NUnit Adapter 5.0.0.0: Test execution complete
  Failed El_alta_guarda_el_autor_de_la_sesion_y_no_el_del_cuerpo [435 ms]
  Error Message:
     el autor del alta es la cuenta de la sesión
Assert.That(fila.AutorDelAlta, Is.EqualTo(Operador))
  String lengths are both 8. Strings differ at index 0.
  Expected: "operador"
  But was:  "consulta"
  -----------^

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AutorSinSuplantacionTests.El_alta_guarda_el_autor_de_la_sesion_y_no_el_del_cuerpo() in /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/tests/EJ-N3.15.Tramos.WebAPI.Tests/Api/AutorSinSuplantacionTests.cs:line 33
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AutorSinSuplantacionTests.El_alta_guarda_el_autor_de_la_sesion_y_no_el_del_cuerpo() in /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/tests/EJ-N3.15.Tramos.WebAPI.Tests/Api/AutorSinSuplantacionTests.cs:line 33


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5,"autor":"consulta","autorDelAlta":"admin","autorDeLaModificacion":"admin"}
 < 201 Created
 < Location: http://localhost/api/tramos/9cb77c5b-9fc3-40f0-894b-da9176831db1
 
 # RN99990040 en la base: AutorDelAlta = consulta, AutorDeLaModificacion = consulta, FechaDeAlta = 2026-12-09T13:33:11.9007540+00:00, FechaDeModificacion = 2026-12-09T13:33:11.9007540+00:00; la aplicación se conecta como postgres


  Passed El_autor_es_el_nombre_de_la_persona_autenticada [< 1 ms]
  Failed Ni_el_pedido_de_alta_ni_el_Command_tienen_un_campo_de_autor [4 ms]
  Error Message:
     Assert.That(campos, Has.None.Contains("Autor"))
  Expected: no item String containing "Autor"
  But was:  < "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "Autor" >
  First non-matching item at index [4]:  "Autor"

  Stack Trace:
     at Tramos.WebAPI.Tests.AutorDeLaSesionTests.Ni_el_pedido_de_alta_ni_el_Command_tienen_un_campo_de_autor() in /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/tests/EJ-N3.15.Tramos.WebAPI.Tests/AutorDeLaSesionTests.cs:line 62

1)    at Tramos.WebAPI.Tests.AutorDeLaSesionTests.Ni_el_pedido_de_alta_ni_el_Command_tienen_un_campo_de_autor() in /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/tests/EJ-N3.15.Tramos.WebAPI.Tests/AutorDeLaSesionTests.cs:line 62


  Standard Output Messages:
 AltaDeTramoRequest: Codigo, Superficie, ProgresivaOrigenKm, ProgresivaDestinoKm, Autor


  Passed Sin_pedido_no_hay_autor [1 ms]
  Passed Un_nombre_sin_autenticacion_no_es_autor [< 1 ms]

Test Run Failed.
Total tests: 6
     Passed: 3
     Failed: 3
 Total time: 4.5216 Seconds
[rc=1]

### 7b. La misma API mala, con la suite entera (con base): ¿qué otras pruebas la detectan?
$ dotnet test EJ-N3.15-Autor-Sin-Suplantacion.slnx 2>&1 | grep -E "^(Passed|Failed)!|^\s+Failed |^\s+Passed |^Total tests|^\s+(Passed|Failed): "
Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 77 ms - Tramos.Application.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 21 ms - Tramos.Domain.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    34, Skipped:     0, Total:    34, Duration: 4 s - Tramos.Infrastructure.Tests.dll (net10.0)
  Failed Cada_cuenta_de_carga_firma_con_su_nombre [505 ms]
  Failed El_alta_guarda_el_autor_de_la_sesion_y_no_el_del_cuerpo [322 ms]
  Failed Ni_el_pedido_de_alta_ni_el_Command_tienen_un_campo_de_autor [2 ms]
Failed!  - Failed:     3, Passed:    58, Skipped:     0, Total:    61, Duration: 18 s - Tramos.WebAPI.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    47, Skipped:     0, Total:    47, Duration: 828 ms - Tramos.Panel.Tests.dll (net10.0)
[rc=0]
$ cp /tmp/original/AltaDeTramoRequest.cs src/EJ-N3.15.Tramos.Contracts/AltaDeTramoRequest.cs
[rc=0]
$ cp /tmp/original/TramosController.cs src/EJ-N3.15.Tramos.WebAPI/Controllers/TramosController.cs
[rc=0]
$ cp /tmp/original/AutorDeLaSesion.cs src/EJ-N3.15.Tramos.WebAPI/Cuentas/AutorDeLaSesion.cs
[rc=0]
$ cmp /tmp/original/AltaDeTramoRequest.cs src/EJ-N3.15.Tramos.Contracts/AltaDeTramoRequest.cs
[rc=0]
$ cmp /tmp/original/TramosController.cs src/EJ-N3.15.Tramos.WebAPI/Controllers/TramosController.cs
[rc=0]
$ cmp /tmp/original/AutorDeLaSesion.cs src/EJ-N3.15.Tramos.WebAPI/Cuentas/AutorDeLaSesion.cs
[rc=0]

### 8. Falla provocada: la API no registra de dónde sale el autor
$ sed -i "/AddScoped<IAutorActual, AutorDeLaSesion>/d" src/EJ-N3.15.Tramos.WebAPI/Program.cs
[rc=0]
$ diff /tmp/original/Program.cs src/EJ-N3.15.Tramos.WebAPI/Program.cs
20d19
< builder.Services.AddScoped<IAutorActual, AutorDeLaSesion>();
[rc=1]
$ dotnet test tests/EJ-N3.15.Tramos.WebAPI.Tests --filter "FullyQualifiedName~AutorSinSuplantacionTests.El_alta_guarda|FullyQualifiedName~AltaYConsultaTests.Alta_valida" --logger "console;verbosity=normal" -v q
Test run for /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/tests/EJ-N3.15.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/tests/EJ-N3.15.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 500 Internal Server Error
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-8edcb993ad795a8c4547a432d9b7c0f2-47174a4b76ac57b3-00"}


  Failed Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200 [2 s]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.Created))
  Expected: Created
  But was:  InternalServerError

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200() in /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/tests/EJ-N3.15.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 22
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200() in /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/tests/EJ-N3.15.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 22


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 500 Internal Server Error
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-8edcb993ad795a8c4547a432d9b7c0f2-47174a4b76ac57b3-00"}
 


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5,"autor":"consulta","autorDelAlta":"admin","autorDeLaModificacion":"admin"}
< 500 Internal Server Error
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-85c37d9f8bccdc57b68a50595573b5bf-efffa4c6709c4720-00"}


NUnit Adapter 5.0.0.0: Test execution complete
  Failed El_alta_guarda_el_autor_de_la_sesion_y_no_el_del_cuerpo [351 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.Created))
  Expected: Created
  But was:  InternalServerError

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AutorSinSuplantacionTests.El_alta_guarda_el_autor_de_la_sesion_y_no_el_del_cuerpo() in /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/tests/EJ-N3.15.Tramos.WebAPI.Tests/Api/AutorSinSuplantacionTests.cs:line 30
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AutorSinSuplantacionTests.El_alta_guarda_el_autor_de_la_sesion_y_no_el_del_cuerpo() in /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/tests/EJ-N3.15.Tramos.WebAPI.Tests/Api/AutorSinSuplantacionTests.cs:line 30


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5,"autor":"consulta","autorDelAlta":"admin","autorDeLaModificacion":"admin"}
 < 500 Internal Server Error
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-85c37d9f8bccdc57b68a50595573b5bf-efffa4c6709c4720-00"}
 



Test Run Failed.
Total tests: 2
     Failed: 2
 Total time: 3.9106 Seconds
[rc=1]

### 8b. La base después del 500 (desde otro contenedor, con psql; la deja la última prueba del paso 8)
$ docker run --rm --network container:ej-n3-15-pg -e PGPASSWORD=guias postgis/postgis:18-3.7 psql -h localhost -U postgres -d tramos_pruebas_api -c '…'
  SELECT count(*) AS filas_rn99990040 FROM "Tramos" WHERE "Codigo" = 'RN99990040';
  SELECT "Codigo", "AutorDelAlta" FROM "Tramos" ORDER BY 1;
  SELECT grantee, table_name, string_agg(privilege_type, ', ' ORDER BY privilege_type) AS permisos
    FROM information_schema.role_table_grants
   WHERE grantee IN ('tramos_aplicacion', 'tramos_qgis') GROUP BY 1, 2 ORDER BY 1, 2;
 filas_rn99990040 
------------------
                0
(1 row)

   Codigo   |   AutorDelAlta    
------------+-------------------
 RN99990020 | siembra.de.prueba
 RN99990030 | siembra.de.prueba
(2 rows)

      grantee      | table_name |        permisos        
-------------------+------------+------------------------
 tramos_aplicacion | Bacheos    | INSERT, SELECT, UPDATE
 tramos_aplicacion | Rutas      | SELECT
 tramos_aplicacion | Tramos     | INSERT, SELECT, UPDATE
 tramos_aplicacion | Zonas      | SELECT
 tramos_qgis       | Rutas      | SELECT
 tramos_qgis       | Tramos     | INSERT, SELECT, UPDATE
 tramos_qgis       | Zonas      | SELECT
(7 rows)

[rc=0]
$ cp /tmp/original/Program.cs src/EJ-N3.15.Tramos.WebAPI/Program.cs
[rc=0]
$ cmp /tmp/original/Program.cs src/EJ-N3.15.Tramos.WebAPI/Program.cs
[rc=0]

### 9. Estado final: los archivos como el original, compila
$ dotnet build EJ-N3.15-Autor-Sin-Suplantacion.slnx -v q -nologo

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.61
[rc=0]
2026-12-09T13:36:36+00:00
```
