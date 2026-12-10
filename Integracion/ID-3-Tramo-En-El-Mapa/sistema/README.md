# ID-3 · El tramo en el mapa, sobre el sistema del caso

**Estado:** construido y corrido desde cero el 2026-12-10 dos veces, las dos con `pruebas/probar.sh` en `rc final: 0` (`SALIDA.md`): primero sobre el código de ID-1 en la etiqueta `id1-i5`, la del cierre del compromiso, y después sobre la punta de la rama, con las imágenes construidas sin caché (su sección 5). La prueba de concepto PdC-5 corrió sobre este sistema el mismo día (su `SALIDA.md`). Fuera de esta carpeta, A CONSTRUIR: la etapa I7 (el tramo incompleto y el KMZ en QGIS) y la señal horizontal.

## Índice

1. [Qué demuestra](#qué-demuestra)
2. [Cómo se levanta](#cómo-se-levanta)
3. [El recorrido, paso a paso](#el-recorrido-paso-a-paso)
4. [Las piezas y quién las enseña](#las-piezas-y-quién-las-enseña)
5. [Lo propio de esta carpeta](#lo-propio-de-esta-carpeta)
6. [De la historia a la prueba](#de-la-historia-a-la-prueba)
7. [Lo que ID-3 no muestra](#lo-que-id-3-no-muestra)
8. [Datos](#datos)

## Qué demuestra

Que un tramo cargado por la aplicación del caso puede recibir su línea desde QGIS y aparecer en el mapa del panel, sin que nadie cargue el mapa a mano y sin perder quién hizo cada cosa. Junta dos escenarios del caso de estudio (marco de referencia, sección 2) <!-- etapa 6: enlace a 01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios -->:

- **E1, «Alta de un tramo con superficie y consulta de sólo lectura».** La persona de carga da de alta el tramo por la API, y la persona de consulta lo ve sin poder cambiarlo.
- **E3, «Edición de geometría desde QGIS con cuenta propia».** El técnico dibuja la línea del tramo desde QGIS, con su propia cuenta, y queda registrado quién la cambió y cuándo.

Es la etapa I6 del caso, el Bloque 1: geometría, mapa y QGIS con autor (marco, sección 5) <!-- etapa 6: enlace a 01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos -->. En concreto, `pruebas/probar.sh` sigue un tramo, `RN99990040`, de punta a punta:

1. **E1 · el alta, sin dibujo.** La persona de carga lo da de alta por la API y lo modifica. El tramo nace sin línea, y la capa publicada no lo trae.
2. **La línea es del técnico.** La cuenta con que escribe la API intenta dibujarla por SQL, y la base se lo niega (`permission denied`).
3. **E3 · el técnico, desde QGIS.** Con su cuenta, `tramos_tecnico`, dibuja la línea, y la base firma el cambio con su nombre y la fecha. Después intenta llevarla fuera de la provincia: QGIS acepta el cambio en la capa, porque no conoce la regla, y la base lo rechaza al guardar. El tramo conserva la línea buena.
4. **La consulta, con autor y fecha.** Por la API (`/trazabilidad`, con sesión) y por SQL se ve al técnico como autor de la última modificación.
5. **La capa y el mapa.** La API publica la capa como GeoJSON (`application/geo+json`) leyendo con la cuenta de consulta de la base. El panel la dibuja con Leaflet en `/mapa`, para la persona de consulta, sin pedir nada a otro servidor. Al tocar el tramo, el aviso vuelve a .NET con su código.
6. **La baja lógica.** La persona de consulta no puede dar de baja (403); la de carga sí (204). El tramo sale de las consultas (404), de la capa y del mapa, y sigue en la base, con su línea, marcado como dado de baja, con el autor y la fecha de la baja.
7. **Respaldo y restauración.** Se respalda la base, se pierde el volumen a propósito y se restaura en un sistema recién levantado: el tramo vuelve dado de baja y con su línea, y la capa sigue sin él.

**Para pensar antes de correrlo:** ¿por qué no alcanza con mirar el mapa una sola vez? Un mapa que mostrara un archivo escrito a mano se vería igual en algún momento del recorrido; lo que lo delata es mirarlo después de cada cambio en la base. Es lo que hace PdC-5, en tres momentos ([`PdC-5-Tramo-En-El-Mapa/`](../../Pruebas-De-Concepto/PdC-5-Tramo-En-El-Mapa/)).

**ID-3 y EJ-N9.I.** La carpeta de arriba, `../`, es EJ-N9.I: el mismo recorrido con una base, una API y un servidor de mapa propios, chicos, sin el sistema del caso. ID-3 hace el recorrido sobre el sistema de ID-1: la base con las cuentas y el autor, la API con los niveles de usuario y el panel con sesión. No reescribe EJ-N9.I ni ID-1: los usa por su ruta.

## Cómo se levanta

**Antes de empezar:**
- **Docker con Compose.** Todo corre en contenedores, también la construcción de los bundles del mapa: la imagen del panel corre `npm ci` en su primera etapa. Las imágenes, con su versión y su digest, están en la tabla «Entorno» de `SALIDA.md`.
- **Los puertos 8090 y 8091 de `127.0.0.1`, libres:** son los de la API y el panel. ID-1 usa 8080 y 8081, así que pueden estar levantados a la vez. Se cambian con `ID3_PUERTO_API` e `ID3_PUERTO_PANEL`.
- **EJ-N9.I (`../`) usa por defecto los mismos puertos, 8090 y 8091** (su API y su mapa), y el mismo nombre de proyecto, `guias-id3`. Para tener los dos arriba a la vez, en el archivo de variables de ID-3 poné otros puertos y otro nombre de proyecto, por ejemplo `ID3_PUERTO_API=8094`, `ID3_PUERTO_PANEL=8095` y `COMPOSE_PROJECT_NAME=guias-id3-sistema`: Compose toma el nombre del archivo de variables antes que el de `compose.yaml`, y `probar.sh` también. PdC-5 hace lo mismo con `-p guias-pdc5` y los puertos 8092 y 8093.
- **El archivo de variables, fuera del repositorio.** Copiá `.env.example`, por ejemplo a `../../../../id3.env` (al lado de la carpeta del clon), y completá las claves: las cinco cuentas de la base y la de las cuentas de prueba. Ahí van también tu usuario (`ID3_USUARIO`, en Linux `$(id -u):$(id -g)`) y la carpeta donde se baja `playwright-core` para el navegador (`ID3_MODULOS_NAVEGADOR`), también fuera del repositorio.

**Las órdenes** (las de `SALIDA.md`), desde esta carpeta:

```bash
docker compose --env-file ../../../../id3.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml up -d --build --wait
bash pruebas/probar.sh ../../../../id3.env
docker compose --env-file ../../../../id3.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml --profile qgis --profile captura down -v --rmi local
```

La primera construye la API y el panel y levanta la base, la API y el panel; la base arranca vacía y se arma sola con los guiones de inicio. La segunda recorre los siete pasos y deja el sistema arriba. La tercera borra los contenedores, la red, los volúmenes y las imágenes construidas: la próxima vez, todo arranca desde cero. `pruebas/cuentas-de-prueba.yaml` crea las cuentas «consulta» (nivel 1) y «carga» (nivel 2), como en ID-1: se suma sólo para probar.

`probar.sh` da de alta `RN99990040`, que no está en el conjunto de ejemplo. Corre sobre un sistema recién levantado: para repetirlo, la tercera orden y otra vez la primera.

**Con el sistema arriba,** el panel está en `http://localhost:8091/`: ingresá con «consulta» y abrí `/mapa`. La página no tiene todavía un enlace en el menú. La API está en `http://localhost:8090/`, y la capa, en `/api/capa`, con sesión.

**El fondo de calles es opcional.** Sin `ID3_FONDO_URL` ni `ID3_FONDO_ATRIBUCION`, el mapa no pide teselas a ningún servidor: así corrió `probar.sh`. Si usás el fondo de OpenStreetMap, `.env.example` trae los dos valores comentados, y hay que respetar sus condiciones de uso: atribución visible y nada de descargas masivas (U-N9.4, T-N9.4.6). En esta carpeta el fondo no se corrió: SIN VERIFICAR. EJ-N9.I sí lo probó, con un navegador sin salida a internet.

## El recorrido, paso a paso

Lo que `probar.sh` imprime, resumido. La salida completa está en `SALIDA.md`, sección 2.

| Paso | Qué hace | Lo que se ve en la salida |
| --- | --- | --- |
| 1 · El sistema arriba | Espera la API y el panel, e ingresa con «carga» y con «consulta» | 204 en los dos ingresos |
| 2 · E1, el alta | `POST /api/tramos` con `RN99990040`, pavimentado, de 20 a 31,5 km, y `PUT` del destino a 32 | 201 con el id en `Location`, 204; en la base, sin línea, autor «carga»; la capa, con 0 tramos y el código en `X-Tramos-Sin-Dibujo`. La cuenta de la API, al dibujar por SQL: `permission denied for table Tramos` |
| 3 · E3, el técnico | `docker compose run --rm qgis`: QGIS sin pantalla, con `tramos_tecnico`, dibuja la línea y después la saca de la provincia | `SUCCESS: 1 geometries were changed.`; la segunda, `el tramo RN99990040 queda fuera de la provincia`; después, la línea buena y «modificación tramos_tecnico» |
| 4 · La consulta | SQL con la cuenta de consulta y `GET /api/tramos/{id}/trazabilidad` | `"autorDeLaModificacion":"tramos_tecnico"`, con su fecha |
| 5 · La capa y el mapa | `GET /api/capa` y el navegador (Chromium con Playwright) en `/mapa`, como «consulta» | 1 tramo en la capa, en `[longitud, latitud]`, sin autor; 1 dibujado; 0 pedidos a otro servidor; «tocado: RN99990040»; `capturas/1-con-el-dibujo.png` |
| 6 · La baja | `DELETE` con «consulta» y con «carga»; la consulta, la capa, el mapa y la base | 403 y 204; después, 404, 0 en la capa y 0 en el mapa (`capturas/2-con-la-baja.png`); en la base, `DadoDeBaja = t`, con la línea, el autor «carga» y la fecha de la baja |
| 7 · Respaldo y restauración | `pg_dump`, `down -v`, `up`, la base recreada y `pg_restore` | El tramo vuelve dado de baja y con su línea; la capa, con 0 |

La capa no trae el autor a propósito: es un dato personal y se lee sólo con sesión, en la trazabilidad (U-N2.5).

## Las piezas y quién las enseña

Nada se copió: cada pieza se usa por su ruta, montada en el contenedor o compilada desde su carpeta. La teoría está en cada tema, que se nombra por su id; aquí sólo se compone y se comprueba.

| Pieza | Qué aporta | Dónde | Cómo entra | La enseña |
| --- | --- | --- | --- | --- |
| ID-1 (I5) | La base del caso (cuentas, esquema, fecha y autor, siembra), la API con los niveles y el panel con sesión | [`ID-1-Compromiso-Desde-Cero/`](../../ID-1-Compromiso-Desde-Cero/) | Sus guiones de la base, montados; sus proyectos, compilados por su ruta | Las etapas I1 a I5 de su README |
| EJ-N2.10 | La línea del tramo: una geometría en EPSG:4326, que puede faltar | [`EJ-N2.10-Geometria-Tramo/`](../../../Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/) | La columna la suma el guion de EJ-N9.4, igual que la migración del ejemplo | U-N2.2 (T-N2.2.3) |
| EJ-N2.11 | La baja lógica con autor: lo dado de baja sale de las consultas y queda en la base | [`EJ-N2.11-Fecha-Autor-Baja/`](../../../Ejemplos/01-Clean/EJ-N2.11-Fecha-Autor-Baja/) | Se lee: ID-3 hace lo mismo de otra forma (ver la sección siguiente) | U-N2.5 (T-N2.5.2) |
| EJ-N4.20 | El ABM de tramos del panel, con el diálogo de confirmación, y el conjunto de ejemplo | [`EJ-N4.20-ABM-Tramos/`](../../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/) | Dentro de ID-1, compilado por su ruta | U-N4.3; el diálogo, U-N4.4 (T-N4.4.2) |
| EJ-N9.4 | Las cuentas del técnico y de consulta, los permisos por columna y lo común del guion de QGIS | [`EJ-N9.4-QGIS-Dos-Cuentas/`](../../../Ejemplos/Complementos/Mapas/EJ-N9.4-QGIS-Dos-Cuentas/) | `db/40-cuentas-qgis.sh` y su SQL, montados; `comun.py`, por `PYTHONPATH` | U-N9.3 (T-N9.3.1, T-N9.3.2) |
| EJ-N9.5 | La capa publicada sin bajas, la columna de la baja y la regla de la provincia | [`EJ-N9.5-Capa-Publicada/`](../../../Ejemplos/Complementos/Mapas/EJ-N9.5-Capa-Publicada/) | `db/70-capa-y-reglas.sh` y su SQL, montados | U-N9.3 (T-N9.3.3, T-N9.3.4) |
| EJ-N9.6 | El GeoJSON escrito en C# (`CapaGeoJson.cs`) y el bundle del mapa con capa, Leaflet 1.9.4 | [`EJ-N9.6-Mapa-Tramos/`](../../../Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/) | Compilado por su ruta en la API; el bundle, construido en la imagen del panel | U-N9.4 (T-N9.4.1, T-N9.4.2, T-N9.4.7) |
| EJ-N9.7 | El mapa como componente aislado: la página no sabe qué librería dibuja | [`EJ-N9.7-Mapa-Aislado/`](../../../Ejemplos/Complementos/Mapas/EJ-N9.7-Mapa-Aislado/) | Compilado por su ruta en el panel | U-N9.4 (T-N9.4.3) |
| EJ-N4.21 | La costura: `main.js`, la capa de interop entre .NET y el bundle, con el aviso del toque | [`EJ-N4.21-Costura-Mapa/`](../../../Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/) | El bundle, construido en la imagen del panel y servido junto al mapa | U-N4.10, sobre el módulo aislado de U-N4.6 (T-N4.6.1) |
| EJ-N6.12 | El respaldo y la restauración sobre el servicio y el volumen de Compose | [`EJ-N6.12/`](../../../Ejemplos/Complementos/Entorno/EJ-N6.12/) | Se sigue su procedimiento en el paso 7 | U-N6.5 (T-N6.5.3); U-N2.6 |
| EJ-N5.13 | Las pruebas contra la base de los Bloques, con la cuenta de cada vía | [`EJ-N5.13-Casos-Bloques/`](../../../Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/) | Las corre PdC-5 contra este sistema | U-N5.4 (T-N5.4.2) |
| EJ-N9.I | El mismo recorrido, con sus propias piezas | [`../`](../) | Se lee | U-N9.3; U-N9.4 |
| PdC-5 | La prueba de que el mapa muestra lo que hay en la base, y no una capa cargada a mano | [`PdC-5-Tramo-En-El-Mapa/`](../../Pruebas-De-Concepto/PdC-5-Tramo-En-El-Mapa/) | Levanta este sistema con otro nombre de proyecto y otros puertos | U-N9.4; U-N5.4 |

**El orden para leerlo.** Antes, en la guía 1, la geometría (U-N2.2), la fecha, el autor y la baja lógica (U-N2.5) y el respaldo (U-N2.6). Después, en el complemento de mapas y en la guía 1: U-N9.3 (QGIS por los datos) → U-N4.6 (el módulo JavaScript aislado) → U-N4.10 (la costura) → U-N9.4 (el mapa). U-N6.5 cuenta cómo se levanta todo con Compose.

## Lo propio de esta carpeta

| Archivo | Qué hace |
| --- | --- |
| `compose.yaml` | La base (`postgis/postgis:18-3.7`), con los guiones de inicio de ID-1, EJ-N9.4, EJ-N9.5 y el propio, montados por su ruta; la API y el panel, construidos desde la raíz del repositorio; y, con perfiles, QGIS y el navegador, que no arrancan con `up`: los corre `probar.sh` |
| `db/80-id3.sh` | Lo único que ID-3 cambia en la base: le quita a la cuenta de la API el permiso de cambiar la tabla entera. Le queda modificar los datos del tramo y marcar la baja, nunca la línea |
| `src/ID-3.Tramos.Infrastructure/` | `BajaLogica.cs`: enseña a la persistencia de ID-1 que borrar un tramo es marcarlo dado de baja, con el autor de la sesión, y que lo dado de baja no se lee. `CapaPublicada.cs`: lee la capa publicada con la cuenta de consulta |
| `src/ID-3.Tramos.WebAPI/` | La API de ID-1, compilada desde su carpeta, más `GET /api/capa` (`Controllers/CapaController.cs`) y tres líneas en `Program.cs` |
| `src/ID-3.Tramos.Panel/` | El panel de ID-1, compilado desde su carpeta, más la página `/mapa`, el cliente de la capa y el adaptador `MapaConCapa`, que une el componente de EJ-N9.7 con la costura de EJ-N4.21 y el mapa de EJ-N9.6 |
| `imagenes/` | Los Dockerfile de la API y del panel. El del panel construye los dos bundles con Node 22 antes de compilar |
| `qgis/dibujar-el-alta.py` | El técnico, sin pantalla: dibuja la línea del tramo y prueba la que sale de la provincia |
| `pruebas/` | `probar.sh`, el recorrido; `navegador.cjs`, el navegador; `cuentas-de-prueba.yaml`, las cuentas «consulta» y «carga» |
| `capturas/` | El mapa con el tramo dibujado y después de la baja |
| `.env.example` | La plantilla del archivo de variables, sin claves |

**Dos decisiones de esta carpeta.**
1. **La baja lógica, sin tocar ID-1.** En ID-1 la baja de un tramo borraba la fila, y la base se lo negaba a la cuenta de la API. ID-3 no cambia ese caso de uso: un interceptor de Entity Framework Core convierte el borrado en «dado de baja», con el autor de la sesión, y un filtro deja afuera lo dado de baja en todas las consultas. EJ-N2.11 pone la baja en la entidad: es la forma que enseña U-N2.5. Aquí se eligió la otra para no reescribir el caso de uso de ID-1.
2. **Los `Program.cs` de la API y del panel repiten los de ID-1,** con las líneas de ID-3 sumadas, porque un `Program.cs` no se puede extender desde otra carpeta.

## De la historia a la prueba

ID-3 corre las historias de la etapa I6 del caso de estudio, HC-10 a HC-14 <!-- etapa 6: enlace a 01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias-i6 -->. Criterio por criterio, contra `SALIDA.md`:

| Historia | Criterio | En ID-3 | Dónde se ve |
| --- | --- | --- | --- |
| HC-10 | El tramo nace sin línea, y la capa no lo trae | Cumple | Paso 2: 0 tramos y el código en `X-Tramos-Sin-Dibujo` |
| HC-10 | La línea se guarda en longitud y latitud, y la capa da su largo en metros | Cumple | Paso 5: `LineString` en `[longitud, latitud]` y `largoDelDibujoM` |
| HC-11 | El técnico dibuja con su cuenta, y queda como autor de la modificación, con la fecha | Cumple | Pasos 3 y 4 |
| HC-11 | Una línea que sale de la provincia se rechaza al guardar, y el tramo conserva la anterior | Cumple | Paso 3 |
| HC-11 | La cuenta de la aplicación no mueve la línea, y sigue modificando los demás datos del tramo | Cumple | Paso 2: `permission denied` y 204 |
| HC-12 | La persona de consulta ve el tramo dibujado en el mapa y, al tocarlo, su código | Cumple | Paso 5 y `capturas/1-con-el-dibujo.png` |
| HC-12 | Un tramo sin línea no aparece en el mapa, y la página dice qué tramos no tienen dibujo | Cumple | Paso 5: la lista «sin dibujo, según la API» |
| HC-12 | Sin fondo de calles, el mapa no pide nada a otro servidor | Cumple | Paso 5: 0 pedidos cortados |
| HC-12 | Con el fondo, la atribución queda a la vista | No se corrió aquí | EJ-N9.I, su `SALIDA.md` |
| HC-12 | El autor no va en la capa publicada | Cumple | Paso 5: las propiedades de la capa |
| HC-13 | La persona de consulta no da de baja | Cumple | Paso 6: 403 |
| HC-13 | La capa se lee con la cuenta de consulta de la base, que no escribe | Cumple | La lectura, en los pasos 4 y 5. Que no escribe, sobre este sistema: PdC-5 intenta con esa cuenta un `UPDATE` de `Tramos` y la base responde `permission denied` (su sección 5), y las pruebas de EJ-N5.13 contra la misma base pasan 19 de 19 |
| HC-14 | Lo dado de baja sale de las consultas, de la capa y del mapa | Cumple | Paso 6: 404, 0 y 0 |
| HC-14 | Sigue en la base, con su línea, el autor y la fecha de la baja | Cumple | Paso 6, la consulta SQL |
| HC-14 | Tras restaurar un respaldo, sigue dado de baja | Cumple | Paso 7 |

**El terminado de la etapa.** El cronograma del Plan de Trabajo de la práctica profesional supervisada (PPS) pide, al cierre del Bloque 1, el «segundo incremento demostrado (bajas lógicas, señal horizontal, mapa, respaldo, edición desde QGIS con fecha y autor, cuenta de consulta con su prueba de acceso)»:

| Lo que se pide | En ID-3 |
| --- | --- |
| Bajas lógicas | Cumple para el tramo (paso 6). La baja de un bacheo no se corrió |
| Señal horizontal | No: es el segundo tipo de activo, y ninguna pieza de ID-3 lo trae |
| Mapa | Cumple (paso 5) |
| Respaldo | Cumple (paso 7) |
| Edición desde QGIS con fecha y autor | Cumple (pasos 3 y 4) |
| Cuenta de consulta con su prueba de acceso | Cumple: la persona de consulta recibe 403 al dar de baja (paso 6); la cuenta de consulta de la base no escribe (HC-13, con PdC-5) |

## Lo que ID-3 no muestra

- **La etapa I7:** el tramo incompleto, sin ruta ni código, y el KMZ en QGIS (EJ-N9.3 y EJ-N9.10).
- **La baja desde el panel.** El ABM del panel pide la baja a la API, con el diálogo de confirmación, y la API la hace lógica; en esta carpeta la baja se pidió con `curl`, no en el navegador.
- **El color por superficie.** El componente de EJ-N9.7 no le pasa la superficie al mapa, y los tramos se pintan con el color «sin dato».
- **La lista de tramos sin dibujo** se muestra arriba del mapa y, con los 23 códigos del conjunto de ejemplo, ocupa más que la página. Viaja entera en el encabezado `X-Tramos-Sin-Dibujo`, sin tope: con muchos tramos sin dibujo, un proxy que limite el tamaño de los encabezados puede cortar la respuesta. No se probó.
- **El alta con el código de un tramo dado de baja:** la consulta no lo ve y la base lo cuenta como repetido. Qué responde la API no se corrió: SIN VERIFICAR.
- **El técnico sobre un tramo dado de baja.** La cuenta del técnico puede cambiar la línea, la ruta y el código de cualquier fila de la tabla, sin mirar la baja (los permisos de EJ-N9.4), y QGIS abre la tabla entera. Si redibujara un tramo dado de baja, la base anotaría al técnico como autor de la última modificación, y se perdería quién lo dio de baja. Sale de leer los permisos, no de una corrida: SIN VERIFICAR.
- **Dos técnicos editando a la vez.**

## Datos

El tramo `RN99990040`, su línea, el límite de la provincia, las cuentas («carga», «consulta», `tramos_tecnico`) y el conjunto de ejemplo del caso son ILUSTRATIVOS: no salen del organismo. Las claves se generan para cada corrida, fuera del clon, y no aparecen en la salida.
