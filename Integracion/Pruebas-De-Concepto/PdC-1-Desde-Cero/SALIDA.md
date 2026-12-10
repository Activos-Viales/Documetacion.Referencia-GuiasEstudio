# PdC-1 · Desde cero — salida

## Índice

1. [Qué se corrió](#1-qué-se-corrió)
2. [Resultado, paso por paso](#2-resultado-paso-por-paso)
3. [Lo que muestra](#3-lo-que-muestra)
4. [Lo que esta corrida no prueba](#4-lo-que-esta-corrida-no-prueba)
5. [Salida](#5-salida)
6. [Cómo se reproduce](#6-cómo-se-reproduce)

## 1. Qué se corrió

- **Fecha:** 2026-12-10, de 01:47:15 a 01:55:34 (hora de Argentina), en un equipo Linux con Docker Engine 29.10.1 y Docker Compose v5.8.1.
- **A. La prueba:** `pruebas/desde-cero.sh` tal cual, con un `git clone --branch id1-i5` del repositorio local (`1ccaf82`; el árbol de `Integracion/ID-1-Compromiso-Desde-Cero` es `10d3de7`), en un directorio nuevo fuera del repositorio, y un archivo de variables también afuera, con claves al azar, `ETIQUETA_ID1=i5-cero`, la API en el puerto 8380 y el panel en el 8381.
- **El archivo de Compose de más (`-f`)**, fuera del repositorio: CPU, memoria y las etiquetas del equipo para cada servicio, y **una espera más larga para la base** (`healthcheck: {start_period: 600s}`). Esa espera sí cambia un servicio: se puso porque, en las corridas de I5 de la misma noche, con otras corridas a la vez, los guiones de inicio de la base tardaron cuatro minutos y el primer `up -d --wait` falló (`SALIDA-I5.md` de ID-1). En esta corrida la base estuvo sana en menos de 20 s, así que no hizo falta. Al servicio de las pruebas le llegaron los límites por `INTEGRACION_EXTRA`.
- **B. La falla provocada que separa un volumen cargado:** con el mismo nombre de proyecto, `guias-id1-cero`, un `up -d --wait` **sin pruebas**, con las imágenes `tramos-*:i5` que ya estaban en el equipo; sobre ese volumen, la prueba `DesdeCero`; después `down` sin `-v`, y `desde-cero.sh` otra vez, con otro directorio nuevo.
- **Imágenes base:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, `mcr.microsoft.com/dotnet/aspnet:10.0.14` y `postgis/postgis:18-3.7`, que ya estaban en el equipo y no se bajaron.

## 2. Resultado, paso por paso

| Paso | Qué | Resultado |
| --- | --- | --- |
| 0 | el directorio, el volumen y las imágenes, antes | no existen |
| 1 | el clon limpio | `git status --short --ignored` vacío; ni `bin`, ni `obj`, ni `.env` |
| 2 | `build --no-cache` | rc 0; las dos imágenes, creadas a las 01:48:28, después del inicio |
| 3 | `up -d --wait` | rc 0; los dos volúmenes, creados a las 01:48:31 por este `up` |
| 4 | HC-9, primera cláusula, con la cuenta de la API | las cinco migraciones, de `Inicial` a `CatalogoV1`; 2 zonas, 3 rutas, 23 tramos y 1 bacheo; los valores del catálogo; las rutas de la zona 1, RN9998 y RN9999 |
| 5 | HC-9, segunda cláusula: `probar.sh` | rc 0: **96 bien, 0 mal** |
| 6 | HC-9, tercera cláusula: `run --rm integracion` | `Base`: 109 en verde; las de la cuenta de la aplicación: 8 en verde; **`DesdeCero`: 3 en verde y 2 en rojo**. El guion muestra `rc=0` porque `integracion.sh` termina cada `dotnet test` con `|| true` |
| 7 | la falla provocada del guion: `down` sin `-v`, `up` y `DesdeCero` | rc 1, lo esperado: rojo, porque RN99989000 ya existe (422) y el conjunto de ejemplo ya fue cambiado |
| 8 | al terminar | `down -v`, las dos imágenes borradas, ningún contenedor ni volumen del proyecto |
| B.1 | `up -d --wait` sin pruebas, con imágenes que ya estaban | rc 0; el volumen, creado a las 01:54:33 |
| B.2 | `DesdeCero` sobre ese volumen cargado | el conjunto de ejemplo, las migraciones, PostGIS y la semilla del catálogo, **en verde**; el recorrido, en rojo por el mismo defecto de la prueba que en el paso 6 |
| B.3 | `desde-cero.sh` con el volumen cargado | **`ALTO: hay un volumen previo`**, rc 3, en el paso 0 |

**Las dos rojas del paso 6.** `HC9_el_conjunto_de_ejemplo_esta_en_la_base_sin_pasos_a_mano` lee RN99990030 con la superficie 1 y el bacheo del km 3,25 con 2,10 m² y reparado: son los cambios que hizo `probar.sh` en el paso 5, sobre la misma base. `HC9_las_rutas_de_la_zona_1_el_alta_la_modificacion_y_la_consulta_de_un_tramo_funcionan` falla al leer el id del alta: la API responde `201` sin cuerpo (el id va en `Location`) y la prueba hace `JsonDocument.Parse` del cuerpo vacío. Las dos son de la prueba y del orden de los pasos, no del sistema levantado: el alta respondió 201, y el paso 7 encuentra RN99989000 ya escrito.

## 3. Lo que muestra

- **El sistema de `id1-i5` levanta desde un clon limpio, con contenedores y sin pasos a mano:** imágenes nuevas, volúmenes nuevos, la base migrada y sembrada sola (paso 4) y `probar.sh` 96 de 96 (paso 5). Es la primera cláusula del cierre, con el límite de «otra computadora» de la sección 4.
- **Lo que separa un volumen cargado es el paso 0, no la prueba `DesdeCero`** (B). Sobre un volumen cargado por un `up` sin pruebas, `DesdeCero` da verde en todo lo que mira de la base: un sistema así pasaría esa prueba. El guion se detiene antes, en el paso 0, porque el volumen existe. La fecha de los volúmenes (paso 3) también lo muestra, pero el guion sólo la imprime: no la compara con el inicio.
- **El rojo del paso 7 no separa nada:** viene de lo que escribieron los pasos 5 y 6 de la misma corrida.

## 4. Lo que esta corrida no prueba

- **Otra computadora.** Es el mismo equipo, con un clon nuevo, otro nombre de proyecto y sin volumen ni imagen del sistema. Las imágenes base ya estaban y no se bajaron. La prueba en otra máquina es el ensayo de E4 entre pares.
- **La tercera cláusula de HC-9 en verde.** Las pruebas de integración de cada escritura pasan (109 y 8), pero `DesdeCero` queda con dos rojas hasta que la prueba del recorrido tome el id de `Location` y `probar.sh` y `DesdeCero` corran cada una sobre su base nueva.
- **Que el guion se detenga cuando falla una prueba de integración:** con `|| true` en `integracion.sh`, el paso 6 dice `rc=0` con dos rojas.
- **El panel con un navegador.**

## 5. Salida

Recortada: se sacan el aviso de `git` sobre el estado «detached HEAD», las líneas de restauración y de compilación de `dotnet`, los «No test matches», las pilas de llamadas y las líneas vacías. La clave de la cuenta de prueba y los `traceId` van tapados con `…`, y los directorios nuevos, como `<directorio nuevo>`.

### A. desde-cero.sh

```text
===== 0. el equipo, antes: sin directorio, sin volumen y sin imagen · 01:47:15
2026-12-10 01:47:15 -0300
$ ls -d <directorio nuevo>
ls: no se puede acceder a '<directorio nuevo>': No existe el fichero o el directorio
$ docker volume ls --filter name=guias-id1-cero
DRIVER    VOLUME NAME
$ docker image ls tramos-api:i5-cero tramos-panel:i5-cero
(ninguna)
===== 1. el clon limpio · 01:47:15
$ git clone --branch id1-i5 <repositorio> <directorio nuevo>
$ git status --short --ignored
(fin)
$ git rev-parse HEAD HEAD:Integracion/ID-1-Compromiso-Desde-Cero
1ccaf8296737a03999930747469e70733eecb54b
10d3de7a7aea17f3163c03f57b7d3bc28a4e46b7
$ find . -name bin -o -name obj -o -name '*.env'
(fin)
===== 2. las imágenes, sin caché · 01:47:16
$ docker compose -p guias-id1-cero --env-file <variables> -f compose.yaml -f pruebas/cuentas-de-prueba.yaml build --no-cache
 Image tramos-api:i5-cero Built 
 Image tramos-panel:i5-cero Built 
rc=0
tramos-api:i5-cero creada 2026-12-10T01:48:28.923119468-03:00
tramos-panel:i5-cero creada 2026-12-10T01:48:28.279812369-03:00
===== 3. el sistema, desde cero: up · 01:48:31
$ docker compose ... up -d --wait
 Volume guias-id1-cero_datos Creating 
 Volume guias-id1-cero_claves Creating 
 Network guias-id1-cero_default Creating 
 Volume guias-id1-cero_datos Created 
 Volume guias-id1-cero_claves Created 
 Network guias-id1-cero_default Created 
 Container guias-id1-cero-db-1 Creating 
 Container guias-id1-cero-db-1 Created 
 Container guias-id1-cero-api-1 Creating 
 Container guias-id1-cero-api-1 Created 
 Container guias-id1-cero-panel-1 Creating 
 Container guias-id1-cero-panel-1 Created 
 Container guias-id1-cero-db-1 Starting 
 Container guias-id1-cero-db-1 Started 
 Container guias-id1-cero-db-1 Waiting 
 Container guias-id1-cero-db-1 Healthy 
 Container guias-id1-cero-api-1 Starting 
 Container guias-id1-cero-api-1 Started 
 Container guias-id1-cero-panel-1 Starting 
 Container guias-id1-cero-panel-1 Started 
 Container guias-id1-cero-panel-1 Waiting 
 Container guias-id1-cero-db-1 Waiting 
 Container guias-id1-cero-api-1 Waiting 
 Container guias-id1-cero-api-1 Healthy 
 Container guias-id1-cero-panel-1 Healthy 
 Container guias-id1-cero-db-1 Healthy 
rc=0
guias-id1-cero_datos creado 2026-12-10T01:48:31-03:00
guias-id1-cero_claves creado 2026-12-10T01:48:31-03:00
===== 4. HC-9, primera cláusula: la base se creó, se migró y se sembró sola · 01:48:51
$ psql -U tramos_app -d tramos -c 'select "MigrationId" from "__EFMigrationsHistory" order by 1'
20261209052518_Inicial
20261209054648_Bacheos
20261209113244_Trazabilidad
20261209224918_TrazabilidadDelBacheo
20261209233015_CatalogoV1
$ psql -U tramos_app -d tramos -c 'select count(*) as zonas, (select count(*) from "Rutas") as rutas, (select count(*) from "Tramos") as tramos, (select count(*) from "Bacheos") as bacheos from "Zonas"'
2|3|23|1
$ psql -U tramos_app -d tramos -c 'select "Codigo", "Nombre" from "Superficies" union all select "Codigo", "Nombre" from "EstadosDeBacheo" order by 1, 2'
1|Detectado
1|Pavimentada
2|NoPavimentada
2|Reparado
$ psql -U tramos_app -d tramos -c 'select "Codigo" from "Rutas" where "ZonaId" = 1 order by 1'
RN9998
RN9999
===== 5. HC-9, segunda cláusula: las pruebas del sistema (zonas y rutas, tramo, bacheo, niveles y autor) · 01:48:52
$ bash pruebas/probar.sh 8380 8381 <variables>
=== 0. I4 · el ingreso con las cuentas de prueba (nivel 1, consulta; nivel 2, carga)
=== 1. HC-1 · zonas y rutas
=== 2. HC-2 · el alta de un tramo con su superficie
=== 3. HC-3 · un tramo y los tramos de una ruta
=== 4. HC-4 · modificar un tramo
=== 5. HC-5 · el alta de un bacheo sobre un tramo
=== 6. HC-6 · modificar un bacheo
=== 7. La cuenta de la API en la base
=== 8. La pantalla, que lee de la API
=== 9. Sin la API, el panel no lee
=== 10. I4 · la porción C: los niveles en el servidor y el autor de la sesión (HC-7 y HC-8)
comprobaciones: 96 bien, 0 mal
rc=0
===== 6. HC-9, tercera cláusula: las pruebas de integración contra el PostGIS del sistema · 01:49:07
$ docker compose ... -f pruebas/integracion.yaml run --rm integracion
$ dotnet test ID-1-Compromiso-Desde-Cero.slnx --filter Category=Base
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
Passed!  - Failed:     0, Passed:   109, Skipped:     0, Total:   109, Duration: 1 m 19 s - Tramos.WebAPI.Tests.dll (net10.0)
$ dotnet test tests/ID-1.Tramos.WebAPI.Tests --no-build --filter "Category=Base&(FullyQualifiedName~AltaDeBacheo|FullyQualifiedName~ModificacionDelBacheo)" --logger "console;verbosity=normal"
  Passed TC502_Una_progresiva_fuera_del_tramo_se_rechaza_diciendo_entre_que_progresivas [3 s]
  Passed Alta_valida_201_y_la_consulta_lo_muestra_detectado_en_su_tramo [1 s]
  Passed Sin_area_400_lo_rechaza_el_contrato_antes_del_caso_de_uso [417 ms]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","13","1.80","progresivaKm","El bacheo tiene que estar dentro del tramo: entre ") [514 ms]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","3.25","0","areaM2","El área del bacheo tiene que ser mayor que cero.") [434 ms]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","3.25","1.234","areaM2","El área del bacheo admite hasta dos decimales.") [872 ms]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","3.25","100000","areaM2","El área del bacheo no puede pasar de 99999.99 m².") [757 ms]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990099","3.25","1.80","tramo","No existe el tramo RN99990099.") [518 ms]
  Passed Corregir_el_area_a_2_10_204_y_la_consulta_muestra_el_area_nueva [1 s]
  Passed Marcar_reparado_204_y_otra_vez_422_con_el_dato_estado [1 s]
  Passed Sin_area_400_lo_rechaza_el_contrato [572 ms]
  Passed Un_area_que_rompe_el_diccionario_422_con_el_dato_y_sin_guardar("0","El área del bacheo tiene que ser mayor que cero.") [847 ms]
  Passed Un_area_que_rompe_el_diccionario_422_con_el_dato_y_sin_guardar("1.234","El área del bacheo admite hasta dos decimales.") [764 ms]
  Passed Un_area_que_rompe_el_diccionario_422_con_el_dato_y_sin_guardar("100000","El área del bacheo no puede pasar de 99999.99 m².") [382 ms]
  Passed Un_bacheo_que_no_existe_404_en_las_dos_operaciones [576 ms]
$ dotnet test tests/ID-1.Tramos.WebAPI.Tests --no-build --filter "Category=Base&(FullyQualifiedName~Ingreso|FullyQualifiedName~Matriz|FullyQualifiedName~Autor|FullyQualifiedName~PrimerAdministrador|FullyQualifiedName~ZonasYRutas)" --logger "console;verbosity=normal"
  Passed El_alta_del_bacheo_queda_a_nombre_de_la_sesion_y_no_del_cuerpo [3 s]
  Passed El_alta_del_tramo_queda_a_nombre_de_la_sesion_y_no_del_cuerpo [899 ms]
  Passed La_modificacion_del_bacheo_queda_a_nombre_de_la_sesion_y_no_reescribe_el_alta [619 ms]
  Passed La_modificacion_del_tramo_queda_a_nombre_de_la_sesion_y_no_reescribe_el_alta [468 ms]
  Passed Cada_cuenta_de_carga_firma_con_su_nombre [663 ms]
  Passed El_alta_guarda_el_autor_de_la_sesion_y_no_el_del_cuerpo [4 s]
  Passed Con_la_cookie_del_ingreso_la_misma_consulta_responde_200 [832 ms]
  Passed La_salida_le_pide_al_navegador_que_borre_la_cookie [915 ms]
  Passed La_sesion_dice_a_quien_reconoce_la_API [609 ms]
  Passed Sin_cookie_la_consulta_responde_401_y_no_redirige [666 ms]
  Passed Un_ingreso_rechazado_da_401_sin_cookie_y_sin_decir_que_fallo("operador","Clave-equivocada-1") [628 ms]
  Passed Un_ingreso_rechazado_da_401_sin_cookie_y_sin_decir_que_fallo("nadie","Clave-equivocada-1") [466 ms]
  Passed Una_cookie_alterada_da_401 [568 ms]
  Passed Consultar las zonas [2 s]
  Passed Consultar una zona [781 ms]
  Passed Consultar las rutas de una zona [743 ms]
  Passed Consultar las rutas [640 ms]
  Passed Consultar una ruta [434 ms]
  Passed Consultar un tramo [492 ms]
  Passed Consultar los tramos de una ruta [907 ms]
  Passed Dar de alta un tramo [983 ms]
  Passed Modificar un tramo [1 s]
  Passed Consultar un bacheo [508 ms]
  Passed Consultar los bacheos [395 ms]
  Passed Dar de alta un bacheo [565 ms]
  Passed Modificar un bacheo: el área [448 ms]
  Passed Modificar un bacheo: reparado [937 ms]
  Passed Consultar la trazabilidad de un tramo [1 s]
  Passed Consultar la trazabilidad de un bacheo [2 s]
  Passed La_baja_del_tramo_no_la_fija_la_matriz_y_va_con_la_carga [488 ms]
  Passed Consultar_los_tramos_de_una_ruta(Nivel1,200) [1 s]
  Passed Consultar_los_tramos_de_una_ruta(Nivel2,200) [943 ms]
  Passed Consultar_los_tramos_de_una_ruta(SinIdentificar,401) [519 ms]
  Passed Consultar_un_tramo(Nivel1,200) [713 ms]
  Passed Consultar_un_tramo(Nivel2,200) [547 ms]
  Passed Consultar_un_tramo(SinIdentificar,401) [323 ms]
  Passed Dar_de_alta_un_tramo(Nivel1,403) [562 ms]
  Passed Dar_de_alta_un_tramo(Nivel2,201) [1 s]
  Passed Dar_de_alta_un_tramo(SinIdentificar,401) [558 ms]
  Passed El_403_es_un_ProblemDetails_sin_redireccion [445 ms]
  Passed La_autorizacion_va_antes_que_la_validacion(ruta que no existe) [752 ms]
  Passed La_autorizacion_va_antes_que_la_validacion(código fuera del diccionario) [421 ms]
  Passed La_autorizacion_va_antes_que_la_validacion(falta un dato) [428 ms]
  Passed La_sesion_no_pide_nivel_la_cubre_la_politica_de_respaldo [395 ms]
  Passed Con_cuentas_no_crea_otra [366 ms]
  Passed La_primera_cuenta_tiene_el_nivel_4_y_como_es_acumulativo_da_de_alta [1 s]
  Passed Las_cuentas_de_ejemplo_se_crean_con_su_nivel_y_una_sola_vez [2 s]
  Passed Sin_configuracion_no_hace_nada [374 ms]
  Passed Sin_cuentas_crea_la_primera_y_despues_ya_no [464 ms]
  Passed Una_clave_que_no_cumple_la_politica_no_crea_la_cuenta [392 ms]
  Passed HC1_crear_cambiar_o_borrar_una_zona_o_una_ruta_no_existe_405_para_los_dos_niveles("POST","/api/zonas","{\"numero\":3,\"nombre\":\"Zona Este\"}") [797 ms]
  Passed HC1_crear_cambiar_o_borrar_una_zona_o_una_ruta_no_existe_405_para_los_dos_niveles("PUT","/api/zonas/1","{\"numero\":1,\"nombre\":\"Otra\"}") [617 ms]
  Passed HC1_crear_cambiar_o_borrar_una_zona_o_una_ruta_no_existe_405_para_los_dos_niveles("DELETE","/api/zonas/2",null) [515 ms]
  Passed HC1_crear_cambiar_o_borrar_una_zona_o_una_ruta_no_existe_405_para_los_dos_niveles("POST","/api/rutas","{\"codigo\":\"RN9997\",\"nombre\":\"Otra\",\"zona\":1}") [397 ms]
  Passed HC1_crear_cambiar_o_borrar_una_zona_o_una_ruta_no_existe_405_para_los_dos_niveles("PUT","/api/rutas/RN9999","{\"codigo\":\"RN9999\",\"nombre\":\"Otra\",\"zona\":1}") [729 ms]
  Passed HC1_crear_cambiar_o_borrar_una_zona_o_una_ruta_no_existe_405_para_los_dos_niveles("DELETE","/api/rutas/RH0001",null) [541 ms]
  Passed HC1_las_rutas_de_la_zona_1_son_RN9998_y_RN9999_y_no_RH0001 [446 ms]
  Passed HC1_las_zonas_se_ven_con_su_numero_y_su_nombre [373 ms]
  Passed Una_zona_que_no_existe_404_tambien_al_pedir_sus_rutas [319 ms]
$ dotnet test tests/ID-1.Tramos.PostGIS.Tests --no-build --filter Category=CuentaDeLaApp --logger "console;verbosity=normal"
Bacheos 8ef0dcda-6756-4b1e-8fff-f124c5c9bb6e: alta ana.carga 2026-12-10T04:53:18.8866420+00:00; modificación ana.carga 2026-12-10T04:53:18.8866420+00:00
Bacheos 8ef0dcda-6756-4b1e-8fff-f124c5c9bb6e: alta ana.carga 2026-12-10T04:53:18.8866420+00:00; modificación beto.carga 2026-12-10T04:53:18.9296380+00:00
Tramos 46ae97e4-395d-41c7-b123-ccdcf20f4174: alta ana.carga 2026-12-10T04:53:18.9392210+00:00; modificación ana.carga 2026-12-10T04:53:18.9392210+00:00
Tramos 46ae97e4-395d-41c7-b123-ccdcf20f4174: alta ana.carga 2026-12-10T04:53:18.9392210+00:00; modificación beto.carga 2026-12-10T04:53:18.9506510+00:00
DELETE FROM "Bacheos" → 42501 permission denied for table Bacheos
DELETE FROM "Tramos" WHERE "Codigo" = 'RH00010010' → 42501 permission denied for table Tramos
ALTER TABLE "Bacheos" DISABLE TRIGGER "TR_Bacheos_Trazabilidad" → 42501 must be owner of table Bacheos
Bacheos a558da89-cb54-454a-b5a7-c72a1bc90e6a: alta ana.carga 2026-12-10T04:53:18.9893240+00:00; modificación ana.carga 2026-12-10T04:53:18.9893240+00:00
cuenta tramos_app; superusuario False; en tramos_aplicacion True
23502: null value in column "AutorDeLaModificacion" of relation "Bacheos" violates not-null constraint
DETAIL: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
  Passed El_alta_y_la_modificacion_del_bacheo_guardan_el_autor_de_cada_una_y_la_fecha_de_la_base [1 s]
  Passed El_alta_y_la_modificacion_del_tramo_guardan_el_autor_de_cada_una_y_la_fecha_de_la_base [18 ms]
  Passed No_borra_bacheos [10 ms]
  Passed No_borra_tramos [< 1 ms]
  Passed No_apaga_el_disparador_del_bacheo [14 ms]
  Passed La_fecha_que_manda_quien_escribe_no_cuenta_en_el_bacheo_la_pone_la_base [5 ms]
  Passed La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion [50 ms]
  Passed Sin_autor_no_se_escribe_un_bacheo [13 ms]
Total tests: 8
     Passed: 8
 Total time: 1.7361 Seconds
$ dotnet test tests/ID-1.Tramos.PostGIS.Tests --no-build --filter Category=DesdeCero --logger "console;verbosity=normal"
> SELECT "Id", "Nombre" FROM "Zonas" ORDER BY 1
< 1 Zona Norte
< 2 Zona Sur
> SELECT "Codigo", "ZonaId" FROM "Rutas" ORDER BY 1
< RH0001 2
< RN9998 1
< RN9999 1
> SELECT "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "AutorDelAlta" FROM "Tramos" WHERE "Codigo" IN ('RN99990020', 'RN99990030') ORDER BY 1
< RN99990020 1 0.000 12.500 tramos_duenio
< RN99990030 1 12.500 20.000 tramos_duenio
> SELECT t."Codigo", b."ProgresivaKm", b."AreaM2", b."Estado" FROM "Bacheos" b JOIN "Tramos" t ON t."Id" = b."TramoId" WHERE t."Codigo" = 'RN99990020' ORDER BY 2
< RN99990020 3.250 2.10 2
< RN99990020 3.750 2.40 1
< RN99990020 5.500 0.75 1
> SELECT current_setting('server_version_num'), postgis_lib_version()
< 180007 3.7.0
> SELECT ST_AsText(ST_MakeLine(ST_MakePoint(0, 0), ST_MakePoint(1, 1)))
< LINESTRING(0 0,1 1)
en el código: 20261209052518_Inicial, 20261209054648_Bacheos, 20261209113244_Trazabilidad, 20261209224918_TrazabilidadDelBacheo, 20261209233015_CatalogoV1
aplicadas en la base: 20261209052518_Inicial, 20261209054648_Bacheos, 20261209113244_Trazabilidad, 20261209224918_TrazabilidadDelBacheo, 20261209233015_CatalogoV1
pendientes: ninguna
> SELECT "Codigo", "Nombre" FROM "Superficies" ORDER BY 1
< 1 Pavimentada
< 2 NoPavimentada
> SELECT "Codigo", "Nombre" FROM "EstadosDeBacheo" ORDER BY 1
< 1 Detectado
< 2 Reparado
> SELECT "Codigo", "Nombre" FROM "TiposDeActivo" ORDER BY 1
< 1 Bacheo o daño de pavimento
< 2 Señal horizontal
< 3 Señal vertical
< 4 Banquina
< 5 Alcantarilla
< 6 Defensa
> POST api/cuentas/ingreso {"usuario":"carga","clave":"…"}
< 204
> GET api/zonas/1/rutas
< 200 [{"codigo":"RN9998","nombre":"Ruta del puerto","zona":1},{"codigo":"RN9999","nombre":"Ruta de ejemplo","zona":1}]
> POST api/tramos {"codigo":"RN99989000","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5.5}
< 201
  Failed HC9_el_conjunto_de_ejemplo_esta_en_la_base_sin_pasos_a_mano [197 ms]
  Error Message:
   Multiple failures or warnings in test:
  1)   Assert.That(tramos, Is.EqualTo(new[] { "RN99990020 1 0.000 12.500 tramos_duenio", "RN99990030 2 12.500 20.000 tramos_duenio" }))
  Expected is <System.String[2]>, actual is <System.Collections.Generic.List`1[System.String]> with 2 elements
  Values differ at index [1]
  String lengths are both 40. Strings differ at index 11.
  Expected: < "RN99990020 1 0.000 12.500 tramos_duenio", "RN99990030 2 12.500 20.000 tramos_duenio" >
  But was:  < "RN99990020 1 0.000 12.500 tramos_duenio", "RN99990030 1 12.500 20.000 tramos_duenio" >
  First non-matching item at index [1]: "RN99990030 2 12.500 20.000 tramos_duenio"
  2)   Assert.That(bacheos, Has.Some.StartsWith("RN99990020 3.250 1.80"))
  Expected: some item String starting with "RN99990020 3.250 1.80"
  But was:  < "RN99990020 3.250 2.10 2", "RN99990020 3.750 2.40 1", "RN99990020 5.500 0.75 1" >
  Stack Trace:
  Standard Output Messages:
 > SELECT "Id", "Nombre" FROM "Zonas" ORDER BY 1
 < 1 Zona Norte
 < 2 Zona Sur
 > SELECT "Codigo", "ZonaId" FROM "Rutas" ORDER BY 1
 < RH0001 2
 < RN9998 1
 < RN9999 1
 > SELECT "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "AutorDelAlta" FROM "Tramos" WHERE "Codigo" IN ('RN99990020', 'RN99990030') ORDER BY 1
 < RN99990020 1 0.000 12.500 tramos_duenio
 < RN99990030 1 12.500 20.000 tramos_duenio
 > SELECT t."Codigo", b."ProgresivaKm", b."AreaM2", b."Estado" FROM "Bacheos" b JOIN "Tramos" t ON t."Id" = b."TramoId" WHERE t."Codigo" = 'RN99990020' ORDER BY 2
 < RN99990020 3.250 2.10 2
 < RN99990020 3.750 2.40 1
 < RN99990020 5.500 0.75 1
  Passed HC9_la_base_es_PostgreSQL_con_PostGIS_y_no_una_simulada [19 ms]
  Passed HC9_la_base_nacio_con_todas_las_migraciones_aplicadas_y_ninguna_pendiente [505 ms]
  Passed HC9_la_semilla_del_catalogo_v1_esta_en_la_base [28 ms]
  Failed HC9_las_rutas_de_la_zona_1_el_alta_la_modificacion_y_la_consulta_de_un_tramo_funcionan [158 ms]
  Error Message:
   System.Text.Json.JsonReaderException : The input does not contain any JSON tokens. Expected the input to start with a valid JSON token, when isFinalBlock is true. LineNumber: 0 | BytePositionInLine: 0.
  Stack Trace:
  Standard Output Messages:
 > POST api/cuentas/ingreso {"usuario":"carga","clave":"…"}
 < 204
 > GET api/zonas/1/rutas
 < 200 [{"codigo":"RN9998","nombre":"Ruta del puerto","zona":1},{"codigo":"RN9999","nombre":"Ruta de ejemplo","zona":1}]
 > POST api/tramos {"codigo":"RN99989000","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5.5}
 < 201
Total tests: 5
     Passed: 3
     Failed: 2
 Total time: 1.4832 Seconds
rc=0
===== 7. la falla provocada: la misma prueba de HC-9 sobre el volumen ya cargado · 01:53:29
$ docker compose ... down        (sin -v: el volumen queda, con lo que escribieron los pasos 5 y 6)
4
$ docker compose ... up -d --wait
rc=0
guias-id1-cero_datos creado 2026-12-10T01:48:31-03:00
$ docker compose ... run --rm integracion dotnet test … --filter Category=DesdeCero
  Failed HC9_el_conjunto_de_ejemplo_esta_en_la_base_sin_pasos_a_mano [714 ms]
  Expected is <System.String[2]>, actual is <System.Collections.Generic.List`1[System.String]> with 2 elements
  Expected: < "RN99990020 1 0.000 12.500 tramos_duenio", "RN99990030 2 12.500 20.000 tramos_duenio" >
  But was:  < "RN99990020 1 0.000 12.500 tramos_duenio", "RN99990030 1 12.500 20.000 tramos_duenio" >
  Expected: some item String starting with "RN99990020 3.250 1.80"
  But was:  < "RN99990020 3.250 2.10 2", "RN99990020 3.750 2.40 1", "RN99990020 5.500 0.75 1" >
  Passed HC9_la_base_es_PostgreSQL_con_PostGIS_y_no_una_simulada [18 ms]
  Passed HC9_la_base_nacio_con_todas_las_migraciones_aplicadas_y_ninguna_pendiente [2 s]
< 4 Banquina
< 422 {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"Ya existe un tramo con el código RN99989000.","traceId":"…","dato":"codigo"}
  Passed HC9_la_semilla_del_catalogo_v1_esta_en_la_base [12 ms]
  Failed HC9_las_rutas_de_la_zona_1_el_alta_la_modificacion_y_la_consulta_de_un_tramo_funcionan [1 s]
  Expected: Created
  But was:  UnprocessableEntity
 < 422 {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"Ya existe un tramo con el código RN99989000.","traceId":"…","dato":"codigo"}
rc=1 (se espera distinto de 0)
===== 8. al terminar · 01:54:26
$ docker compose ... down -v
 Volume guias-id1-cero_claves Removed 
 Volume guias-id1-cero_datos Removed 
$ docker image rm tramos-api:i5-cero tramos-panel:i5-cero
2
$ docker ps -a --filter name=guias-id1-cero
$ docker volume ls --filter name=guias-id1-cero
01:54:32
[rc desde-cero.sh: 0]
```

### B. un volumen cargado por un «up» sin pruebas

```text
################ B. R2: un volumen cargado por un «up» sin pruebas · 01:54:33
inicio: 2026-12-10 01:54:33 -0300
$ docker compose -p guias-id1-cero ... up -d --wait   (las imágenes tramos-*:i5 que ya estaban; sin pruebas)
 Container guias-id1-cero-api-1 Healthy 
 Container guias-id1-cero-panel-1 Healthy 
 Container guias-id1-cero-db-1 Healthy 
rc=0
guias-id1-cero_datos creado 2026-12-10T01:54:33-03:00
$ docker compose ... run --rm integracion dotnet test … --filter Category=DesdeCero   (sobre el volumen recién cargado, sin pruebas antes)
  Passed HC9_el_conjunto_de_ejemplo_esta_en_la_base_sin_pasos_a_mano [391 ms]
  Passed HC9_la_base_es_PostgreSQL_con_PostGIS_y_no_una_simulada [13 ms]
  Passed HC9_la_base_nacio_con_todas_las_migraciones_aplicadas_y_ninguna_pendiente [1 s]
  Passed HC9_la_semilla_del_catalogo_v1_esta_en_la_base [4 ms]
  Failed HC9_las_rutas_de_la_zona_1_el_alta_la_modificacion_y_la_consulta_de_un_tramo_funcionan [1 s]
   System.Text.Json.JsonReaderException : The input does not contain any JSON tokens. Expected the input to start with a valid JSON token, when isFinalBlock is true. LineNumber: 0 | BytePositionInLine: 0.
rc=1
$ docker compose ... down        (sin -v: el volumen queda cargado)
4
$ bash pruebas/desde-cero.sh <dirección-del-repositorio> id1-i5 <trabajo>/cero2 <cero.env> -f <límites>   (se espera ALTO en el paso 0)
===== 0. el equipo, antes: sin directorio, sin volumen y sin imagen · 01:55:34
2026-12-10 01:55:34 -0300
$ ls -d <directorio nuevo 2>
ls: no se puede acceder a '<directorio nuevo 2>': No existe el fichero o el directorio
$ docker volume ls --filter name=guias-id1-cero
DRIVER    VOLUME NAME
local     guias-id1-cero_claves
local     guias-id1-cero_datos
ALTO: hay un volumen previo
[rc desde-cero.sh: 3]
$ docker compose ... down -v
 Volume guias-id1-cero_claves Removed 
 Volume guias-id1-cero_datos Removed 
$ docker ps -a --filter name=guias-id1-cero
$ docker volume ls --filter name=guias-id1-cero
(sin tramos-*:i5-cero)
```

## 6. Cómo se reproduce

Desde esta carpeta, con un archivo de variables fuera del repositorio (una copia de `.env.example` de ID-1 con las claves completas, `CUENTAS_DE_PRUEBA_CLAVE` incluida y una `ETIQUETA_ID1` que el equipo no tenga) y un directorio que no exista:

```bash
bash pruebas/desde-cero.sh <dirección-del-repositorio> id1-i5 ../../../../cero ../../../../cero.env
```

La falla provocada de B, con el mismo archivo de variables, desde la carpeta de ID-1 y con imágenes que ya estén en el equipo:

```bash
docker compose -p guias-id1-cero --env-file ../../../cero.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml up -d --wait
docker compose -p guias-id1-cero --env-file ../../../cero.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml down
cd ../Pruebas-De-Concepto/PdC-1-Desde-Cero
bash pruebas/desde-cero.sh <dirección-del-repositorio> id1-i5 ../../../../cero2 ../../../../cero.env   # ALTO en el paso 0, rc 3
```
