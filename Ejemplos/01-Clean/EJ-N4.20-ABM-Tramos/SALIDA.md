# EJ-N4.20 · Salida

El ABM de tramos del panel sobre la API por loopback: la lista con su estado en la dirección, cortada en la base; el alta en dos pasos con el `Wizard`, la modificación y la baja con la guarda del `Dialog`; el acuse sólo con el sí del servidor. Sobre la carpeta completa: EJ-N3.16, el panel de EJ-N4.19, la biblioteca de EJ-N4.13 y lo que suma este ejemplo (ver `README.md`).

## Qué se corrió

- **Fecha:** 2026-12-09, de 08:19:29 a 08:23:13 (hora de Argentina; 11:19:29 a 11:23:13 UTC, como la muestra el contenedor). Este ejemplo, de 08:20:31 a 08:21:35; sus fallas provocadas y el estado final, después.
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`dotnet --version`: 10.0.403) y `postgis/postgis:18-3.7` (PostgreSQL 18.7, PostGIS 3.7.0 disponible). El digest de la imagen de PostGIS no se midió en esta corrida: SIN VERIFICAR.
- **Cómo se abren los contenedores** (desde la raíz del repo; las órdenes de abajo se escriben dentro del SDK, desde la carpeta del ejemplo):

```bash
docker run -d --name ej-pg -e POSTGRES_PASSWORD=guias -v ej-pg:/var/lib/postgresql postgis/postgis:18-3.7
docker run --rm -it --network container:ej-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  -e "ConnectionStrings__TramosPruebas=Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
# la semilla, desde otra terminal, en la raíz del ejemplo:
docker exec -i ej-pg psql -U postgres -d tramos < sembrar.sql
```

- **Dónde:** sobre una copia del repo dentro del contenedor; el repo se montó en sólo lectura y de ahí salen los `cp` que deshacen cada falla provocada. El último paso compara la copia con el original: quedaron iguales.
- **Las bases:** `tramos` es la de la aplicación; las pruebas con base usan `tramos_pruebas` y `tramos_pruebas_api`, que cada prueba borra, migra y siembra.
- **Loopback:** la API en `http://127.0.0.1:5080` y el panel en `http://127.0.0.1:5081`, en el mismo contenedor. Las pruebas de la categoría `Api` dibujan el ABM con bUnit contra esa API. Escriben en la base (dan de alta `RN99990040`, cambian la superficie de `RN99990030` y dan de baja `RN99980210`), y las páginas del paso 10 se pidieron después: por eso muestran esos cambios.
- **Segunda corrida (paso 15):** 2026-12-09, de 10:21:33 a 10:22:23 (13:21:33 a 13:22:23 UTC), con las mismas imágenes; la de PostGIS es `postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269` (PostgreSQL 18.7). Cambió `AbmDeTramos.razor` (la región viva del acuse, en las mismas cuatro líneas: no se corre ningún número de línea) y una prueba del panel suma una afirmación. Los pasos 1 a 14 son de la primera corrida. Las 5 pruebas de la categoría `Api` no se volvieron a correr: miran el acuse por `[data-acuse]`, que no cambió.
- **Sin navegador:** lo que se ve es el HTML que manda el panel (`curl`) y el que dibuja bUnit. El modal y el menú «⋮» se ven en bUnit; en `curl`, el menú está en el HTML con `hidden`.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build EJ-N4.20-ABM-Tramos.slnx` | 0 | las seis capas, la biblioteca, el panel y cinco proyectos de pruebas; 0 avisos, 0 errores |
| 2 | `dotnet list … reference` del panel | 0 | `Contracts` y `Componentes` |
| 3 | `dotnet test … --filter "Category!=Base&Category!=Api"` | 0 | 138 en verde: 50 Domain, 15 Application, 17 Infrastructure, 2 WebAPI y 54 del panel |
| 4 | Las pruebas del panel, con su salida | 0 | 54 en verde; aquí, la salida de las 24 nuevas (ABM, estado de la lista y hoja) |
| 5 | `dotnet test … --filter "Category=Base"` | 0 | 53 en verde: 22 Infrastructure y 31 WebAPI; aquí, la salida de las 15 nuevas (la página en la base y el ABM por la API) |
| 6 | `dotnet ef database update` | 0 | crea `tramos` y le aplica `Inicial` y `Bacheos`: el ABM no cambia el esquema |
| 7 | `sembrar.sql` | 0 | 2 zonas, 3 rutas, 23 tramos (los 2 del caso y 21 de `RN9998`) y el bacheo de `RN99990020` |
| 8 | La API en 5080 y las 5 pruebas del ABM contra ella | 0 | la página 3 y el filtro los resuelve la API; el 422 de la ruta queda en el código y el del destino en el destino; acuse del alta con el código guardado y de la modificación; la baja de un tramo con bacheos, rechazada |
| 9 | `curl` a la API | 0 | la página 3 de 10 con su total; `size=7` da 400 |
| 10 | `curl` al panel | 0 | 200 en las cinco direcciones; la página 3 con su paginador, el orden descendente, el vacío del filtro, los valores inválidos convertidos y el detalle |
| 11 | **Falla provocada 1:** el acuse por la intención (antes de llamar a la API) | **1** | con el 422 del alta, el acuse verde queda en la pantalla |
| 12 | **Falla provocada 2:** cambiar el orden sin volver a la página 1 | **1** | el enlace del orden lleva a `page=3`; fallan las dos pruebas que lo miran |
| 13 | **Falla provocada 3:** el filtro escrito en LINQ sobre el objeto de valor | **1** | EF Core no lo traduce: `InvalidOperationException`; fallan las 3 pruebas que filtran |
| 14 | Estado final, sin la categoría `Api` | 0 | 191 en verde (50, 15, 39, 33 y 54); la copia, igual al original |
| 15 | **Segunda corrida:** la región viva del acuse, siempre dibujada | 0 | 191 en verde sin la categoría `Api` (50, 15, 39, 54 y 33); con el ABM de antes falla 1 de las 54 del panel |

## Lo que sirve a quien escribe

- **El estado de la lista está entero en la dirección** (pasos 4 y 10): `curl` a `/tramos?page=3&size=10&orden=codigo` trae la página 3 ya dibujada, con «23 tramos · página 3 de 3» y el paginador como enlaces (`tramos?page=2&size=10&orden=codigo`, …). Es lo que ve quien recarga con F5 o recibe la dirección por chat. Con `page=abc&size=7&orden=nombre`, el panel pidió la página 1, de 10, por código: lo que no sirve vuelve al valor por omisión.
- **La página la corta la base** (paso 5): el SQL de la lista lleva `ORDER BY t."Codigo", t."Id"` y `LIMIT @p1 OFFSET @p` (10 y 20 en la página 3), y el total sale de un `count(*)` aparte. Con filtro, la condición `"Codigo" LIKE @p0` va en una subconsulta, con el texto como parámetro (`'%RN9998002%'`), y `%` o `_` se buscan como texto (`'%\%%'`): 0 tramos.
- **Por qué el filtro va en SQL** (paso 13): escrito en LINQ como `t.Codigo!.Valor.Contains(…)`, EF Core responde «The LINQ expression … could not be translated»: el código es un objeto de valor con conversión.
- **Cambiar el orden vuelve a la página 1** (paso 12): sin esa regla, el enlace del encabezado lleva a `page=3` con el orden nuevo, y quien estaba en la página 3 de un orden cae en la página 3 de otro.
- **El acuse es el resultado** (pasos 4, 8 y 11): con 201 el panel pide el tramo en la ubicación que devolvió el servidor y el acuse dice el código guardado («Tramo RN99990040 guardado.», aunque se escribió ` rn99990040 `); la lista se lee otra vez. Con el acuse puesto antes de llamar (paso 11), un 422 deja el acuse verde a la vista junto al error.
- **El rechazo queda en el modal, en su campo** (pasos 4 y 8): «La ruta RN1234 no existe.» debajo del código (el asistente vuelve al paso 1); «La progresiva de destino tiene que ser mayor que la de origen.» debajo del destino, con `aria-invalid="true"` y lo escrito intacto (`value="20"`).
- **La baja** (pasos 4 y 8): la guarda dice «¿Dar de baja el tramo RN99990030?» y el botón es «Dar de baja», con la variante de peligro; «Cancelar» no manda nada. Un tramo con bacheos da 422 y la pantalla dice «No se dio de baja: El tramo RN99990020 tiene bacheos: no se puede dar de baja.», sin acuse.
- **La fila** (paso 4): las acciones, en orden, son `a:ver`, `button:editar`, `button:mas` y, dentro del menú (oculto hasta abrirlo), `button:baja`. Ver es un enlace (lleva a `/tramos/{id}`); lo que cambia estado es un botón.
- **El verbo que falta:** la prueba heredada del 405 usaba `DELETE`; con la baja, `DELETE` existe (para un Id que no existe responde 404, medido en una corrida anterior que no está en esta salida). La prueba usa ahora `PATCH` (405).
- **En curso:** «Dando de alta…», deshabilitado y con `aria-busy="true"`, y «Cancelar» también deshabilitado (paso 4).

- **La región viva del acuse está antes del sí** (paso 15): el contenedor con `role="status"` está en la página desde el principio, vacío; el acuse (`data-acuse`) aparece adentro. Con el ABM de antes, la prueba del 422 del alta falla porque no lo encuentra.

## Salida completa

### 1. La solución compila

```text
$ dotnet build EJ-N4.20-ABM-Tramos.slnx
  Determining projects to restore...
  Restored EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.WebAPI.Tests/EJ-N4.20.Tramos.WebAPI.Tests.csproj (in 334 ms).
  Restored EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Panel.Tests/EJ-N4.20.Tramos.Panel.Tests.csproj (in 334 ms).
  Restored EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Domain.Tests/EJ-N4.20.Tramos.Domain.Tests.csproj (in 2 ms).
  Restored EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Infrastructure.Tests/EJ-N4.20.Tramos.Infrastructure.Tests.csproj (in 2 ms).
  Restored EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Application.Tests/EJ-N4.20.Tramos.Application.Tests.csproj (in 2 ms).
  Restored EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/EJ-N4.20.Tramos.Panel.csproj (in 4 ms).
  Restored EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Infrastructure/EJ-N4.20.Tramos.Infrastructure.csproj (in 3 ms).
  Restored EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Domain/EJ-N4.20.Tramos.Domain.csproj (in 1 ms).
  Restored EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/EJ-N4.20.Tramos.Contracts.csproj (in 0.9 ms).
  Restored EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Application/EJ-N4.20.Tramos.Application.csproj (in 1 ms).
  Restored EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/EJ-N4.20.Componentes.csproj (in 1 ms).
  Restored EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.WebAPI/EJ-N4.20.Tramos.WebAPI.csproj (in 78 ms).
  EJ-N4.20.Tramos.Domain -> EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N4.20.Tramos.Application -> EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N4.20.Tramos.Contracts -> EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N4.20.Tramos.Infrastructure -> EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N4.20.Componentes -> EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/bin/Debug/net10.0/Componentes.dll
  EJ-N4.20.Tramos.WebAPI -> EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N4.20.Tramos.Infrastructure.Tests -> EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
  EJ-N4.20.Tramos.Domain.Tests -> EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
  EJ-N4.20.Tramos.Application.Tests -> EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
  EJ-N4.20.Tramos.Panel -> EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N4.20.Tramos.WebAPI.Tests -> EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
  EJ-N4.20.Tramos.Panel.Tests -> EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:12.53
[rc=0]
```

### 2. El panel referencia Contracts y la biblioteca

```text
$ dotnet list src/EJ-N4.20.Tramos.Panel/EJ-N4.20.Tramos.Panel.csproj reference
Project reference(s)
--------------------
../EJ-N4.20.Tramos.Contracts/EJ-N4.20.Tramos.Contracts.csproj
../EJ-N4.20.Componentes/EJ-N4.20.Componentes.csproj
[rc=0]
```

### 3. Las pruebas que no piden base ni API

```text
$ dotnet test EJ-N4.20-ABM-Tramos.slnx --no-build --filter Category\!=Base\&Category\!=Api
Test run for EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    50, Skipped:     0, Total:    50, Duration: 33 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)

Passed!  - Failed:     0, Passed:    15, Skipped:     0, Total:    15, Duration: 89 ms - Tramos.Application.Tests.dll (net10.0)
Test run for EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 1 s - Tramos.Infrastructure.Tests.dll (net10.0)
Test run for EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    54, Skipped:     0, Total:    54, Duration: 2 s - Tramos.Panel.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 305 ms - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]
```

### 4. Las pruebas del panel: el ABM, el estado de la lista y la hoja

```text
$ dotnet test tests/EJ-N4.20.Tramos.Panel.Tests/EJ-N4.20.Tramos.Panel.Tests.csproj --no-build --filter Category\!=Api --logger console\;verbosity=detailed
… (salida de las 30 pruebas heredadas de EJ-N3.16 y EJ-N4.19 omitida: 30 en verde, 0 en rojo)
  Passed Con_201_hay_acuse_con_el_codigo_que_guardo_el_servidor_y_la_lista_se_vuelve_a_leer [347 ms]
  Standard Output Messages:
   el panel pidió: GET /api/tramos/pagina?page=1&size=10&orden=codigo
   el panel pidió: POST /api/tramos {"codigo":"rn99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
   el panel pidió: GET /api/tramos/441d87dc-e90e-4586-b513-3cbc34b80b6c
   el panel pidió: GET /api/tramos/pagina?page=1&size=10&orden=codigo
  Passed La_baja_confirmada_con_204_da_acuse_y_la_lista_ya_no_la_trae [11 ms]
  Standard Output Messages:
   el panel pidió: GET /api/tramos/pagina?page=1&size=10&orden=codigo
   el panel pidió: DELETE /api/tramos/8f1c2a3e-0000-4000-8000-000000000030
   el panel pidió: GET /api/tramos/pagina?page=1&size=10&orden=codigo
  Passed La_baja_pasa_por_una_guarda_que_nombra_el_tramo_y_cancelar_no_borra [6 ms]
  Standard Output Messages:
   <div class="modal" role="dialog" aria-modal="true" aria-labelledby="dialogo-titulo" aria-describedby="dialogo-aviso" b-fho31t0ati=""><h2 class="modal__titulo" id="dialogo-titulo" b-fho31t0ati="">¿Dar de baja el tramo RN99990030?</h2>
             <p class="modal__aviso" id="dialogo-aviso" b-fho31t0ati="">El tramo deja de estar en la red. No se puede deshacer.</p>
             <div class="modal__pie" b-fho31t0ati=""><button type="button" class="btn btn--secundario" data-accion="cancelar" blazor:onclick="14" b-fho31t0ati="">Cancelar</button>
                 <button type="button" class="btn btn--danger" data-accion="confirmar" blazor:onclick="15" b-fho31t0ati="">Dar de baja</button></div></div>
  Passed La_baja_que_el_servidor_rechaza_no_da_acuse_y_dice_por_que [10 ms]
  Standard Output Messages:
   el panel pidió: GET /api/tramos/pagina?page=1&size=10&orden=codigo
   el panel pidió: DELETE /api/tramos/8f1c2a3e-0000-4000-8000-000000000020
   el panel pidió: GET /api/tramos/pagina?page=1&size=10&orden=codigo
  Passed La_fila_ver_y_editar_con_iconos_y_la_baja_aparte_en_el_menu [2 ms]
  Standard Output Messages:
   acciones de la fila: a:ver, button:editar, button:mas, button:baja
  Passed La_modificacion_manda_lo_corregido_y_con_204_da_acuse [13 ms]
  Standard Output Messages:
   el panel pidió: GET /api/tramos/pagina?page=1&size=10&orden=codigo
   el panel pidió: PUT /api/tramos/8f1c2a3e-0000-4000-8000-000000000030 {"superficie":"Pavimentada","progresivaOrigenKm":12.5,"progresivaDestinoKm":20}
   el panel pidió: GET /api/tramos/pagina?page=1&size=10&orden=codigo
  Passed La_pagina_3_ordenada_es_la_que_pide_la_direccion_y_el_paginador_son_enlaces [9 ms]
  Standard Output Messages:
   el panel pidió: GET /api/tramos/pagina?page=3&size=10&orden=-codigo
   filas: RN99980030, RN99980020, RN99980010
   <nav class="pager" aria-label="Páginas"><a class="pager__link" href="tramos?page=2&amp;size=10&amp;orden=-codigo" rel="prev">Anterior</a><a class="pager__link" href="tramos?page=1&amp;size=10&amp;orden=-codigo">1</a><a class="pager__link" href="tramos?page=2&amp;size=10&amp;orden=-codigo">2</a><span class="pager__link is-active" aria-current="page">3</span><span class="pager__link is-disabled" aria-disabled="true">Siguiente</span></nav>
  Passed Los_dos_vacios_no_son_el_mismo_estado [2 ms]
  Standard Output Messages:
   <p class="msg-state" data-vacio="sin-datos">Todavía no hay tramos. Dé de alta el primero con «Nuevo tramo».</p>
   <p class="msg-state" data-vacio="sin-coincidencias">Ningún tramo tiene «ZZ» en el código. <a href="tramos?page=1&amp;size=10&amp;orden=codigo">Quitar el filtro</a></p>
  Passed Los_valores_que_no_sirven_vuelven_a_los_de_omision_antes_de_pedir [< 1 ms]
  Standard Output Messages:
   el panel pidió: GET /api/tramos/pagina?page=1&size=10&orden=codigo
  Passed Mientras_el_alta_corre_el_boton_queda_deshabilitado_con_su_rotulo [14 ms]
  Standard Output Messages:
   <button type="button" class="btn btn--primario" data-accion="confirmar" disabled="" aria-busy="true" blazor:onclick="41" b-67zqie3w61="">Dando de alta…</button>
  Passed Sin_codigo_el_asistente_no_avanza_y_no_se_llama_a_la_API [4 ms]
  Passed Un_422_del_alta_queda_en_el_modal_al_lado_de_su_campo_y_sin_acuse [10 ms]
  Standard Output Messages:
   el panel pidió: GET /api/tramos/pagina?page=1&size=10&orden=codigo
   el panel pidió: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":31.5,"progresivaDestinoKm":20}
   <div class="form__row"><label class="form__label" for="alta-destino">Progresiva de destino (km)</label>
                         <input class="form__input" id="alta-destino" type="number" step="0.001" aria-invalid="true" aria-describedby="alta-destino-error" value="20" blazor:onchange="67">
                         <p class="form__error" id="alta-destino-error">La progresiva de destino tiene que ser mayor que la de origen.</p></div>
  Passed Un_422_del_codigo_vuelve_al_paso_1_con_el_mensaje_en_el_codigo [9 ms]
  Passed Cada_parametro_se_convierte_a_mano("3","25"," rn9998 ","-codigo",3,25,"rn9998","-codigo") [< 1 ms]
  Standard Output Messages:
 page=3 size=25 q= rn9998  orden=-codigo -> tramos?page=3&size=25&orden=-codigo&q=rn9998
  Passed Cada_parametro_se_convierte_a_mano(null,null,null,null,1,10,null,"codigo") [< 1 ms]
  Standard Output Messages:
 page=∅ size=∅ q=∅ orden=∅ -> tramos?page=1&size=10&orden=codigo
  Passed Cada_parametro_se_convierte_a_mano("abc","7","   ","nombre",1,10,null,"codigo") [< 1 ms]
  Standard Output Messages:
 page=abc size=7 q=    orden=nombre -> tramos?page=1&size=10&orden=codigo
  Passed Cada_parametro_se_convierte_a_mano("0","-10","","ORIGEN",1,10,null,"codigo") [< 1 ms]
  Standard Output Messages:
 page=0 size=-10 q= orden=ORIGEN -> tramos?page=1&size=10&orden=codigo
  Passed Cada_parametro_se_convierte_a_mano("+2","1e1",null,null,1,10,null,"codigo") [< 1 ms]
  Standard Output Messages:
 page=+2 size=1e1 q=∅ orden=∅ -> tramos?page=1&size=10&orden=codigo
  Passed Cada_parametro_se_convierte_a_mano("99999999999","50",null,"-origen",1,50,null,"-origen") [< 1 ms]
  Standard Output Messages:
 page=99999999999 size=50 q=∅ orden=-origen -> tramos?page=1&size=50&orden=-origen
  Passed Cambiar_orden_tamano_o_filtro_vuelve_a_la_pagina_1_y_cambiar_de_pagina_no_toca_lo_demas [< 1 ms]
  Passed El_texto_del_filtro_viaja_escapado [< 1 ms]
  Passed Cada_clase_de_un_componente_esta_en_la_hoja [12 ms]
  Standard Output Messages:
 91 clases usadas; 99 definidas en las hojas
  Passed Ningun_color_literal_fuera_de_los_tokens [4 ms]
  Passed Ningun_componente_escribe_estilos [1 ms]

Total tests: 54
Passed: 54
[rc=0]
```

### 5. Con base: la página cortada en la base y el ABM por la API

```text
$ dotnet test EJ-N4.20-ABM-Tramos.slnx --no-build --filter Category=Base --logger console\;verbosity=detailed
… (salida de las 38 pruebas heredadas de EJ-N3.16 y EJ-N4.19 omitida: 38 en verde, 0 en rojo)
  Passed La_baja_de_un_tramo_con_bacheos_422_y_el_tramo_sigue [7 s]
  Standard Output Messages:
 > GET /api/tramos?ruta=RN9999
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < [{"id":"87f0740c-e37b-444b-96e2-3f44f93c75bc","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"a15cca83-88bd-45b2-8ddb-6024935626e5","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}]

 > DELETE /api/tramos/87f0740c-e37b-444b-96e2-3f44f93c75bc
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no se puede dar de baja.","status":422,"detail":"El tramo RN99990020 tiene bacheos: no se puede dar de baja.","traceId":"00-0c03bfaa2c2e3ad6c15da09851a385a7-2501250d0c4c2556-00"}

 > GET /api/tramos/87f0740c-e37b-444b-96e2-3f44f93c75bc
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < {"id":"87f0740c-e37b-444b-96e2-3f44f93c75bc","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500}
  Passed La_baja_de_un_tramo_sin_bacheos_204_y_despues_404 [3 s]
  Standard Output Messages:
 > GET /api/tramos?ruta=RN9999
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < [{"id":"4b3d38c4-aa95-4297-a94d-bb07ab41f1b1","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"1a761c4f-d1e6-47ea-b656-8093dc3cd1de","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}]

 > DELETE /api/tramos/1a761c4f-d1e6-47ea-b656-8093dc3cd1de
 < 204 No Content

 > GET /api/tramos/1a761c4f-d1e6-47ea-b656-8093dc3cd1de
 < 404 Not Found
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-7627d78f70ce4294986102754d2e0dd6-b5a47a2bb29f543d-00"}
  Passed La_pagina_3_de_10_con_23_tramos_trae_3_y_el_total [1 s]
  Standard Output Messages:
 > GET /api/tramos/pagina?page=3&size=10&orden=codigo
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < {"tramos":[{"id":"752fe6fb-fcad-4340-960b-52ffe6934e61","codigo":"RN99980210","superficie":"Pavimentada","progresivaOrigenKm":100.000,"progresivaDestinoKm":105.000},{"id":"d0a0d869-6b17-4fe1-a6a3-7db9cd97d842","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"c62191bf-d3d8-4b99-89f6-c87659f64ac8","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}],"total":23,"pagina":3,"tamano":10}
  Passed Modificar_con_destino_menor_que_origen_422_con_el_dato_y_el_tramo_queda_como_estaba [376 ms]
  Standard Output Messages:
 > GET /api/tramos?ruta=RN9999
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < [{"id":"f9504d43-170d-400e-b090-028fa6f4c300","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"a7d7d866-219c-4d7b-8f9a-abb1a2ae5403","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}]

 > PUT /api/tramos/a7d7d866-219c-4d7b-8f9a-abb1a2ae5403
 > {"superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":12.5}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla de la modificación.","status":422,"detail":"La progresiva de destino tiene que ser mayor que la de origen.","traceId":"00-3131862d8e7dfbe8c932ceca85e5fc27-8587d82431a6d8c4-00","dato":"progresivaDestinoKm"}

 > GET /api/tramos/a7d7d866-219c-4d7b-8f9a-abb1a2ae5403
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < {"id":"a7d7d866-219c-4d7b-8f9a-abb1a2ae5403","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}
  Passed Modificar_con_una_superficie_fuera_del_catalogo_400_y_uno_que_no_existe_404 [282 ms]
  Standard Output Messages:
 > GET /api/tramos?ruta=RN9999
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < [{"id":"6fcd9e43-b160-4289-9e4d-ab60ae39d58e","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"9587c4f6-d8e2-4646-9700-8456a67d8889","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}]

 > PUT /api/tramos/9587c4f6-d8e2-4646-9700-8456a67d8889
 > {"superficie":"Ripio","progresivaOrigenKm":12.5,"progresivaDestinoKm":20}
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-e322e31ed96f5b535d15a57e41feba3a-4c5363b2f4fc804c-00"}

 > PUT /api/tramos/00000000-0000-0000-0000-000000000000
 > {"superficie":"Pavimentada","progresivaOrigenKm":12.5,"progresivaDestinoKm":20}
 < 404 Not Found
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-b2041d42e2caa71716af234c15d3e90c-8ce3bb01b93c9368-00"}
  Passed Modificar_la_superficie_204_y_la_consulta_muestra_la_nueva [210 ms]
  Standard Output Messages:
 > GET /api/tramos?ruta=RN9999
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < [{"id":"bb6f2f1e-ca3d-4c3a-b303-ad5ca9fbbfae","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"c0dc6eec-b056-45f8-8920-6a978138b4db","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}]

 > PUT /api/tramos/c0dc6eec-b056-45f8-8920-6a978138b4db
 > {"superficie":"Pavimentada","progresivaOrigenKm":12.5,"progresivaDestinoKm":20}
 < 204 No Content

 > GET /api/tramos/c0dc6eec-b056-45f8-8920-6a978138b4db
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < {"id":"c0dc6eec-b056-45f8-8920-6a978138b4db","codigo":"RN99990030","superficie":"Pavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}
  Passed Un_parametro_fuera_de_su_lista_400("/api/tramos/pagina?page=0") [433 ms]
  Standard Output Messages:
 > GET /api/tramos/pagina?page=0
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"page":["La página empieza en 1."]},"traceId":"00-426a6f626feb6b6580efc497f93d91d1-6e163fc72ffb127c-00"}
  Passed Un_parametro_fuera_de_su_lista_400("/api/tramos/pagina?size=7") [898 ms]
  Standard Output Messages:
 > GET /api/tramos/pagina?size=7
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"size":["El tamaño de página es 10, 25 o 50."]},"traceId":"00-b51708a72b09f564fd86931cda56dbb6-9e23812da8f1aed2-00"}
  Passed Un_parametro_fuera_de_su_lista_400("/api/tramos/pagina?orden=nombre") [898 ms]
  Standard Output Messages:
 > GET /api/tramos/pagina?orden=nombre
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"orden":["El orden es codigo, -codigo, origen o -origen."]},"traceId":"00-3e68a35a2b653ae979df59378df97470-e36772647cb81ea6-00"}
  Passed El_filtro_busca_dentro_del_codigo_en_la_base_y_sin_importar_mayusculas [932 ms]
  Standard Output Messages:
 SQL> SELECT count(*)::int
      FROM (
          SELECT * FROM "Tramos" WHERE "Codigo" LIKE @p0
      ) AS t
      p0 = '%RN9998002%'
 SQL> SELECT t."Id", t."Codigo", t."Superficie", t."ProgresivaOrigenKm", t."ProgresivaDestinoKm"
      FROM (
          SELECT * FROM "Tramos" WHERE "Codigo" LIKE @p0
      ) AS t
      ORDER BY t."Codigo", t."Id"
      LIMIT @p2 OFFSET @p1
      p0 = '%RN9998002%'
      @p2 = 10
      @p1 = 0
 Total 1; en la página: RN99980020
  Passed El_orden_descendente_invierte_la_lista [919 ms]
  Standard Output Messages:
 SQL> SELECT count(*)::int
      FROM "Tramos" AS t
 SQL> SELECT t."Id", t."Codigo", t."Superficie", t."ProgresivaOrigenKm", t."ProgresivaDestinoKm"
      FROM "Tramos" AS t
      ORDER BY t."Codigo" DESC, t."Id"
      LIMIT @p1 OFFSET @p
      @p1 = 10
      @p = 0
 Total 23; en la página: RN99990030, RN99990020, RN99980210, RN99980200, RN99980190, RN99980180, RN99980170, RN99980160, RN99980150, RN99980140
  Passed Un_parametro_fuera_de_su_lista_400("/api/tramos/pagina?page=abc") [472 ms]
  Standard Output Messages:
 > GET /api/tramos/pagina?page=abc
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"page":["The value 'abc' is not valid."]},"traceId":"00-bc2373ec3e49f9139dad6dbf765e08c8-9ee1322efd16437c-00"}
  Passed La_pagina_3_de_10_trae_3_y_el_total_23_cortada_en_la_base [395 ms]
  Standard Output Messages:
 SQL> SELECT count(*)::int
      FROM "Tramos" AS t
 SQL> SELECT t."Id", t."Codigo", t."Superficie", t."ProgresivaOrigenKm", t."ProgresivaDestinoKm"
      FROM "Tramos" AS t
      ORDER BY t."Codigo", t."Id"
      LIMIT @p1 OFFSET @p
      @p1 = 10
      @p = 20
 Total 23; en la página: RN99980210, RN99990020, RN99990030
  Passed Un_comodin_de_LIKE_se_busca_como_texto("%") [317 ms]
  Standard Output Messages:
 SQL> SELECT count(*)::int
      FROM (
          SELECT * FROM "Tramos" WHERE "Codigo" LIKE @p0
      ) AS t
      p0 = '%\%%'
 SQL> SELECT t."Id", t."Codigo", t."Superficie", t."ProgresivaOrigenKm", t."ProgresivaDestinoKm"
      FROM (
          SELECT * FROM "Tramos" WHERE "Codigo" LIKE @p0
      ) AS t
      ORDER BY t."Codigo", t."Id"
      LIMIT @p2 OFFSET @p1
      p0 = '%\%%'
      @p2 = 10
      @p1 = 0
 Total 0; en la página:
  Passed Un_comodin_de_LIKE_se_busca_como_texto("_") [734 ms]
  Standard Output Messages:
 SQL> SELECT count(*)::int
      FROM (
          SELECT * FROM "Tramos" WHERE "Codigo" LIKE @p0
      ) AS t
      p0 = '%\_%'
 SQL> SELECT t."Id", t."Codigo", t."Superficie", t."ProgresivaOrigenKm", t."ProgresivaDestinoKm"
      FROM (
          SELECT * FROM "Tramos" WHERE "Codigo" LIKE @p0
      ) AS t
      ORDER BY t."Codigo", t."Id"
      LIMIT @p2 OFFSET @p1
      p0 = '%\_%'
      @p2 = 10
      @p1 = 0
 Total 0; en la página:

Total tests: 22
Passed: 22
Total tests: 31
Passed: 31
[rc=0]
```

### 6. La base de la aplicación: dotnet ef database update

```text
$ dotnet ef database update --project src/EJ-N4.20.Tramos.Infrastructure --startup-project src/EJ-N4.20.Tramos.WebAPI --no-build
fail: Microsoft.EntityFrameworkCore.Database.Connection[20004]
      An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (98ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE DATABASE tramos;
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (2ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT 1
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (2ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
          "MigrationId" character varying(150) NOT NULL,
          "ProductVersion" character varying(32) NOT NULL,
          CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
      );
info: Microsoft.EntityFrameworkCore.Migrations[20411]
      Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      LOCK TABLE "__EFMigrationsHistory" IN ACCESS EXCLUSIVE MODE
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
info: Microsoft.EntityFrameworkCore.Migrations[20402]
      Applying migration '20261209052518_Inicial'.
Applying migration '20261209052518_Inicial'.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "Zonas" (
          "Id" integer NOT NULL,
          "Nombre" character varying(60) NOT NULL,
          CONSTRAINT "PK_Zonas" PRIMARY KEY ("Id")
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "Rutas" (
          "Codigo" character varying(6) NOT NULL,
          "Nombre" character varying(100) NOT NULL,
          "ZonaId" integer NOT NULL,
          CONSTRAINT "PK_Rutas" PRIMARY KEY ("Codigo"),
          CONSTRAINT "FK_Rutas_Zonas_ZonaId" FOREIGN KEY ("ZonaId") REFERENCES "Zonas" ("Id") ON DELETE RESTRICT
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "Tramos" (
          "Id" uuid NOT NULL,
          "Codigo" character varying(10),
          "Superficie" integer NOT NULL,
          "ProgresivaOrigenKm" numeric(9,3) NOT NULL,
          "ProgresivaDestinoKm" numeric(9,3) NOT NULL,
          "RutaCodigo" character varying(6),
          CONSTRAINT "PK_Tramos" PRIMARY KEY ("Id"),
          CONSTRAINT "CK_Tramos_Superficie" CHECK ("Superficie" IN (1, 2)),
          CONSTRAINT "FK_Tramos_Rutas_RutaCodigo" FOREIGN KEY ("RutaCodigo") REFERENCES "Rutas" ("Codigo") ON DELETE RESTRICT
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE INDEX "IX_Rutas_ZonaId" ON "Rutas" ("ZonaId");
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE UNIQUE INDEX "IX_Tramos_Codigo" ON "Tramos" ("Codigo");
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE INDEX "IX_Tramos_RutaCodigo" ON "Tramos" ("RutaCodigo");
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE UNIQUE INDEX "IX_Zonas_Nombre" ON "Zonas" ("Nombre");
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
      VALUES ('20261209052518_Inicial', '10.0.12');
info: Microsoft.EntityFrameworkCore.Migrations[20402]
      Applying migration '20261209054648_Bacheos'.
Applying migration '20261209054648_Bacheos'.
info: Microsoft.EntityFrameworkCore.Migrations[20411]
      Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      LOCK TABLE "__EFMigrationsHistory" IN ACCESS EXCLUSIVE MODE
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "Bacheos" (
          "Id" uuid NOT NULL,
          "TramoId" uuid NOT NULL,
          "ProgresivaKm" numeric(9,3) NOT NULL,
          "AreaM2" numeric(7,2) NOT NULL,
          "Estado" integer NOT NULL,
          CONSTRAINT "PK_Bacheos" PRIMARY KEY ("Id"),
          CONSTRAINT "FK_Bacheos_Tramos_TramoId" FOREIGN KEY ("TramoId") REFERENCES "Tramos" ("Id") ON DELETE RESTRICT
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE INDEX "IX_Bacheos_TramoId" ON "Bacheos" ("TramoId");
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
      VALUES ('20261209054648_Bacheos', '10.0.12');
Done.
[rc=0]
```

### 7. El conjunto de ejemplo y los 21 tramos de RN9998: sembrar.sql

```text
$ psql -U postgres -d tramos -f sembrar.sql
BEGIN
INSERT 0 2
INSERT 0 3
INSERT 0 2
INSERT 0 1
INSERT 0 21
COMMIT
[rc=0]
```

### 8. El ABM contra la API de verdad, por loopback (Api__BaseUrl=http://127.0.0.1:5080/)

```text
$ dotnet test tests/EJ-N4.20.Tramos.Panel.Tests/EJ-N4.20.Tramos.Panel.Tests.csproj --no-build --filter Category=Api --logger console\;verbosity=detailed
  Passed El_alta_con_una_ruta_que_no_existe_deja_el_mensaje_de_la_API_en_el_codigo [1 s]
  Standard Output Messages:
   23 tramos · página 1 de 3: RN99980010, RN99980020, RN99980030, RN99980040, RN99980050, RN99980060, RN99980070, RN99980080, RN99980090, RN99980100
   Mensaje al lado del código: La ruta RN1234 no existe.
  Passed El_alta_valida_da_acuse_con_el_codigo_guardado_y_el_total_sube [1 s]
  Standard Output Messages:
   23 tramos · página 1 de 3: RN99980010, RN99980020, RN99980030, RN99980040, RN99980050, RN99980060, RN99980070, RN99980080, RN99980090, RN99980100
   Acuse: Tramo RN99990040 guardado.; 24 tramos · página 1 de 3
  Passed La_baja_de_un_tramo_con_bacheos_la_rechaza_la_API_y_la_de_uno_sin_bacheos_da_acuse [1 s]
  Standard Output Messages:
   1 tramo · página 1 de 1: RN99990020
   No se dio de baja: El tramo RN99990020 tiene bacheos: no se puede dar de baja.
   1 tramo · página 1 de 1: RN99980210
   Tramo RN99980210 dado de baja.
  Passed La_modificacion_que_rompe_una_regla_queda_en_su_campo_y_la_buena_da_acuse [217 ms]
  Standard Output Messages:
   1 tramo · página 1 de 1: RN99990030
   Mensaje al lado del destino: La progresiva de destino tiene que ser mayor que la de origen.
   Acuse: Tramo RN99990030 actualizado.
  Passed La_pagina_3_la_corta_la_API_y_el_filtro_lo_aplica_la_API [17 ms]
  Standard Output Messages:
   23 tramos · página 3 de 3: RN99990020, RN99990030, RN99990040
   1 tramo · página 1 de 1: RN99980010

Total tests: 5
Passed: 5
[rc=0]
```

### 9. La página de la API

```text
$ curl -s http://127.0.0.1:5080/api/tramos/pagina\?page=3\&size=10\&orden=codigo
{"tramos":[{"id":"8f1c2a3e-0000-4000-8000-000000000020","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"8f1c2a3e-0000-4000-8000-000000000030","codigo":"RN99990030","superficie":"Pavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000},{"id":"9c712d24-93e3-414e-9e5e-76ace3a412cb","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}],"total":23,"pagina":3,"tamano":10}[rc=0]
400 /api/tramos/pagina?size=7
```

### 10. Lo que manda el panel (el HTML de cada página, resumido: cuenta, mensajes, filas, orden, paginador y datos)

```text
200 /tramos?page=3&size=10&orden=codigo
200 /tramos?page=1&size=10&orden=-codigo&q=rn9999
200 /tramos?q=zz
200 /tramos?page=abc&size=7&orden=nombre
200 /tramos/8f1c2a3e-0000-4000-8000-000000000020

pagina_tramos_8f1c2a3e-0000-4000-8000-000000000020.html
  título: Tramo RN99990020
  dato Código: RN99990020
  dato Superficie: Pavimentada
  dato Desde: 0 km
  dato Hasta: 12,5 km

pagina_tramos_page_1_size_10_orden_-codigo_q_rn9999.html
  cuenta: 3 tramos · página 1 de 1
  título: Tramos de la red
  fila: Código | Superficie | Desde | Hasta | Acciones
  fila: RN99990040 | Pavimentada | 20 km | 31,5 km | (menú «⋮»: Dar de baja, oculto)
  fila: RN99990030 | Pavimentada | 12,5 km | 20 km | (menú «⋮»: Dar de baja, oculto)
  fila: RN99990020 | Pavimentada | 0 km | 12,5 km | (menú «⋮»: Dar de baja, oculto)
  encabezado Código: aria-sort="descending", enlace tramos?page=1&size=10&orden=codigo&q=rn9999
  paginador: Anterior (inactivo) · 1 (actual) · Siguiente (inactivo)
  botón de envío: «Buscar»

pagina_tramos_page_3_size_10_orden_codigo.html
  cuenta: 23 tramos · página 3 de 3
  título: Tramos de la red
  fila: Código | Superficie | Desde | Hasta | Acciones
  fila: RN99990020 | Pavimentada | 0 km | 12,5 km | (menú «⋮»: Dar de baja, oculto)
  fila: RN99990030 | Pavimentada | 12,5 km | 20 km | (menú «⋮»: Dar de baja, oculto)
  fila: RN99990040 | Pavimentada | 20 km | 31,5 km | (menú «⋮»: Dar de baja, oculto)
  encabezado Código: aria-sort="ascending", enlace tramos?page=1&size=10&orden=-codigo
  paginador: Anterior → tramos?page=2&size=10&orden=codigo · 1 → tramos?page=1&size=10&orden=codigo · 2 → tramos?page=2&size=10&orden=codigo · 3 (actual) · Siguiente (inactivo)
  botón de envío: «Buscar»

pagina_tramos_page_abc_size_7_orden_nombre.html
  cuenta: 23 tramos · página 1 de 3
  título: Tramos de la red
  fila: Código | Superficie | Desde | Hasta | Acciones
  fila: RN99980010 | No pavimentada | 0 km | 5 km | (menú «⋮»: Dar de baja, oculto)
  fila: RN99980020 | Pavimentada | 5 km | 10 km | (menú «⋮»: Dar de baja, oculto)
  fila: RN99980030 | No pavimentada | 10 km | 15 km | (menú «⋮»: Dar de baja, oculto)
  fila: RN99980040 | Pavimentada | 15 km | 20 km | (menú «⋮»: Dar de baja, oculto)
  fila: RN99980050 | No pavimentada | 20 km | 25 km | (menú «⋮»: Dar de baja, oculto)
  fila: RN99980060 | Pavimentada | 25 km | 30 km | (menú «⋮»: Dar de baja, oculto)
  fila: RN99980070 | No pavimentada | 30 km | 35 km | (menú «⋮»: Dar de baja, oculto)
  fila: RN99980080 | Pavimentada | 35 km | 40 km | (menú «⋮»: Dar de baja, oculto)
  fila: RN99980090 | No pavimentada | 40 km | 45 km | (menú «⋮»: Dar de baja, oculto)
  fila: RN99980100 | Pavimentada | 45 km | 50 km | (menú «⋮»: Dar de baja, oculto)
  encabezado Código: aria-sort="ascending", enlace tramos?page=1&size=10&orden=-codigo
  paginador: Anterior (inactivo) · 1 (actual) · 2 → tramos?page=2&size=10&orden=codigo · 3 → tramos?page=3&size=10&orden=codigo · Siguiente → tramos?page=2&size=10&orden=codigo
  botón de envío: «Buscar»

pagina_tramos_q_zz.html
  cuenta: 0 tramos · página 1 de 1
  mensaje: Ningún tramo tiene «zz» en el código. Quitar el filtro
  título: Tramos de la red
  botón de envío: «Buscar»
```

### 11. Falla provocada 1: el acuse por la intención

```text
$ diff -u src/EJ-N4.20.Tramos.Panel/Components/Abm/AbmDeTramos.razor src/EJ-N4.20.Tramos.Panel/Components/Abm/AbmDeTramos.razor
--- original
+++ src/EJ-N4.20.Tramos.Panel/Components/Abm/AbmDeTramos.razor
@@ -372,6 +372,7 @@
         enCurso = true;
 
         var pedido = new AltaDeTramoRequest(alta.Codigo, Vacio(alta.Superficie), alta.Origen, alta.Destino);
+        acuse = "Tramo guardado.";
         var resultado = await Api.AltaAsync(pedido);
         enCurso = false;
```

### 11. (sigue) Las pruebas del ABM, con la falla

```text
$ dotnet test tests/EJ-N4.20.Tramos.Panel.Tests/EJ-N4.20.Tramos.Panel.Tests.csproj --no-build --filter FullyQualifiedName~AbmDeTramosTests --logger console\;verbosity=detailed
… (la salida de las otras 12, en verde, omitida)
  Failed Un_422_del_alta_queda_en_el_modal_al_lado_de_su_campo_y_sin_acuse [46 ms]
  Error Message:
     sin acuse
  Expected: <empty>
  But was:  < <AngleSharp.Html.Dom.HtmlParagraphElement> >

Total tests: 13
Passed: 12
Failed: 1
[rc=1]
```

Se deshace con `cp` del original.

### 12. Falla provocada 2: cambiar el orden sin volver a la página 1

```text
$ diff -u src/EJ-N4.20.Tramos.Panel/Datos/EstadoDeLaLista.cs src/EJ-N4.20.Tramos.Panel/Datos/EstadoDeLaLista.cs
--- original
+++ src/EJ-N4.20.Tramos.Panel/Datos/EstadoDeLaLista.cs
@@ -29,7 +29,7 @@
 
     public EstadoDeLaLista ConTamano(int tamano) => this with { Size = tamano, Page = 1 };
 
-    public EstadoDeLaLista ConOrden(string orden) => this with { Orden = orden, Page = 1 };
+    public EstadoDeLaLista ConOrden(string orden) => this with { Orden = orden };
 
     public EstadoDeLaLista SinFiltro() => this with { Q = null, Page = 1 };
```

### 12. (sigue) Las pruebas del estado de la lista, con la falla

```text
$ dotnet test tests/EJ-N4.20.Tramos.Panel.Tests/EJ-N4.20.Tramos.Panel.Tests.csproj --no-build --filter FullyQualifiedName~EstadoDeLaListaTests\|FullyQualifiedName~La_pagina_3 --logger console\;verbosity=detailed
… (la salida de las otras 7, en verde, omitida) (la de la categoría Api, ignorada: no había API)
  Failed La_pagina_3_ordenada_es_la_que_pide_la_direccion_y_el_paginador_son_enlaces [546 ms]
  Error Message:
     cambiar el orden vuelve a la página 1
  String lengths are both 34. Strings differ at index 12.
  Expected: "tramos?page=1&size=10&orden=codigo"
  But was:  "tramos?page=3&size=10&orden=codigo"
  -----------------------^
  Failed Cambiar_orden_tamano_o_filtro_vuelve_a_la_pagina_1_y_cambiar_de_pagina_no_toca_lo_demas [1 ms]
  Error Message:
     Assert.That(estado.ConOrden("-codigo").Href, Is.EqualTo("tramos?page=1&size=10&orden=-codigo&q=RN9998"))
  String lengths are both 44. Strings differ at index 12.
  Expected: "tramos?page=1&size=10&orden=-codigo&q=RN9998"
  But was:  "tramos?page=3&size=10&orden=-codigo&q=RN9998"
  -----------------------^

Total tests: 10
Passed: 7
Failed: 2
[rc=1]
```

Se deshace con `cp` del original.

### 13. Falla provocada 3: el filtro escrito en LINQ sobre el objeto de valor

```text
$ diff -u src/EJ-N4.20.Tramos.Infrastructure/Persistence/Consultas/ConsultaDeTramos.cs src/EJ-N4.20.Tramos.Infrastructure/Persistence/Consultas/ConsultaDeTramos.cs
--- original
+++ src/EJ-N4.20.Tramos.Infrastructure/Persistence/Consultas/ConsultaDeTramos.cs
@@ -43,7 +43,7 @@
         if (!string.IsNullOrWhiteSpace(consulta.Texto))
         {
             var patron = "%" + Escapar(consulta.Texto.Trim().ToUpperInvariant()) + "%";
-            tramos = _context.Tramos.FromSql($"""SELECT * FROM "Tramos" WHERE "Codigo" LIKE {patron}""");
+            tramos = _context.Tramos.Where(t => t.Codigo!.Valor.Contains(consulta.Texto.Trim().ToUpperInvariant()));
         }
 
         var total = await tramos.CountAsync(ct);
```

### 13. (sigue) Las pruebas de la página con base, con la falla

```text
$ dotnet test tests/EJ-N4.20.Tramos.Infrastructure.Tests/EJ-N4.20.Tramos.Infrastructure.Tests.csproj --no-build --filter FullyQualifiedName~PaginaDeTramosTests --logger console\;verbosity=detailed
… (la salida de las otras 2, en verde, omitida)
  Failed El_filtro_busca_dentro_del_codigo_en_la_base_y_sin_importar_mayusculas [2 s]
  Error Message:
   System.InvalidOperationException : The LINQ expression 'DbSet<Tramo>()
    .Where(t => t.Codigo.Valor.Contains(@ToUpperInvariant))' could not be translated. Either rewrite the query in a form that can be translated, or switch to client evaluation explicitly by inserting a call to 'AsEnumerable', 'AsAsyncEnumerable', 'ToList', or 'ToListAsync'. See https://go.microsoft.com/fwlink/?linkid=2101038 for more information.
  Failed Un_comodin_de_LIKE_se_busca_como_texto("%") [397 ms]
  Error Message:
   System.InvalidOperationException : The LINQ expression 'DbSet<Tramo>()
    .Where(t => t.Codigo.Valor.Contains(@ToUpperInvariant))' could not be translated. Either rewrite the query in a form that can be translated, or switch to client evaluation explicitly by inserting a call to 'AsEnumerable', 'AsAsyncEnumerable', 'ToList', or 'ToListAsync'. See https://go.microsoft.com/fwlink/?linkid=2101038 for more information.
  Failed Un_comodin_de_LIKE_se_busca_como_texto("_") [137 ms]
  Error Message:
   System.InvalidOperationException : The LINQ expression 'DbSet<Tramo>()
    .Where(t => t.Codigo.Valor.Contains(@ToUpperInvariant))' could not be translated. Either rewrite the query in a form that can be translated, or switch to client evaluation explicitly by inserting a call to 'AsEnumerable', 'AsAsyncEnumerable', 'ToList', or 'ToListAsync'. See https://go.microsoft.com/fwlink/?linkid=2101038 for more information.

Total tests: 5
Passed: 2
Failed: 3
[rc=1]
```

Se deshace con `cp` del original.

### 14. Estado final: todas las pruebas salvo las de la API en marcha

```text
$ dotnet test EJ-N4.20-ABM-Tramos.slnx --filter Category\!=Api
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N4.20.Tramos.Domain -> EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N4.20.Tramos.Application -> EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N4.20.Tramos.Application.Tests -> EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
Test run for EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
  EJ-N4.20.Tramos.Domain.Tests -> EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
A total of 1 test files matched the specified pattern.
  EJ-N4.20.Tramos.Infrastructure -> EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
Test run for EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    15, Skipped:     0, Total:    15, Duration: 35 ms - Tramos.Application.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    50, Skipped:     0, Total:    50, Duration: 93 ms - Tramos.Domain.Tests.dll (net10.0)
  EJ-N4.20.Tramos.Contracts -> EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N4.20.Tramos.Infrastructure.Tests -> EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
Test run for EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    39, Skipped:     0, Total:    39, Duration: 7 s - Tramos.Infrastructure.Tests.dll (net10.0)
  EJ-N4.20.Tramos.WebAPI -> EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N4.20.Componentes -> EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/bin/Debug/net10.0/Componentes.dll
  EJ-N4.20.Tramos.WebAPI.Tests -> EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    33, Skipped:     0, Total:    33, Duration: 9 s - Tramos.WebAPI.Tests.dll (net10.0)
  EJ-N4.20.Tramos.Panel -> EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N4.20.Tramos.Panel.Tests -> EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
Test run for EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    54, Skipped:     0, Total:    54, Duration: 1 s - Tramos.Panel.Tests.dll (net10.0)
[rc=0]
```

### 14. (sigue) La copia, igual al original

```text
$ diff -r -q --exclude=bin --exclude=obj /rg/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos .
[rc=0]
```

### 15. Segunda corrida: la región viva del acuse

Sobre una copia de la carpeta (el repo montado en sólo lectura), con el registro del anfitrión de pruebas sin las líneas repetidas. En la falla provocada, el `diff` compara la copia (con el archivo de antes) contra el actual.

````text
2026-12-09T13:21:33+00:00
### EJ-N4.20. La región viva del acuse
$ dotnet build EJ-N4.20-ABM-Tramos.slnx 2>&1 | tail -n 4
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:07.21
[rc=0]

$ dotnet test tests/EJ-N4.20.Tramos.Panel.Tests/EJ-N4.20.Tramos.Panel.Tests.csproj --no-build --filter 'FullyQualifiedName~Un_422_del_alta_queda_en_el_modal' --logger "console;verbosity=detailed" 2>&1 | grep -vE '^\s*$|Microsoft.Hosting|Content root|Hosting environment|info: |warn: ' | tail -n 60
  el panel pidió: GET /api/tramos/pagina?page=1&size=10&orden=codigo
  el panel pidió: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":31.5,"progresivaDestinoKm":20}
  <div class="form__row"><label class="form__label" for="alta-destino">Progresiva de destino (km)</label>
                        <input class="form__input" id="alta-destino" type="number" step="0.001" aria-invalid="true" aria-describedby="alta-destino-error" value="20" blazor:onchange="67">
                        <p class="form__error" id="alta-destino-error">La progresiva de destino tiene que ser mayor que la de origen.</p></div>
  Passed Un_422_del_alta_queda_en_el_modal_al_lado_de_su_campo_y_sin_acuse [392 ms]
   el panel pidió: GET /api/tramos/pagina?page=1&size=10&orden=codigo
   el panel pidió: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":31.5,"progresivaDestinoKm":20}
   <div class="form__row"><label class="form__label" for="alta-destino">Progresiva de destino (km)</label>
                         <input class="form__input" id="alta-destino" type="number" step="0.001" aria-invalid="true" aria-describedby="alta-destino-error" value="20" blazor:onchange="67">
                         <p class="form__error" id="alta-destino-error">La progresiva de destino tiene que ser mayor que la de origen.</p></div>
Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 0.9645 Seconds
[rc=0]

#### Falla provocada: el ABM como estaba antes (HEAD)
$ diff -u src/EJ-N4.20.Tramos.Panel/Components/Abm/AbmDeTramos.razor /rg/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/Components/Abm/AbmDeTramos.razor
--- src/EJ-N4.20.Tramos.Panel/Components/Abm/AbmDeTramos.razor	2026-12-09 13:21:43.088081656 +0000
+++ /rg/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/Components/Abm/AbmDeTramos.razor	2026-12-09 13:02:16.066356049 +0000
@@ -26,10 +26,10 @@
 </div>
 
 <div class="contenido">
-    @if (acuse is not null)
-    {
-        <p class="msg-state msg-state--ok" role="status" data-acuse>@acuse</p>
-    }
+    @* La región viva del acuse está siempre, vacía hasta el sí: así el lector de pantalla ya la conoce cuando cambia. *@
+    <div role="status">
+        @if (acuse is not null) { <p class="msg-state msg-state--ok" data-acuse>@acuse</p> }
+    </div>
     @if (errorDeBaja is not null)
     {
         <p class="msg-state msg-state--error" role="alert">@errorDeBaja</p>
[rc=1]

$ dotnet test tests/EJ-N4.20.Tramos.Panel.Tests/EJ-N4.20.Tramos.Panel.Tests.csproj --filter 'Category!=Api' 2>&1 | grep -E '^\s+(Failed|Passed) |región viva|Expected|But was|Total|Failed!|Passed!' | tail -n 30
  Failed Un_422_del_alta_queda_en_el_modal_al_lado_de_su_campo_y_sin_acuse [19 ms]
Failed!  - Failed:     1, Passed:    53, Skipped:     0, Total:    54, Duration: 1 s - Tramos.Panel.Tests.dll (net10.0)
[rc=0]

#### Estado final, sin la categoría Api
$ dotnet test EJ-N4.20-ABM-Tramos.slnx --filter 'Category!=Api' 2>&1 | grep -E 'Passed!|Failed!|error' | tail -n 10
Passed!  - Failed:     0, Passed:    50, Skipped:     0, Total:    50, Duration: 22 ms - Tramos.Domain.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    15, Skipped:     0, Total:    15, Duration: 113 ms - Tramos.Application.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    39, Skipped:     0, Total:    39, Duration: 10 s - Tramos.Infrastructure.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    54, Skipped:     0, Total:    54, Duration: 1 s - Tramos.Panel.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    33, Skipped:     0, Total:    33, Duration: 14 s - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

$ diff -r -q --exclude=bin --exclude=obj /rg/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos . && echo iguales
iguales
[rc=0]

2026-12-09T13:22:23+00:00
````

## Tercera corrida: las órdenes de los pasos 8 y 10, cómo se deshace cada falla y el menú «⋮» con el teclado (2026-12-10)

Sin cambios en el código. Lo que suma: las órdenes completas de los pasos 8 y 10, que la primera corrida no mostraba; las tres fallas provocadas y la del paso 15, cada una con la orden que la provoca y la que la deshace (`cp` de la copia guardada antes), y el menú «⋮» de la fila, recorrido con el teclado en un navegador.

- **Fecha:** 2026-12-10, de 06:06:15 a 06:15:08 (hora de Argentina; 09:06:15 a 09:15:08 UTC, como la muestra el contenedor).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`dotnet --version`: 10.0.403), `postgis/postgis:18-3.7` y, para el navegador, `mcr.microsoft.com/playwright:v1.62.1-noble` (Chromium 151.0.7922.34), manejado con `playwright-core` 1.62.1 instalado con `npm` fuera del repositorio.
- **Dónde:** la base en su contenedor; el SDK y el navegador, en la red de ese contenedor (`--network container:…`), así que la API (5080) y el panel (5081) se ven en `127.0.0.1` desde los dos. El SDK trabaja sobre una copia de la carpeta (con `global.json`, `Directory.Packages.props` y `.config` de la raíz), con el repositorio montado en sólo lectura; el último paso compara la copia con el original. La base se creó vacía en esta corrida: `dotnet ef database update` y después `sembrar.sql`, desde el contenedor de la base.
- **Ruido que no es del ejemplo:** la compilación da 2 avisos: son `NU1903`, de la restauración, por una vulnerabilidad conocida de `Microsoft.Extensions.Validation` 10.0.13, que llega a los proyectos de pruebas por bUnit (leído en `obj/project.assets.json`). En la primera corrida, 0 avisos.

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 16 | las 5 pruebas de la categoría `Api`, con la API en marcha | **1** | **3 de 5.** `El_alta_valida_da_acuse_con_el_codigo_guardado_y_el_total_sube` no encuentra `#alta-codigo` (27 ms), y `La_pagina_3_la_corta_la_API…` cuenta 22 tramos porque el alta no se hizo. Con la base vacía y sembrada otra vez, lo mismo. **Sola, el alta pasa** («Tramo RN99990040 guardado.»); lo que falla es su orden en la tanda. La causa no se investigó |
| 17 | el panel: las cinco direcciones del paso 10 | 0 | 200 en las cinco; cuentas de 22, 2, 0 y 22 tramos (el alta del paso 16 no se hizo) |
| 18 | las cuatro fallas, provocadas y deshechas | 1 y 0 | cada una da rojo con el cambio y verde después del `cp`; el `diff` contra la copia guardada da 0 |
| 19 | estado final, sin la categoría `Api` | 0 | 191 en verde (50, 15, 39, 33 y 54); la copia, igual al original |
| 20 | el menú «⋮» con el teclado | 0 | **Enter lo abre** (`aria-expanded="true"`), pero **el foco se queda en «⋮»**; **Escape no lo cierra**; otro Enter lo cierra |

### 16. Compilación, base y semilla; el paso 8, con sus órdenes

```text
$ dotnet build EJ-N4.20-ABM-Tramos.slnx 2>&1 | tail -n 4
    2 Warning(s)
    0 Error(s)

Time Elapsed 00:00:16.81
[rc=0]

$ dotnet ef database update --project src/EJ-N4.20.Tramos.Infrastructure --startup-project src/EJ-N4.20.Tramos.WebAPI 2>&1 | tail -n 3
      INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
      VALUES ('20261209054648_Bacheos', '10.0.12');
Done.
[rc=0]

$ psql -U postgres -d tramos -f sembrar.sql
BEGIN
INSERT 0 2
INSERT 0 3
INSERT 0 2
INSERT 0 1
INSERT 0 21
COMMIT
[rc=0]

### 8. El ABM contra la API de verdad, por loopback
$ dotnet run --project src/EJ-N4.20.Tramos.WebAPI --urls http://127.0.0.1:5080 &
(responde a los 4 s)
$ Api__BaseUrl=http://127.0.0.1:5080/ dotnet test tests/EJ-N4.20.Tramos.Panel.Tests/EJ-N4.20.Tramos.Panel.Tests.csproj --no-build --filter Category=Api --logger "console;verbosity=detailed" | grep -E "^\s+(Passed|Failed) |^\s{3}\S|^Total|^\s+(Passed|Failed):"
Test Run Failed.
   NUnit3TestExecutor discovered 5 of 5 NUnit test cases using Current Discovery mode, Non-Explicit run
  Passed El_alta_con_una_ruta_que_no_existe_deja_el_mensaje_de_la_API_en_el_codigo [597 ms]
   23 tramos · página 1 de 3: RN99980010, RN99980020, RN99980030, RN99980040, RN99980050, RN99980060, RN99980070, RN99980080, RN99980090, RN99980100
   Mensaje al lado del código: La ruta RN1234 no existe.
  Failed El_alta_valida_da_acuse_con_el_codigo_guardado_y_el_total_sube [27 ms]
   Bunit.ElementNotFoundException : No elements were found that matches the selector '#alta-codigo'
   at Bunit.RenderedComponentExtensions.Find[TComponent](IRenderedComponent`1 renderedComponent, String cssSelector) in /_/src/bunit/Extensions/RenderedComponentExtensions.cs:line 21
   at Tramos.Panel.Tests.PanelConApiTests.El_alta_valida_da_acuse_con_el_codigo_guardado_y_el_total_sube() in /w/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Panel.Tests/PanelConApiTests.cs:line 81
   at System.Reflection.MethodBaseInvoker.InterpretedInvoke_Method(Object obj, IntPtr* args)
   at System.Reflection.MethodBaseInvoker.InvokeWithNoArgs(Object obj, BindingFlags invokeAttr)
   23 tramos · página 1 de 3: RN99980010, RN99980020, RN99980030, RN99980040, RN99980050, RN99980060, RN99980070, RN99980080, RN99980090, RN99980100
  Passed La_baja_de_un_tramo_con_bacheos_la_rechaza_la_API_y_la_de_uno_sin_bacheos_da_acuse [197 ms]
   1 tramo · página 1 de 1: RN99990020
   No se dio de baja: El tramo RN99990020 tiene bacheos: no se puede dar de baja.
   1 tramo · página 1 de 1: RN99980210
   Tramo RN99980210 dado de baja.
  Passed La_modificacion_que_rompe_una_regla_queda_en_su_campo_y_la_buena_da_acuse [59 ms]
   1 tramo · página 1 de 1: RN99990030
   Mensaje al lado del destino: La progresiva de destino tiene que ser mayor que la de origen.
   Acuse: Tramo RN99990030 actualizado.
  Failed La_pagina_3_la_corta_la_API_y_el_filtro_lo_aplica_la_API [15 ms]
   22 tramos · página 3 de 3: RN99990020, RN99990030
Total tests: 5
     Passed: 3
     Failed: 2
[rc=1]

$ dotnet run --project src/EJ-N4.20.Tramos.Panel --urls http://127.0.0.1:5081 &
(responde a los 4 s)
```

Repetida una vez, con la base vacía y sembrada de nuevo, y después la prueba del alta sola (la base ya tenía la baja y la modificación de la tanda, por eso cuenta 22 antes y 23 después):

```text
$ psql -U postgres -d tramos -c 'TRUNCATE "Bacheos", "Tramos", "Rutas", "Zonas"' && psql -U postgres -d tramos -f sembrar.sql
TRUNCATE TABLE
BEGIN
INSERT 0 2
INSERT 0 3
INSERT 0 2
INSERT 0 1
INSERT 0 21
COMMIT
[rc=0]
$ Api__BaseUrl=http://127.0.0.1:5080/ dotnet test tests/EJ-N4.20.Tramos.Panel.Tests/EJ-N4.20.Tramos.Panel.Tests.csproj --no-build --filter Category=Api --logger "console;verbosity=detailed"
   NUnit3TestExecutor discovered 5 of 5 NUnit test cases using Current Discovery mode, Non-Explicit run
  Passed El_alta_con_una_ruta_que_no_existe_deja_el_mensaje_de_la_API_en_el_codigo [350 ms]
   23 tramos · página 1 de 3: RN99980010, RN99980020, RN99980030, RN99980040, RN99980050, RN99980060, RN99980070, RN99980080, RN99980090, RN99980100
   Mensaje al lado del código: La ruta RN1234 no existe.
  Failed El_alta_valida_da_acuse_con_el_codigo_guardado_y_el_total_sube [27 ms]
   Bunit.ElementNotFoundException : No elements were found that matches the selector '#alta-codigo'
   at Bunit.RenderedComponentExtensions.Find[TComponent](IRenderedComponent`1 renderedComponent, String cssSelector) in /_/src/bunit/Extensions/RenderedComponentExtensions.cs:line 21
   at Tramos.Panel.Tests.PanelConApiTests.El_alta_valida_da_acuse_con_el_codigo_guardado_y_el_total_sube() in /w/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Panel.Tests/PanelConApiTests.cs:line 81
   at System.Reflection.MethodBaseInvoker.InterpretedInvoke_Method(Object obj, IntPtr* args)
   at System.Reflection.MethodBaseInvoker.InvokeWithNoArgs(Object obj, BindingFlags invokeAttr)
   23 tramos · página 1 de 3: RN99980010, RN99980020, RN99980030, RN99980040, RN99980050, RN99980060, RN99980070, RN99980080, RN99980090, RN99980100
  Passed La_baja_de_un_tramo_con_bacheos_la_rechaza_la_API_y_la_de_uno_sin_bacheos_da_acuse [33 ms]
   1 tramo · página 1 de 1: RN99990020
   No se dio de baja: El tramo RN99990020 tiene bacheos: no se puede dar de baja.
   1 tramo · página 1 de 1: RN99980210
   Tramo RN99980210 dado de baja.
  Passed La_modificacion_que_rompe_una_regla_queda_en_su_campo_y_la_buena_da_acuse [26 ms]
   1 tramo · página 1 de 1: RN99990030
   Mensaje al lado del destino: La progresiva de destino tiene que ser mayor que la de origen.
   Acuse: Tramo RN99990030 actualizado.
  Failed La_pagina_3_la_corta_la_API_y_el_filtro_lo_aplica_la_API [15 ms]
   22 tramos · página 3 de 3: RN99990020, RN99990030
Total tests: 5
     Passed: 3
     Failed: 2
[rc=1]

$ Api__BaseUrl=http://127.0.0.1:5080/ dotnet test tests/EJ-N4.20.Tramos.Panel.Tests/EJ-N4.20.Tramos.Panel.Tests.csproj --no-build --filter "FullyQualifiedName~El_alta_valida" --logger "console;verbosity=detailed"
NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
  Failed El_alta_valida_da_acuse_con_el_codigo_guardado_y_el_total_sube [396 ms]
  Expected: String starting with "24 tramos"
  But was:  "23 tramos · página 1 de 3"
   22 tramos · página 1 de 3: RN99980010, RN99980020, RN99980030, RN99980040, RN99980050, RN99980060, RN99980070, RN99980080, RN99980090, RN99980100
   Acuse: Tramo RN99990040 guardado.; 23 tramos · página 1 de 3
Total tests: 1
```

### 17. El paso 10, con sus órdenes

El panel se levanta con `dotnet run` y cada página se pide con `curl`; de cada una se muestra el código, el título y la cuenta.

```text
$ dotnet run --project src/EJ-N4.20.Tramos.Panel --urls http://127.0.0.1:5081 &
(responde a los 4 s)
### 10. Lo que manda el panel
$ curl -s -o /tmp/p.html -w '%{http_code} /tramos?page=3&size=10&orden=codigo\n' 'http://127.0.0.1:5081/tramos?page=3&size=10&orden=codigo' && grep -oE 'class="section-label__count"[^>]*>[^<]*|<h1[^>]*>[^<]*' /tmp/p.html | sed -E 's/.*>//'
200 /tramos?page=3&size=10&orden=codigo
Tramos
22 tramos · página 3 de 3
[rc=0]

$ curl -s -o /tmp/p.html -w '%{http_code} /tramos?page=1&size=10&orden=-codigo&q=rn9999\n' 'http://127.0.0.1:5081/tramos?page=1&size=10&orden=-codigo&q=rn9999' && grep -oE 'class="section-label__count"[^>]*>[^<]*|<h1[^>]*>[^<]*' /tmp/p.html | sed -E 's/.*>//'
200 /tramos?page=1&size=10&orden=-codigo&q=rn9999
Tramos
2 tramos · página 1 de 1
[rc=0]

$ curl -s -o /tmp/p.html -w '%{http_code} /tramos?q=zz\n' 'http://127.0.0.1:5081/tramos?q=zz' && grep -oE 'class="section-label__count"[^>]*>[^<]*|<h1[^>]*>[^<]*' /tmp/p.html | sed -E 's/.*>//'
200 /tramos?q=zz
Tramos
0 tramos · página 1 de 1
[rc=0]

$ curl -s -o /tmp/p.html -w '%{http_code} /tramos?page=abc&size=7&orden=nombre\n' 'http://127.0.0.1:5081/tramos?page=abc&size=7&orden=nombre' && grep -oE 'class="section-label__count"[^>]*>[^<]*|<h1[^>]*>[^<]*' /tmp/p.html | sed -E 's/.*>//'
200 /tramos?page=abc&size=7&orden=nombre
Tramos
22 tramos · página 1 de 3
[rc=0]

$ curl -s -o /tmp/p.html -w '%{http_code} /tramos/8f1c2a3e-0000-4000-8000-000000000020\n' 'http://127.0.0.1:5081/tramos/8f1c2a3e-0000-4000-8000-000000000020' && grep -oE 'class="section-label__count"[^>]*>[^<]*|<h1[^>]*>[^<]*' /tmp/p.html | sed -E 's/.*>//'
200 /tramos/8f1c2a3e-0000-4000-8000-000000000020
Tramo
[rc=0]
```

### 18. Las fallas provocadas y cómo se deshace cada una

Antes de cada cambio, `cp` guarda el archivo en `/tmp`; el mismo `cp`, al revés, lo deshace, y el `diff` contra la copia guardada lo confirma (rc 0, sin salida). La cuarta es la del paso 15: el ABM como estaba antes de la región viva del acuse (en `/extra`, la versión anterior del archivo).

```text
### Falla 1: el acuse por la intención
$ cp src/EJ-N4.20.Tramos.Panel/Components/Abm/AbmDeTramos.razor /tmp/AbmDeTramos.razor.orig
[rc=0]

$ sed -i '/var resultado = await Api.AltaAsync(pedido);/i\        acuse = "Tramo guardado.";' src/EJ-N4.20.Tramos.Panel/Components/Abm/AbmDeTramos.razor
[rc=0]

$ diff -u /tmp/AbmDeTramos.razor.orig src/EJ-N4.20.Tramos.Panel/Components/Abm/AbmDeTramos.razor
--- /tmp/AbmDeTramos.razor.orig	2026-12-10 09:14:06.769187075 +0000
+++ src/EJ-N4.20.Tramos.Panel/Components/Abm/AbmDeTramos.razor	2026-12-10 09:14:06.773187230 +0000
@@ -372,6 +372,7 @@
         enCurso = true;

         var pedido = new AltaDeTramoRequest(alta.Codigo, Vacio(alta.Superficie), alta.Origen, alta.Destino);
+        acuse = "Tramo guardado.";
         var resultado = await Api.AltaAsync(pedido);
         enCurso = false;

[rc=1]

$ dotnet test tests/EJ-N4.20.Tramos.Panel.Tests/EJ-N4.20.Tramos.Panel.Tests.csproj --filter FullyQualifiedName~AbmDeTramosTests 2>&1 | grep -E '^\s+Failed |Total tests|^\s+(Passed|Failed):|Failed!|Passed!'
  Failed Un_422_del_alta_queda_en_el_modal_al_lado_de_su_campo_y_sin_acuse [29 ms]
Failed!  - Failed:     1, Passed:    12, Skipped:     0, Total:    13, Duration: 800 ms - Tramos.Panel.Tests.dll (net10.0)
[rc=1]

$ cp /tmp/AbmDeTramos.razor.orig src/EJ-N4.20.Tramos.Panel/Components/Abm/AbmDeTramos.razor
[rc=0]

$ diff -u /tmp/AbmDeTramos.razor.orig src/EJ-N4.20.Tramos.Panel/Components/Abm/AbmDeTramos.razor
[rc=0]

$ dotnet test tests/EJ-N4.20.Tramos.Panel.Tests/EJ-N4.20.Tramos.Panel.Tests.csproj --filter FullyQualifiedName~AbmDeTramosTests 2>&1 | grep -E 'Failed!|Passed!'
Passed!  - Failed:     0, Passed:    13, Skipped:     0, Total:    13, Duration: 581 ms - Tramos.Panel.Tests.dll (net10.0)
[rc=0]

### Falla 2: cambiar el orden sin volver a la página 1
$ cp src/EJ-N4.20.Tramos.Panel/Datos/EstadoDeLaLista.cs /tmp/EstadoDeLaLista.cs.orig
[rc=0]

$ sed -i 's/this with { Orden = orden, Page = 1 }/this with { Orden = orden }/' src/EJ-N4.20.Tramos.Panel/Datos/EstadoDeLaLista.cs
[rc=0]

$ diff -u /tmp/EstadoDeLaLista.cs.orig src/EJ-N4.20.Tramos.Panel/Datos/EstadoDeLaLista.cs
--- /tmp/EstadoDeLaLista.cs.orig	2026-12-10 09:14:19.053666775 +0000
+++ src/EJ-N4.20.Tramos.Panel/Datos/EstadoDeLaLista.cs	2026-12-10 09:14:19.057666931 +0000
@@ -29,7 +29,7 @@

     public EstadoDeLaLista ConTamano(int tamano) => this with { Size = tamano, Page = 1 };

-    public EstadoDeLaLista ConOrden(string orden) => this with { Orden = orden, Page = 1 };
+    public EstadoDeLaLista ConOrden(string orden) => this with { Orden = orden };

     public EstadoDeLaLista SinFiltro() => this with { Q = null, Page = 1 };

[rc=1]

$ dotnet test tests/EJ-N4.20.Tramos.Panel.Tests/EJ-N4.20.Tramos.Panel.Tests.csproj --filter 'FullyQualifiedName~EstadoDeLaListaTests|FullyQualifiedName~La_pagina_3' 2>&1 | grep -E '^\s+Failed |Failed!|Passed!'
  Failed La_pagina_3_ordenada_es_la_que_pide_la_direccion_y_el_paginador_son_enlaces [429 ms]
  Failed Cambiar_orden_tamano_o_filtro_vuelve_a_la_pagina_1_y_cambiar_de_pagina_no_toca_lo_demas [< 1 ms]
Failed!  - Failed:     2, Passed:     7, Skipped:     1, Total:    10, Duration: 436 ms - Tramos.Panel.Tests.dll (net10.0)
[rc=1]

$ cp /tmp/EstadoDeLaLista.cs.orig src/EJ-N4.20.Tramos.Panel/Datos/EstadoDeLaLista.cs
[rc=0]

$ diff -u /tmp/EstadoDeLaLista.cs.orig src/EJ-N4.20.Tramos.Panel/Datos/EstadoDeLaLista.cs
[rc=0]

$ dotnet test tests/EJ-N4.20.Tramos.Panel.Tests/EJ-N4.20.Tramos.Panel.Tests.csproj --filter 'FullyQualifiedName~EstadoDeLaListaTests|FullyQualifiedName~La_pagina_3' 2>&1 | grep -E 'Failed!|Passed!'
Passed!  - Failed:     0, Passed:     9, Skipped:     1, Total:    10, Duration: 405 ms - Tramos.Panel.Tests.dll (net10.0)
[rc=0]

### Falla 3: el filtro escrito en LINQ sobre el objeto de valor
$ cp src/EJ-N4.20.Tramos.Infrastructure/Persistence/Consultas/ConsultaDeTramos.cs /tmp/ConsultaDeTramos.cs.orig
[rc=0]

$ sed -i 's#_context.Tramos.FromSql(.*LIKE {patron}""");#_context.Tramos.Where(t => t.Codigo!.Valor.Contains(consulta.Texto.Trim().ToUpperInvariant()));#' src/EJ-N4.20.Tramos.Infrastructure/Persistence/Consultas/ConsultaDeTramos.cs
[rc=0]

$ diff -u /tmp/ConsultaDeTramos.cs.orig src/EJ-N4.20.Tramos.Infrastructure/Persistence/Consultas/ConsultaDeTramos.cs
--- /tmp/ConsultaDeTramos.cs.orig	2026-12-10 09:14:27.978015264 +0000
+++ src/EJ-N4.20.Tramos.Infrastructure/Persistence/Consultas/ConsultaDeTramos.cs	2026-12-10 09:14:27.982015421 +0000
@@ -43,7 +43,7 @@
         if (!string.IsNullOrWhiteSpace(consulta.Texto))
         {
             var patron = "%" + Escapar(consulta.Texto.Trim().ToUpperInvariant()) + "%";
-            tramos = _context.Tramos.FromSql($"""SELECT * FROM "Tramos" WHERE "Codigo" LIKE {patron}""");
+            tramos = _context.Tramos.Where(t => t.Codigo!.Valor.Contains(consulta.Texto.Trim().ToUpperInvariant()));
         }

         var total = await tramos.CountAsync(ct);
[rc=1]

$ dotnet test tests/EJ-N4.20.Tramos.Infrastructure.Tests/EJ-N4.20.Tramos.Infrastructure.Tests.csproj --filter FullyQualifiedName~PaginaDeTramosTests 2>&1 | grep -E '^\s+Failed |could not be translated|Failed!|Passed!' | cut -c1-200
  Failed El_filtro_busca_dentro_del_codigo_en_la_base_y_sin_importar_mayusculas [1 s]
    .Where(t => t.Codigo.Valor.Contains(@ToUpperInvariant))' could not be translated. Either rewrite the query in a form that can be translated, or switch to client evaluation explicitly by inserting
  Failed Un_comodin_de_LIKE_se_busca_como_texto("%") [63 ms]
    .Where(t => t.Codigo.Valor.Contains(@ToUpperInvariant))' could not be translated. Either rewrite the query in a form that can be translated, or switch to client evaluation explicitly by inserting
  Failed Un_comodin_de_LIKE_se_busca_como_texto("_") [66 ms]
    .Where(t => t.Codigo.Valor.Contains(@ToUpperInvariant))' could not be translated. Either rewrite the query in a form that can be translated, or switch to client evaluation explicitly by inserting
Failed!  - Failed:     3, Passed:     2, Skipped:     0, Total:     5, Duration: 1 s - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=1]

$ cp /tmp/ConsultaDeTramos.cs.orig src/EJ-N4.20.Tramos.Infrastructure/Persistence/Consultas/ConsultaDeTramos.cs
[rc=0]

$ diff -u /tmp/ConsultaDeTramos.cs.orig src/EJ-N4.20.Tramos.Infrastructure/Persistence/Consultas/ConsultaDeTramos.cs
[rc=0]

$ dotnet test tests/EJ-N4.20.Tramos.Infrastructure.Tests/EJ-N4.20.Tramos.Infrastructure.Tests.csproj --filter FullyQualifiedName~PaginaDeTramosTests 2>&1 | grep -E 'Failed!|Passed!'
Passed!  - Failed:     0, Passed:     5, Skipped:     0, Total:     5, Duration: 1 s - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]

### Falla 4: el ABM como estaba antes de la región viva del acuse
$ cp src/EJ-N4.20.Tramos.Panel/Components/Abm/AbmDeTramos.razor /tmp/AbmDeTramos.razor.orig
[rc=0]

$ cp /extra/AbmDeTramos.antes.razor src/EJ-N4.20.Tramos.Panel/Components/Abm/AbmDeTramos.razor
[rc=0]

$ diff -u /tmp/AbmDeTramos.razor.orig src/EJ-N4.20.Tramos.Panel/Components/Abm/AbmDeTramos.razor
--- /tmp/AbmDeTramos.razor.orig	2026-12-10 09:14:36.158334700 +0000
+++ src/EJ-N4.20.Tramos.Panel/Components/Abm/AbmDeTramos.razor	2026-12-10 09:14:36.218337042 +0000
@@ -26,10 +26,10 @@
 </div>

 <div class="contenido">
-    @* La región viva del acuse está siempre, vacía hasta el sí: así el lector de pantalla ya la conoce cuando cambia. *@
-    <div role="status">
-        @if (acuse is not null) { <p class="msg-state msg-state--ok" data-acuse>@acuse</p> }
-    </div>
+    @if (acuse is not null)
+    {
+        <p class="msg-state msg-state--ok" role="status" data-acuse>@acuse</p>
+    }
     @if (errorDeBaja is not null)
     {
         <p class="msg-state msg-state--error" role="alert">@errorDeBaja</p>
[rc=1]

$ dotnet test tests/EJ-N4.20.Tramos.Panel.Tests/EJ-N4.20.Tramos.Panel.Tests.csproj --filter 'Category!=Api' 2>&1 | grep -E '^\s+Failed |Failed!|Passed!'
  Failed Un_422_del_alta_queda_en_el_modal_al_lado_de_su_campo_y_sin_acuse [35 ms]
Failed!  - Failed:     1, Passed:    53, Skipped:     0, Total:    54, Duration: 1 s - Tramos.Panel.Tests.dll (net10.0)
[rc=1]

$ cp /tmp/AbmDeTramos.razor.orig src/EJ-N4.20.Tramos.Panel/Components/Abm/AbmDeTramos.razor
[rc=0]

$ diff -u /tmp/AbmDeTramos.razor.orig src/EJ-N4.20.Tramos.Panel/Components/Abm/AbmDeTramos.razor
[rc=0]
```

### 19. Estado final

```text
### Estado final, sin la categoría Api
$ dotnet test EJ-N4.20-ABM-Tramos.slnx --filter 'Category!=Api' 2>&1 | grep -E 'Passed!|Failed!|error'
Passed!  - Failed:     0, Passed:    50, Skipped:     0, Total:    50, Duration: 83 ms - Tramos.Domain.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    15, Skipped:     0, Total:    15, Duration: 31 ms - Tramos.Application.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    39, Skipped:     0, Total:    39, Duration: 3 s - Tramos.Infrastructure.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    33, Skipped:     0, Total:    33, Duration: 4 s - Tramos.WebAPI.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    54, Skipped:     0, Total:    54, Duration: 1 s - Tramos.Panel.Tests.dll (net10.0)
[rc=0]

$ diff -r -q --exclude=bin --exclude=obj /rg/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos . && echo iguales
iguales
[rc=0]

2026-12-10T09:14:57+00:00
```

### 20. El menú «⋮» de la fila con el teclado

El guion del navegador abre `/tramos?page=3&size=10&orden=codigo`, espera el circuito, pone el foco en el «⋮» de la primera fila y aprieta Enter, Escape, Enter y Tab, en ese orden. Después de cada tecla lee `aria-expanded` del botón, si el panel del menú tiene `hidden` y qué elemento tiene el foco. La segunda parte es la del paso 2 del asistente de EJ-N4.13 y está en la `SALIDA.md` de ese ejemplo.

```text
$ node --version
v24.18.1
[rc=0]
$ npm install --prefix /pw --no-save --no-audit --no-fund playwright-core@1.62.1 2>&1 | tail -n 2
npm notice To update run: npm install -g npm@12.2.3
npm notice
[rc=0]
2026-12-10T09:13:55+00:00

$ NODE_PATH=/pw/node_modules node /guiones/navegador.cjs
navegador: Chromium 151.0.7922.34
1. EJ-N4.20, /tramos?page=3&size=10&orden=codigo: el menú «⋮» de la primera fila, con el teclado
  circuito: /_blazor
  el botón: «Más acciones del tramo RN99990020», aria-haspopup=menu
  antes, con el foco en «⋮»: aria-expanded=false; menú oculto; foco en button[data-accion=mas]
  después de Enter: aria-expanded=true; menú visible; foco en button[data-accion=mas]
  después de Escape: aria-expanded=true; menú visible; foco en button[data-accion=mas]
  después de otro Enter: aria-expanded=false; menú oculto; foco en button[data-accion=mas]
  después de Tab: aria-expanded=false; menú oculto; foco en a[data-accion=ver]
2. EJ-N4.13, /tramos/nuevo del panel: el paso 2 del asistente
  rótulos del paso 2: origen: Progresiva de origen (km) | destino: Progresiva de destino (km)
  al confirmar: Paso 3 de 3
[rc=0]

2026-12-10T09:14:04+00:00
```

**Qué dice.** Enter abre el menú porque «⋮» es un `<button>`: el navegador convierte la tecla en un clic. Lo demás que pide el patrón *menu button* del W3C no está: el foco no pasa al primer ítem («Dar de baja») y Escape no cierra el menú; se cierra con otro Enter sobre «⋮». Con el menú cerrado, Tab lleva el foco al enlace «ver» siguiente (`a[data-accion=ver]`).


## Cuarta corrida: la categoría `Api` en tanda, 5 de 5 (2026-12-10)

Cambia sólo una prueba: `tests/EJ-N4.20.Tramos.Panel.Tests/PanelConApiTests.cs`. El código del panel, la API, la biblioteca y `sembrar.sql` no cambian.

- **Fecha:** 2026-12-10, de 22:03:36 a 22:07:10 (hora de Argentina; 01:03:36 a 01:07:10 UTC del 11, como la muestra el contenedor).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` y `postgis/postgis:18-3.7` (`postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`, PostgreSQL 18.7).
- **Dónde:** como en la tercera corrida: la base en su contenedor (los datos en `--tmpfs`) y el SDK en su red, sobre una copia de la carpeta; la API en `127.0.0.1:5080`. Al final, la copia es igual al original.

### Por qué fallaba el alta válida en la tanda

`Lista()` espera con `WaitForState` a que aparezca la cuenta de tramos. Esa espera se cumple adentro del dibujo que hace el renderer cuando llega la respuesta de la API, y la prueba sigue mientras el renderer todavía cierra esa vuelta. El clic en «Nuevo tramo» llega en ese momento: el renderer lo pone en cola, y `Click()` de bUnit no espera a que se atienda (descarta la tarea: `_ = TriggerEventAsync(...)`, en `src/bunit/EventDispatchExtensions/TriggerEventDispatchExtensions.cs` de bUnit). La línea siguiente busca `#alta-codigo` antes de que el modal exista. Depende del tiempo: la primera prueba del proceso (la que corre sola, o `El_alta_con…` en la tanda) es más lenta y no la alcanza.

Medido en la copia, con el clic pedido como `ClickAsync` y mirado al volver, en la segunda prueba de la tanda:

```text
sin esperar al renderer:  diag: clic completo al volver=False, falló=False, #alta-codigo=0, renders=2
                          diag: tras esperar el clic, #alta-codigo=1, renders=3
esperando al renderer:    diag: clic completo al volver=True, falló=False, #alta-codigo=1, renders=3
```

### El arreglo, en la prueba

`Lista()`, después de la espera, deja que el renderer termine lo que tiene en curso. Las afirmaciones no cambian:

```diff
         cut.Hasta(() => cut.FindAll(".section-label__count"), Has.Count.EqualTo(1), Espera);
+        // La espera termina adentro del dibujo de la lista, mientras el renderer todavía cierra esa vuelta. Un clic que
+        // llega en ese momento queda en cola, y Click() no espera a que se atienda: el paso siguiente no encontraría
+        // el modal. Se espera a que el renderer quede libre.
+        cut.InvokeAsync(() => { }).GetAwaiter().GetResult();
```

### 21. El paso 8, completo, dos veces sobre la base vaciada y sembrada

Cada tanda: la API parada, la base borrada y creada otra vez con las migraciones, la semilla, la API en marcha y las 5 pruebas.

```text
$ psql -U postgres -c 'DROP DATABASE IF EXISTS tramos WITH (FORCE)'
DROP DATABASE
$ dotnet ef database update --project src/EJ-N4.20.Tramos.Infrastructure --startup-project src/EJ-N4.20.Tramos.WebAPI 2>&1 | tail -n 1
Done.
$ psql -U postgres -d tramos -v ON_ERROR_STOP=1 < sembrar.sql
BEGIN
INSERT 0 2
INSERT 0 3
INSERT 0 2
INSERT 0 1
INSERT 0 21
COMMIT
$ dotnet run --no-build --project src/EJ-N4.20.Tramos.WebAPI --urls http://127.0.0.1:5080 &
(responde a los 2 s)
$ Api__BaseUrl=http://127.0.0.1:5080/ dotnet test tests/EJ-N4.20.Tramos.Panel.Tests/EJ-N4.20.Tramos.Panel.Tests.csproj --no-build --filter Category=Api --logger "console;verbosity=detailed" | grep -E "^\s+(Passed|Failed) |^\s{2,3}\S|^Total|^\s+(Passed|Failed):|Exception|But was|Expected"
(desde el primer resultado; antes, las mismas líneas de las pruebas, sin agrupar)
  Passed El_alta_con_una_ruta_que_no_existe_deja_el_mensaje_de_la_API_en_el_codigo [479 ms]
  Standard Output Messages:
   23 tramos · página 1 de 3: RN99980010, RN99980020, RN99980030, RN99980040, RN99980050, RN99980060, RN99980070, RN99980080, RN99980090, RN99980100
   Mensaje al lado del código: La ruta RN1234 no existe.
  Passed El_alta_valida_da_acuse_con_el_codigo_guardado_y_el_total_sube [256 ms]
  Standard Output Messages:
   23 tramos · página 1 de 3: RN99980010, RN99980020, RN99980030, RN99980040, RN99980050, RN99980060, RN99980070, RN99980080, RN99980090, RN99980100
   Acuse: Tramo RN99990040 guardado.; 24 tramos · página 1 de 3
  Passed La_baja_de_un_tramo_con_bacheos_la_rechaza_la_API_y_la_de_uno_sin_bacheos_da_acuse [77 ms]
  Standard Output Messages:
   1 tramo · página 1 de 1: RN99990020
   No se dio de baja: El tramo RN99990020 tiene bacheos: no se puede dar de baja.
   1 tramo · página 1 de 1: RN99980210
   Tramo RN99980210 dado de baja.
  Passed La_modificacion_que_rompe_una_regla_queda_en_su_campo_y_la_buena_da_acuse [46 ms]
  Standard Output Messages:
   1 tramo · página 1 de 1: RN99990030
   Mensaje al lado del destino: La progresiva de destino tiene que ser mayor que la de origen.
   Acuse: Tramo RN99990030 actualizado.
  Passed La_pagina_3_la_corta_la_API_y_el_filtro_lo_aplica_la_API [27 ms]
  Standard Output Messages:
   23 tramos · página 3 de 3: RN99990020, RN99990030, RN99990040
   1 tramo · página 1 de 1: RN99980010
Total tests: 5
     Passed: 5
[rc=0]
```

La segunda tanda, con la base otra vez vaciada y sembrada (las mismas órdenes; aquí, sólo los resultados):

```text
  Passed El_alta_con_una_ruta_que_no_existe_deja_el_mensaje_de_la_API_en_el_codigo [618 ms]
  Passed El_alta_valida_da_acuse_con_el_codigo_guardado_y_el_total_sube [304 ms]
  Passed La_baja_de_un_tramo_con_bacheos_la_rechaza_la_API_y_la_de_uno_sin_bacheos_da_acuse [83 ms]
  Passed La_modificacion_que_rompe_una_regla_queda_en_su_campo_y_la_buena_da_acuse [64 ms]
  Passed La_pagina_3_la_corta_la_API_y_el_filtro_lo_aplica_la_API [22 ms]
Total tests: 5
     Passed: 5
[rc=0]
```

### 22. La prueba sigue viendo la falla 1, y las del panel sin API

Con la falla provocada 1 (el acuse puesto antes de llamar a la API) y la base sembrada otra vez, las dos pruebas del alta quedan en rojo; después del `cp` que la deshace, las 54 del panel siguen en verde (las 5 de la API, ignoradas sin `Api__BaseUrl`):

```text
  Failed El_alta_con_una_ruta_que_no_existe_deja_el_mensaje_de_la_API_en_el_codigo [602 ms]
  Expected: <empty>
  Failed El_alta_valida_da_acuse_con_el_codigo_guardado_y_el_total_sube [51 ms]
  Expected: "Tramo RN99990040 guardado."
  But was:  "Tramo guardado."

$ dotnet test tests/EJ-N4.20.Tramos.Panel.Tests/EJ-N4.20.Tramos.Panel.Tests.csproj --no-build 2>&1 | tail -n 2
Passed!  - Failed:     0, Passed:    54, Skipped:     5, Total:    59, Duration: 1 s - Tramos.Panel.Tests.dll (net10.0)
[rc=0]
```
