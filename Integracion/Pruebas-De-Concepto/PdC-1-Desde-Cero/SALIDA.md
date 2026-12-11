# PdC-1 · Desde cero — salida

## Índice

1. [Qué se corrió](#1-qué-se-corrió)
2. [Resultado, paso por paso](#2-resultado-paso-por-paso)
3. [Lo que muestra](#3-lo-que-muestra)
4. [Lo que esta corrida no prueba](#4-lo-que-esta-corrida-no-prueba)
5. [Salida](#5-salida)
6. [Cómo se reproduce](#6-cómo-se-reproduce)
7. [El código de salida del guion, corregido (2026-12-10, 06:14)](#7-el-código-de-salida-del-guion-corregido-2026-12-10-0614)
8. [Con `PGCTLTIMEOUT` en `compose.yaml` y archivos temporales propios (2026-12-10, 22:13)](#8-con-pgctltimeout-en-composeyaml-y-archivos-temporales-propios-2026-12-10-2213)

## 1. Qué se corrió

- **A. La prueba, 2026-12-10, de 05:28:58 a 05:35:04** (hora de Argentina), en un equipo Linux con Docker Engine 29.10.1 y Docker Compose v5.8.1: `pruebas/desde-cero.sh` tal cual, con un `git clone --branch <rama>` de un repositorio de prueba (el nombre de la rama de prueba se escribe `<rama>`) fuera de este: `ec0b2e6` más la corrección del 2026-12-10, en un commit propio (`15b95ad`; el árbol de `Integracion/ID-1-Compromiso-Desde-Cero` es `1b1e232`). La corrección: la prueba del recorrido toma el id de `Location`, los guiones de pruebas de ID-1 salen con 1 si falla una prueba, y el paso 6 de este guion corre sobre una base nueva. El clon va a un directorio nuevo fuera del repositorio, con un archivo de variables también afuera, claves al azar, `ETIQUETA_ID1=i5-cero`, la API en el puerto 8380 y el panel en el 8381.
- **El archivo de Compose de más (`-f`)**, fuera del repositorio: CPU, memoria y las etiquetas del equipo para cada servicio, y **una espera más larga para la base** (`healthcheck: {start_period: 600s}`). Esa espera sí cambia un servicio: se puso porque, en una corrida de I5 de la misma noche, con otras corridas a la vez, los guiones de inicio de la base tardaron cuatro minutos y el primer `up -d --wait` falló (`SALIDA-I5.md` de ID-1). En esta corrida la base estuvo sana en 12 s, así que no hizo falta. Al servicio de las pruebas le llegaron los límites por `INTEGRACION_EXTRA`.
- **Una primera vuelta, de 04:56 a 05:20, no cuenta:** su paso 5 corrió a la vez que el `probar.sh` de I5, y los dos guiones escriben la respuesta en el mismo `/tmp/respuesta.txt` del equipo (37 bien y 59 mal). Sus pasos 6 y 7 dieron lo mismo que la corrida A. La corrida A se hizo sola, sin otra a la vez.
- **B. La falla provocada que separa un volumen cargado** es la de la corrida anterior, del 2026-12-10 a las 01:54, sobre `id1-i5`, sin corregir la prueba: con el mismo nombre de proyecto, `guias-id1-cero`, un `up -d --wait` **sin pruebas**, con las imágenes `tramos-*:i5` que ya estaban en el equipo; sobre ese volumen, la prueba `DesdeCero`; después `down` sin `-v`, y `desde-cero.sh` otra vez. El paso 0 del guion no cambió.
- **Imágenes base:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, `mcr.microsoft.com/dotnet/aspnet:10.0.14` y `postgis/postgis:18-3.7`, que ya estaban en el equipo y no se bajaron.

## 2. Resultado, paso por paso

| Paso | Qué | Resultado |
| --- | --- | --- |
| 0 | el directorio, el volumen y las imágenes, antes | no existen |
| 1 | el clon limpio | `git status --short --ignored` vacío; ni `bin`, ni `obj`, ni `.env` |
| 2 | `build --no-cache` | rc 0; las dos imágenes, creadas a las 05:29:56, después del inicio |
| 3 | `up -d --wait` | rc 0; los dos volúmenes, creados a las 05:30:01 por este `up` |
| 4 | HC-9, primera cláusula, con la cuenta de la API | las cinco migraciones, de `Inicial` a `CatalogoV1`; 2 zonas, 3 rutas, 23 tramos y 1 bacheo; los valores del catálogo; las rutas de la zona 1, RN9998 y RN9999 |
| 5 | HC-9, segunda cláusula: `probar.sh` | rc 0: **96 bien, 0 mal** |
| 6 | HC-9, tercera cláusula, sobre una base nueva (`down -v` y `up`; volúmenes de 05:30:31): `run --rm integracion` | **rc 0**. `Base`: 110 en verde; las de la cuenta de la aplicación: 8 en verde; **`DesdeCero`: 5 de 5**, el recorrido con el id tomado de `Location` |
| 7 | la falla provocada del guion: `down` sin `-v`, `up` y `DesdeCero` | rc 1, lo esperado: el recorrido da rojo, porque RN99989000 ya existe (422); las otras cuatro, en verde |
| 8 | al terminar | `down -v`, las dos imágenes borradas, ningún contenedor ni volumen del proyecto |
| B.1 | `up -d --wait` sin pruebas, con imágenes que ya estaban | rc 0; el volumen, creado a las 01:54:33 |
| B.2 | `DesdeCero` sobre ese volumen cargado | el conjunto de ejemplo, las migraciones, PostGIS y la semilla del catálogo, **en verde**; el recorrido, en rojo por el defecto de la prueba que se corrigió después |
| B.3 | `desde-cero.sh` con el volumen cargado | **`ALTO: hay un volumen previo`**, rc 3, en el paso 0 |

## 3. Lo que muestra

- **El sistema levanta desde un clon limpio, con contenedores y sin pasos a mano, y pasa las tres cláusulas de HC-9:** imágenes nuevas, volúmenes nuevos, la base migrada y sembrada sola (paso 4), `probar.sh` 96 de 96 (paso 5) y las pruebas de integración y `DesdeCero` en verde sobre una base nueva (paso 6). Con el límite de «otra computadora» de la sección 4.
- **Lo que separa un volumen cargado es el paso 0, no la prueba `DesdeCero`** (B). Sobre un volumen cargado por un `up` sin pruebas, `DesdeCero` da verde en todo lo que mira de la base: un sistema así pasaría esa prueba. El guion se detiene antes, en el paso 0, porque el volumen existe. La fecha de los volúmenes (paso 3) también lo muestra, pero el guion sólo la imprime: no la compara con el inicio.
- **El rojo del paso 7 no separa nada:** viene de lo que escribió el paso 6 de la misma corrida.

## 4. Lo que esta corrida no prueba

- **Otra computadora.** Es el mismo equipo, con un clon nuevo, otro nombre de proyecto y sin volumen ni imagen del sistema. Las imágenes base ya estaban y no se bajaron. La prueba en otra máquina es el ensayo de E4 entre pares.
- **La etiqueta `id1-i5`.** El clon es de un commit de prueba con la corrección; la etiqueta la mueve quien integra.
- **El panel con un navegador.**

## 5. Salida

Recortada: se sacan las líneas de restauración y de compilación de `dotnet`, los «No test matches», las pilas de llamadas y las líneas vacías. La clave de la cuenta de prueba y los `traceId` van tapados con `…`; el repositorio, el directorio nuevo, el archivo de variables y el de límites, con su nombre entre `<…>`.

### A. desde-cero.sh

```text
$ bash pruebas/desde-cero.sh <repositorio> <rama> <directorio nuevo> <variables> -f <límites>
===== 0. el equipo, antes: sin directorio, sin volumen y sin imagen · 05:28:58
2026-12-10 05:28:58 -0300
$ ls -d <directorio nuevo>
ls: no se puede acceder a '<directorio nuevo>': No existe el fichero o el directorio
$ docker volume ls --filter name=guias-id1-cero
DRIVER    VOLUME NAME
$ docker image ls tramos-api:i5-cero tramos-panel:i5-cero
(ninguna)
===== 1. el clon limpio · 05:28:58
$ git clone --branch <rama> <repositorio> <directorio nuevo>
$ git status --short --ignored
(fin)
$ git rev-parse HEAD HEAD:Integracion/ID-1-Compromiso-Desde-Cero
15b95adbfe48ede83b90249052e317181649128e
1b1e232b073c907f24e47d4b63897f652721b5d0
$ find . -name bin -o -name obj -o -name '*.env'
(fin)
===== 2. las imágenes, sin caché · 05:28:59
$ docker compose -p guias-id1-cero --env-file <variables> -f compose.yaml -f pruebas/cuentas-de-prueba.yaml build --no-cache
#22 exporting manifest list sha256:119bd9de19084df462059e9fd99a4a9477ea49a3a9b4de4106739f437d8a5a2d 0.0s done
#22 naming to docker.io/library/tramos-api:i5-cero done
#22 unpacking to docker.io/library/tramos-api:i5-cero 0.1s done
#22 DONE 4.5s
#24 [panel] resolving provenance for metadata file
#24 DONE 0.0s
#25 [api] resolving provenance for metadata file
#25 DONE 0.0s
 Image tramos-panel:i5-cero Built 
 Image tramos-api:i5-cero Built 
rc=0
tramos-api:i5-cero creada 2026-12-10T05:29:56.03267459-03:00
tramos-panel:i5-cero creada 2026-12-10T05:29:56.012569292-03:00
===== 3. el sistema, desde cero: up · 05:30:00
$ docker compose ... up -d --wait
 Volume guias-id1-cero_claves Creating 
 Volume guias-id1-cero_datos Creating 
 Network guias-id1-cero_default Creating 
 Volume guias-id1-cero_claves Created 
 Volume guias-id1-cero_datos Created 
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
guias-id1-cero_datos creado 2026-12-10T05:30:01-03:00
guias-id1-cero_claves creado 2026-12-10T05:30:01-03:00
===== 4. HC-9, primera cláusula: la base se creó, se migró y se sembró sola · 05:30:13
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
===== 5. HC-9, segunda cláusula: las pruebas del sistema (zonas y rutas, tramo, bacheo, niveles y autor) · 05:30:14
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
===== 6. HC-9, tercera cláusula: las pruebas de integración contra el PostGIS del sistema, sobre una base nueva · 05:30:26
$ docker compose ... down -v      (probar.sh escribió en esta base)
 Volume guias-id1-cero_datos Removed 
 Volume guias-id1-cero_claves Removed 
$ docker compose ... up -d --wait
rc=0
guias-id1-cero_datos creado 2026-12-10T05:30:31-03:00
guias-id1-cero_claves creado 2026-12-10T05:30:31-03:00
$ docker compose ... -f pruebas/integracion.yaml run --rm integracion
$ dotnet test ID-1-Compromiso-Desde-Cero.slnx --filter Category=Base
Passed!  - Failed:     0, Passed:   110, Skipped:     0, Total:   110, Duration: 1 m 17 s - Tramos.WebAPI.Tests.dll (net10.0)
$ dotnet test tests/ID-1.Tramos.WebAPI.Tests --no-build --filter "Category=Base&(FullyQualifiedName~AltaDeBacheo|FullyQualifiedName~ModificacionDelBacheo)" --logger "console;verbosity=normal"
  Passed TC502_Una_progresiva_fuera_del_tramo_se_rechaza_diciendo_entre_que_progresivas [3 s]
  Passed Alta_valida_201_y_la_consulta_lo_muestra_detectado_en_su_tramo [951 ms]
  Passed Sin_area_400_lo_rechaza_el_contrato_antes_del_caso_de_uso [454 ms]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","13","1.80","progresivaKm","El bacheo tiene que estar dentro del tramo: entre ") [754 ms]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","3.25","0","areaM2","El área del bacheo tiene que ser mayor que cero.") [736 ms]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","3.25","1.234","areaM2","El área del bacheo admite hasta dos decimales.") [631 ms]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","3.25","100000","areaM2","El área del bacheo no puede pasar de 99999.99 m².") [500 ms]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990099","3.25","1.80","tramo","No existe el tramo RN99990099.") [488 ms]
  Passed Corregir_el_area_a_2_10_204_y_la_consulta_muestra_el_area_nueva [626 ms]
  Passed Marcar_reparado_204_y_otra_vez_422_con_el_dato_estado [579 ms]
  Passed Sin_area_400_lo_rechaza_el_contrato [603 ms]
  Passed Un_area_que_rompe_el_diccionario_422_con_el_dato_y_sin_guardar("0","El área del bacheo tiene que ser mayor que cero.") [478 ms]
  Passed Un_area_que_rompe_el_diccionario_422_con_el_dato_y_sin_guardar("1.234","El área del bacheo admite hasta dos decimales.") [384 ms]
  Passed Un_area_que_rompe_el_diccionario_422_con_el_dato_y_sin_guardar("100000","El área del bacheo no puede pasar de 99999.99 m².") [507 ms]
  Passed Un_bacheo_que_no_existe_404_en_las_dos_operaciones [596 ms]
$ dotnet test tests/ID-1.Tramos.WebAPI.Tests --no-build --filter "Category=Base&(FullyQualifiedName~Ingreso|FullyQualifiedName~Matriz|FullyQualifiedName~Autor|FullyQualifiedName~PrimerAdministrador|FullyQualifiedName~ZonasYRutas)" --logger "console;verbosity=normal"
  Passed El_alta_del_bacheo_queda_a_nombre_de_la_sesion_y_no_del_cuerpo [2 s]
  Passed El_alta_del_tramo_queda_a_nombre_de_la_sesion_y_no_del_cuerpo [590 ms]
  Passed La_modificacion_del_bacheo_queda_a_nombre_de_la_sesion_y_no_reescribe_el_alta [740 ms]
  Passed La_modificacion_del_tramo_queda_a_nombre_de_la_sesion_y_no_reescribe_el_alta [424 ms]
  Passed Cada_cuenta_de_carga_firma_con_su_nombre [763 ms]
  Passed El_alta_guarda_el_autor_de_la_sesion_y_no_el_del_cuerpo [747 ms]
  Passed Con_la_cookie_del_ingreso_la_misma_consulta_responde_200 [943 ms]
  Passed La_salida_le_pide_al_navegador_que_borre_la_cookie [728 ms]
  Passed La_sesion_dice_a_quien_reconoce_la_API [567 ms]
  Passed Sin_cookie_la_consulta_responde_401_y_no_redirige [1 s]
  Passed Un_ingreso_rechazado_da_401_sin_cookie_y_sin_decir_que_fallo("operador","Clave-equivocada-1") [611 ms]
  Passed Un_ingreso_rechazado_da_401_sin_cookie_y_sin_decir_que_fallo("nadie","Clave-equivocada-1") [669 ms]
  Passed Una_cookie_alterada_da_401 [674 ms]
  Passed Consultar las zonas [492 ms]
  Passed Consultar una zona [528 ms]
  Passed Consultar las rutas de una zona [502 ms]
  Passed Consultar las rutas [765 ms]
  Passed Consultar una ruta [547 ms]
  Passed Consultar un tramo [2 s]
  Passed Consultar los tramos de una ruta [511 ms]
  Passed Dar de alta un tramo [551 ms]
  Passed Modificar un tramo [500 ms]
  Passed Consultar un bacheo [670 ms]
  Passed Consultar los bacheos [638 ms]
  Passed Dar de alta un bacheo [713 ms]
  Passed Modificar un bacheo: el área [937 ms]
  Passed Modificar un bacheo: reparado [650 ms]
  Passed Consultar la trazabilidad de un tramo [518 ms]
  Passed Consultar la trazabilidad de un bacheo [718 ms]
  Passed La_baja_del_tramo_no_la_fija_la_matriz_y_va_con_la_carga [587 ms]
  Passed Consultar_los_tramos_de_una_ruta(Nivel1,200) [611 ms]
  Passed Consultar_los_tramos_de_una_ruta(Nivel2,200) [518 ms]
  Passed Consultar_los_tramos_de_una_ruta(SinIdentificar,401) [606 ms]
  Passed Consultar_un_tramo(Nivel1,200) [796 ms]
  Passed Consultar_un_tramo(Nivel2,200) [724 ms]
  Passed Consultar_un_tramo(SinIdentificar,401) [357 ms]
  Passed Dar_de_alta_un_tramo(Nivel1,403) [673 ms]
  Passed Dar_de_alta_un_tramo(Nivel2,201) [437 ms]
  Passed Dar_de_alta_un_tramo(SinIdentificar,401) [440 ms]
  Passed El_403_es_un_ProblemDetails_sin_redireccion [694 ms]
  Passed La_autorizacion_va_antes_que_la_validacion(ruta que no existe) [763 ms]
  Passed La_autorizacion_va_antes_que_la_validacion(código fuera del diccionario) [719 ms]
  Passed La_autorizacion_va_antes_que_la_validacion(falta un dato) [593 ms]
  Passed La_sesion_no_pide_nivel_la_cubre_la_politica_de_respaldo [1 s]
  Passed Con_cuentas_no_crea_otra [604 ms]
  Passed La_primera_cuenta_tiene_el_nivel_4_y_como_es_acumulativo_da_de_alta [763 ms]
  Passed Las_cuentas_de_ejemplo_se_crean_con_su_nivel_y_una_sola_vez [594 ms]
  Passed Sin_configuracion_no_hace_nada [411 ms]
  Passed Sin_cuentas_crea_la_primera_y_despues_ya_no [727 ms]
  Passed Una_clave_que_no_cumple_la_politica_no_crea_la_cuenta [534 ms]
  Passed HC1_crear_cambiar_o_borrar_una_zona_o_una_ruta_no_existe_405_para_los_dos_niveles("POST","/api/zonas","{\"numero\":3,\"nombre\":\"Zona Este\"}") [459 ms]
  Passed HC1_crear_cambiar_o_borrar_una_zona_o_una_ruta_no_existe_405_para_los_dos_niveles("PUT","/api/zonas/1","{\"numero\":1,\"nombre\":\"Otra\"}") [1 s]
  Passed HC1_crear_cambiar_o_borrar_una_zona_o_una_ruta_no_existe_405_para_los_dos_niveles("DELETE","/api/zonas/2",null) [780 ms]
  Passed HC1_crear_cambiar_o_borrar_una_zona_o_una_ruta_no_existe_405_para_los_dos_niveles("POST","/api/rutas","{\"codigo\":\"RN9997\",\"nombre\":\"Otra\",\"zona\":1}") [520 ms]
  Passed HC1_crear_cambiar_o_borrar_una_zona_o_una_ruta_no_existe_405_para_los_dos_niveles("PUT","/api/rutas/RN9999","{\"codigo\":\"RN9999\",\"nombre\":\"Otra\",\"zona\":1}") [585 ms]
  Passed HC1_crear_cambiar_o_borrar_una_zona_o_una_ruta_no_existe_405_para_los_dos_niveles("DELETE","/api/rutas/RH0001",null) [395 ms]
  Passed HC1_las_rutas_de_la_zona_1_son_RN9998_y_RN9999_y_no_RH0001 [651 ms]
  Passed HC1_las_zonas_se_ven_con_su_numero_y_su_nombre [547 ms]
  Passed Una_zona_que_no_existe_404_tambien_al_pedir_sus_rutas [354 ms]
$ dotnet test tests/ID-1.Tramos.PostGIS.Tests --no-build --filter Category=CuentaDeLaApp --logger "console;verbosity=normal"
Bacheos d3b2363a-c982-4456-b09d-c233f9bedcee: alta ana.carga 2026-12-10T08:34:04.1334350+00:00; modificación ana.carga 2026-12-10T08:34:04.1334350+00:00
Bacheos d3b2363a-c982-4456-b09d-c233f9bedcee: alta ana.carga 2026-12-10T08:34:04.1334350+00:00; modificación beto.carga 2026-12-10T08:34:04.2626580+00:00
Tramos 84cfe675-4478-44f5-a0e3-3fb538d0ff48: alta ana.carga 2026-12-10T08:34:04.2735220+00:00; modificación ana.carga 2026-12-10T08:34:04.2735220+00:00
Tramos 84cfe675-4478-44f5-a0e3-3fb538d0ff48: alta ana.carga 2026-12-10T08:34:04.2735220+00:00; modificación beto.carga 2026-12-10T08:34:04.2882640+00:00
DELETE FROM "Bacheos" → 42501 permission denied for table Bacheos
DELETE FROM "Tramos" WHERE "Codigo" = 'RH00010010' → 42501 permission denied for table Tramos
ALTER TABLE "Bacheos" DISABLE TRIGGER "TR_Bacheos_Trazabilidad" → 42501 must be owner of table Bacheos
Bacheos 54d76dd7-18b6-4c97-844e-8bfe777d1d64: alta ana.carga 2026-12-10T08:34:04.3212730+00:00; modificación ana.carga 2026-12-10T08:34:04.3212730+00:00
cuenta tramos_app; superusuario False; en tramos_aplicacion True
23502: null value in column "AutorDeLaModificacion" of relation "Bacheos" violates not-null constraint
DETAIL: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
  Passed El_alta_y_la_modificacion_del_bacheo_guardan_el_autor_de_cada_una_y_la_fecha_de_la_base [1 s]
  Passed El_alta_y_la_modificacion_del_tramo_guardan_el_autor_de_cada_una_y_la_fecha_de_la_base [20 ms]
  Passed No_borra_bacheos [12 ms]
  Passed No_borra_tramos [1 ms]
  Passed No_apaga_el_disparador_del_bacheo [8 ms]
  Passed La_fecha_que_manda_quien_escribe_no_cuenta_en_el_bacheo_la_pone_la_base [7 ms]
  Passed La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion [50 ms]
  Passed Sin_autor_no_se_escribe_un_bacheo [8 ms]
Test Run Successful.
Total tests: 8
     Passed: 8
 Total time: 3.1450 Seconds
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
< RN99990030 2 12.500 20.000 tramos_duenio
> SELECT t."Codigo", b."ProgresivaKm", b."AreaM2", b."Estado" FROM "Bacheos" b JOIN "Tramos" t ON t."Id" = b."TramoId" WHERE t."Codigo" = 'RN99990020' ORDER BY 2
< RN99990020 3.250 1.80 1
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
  Passed HC9_el_conjunto_de_ejemplo_esta_en_la_base_sin_pasos_a_mano [157 ms]
  Passed HC9_la_base_es_PostgreSQL_con_PostGIS_y_no_una_simulada [32 ms]
  Passed HC9_la_base_nacio_con_todas_las_migraciones_aplicadas_y_ninguna_pendiente [567 ms]
  Passed HC9_la_semilla_del_catalogo_v1_esta_en_la_base [3 ms]
> POST api/cuentas/ingreso {"usuario":"carga","clave":"…"}
< 204
> GET api/zonas/1/rutas
< 200 [{"codigo":"RN9998","nombre":"Ruta del puerto","zona":1},{"codigo":"RN9999","nombre":"Ruta de ejemplo","zona":1}]
> POST api/tramos {"codigo":"RN99989000","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5.5}
< 201 Location: http://api:8080/api/tramos/0643f48d-69f6-44fd-ad06-c2339076ccad
> PUT api/tramos/0643f48d-69f6-44fd-ad06-c2339076ccad {"superficie":"NoPavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":6}
< 204
> GET api/tramos/0643f48d-69f6-44fd-ad06-c2339076ccad
< 200 {"id":"0643f48d-69f6-44fd-ad06-c2339076ccad","codigo":"RN99989000","superficie":"NoPavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":6.000}
  Passed HC9_las_rutas_de_la_zona_1_el_alta_la_modificacion_y_la_consulta_de_un_tramo_funcionan [1 s]
Test Run Successful.
Total tests: 5
     Passed: 5
 Total time: 2.5192 Seconds
rc=0
===== 7. la falla provocada: la misma prueba de HC-9 sobre el volumen ya cargado · 05:34:12
$ docker compose ... down        (sin -v: el volumen queda, con lo que escribió el paso 6)
4
$ docker compose ... up -d --wait
rc=0
guias-id1-cero_datos creado 2026-12-10T05:30:31-03:00
$ docker compose ... run --rm integracion dotnet test … --filter Category=DesdeCero
  Passed HC9_el_conjunto_de_ejemplo_esta_en_la_base_sin_pasos_a_mano [504 ms]
  Passed HC9_la_base_es_PostgreSQL_con_PostGIS_y_no_una_simulada [90 ms]
< 4 Banquina
  Passed HC9_la_base_nacio_con_todas_las_migraciones_aplicadas_y_ninguna_pendiente [1 s]
  Passed HC9_la_semilla_del_catalogo_v1_esta_en_la_base [3 ms]
< 422 {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"Ya existe un tramo con el código RN99989000.","traceId":"…","dato":"codigo"}
  Failed HC9_las_rutas_de_la_zona_1_el_alta_la_modificacion_y_la_consulta_de_un_tramo_funcionan [1 s]
  Expected: Created
  But was:  UnprocessableEntity
 < 422 {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"Ya existe un tramo con el código RN99989000.","traceId":"…","dato":"codigo"}
rc=1 (se espera distinto de 0)
===== 8. al terminar · 05:34:58
$ docker compose ... down -v
 Volume guias-id1-cero_claves Removed 
 Volume guias-id1-cero_datos Removed 
$ docker image rm tramos-api:i5-cero tramos-panel:i5-cero
2
$ docker ps -a --filter name=guias-id1-cero
$ docker volume ls --filter name=guias-id1-cero
05:35:03
[rc desde-cero.sh: 0]
```

### B. un volumen cargado por un «up» sin pruebas (la corrida de las 01:54, con la prueba sin corregir)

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

## 7. El código de salida del guion, corregido (2026-12-10, 06:14)

Las secciones 1 a 6 son la corrida de las 05:28 y quedan como pasaron. Esta sección es una corrida nueva, con el guion corregido.

**El defecto.** `pruebas/desde-cero.sh` salía con 0 aunque fallaran sus pasos 5 o 6: imprimía `rc=` y seguía, y el código de salida era el de la última orden. Es el mismo defecto que tenían `integracion.sh` y `compilar.sh` de ID-1. **La corrección** es la misma que la de esos guiones: cada paso guarda su falla en `fallas` (con `pipefail`, la tubería da el código de la orden y no el del `grep` que la filtra), el guion sigue y muestra lo mismo, y al final sale con 1 si algo falló. Cuenta como falla una consulta del paso 4, `probar.sh` (paso 5), las pruebas de integración (paso 6), un `up` o un volumen que falta en los pasos 3, 6 y 7, un paso 7 que **no** da rojo (la falla provocada que pasa también es una falla) y lo que el paso 8 no deja limpio. `ALTO` sigue saliendo con 3.

### 7.1 La falla provocada, sin contenedores

Para provocar cada falla sin tocar el repositorio, el guion corrió con un `docker` falso adelante en el `PATH` y un repositorio falso de un commit, los dos fuera del repositorio: el `docker` falso responde a cada orden del guion y falla donde se le pide, y el `probar.sh` del repositorio falso sale con lo que se le pide. Cada caso corrió con el guion anterior y con el corregido, y se comparó la salida sin las horas.

| Caso | Guion anterior | Guion corregido | Salida |
| --- | --- | --- | --- |
| todo en verde (el paso 7 da rojo, lo esperado) | 0 | 0 | igual |
| `probar.sh` sale con 1 (paso 5) | **0** | 1 | igual |
| las pruebas de integración salen con 1 (paso 6) | **0** | 1 | igual |
| una consulta del paso 4 falla | **0** | 1 | igual |
| el paso 7 da verde | **0** | 1 | igual |
| el `up` del paso 7 falla | **0** | 1 | igual |
| un `docker volume inspect` falla | **0** | 1 | igual |

**Qué la pasaría sin validar.** Un guion que sale siempre con 1 pasa los seis casos en rojo; lo descarta el caso en verde y la corrida entera de 7.2, que sale con 0. Un guion que sólo mira el paso 5 falla el caso del paso 6. Lo que esta prueba no mira es el Docker de verdad: eso lo hace 7.2.

### 7.2 La corrida entera, desde un clon limpio

- **2026-12-10, de 06:14:00 a 06:32:02,** con el guion corregido, el mismo equipo y las mismas imágenes base que la corrida A. El clon es de la etiqueta `id1-i5` (`bb0be81`; el árbol de `Integracion/ID-1-Compromiso-Desde-Cero` es `b0f8f1f`), a un directorio nuevo. El archivo de variables, afuera, con `ETIQUETA_ID1=<corrida>`, la API en el puerto 18980 y el panel en el 18981.
- **El archivo de Compose de más** es el de la corrida A, con una variable más para la base: `environment: {PGCTLTIMEOUT: "600"}`. Es cuánto espera `pg_ctl` a que el servidor arranque o se apague: «Default limit on the number of seconds to wait when waiting for startup or shutdown to complete. If not set, the default is 60 seconds» (documentación de PostgreSQL, `pg_ctl`, <https://www.postgresql.org/docs/current/app-pg-ctl.html>). No cambia lo que hace la base: sólo cuánto se espera.
- **Una primera vuelta, de 05:48 a 06:00, no cuenta para el resultado.** Los pasos 0 a 5 dieron lo mismo que abajo (96 bien, 0 mal). En el paso 6, con el equipo cargado (22 de 24 hilos), los guiones de inicio de la base terminaron, pero el apagado que hace la imagen después de ellos no llegó en 60 s (`pg_ctl: server does not shut down`). El contenedor se reinició, `up -d --wait` dio rc 1 y el guion se detuvo: `ALTO: no levantó sobre la base nueva`, rc 3. Es lo que tiene que hacer el guion. Después, el lanzador bajó todo y borró los volúmenes y las imágenes.

| Paso | Qué | Resultado |
| --- | --- | --- |
| 0 | el directorio, el volumen y las imágenes, antes | no existen |
| 1 | el clon limpio | `git status --short --ignored` vacío; ni `bin`, ni `obj`, ni `.env` |
| 2 | `build --no-cache` | rc 0; las dos imágenes, creadas a las 06:15:25 y 06:15:26, después del inicio |
| 3 | `up -d --wait` | rc 0; los dos volúmenes, creados a las 06:15:36 |
| 4 | HC-9, primera cláusula | las cinco migraciones; 2 zonas, 3 rutas, 23 tramos y 1 bacheo; el catálogo; RN9998 y RN9999 en la zona 1 |
| 5 | `probar.sh` | rc 0: **96 bien, 0 mal** |
| 6 | sobre una base nueva (volúmenes de 06:17:20): `run --rm integracion` | **rc 0**. `Base`: 110 en verde; las de la cuenta de la aplicación: 8 en verde; **`DesdeCero`: 5 de 5** |
| 7 | la falla provocada del guion | rc 1, lo esperado: el recorrido da rojo (RN99989000 ya existe, 422); las otras cuatro, en verde |
| 8 | al terminar | `down -v`, las dos imágenes borradas, ningún contenedor ni volumen del proyecto |
| — | el guion | **sale con 0** |

Lo que no prueba es lo de la sección 4: otra computadora y el panel con un navegador.

**Salida**, recortada como la de la sección 5 (sin las líneas de restauración y de compilación de `dotnet`, ni los «No test matches», ni el aviso de `git clone` sobre el estado *detached HEAD*, ni el avance de los contenedores en el `up`). La clave de la cuenta de prueba, los `traceId` y los id de los tramos y los bacheos van tapados con `…`.

```text
$ bash pruebas/desde-cero.sh <repositorio> <rama> <directorio nuevo> <variables> -f <límites>
===== 0. el equipo, antes: sin directorio, sin volumen y sin imagen · 06:14:00
2026-12-10 06:14:00 -0300
$ ls -d <directorio nuevo>
ls: no se puede acceder a '<directorio nuevo>': No existe el fichero o el directorio
$ docker volume ls --filter name=guias-id1-cero
DRIVER    VOLUME NAME
$ docker image ls tramos-api:<corrida> tramos-panel:<corrida>
(ninguna)
===== 1. el clon limpio · 06:14:00
$ git clone --branch id1-i5 <repositorio> <directorio nuevo>
$ git status --short --ignored
(fin)
$ git rev-parse HEAD HEAD:Integracion/ID-1-Compromiso-Desde-Cero
bb0be810d46b07f43e79f8d8cfc2c5c4a0f42262
b0f8f1f41682cf7f85b40f4093a4ebc6159e7028
$ find . -name bin -o -name obj -o -name '*.env'
(fin)
===== 2. las imágenes, sin caché · 06:14:02
$ docker compose -p guias-id1-cero --env-file <variables> -f compose.yaml -f pruebas/cuentas-de-prueba.yaml build --no-cache
#22 [api] exporting to image
#22 unpacking to docker.io/library/tramos-api:<corrida> 0.2s done
#22 DONE 4.8s
#24 [panel] resolving provenance for metadata file
#24 DONE 0.1s
#25 [api] resolving provenance for metadata file
#25 DONE 0.0s
 Image tramos-api:<corrida> Built 
 Image tramos-panel:<corrida> Built 
rc=0
tramos-api:<corrida> creada 2026-12-10T06:15:25.851957575-03:00
tramos-panel:<corrida> creada 2026-12-10T06:15:26.044404667-03:00
===== 3. el sistema, desde cero: up · 06:15:36
$ docker compose ... up -d --wait
rc=0
guias-id1-cero_datos creado 2026-12-10T06:15:36-03:00
guias-id1-cero_claves creado 2026-12-10T06:15:36-03:00
===== 4. HC-9, primera cláusula: la base se creó, se migró y se sembró sola · 06:16:41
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
===== 5. HC-9, segunda cláusula: las pruebas del sistema (zonas y rutas, tramo, bacheo, niveles y autor) · 06:16:42
$ bash pruebas/probar.sh 18980 18981 <variables>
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
===== 6. HC-9, tercera cláusula: las pruebas de integración contra el PostGIS del sistema, sobre una base nueva · 06:17:06
$ docker compose ... down -v      (probar.sh escribió en esta base)
 Volume guias-id1-cero_claves Removed 
 Volume guias-id1-cero_datos Removed 
$ docker compose ... up -d --wait
rc=0
guias-id1-cero_datos creado 2026-12-10T06:17:20-03:00
guias-id1-cero_claves creado 2026-12-10T06:17:20-03:00
$ docker compose ... -f pruebas/integracion.yaml run --rm integracion
$ dotnet test ID-1-Compromiso-Desde-Cero.slnx --filter Category=Base
Passed!  - Failed:     0, Passed:   110, Skipped:     0, Total:   110, Duration: 9 m - Tramos.WebAPI.Tests.dll (net10.0)
$ dotnet test tests/ID-1.Tramos.WebAPI.Tests --no-build --filter "Category=Base&(FullyQualifiedName~AltaDeBacheo|FullyQualifiedName~ModificacionDelBacheo)" --logger "console;verbosity=normal"
  Passed TC502_Una_progresiva_fuera_del_tramo_se_rechaza_diciendo_entre_que_progresivas [12 s]
  Passed Alta_valida_201_y_la_consulta_lo_muestra_detectado_en_su_tramo [1 s]
  Passed Sin_area_400_lo_rechaza_el_contrato_antes_del_caso_de_uso [446 ms]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","13","1.80","progresivaKm","El bacheo tiene que estar dentro del tramo: entre ") [6 s]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","3.25","0","areaM2","El área del bacheo tiene que ser mayor que cero.") [4 s]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","3.25","1.234","areaM2","El área del bacheo admite hasta dos decimales.") [418 ms]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","3.25","100000","areaM2","El área del bacheo no puede pasar de 99999.99 m².") [447 ms]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990099","3.25","1.80","tramo","No existe el tramo RN99990099.") [515 ms]
  Passed Corregir_el_area_a_2_10_204_y_la_consulta_muestra_el_area_nueva [751 ms]
  Passed Marcar_reparado_204_y_otra_vez_422_con_el_dato_estado [1 s]
  Passed Sin_area_400_lo_rechaza_el_contrato [603 ms]
  Passed Un_area_que_rompe_el_diccionario_422_con_el_dato_y_sin_guardar("0","El área del bacheo tiene que ser mayor que cero.") [697 ms]
  Passed Un_area_que_rompe_el_diccionario_422_con_el_dato_y_sin_guardar("1.234","El área del bacheo admite hasta dos decimales.") [441 ms]
  Passed Un_area_que_rompe_el_diccionario_422_con_el_dato_y_sin_guardar("100000","El área del bacheo no puede pasar de 99999.99 m².") [506 ms]
  Passed Un_bacheo_que_no_existe_404_en_las_dos_operaciones [443 ms]
$ dotnet test tests/ID-1.Tramos.WebAPI.Tests --no-build --filter "Category=Base&(FullyQualifiedName~Ingreso|FullyQualifiedName~Matriz|FullyQualifiedName~Autor|FullyQualifiedName~PrimerAdministrador|FullyQualifiedName~ZonasYRutas)" --logger "console;verbosity=normal"
  Passed El_alta_del_bacheo_queda_a_nombre_de_la_sesion_y_no_del_cuerpo [3 s]
  Passed El_alta_del_tramo_queda_a_nombre_de_la_sesion_y_no_del_cuerpo [869 ms]
  Passed La_modificacion_del_bacheo_queda_a_nombre_de_la_sesion_y_no_reescribe_el_alta [734 ms]
  Passed La_modificacion_del_tramo_queda_a_nombre_de_la_sesion_y_no_reescribe_el_alta [1 s]
  Passed Cada_cuenta_de_carga_firma_con_su_nombre [6 s]
  Passed El_alta_guarda_el_autor_de_la_sesion_y_no_el_del_cuerpo [1 s]
  Passed Con_la_cookie_del_ingreso_la_misma_consulta_responde_200 [5 s]
  Passed La_salida_le_pide_al_navegador_que_borre_la_cookie [992 ms]
  Passed La_sesion_dice_a_quien_reconoce_la_API [610 ms]
  Passed Sin_cookie_la_consulta_responde_401_y_no_redirige [612 ms]
  Passed Un_ingreso_rechazado_da_401_sin_cookie_y_sin_decir_que_fallo("operador","Clave-equivocada-1") [616 ms]
  Passed Un_ingreso_rechazado_da_401_sin_cookie_y_sin_decir_que_fallo("nadie","Clave-equivocada-1") [463 ms]
  Passed Una_cookie_alterada_da_401 [485 ms]
  Passed Consultar las zonas [1 s]
  Passed Consultar una zona [483 ms]
  Passed Consultar las rutas de una zona [754 ms]
  Passed Consultar las rutas [618 ms]
  Passed Consultar una ruta [693 ms]
  Passed Consultar un tramo [504 ms]
  Passed Consultar los tramos de una ruta [519 ms]
  Passed Dar de alta un tramo [1 s]
  Passed Modificar un tramo [604 ms]
  Passed Consultar un bacheo [571 ms]
  Passed Consultar los bacheos [534 ms]
  Passed Dar de alta un bacheo [483 ms]
  Passed Modificar un bacheo: el área [698 ms]
  Passed Modificar un bacheo: reparado [1 s]
  Passed Consultar la trazabilidad de un tramo [836 ms]
  Passed Consultar la trazabilidad de un bacheo [598 ms]
  Passed La_baja_del_tramo_no_la_fija_la_matriz_y_va_con_la_carga [464 ms]
  Passed Consultar_los_tramos_de_una_ruta(Nivel1,200) [597 ms]
  Passed Consultar_los_tramos_de_una_ruta(Nivel2,200) [463 ms]
  Passed Consultar_los_tramos_de_una_ruta(SinIdentificar,401) [498 ms]
  Passed Consultar_un_tramo(Nivel1,200) [8 s]
  Passed Consultar_un_tramo(Nivel2,200) [4 s]
  Passed Consultar_un_tramo(SinIdentificar,401) [4 s]
  Passed Dar_de_alta_un_tramo(Nivel1,403) [485 ms]
  Passed Dar_de_alta_un_tramo(Nivel2,201) [569 ms]
  Passed Dar_de_alta_un_tramo(SinIdentificar,401) [399 ms]
  Passed El_403_es_un_ProblemDetails_sin_redireccion [422 ms]
  Passed La_autorizacion_va_antes_que_la_validacion(ruta que no existe) [655 ms]
  Passed La_autorizacion_va_antes_que_la_validacion(código fuera del diccionario) [508 ms]
  Passed La_autorizacion_va_antes_que_la_validacion(falta un dato) [1 s]
  Passed La_sesion_no_pide_nivel_la_cubre_la_politica_de_respaldo [750 ms]
  Passed Con_cuentas_no_crea_otra [397 ms]
  Passed La_primera_cuenta_tiene_el_nivel_4_y_como_es_acumulativo_da_de_alta [1 s]
  Passed Las_cuentas_de_ejemplo_se_crean_con_su_nivel_y_una_sola_vez [711 ms]
  Passed Sin_configuracion_no_hace_nada [367 ms]
  Passed Sin_cuentas_crea_la_primera_y_despues_ya_no [502 ms]
  Passed Una_clave_que_no_cumple_la_politica_no_crea_la_cuenta [3 s]
  Passed HC1_crear_cambiar_o_borrar_una_zona_o_una_ruta_no_existe_405_para_los_dos_niveles("POST","/api/zonas","{\"numero\":3,\"nombre\":\"Zona Este\"}") [630 ms]
  Passed HC1_crear_cambiar_o_borrar_una_zona_o_una_ruta_no_existe_405_para_los_dos_niveles("PUT","/api/zonas/1","{\"numero\":1,\"nombre\":\"Otra\"}") [442 ms]
  Passed HC1_crear_cambiar_o_borrar_una_zona_o_una_ruta_no_existe_405_para_los_dos_niveles("DELETE","/api/zonas/2",null) [4 s]
  Passed HC1_crear_cambiar_o_borrar_una_zona_o_una_ruta_no_existe_405_para_los_dos_niveles("POST","/api/rutas","{\"codigo\":\"RN9997\",\"nombre\":\"Otra\",\"zona\":1}") [1 s]
  Passed HC1_crear_cambiar_o_borrar_una_zona_o_una_ruta_no_existe_405_para_los_dos_niveles("PUT","/api/rutas/RN9999","{\"codigo\":\"RN9999\",\"nombre\":\"Otra\",\"zona\":1}") [387 ms]
  Passed HC1_crear_cambiar_o_borrar_una_zona_o_una_ruta_no_existe_405_para_los_dos_niveles("DELETE","/api/rutas/RH0001",null) [662 ms]
  Passed HC1_las_rutas_de_la_zona_1_son_RN9998_y_RN9999_y_no_RH0001 [2 s]
  Passed HC1_las_zonas_se_ven_con_su_numero_y_su_nombre [4 s]
  Passed Una_zona_que_no_existe_404_tambien_al_pedir_sus_rutas [658 ms]
$ dotnet test tests/ID-1.Tramos.PostGIS.Tests --no-build --filter Category=CuentaDeLaApp --logger "console;verbosity=normal"
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.PostGIS.Tests/bin/Debug/net10.0/Tramos.PostGIS.Tests.dll
   NUnit3TestExecutor discovered 8 of 8 NUnit test cases using Current Discovery mode, Non-Explicit run
Bacheos …: alta ana.carga 2026-12-10T09:30:46.6363950+00:00; modificación ana.carga 2026-12-10T09:30:46.6363950+00:00
Bacheos …: alta ana.carga 2026-12-10T09:30:46.6363950+00:00; modificación beto.carga 2026-12-10T09:30:46.6681490+00:00
Tramos …: alta ana.carga 2026-12-10T09:30:46.6770070+00:00; modificación ana.carga 2026-12-10T09:30:46.6770070+00:00
Tramos …: alta ana.carga 2026-12-10T09:30:46.6770070+00:00; modificación beto.carga 2026-12-10T09:30:46.6860260+00:00
DELETE FROM "Bacheos" → 42501 permission denied for table Bacheos
DELETE FROM "Tramos" WHERE "Codigo" = 'RH00010010' → 42501 permission denied for table Tramos
ALTER TABLE "Bacheos" DISABLE TRIGGER "TR_Bacheos_Trazabilidad" → 42501 must be owner of table Bacheos
Bacheos …: alta ana.carga 2026-12-10T09:30:46.7075670+00:00; modificación ana.carga 2026-12-10T09:30:46.7075670+00:00
cuenta tramos_app; superusuario False; en tramos_aplicacion True
23502: null value in column "AutorDeLaModificacion" of relation "Bacheos" violates not-null constraint
DETAIL: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
NUnit Adapter 5.0.0.0: Test execution complete
  Passed El_alta_y_la_modificacion_del_bacheo_guardan_el_autor_de_cada_una_y_la_fecha_de_la_base [1 s]
  Passed El_alta_y_la_modificacion_del_tramo_guardan_el_autor_de_cada_una_y_la_fecha_de_la_base [13 ms]
  Passed No_borra_bacheos [12 ms]
  Passed No_borra_tramos [1 ms]
  Passed No_apaga_el_disparador_del_bacheo [< 1 ms]
  Passed La_fecha_que_manda_quien_escribe_no_cuenta_en_el_bacheo_la_pone_la_base [6 ms]
  Passed La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion [45 ms]
  Passed Sin_autor_no_se_escribe_un_bacheo [12 ms]
Test Run Successful.
Total tests: 8
     Passed: 8
 Total time: 2.2473 Seconds
$ dotnet test tests/ID-1.Tramos.PostGIS.Tests --no-build --filter Category=DesdeCero --logger "console;verbosity=normal"
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.PostGIS.Tests/bin/Debug/net10.0/Tramos.PostGIS.Tests.dll
   NUnit3TestExecutor discovered 5 of 5 NUnit test cases using Current Discovery mode, Non-Explicit run
> SELECT "Id", "Nombre" FROM "Zonas" ORDER BY 1
< 1 Zona Norte
< 2 Zona Sur
> SELECT "Codigo", "ZonaId" FROM "Rutas" ORDER BY 1
< RH0001 2
< RN9998 1
< RN9999 1
> SELECT "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "AutorDelAlta" FROM "Tramos" WHERE "Codigo" IN ('RN99990020', 'RN99990030') ORDER BY 1
< RN99990020 1 0.000 12.500 tramos_duenio
< RN99990030 2 12.500 20.000 tramos_duenio
> SELECT t."Codigo", b."ProgresivaKm", b."AreaM2", b."Estado" FROM "Bacheos" b JOIN "Tramos" t ON t."Id" = b."TramoId" WHERE t."Codigo" = 'RN99990020' ORDER BY 2
< RN99990020 3.250 1.80 1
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
  Passed HC9_el_conjunto_de_ejemplo_esta_en_la_base_sin_pasos_a_mano [197 ms]
  Passed HC9_la_base_es_PostgreSQL_con_PostGIS_y_no_una_simulada [278 ms]
  Passed HC9_la_base_nacio_con_todas_las_migraciones_aplicadas_y_ninguna_pendiente [676 ms]
  Passed HC9_la_semilla_del_catalogo_v1_esta_en_la_base [8 ms]
> POST api/cuentas/ingreso {"usuario":"carga","clave":"…"}
< 204
> GET api/zonas/1/rutas
< 200 [{"codigo":"RN9998","nombre":"Ruta del puerto","zona":1},{"codigo":"RN9999","nombre":"Ruta de ejemplo","zona":1}]
> POST api/tramos {"codigo":"RN99989000","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5.5}
< 201 Location: http://api:8080/api/tramos/…
> PUT api/tramos/… {"superficie":"NoPavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":6}
< 204
> GET api/tramos/…
< 200 {"id":"…","codigo":"RN99989000","superficie":"NoPavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":6.000}
NUnit Adapter 5.0.0.0: Test execution complete
  Passed HC9_las_rutas_de_la_zona_1_el_alta_la_modificacion_y_la_consulta_de_un_tramo_funcionan [1 s]
Test Run Successful.
Total tests: 5
     Passed: 5
 Total time: 2.9227 Seconds
rc=0
===== 7. la falla provocada: la misma prueba de HC-9 sobre el volumen ya cargado · 06:30:55
$ docker compose ... down        (sin -v: el volumen queda, con lo que escribió el paso 6)
4
$ docker compose ... up -d --wait
rc=0
guias-id1-cero_datos creado 2026-12-10T06:17:20-03:00
$ docker compose ... run --rm integracion dotnet test … --filter Category=DesdeCero
  Passed HC9_el_conjunto_de_ejemplo_esta_en_la_base_sin_pasos_a_mano [506 ms]
  Passed HC9_la_base_es_PostgreSQL_con_PostGIS_y_no_una_simulada [63 ms]
< 4 Banquina
  Passed HC9_la_base_nacio_con_todas_las_migraciones_aplicadas_y_ninguna_pendiente [1 s]
  Passed HC9_la_semilla_del_catalogo_v1_esta_en_la_base [7 ms]
< 422 {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"Ya existe un tramo con el código RN99989000.","traceId":"…","dato":"codigo"}
  Failed HC9_las_rutas_de_la_zona_1_el_alta_la_modificacion_y_la_consulta_de_un_tramo_funcionan [1 s]
  Expected: Created
  But was:  UnprocessableEntity
 < 422 {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"Ya existe un tramo con el código RN99989000.","traceId":"…","dato":"codigo"}
rc=1 (se espera distinto de 0)
===== 8. al terminar · 06:31:55
$ docker compose ... down -v
 Volume guias-id1-cero_claves Removed 
 Volume guias-id1-cero_datos Removed 
$ docker image rm tramos-api:<corrida> tramos-panel:<corrida>
2
$ docker ps -a --filter name=guias-id1-cero
$ docker volume ls --filter name=guias-id1-cero
06:32:02
[rc desde-cero.sh: 0]
```

## 8. Con `PGCTLTIMEOUT` en `compose.yaml` y archivos temporales propios (2026-12-10, 22:13)

Las secciones 1 a 7 quedan como pasaron. Esta sección es una corrida nueva, con dos cambios:

- **`compose.yaml` de ID-1 le da a la base `PGCTLTIMEOUT: "600"`,** que en 7.2 iba en el archivo de límites, fuera del repositorio. La imagen de PostgreSQL usa `pg_ctl` sólo en el primer arranque, para levantar y apagar el servidor temporal de los guiones de inicio (`docker_temp_server_start` y `docker_temp_server_stop` en `docker-entrypoint.sh` de la imagen oficial: `pg_ctl -D "$PGDATA" -m fast -w stop`, <https://github.com/docker-library/postgres/blob/master/docker-entrypoint.sh>), y la variable es cuánto espera: «If not set, the default is 60 seconds» (<https://www.postgresql.org/docs/current/app-pg-ctl.html>). Es el apagado que en la primera vuelta de 7.2 no llegó en 60 s. No cambia la espera del `healthcheck`.
- **`probar.sh` de ID-1 y este guion escriben en una carpeta temporal propia** (`T=$(mktemp -d)`, que se borra al salir), y no en nombres fijos de `/tmp` del equipo: `probar.sh`, sus respuestas, las cookies de las sesiones, la página de ingreso y las claves que lista; este guion, los registros de la construcción y de `probar.sh`. Lo que muestran es lo mismo, salvo que el ingreso de las cuentas de prueba muestra `curl -c <sesion-carga.txt>` en lugar de la ruta del archivo, como ya lo hacían las otras órdenes con cookie.

**Qué se corrió.**

- **2026-12-10, de 22:13:45 a 22:19:47,** el mismo equipo y las mismas imágenes base que la corrida A (Docker Engine 29.10.1, Docker Compose v5.8.1). El guion, del árbol de trabajo, con un `git clone --branch <rama>` de un repositorio de prueba fuera de éste: `f8544cf` más los cambios sin commit, en un commit de prueba que no se conserva (en la salida, `<commit descartable>`). El árbol de `Integracion/ID-1-Compromiso-Desde-Cero` es `8ef89ea` (`git rev-parse <rama>:Integracion/ID-1-Compromiso-Desde-Cero`); como Git lo calcula por el contenido, un commit con los mismos archivos de ID-1 da el mismo árbol.
- **El archivo de variables,** afuera, con claves al azar, `ETIQUETA_ID1=rc-int`, la API en el puerto 19380 y el panel en el 19381. **El archivo de límites,** el de 7.2 sin `PGCTLTIMEOUT`: CPU, memoria y etiquetas del equipo para cada servicio, y `healthcheck: {start_period: 600s}` para la base.
- **Medido aparte, con `docker inspect` del contenedor de la base durante la corrida:** `PGCTLTIMEOUT=600`, que llega de `compose.yaml`, porque el archivo de límites ya no la trae. Y los archivos fijos que escribía la versión anterior (`/tmp/respuesta.txt`, `/tmp/sesion-*.txt`, `/tmp/ingreso.html`, `/tmp/claves-*.txt`) tienen, después de la corrida, la misma hora que antes (la de la corrida 7.2, 06:16 y 06:17); no hay `/tmp/pdc1-*.log`, y no quedó ninguna carpeta temporal nueva.

| Paso | Qué | Resultado |
| --- | --- | --- |
| 0 | el directorio, el volumen y las imágenes, antes | no existen |
| 1 | el clon limpio | `git status --short --ignored` vacío; ni `bin`, ni `obj`, ni `.env` |
| 2 | `build --no-cache` | rc 0; las dos imágenes, creadas a las 22:14:47, después del inicio |
| 3 | `up -d --wait` | rc 0; los dos volúmenes, creados a las 22:14:52 |
| 4 | HC-9, primera cláusula | las cinco migraciones; 2 zonas, 3 rutas, 23 tramos y 1 bacheo; el catálogo; RN9998 y RN9999 en la zona 1 |
| 5 | `probar.sh`, con la carpeta temporal propia | rc 0: **96 bien, 0 mal** |
| 6 | sobre una base nueva (volúmenes de 22:15:31): `run --rm integracion` | **rc 0**. `Base`: 110 en verde; las de la cuenta de la aplicación: 8 en verde; **`DesdeCero`: 5 de 5** |
| 7 | la falla provocada del guion | rc 1, lo esperado: el recorrido da rojo (RN99989000 ya existe, 422); las otras cuatro, en verde |
| 8 | al terminar | `down -v`, las dos imágenes borradas, ningún contenedor ni volumen del proyecto |
| — | el guion | **sale con 0** |

**Lo que esta corrida no prueba.** La base estuvo sana en unos 15 s, así que su apagado no se acercó a los 60 s: un `compose.yaml` sin `PGCTLTIMEOUT` también pasaba esta corrida. Lo que la separa es el `docker inspect`, que muestra que la variable llega al contenedor desde `compose.yaml`. Que 600 s alcancen en un equipo cargado no se provocó: queda SIN VERIFICAR. Tampoco se corrieron dos `probar.sh` a la vez; que no comparten archivos sale de que cada uno crea su carpeta con `mktemp -d`. Y sigue lo de la sección 4: otra computadora y el panel con un navegador.

**Salida**, recortada como la de 7.2 (sin las líneas de restauración y de compilación de `dotnet`, ni los «No test matches», ni el avance de la construcción y de los contenedores en el `build` y el `up`). La clave de la cuenta de prueba, los `traceId` y los id de los tramos y los bacheos van tapados con `…`; el repositorio, el directorio nuevo, el archivo de variables y el de límites, con su nombre entre `<…>`.

```text
$ bash pruebas/desde-cero.sh <repositorio> <rama> <directorio nuevo> <variables> -f <límites>
===== 0. el equipo, antes: sin directorio, sin volumen y sin imagen · 22:13:45
2026-12-10 22:13:45 -0300
$ ls -d <directorio nuevo>
ls: no se puede acceder a '<directorio nuevo>': No existe el fichero o el directorio
$ docker volume ls --filter name=guias-id1-cero
DRIVER    VOLUME NAME
$ docker image ls tramos-api:rc-int tramos-panel:rc-int
(ninguna)
===== 1. el clon limpio · 22:13:45
$ git clone --branch <rama> <repositorio> <directorio nuevo>
$ git status --short --ignored
(fin)
$ git rev-parse HEAD HEAD:Integracion/ID-1-Compromiso-Desde-Cero
<commit descartable>
8ef89ea0d32b64b2207d2130fa427c34e293b32a
$ find . -name bin -o -name obj -o -name '*.env'
(fin)
===== 2. las imágenes, sin caché · 22:13:46
$ docker compose -p guias-id1-cero --env-file <variables> -f compose.yaml -f pruebas/cuentas-de-prueba.yaml build --no-cache
 Image tramos-panel:rc-int Built
 Image tramos-api:rc-int Built
rc=0
tramos-api:rc-int creada 2026-12-10T22:14:47.738347408-03:00
tramos-panel:rc-int creada 2026-12-10T22:14:47.707768541-03:00
===== 3. el sistema, desde cero: up · 22:14:52
$ docker compose ... up -d --wait
rc=0
guias-id1-cero_datos creado 2026-12-10T22:14:52-03:00
guias-id1-cero_claves creado 2026-12-10T22:14:52-03:00
===== 4. HC-9, primera cláusula: la base se creó, se migró y se sembró sola · 22:15:07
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
===== 5. HC-9, segunda cláusula: las pruebas del sistema (zonas y rutas, tramo, bacheo, niveles y autor) · 22:15:08
$ bash pruebas/probar.sh 19380 19381 <variables>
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
===== 6. HC-9, tercera cláusula: las pruebas de integración contra el PostGIS del sistema, sobre una base nueva · 22:15:24
$ docker compose ... down -v      (probar.sh escribió en esta base)
 Volume guias-id1-cero_claves Removed
 Volume guias-id1-cero_datos Removed
$ docker compose ... up -d --wait
rc=0
guias-id1-cero_datos creado 2026-12-10T22:15:31-03:00
guias-id1-cero_claves creado 2026-12-10T22:15:31-03:00
$ docker compose ... -f pruebas/integracion.yaml run --rm integracion
$ dotnet test ID-1-Compromiso-Desde-Cero.slnx --filter Category=Base
Passed!  - Failed:     0, Passed:   110, Skipped:     0, Total:   110, Duration: 1 m 17 s - Tramos.WebAPI.Tests.dll (net10.0)
$ dotnet test tests/ID-1.Tramos.WebAPI.Tests --no-build --filter "Category=Base&(FullyQualifiedName~AltaDeBacheo|FullyQualifiedName~ModificacionDelBacheo)" --logger "console;verbosity=normal"
  Passed TC502_Una_progresiva_fuera_del_tramo_se_rechaza_diciendo_entre_que_progresivas [2 s]
  Passed Alta_valida_201_y_la_consulta_lo_muestra_detectado_en_su_tramo [796 ms]
  Passed Sin_area_400_lo_rechaza_el_contrato_antes_del_caso_de_uso [410 ms]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","13","1.80","progresivaKm","El bacheo tiene que estar dentro del tramo: entre ") [379 ms]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","3.25","0","areaM2","El área del bacheo tiene que ser mayor que cero.") [475 ms]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","3.25","1.234","areaM2","El área del bacheo admite hasta dos decimales.") [524 ms]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","3.25","100000","areaM2","El área del bacheo no puede pasar de 99999.99 m².") [1 s]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990099","3.25","1.80","tramo","No existe el tramo RN99990099.") [518 ms]
  Passed Corregir_el_area_a_2_10_204_y_la_consulta_muestra_el_area_nueva [584 ms]
  Passed Marcar_reparado_204_y_otra_vez_422_con_el_dato_estado [485 ms]
  Passed Sin_area_400_lo_rechaza_el_contrato [468 ms]
  Passed Un_area_que_rompe_el_diccionario_422_con_el_dato_y_sin_guardar("0","El área del bacheo tiene que ser mayor que cero.") [433 ms]
  Passed Un_area_que_rompe_el_diccionario_422_con_el_dato_y_sin_guardar("1.234","El área del bacheo admite hasta dos decimales.") [540 ms]
  Passed Un_area_que_rompe_el_diccionario_422_con_el_dato_y_sin_guardar("100000","El área del bacheo no puede pasar de 99999.99 m².") [443 ms]
  Passed Un_bacheo_que_no_existe_404_en_las_dos_operaciones [501 ms]
$ dotnet test tests/ID-1.Tramos.WebAPI.Tests --no-build --filter "Category=Base&(FullyQualifiedName~Ingreso|FullyQualifiedName~Matriz|FullyQualifiedName~Autor|FullyQualifiedName~PrimerAdministrador|FullyQualifiedName~ZonasYRutas)" --logger "console;verbosity=normal"
  Passed El_alta_del_bacheo_queda_a_nombre_de_la_sesion_y_no_del_cuerpo [2 s]
  Passed El_alta_del_tramo_queda_a_nombre_de_la_sesion_y_no_del_cuerpo [751 ms]
  Passed La_modificacion_del_bacheo_queda_a_nombre_de_la_sesion_y_no_reescribe_el_alta [949 ms]
  Passed La_modificacion_del_tramo_queda_a_nombre_de_la_sesion_y_no_reescribe_el_alta [559 ms]
  Passed Cada_cuenta_de_carga_firma_con_su_nombre [687 ms]
  Passed El_alta_guarda_el_autor_de_la_sesion_y_no_el_del_cuerpo [486 ms]
  Passed Con_la_cookie_del_ingreso_la_misma_consulta_responde_200 [489 ms]
  Passed La_salida_le_pide_al_navegador_que_borre_la_cookie [530 ms]
  Passed La_sesion_dice_a_quien_reconoce_la_API [476 ms]
  Passed Sin_cookie_la_consulta_responde_401_y_no_redirige [588 ms]
  Passed Un_ingreso_rechazado_da_401_sin_cookie_y_sin_decir_que_fallo("operador","Clave-equivocada-1") [4 s]
  Passed Un_ingreso_rechazado_da_401_sin_cookie_y_sin_decir_que_fallo("nadie","Clave-equivocada-1") [448 ms]
  Passed Una_cookie_alterada_da_401 [605 ms]
  Passed Consultar las zonas [1 s]
  Passed Consultar una zona [648 ms]
  Passed Consultar las rutas de una zona [609 ms]
  Passed Consultar las rutas [513 ms]
  Passed Consultar una ruta [768 ms]
  Passed Consultar un tramo [503 ms]
  Passed Consultar los tramos de una ruta [590 ms]
  Passed Dar de alta un tramo [924 ms]
  Passed Modificar un tramo [472 ms]
  Passed Consultar un bacheo [620 ms]
  Passed Consultar los bacheos [589 ms]
  Passed Dar de alta un bacheo [564 ms]
  Passed Modificar un bacheo: el área [584 ms]
  Passed Modificar un bacheo: reparado [420 ms]
  Passed Consultar la trazabilidad de un tramo [521 ms]
  Passed Consultar la trazabilidad de un bacheo [701 ms]
  Passed La_baja_del_tramo_no_la_fija_la_matriz_y_va_con_la_carga [1 s]
  Passed Consultar_los_tramos_de_una_ruta(Nivel1,200) [670 ms]
  Passed Consultar_los_tramos_de_una_ruta(Nivel2,200) [456 ms]
  Passed Consultar_los_tramos_de_una_ruta(SinIdentificar,401) [408 ms]
  Passed Consultar_un_tramo(Nivel1,200) [661 ms]
  Passed Consultar_un_tramo(Nivel2,200) [340 ms]
  Passed Consultar_un_tramo(SinIdentificar,401) [417 ms]
  Passed Dar_de_alta_un_tramo(Nivel1,403) [651 ms]
  Passed Dar_de_alta_un_tramo(Nivel2,201) [1 s]
  Passed Dar_de_alta_un_tramo(SinIdentificar,401) [518 ms]
  Passed El_403_es_un_ProblemDetails_sin_redireccion [366 ms]
  Passed La_autorizacion_va_antes_que_la_validacion(ruta que no existe) [425 ms]
  Passed La_autorizacion_va_antes_que_la_validacion(código fuera del diccionario) [492 ms]
  Passed La_autorizacion_va_antes_que_la_validacion(falta un dato) [652 ms]
  Passed La_sesion_no_pide_nivel_la_cubre_la_politica_de_respaldo [408 ms]
  Passed Con_cuentas_no_crea_otra [852 ms]
  Passed La_primera_cuenta_tiene_el_nivel_4_y_como_es_acumulativo_da_de_alta [4 s]
  Passed Las_cuentas_de_ejemplo_se_crean_con_su_nivel_y_una_sola_vez [450 ms]
  Passed Sin_configuracion_no_hace_nada [461 ms]
  Passed Sin_cuentas_crea_la_primera_y_despues_ya_no [906 ms]
  Passed Una_clave_que_no_cumple_la_politica_no_crea_la_cuenta [484 ms]
  Passed HC1_crear_cambiar_o_borrar_una_zona_o_una_ruta_no_existe_405_para_los_dos_niveles("POST","/api/zonas","{\"numero\":3,\"nombre\":\"Zona Este\"}") [584 ms]
  Passed HC1_crear_cambiar_o_borrar_una_zona_o_una_ruta_no_existe_405_para_los_dos_niveles("PUT","/api/zonas/1","{\"numero\":1,\"nombre\":\"Otra\"}") [396 ms]
  Passed HC1_crear_cambiar_o_borrar_una_zona_o_una_ruta_no_existe_405_para_los_dos_niveles("DELETE","/api/zonas/2",null) [367 ms]
  Passed HC1_crear_cambiar_o_borrar_una_zona_o_una_ruta_no_existe_405_para_los_dos_niveles("POST","/api/rutas","{\"codigo\":\"RN9997\",\"nombre\":\"Otra\",\"zona\":1}") [517 ms]
  Passed HC1_crear_cambiar_o_borrar_una_zona_o_una_ruta_no_existe_405_para_los_dos_niveles("PUT","/api/rutas/RN9999","{\"codigo\":\"RN9999\",\"nombre\":\"Otra\",\"zona\":1}") [393 ms]
  Passed HC1_crear_cambiar_o_borrar_una_zona_o_una_ruta_no_existe_405_para_los_dos_niveles("DELETE","/api/rutas/RH0001",null) [378 ms]
  Passed HC1_las_rutas_de_la_zona_1_son_RN9998_y_RN9999_y_no_RH0001 [379 ms]
  Passed HC1_las_zonas_se_ven_con_su_numero_y_su_nombre [549 ms]
  Passed Una_zona_que_no_existe_404_tambien_al_pedir_sus_rutas [461 ms]
$ dotnet test tests/ID-1.Tramos.PostGIS.Tests --no-build --filter Category=CuentaDeLaApp --logger "console;verbosity=normal"
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.PostGIS.Tests/bin/Debug/net10.0/Tramos.PostGIS.Tests.dll
   NUnit3TestExecutor discovered 8 of 8 NUnit test cases using Current Discovery mode, Non-Explicit run
Bacheos …: alta ana.carga 2026-12-11T01:18:52.7862100+00:00; modificación ana.carga 2026-12-11T01:18:52.7862100+00:00
Bacheos …: alta ana.carga 2026-12-11T01:18:52.7862100+00:00; modificación beto.carga 2026-12-11T01:18:52.8579390+00:00
Tramos …: alta ana.carga 2026-12-11T01:18:52.9228790+00:00; modificación ana.carga 2026-12-11T01:18:52.9228790+00:00
Tramos …: alta ana.carga 2026-12-11T01:18:52.9228790+00:00; modificación beto.carga 2026-12-11T01:18:52.9414100+00:00
DELETE FROM "Bacheos" → 42501 permission denied for table Bacheos
DELETE FROM "Tramos" WHERE "Codigo" = 'RH00010010' → 42501 permission denied for table Tramos
ALTER TABLE "Bacheos" DISABLE TRIGGER "TR_Bacheos_Trazabilidad" → 42501 must be owner of table Bacheos
Bacheos …: alta ana.carga 2026-12-11T01:18:53.0717440+00:00; modificación ana.carga 2026-12-11T01:18:53.0717440+00:00
cuenta tramos_app; superusuario False; en tramos_aplicacion True
23502: null value in column "AutorDeLaModificacion" of relation "Bacheos" violates not-null constraint
DETAIL: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
NUnit Adapter 5.0.0.0: Test execution complete
  Passed El_alta_y_la_modificacion_del_bacheo_guardan_el_autor_de_cada_una_y_la_fecha_de_la_base [1 s]
  Passed El_alta_y_la_modificacion_del_tramo_guardan_el_autor_de_cada_una_y_la_fecha_de_la_base [57 ms]
  Passed No_borra_bacheos [10 ms]
  Passed No_borra_tramos [3 ms]
  Passed No_apaga_el_disparador_del_bacheo [76 ms]
  Passed La_fecha_que_manda_quien_escribe_no_cuenta_en_el_bacheo_la_pone_la_base [4 ms]
  Passed La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion [26 ms]
  Passed Sin_autor_no_se_escribe_un_bacheo [11 ms]
Test Run Successful.
Total tests: 8
     Passed: 8
 Total time: 2.1893 Seconds
$ dotnet test tests/ID-1.Tramos.PostGIS.Tests --no-build --filter Category=DesdeCero --logger "console;verbosity=normal"
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.PostGIS.Tests/bin/Debug/net10.0/Tramos.PostGIS.Tests.dll
   NUnit3TestExecutor discovered 5 of 5 NUnit test cases using Current Discovery mode, Non-Explicit run
> SELECT "Id", "Nombre" FROM "Zonas" ORDER BY 1
< 1 Zona Norte
< 2 Zona Sur
> SELECT "Codigo", "ZonaId" FROM "Rutas" ORDER BY 1
< RH0001 2
< RN9998 1
< RN9999 1
> SELECT "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "AutorDelAlta" FROM "Tramos" WHERE "Codigo" IN ('RN99990020', 'RN99990030') ORDER BY 1
< RN99990020 1 0.000 12.500 tramos_duenio
< RN99990030 2 12.500 20.000 tramos_duenio
> SELECT t."Codigo", b."ProgresivaKm", b."AreaM2", b."Estado" FROM "Bacheos" b JOIN "Tramos" t ON t."Id" = b."TramoId" WHERE t."Codigo" = 'RN99990020' ORDER BY 2
< RN99990020 3.250 1.80 1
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
  Passed HC9_el_conjunto_de_ejemplo_esta_en_la_base_sin_pasos_a_mano [239 ms]
  Passed HC9_la_base_es_PostgreSQL_con_PostGIS_y_no_una_simulada [37 ms]
  Passed HC9_la_base_nacio_con_todas_las_migraciones_aplicadas_y_ninguna_pendiente [640 ms]
  Passed HC9_la_semilla_del_catalogo_v1_esta_en_la_base [37 ms]
> POST api/cuentas/ingreso {"usuario":"carga","clave":"…"}
< 204
> GET api/zonas/1/rutas
< 200 [{"codigo":"RN9998","nombre":"Ruta del puerto","zona":1},{"codigo":"RN9999","nombre":"Ruta de ejemplo","zona":1}]
> POST api/tramos {"codigo":"RN99989000","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5.5}
< 201 Location: http://api:8080/api/tramos/…
> PUT api/tramos/… {"superficie":"NoPavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":6}
< 204
> GET api/tramos/…
< 200 {"id":"…","codigo":"RN99989000","superficie":"NoPavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":6.000}
NUnit Adapter 5.0.0.0: Test execution complete
  Passed HC9_las_rutas_de_la_zona_1_el_alta_la_modificacion_y_la_consulta_de_un_tramo_funcionan [1 s]
Test Run Successful.
Total tests: 5
     Passed: 5
 Total time: 2.6671 Seconds
rc=0
===== 7. la falla provocada: la misma prueba de HC-9 sobre el volumen ya cargado · 22:19:00
$ docker compose ... down        (sin -v: el volumen queda, con lo que escribió el paso 6)
4
$ docker compose ... up -d --wait
rc=0
guias-id1-cero_datos creado 2026-12-10T22:15:31-03:00
$ docker compose ... run --rm integracion dotnet test … --filter Category=DesdeCero
  Passed HC9_el_conjunto_de_ejemplo_esta_en_la_base_sin_pasos_a_mano [407 ms]
  Passed HC9_la_base_es_PostgreSQL_con_PostGIS_y_no_una_simulada [11 ms]
< 4 Banquina
  Passed HC9_la_base_nacio_con_todas_las_migraciones_aplicadas_y_ninguna_pendiente [1 s]
  Passed HC9_la_semilla_del_catalogo_v1_esta_en_la_base [3 ms]
< 422 {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"Ya existe un tramo con el código RN99989000.","traceId":"…","dato":"codigo"}
  Failed HC9_las_rutas_de_la_zona_1_el_alta_la_modificacion_y_la_consulta_de_un_tramo_funcionan [1 s]
  Expected: Created
  But was:  UnprocessableEntity
 < 422 {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"Ya existe un tramo con el código RN99989000.","traceId":"…","dato":"codigo"}
rc=1 (se espera distinto de 0)
===== 8. al terminar · 22:19:42
$ docker compose ... down -v
 Volume guias-id1-cero_claves Removed
 Volume guias-id1-cero_datos Removed
$ docker image rm tramos-api:rc-int tramos-panel:rc-int
2
$ docker ps -a --filter name=guias-id1-cero
$ docker volume ls --filter name=guias-id1-cero
22:19:47
[rc desde-cero.sh: 0]
```
