---
doc_id: complemento-mapas-y-gis
doc_type: study-guide
title: "Complemento · Mapas y GIS: la geometría del tramo, QGIS, PostGIS y el mapa del panel"
version: 0.4.0
status: borrador
origin: ai-assisted
confidence: "alta en lo capturado en SALIDA.md y en lo citado del Plan de Trabajo; media en lo rotulado como criterio de esta guía y en lo que cada capítulo deja SIN VERIFICAR"
owner: "<responsable del repo de guías>"
last_review: 2026-12-20
audience: [practicante que ubica, corrige o muestra los tramos en un mapa]
prerequisites: ["Glosario del caso y siglas del marco (01-Marco-De-Referencia, §2, §3, §7 y §9)", "Guía 1: U-N1.3, T-N1.4.3, T-N1.7.2, T-N2.2.2, T-N2.2.3, T-N2.5.1, T-N2.5.2, U-N3.1, U-N4.6, U-N4.8, U-N4.10", "Complemento de Entorno: U-N6.1 y U-N6.2 (T-N6.2.2)", "Leer SQL simple y Python simple"]
sdk_validado: "SDK 10.0.403 (global.json; mcr.microsoft.com/dotnet/sdk:10.0.403, sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e); PostgreSQL 18.7 con PostGIS 3.7.0 (postgis/postgis:18-3.7, sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269); QGIS 3.44.16 LTR, sin pantalla (qgis/qgis:3.44.16-noble, sha256:6d433106ecc274c1adf1269529377036b11e66b58083972f030e3f362edb284c; GDAL 3.8.4); Node.js 22.23.5 (node:22-alpine por digest, sha256:1314fb30ec37592d5845e5a160d522c0e680972aa534549940b8d73bde88481a, el de la costura EJ-N4.21); Leaflet 1.9.4; Playwright 1.62.1 con Chromium 151.0.7922.34 (mcr.microsoft.com/playwright:v1.62.1-noble, sha256:dcc5531e97840b9b5e794f2814476b21571c5124a3fca2267d73041f56e7580e); Docker Engine 29.10.1 y Docker Compose v5.8.1 (2026-12-09). QGIS de escritorio con pantalla: SIN VERIFICAR (los pasos de escritorio van descritos; lo corrido es el guion PyQGIS sin pantalla)"
traces: [U-N9.1, U-N9.2, U-N9.3, U-N9.4, U-N9.5,
         T-N9.1.1, T-N9.1.2, T-N9.1.3,
         T-N9.2.1, T-N9.2.2, T-N9.2.3, T-N9.2.4, T-N9.2.5,
         T-N9.3.1, T-N9.3.2, T-N9.3.3, T-N9.3.4, T-N9.3.5,
         T-N9.4.1, T-N9.4.2, T-N9.4.3, T-N9.4.4, T-N9.4.5, T-N9.4.6, T-N9.4.7,
         T-N9.5.1, T-N9.5.2, T-N9.5.3,
         EJ-N9.1, EJ-N9.2, EJ-N9.3, EJ-N9.4, EJ-N9.5, EJ-N9.6, EJ-N9.7, EJ-N9.8, EJ-N9.9, EJ-N9.10,
         EJ-N9.I]
related: [Guias/01-Arquitectura-NET-Clean/, Guias/02-Pruebas/, Guias/Complemento-Entorno-Contenedores-Git-CI/, Guias/07-Aplicaciones-Moviles-UICascaron/, Ejemplos/Complementos/Mapas/, Integracion/ID-3-Tramo-En-El-Mapa/]
guia: complemento-mapas
nucleos: [N9]
escenarios: [E1, E2, E3, E5, E6, E7]
---

# Complemento · Mapas y GIS: la geometría del tramo, QGIS, PostGIS y el mapa del panel

<a id="indice"></a>
## Índice

- [U-N9.1 Mapas, APIs de mapas y GIS](#u-n9-1)
  - [T-N9.1.1 API de mapas](#t-n9-1-1)
  - [T-N9.1.2 GIS / SIG](#t-n9-1-2)
  - [T-N9.1.3 Piezas en el esquema de capas](#t-n9-1-3)
- [U-N9.2 Geometría, progresiva, SRC, KML/KMZ](#u-n9-2)
  - [T-N9.2.1 Geometría y tipo por capa](#t-n9-2-1)
  - [T-N9.2.2 Progresiva frente a geometría](#t-n9-2-2)
  - [T-N9.2.3 SRC](#t-n9-2-3)
  - [T-N9.2.4 KML y KMZ](#t-n9-2-4)
  - [T-N9.2.5 Leer el KMZ desde código](#t-n9-2-5)
- [U-N9.3 PostGIS y QGIS por los datos](#u-n9-3)
  - [T-N9.3.1 Integración por datos](#t-n9-3-1)
  - [T-N9.3.2 Cuentas y permisos](#t-n9-3-2)
  - [T-N9.3.5 Google Earth → KMZ → QGIS](#t-n9-3-5)
  - [T-N9.3.3 Capa publicada](#t-n9-3-3)
  - [T-N9.3.4 Reglas espaciales en la base](#t-n9-3-4)
- [U-N9.4 Leaflet con OSM en el panel](#u-n9-4)
  - [T-N9.4.1 Leaflet y fondo OSM](#t-n9-4-1)
  - [T-N9.4.6 Condiciones de uso del fondo](#t-n9-4-6)
  - [T-N9.4.7 De la capa en C# a la librería](#t-n9-4-7)
  - [T-N9.4.2 Capa GeoJSON y control de tipos](#t-n9-4-2)
  - [T-N9.4.4 Coloreo por un dato](#t-n9-4-4)
  - [T-N9.4.3 Mapa como componente aislado](#t-n9-4-3)
  - [T-N9.4.5 Leaflet frente a MapLibre](#t-n9-4-5)
- [U-N9.5 Mapa en el campo y proximidad](#u-n9-5)
  - [T-N9.5.1 Teselas sin conexión](#t-n9-5-1)
  - [T-N9.5.2 Leaflet en el contenido y el descarte de ArcGIS](#t-n9-5-2)
  - [T-N9.5.3 Proximidad](#t-n9-5-3)

<a id="lamina"></a>
## La lámina de la guía

![LG-MAP](LG-MAP-pantalla.png)

Reúne **los 5 capítulos y los 23 temas** de la guía, con el lenguaje del mapa-simple, en una sola hoja que se lee de arriba abajo.

Archivos: [LG-MAP-pantalla.png](LG-MAP-pantalla.png) (pantalla), [LG-MAP.png](LG-MAP.png) (impresión), [LG-MAP.svg](LG-MAP.svg) y su definición, [LG-MAP.def.json](LG-MAP.def.json). Toda corrección va en la definición; el generador está en [`tools/laminas/`](../../tools/laminas/).

<a id="u-n9-1"></a>
## U-N9.1 Mapas, APIs de mapas y GIS

Marca PPS: esencial (relevamiento con geometría)

**Qué es.** En el proyecto hay varias piezas que «tienen que ver con mapas»: una biblioteca que dibuja en el navegador, un fondo de calles, una base de datos que guarda líneas, un programa de escritorio. No hacen lo mismo. Unas sólo **muestran** dónde está algo; otras **guardan, corrigen y analizan** lo que tiene ubicación. Esta unidad separa esas dos clases y ubica cada pieza del caso de estudio en su lugar, antes de escribir una línea de código.

**Para quién.** El practicante que trabaja sobre la ubicación del tramo: quien arma el mapa del panel, donde alguien de consulta ve los tramos (E1), y quien conecta QGIS a la base, donde el técnico corrige el dibujo de un tramo con su propia cuenta (E3). Sirve también a quien lee la guía 3, que toma este vocabulario en [T-N7.3.2](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-3-2), y a quien planifica el trabajo desde el problema (E7): es parte del incremento I0, el que va del problema a la lista de tareas, sin código (marco de referencia, [§5](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)). Los escenarios E1 a E7 y los contextos C1 a C5 que usan las secciones son los del marco ([§2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)); C2 es el cliente, web o teléfono sin conexión; C3, el alcance (el compromiso o los Bloques del Plan, que el marco define en [§9](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario)); C5, el estado de carga del dato (datos parciales).

**Qué deja.** Clasificar cada pieza del proyecto como API de mapas, GIS o ninguna de las dos, y justificar cada clase con la necesidad que cubre, en una tabla. Se comprueba con el punto 1 de la definición de terminado del Plan de Trabajo de la PPS, «criterios de aceptación demostrados ante un compañero»: la tabla se defiende ante un compañero y se compara con EJ-N9.1.

**Qué hay que saber antes.** El glosario del caso: tramo, ruta y progresiva (marco de referencia, [§9](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario), «Tramo»). Nada técnico. Para correr las búsquedas de EJ-N9.1 hace falta una copia del repositorio de guías y una terminal: clonar se aprende en [U-N6.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-1), y abrir una terminal se da por sabido (ninguna unidad del temario lo enseña).

**Marcas de los ejemplos.** E: existe en un repositorio público, citado con ruta y revisión. E\*: existía sin salida; este complemento la capturó en su `SALIDA.md`. Er: sólo en el repositorio remoto, en el commit indicado. AC: construido para este complemento, con carpeta en `Ejemplos/` y `SALIDA.md`. Ext: externo, con su URL. **Marca PPS:** cuánto usa la práctica el tema: esencial, complementario, opcional o sin fuente en el Plan.

**Ejemplo base.** EJ-N9.1 atraviesa las tres secciones. Se presenta aquí una vez, y cada sección usa sus filas.

**EJ-N9.1 (AC, construido, con `SALIDA.md`).** Demuestra la clasificación de las siete piezas del proyecto (Leaflet, el fondo de OpenStreetMap, el componente de mapa del panel, la API .NET, NetTopologySuite, PostgreSQL con PostGIS y QGIS) como API de mapas, GIS o ninguna, con la necesidad que cubre cada una, la capa del esquema donde va y el archivo de la solución donde ya está. Es un ejemplo sin código: una tabla en `Piezas.md`, y lo que la comprueba son ocho búsquedas de texto sobre el repositorio, que confirman la columna «Dónde está en esta solución». Precondiciones: una copia del repositorio de guías, bash y git; nada se compila ni se corre en contenedores. Resultado esperado: las ocho búsquedas dan lo que dice la tabla; la que busca el fondo de calles en EJ-N4.21 termina con código de salida 1, «no encontré nada», y la que busca QGIS en los proyectos de código encuentra un solo archivo, que no es una dependencia. Dónde: `Ejemplos/Complementos/Mapas/EJ-N9.1-Piezas/` del repositorio de guías (`README.md`, `Piezas.md`, `SALIDA.md`); las búsquedas se corrieron sobre la revisión `fa24733`, la que trae EJ-N9.1, el 2026-12-09.

Cómo se usa (`README.md` del ejemplo): leé la tabla de `Piezas.md` tapando las columnas «Clase» y «Por qué», clasificá cada pieza vos, compará, y defendé tu tabla ante un compañero. Después corré las búsquedas de `SALIDA.md` desde la raíz del repositorio.

**Temas.** [T-N9.1.1 API de mapas](#t-n9-1-1) · [T-N9.1.2 GIS / SIG](#t-n9-1-2) · [T-N9.1.3 Piezas en el esquema de capas](#t-n9-1-3)

<a id="t-n9-1-1"></a>
### T-N9.1.1 API de mapas

Marca PPS: esencial (relevamiento con geometría) · Escenarios: E1, E7 · Ejemplos: EJ-N9.1 (AC, ver [U-N9.1](#u-n9-1), «Ejemplo base»)

#### 1. Resumen ejecutivo

**Qué se aprende.** A reconocer cuándo una pieza del proyecto sólo muestra dónde está algo sobre un fondo de calles, y a separar lo que hace el proveedor del mapa de lo que hace el sistema propio.

**Qué se necesita.** El glosario del caso y, si querés ver la biblioteca, un navegador.

El panel del caso tiene que mostrar los tramos sobre un mapa: quien consulta quiere ver dónde está el tramo `RN99990020` (valor ILUSTRATIVO del caso), no leer sus coordenadas. Dibujar un mapa desde cero (las calles, el zoom, el arrastre) es un trabajo enorme, y no es lo que el caso tiene que construir. Para eso existen las APIs de mapas: bibliotecas y servicios que ponen un mapa interactivo en la aplicación y dibujan encima lo que se les pasa. Esta sección define esa clase de pieza, con su fondo de calles y con el uso que le da el organismo, el visualizador. La sección siguiente define la otra clase, el GIS, que es justo lo que una API de mapas no hace.

#### 2. Definición

**¿Qué uso para dibujar los tramos sobre un fondo de calles en el navegador?**

**Respuesta: una API de mapas, una biblioteca o un servicio que pone un mapa interactivo en la aplicación y dibuja sobre él, sin que el proyecto construya la cartografía.**

API (*Application Programming Interface*) es la parte de un programa que otro programa usa para pedirle algo; acá, las funciones que el panel llama para crear el mapa y agregarle líneas. Resuelve mostrar dónde está algo: un punto, una línea, un área, con zoom y arrastre. En el proyecto la API de mapas es **Leaflet**, una biblioteca de JavaScript (código que corre en el navegador) que el Plan de Trabajo de la PPS elige: «Leaflet con fondo OpenStreetMap». Su página la presenta así: «Leaflet is the leading open-source JavaScript library for building powerful interactive maps» (leafletjs.com). La versión que fija el repositorio de guías es la 1.9.4, la última de la serie 1.x: «Leaflet 1.9.4 is the last 1.x release» (Leaflet, *Install*). **Qué no es:** un GIS. Leaflet no guarda los tramos, no los mide ni los cruza con otras capas: dibuja lo que se le pasa y lo olvida cuando se cierra la página. Tampoco sabe si un tramo está vigente o dado de baja: eso lo decide quien le pasa los datos ([T-N9.1.2](#t-n9-1-2)).

**¿De dónde salen las calles que se ven debajo de los tramos?**

**Respuesta: de un servicio de teselas, el proveedor del fondo, que entrega el mapa de calles ya dibujado en recortes cuadrados.**

Una **tesela** es cada recorte cuadrado de imagen con que se arma el fondo; cómo las pide y las ubica Leaflet se ve en [T-N9.4.1](#t-n9-4-1). Su clase es API de mapas (el servicio del fondo); en la tabla de EJ-N9.1 figura como «Servicio de mapas». Resuelve que quien mira reconozca dónde está el tramo, por las rutas, los pueblos y los ríos que lo rodean. En el proyecto el fondo es el de OpenStreetMap, que el glosario del Plan define como «Cartografía libre usada como mapa de fondo, con atribución y dentro de su política de uso». **Qué no es:** un dato del proyecto. El fondo no está en la base del caso, no se edita y no se elige tramo por tramo; y no se usa sin condiciones: la atribución visible y la política de uso del servidor público se tratan en [T-N9.4.6](#t-n9-4-6), y por qué ese servidor no sirve sin señal, en [T-N9.5.1](#t-n9-5-1).

**¿Qué le pide el organismo al mapa de su panel?**

**Respuesta: un visualizador rápido, un mapa web liviano de consulta, sin análisis ni edición.**

Es el uso que el proyecto le da a la API de mapas: el glosario del Plan llama «Visualizador rápido» al «mapa web liviano de consulta, sobre OpenStreetMap; sin análisis ni edición». Resuelve la consulta de E1: ver los tramos, ocultar o mostrar un tipo, sin poder cambiar nada. En la solución, el visualizador es un **componente** del panel (una pieza de interfaz reutilizable de Blazor, el marco de la guía 1), `MapaTramo`, que aloja a Leaflet y le pasa los tramos; cómo cruza el dato de C# a JavaScript es de [U-N4.10](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-10). **Qué no es:** el lugar donde se corrige un tramo. Quien quiera cambiar la línea de un tramo no lo hace en el visualizador, sino en el GIS de escritorio ([T-N9.1.2](#t-n9-1-2)). Tampoco es una API de mapas: es la aplicación que usa una.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E1 | Quien consulta (nivel 1) ve los tramos sobre el fondo de calles en el visualizador del panel, y no puede cambiarlos | C3: el compromiso es el incremento «sin datos espaciales»; el mapa entra con el Bloque 1 (I6). C5: un tramo sin geometría no aparece en el mapa, y eso no prueba que el mapa falle |
| E2 | Un bacheo se ubica sobre su tramo; mostrarlo en el mapa es la misma clase de pieza | C3: igual que E1; el mapa es del Bloque 1, y el control para mostrar u ocultar cada tipo, del Bloque 2 |
| E3 | Ninguna pieza de este tema edita: el técnico corrige en QGIS ([T-N9.1.2](#t-n9-1-2)) | — |
| E4 | No aplica: levantar el sistema desde cero no depende de la clase de las piezas | — |
| E5 | El mapa en el camino usa la misma clase de pieza, Leaflet, pero el fondo tiene que salir de teselas propias ([U-N9.5](#u-n9-5)) | C2: la web Blazor Server no funciona sin conexión; en el teléfono sin señal, el fondo tiene que estar en el aparato |
| E6 | No aplica: agrupar observaciones cercanas es análisis, y el análisis es del GIS ([T-N9.1.2](#t-n9-1-2), [T-N9.5.3](#t-n9-5-3)) | — |
| E7 | Saber que el mapa es una API de mapas evita planificar «construir un mapa»: la tarea es integrar Leaflet y su fondo | — |

#### 4. Ejemplos concretos

**EJ-N9.1, las filas de la API de mapas.** De la tabla de `Piezas.md` (entera en [T-N9.1.3](#t-n9-1-3)), las tres piezas de este tema:

| Pieza | Clase | Por qué: la necesidad que cubre |
| --- | --- | --- |
| Leaflet 1.9.4 (biblioteca de JavaScript) | API de mapas, del lado del navegador | Mostrar dónde está un tramo, sin escribir el dibujo de un mapa |
| Teselas de OpenStreetMap (el fondo de calles) | Servicio de mapas (el proveedor del fondo) | Que quien mira reconozca dónde está el tramo |
| El componente de mapa del panel (`MapaTramo`, en Blazor) | Ninguna: es la aplicación que usa la API de mapas | Es el «visualizador rápido» que pide el organismo: un mapa de consulta, «sin análisis ni edición» |

Lo que comprueba esas filas en la solución son las búsquedas 2 a 4 de `SALIDA.md`. Desde la raíz del repositorio de guías:

```text
$ grep -n "\"leaflet\"" Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/package.json ; echo "rc=$?"
15:    "leaflet": "1.9.4"
rc=0

$ grep -n "L.tileLayer\|tileLayer(" Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/src/*.ts ; echo "rc=$?"
rc=1

$ grep -rln "tile.openstreetmap.org" Ejemplos --include=*.ts --include=*.js --include=*.razor --include=*.cs --include=*.html --exclude-dir=node_modules --exclude-dir=bin --exclude-dir=obj ; echo "rc=$?"
Ejemplos/Complementos/Mapas/EJ-N9.8-Mapa-Sin-Conexion/src/contenido/index.html
Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa/anfitrion/index.html
rc=0
```

`rc` es el código de salida de `grep`, que imprime el `echo "rc=$?"` del final de cada orden: 0 quiere decir que encontró algo y 1, que no. La primera búsqueda muestra que Leaflet ya es una dependencia del proyecto del mapa, con la versión fija. La segunda da `rc=1` a propósito: el mapa de EJ-N4.21 todavía dibuja sin fondo. La tercera busca sólo en el código (`--include`) quién nombra el servidor público de OpenStreetMap, y encuentra dos páginas del complemento y ninguna de la guía 1: la de EJ-N9.6 ([U-N9.4](#u-n9-4)), que lo usa de fondo cuando se le pide con `?fondo=osm`, y la de EJ-N9.8 ([U-N9.5](#u-n9-5)), que lo usa sólo en su falla provocada. Sin el `--include`, la búsqueda encuentra también los textos que la citan, como la propia `SALIDA.md`. Ninguna prueba que el fondo esté bien puesto: el fondo, con su atribución visible, lo monta EJ-N9.6. La salida completa está en `SALIDA.md`, §3.

#### 5. Preguntas guía

- ¿Qué hace el proveedor del mapa y qué hace el sistema propio cuando quien consulta abre el tramo `RN99990020` en el panel?
  *Pista:* parte 2, el segundo y la tercera pregunta, y la fila «La API .NET» de la tabla entera, en la parte 4 de [T-N9.1.3](#t-n9-1-3).
- Un compañero escribe en su tabla: «Leaflet guarda los tramos del organismo». ¿Qué le corregís, y qué pieza hace lo que él cree?
  *Pista:* parte 2, el «qué no es» de la primera pregunta, y la primera pregunta de [T-N9.1.2](#t-n9-1-2).
- ¿Qué muestra hoy el mapa de EJ-N4.21 debajo de los tramos, y qué búsqueda te lo dice sin abrir el navegador?
  *Pista:* parte 4, la segunda y la tercera búsqueda, y el párrafo que las lee.
- ¿Cuándo no alcanza una API de mapas?
  *Pista:* parte 3, fila E6, y la primera pregunta de la parte 2 de [T-N9.1.2](#t-n9-1-2).
- ¿Cuándo no aplica? Cuando lo que hay que responder no necesita ver la ubicación. Una lista de los tramos de una ruta ordenados por progresiva se lee en una tabla, sin mapa.
  *Pista:* el glosario del caso, marco de referencia, [§9](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario), «Tramo» y «Geometría frente a progresiva».

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Leaflet es el mapa del proyecto, donde están los tramos.» | «Leaflet es la API de mapas del panel: dibuja los tramos que le pasa el componente sobre el fondo de OpenStreetMap. Los tramos están en la base.» |
| «Construimos un mapa.» | «Integramos Leaflet 1.9.4 en el componente del panel, con el fondo de OpenStreetMap y su atribución.» |

**Antipatrones.** Llamar «mapa» a todo lo que tiene ubicación, sin decir si muestra o gestiona. Poner en la tabla una biblioteca sin versión. Tratar el fondo de calles como un dato propio que se puede usar sin condiciones. Escribir en el visualizador una función de edición.

**Puntos clave.**
- Una API de mapas muestra; no guarda ni analiza.
- El fondo de calles es de un proveedor externo, con sus condiciones de uso.
- El visualizador del panel es la aplicación que usa la API de mapas: consulta, sin análisis ni edición.

#### 7. Anexo

**Las columnas de la tabla que completa este tema.** La tabla entera, con todas sus columnas, se comenta en [T-N9.1.3](#t-n9-1-3); la columna «Qué no es», en [T-N9.1.2](#t-n9-1-2).

| Columna | Pregunta que la completa | En la fila de Leaflet |
| --- | --- | --- |
| Pieza | ¿Cómo se llama, con qué versión, y qué clase de software es (biblioteca, servicio, programa, base)? | Leaflet 1.9.4 (biblioteca de JavaScript) |
| Qué hace en el proyecto | ¿Qué hace esta pieza en el caso, en una frase con un verbo? | Dibuja cada tramo como una línea sobre el mapa del panel |
| Clase | ¿Muestra (API de mapas), gestiona y analiza (GIS), o ninguna de las dos? | API de mapas, del lado del navegador |
| Por qué | ¿Qué necesidad del proyecto quedaría sin cubrir si la pieza no estuviera? | Mostrar dónde está un tramo, sin escribir el dibujo de un mapa |

**Lista de verificación para una fila de API de mapas.**
- [ ] La pieza muestra algo sobre un fondo cartográfico y no guarda datos propios.
- [ ] Tiene versión fija.
- [ ] Si trae un fondo, la fila nombra su proveedor y remite a sus condiciones de uso.
- [ ] El «por qué» es una necesidad del caso, no una cualidad de la pieza («es liviana», «es popular»).

**Fuentes.** Leaflet, página principal, [leafletjs.com](https://leafletjs.com/), y *Install*, [leafletjs.com/install.html](https://leafletjs.com/install.html), consultadas el 2026-12-09. Repositorio de guías: `Ejemplos/Complementos/Mapas/EJ-N9.1-Piezas/` (`Piezas.md` y `SALIDA.md`, búsquedas 2 a 4) y `Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/package.json`; búsquedas sobre la revisión `aa7a889`.

<a id="t-n9-1-2"></a>
### T-N9.1.2 GIS / SIG

Marca PPS: esencial (relevamiento con geometría) · Escenarios: E3, E1 · Ejemplos: EJ-N9.1 (AC, ver [U-N9.1](#u-n9-1), «Ejemplo base»)

#### 1. Resumen ejecutivo

**Qué se aprende.** A reconocer cuándo una pieza guarda, corrige y analiza información con ubicación, y a distinguir en el proyecto sus dos partes: la base de datos espacial y el programa de escritorio.

**Qué se necesita.** Haber leído [T-N9.1.1](#t-n9-1-1), porque el vecino de este tema es el visualizador.

El organismo no sólo quiere ver sus tramos: quiere corregir el dibujo de uno cuando está mal, saber cuánto mide y cruzar su red con otra información que tiene ubicación, como las escuelas de un departamento, una de las capas que nombra el Plan de Trabajo de la PPS. Nada de eso lo hace una API de mapas. Lo hace un GIS, o SIG en español: un sistema de información geográfica. En el proyecto el GIS tiene dos partes: PostgreSQL con PostGIS, la base que guarda y mide, y QGIS, el programa con que el técnico corrige y el organismo analiza. Esta sección define las dos y su diferencia con el visualizador.

#### 2. Definición

**¿Con qué cruzo la red con las escuelas de un departamento?**

**Respuesta: con un GIS (en español, SIG, sistema de información geográfica), un sistema que guarda información con ubicación y permite gestionarla, relacionarla y analizarla.**

Resuelve las preguntas que dependen de dónde está cada cosa respecto de otra: qué tramos pasan a menos de cierta distancia de una escuela, cuántos kilómetros de ruta hay en un departamento. El manual de QGIS lo define así: «A GIS is a system of computer hardware, computer software and geographical data», y agrega: «GIS is more than just software, it refers to all aspects of managing and using digital geographical data» (QGIS, *A Gentle Introduction to GIS*, «Introducing GIS»). En el proyecto, el sistema no construye análisis: los hace el organismo en su GIS. El Plan espera que pueda «hacer análisis más complejos con otros datos» desde QGIS, y su prueba de aceptación sólo comprueba que el cruce sea posible, el «cruce por ubicación con una capa externa»: «Las cláusulas comprueban que el acceso y el cruce son posibles; el análisis lo hace el organismo». Una **capa** es un conjunto de elementos del mismo tipo con su ubicación, como «los tramos» o «las escuelas»; qué tipo de geometría lleva cada capa se trata en [T-N9.2.1](#t-n9-2-1). **Qué no es:** el visualizador. El mapa del panel muestra los tramos «sin análisis ni edición» ([T-N9.1.1](#t-n9-1-1)): puede pintarlos sobre el fondo, pero no responde cuáles quedan cerca de una escuela.

**¿Dónde queda guardada la línea de un tramo de modo que se pueda medir y cruzar?**

**Respuesta: en una base de datos espacial, que en el proyecto es PostgreSQL con su extensión PostGIS.**

Una **extensión** es un agregado que suma tipos y funciones a la base sin cambiarla. PostGIS se presenta como «the open-source spatial extension for PostgreSQL», para «Store, index, query, and analyze geometry, geography, and raster data with SQL» (postgis.net). Resuelve que la línea del tramo quede guardada una sola vez, en una columna de tipo geometría, y que la base la mida y la cruce con otras capas con una consulta SQL (el lenguaje con que se le pide algo a una base de datos relacional). Los ejemplos de las guías usan la imagen `postgis/postgis:18-3.7`, con etiqueta fija. Cómo se declara la columna en el código es de [T-N2.2.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-3); cómo se levanta la base en un contenedor, de [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2). **Qué no es:** un mapa; PostGIS no le muestra nada a nadie. Tampoco es **NetTopologySuite**, la biblioteca de geometría de .NET que da a C# el tipo `LineString` (una línea hecha de puntos) y, con su traductor para Npgsql, el conector de .NET con PostgreSQL, lleva esa línea a la columna: la biblioteca no guarda nada por su cuenta, y la clasificación la deja como «ninguna».

**¿Con qué programa corrige un técnico el dibujo de un tramo, sin programar?**

**Respuesta: con un GIS de escritorio, que en el proyecto es QGIS, conectado directamente a la base.**

Resuelve E3: el técnico abre la tabla de tramos como una capa, mueve los puntos de la línea y guarda, sin escribir código. El glosario del Plan define QGIS como el «SIG libre (GPL)» con que «los técnicos crean y corrigen la geometría» y «el organismo consulta y analiza la base»; la tabla de decisiones del Plan lo integra «por los datos, no por código (no depende de su versión)». La versión que fija este complemento es QGIS 3.44.16, la LTR (*Long Term Release*, la versión de soporte extendido): «Currently available binaries: LTR 3.44.16 and Latest 4.4.0» (QGIS, *Roadmap*). **Qué no es:** una pieza del código del proyecto. Ningún proyecto de la solución depende de QGIS: se conecta a la base con la cuenta individual de cada técnico y escribe sin pasar por la API. Por eso las reglas del dato tienen que vivir en la base, y no sólo en la aplicación ([T-N9.3.4](#t-n9-3-4)). Conectarlo y editar con autor y fecha es de [U-N9.3](#u-n9-3).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E1 | La base espacial guarda la línea del tramo que el visualizador muestra; quien consulta no la cambia | C3: el compromiso va «sin datos espaciales»; la geometría del tramo entra con el Bloque 1 (I6). C5: un tramo cargado sin línea es un dato parcial, el «tramo incompleto» de I7 |
| E2 | El bacheo cuelga de un tramo; si lleva ubicación propia, la guarda la misma base | — |
| E3 | Es el escenario del tema: el técnico corrige la línea en QGIS, con su cuenta, sobre PostGIS | C3: las cuentas de técnico y de consulta son de los Bloques del Plan; se conectan en [U-N9.3](#u-n9-3) |
| E4 | PostGIS es la imagen de la base que se levanta desde cero ([U-N6.5](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5)); QGIS es un programa de escritorio que se conecta después ([U-N9.3](#u-n9-3)) | — |
| E5 | No aplica: la captura en el camino es de la guía 7; este tema no la toca | — |
| E6 | Agrupar observaciones cercanas es un análisis por proximidad, trabajo de la base espacial ([T-N9.5.3](#t-n9-5-3)) | C3: es de la extensión opcional `X` |
| E7 | Saber que el GIS son dos piezas que ya existen evita planificar «hacer un GIS»: las tareas son declarar la columna, levantar la base y conectar QGIS | — |

#### 4. Ejemplos concretos

**EJ-N9.1, las filas del GIS.** De la tabla de `Piezas.md` (entera en [T-N9.1.3](#t-n9-1-3)):

| Pieza | Clase | Por qué: la necesidad que cubre |
| --- | --- | --- |
| NetTopologySuite 2.6.0 y su traductor para Npgsql 10.0.3 (paquetes NuGet, las bibliotecas de .NET que se bajan por nombre y versión) | Ninguna: son una biblioteca de geometría | Que el código de C# tenga un tipo para la geometría |
| PostgreSQL con PostGIS (imagen `postgis/postgis:18-3.7`) | GIS: la base de datos espacial | Que la geometría quede guardada una sola vez y que la base la mida y la cruce |
| QGIS 3.44.16 LTR (programa de escritorio) | GIS: el de escritorio | Corregir un dibujo sin programar, y cruzar la red con una capa externa |

Lo comprueban las búsquedas 5 a 9 de `SALIDA.md`, desde la raíz del repositorio de guías. Las tres que importan para la clase:

```text
$ grep -n "NetTopologySuite" Directory.Packages.props | grep PackageVersion ; echo "rc=$?"
22:    <PackageVersion Include="Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite" Version="10.0.3" />
46:    <PackageVersion Include="NetTopologySuite" Version="2.6.0" />
rc=0

$ grep -n "tramos_qgis" Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/db/esquema.sql ; echo "rc=$?"
82:  IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'tramos_qgis') THEN
83:    CREATE ROLE tramos_qgis NOLOGIN;
87:GRANT SELECT ON "Zonas", "Rutas" TO tramos_aplicacion, tramos_qgis;
88:GRANT SELECT, INSERT, UPDATE ON "Tramos" TO tramos_aplicacion, tramos_qgis;
rc=0

$ grep -rli "qgis" Ejemplos --include=*.csproj --include=package.json --exclude-dir=node_modules ; echo "rc=$?"
Ejemplos/Complementos/Mapas/EJ-N9.10-Leer-KMZ/tests/EJ-N9.10.LeerKmz.Tests/EJ-N9.10.LeerKmz.Tests.csproj
rc=0
```

La primera muestra que NetTopologySuite es un paquete del código, con versión fija: una biblioteca, no un sistema. La segunda, que la base ya prevé un rol propio para QGIS, `tramos_qgis`, con lectura de zonas y rutas y escritura sobre la tabla de tramos. Ese permiso es por tabla: qué puede cambiar cada cuenta dentro del tramo lo fijan las cuentas por vía de [T-N2.2.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2) (la de la aplicación no escribe la geometría) y el permiso por columna de [T-N9.3.2](#t-n9-3-2). El esquema de EJ-N5.8 no tiene columna `Geometria`; la suma EJ-N9.4, y en el mismo archivo, `db/geometria-y-permisos.sql`, cambia el `UPDATE` sobre la tabla entera por permisos de columna: `tramos_aplicacion` puede modificar todas las columnas del tramo menos `Geometria`. Su `SALIDA.md` lo muestra: en la tabla «qué puede cada cuenta» (paso 2), `UPDATE` de `Geometria` da `f` para `tramos_app`, y el `UPDATE` de la línea con esa cuenta sale con `permission denied for table Tramos` y `SQLSTATE: 42501` (paso 6). Es un rol `NOLOGIN`: nadie entra con él; reúne los permisos que reciben las cuentas individuales de los técnicos, que son sus miembros ([U-N9.3](#u-n9-3)). QGIS entra por la base. La tercera encuentra un solo archivo, y no es una dependencia: el proyecto de pruebas de EJ-N9.10 copia el KMZ de la carpeta de EJ-N9.3, que lleva «QGIS» en el nombre (`<None Include="..\..\..\EJ-N9.3-KMZ-En-QGIS\src\red-sintetica.kmz" …`). Ningún `PackageReference` ni dependencia de `package.json` nombra a QGIS: eso es lo que significa «integrado por los datos, no por código». Las búsquedas 6 y 7, en `SALIDA.md` §3, ubican el tipo `LineString` en `Tramo.cs` de EJ-N2.10 y la imagen `postgis/postgis:18-3.7` en once líneas de diez archivos, uno por ejemplo, en esa revisión. Con otro commit, los números de línea pueden cambiar; lo que la búsqueda de QGIS no tiene que encontrar es una dependencia.

#### 5. Preguntas guía

- ¿Qué comprueba la prueba de aceptación del Plan de Trabajo de la PPS sobre el análisis, y quién hace el análisis?
  *Pista:* parte 2, la primera pregunta, y la parte 2 de [T-N9.1.3](#t-n9-1-3), la segunda pregunta.
- Un compañero clasifica PostGIS como «el mapa del proyecto». ¿Qué le contestás, en dos frases, con la necesidad que cubre?
  *Pista:* parte 2, la segunda pregunta y su «qué no es»; la parte 6.
- ¿Por qué el rol `tramos_qgis` está en el esquema de la base y no en un archivo de configuración de la API, y quién entra con él?
  *Pista:* parte 2, la tercera pregunta, y la segunda búsqueda de la parte 4 con el párrafo que la lee.
- ¿Cuándo no hace falta abrir el GIS para responder una consulta?
  *Pista:* parte 2 de [T-N9.1.1](#t-n9-1-1), la tercera pregunta (el visualizador), y la fila E1 de la parte 3.
- ¿Cuándo no aplica? Cuando no hay nada que guardar, corregir ni cruzar por ubicación: ver dónde queda un tramo es trabajo del visualizador, y no justifica abrir QGIS.
  *Pista:* parte 3 de [T-N9.1.1](#t-n9-1-1), fila E1.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «QGIS es un mapa.» | «QGIS es el GIS de escritorio del organismo: con él se corrige y se analiza la geometría guardada en PostGIS. El visualizador del panel sólo la muestra, sin editarla.» |
| «PostGIS es una librería de mapas.» | «PostGIS es la extensión espacial de PostgreSQL: guarda la línea del tramo y la mide y la cruza con SQL. No muestra nada.» |

**Antipatrones.** Clasificar NetTopologySuite como GIS porque «tiene geometrías». Agregar una dependencia de QGIS a un proyecto de código. Dar por hecho que, porque el panel muestra los tramos, también los puede corregir. Hablar de «el GIS» como si fuera un solo programa.

**Puntos clave.**
- Un GIS guarda, gestiona, relaciona y analiza información con ubicación; una API de mapas sólo la muestra.
- En el proyecto, el GIS son dos piezas: PostGIS, la base que guarda y mide, y QGIS, el programa que corrige y analiza.
- QGIS entra por la base, con las cuentas de los técnicos, y no por el código.

#### 7. Anexo

**La columna que completa este tema.** Las columnas «Pieza», «Qué hace», «Clase» y «Por qué» se comentan en [T-N9.1.1](#t-n9-1-1); «Capa del esquema» y «Dónde está», en [T-N9.1.3](#t-n9-1-3).

| Columna | Pregunta que la completa | En la fila de QGIS |
| --- | --- | --- |
| Qué no es | ¿Con qué otra pieza la confundiría un compañero, y qué hace esa otra que esta no hace? | No es «el mapa» del panel: el visualizador muestra y QGIS gestiona |

**Lista de verificación para una fila de GIS.**
- [ ] La pieza guarda, corrige o analiza información con ubicación, y la fila dice cuál de las tres.
- [ ] Si es una biblioteca que sólo representa geometrías en el código, va como «ninguna».
- [ ] La fila dice por dónde entra la pieza al sistema: por la base o por el código.
- [ ] El «qué no es» nombra al visualizador o a otra pieza concreta, no una idea general.

**Fuentes.** QGIS, *A Gentle Introduction to GIS*, «Introducing GIS», [docs.qgis.org/3.44](https://docs.qgis.org/3.44/en/docs/gentle_gis_introduction/introducing_gis.html), consultada el 2026-12-09. QGIS, *Roadmap*, [qgis.org/resources/roadmap](https://qgis.org/resources/roadmap/), consultada el 2026-12-09. PostGIS, página principal, [postgis.net](https://postgis.net/), consultada el 2026-12-09. Repositorio de guías: `Ejemplos/Complementos/Mapas/EJ-N9.1-Piezas/` (`SALIDA.md`, búsquedas 5 a 9), `Directory.Packages.props` y `Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/db/esquema.sql`; búsquedas sobre la revisión `e06c32b`.

<a id="t-n9-1-3"></a>
### T-N9.1.3 Piezas en el esquema de capas

Marca PPS: esencial (relevamiento con geometría) · Escenarios: E1, E3, E7 · Ejemplos: EJ-N9.1 (AC, ver [U-N9.1](#u-n9-1), «Ejemplo base»)

#### 1. Resumen ejecutivo

**Qué se aprende.** A ubicar cada pieza del proyecto en un esquema de dos caminos, el del mapa y el de los datos propios, y a decir qué parte de un esquema general el proyecto no usa y por qué.

**Qué se necesita.** Las dos secciones anteriores: [T-N9.1.1](#t-n9-1-1) y [T-N9.1.2](#t-n9-1-2).

Con las dos clases definidas, falta ver cómo se conectan las piezas. Una aplicación con mapa suele tener dos caminos: por uno pide el mapa a un proveedor; por el otro pide sus propios datos a su backend (el programa del lado del servidor que atiende los pedidos), que los saca de una base espacial. Esta sección dibuja ese esquema con las piezas del caso, muestra dónde cuelga QGIS, que no pasa por la API, y deja afuera lo que el proyecto no necesita. El resultado es la tabla completa de EJ-N9.1, la que se defiende ante un compañero.

#### 2. Definición

**¿Qué pieza del proyecto cubre cada capa del esquema?**

**Respuesta: el esquema de capas del mapa, con dos caminos: la aplicación pide el mapa a la API de mapas y su fondo, y pide sus datos a la API propia, que los lee de la base espacial; QGIS se conecta a la base por su lado.**

Resuelve saber, ante cada pieza nueva, en qué camino va y con qué otra se habla. Instanciado al caso:

```mermaid
flowchart TD
    A["Panel web (Blazor) con el componente de mapa"]
    A -->|API de mapas| B["Leaflet 1.9.4"]
    B --> C["Teselas de OpenStreetMap: el fondo, con su atribución"]
    A -->|servicios propios| D["API .NET, con NetTopologySuite"]
    D --> E[("PostgreSQL con PostGIS")]
    Q["QGIS, el GIS de escritorio"] -->|por los datos, sin código| E
```

Las piezas salen de la tabla de decisiones del Plan de Trabajo de la PPS: la base, «PostgreSQL con PostGIS; QGIS abre las tablas directamente como capas»; el mapa, «Leaflet con fondo OpenStreetMap», «aislado en un componente»; el SIG de escritorio, «QGIS integrado por los datos, no por código». Los dos caminos son el patrón general de una aplicación con mapa, dibujado aquí con las piezas del caso. **Qué no es:** las capas de la arquitectura limpia. Las capas de Clean (Domain, Application, Infrastructure y la presentación) ordenan el código de la aplicación por regla de dependencia ([U-N1.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2)); este esquema ordena las piezas por lo que hacen con la ubicación, y la API .NET entera es una sola caja. Tampoco es una capa de GIS, el conjunto de elementos con ubicación de [T-N9.1.2](#t-n9-1-2): la palabra es la misma y el sentido, otro. Y no es el visor del sistema de referencia del dominio, el sistema web que las guías usan como contraste (marco de referencia, [§1](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-caso), «El sistema de referencia»): ese visor, hecho con Leaflet y el complemento `esri-leaflet`, pide sus capas a un servidor ArcGIS. Usa la misma clase de API de mapas, pero lee de un GIS comercial, y este proyecto no.

**¿Qué trae un esquema general de mapas que el proyecto no usa?**

**Respuesta: la geocodificación, el cálculo de recorridos y los análisis construidos dentro del sistema, porque el proyecto ubica por ruta, progresiva y geometría, y el análisis lo hace el organismo en QGIS.**

**Geocodificación** es pasar de una dirección postal a coordenadas, y al revés. **Cálculo de recorridos** (*routing*) es buscar el camino para ir de un punto a otro. Resuelve no planificar trabajo que el caso no pide. Un tramo no tiene dirección postal: se ubica por su ruta, su progresiva y su geometría (marco de referencia, [§9](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario), «Tramo» y «Geometría frente a progresiva»). El proyecto registra tramos y no guía a nadie por un camino. Y el sistema no construye análisis territoriales (densidades, coberturas, estadística): el Plan sólo comprueba que el cruce por ubicación con una capa externa sea posible, y el análisis, también el más avanzado, lo hace el organismo en QGIS ([T-N9.1.2](#t-n9-1-2)). **Qué no es:** un juicio sobre esas piezas, ni un límite al análisis del organismo. Son útiles en otros sistemas (un sistema de reclamos que recibe direcciones necesita geocodificar); en este caso no hay necesidad que las pida. Si el alcance cambia, la tabla cambia.

**¿Por qué el proyecto no usa la plataforma comercial que usan otros visores, ni el mapa de Google?**

**Respuesta: porque el Plan exige código abierto en todo, también en la librería de mapa, y porque, según el Plan, las condiciones de Google Maps no permiten usarlo junto a un mapa que no sea de Google.**

El Plan lo dice en su tabla de decisiones: código abierto «sin excepciones: lenguaje, marco de trabajo y librería de mapa». Y sobre Google: «No se usa Google Maps»; el motivo, sus condiciones de uso, se trata en [T-N9.4.6](#t-n9-4-6). Resuelve que la clasificación no dependa de un proveedor: cada pieza del proyecto es abierta, y el mapa queda «aislado en un componente para poder cambiar a, por ejemplo, MapLibre GL JS» ([T-N9.4.3](#t-n9-4-3), [T-N9.4.5](#t-n9-4-5)). **Qué no es:** una recomendación de proveedor, ni a favor ni en contra. ArcGIS y Google Maps no son malas piezas: no cumplen una condición que el Plan fija para este proyecto. Por qué se descarta ArcGIS en el mapa del teléfono se desarrolla en [T-N9.5.2](#t-n9-5-2).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E1 | El camino de la consulta: panel → API → base, para los datos; panel → Leaflet → teselas, para el fondo | C3: los dos caminos con geometría son del Bloque 1 (I6); en el compromiso, el panel consulta tramos sin mapa |
| E2 | El bacheo sigue el mismo camino de datos que el tramo | — |
| E3 | El camino de QGIS: directo a la base, sin pasar por la API; por eso la base tiene cuentas y reglas propias | C3: es de los Bloques del Plan |
| E4 | En la demostración desde cero se levantan la base y la API; el fondo de calles no se levanta, porque es del proveedor | — |
| E5 | El mismo esquema en el teléfono, con un cambio en el camino del fondo: teselas propias ([U-N9.5](#u-n9-5)) | C2: sin conexión, el camino al proveedor del fondo no existe |
| E6 | No aplica: el esquema no cambia en la revisión; el agrupamiento es análisis en la base ([T-N9.5.3](#t-n9-5-3)) | — |
| E7 | La tabla es una entrada de la planificación: cada pieza con su camino dice qué tarea integra y qué tarea construye | — |

#### 4. Ejemplos concretos

**EJ-N9.1, la tabla entera.** Es el artefacto del capítulo: el lector la escribe a mano y la defiende ante un compañero. La de `Piezas.md`, §1:

| Pieza | Qué hace en el proyecto | Clase | Por qué: la necesidad que cubre | Capa del esquema | Dónde está en esta solución | Qué no es |
| --- | --- | --- | --- | --- | --- | --- |
| **Leaflet 1.9.4** (biblioteca de JavaScript) | Dibuja cada tramo como una línea sobre el mapa del panel | API de mapas, del lado del navegador | Mostrar dónde está un tramo, sin escribir el dibujo de un mapa | Aplicación → servicios de mapas | `Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/package.json` (la dependencia); el mapa completo, en EJ-N9.6 | No guarda ni analiza. Tampoco sabe si un tramo está vigente: lo que dibuja se lo pasa el panel |
| **Teselas de OpenStreetMap** (el fondo de calles) | Pone las calles y los lugares debajo de los tramos | Servicio de mapas (el proveedor del fondo) | Que quien mira reconozca dónde está el tramo | Servicios de mapas | Todavía no: EJ-N4.21 dibuja sin fondo. El fondo entra en EJ-N9.6, con la atribución visible | No es una base del proyecto. Su servidor público tiene una política de uso: la tratan U-N9.4 y U-N9.5 |
| **El componente de mapa del panel** (`MapaTramo`, en Blazor) | Aloja a Leaflet en el panel y le pasa los tramos | Ninguna: es la aplicación que usa la API de mapas | Es el «visualizador rápido» que pide el organismo: un mapa de consulta, «sin análisis ni edición» | Aplicación | `Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/src/EJ-N4.21.Tramos.Mapa/MapaTramo.razor` | No edita geometrías: eso se hace en QGIS |
| **La API .NET** (ASP.NET Core, el marco de .NET para servicios web) | Expone los tramos, con su geometría, a quien los pide | Ninguna: es el backend del proyecto | Entregar sólo lo que el mapa debe ver (lo vigente) y aplicar las reglas del caso | Backend / API | La geometría del tramo, en `Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/src/EJ-N2.10.Tramos.Domain/Tramo.cs`; la capa que lee el mapa, en EJ-N9.5 | No dibuja ni analiza: entrega datos |
| **NetTopologySuite 2.6.0 y su traductor para Npgsql 10.0.3** (paquetes NuGet) | Representan la línea del tramo en C# (`LineString`) y la traducen a las columnas de PostGIS | Ninguna: son una biblioteca de geometría | Que el código de C# tenga un tipo para la geometría | Backend / API → base | `Directory.Packages.props` (raíz) y `Tramo.cs` de EJ-N2.10 | No son un GIS: no guardan nada por su cuenta |
| **PostgreSQL con PostGIS** (imagen `postgis/postgis:18-3.7`) | Guarda la geometría de cada tramo, la mide en metros y hace cumplir las reglas del dato | GIS: la base de datos espacial | Que la geometría quede guardada una sola vez y que la base la mida y la cruce | Base de datos espacial | `Ejemplos/Complementos/Entorno/EJ-N6.6/correr.sh` y `Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/compose.yaml`; la columna `geometry(LineString, 4326)`, en EJ-N2.10 | No muestra un mapa a nadie |
| **QGIS 3.44.16 LTR** (programa de escritorio) | El técnico crea y corrige la geometría de un tramo; el organismo consulta y analiza la base | GIS: el de escritorio | Corregir un dibujo sin programar, y cruzar la red con una capa externa | Análisis GIS | En ningún paquete: se conecta a la base y no al código. El rol del que son miembros las cuentas de los técnicos ya existe en `Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/db/esquema.sql` (`tramos_qgis`). Sus ejemplos son EJ-N9.3 y EJ-N9.4 | No es «el mapa» del panel: el visualizador muestra y QGIS gestiona |

`Piezas.md` trae además el esquema de la parte 2, la tabla de lo que no entra (geocodificación, cálculo de recorridos, análisis territoriales construidos en el sistema y una base espacial de otra marca, cada una con su motivo) y el criterio para defender la tabla. La columna «Dónde está» es la que comprueba `SALIDA.md`: sus ocho búsquedas, con las órdenes completas y su salida, coinciden con la tabla. La 7 ubica la imagen de la base:

```text
$ grep -rn "postgis/postgis:" Ejemplos --include=*.sh --include=*.yaml ; echo "rc=$?"
Ejemplos/01-Clean/EJ-N2.12-Volcado-Y-Restauracion/comun.sh:1:# comun.sh: lo cargan los otros guiones, que corren dentro de un contenedor postgis/postgis:18-3.7.
Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/compose.yaml:15:    image: postgis/postgis:18-3.7          # etiqueta fija, nunca latest; la misma de la base del sistema
Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/compose.yaml:8:    image: postgis/postgis:18-3.7
Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/compose.yaml:32:      IMAGEN_DE_LA_BASE: postgis/postgis:18-3.7
Ejemplos/Complementos/Mapas/EJ-N9.10-Leer-KMZ/correr.sh:10:BASE_IMG=postgis/postgis:18-3.7         # etiquetas fijas, nunca latest
Ejemplos/Complementos/Mapas/EJ-N9.5-Capa-Publicada/correr.sh:9:BASE_IMG=postgis/postgis:18-3.7        # etiquetas fijas, nunca latest
Ejemplos/Complementos/Mapas/EJ-N9.3-KMZ-En-QGIS/correr.sh:9:BASE_IMG=postgis/postgis:18-3.7        # etiquetas fijas, nunca latest
Ejemplos/Complementos/Mapas/EJ-N9.9-Agrupar-Por-Radio/correr.sh:8:IMAGEN=postgis/postgis:18-3.7          # etiqueta fija, nunca latest
Ejemplos/Complementos/Mapas/EJ-N9.4-QGIS-Dos-Cuentas/correr.sh:9:BASE_IMG=postgis/postgis:18-3.7        # etiquetas fijas, nunca latest
Ejemplos/Complementos/Mapas/EJ-N9.2-Largo-En-Metros/correr.sh:8:IMAGEN=postgis/postgis:18-3.7          # etiqueta fija, nunca latest
Ejemplos/Complementos/Entorno/EJ-N6.6/correr.sh:11:IMAGEN=postgis/postgis:18-3.7          # etiqueta fija, nunca latest
rc=0
```

En esa revisión, once líneas en diez archivos, todas con la misma etiqueta fija. Los ejemplos que se sumen pueden agregar archivos a esta búsqueda; lo que no puede cambiar es la etiqueta.

#### 5. Preguntas guía

- Un compañero dibuja el esquema con una flecha de QGIS a la API. ¿Qué está mal, y qué consecuencia tiene para las reglas del tramo?
  *Pista:* parte 2, la primera pregunta (la flecha «por los datos, sin código»), y la tercera pregunta de la parte 2 de [T-N9.1.2](#t-n9-1-2).
- ¿Qué parte del esquema general no usa el proyecto, y qué dato del tramo hace innecesaria cada una?
  *Pista:* parte 2, la segunda pregunta.
- ¿Por qué el Plan no usa ArcGIS ni Google Maps?
  *Pista:* parte 2, la tercera pregunta, y su «qué no es».
- La guía 7 suma un mapa en la app del teléfono, también con Leaflet. ¿En qué capa del esquema va, y qué camino del esquema cambia?
  *Pista:* parte 3, filas E5 y C2, y [T-N9.5.2](#t-n9-5-2).
- Tapá las columnas «Clase» y «Por qué» de la tabla de la parte 4 y clasificá las siete piezas. ¿En qué fila dudaste, y qué necesidad te sacó la duda?
  *Pista:* la parte 7 de [T-N9.1.1](#t-n9-1-1) (la pregunta de la columna «Por qué») y el criterio de la parte 6.
- ¿Cuándo no aplica? Cuando la pieza no tiene que ver con la ubicación: el ingreso de usuarios o el registro de fecha y autor no van en este esquema, aunque estén en el mismo sistema.
  *Pista:* parte 2, el «qué no es» de la primera pregunta (las capas de Clean).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Un esquema con «Mapa» en una caja y «Base» en otra, unidas por una flecha | El esquema de dos caminos, con Leaflet y su fondo en uno, API y PostGIS en el otro, y QGIS colgado de la base |
| «No usamos geocodificación porque es cara.» | «No usamos geocodificación porque un tramo no tiene dirección postal: se ubica por ruta, progresiva y geometría.» |

**Antipatrones.** Mezclar este esquema con las capas de Clean. Colgar QGIS de la API. Dejar en la tabla piezas que el caso no necesita «por si acaso». Justificar una exclusión con el precio o la moda en lugar de la necesidad o la condición del Plan. Defender la tabla repitiendo la clase sin decir la necesidad.

**Puntos clave.**
- Dos caminos: el del mapa (API de mapas y su fondo) y el de los datos propios (API, base espacial y análisis).
- QGIS se conecta a la base, no a la API: por eso la base lleva cuentas y reglas propias.
- Lo que el proyecto no usa se deja afuera con su motivo, y el motivo es una necesidad del caso o una condición del Plan.

#### 7. Anexo

**La tabla de piezas, comentada.** Es el archivo `Piezas.md` de EJ-N9.1. Las columnas «Pieza», «Qué hace», «Clase» y «Por qué» se comentan en [T-N9.1.1](#t-n9-1-1), y «Qué no es», en [T-N9.1.2](#t-n9-1-2). Las dos que completa este tema:

| Columna | Pregunta que la completa | En la fila de QGIS |
| --- | --- | --- |
| Capa del esquema | ¿En qué camino del esquema va la pieza, y con qué otra pieza se habla? | Análisis GIS, colgado de la base |
| Dónde está en esta solución | ¿En qué archivo del repositorio se ve que la pieza está, y con qué búsqueda se comprueba? Si todavía no está, ¿qué ejemplo la trae? | En ningún paquete; el rol `tramos_qgis`, en el esquema de EJ-N5.8; sus ejemplos son EJ-N9.3 y EJ-N9.4 |

Además de la tabla, `Piezas.md` lleva tres partes: el esquema con las piezas del caso (¿qué pieza habla con cuál?), lo que no entra (¿qué trae el esquema general que el caso no necesita, y por qué?) y cómo se defiende (¿con qué necesidad se justifica cada fila ante un compañero?).

**Lista de verificación de la tabla.**
- [ ] Están las siete piezas, cada una con versión cuando la tiene.
- [ ] Cada fila tiene una sola clase: API de mapas, GIS o ninguna.
- [ ] Cada «por qué» es una necesidad del caso.
- [ ] Cada «dónde está» se comprueba con una búsqueda, o dice qué ejemplo trae la pieza.
- [ ] QGIS cuelga de la base, y ningún proyecto de código depende de él.
- [ ] Lo que no entra tiene su motivo, y ninguna pieza excluida aparece en el esquema.
- [ ] El contraste con otro visor va marcado como contraste y no se presenta como pieza del proyecto.

**Fuentes.** Repositorio de guías: `Ejemplos/Complementos/Mapas/EJ-N9.1-Piezas/` (`README.md`, `Piezas.md` y `SALIDA.md`: el commit y las búsquedas 2 a 9, sobre la revisión `fa24733`). Las de [T-N9.1.1](#t-n9-1-1) y [T-N9.1.2](#t-n9-1-2): Leaflet ([leafletjs.com](https://leafletjs.com/); [leafletjs.com/install.html](https://leafletjs.com/install.html)), PostGIS ([postgis.net](https://postgis.net/)) y QGIS ([docs.qgis.org/3.44](https://docs.qgis.org/3.44/en/docs/gentle_gis_introduction/introducing_gis.html); [qgis.org/resources/roadmap](https://qgis.org/resources/roadmap/)).

<a id="u-n9-2"></a>
## U-N9.2 Geometría, progresiva, SRC, KML/KMZ

Marca PPS: esencial (relevamiento con geometría); [T-N9.2.5](#t-n9-2-5), complementario, y su importación, opcional

**Qué es.** Un tramo del caso se ubica de dos maneras: por sus progresivas, los kilómetros de la ruta donde empieza y termina, y por su dibujo en el mapa, una línea con coordenadas. Esta unidad enseña a describir ese dibujo para que la base lo guarde y lo mida bien: qué forma tiene cada elemento (punto o línea) y en qué capa va, qué hacer cuando el dibujo y las progresivas no coinciden, y en qué sistema de referencia de coordenadas (SRC) están los números, que es lo que decide si el largo sale en metros o en grados. Cierra con la red que llega del sistema vigente del organismo en un archivo KMZ: cómo se abre en QGIS y cuánto costaría que la lea el propio sistema.

**Para quién.** El practicante que trabaja con la ubicación del tramo. Le sirve en tres escenarios del marco de referencia ([§2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)): E1, el alta de un tramo y su consulta de sólo lectura; E2, el alta de un bacheo sobre un tramo que ya existe; y E3, la corrección del dibujo de un tramo desde QGIS, que hace el técnico con su propia cuenta. Los contextos que cambian la respuesta, también del marco ([§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)), son C3, el alcance (el compromiso no tiene datos espaciales; la geometría llega con los Bloques 1 y 2), y C5, el estado de carga del dato (un tramo puede existir sin dibujo). T-N9.2.5 es para quien hace la prueba exploratoria del estudio de factibilidad, a cargo del perfil B (el practicante del inventario; marco de referencia, [§4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)) en el Bloque 2 según el Plan de Trabajo de la PPS.

**Qué deja.** La ficha de capa del tramo sintético, escrita por el lector: el tipo de geometría, el SRC en que se guarda y en el que se mide, quién lo confirma, la unidad de cada largo y la regla que relaciona progresiva y geometría, redactada para el diccionario de datos. Se comprueba con la lista de verificación de [T-N9.2.3](#t-n9-2-3): una geometría sin SRC declarado o un largo sin unidad no pasan la revisión; las cifras de la ficha tienen que coincidir con la salida de EJ-N9.2, y la ficha se defiende ante un compañero.

**Qué hay que saber antes.**
- [U-N9.1](#u-n9-1), de este complemento: qué pieza del proyecto es GIS y cuál sólo muestra.
- El glosario del caso: tramo, ruta, progresiva, y las entradas «Geometría frente a progresiva», «SRC» y «KML y KMZ» (marco de referencia, [§9](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario)).
- La columna de geometría del tramo y el largo medido en grados y en metros: guía 1, [T-N2.2.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-3), con EJ-N2.10. Este capítulo lo usa y no lo repite.
- Docker y PostGIS en un contenedor, para correr los ejemplos: complemento de Entorno, [T-N6.2.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-2-2).
- Leer SQL simple (`CREATE TABLE`, `INSERT`, `SELECT`): se da por sabido; cada orden del capítulo lleva su comentario.
- Para T-N9.2.5, además: C# básico y las cuentas por vía de la guía 1, [T-N2.2.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2).

```mermaid
flowchart LR
  K["KMZ del sistema vigente<br/>(T-N9.2.4)"] -->|el técnico abre y pega en QGIS| G["capa tramo<br/>un tipo: línea (T-N9.2.1)"]
  K -.->|prueba exploratoria, rama aparte| C["lector en C#<br/>(T-N9.2.5)"]
  C -.-> G
  G --> S["SRC declarado<br/>largo en metros (T-N9.2.3)"]
  P["progresivas<br/>dato de negocio"] <-->|regla del diccionario (T-N9.2.2)| G
```

**Temas.** [T-N9.2.1 Geometría y tipo por capa](#t-n9-2-1) · [T-N9.2.2 Progresiva frente a geometría](#t-n9-2-2) · [T-N9.2.3 SRC](#t-n9-2-3) · [T-N9.2.4 KML y KMZ](#t-n9-2-4) · [T-N9.2.5 Leer el KMZ desde código](#t-n9-2-5)

<a id="t-n9-2-1"></a>
### T-N9.2.1 Geometría y tipo por capa

Marca PPS: esencial (relevamiento con geometría) · Escenarios: E1, E2, E3 · Ejemplos: EJ-N9.2 (AC)

#### 1. Resumen ejecutivo

**Qué se aprende.** A decidir qué forma tiene en el mapa cada tipo de elemento del inventario, punto o línea, y a guardar cada tipo en su propia capa, de modo que la base rechace lo que no corresponde y que sumar un tipo nuevo no obligue a tocar los que ya están.

**Qué se necesita.** Docker con la imagen de PostGIS que fija el ejemplo (`postgis/postgis:18-3.7`), y leer SQL simple.

Hasta el compromiso, el tramo del caso es una fila con un código y dos progresivas, y el bacheo, una fila con su progresiva y su área. Con los Bloques 1 y 2 llega el dibujo: el técnico traza en QGIS la línea del tramo y ubica el bacheo como un punto. La primera decisión no es de mapas sino de modelo: cuántas formas distintas hay y dónde va cada una. El Plan de Trabajo de la PPS la toma así: cada tipo de elemento es una capa, con una sola forma. Esta sección muestra qué quiere decir eso en la base, qué rechaza la columna cuando se le manda la forma equivocada, y qué pasa con un tramo que todavía no tiene dibujo.

#### 2. Definición

**¿Qué cambia en la base si se suma un tipo de elemento?**

**Respuesta: se suma una capa, una tabla nueva con su propia columna de geometría y un solo tipo; las capas que ya existen no cambian.**

Una **capa** es un conjunto de elementos del mismo tipo que se muestran y se editan juntos; en la base, una tabla con una columna de geometría, y en QGIS, cada una de las filas de su panel de capas. Una **geometría** es la forma de un elemento en el mapa, escrita como coordenadas. Resuelve que agregar, por ejemplo, las alcantarillas no obligue a rediseñar los tramos ni los bacheos, y que QGIS muestre cada tipo con su símbolo. El Plan de Trabajo de la PPS lo dice en su modelo de datos: «Cada tipo de elemento es una capa propia en QGIS, con un solo tipo de geometría (punto o línea), de modo que sumar un tipo es sumar una capa, sin rediseñar» (Anexo C). En EJ-N9.2, sumar la alcantarilla es un `CREATE TABLE` más, y la tabla del tramo queda igual (parte 4, paso 8). **Qué no es:** una tabla única con todas las geometrías mezcladas, donde una columna diga «esto es un bache» y otra guarde cualquier forma; ahí la base no puede rechazar nada y QGIS no sabe con qué símbolo dibujar cada fila. Tampoco es la progresiva, que ubica el elemento sobre la ruta y no dice su forma ([T-N9.2.2](#t-n9-2-2)).

**¿Cómo sabe la base que en la capa de tramos sólo entran líneas?**

**Respuesta: porque la columna declara su tipo de geometría y su SRC, `geometry(LineString, 4326)`, y rechaza todo lo demás.**

El **tipo de geometría** es la forma: `Point` (un lugar), `LineString` (un recorrido, una sucesión de puntos unidos por segmentos) o `Polygon` (un área). Resuelve que el error se vea al guardar y no después, en el mapa: en EJ-N9.2, un punto en la capa de tramos y una línea en la de bacheos se rechazan con el código `22023` (parte 4, fallas F1 y F2). PostGIS anota cada columna declarada en una vista, `geometry_columns`, con su tipo y su sistema: es la lista de capas de la base (parte 4, paso «capas»). El número `4326` es el SRC, que se trata en [T-N9.2.3](#t-n9-2-3). Cómo se declara esta columna desde C#, con EF Core y NetTopologySuite, es de la guía 1, [T-N2.2.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-3). **Qué no es:** una validación de la aplicación. La regla vive en la columna, y por eso vale también para QGIS, que escribe directo en la tabla sin pasar por la API (guía 1, [T-N1.4.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-4-3)).

**¿Un bacheo es un punto o una línea, y quién lo decide?**

**Respuesta: lo decide el organismo, porque depende de cómo se releva cada tipo de elemento; el ejemplo dibuja el bacheo como un punto, y esa elección es ILUSTRATIVA.**

Resuelve que el modelo siga a la práctica del organismo y no a la intuición de quien programa. El Plan de Trabajo de la PPS no lo da por sabido: entre las preguntas del estudio de factibilidad está «qué tipos de elemento son puntuales y cuáles lineales» para los usuarios de carga (Anexo A.4, punto 4), y el patrón común de los elementos se valida «con el organismo en la tarea 2» (Anexo C). Un bache que ocupa 1,80 m² sigue siendo un punto si así se releva: el área es un atributo (`area_m2`), no la forma. **Qué no es:** una cuestión de tamaño ni de cómo se ve mejor en el mapa. Tampoco es una forma fija por tipo de problema: si una capa registra hallazgos, el mismo tipo puede ser un punto o una línea, como una fisura que se extiende 300 m a lo largo del camino (ILUSTRATIVO); entonces el modelo necesita dos capas, o la regla que diga cuál se usa.

**¿Qué pasa con un tramo que todavía no tiene dibujo?**

**Respuesta: sigue en la red, ubicado por sus progresivas, con la columna de geometría vacía (`NULL`) hasta que alguien lo dibuje.**

Resuelve que la red se pueda cargar antes de tener todos los dibujos: el Plan prevé que «un tramo dado de alta en el panel sin geometría también se completa desde QGIS» (Anexo C). En EJ-N9.2, `RN99990030` existe, tiene sus progresivas (12,5 a 20 km) y su largo medido es nulo (paso 4). **Qué no es:** un **tramo incompleto**. En el Plan, incompleto es el tramo al que le falta la ruta o el código, que sólo puede llegar desde QGIS; un tramo sin dibujo pero con código y ruta está completo (Plan, Anexo C, «Alta de tramos desde QGIS»; diccionario de datos del caso, `Caso-De-Estudio.md` §4.3).

Términos de apoyo: **capa**, **geometría**, **tipo de geometría** (`Point`, `LineString`, `Polygon`), **`geometry_columns`**, **SQLSTATE** (el código de cinco caracteres con que PostgreSQL informa el resultado de una orden; `00000` es «sin error» y `22023`, un valor de parámetro inválido).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E1 | El tramo es una línea en su capa; el alta desde el panel no trae dibujo, y el tramo queda con la geometría vacía | C3: en el compromiso no hay columna de geometría; llega con el Bloque 1. C5: un tramo sin dibujo es un dato parcial, no un error |
| E2 | El bacheo es un punto en otra capa; su ubicación de negocio sigue siendo la progresiva | C3: igual que E1. La forma del bacheo (punto) es ILUSTRATIVA hasta que el organismo diga cómo se releva |
| E3 | El técnico dibuja o corrige la línea en QGIS; la columna rechaza una forma o un sistema equivocados, aunque QGIS escriba directo | C5: completar el dibujo de un tramo que no lo tenía es el caso más común de E3 |
| E4 | No aplica: levantar el sistema desde cero no depende de cuántas capas haya | — |
| E5, E6 | No aplica en este tema: lo que la cuadrilla captura en el camino y cómo se agrupa es de [U-N9.5](#u-n9-5) | — |
| E7 | Al planificar, «sumar el tipo alcantarilla» es una tarea acotada: una capa nueva, sin tocar las otras | — |

#### 4. Ejemplos concretos

**EJ-N9.2 (AC).** Demuestra tres cosas sobre la misma base: un tipo de geometría por capa (esta sección), progresiva frente a geometría ([T-N9.2.2](#t-n9-2-2)) y el largo en grados y en metros ([T-N9.2.3](#t-n9-2-3)). Precondiciones: bash, Docker Engine y la imagen `postgis/postgis:18-3.7`; no hace falta .NET. Resultado esperado: las capas declaradas con su tipo y su sistema, las medidas de los pasos 1 a 8, las fallas F1 a F3 rechazadas con `22023`, la F4 y la F5 aceptadas, y las comprobaciones de `tests/comprobar.sql` en verde. Dónde: `Ejemplos/Complementos/Mapas/EJ-N9.2-Largo-En-Metros/` del repositorio de guías (`README.md`, `src/`, `tests/`, `SALIDA.md`); corrida del 2026-12-09 con `postgis/postgis:18-3.7`, digest `sha256:d15ce495…1269` (PostgreSQL 18.7, PostGIS 3.7.0, PROJ 9.9.0), en un contenedor sin red, con Docker Engine 29.10.1.

Se corre desde la raíz del repositorio de guías; el guion levanta un solo contenedor de PostGIS, corre los cuatro archivos SQL y lo apaga:

```bash
bash Ejemplos/Complementos/Mapas/EJ-N9.2-Largo-En-Metros/correr.sh
```

Los datos son los del caso (`Caso-De-Estudio.md` §3.1): `RN99990020`, de 0 a 12,5 km; `RN99990030`, de 12,5 a 20 km; el bacheo del km 3,25, de 1,80 m². La línea de `RN99990020` es la del tramo sintético que ya usaron EJ-N6.6 y EJ-N2.10; no es una ruta real. Todo es ILUSTRATIVO. Las tablas son una versión reducida, en SQL, de las del caso: sin la superficie ni el identificador de la guía 1, para mirar la geometría sola.

**`src/capas.sql`**, las dos capas y los datos (el archivo entero):

```sql
-- EJ-N9.2 · Las capas del caso: un tipo de geometría por capa y un solo sistema de referencia.
-- Datos ILUSTRATIVOS: los códigos y progresivas son los del conjunto de ejemplo del caso; la línea es
-- inventada (no es una ruta real). El sistema de referencia del proyecto es «(dato a completar)»: aquí
-- se guarda en EPSG:4326 (WGS 84, grados) y se mide en EPSG:5348 (POSGAR 2007 / Argentina faja 6),
-- los dos como parámetro ILUSTRATIVO.

\echo '== capas.sql: la extensión y dos capas'
CREATE EXTENSION IF NOT EXISTS postgis;

-- Capa 1: el tramo es una línea. La columna dice el tipo (LineString) y el sistema (4326).
CREATE TABLE tramo (
    id              serial PRIMARY KEY,
    codigo          text NOT NULL UNIQUE,
    prog_inicio_km  numeric(8,3) NOT NULL,   -- dato de negocio: dónde empieza, en km de la ruta
    prog_fin_km     numeric(8,3) NOT NULL,
    geometria       geometry(LineString, 4326) -- dato cartográfico: puede faltar
);

-- Capa 2: el bacheo es un punto. Otro tipo de elemento, otra capa, con su propio tipo de geometría.
CREATE TABLE bacheo (
    id              serial PRIMARY KEY,
    tramo_id        int NOT NULL REFERENCES tramo(id),
    progresiva_km   numeric(8,3) NOT NULL,
    area_m2         numeric(6,2) NOT NULL,
    geometria       geometry(Point, 4326)
);

\echo '== los datos del ejemplo'
-- RN99990020: de 0 a 12,5 km según sus progresivas, con una línea dibujada.
INSERT INTO tramo (codigo, prog_inicio_km, prog_fin_km, geometria)
VALUES ('RN99990020', 0, 12.5, ST_GeomFromText('LINESTRING(-58.4 -34.6, -58.35 -34.62)', 4326));

-- RN99990030: de 12,5 a 20 km según sus progresivas, todavía sin dibujo.
INSERT INTO tramo (codigo, prog_inicio_km, prog_fin_km, geometria)
VALUES ('RN99990030', 12.5, 20, NULL);

-- El bacheo del caso: sobre RN99990020, en el km 3,25, de 1,80 m². Su punto se dibujó aparte.
INSERT INTO bacheo (tramo_id, progresiva_km, area_m2, geometria)
SELECT id, 3.25, 1.80, ST_GeomFromText('POINT(-58.387 -34.6052)', 4326)
FROM tramo WHERE codigo = 'RN99990020';

\echo '== qué capas quedaron declaradas (geometry_columns)'
SELECT f_table_name AS capa, f_geometry_column AS columna, type AS tipo, srid
FROM geometry_columns ORDER BY 1;
```

`ST_GeomFromText` arma una geometría a partir de su texto WKT (*Well-Known Text*, la forma escrita estándar: `POINT(x y)`, `LINESTRING(x1 y1, x2 y2)`) y el número de su sistema. La salida del último `SELECT` (`SALIDA.md` §5):

```text
  capa  |  columna  |    tipo    | srid 
--------+-----------+------------+------
 bacheo | geometria | POINT      | 4326
 tramo  | geometria | LINESTRING | 4326
(2 rows)
```

**Paso 4: el tramo sin dibujo**, del archivo `src/medir.sql`. Ese archivo va en fragmentos repartidos entre esta sección, [T-N9.2.2](#t-n9-2-2) y [T-N9.2.3](#t-n9-2-3), cada uno con su número de paso: juntos, del encabezado al paso 8, son el archivo entero. Su encabezado, `\pset null '(sin dato)'`, hace que `psql` muestre «(sin dato)» donde hay un `NULL`:

```sql
\echo '== 4 · el tramo sin dibujo sigue en la red: se ubica por progresivas y no tiene largo medido'
SELECT codigo, prog_inicio_km, prog_fin_km,
       geometria IS NULL                    AS sin_geometria,
       ST_Length(geometria::geography)      AS largo_del_dibujo_m
FROM tramo WHERE codigo = 'RN99990030';
```

```text
   codigo   | prog_inicio_km | prog_fin_km | sin_geometria | largo_del_dibujo_m 
------------+----------------+-------------+---------------+--------------------
 RN99990030 |         12.500 |      20.000 | t             |         (sin dato)
(1 row)
```

**Paso 8: sumar un tipo de elemento** (último fragmento de `src/medir.sql`):

```sql
\echo '== 8 · sumar un tipo de elemento es sumar una capa: la alcantarilla, como punto'
CREATE TABLE alcantarilla (
    id            serial PRIMARY KEY,
    tramo_id      int NOT NULL REFERENCES tramo(id),
    progresiva_km numeric(8,3) NOT NULL,
    geometria     geometry(Point, 4326)
);
SELECT f_table_name AS capa, f_geometry_column AS columna, type AS tipo, srid
FROM geometry_columns ORDER BY 1;
\d tramo
```

La salida muestra tres capas, y la tabla del tramo con las mismas cinco columnas que antes; lo único nuevo en ella es que la alcantarilla la referencia:

```text
     capa     |  columna  |    tipo    | srid 
--------------+-----------+------------+------
 alcantarilla | geometria | POINT      | 4326
 bacheo       | geometria | POINT      | 4326
 tramo        | geometria | LINESTRING | 4326
(3 rows)

                                         Table "public.tramo"
     Column     |           Type            | Collation | Nullable |              Default              
----------------+---------------------------+-----------+----------+-----------------------------------
 id             | integer                   |           | not null | nextval('tramo_id_seq'::regclass)
 codigo         | text                      |           | not null | 
 prog_inicio_km | numeric(8,3)              |           | not null | 
 prog_fin_km    | numeric(8,3)              |           | not null | 
 geometria      | geometry(LineString,4326) |           |          | 
Indexes:
    "tramo_pkey" PRIMARY KEY, btree (id)
    "tramo_codigo_key" UNIQUE CONSTRAINT, btree (codigo)
Referenced by:
    TABLE "alcantarilla" CONSTRAINT "alcantarilla_tramo_id_fkey" FOREIGN KEY (tramo_id) REFERENCES tramo(id)
    TABLE "bacheo" CONSTRAINT "bacheo_tramo_id_fkey" FOREIGN KEY (tramo_id) REFERENCES tramo(id)
```

**Las fallas provocadas: `src/fallas.sql`**, entero. Se corre sin cortar en el primer error, para ver cada rechazo y su código; F3 a F5 son del SRC y se leen en [T-N9.2.3](#t-n9-2-3):

```sql
-- EJ-N9.2 · Fallas provocadas: lo que la columna con tipo y sistema rechaza (y lo que no).
-- Se corre sin ON_ERROR_STOP: cada orden muestra su error y, después, su código (SQLSTATE; 00000 es «sin error»).

\echo '== F1 · un punto en la capa de tramos (que es de líneas)'
INSERT INTO tramo (codigo, prog_inicio_km, prog_fin_km, geometria)
VALUES ('RN99990040', 20, 31.5, ST_GeomFromText('POINT(-58.3 -34.65)', 4326));
\echo 'SQLSTATE:' :SQLSTATE

\echo '== F2 · una línea en la capa de bacheos (que es de puntos)'
INSERT INTO bacheo (tramo_id, progresiva_km, area_m2, geometria)
SELECT id, 4, 1.00, ST_GeomFromText('LINESTRING(-58.39 -34.6, -58.38 -34.61)', 4326)
FROM tramo WHERE codigo = 'RN99990020';
\echo 'SQLSTATE:' :SQLSTATE

\echo '== F3 · una línea en otro sistema (5348, en metros) en la columna de 4326'
INSERT INTO tramo (codigo, prog_inicio_km, prog_fin_km, geometria)
SELECT 'RN99990040', 20, 31.5, ST_Transform(ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.3 -34.65)', 4326), 5348);
\echo 'SQLSTATE:' :SQLSTATE

\echo '== F4 · la misma línea sin sistema declarado (SRID 0)'
INSERT INTO tramo (codigo, prog_inicio_km, prog_fin_km, geometria)
VALUES ('RN99990040', 20, 31.5, ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.3 -34.65)'));
\echo 'SQLSTATE:' :SQLSTATE
SELECT codigo, ST_SRID(geometria) AS srid_guardado FROM tramo WHERE codigo = 'RN99990040';
DELETE FROM tramo WHERE codigo = 'RN99990040';

\echo '== F5 · una línea en metros (como de 5348) sin sistema declarado (SRID 0)'
INSERT INTO tramo (codigo, prog_inicio_km, prog_fin_km, geometria)
VALUES ('RN99990040', 20, 31.5, ST_GeomFromText('LINESTRING(6460000 6170000, 6464500 6166700)'));
\echo 'SQLSTATE:' :SQLSTATE
SELECT codigo, ST_SRID(geometria) AS srid_guardado, ST_AsText(geometria) AS como_quedo
FROM tramo WHERE codigo = 'RN99990040';
DELETE FROM tramo WHERE codigo = 'RN99990040';
```

Las dos primeras, en la salida:

```text
== F1 · un punto en la capa de tramos (que es de líneas)
psql:/ej/src/fallas.sql:6: ERROR:  Geometry type (Point) does not match column type (LineString)
SQLSTATE: 22023
== F2 · una línea en la capa de bacheos (que es de puntos)
psql:/ej/src/fallas.sql:12: ERROR:  Geometry type (LineString) does not match column type (Point)
SQLSTATE: 22023
```

El mensaje dice qué tipo llegó y qué tipo pide la columna. Desde QGIS el mecanismo es el mismo: la edición se acepta en QGIS y el rechazo lo da la base al guardar, como muestra EJ-N9.3 con la altura ([T-N9.2.4](#t-n9-2-4), intento 1). La salida completa, con las comprobaciones finales («todas en verde»), está en `SALIDA.md` §5.

#### 5. Preguntas guía

- Tenés que sumar al inventario las señales verticales, que se relevan como un poste en un lugar. ¿Qué escribís en la base, y qué tabla existente cambia?
  *Pista:* parte 2, la primera pregunta, y el paso 8 de la parte 4: la salida de `\d tramo`.
- Un compañero propone una sola tabla `elemento` con una columna `tipo` y una geometría sin tipo declarado. ¿Qué deja de rechazar la base, y qué pierde QGIS?
  *Pista:* parte 2, el «qué no es» de la primera pregunta y la segunda pregunta; parte 4, F1 y F2.
- ¿Un bacheo es punto o línea en el sistema del organismo, y cómo lo averiguás antes de crear la columna?
  *Pista:* parte 2, la tercera pregunta: quién lo decide y en qué tarea del Plan.
- ¿Qué se puede hacer con un tramo que todavía no tiene dibujo, y en qué se diferencia de un tramo incompleto?
  *Pista:* parte 2, la cuarta pregunta, y el paso 4 de la parte 4.
- ¿Cuándo no aplica? Cuando un dato no tiene forma en el mapa: el tipo de superficie o el estado de un bacheo son atributos de una capa, no capas.
  *Pista:* parte 2, la tercera pregunta: el área del bacheo es un atributo, no la forma.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `geometria geometry` en una tabla `elemento` con todos los tipos | Una tabla por tipo, cada una con `geometry(Point, 4326)` o `geometry(LineString, 4326)` |
| «El bacheo es un polígono porque tiene área» | «El bacheo es un punto, ILUSTRATIVO, hasta que el organismo diga cómo lo releva; el área es un atributo» |
| Borrar o esconder un tramo porque no tiene dibujo | El tramo queda con la geometría vacía, ubicado por sus progresivas, hasta que el técnico lo dibuje |

**Antipatrones.** Validar la forma sólo en la aplicación, cuando QGIS escribe directo en la tabla. Declarar la columna sin tipo «por las dudas». Llamar «incompleto» a un tramo que sólo no tiene dibujo. Decidir punto o línea por lo que se ve mejor en el mapa.

**Puntos clave.**
- Un tipo de elemento, una capa, una forma.
- La columna declara su tipo y su sistema, y la base rechaza lo demás con `22023`.
- Sumar un tipo es sumar una tabla; las otras no cambian.
- Un tramo sin dibujo sigue en la red, por sus progresivas.

#### 7. Anexo

**La ficha de capa.** Es la plantilla del complemento: una ficha por capa, que no tiene archivo propio y se comenta aquí, entera (criterio de este complemento); se completa en cuatro secciones. Esta sección completa los campos de forma y su ejemplo es la capa del tramo sintético; [T-N9.2.2](#t-n9-2-2) completa la regla, [T-N9.2.3](#t-n9-2-3) el SRC y la unidad, y [T-N9.3.3](#t-n9-3-3) las cuentas, las claves de cruce y la publicación. Es el artefacto con que se evalúa este capítulo.

| Campo | Pregunta que lo completa | Capa del tramo sintético (EJ-N9.2) |
| --- | --- | --- |
| Capa | ¿Qué tipo de elemento guarda, y en qué tabla? | Tramo, tabla `tramo` |
| Tipo de geometría (uno solo) | ¿Es un lugar o un recorrido, según cómo lo releva el organismo? | `LineString` |
| ¿Puede faltar? | ¿El elemento existe antes de tener dibujo? | Sí: el tramo sin dibujo queda con `geometria` vacía y sus progresivas |
| SRC declarado y quién lo confirma | Lo completa [T-N9.2.3](#t-n9-2-3) | — |
| Regla progresiva–geometría | Lo completa [T-N9.2.2](#t-n9-2-2) | — |
| Unidad del largo | Lo completa [T-N9.2.3](#t-n9-2-3) | — |
| Claves de cruce; cuentas que escriben y que leen; ¿publicada?; reglas que la base frena | Los completa [U-N9.3](#u-n9-3) | — |

La misma ficha, para la capa del bacheo: tabla `bacheo`, tipo `Point` (ILUSTRATIVO: lo confirma el organismo), y puede faltar el punto, porque la ubicación de negocio es la progresiva.

**Lista de verificación de los campos de forma.**
- [ ] La capa guarda un solo tipo de elemento.
- [ ] La columna declara un solo tipo de geometría, y ese tipo sale de cómo se releva el elemento, con su fuente o con la marca ILUSTRATIVO.
- [ ] La ficha dice si el elemento puede existir sin dibujo.
- [ ] Una geometría del tipo equivocado se rechaza en la base (la falla está corrida, como F1 y F2).

**Fuentes.** Repositorio de guías: `Ejemplos/Complementos/Mapas/EJ-N9.2-Largo-En-Metros/` (`src/capas.sql`, `src/medir.sql`, `src/fallas.sql`, `SALIDA.md`), corrida del 2026-12-09. Plan de Trabajo de la PPS, Anexo C, «Modelo de datos», y Anexo A.4, punto 4.

<a id="t-n9-2-2"></a>
### T-N9.2.2 Progresiva frente a geometría

Marca PPS: esencial (relevamiento con geometría) · Escenarios: E1, E2, E3 · Ejemplos: EJ-N9.2 (AC, ver [T-N9.2.1](#t-n9-2-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A distinguir los dos datos con que se ubica un tramo, la progresiva y el dibujo, a medir cuánto difieren, y a escribir la regla que dice qué se hace cuando no coinciden.

**Qué se necesita.** La base de EJ-N9.2 ([T-N9.2.1](#t-n9-2-1)) y el diccionario de datos del caso (`Caso-De-Estudio.md` §4).

Quien carga un tramo en el panel escribe sus progresivas: el km donde empieza y el km donde termina. Quien lo dibuja en QGIS traza una línea sobre el mapa. Son dos datos que cuentan la misma cosa de dos maneras, y en el mundo real no coinciden nunca del todo: el dibujo puede ser aproximado, la ruta pudo cambiar, las progresivas pueden venir de un relevamiento viejo. Esta sección no decide cuál tiene razón, porque eso lo decide el organismo. Muestra qué se rompe si nadie lo decide (un mismo bache aparece en dos lugares según cómo se calcule) y deja escrita la regla para el diccionario de datos, que es el campo que faltaba en la ficha de capa.

#### 2. Definición

**¿Cuál manda si la progresiva y el dibujo no coinciden?**

**Respuesta: ninguno por sí solo; manda la regla que los relaciona, escrita en el diccionario de datos, donde la progresiva es el dato de negocio y la geometría, el dato cartográfico.**

La **progresiva** es la distancia en kilómetros, medida a lo largo de la ruta desde su inicio, que ubica un elemento sobre la ruta (glosario del caso). La **geometría** es su dibujo en el mapa ([T-N9.2.1](#t-n9-2-1)). El Plan de Trabajo de la PPS reparte los papeles y dice dónde va la regla: «La progresiva es el dato de negocio y la geometría, el dato cartográfico; la regla que las relaciona se escribe en el diccionario de datos» (Anexo C). **Dato de negocio** quiere decir que es el que usa el organismo para hablar del camino: «el bache del km 3,25 de la RN9999». **Dato cartográfico**, que sirve para verlo y medirlo en el mapa. Resuelve que dos personas no tomen decisiones distintas con los mismos datos: sin regla, una ubica el bache por la progresiva y otra por el dibujo, y en EJ-N9.2 los dos lugares quedan a 1,9 km (parte 4, paso 5). **Qué no es:** la geometría como verdad automática. Que el dibujo sea más «preciso» a la vista no lo vuelve el dato que manda; y corregir las progresivas para que coincidan con el dibujo, sin regla, cambia un dato de negocio con un dato cartográfico.

**¿Qué largo tiene un tramo?**

**Respuesta: dos, y cada uno con su nombre: el largo por progresivas (destino menos origen, en km) y el largo del dibujo, calculado de la geometría en metros.**

Resuelve una confusión que el caso trae escrita. El diccionario de datos v1 del caso calcula la «Longitud» como destino menos origen (`Caso-De-Estudio.md` §4.3), porque el compromiso trabaja sin geometría. El Plan, en cambio, dice que el tramo «registra sus progresivas de inicio y fin, y su largo se calcula a partir de la geometría» (Anexo C). No se contradicen si cada largo tiene su nombre y su unidad en la ficha: en EJ-N9.2, `RN99990020` mide 12.500 m por progresivas y 5.094,5 m de dibujo (paso 3). Que la diferencia sea tan grande se debe a que los datos son inventados: la línea es la del tramo sintético de la guía 1, no la de un tramo de 12,5 km. El ejemplo sirve para ver que son dos números distintos, no para estimar cuánto difieren en la red real. Cómo se obtienen los metros es de [T-N9.2.3](#t-n9-2-3). **Qué no es:** un mismo dato calculado de dos maneras. Si la ficha dice sólo «largo», nadie sabe cuál es.

**¿Dónde cae sobre el dibujo el bacheo del km 3,25?**

**Respuesta: depende de la regla de ubicación: interpolando por la fracción de las progresivas o midiendo los metros sobre el dibujo; cuando el dibujo y las progresivas no coinciden, las dos reglas dan puntos distintos.**

**Interpolar** es calcular un punto intermedio en proporción: el km 3,25 de un tramo que va del km 0 al 12,5 está al 26 % del recorrido, y se busca el punto al 26 % de la línea. **Medir sobre el dibujo** es caminar 3.250 m por la línea desde su inicio. Resuelve el caso más común de E2: el bacheo se carga por su progresiva, y para mostrarlo en el mapa hay que convertirla en un punto. Con los datos de EJ-N9.2, la primera regla pone el bache al 26 % de la línea y la segunda, al 63,79 %; los dos puntos quedan a 1.925,5 m (paso 5). **Qué no es:** la posición «real» del bache. Ninguna de las dos reglas sabe dónde está el bache en el camino; las dos traducen la progresiva al dibujo, y la regla que se elija es la que el diccionario tiene que nombrar.

**¿Cuándo alcanza la progresiva sola para ubicar un elemento?**

**Respuesta: cuando lo que se necesita es ubicarlo sobre la ruta (en qué tramo está, qué hay entre dos kilómetros, en qué orden aparecen), sin verlo en el mapa ni medirlo sobre el dibujo.**

Resuelve no exigir un dibujo donde no hace falta: el compromiso entero trabaja así, y un tramo sin dibujo sigue en la red ([T-N9.2.1](#t-n9-2-1)). El Plan lo deja como pregunta del estudio de factibilidad para los usuarios de carga: «si les basta la progresiva para ubicar los elementos que dan de alta» (Anexo A.4, punto 4). **Qué no es:** una respuesta que el practicante pueda dar por el organismo: se releva con sus usuarios.

Términos de apoyo: **dato de negocio**, **dato cartográfico**, **interpolar**, **diccionario de datos** (el documento que fija, para cada dato, su tipo, su regla y dónde se valida; el del caso está en `Caso-De-Estudio.md` §4).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E1 | El alta del tramo trae sus progresivas; el largo por progresivas se calcula al guardar. El largo del dibujo llega después, con la línea | C3: en el compromiso sólo existe el largo por progresivas. C5: un tramo sin dibujo tiene un largo, no dos |
| E2 | El bacheo se carga por su progresiva, que tiene que caer dentro del rango del tramo (diccionario del caso). Para mostrarlo en el mapa hace falta la regla de ubicación | C3: en el compromiso el bacheo no tiene punto; la regla entra con el mapa (Bloque 1) |
| E3 | Cuando el técnico dibuja o corrige la línea, la diferencia entre los dos largos cambia; la regla dice si eso se acepta, se señala o se revisa | C5: completar el dibujo de un tramo que no lo tenía es cuando aparece la diferencia por primera vez |
| E4 | No aplica: levantar el sistema desde cero no depende de la regla | — |
| E5, E6 | No aplica en este tema: lo que se captura en el camino y cómo se agrupa es de [U-N9.5](#u-n9-5) | — |
| E7 | «Escribir la regla progresiva–geometría en el diccionario» es una tarea previa al mapa, con el organismo; sin ella, la tarea del mapa no tiene criterio de terminado | — |

#### 4. Ejemplos concretos

**EJ-N9.2 (ver [T-N9.2.1](#t-n9-2-1)).** De ese ejemplo, esta sección usa los pasos 3 y 5 de `src/medir.sql`. La orden para correrlo entero es la de [T-N9.2.1](#t-n9-2-1), parte 4.

**Paso 3: los dos largos.** `::geography` convierte la línea al tipo de PostGIS que mide sobre la superficie curva de la Tierra y da metros (guía 1, [T-N2.2.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-3)):

```sql
\echo '== 3 · progresiva frente a geometría: el largo de negocio y el largo del dibujo'
SELECT codigo,
       (prog_fin_km - prog_inicio_km) * 1000              AS largo_por_progresivas_m,
       round(ST_Length(geometria::geography)::numeric, 1) AS largo_del_dibujo_m,
       round(((prog_fin_km - prog_inicio_km) * 1000 - ST_Length(geometria::geography))::numeric, 1)
                                                          AS diferencia_m
FROM tramo ORDER BY codigo;
```

```text
   codigo   | largo_por_progresivas_m | largo_del_dibujo_m | diferencia_m 
------------+-------------------------+--------------------+--------------
 RN99990020 |               12500.000 |             5094.5 |       7405.5
 RN99990030 |                7500.000 |         (sin dato) |   (sin dato)
(2 rows)
```

`RN99990030`, sin dibujo, tiene sólo el largo por progresivas: no hay diferencia que calcular.

**Paso 5: el km 3,25 sobre el dibujo, con las dos reglas.** `ST_LineInterpolatePoint(línea, fracción)` devuelve el punto de la línea que está en esa fracción de su recorrido (0 es el inicio y 1, el final); `ST_Distance` sobre `geography` da la distancia en metros:

```sql
\echo '== 5 · el km 3,25 del bacheo, ubicado sobre el dibujo de dos maneras'
-- a) como fracción del rango de progresivas: 3,25 / 12,5 del dibujo
-- b) como distancia sobre el dibujo: 3.250 m medidos desde el inicio de la línea
-- La última columna mide lo mismo que la anterior, pero sobre geometry: en el plano de los grados, sin pasar a metros.
WITH t AS (
    SELECT geometria, prog_inicio_km, prog_fin_km, ST_Length(geometria::geography) AS largo_m
    FROM tramo WHERE codigo = 'RN99990020'
), b AS (
    SELECT bacheo.geometria AS punto_dibujado, bacheo.progresiva_km FROM bacheo
)
SELECT round(((b.progresiva_km - t.prog_inicio_km) / (t.prog_fin_km - t.prog_inicio_km))::numeric, 4) AS fraccion_por_progresivas,
       round((b.progresiva_km * 1000 / t.largo_m)::numeric, 4)                                        AS fraccion_por_metros,
       ST_AsText(ST_LineInterpolatePoint(t.geometria, ((b.progresiva_km - t.prog_inicio_km) / (t.prog_fin_km - t.prog_inicio_km))::float8), 5) AS punto_a,
       ST_AsText(ST_LineInterpolatePoint(t.geometria, b.progresiva_km * 1000 / t.largo_m), 5)                                                AS punto_b,
       round(ST_Distance(ST_LineInterpolatePoint(t.geometria, ((b.progresiva_km - t.prog_inicio_km) / (t.prog_fin_km - t.prog_inicio_km))::float8)::geography,
                         ST_LineInterpolatePoint(t.geometria, b.progresiva_km * 1000 / t.largo_m)::geography)::numeric, 1)                  AS distancia_a_b_m,
       round(ST_Distance(b.punto_dibujado::geography, t.geometria::geography)::numeric, 1)                                                 AS punto_dibujado_a_la_linea_m,
       ST_Distance(b.punto_dibujado, t.geometria)                                                                                          AS punto_dibujado_a_la_linea_en_geometry
FROM t, b;
```

```text
 fraccion_por_progresivas | fraccion_por_metros |         punto_a         |          punto_b          | distancia_a_b_m | punto_dibujado_a_la_linea_m | punto_dibujado_a_la_linea_en_geometry 
--------------------------+---------------------+-------------------------+---------------------------+-----------------+-----------------------------+---------------------------------------
                   0.2600 |              0.6379 | POINT(-58.387 -34.6052) | POINT(-58.3681 -34.61276) |          1925.5 |                         0.3 |                3.3249862390241703e-15
(1 row)
```

Cómo se lee:
- La regla a) pone el bache al 26 % de la línea (`punto_a`); la b), al 63,79 % (`punto_b`), porque 3.250 m son el 63,79 % de un dibujo de 5.094,5 m. Entre los dos puntos hay 1.925,5 m.
- El punto que se cargó a mano para el bacheo, `POINT(-58.387 -34.6052)`, tiene, con cinco decimales, las mismas coordenadas que `punto_a`, y está a 0,3 m de la línea: quien armó los datos lo ubicó con la regla a). Si el diccionario dijera b), ese punto estaría mal, sin que ningún dato haya cambiado.
- ¿Por qué 0,3 m y no 0, si el punto está sobre la línea? Porque las dos cuentas usan geometrías distintas: `ST_LineInterpolatePoint` interpola en el plano de los grados, y `geography` mide contra la línea más corta sobre la superficie de la Tierra, que no pasa exactamente por los mismos lugares ([T-N9.2.3](#t-n9-2-3)). La última columna lo muestra: la misma distancia sobre `geometry`, en el plano de los grados, da 3,3·10⁻¹⁵ grados, que es 0 salvo el redondeo de la máquina.

`SALIDA.md` §4 resume el paso así: el ejemplo «no elige cuál manda: muestra la diferencia».

#### 5. Preguntas guía

- El técnico corrige en QGIS la línea de `RN99990020` y el largo del dibujo pasa de 5,1 km a 12,4 km. ¿Qué dato del tramo cambia, cuál no, y qué tiene que decir la regla del diccionario para que nadie toque las progresivas a mano?
  *Pista:* parte 2, el primer y la segunda pregunta, y el paso 3 de la parte 4.
- Un compañero muestra el bache del km 3,25 en el mapa y vos lo ves en otro lugar con los mismos datos. ¿Qué le preguntás antes de discutir quién tiene razón?
  *Pista:* parte 2, la tercera pregunta, y la lectura del paso 5 en la parte 4.
- En la ficha del tramo dice «Largo: 12,5». ¿Qué le falta para pasar la revisión?
  *Pista:* parte 2, la segunda pregunta, y la lista de verificación de la parte 7.
- ¿Quién confirma la regla progresiva–geometría, y en qué documento queda?
  *Pista:* parte 2, la primera pregunta (la cita del Plan), y la parte 7.
- ¿Cuándo no aplica? Cuando el elemento sólo se ubica sobre la ruta y nadie necesita verlo ni medirlo en el mapa: la progresiva alcanza y no hay nada que relacionar.
  *Pista:* parte 2, la cuarta pregunta.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «El largo del tramo es 5.094,5 m» | «Largo por progresivas: 12,5 km (destino menos origen). Largo del dibujo: 5.094,5 m, calculado de la geometría con `geography`» |
| «Si no coinciden, se corrige la progresiva con el dibujo» | «Si no coinciden, se aplica la regla del diccionario; la tolerancia y quién revisa los confirma el organismo» |
| Ubicar el bache en el mapa sin decir con qué regla | «El punto del bache se interpola por la fracción de progresivas (regla a)» |

**Antipatrones.** Un solo campo «largo» sin decir de dónde sale. Ajustar un dato de negocio para que coincida con el dibujo. Escribir la regla en el código del mapa y no en el diccionario. Inventar una tolerancia («si difieren menos de un 5 %…») y presentarla como dato del organismo.

**Puntos clave.**
- La progresiva es el dato de negocio; la geometría, el cartográfico.
- Un tramo tiene dos largos, y cada uno lleva su nombre y su unidad.
- Ubicar una progresiva sobre el dibujo depende de una regla, y las reglas dan puntos distintos.
- La regla se escribe en el diccionario y la confirma el organismo.

#### 7. Anexo

**El campo «Regla progresiva–geometría» de la ficha de capa.** Se escribe como texto para el diccionario de datos, en cuatro partes. El ejemplo, para la capa del tramo, es ILUSTRATIVO (criterio de este complemento): muestra la forma de la regla, no la regla del organismo.

| Parte de la regla | Pregunta que la completa | Ejemplo ILUSTRATIVO para la capa del tramo |
| --- | --- | --- |
| Qué manda para ubicar | Si un elemento tiene progresiva y punto, ¿cuál se usa para decir dónde está? | La progresiva. El punto se calcula de ella |
| Cómo se pasa de una a otra | ¿Con qué cálculo se ubica una progresiva sobre el dibujo? | Por la fracción del rango de progresivas (regla a del paso 5) |
| Qué largo es cada uno | ¿Qué nombre y qué unidad lleva cada largo? | «Largo por progresivas», en km, destino menos origen; «largo del dibujo», en m, calculado de la geometría ([T-N9.2.3](#t-n9-2-3)) |
| Qué se hace si difieren | ¿Desde qué diferencia se avisa, y quién revisa? | Se señala para revisión cuando la diferencia supera una tolerancia que fija el organismo (dato a completar) |

Como contraste: en el sistema de referencia del dominio (el sistema web que las guías usan como contraste, marco de referencia, [§1](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-caso)), las coordenadas de los activos puntuales se derivan de la progresiva. Es la forma de la regla a): manda la progresiva y el punto se calcula de ella.

**Lista de verificación de la regla.**
- [ ] Dice cuál de los dos datos se usa para ubicar.
- [ ] Nombra el cálculo que pasa de la progresiva al dibujo.
- [ ] Cada largo tiene nombre y unidad.
- [ ] Dice qué pasa cuando difieren, y quién lo confirma.
- [ ] Todo valor que no confirmó el organismo lleva la marca «dato a completar» o ILUSTRATIVO.

**Fuentes.** Repositorio de guías: `Ejemplos/Complementos/Mapas/EJ-N9.2-Largo-En-Metros/` (`src/medir.sql`, pasos 3 y 5; `SALIDA.md` §4 y §5), corrida del 2026-12-09; `01-Marco-De-Referencia/Caso-De-Estudio.md` §4.3. Plan de Trabajo de la PPS, Anexo C, «Modelo de datos», y Anexo A.4, punto 4.

<a id="t-n9-2-3"></a>
### T-N9.2.3 SRC

Marca PPS: esencial (relevamiento con geometría) · Escenarios: E1, E3 · Ejemplos: EJ-N9.2 (AC, ver [T-N9.2.1](#t-n9-2-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A declarar en qué SRC está cada geometría del proyecto, a saber quién lo elige, y a reconocer qué cuentas necesitan metros (largos, distancias, radios) y cuáles dan lo mismo en cualquier sistema.

**Qué se necesita.** La base de EJ-N9.2 y lo que la guía 1 ya mostró en [T-N2.2.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-3): la línea del tramo guardada en EPSG:4326 mide 0,05 «de largo», y en metros, 5.095 m.

La guía 1 dejó una cifra rara: el tramo mide 0,05. No son kilómetros: son grados, porque los números de la línea son longitudes y latitudes. Allí se aprendió a pedir los metros. Esta sección responde lo que allá quedó para después: por qué pasa, por qué el proyecto usa un solo sistema y quién lo elige, y dónde vuelve a aparecer la misma trampa, que no es sólo el largo. Al final, la ficha de capa tiene su sistema declarado y la unidad de cada largo, y pasa la regla de revisión del complemento: una geometría sin SRC o un largo sin unidad no pasan.

#### 2. Definición

**¿Por qué el largo de mi tramo dio 0,05?**

**Respuesta: porque la base mide en la unidad del SRC en que está guardada la línea, y en EPSG:4326 esa unidad es el grado; el número es correcto, pero no son metros.**

Un **sistema de referencia de coordenadas (SRC)** es el «método que asocia coordenadas numéricas con una posición sobre la Tierra» (Plan de Trabajo de la PPS, Anexo I, Glosario). Sin él, `-58.4 -34.6` son dos números; con él, son una longitud y una latitud en grados, o unos metros sobre un plano. Cada sistema tiene un código **EPSG**, el número con que está registrado; en la base, cada geometría guarda ese número como su **SRID**. Qué es un sistema proyectado, qué es una faja y cómo se mide sobre el elipsoide con `geography` lo explica la guía 1 en [T-N2.2.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-3); aquí basta con esto: EPSG:4326 (WGS 84) da grados, y EPSG:5348 (POSGAR 2007, faja 6) da metros. Resuelve medir. La documentación de PostGIS lo dice sin vueltas: «The units for spatial reference 4326 are degrees», y si se tratan esas coordenadas como si fueran de un plano, «measurements of distance, length and area will be nonsensical» (taller *Geography* de PostGIS). En EJ-N9.2, la misma línea da 0,0539 en 4326, 5.095,457 m en 5348 y 5.094,459 m como `geography` (parte 4, paso 2). **Qué no es:** la unidad de la columna, que se pueda cambiar con una etiqueta. Escribir «metros» al lado del 0,05 no lo convierte: hay que transformar la geometría a otro sistema o medirla de otra manera. Tampoco es un formato de archivo: un mismo archivo KMZ o una misma tabla pueden estar en cualquier sistema ([T-N9.2.4](#t-n9-2-4)).

**¿Cuántos sistemas usa el proyecto, y quién elige cuál?**

**Respuesta: uno solo para todas las geometrías, que no elige el practicante: se acuerda con el que el organismo ya usa en QGIS, y hoy es un dato a completar.**

El Plan de Trabajo de la PPS lo fija así: «Todas las geometrías usan un único sistema de referencia de coordenadas (SRC), acordado con el que el organismo usa hoy en QGIS […] (dato a completar)» (Anexo C), y lo pone entre los insumos que entrega el organismo (Anexo H, fila 8). Resuelve que todas las capas se puedan cruzar sin convertir nada, y que el técnico vea en QGIS lo mismo que guarda la base. Mientras el organismo no complete el dato, los ejemplos de las guías usan un sistema ILUSTRATIVO, el mismo en todas: se guarda en EPSG:4326 y se mide en EPSG:5348. Lo fijó la guía 1 con EJ-N2.10, sobre la línea del tramo sintético de EJ-N6.6, y este capítulo no elige otro. Por qué 5348 sirve para medir lo explica la misma página de PostGIS: «If your data is geographically compact (contained within a state, county or city), use the geometry type with a Cartesian projection that makes sense with your data»; la faja 6 cubre la zona de la línea del ejemplo (guía 1, [T-N2.2.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-3), paso 6). **Qué no es:** un detalle de cada capa. Si la capa de tramos está en un sistema y la de bacheos en otro, cada cruce pide una conversión y cada error de conversión pasa sin aviso (falla F4, en la parte 4).

**¿Qué cuentas necesitan metros, y cuáles dan lo mismo en cualquier sistema?**

**Respuesta: las que miden (largos, distancias, áreas, radios) necesitan un sistema en metros o `geography`; las que sólo preguntan por una relación (si dos geometrías se cruzan o se tocan) dan lo mismo.**

**Reproyectar** es transformar una geometría de un sistema a otro, con `ST_Transform(geometría, código)`. Resuelve no reproyectar por las dudas ni olvidarse cuando hace falta. La trampa no es sólo el largo: una pregunta como «¿hay algo a menos de 20 m?», escrita con `ST_DWithin(a, b, 20)` sobre geometrías en 4326, pregunta «a menos de 20 grados»; en EJ-N9.2, un punto a 799,2 m del tramo «pasa» (paso 6). En cambio, si dos líneas se cruzan da verdadero en 4326 y en 5348 (paso 7). **Qué no es:** una regla de rendimiento ni de estilo; es una regla de corrección: un radio en la unidad equivocada no da un error, da un resultado falso.

Términos de apoyo: **EPSG**, **SRID** (el número del SRC que guarda cada geometría en la base), **reproyectar**, **WGS 84** (el sistema mundial de longitud y latitud, en grados, que usan el GPS y Google Earth). SRC ya está en el glosario del caso.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E1 | Quien consulta ve el largo del dibujo con su unidad; el número sale de la base, medido en metros | C3: en el compromiso no hay geometría ni SRC; el sistema se declara cuando entra la columna (Bloque 1) |
| E2 | No aplica en el compromiso: el bacheo se ubica por progresiva. Con el mapa, su punto va en el mismo sistema que el tramo | C3: igual que E1 |
| E3 | El técnico trabaja en QGIS en el sistema del proyecto; la columna rechaza una línea en otro sistema (F3), pero acepta en silencio una sin sistema (F4) | C5: datos de otras fuentes (un KMZ, [T-N9.2.4](#t-n9-2-4)) pueden venir en otro sistema |
| E4 | No aplica: el sistema viaja con la columna y con `spatial_ref_sys` de la imagen | — |
| E5, E6 | No aplica en este tema; el radio de [T-N9.5.3](#t-n9-5-3) es la misma trampa de la distancia (paso 6) | — |
| E7 | «Pedir al organismo el SRC que usa en QGIS» va en la lista antes de crear la columna; hasta entonces, el ILUSTRATIVO | — |

#### 4. Ejemplos concretos

**EJ-N9.2 (ver [T-N9.2.1](#t-n9-2-1)).** De ese ejemplo, esta sección usa el encabezado y los pasos 1, 2, 6 y 7 de `src/medir.sql`, y las fallas F3 a F5. La orden para correrlo es la de [T-N9.2.1](#t-n9-2-1), parte 4.

**El encabezado y el paso 1: los dos sistemas, como los trae la base.** La tabla `spatial_ref_sys` de PostGIS guarda la definición de cada sistema:

```sql
-- EJ-N9.2 · Medir el tramo: en grados, en metros sobre el plano de la faja y en metros sobre el elipsoide.
\pset null '(sin dato)'

\echo '== 1 · los dos sistemas de referencia, como los trae la base (spatial_ref_sys)'
SELECT auth_name || ':' || auth_srid AS src,
       split_part(srtext, '"', 2)     AS nombre,
       proj4text
FROM spatial_ref_sys WHERE srid IN (4326, 5348) ORDER BY srid;
```

```text
    src    |          nombre           |                                                     proj4text                                                     
-----------+---------------------------+-------------------------------------------------------------------------------------------------------------------
 EPSG:4326 | WGS 84                    | +proj=longlat +datum=WGS84 +no_defs 
 EPSG:5348 | POSGAR 2007 / Argentina 6 | +proj=tmerc +lat_0=-90 +lon_0=-57 +k=1 +x_0=6500000 +y_0=0 +ellps=GRS80 +towgs84=0,0,0,0,0,0,0 +units=m +no_defs 
(2 rows)
```

La columna `proj4text` es la definición técnica del sistema. Dos partes alcanzan para leerla: `+proj=longlat` (4326 es longitud y latitud, en grados) y `+units=m` (5348 está en metros).

**Paso 2: el largo, de tres maneras.** Es la consulta del paso 6 de [T-N2.2.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-3), con las mismas cifras: 0,0539 grados en 4326, 5.095,457 m en 5348 y 5.094,459 m como `geography`; las dos medidas en metros difieren en menos de un metro sobre unos 5 km (0,0196 %, `SALIDA.md` §4). Para esta línea cualquiera de las dos sirve, y la ficha dice cuál se usó.

**Paso 6: «a menos de 20».** El punto de prueba es ILUSTRATIVO:

```sql
\echo '== 6 · «a menos de 20»: en 4326 el 20 son grados; con geography, metros'
-- Un punto de prueba a unos 800 m del tramo (ILUSTRATIVO).
WITH p AS (SELECT ST_GeomFromText('POINT(-58.38 -34.6)', 4326) AS g)
SELECT round(ST_Distance(t.geometria::geography, p.g::geography)::numeric, 1) AS distancia_m,
       ST_DWithin(t.geometria, p.g, 20)                                        AS a_menos_de_20_en_4326,
       ST_DWithin(t.geometria::geography, p.g::geography, 20)                  AS a_menos_de_20_m
FROM tramo t, p WHERE t.codigo = 'RN99990020';
```

```text
 distancia_m | a_menos_de_20_en_4326 | a_menos_de_20_m 
-------------+-----------------------+-----------------
       799.2 | t                     | f
(1 row)
```

`t` es verdadero y `f`, falso. La misma pregunta, con el mismo 20, da verdadero en grados y falso en metros.

**Paso 7: lo que no pide reproyectar.**

```sql
\echo '== 7 · lo que no pide reproyectar: si dos geometrías se cruzan da lo mismo en 4326 y en 5348'
WITH cruce AS (SELECT ST_GeomFromText('LINESTRING(-58.38 -34.58, -58.37 -34.64)', 4326) AS g)
SELECT ST_Intersects(t.geometria, cruce.g)                                         AS se_cruzan_en_4326,
       ST_Intersects(ST_Transform(t.geometria, 5348), ST_Transform(cruce.g, 5348)) AS se_cruzan_en_5348
FROM tramo t, cruce WHERE t.codigo = 'RN99990020';
```

```text
 se_cruzan_en_4326 | se_cruzan_en_5348 
-------------------+-------------------
 t                 | t
(1 row)
```

**Las fallas F3 a F5** (el archivo `src/fallas.sql` está entero en [T-N9.2.1](#t-n9-2-1)). En la salida capturada, el mensaje de error de F3 aparece debajo del título de F4: `psql` escribe los errores por un canal y el resto por otro, y al juntarlos se desordenan. Se lee así: F3 da el error de sistema y el código `22023`; F4 da `INSERT 0 1`, el código `00000` y la consulta del sistema guardado.

```text
== F3 · una línea en otro sistema (5348, en metros) en la columna de 4326
SQLSTATE: 22023
== F4 · la misma línea sin sistema declarado (SRID 0)
psql:/ej/src/fallas.sql:17: ERROR:  Geometry SRID (5348) does not match column SRID (4326)
INSERT 0 1
SQLSTATE: 00000
   codigo   | srid_guardado 
------------+---------------
 RN99990040 |          4326
(1 row)

DELETE 1
== F5 · una línea en metros (como de 5348) sin sistema declarado (SRID 0)
INSERT 0 1
SQLSTATE: 00000
   codigo   | srid_guardado |                 como_quedo                  
------------+---------------+---------------------------------------------
 RN99990040 |          4326 | LINESTRING(6460000 6170000,6464500 6166700)
(1 row)

DELETE 1
```

F3 es la defensa: una línea que dice estar en 5348 no entra en una columna de 4326. F4 es el agujero: una línea **sin** sistema declarado (SRID 0) entra, y la columna le pone el suyo, 4326, sin avisar. F4 lleva longitud y latitud. F5 lleva coordenadas en metros (`6460000 6170000`, valores ILUSTRATIVOS, como los de 5348) sin sistema declarado: la columna hace lo mismo y las guarda como si fueran grados, con SRID 4326 y los mismos números, porque el control compara el SRID y no los valores. La guía 1 vio lo mismo en EJ-N2.10. Por eso la lista de la parte 7 pide que toda geometría que llega de afuera traiga su sistema declarado.

#### 5. Preguntas guía

- ¿Qué SRC usa el organismo, quién lo confirma y qué escribís en la ficha mientras tanto?
  *Pista:* parte 2, la segunda pregunta, y la fila «SRC» del ejemplo de la parte 7.
- Un compañero escribe una consulta que busca los bacheos «a menos de 50» de un tramo, con las geometrías en 4326. ¿Qué devuelve, y cómo la corregís?
  *Pista:* parte 2, la tercera pregunta, y el paso 6 de la parte 4.
- ¿Cuándo no hace falta reproyectar?
  *Pista:* parte 2, la tercera pregunta, y el paso 7 de la parte 4.
- Llega una línea con coordenadas como `6460000 6170000` (valores ILUSTRATIVOS) y nadie dice en qué sistema están. ¿Qué hace la base si la guardás así, y qué le pedís a quien la mandó?
  *Pista:* parte 4, las fallas F4 y F5 y el párrafo que las explica.
- ¿Cuándo no aplica? Cuando la geometría no se mide ni se cruza con otra de otro origen: para dibujarla sola en el mapa, el sistema sólo tiene que estar declarado.
  *Pista:* parte 2, la tercera pregunta: qué cuentas piden metros.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «El tramo mide 0,05» | «El tramo mide 0,05 grados en EPSG:4326; en metros, 5.095 m en EPSG:5348 y 5.094 m como `geography`» |
| `ST_DWithin(t.geometria, b.geometria, 50)` con geometrías en 4326 | `ST_DWithin(t.geometria::geography, b.geometria::geography, 50)`: 50 m |
| Cada capa en el sistema que traía su archivo de origen | Un solo sistema para todas, el que confirma el organismo, declarado en cada columna |
| `ST_GeomFromText('LINESTRING(…)')`, sin sistema | `ST_GeomFromText('LINESTRING(…)', 4326)`, con el sistema declarado |

**Antipatrones.** Ponerle «m» a un número que salió de una geometría en grados. Elegir el sistema del proyecto por comodidad del practicante. Mezclar en una misma consulta geometrías de dos sistemas sin transformar una. Confiar en que la base avisa si falta el sistema (F4 muestra que no).

**Puntos clave.**
- El SRC dice qué significan los números de una geometría, y con eso, en qué unidad mide la base.
- Un solo sistema para todo el proyecto, el que confirma el organismo; hasta entonces, el ILUSTRATIVO de la guía 1.
- Medir pide metros; preguntar si dos geometrías se cruzan, no.
- Una geometría sin sistema declarado entra sin aviso.

#### 7. Anexo

**Los campos de sistema y unidad de la ficha de capa** (la ficha entera, en [T-N9.2.1](#t-n9-2-1), parte 7):

| Campo | Pregunta que lo completa | Capa del tramo sintético (EJ-N9.2) |
| --- | --- | --- |
| SRC en que se guarda | ¿Qué código EPSG declara la columna? | EPSG:4326 (WGS 84, grados). ILUSTRATIVO |
| SRC en que se mide | ¿En qué sistema, o con qué tipo, se calculan los metros? | EPSG:5348 (POSGAR 2007, faja 6) o `geography`. ILUSTRATIVO |
| Quién lo confirma | ¿Quién del organismo da el dato, y cuándo? | El organismo, con el SRC que usa en QGIS (Plan, Anexo H, fila 8). Dato a completar |
| Unidad del largo | ¿En qué unidad está cada largo de la ficha? | Largo por progresivas, en km; largo del dibujo, en m |

**Lista de verificación: geometría aceptable.** Es el criterio del complemento: una geometría sin SRC declarado o un largo sin unidad no pasan la revisión.
- [ ] La columna declara su sistema, con un código EPSG.
- [ ] El sistema es el del proyecto, o lleva la marca ILUSTRATIVO mientras el organismo no lo confirme.
- [ ] Todo largo, distancia o radio dice su unidad, y está calculado en metros (sistema proyectado o `geography`).
- [ ] Toda geometría que llega de afuera trae su sistema declarado (F4).
- [ ] Las consultas que miden no usan un número en grados como si fueran metros (paso 6).

**Fuentes.** PostGIS, taller *Introduction to PostGIS*, capítulo *Geography*, [postgis.net/workshops/postgis-intro/geography.html](https://postgis.net/workshops/postgis-intro/geography.html), consultado el 2026-12-09. Repositorio de guías: `Ejemplos/Complementos/Mapas/EJ-N9.2-Largo-En-Metros/` (`src/medir.sql`, `src/fallas.sql`, `SALIDA.md`), corrida del 2026-12-09. Plan de Trabajo de la PPS, Anexo C, Anexo H (fila 8) y Anexo I (Glosario).

<a id="t-n9-2-4"></a>
### T-N9.2.4 KML y KMZ

Marca PPS: esencial (relevamiento con geometría) · Escenarios: E3 · Ejemplos: EJ-N9.3 (AC)

#### 1. Resumen ejecutivo

**Qué se aprende.** A reconocer el archivo en que llega la red vial del organismo, a abrirlo en QGIS sin convertirlo, a anotar lo que trae (sistema, tipos, altura, estilo, atributos) y a saber qué de todo eso entra en la capa del tramo y qué no.

**Qué se necesita.** Docker, las imágenes `qgis/qgis:3.44.16-noble` (unos 3,8 GB) y `postgis/postgis:18-3.7`, y la ficha de capa del tramo ([T-N9.2.1](#t-n9-2-1) y [T-N9.2.3](#t-n9-2-3)).

El organismo no empieza de cero: su red ya está dibujada. El Plan de Trabajo de la PPS cuenta cómo trabaja hoy: «las líneas se dibujan en QGIS, por la cantidad de herramientas disponibles, o en Google Earth, y después se exportan a QGIS» (§2.1). Y la red que hay que cargar llega en archivos KMZ, exportados del sistema vigente del organismo (el SAER, en el Plan: el sistema que el organismo quiere reemplazar; ver [T-N7.2.1](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-2-1)). Antes de importar nada, el técnico necesita abrir esos archivos y entender qué traen. Esta sección arma un KMZ sintético, lo abre con QGIS 3.44.16 en un contenedor, pega su línea en el tramo que no tenía dibujo con la cuenta del técnico, y muestra la falla que aparece en el camino: la altura. La 3.44.16 es la LTR (*Long Term Release*, la de soporte extendido) vigente según la hoja de ruta de QGIS: «Currently available binaries: LTR 3.44.16 and Latest 4.4.0» (QGIS, *Roadmap*).

#### 2. Definición

**¿En qué archivo llega la red del sistema vigente?**

**Respuesta: en un KMZ, un archivo comprimido (ZIP) que lleva adentro un KML, el texto que describe lugares y líneas en longitud, latitud y altura sobre WGS 84.**

El Plan define el formato en su glosario: «Formato estandarizado por el Open Geospatial Consortium para describir lugares y geometrías en longitud, latitud y altura sobre WGS84; KMZ es su versión comprimida, la que exporta Google Earth» (Anexo I). El **Open Geospatial Consortium** (OGC) es la organización que publica estándares de información geográfica. La documentación de KML de Google describe el paquete: un KMZ «consists of a main KML file and zero or more supporting files», «packaged using a Zip utility into one unit, called an archive», y «By default, the main KML file is named doc.kml» (*KMZ Files*). Dentro del KML, cada línea (`<LineString>`) lleva en `<coordinates>` «Two or more coordinate tuples, each consisting of floating point values for longitude, latitude, and altitude», y «The altitude component is optional» (*KML Reference*, ficha de `<LineString>`). La misma referencia, en la ficha del anillo que cierra un polígono (`<LinearRing>`), dice que las coordenadas van «in decimal degrees only». Las dos fuentes coinciden: las coordenadas de un KMZ están en WGS 84, en grados ([T-N9.2.3](#t-n9-2-3)), y al pegarlas en una capa de otro sistema hay que convertirlas. **KML** es la sigla de *Keyhole Markup Language*; **XML**, el formato de texto con etiquetas en que está escrito. Resuelve que la red ya dibujada se pueda llevar a otro programa sin volver a dibujarla. **Qué no es:** GeoJSON, el formato de texto en que la API entrega la capa al mapa del panel ([T-N9.4.7](#t-n9-4-7)). Los dos describen geometrías, pero el KMZ es el archivo de intercambio con Google Earth y el sistema vigente; GeoJSON es el que el sistema produce para su propio mapa.

**¿Qué trae el archivo que la capa de la base no guarda?**

**Respuesta: la altura de cada vértice, el estilo de cada elemento (color, ancho), su nombre y descripción, y elementos de varios tipos mezclados en el mismo archivo.**

Resuelve no perder ni inventar datos al pasar del archivo a la capa. En EJ-N9.3, el KMZ sintético trae una línea con altura (12, 14 y 15) y un punto, en un solo archivo; la capa del tramo guarda un solo tipo, sin altura ([T-N9.2.1](#t-n9-2-1)). Si se pega la línea con su altura, la base la rechaza: «Geometry has Z dimension but column does not» (parte 4, intento 1). La **dimensión Z** es la altura; una geometría con altura se nombra con una Z al final (`LineStringZ`). El Plan agrega que los KMZ reales del organismo traen, además de la línea, «la ruta, la zona, la superficie, el nombre del tramo y las progresivas», y que los armados a mano «traen menos datos» (Anexo H, fila 8). El sintético no los trae: sólo nombre y descripción. **Qué no es:** basura que se tira sin mirar. Qué hacer con la altura y con el sistema al pegar entre capas no lo decide este complemento: el Plan dice que eso «se comprueba en la tarea 7 con un archivo real» (Anexo C).

**¿Hace falta convertir el archivo para trabajar con él?**

**Respuesta: para verlo y usarlo en QGIS, no: QGIS lo abre directo y lo separa en una capa por tipo de geometría; para llevar una línea a la capa del tramo, hay que adaptarla a la capa (sin altura y en su sistema).**

QGIS abre el KMZ con **GDAL**, la biblioteca de lectura de formatos geográficos que trae adentro; en EJ-N9.3 lo abre su lector **LIBKML** y ve una capa de tipo mixto que parte en dos subcapas, `PointZ` y `LineStringZ` (parte 4, «abrir»). El Plan lo pide así: QGIS «abre sin programar los archivos KMZ que exporta Google Earth» (§2.4). Resuelve el flujo de hoy sin escribir código: el técnico abre el archivo, copia la línea y la pega en el tramo. **Qué no es:** importar el archivo al sistema. Que el sistema lea el KMZ por su cuenta es otra cosa, que el organismo dejó como mejora opcional y que se mide en [T-N9.2.5](#t-n9-2-5).

Términos de apoyo: **KML**, **KMZ**, **OGC**, **XML**, **ZIP**, **GDAL**, **dimensión Z**, **subcapa**, **PyQGIS** (la forma de manejar QGIS desde Python, con los mismos objetos que usa el programa de escritorio). WGS 84 y SRC, en [T-N9.2.3](#t-n9-2-3).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E3 | El técnico abre el KMZ en QGIS, copia la línea y la pega en el tramo con su cuenta; la base deja autor y fecha | C5: el tramo que recibe la línea no tenía dibujo; un KMZ armado a mano trae menos atributos que uno exportado del sistema vigente. C3: es del Bloque 2 (I7, «KMZ en QGIS», marco de referencia, [§5](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)) |
| E1, E2 | No aplica: el alta de tramos y bacheos desde el panel no usa archivos | — |
| E4 | No aplica: levantar el sistema desde cero no lee archivos KMZ | — |
| E5, E6 | No aplica: la captura en el camino no produce KMZ | — |
| E7 | «Abrir un KMZ sintético y anotar su SRC» es la primera actividad del Bloque 2, antes de pensar en importar | — |

En C1, el método tradicional y el de SDD difieren en dónde se escribe el criterio: con el tradicional, como criterio de aceptación de la historia, por ejemplo «dado un KMZ, cuando el técnico lo abre en QGIS, entonces ve las líneas de la ruta» (ILUSTRATIVO); con SDD, la misma necesidad como requisito de la especificación (guía 5).

#### 4. Ejemplos concretos

**EJ-N9.3 (AC).** Demuestra que un KMZ es un ZIP con un KML adentro, en WGS 84; que QGIS lo abre sin convertirlo; qué trae que la capa no guarda; y el pegado de la línea en el tramo que no tiene dibujo, con la cuenta del técnico, comprobado con una consulta que muestra capa, autor y fecha. Falla provocada: la línea con altura no entra en la columna sin altura. Precondiciones: bash, Docker Engine y las imágenes `qgis/qgis:3.44.16-noble` y `postgis/postgis:18-3.7`; no hace falta QGIS instalado. Resultado esperado: la base acepta la línea sin altura, con autor `tecnico`; la captura del mapa no es de un solo color; las comprobaciones, en verde. La versión la fija la hoja de ruta (parte 1) y la confirma la corrida. Dónde: `Ejemplos/Complementos/Mapas/EJ-N9.3-KMZ-En-QGIS/` del repositorio de guías (`README.md`, `src/`, `tests/`, `capturas/red-en-qgis.png`, `SALIDA.md`); corrida del 2026-12-09 con `qgis/qgis:3.44.16-noble`, digest `sha256:6d433106…284c` (QGIS 3.44.16-Solothurn, GDAL 3.8.4, PROJ 9.4.0), y `postgis/postgis:18-3.7` (la de EJ-N9.2), con Docker Engine 29.10.1.

Corre dos contenedores: la base, sin red, y QGIS sin pantalla, en la red de la base, que sólo ve la base y no sale a internet, así que no pide teselas de fondo. Desde la raíz del repositorio de guías:

```bash
bash Ejemplos/Complementos/Mapas/EJ-N9.3-KMZ-En-QGIS/correr.sh
```

Si se corta antes del final, la base queda corriendo y se para con `docker stop guias-ej-n9-3-pg`. En un QGIS de escritorio, el mismo recorrido es abrir `src/red-sintetica.kmz` como capa vectorial, anotar su SRC y su tipo, conectar la base con la cuenta del técnico, copiar la línea y pegarla en el tramo `RN99990030`; los nombres de los menús no se capturaron (SIN VERIFICAR).

**`src/doc.kml`**, el KML sintético, entero. Es ILUSTRATIVO: no es una ruta real. El color del estilo va en el orden de KML, transparencia, azul, verde y rojo, así que `ff0000ff` es rojo opaco:

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!-- EJ-N9.3 · Una red sintética, como la exportaría Google Earth. ILUSTRATIVA: no es una ruta real. -->
<kml xmlns="http://www.opengis.net/kml/2.2">
  <Document>
    <name>Red sintética (ILUSTRATIVA)</name>
    <Style id="linea-roja">
      <LineStyle><color>ff0000ff</color><width>4</width></LineStyle>
    </Style>
    <Placemark>
      <name>RN99990030</name>
      <description>Tramo de 12,5 a 20 km, dibujado en Google Earth</description>
      <styleUrl>#linea-roja</styleUrl>
      <LineString>
        <tessellate>1</tessellate>
        <altitudeMode>clampToGround</altitudeMode>
        <coordinates>-58.35,-34.62,12 -58.33,-34.635,14 -58.31,-34.65,15</coordinates>
      </LineString>
    </Placemark>
    <Placemark>
      <name>Puente (sintético)</name>
      <description>Un punto en el mismo archivo que la línea</description>
      <Point>
        <coordinates>-58.33,-34.635,14</coordinates>
      </Point>
    </Placemark>
  </Document>
</kml>
```

Cada `Placemark` es un elemento; `-58.35,-34.62,12` es longitud, latitud y altura. `src/armar-kmz.py` lo comprime en `src/red-sintetica.kmz`, con la entrada llamada `doc.kml`, como lo deja Google Earth.

**`src/base.sql`**, la base de prueba, entera. El autor y la fecha los pone un disparador (una función que la base corre sola antes de cada alta o cambio), con la cuenta que escribe y el reloj del servidor; ese mecanismo es ILUSTRATIVO, porque en el caso lo decide el registro de decisión (el ADR que nombra el código) de la guía 1 ([T-N1.7.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2)). Las cuentas y sus permisos son de [T-N9.3.2](#t-n9-3-2):

```sql
-- EJ-N9.3 · La base de prueba: la capa de tramos y la cuenta con que edita el técnico.
-- Datos ILUSTRATIVOS. Autor y fecha con un disparador: mecanismo ILUSTRATIVO (en el caso lo decide el ADR
-- de la guía 1); aquí sólo sirve para ver quién y cuándo pegó la línea.
\set ON_ERROR_STOP 1
CREATE EXTENSION IF NOT EXISTS postgis;

CREATE TABLE tramo (
    id              serial PRIMARY KEY,
    codigo          text NOT NULL UNIQUE,
    prog_inicio_km  numeric(8,3) NOT NULL,
    prog_fin_km     numeric(8,3) NOT NULL,
    geometria       geometry(LineString, 4326),
    modificado_por  text NOT NULL DEFAULT current_user,
    modificado_el   timestamptz NOT NULL DEFAULT now()
);

CREATE FUNCTION marcar_autor() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
    NEW.modificado_por := current_user;
    NEW.modificado_el  := now();
    RETURN NEW;
END $$;
CREATE TRIGGER tramo_autor BEFORE INSERT OR UPDATE ON tramo
    FOR EACH ROW EXECUTE FUNCTION marcar_autor();

INSERT INTO tramo (codigo, prog_inicio_km, prog_fin_km, geometria) VALUES
    ('RN99990020', 0,    12.5, ST_GeomFromText('LINESTRING(-58.4 -34.6, -58.35 -34.62)', 4326)),
    ('RN99990030', 12.5, 20,   NULL);

-- La cuenta del técnico: lee la capa y sólo puede cambiar la geometría.
-- La contraseña llega del entorno (TECNICO_PASSWORD); no queda escrita en ningún archivo.
\getenv tecnico_pw TECNICO_PASSWORD
CREATE ROLE tecnico LOGIN PASSWORD :'tecnico_pw';
GRANT SELECT ON tramo TO tecnico;
GRANT UPDATE (geometria) ON tramo TO tecnico;

SELECT codigo, geometria IS NULL AS sin_geometria, modificado_por FROM tramo ORDER BY codigo;
```

**Abrir el KMZ: lo que ve QGIS** (`src/abrir-kmz.py`; salida de `SALIDA.md` §6, recortada al KMZ):

```text
controlador de GDAL que abre el KMZ: LIBKML
capa del archivo: «Red sintética (ILUSTRATIVA)» · tipo declarado Unknown (any) · 2 elementos · SRC WGS 84 (EPSG:4326)
  campos: ['Name', 'description', 'timestamp', 'begin', 'end', 'altitudeMode', 'tessellate', 'extrude', 'visibility', 'drawOrder', 'icon']

subcapas que ve QGIS, una por tipo de geometría:
  - «Red sintética (ILUSTRATIVA)» · PointZ · 1 elementos · uri /ej/src/red-sintetica.kmz|layername=Red sintética (ILUSTRATIVA)|geometrytype=Point25D
  - «Red sintética (ILUSTRATIVA)» · LineStringZ · 1 elementos · uri /ej/src/red-sintetica.kmz|layername=Red sintética (ILUSTRATIVA)|geometrytype=LineString25D

KMZ: línea · proveedor ogr · válida True · SRC EPSG:4326 · tipo LineStringZ · 1 elementos
  «RN99990030» · LineStringZ · LineString Z (-58.35 -34.62 12, -58.33 -34.635 14, -58.31 -34.65 15)
    altura de cada vértice: [12.0, 14.0, 15.0]
```

Lo que hay que anotar: el sistema (EPSG:4326), que el archivo mezcla dos tipos («Unknown (any)») y QGIS los separa, que la línea trae altura y qué campos trae. Es la ficha del archivo, antes de tocar la base.

**Pegar la línea como técnico: `src/pegar-linea.py`**, entero. Abre el proyecto `src/red.qgs` (que arma antes `src/armar-proyecto.py` con las dos subcapas y la capa `tramo` de PostGIS), pega la línea en `RN99990030` y exporta el mapa a PNG. La cuenta llega por las variables `PGUSER` y `PGPASSWORD`, así que el proyecto no guarda contraseñas. `comun.py`, con el arranque de QGIS sin pantalla, está en la misma carpeta:

```python
"""EJ-N9.3 · Abre red.qgs, pega la línea del KMZ en el tramo que no tiene dibujo (como el técnico,
con su cuenta) y exporta el mapa a PNG. Uso: python3 pegar-linea.py <captura.png>"""
import sys

from qgis.core import (QgsCoordinateReferenceSystem, QgsFeatureRequest, QgsGeometry,
                       QgsMapRendererSequentialJob, QgsMapSettings, QgsProject, QgsWkbTypes)
from qgis.PyQt.QtCore import QSize
from qgis.PyQt.QtGui import QColor

import comun

CAPTURA = sys.argv[1]
app = comun.iniciar()
proyecto = QgsProject.instance()
print("proyecto abierto:", proyecto.read(comun.PROYECTO), proyecto.fileName())
for capa in proyecto.mapLayers().values():
    print("  ", comun.describir(capa))

linea = proyecto.mapLayersByName(comun.CAPA_KMZ_LINEA)[0]
tramos = proyecto.mapLayersByName(comun.CAPA_TRAMOS)[0]

origen = next(linea.getFeatures())
g = QgsGeometry(origen.geometry())
print("línea del KMZ:", QgsWkbTypes.displayString(g.wkbType()), g.asWkt(5))

pedido = QgsFeatureRequest().setFilterExpression("\"codigo\" = 'RN99990030'")
destino = next(tramos.getFeatures(pedido))
print("tramo de destino:", destino["codigo"], "· tiene dibujo:", destino.hasGeometry())

# Intento 1: la línea tal como viene del KMZ, con altura.
tramos.startEditing()
print("intento 1 · changeGeometry con altura:", tramos.changeGeometry(destino.id(), g))
ok1 = tramos.commitChanges()
print("intento 1 · commitChanges:", ok1)
for e in tramos.commitErrors():
    print("   ", e)
ok = ok1
if not ok1:
    tramos.rollBack()
    # Intento 2: sin la altura, que la capa de destino no tiene.
    g2 = QgsGeometry(g)
    g2.get().dropZValue()
    print("intento 2 · la línea sin altura:", QgsWkbTypes.displayString(g2.wkbType()), g2.asWkt(5))
    tramos.startEditing()
    print("intento 2 · changeGeometry:", tramos.changeGeometry(destino.id(), g2))
    ok = tramos.commitChanges()
    print("intento 2 · commitChanges:", ok)
    for e in tramos.commitErrors():
        print("   ", e)

tramos.reload()
tramos.updateExtents()
for f in tramos.getFeatures():
    print(f"  {f['codigo']} · {f.geometry().asWkt(5) if f.hasGeometry() else '(sin dibujo)'} · "
          f"autor {f['modificado_por']} · {f['modificado_el'].toString('yyyy-MM-dd HH:mm:ss t')}")

# La captura: el mapa del proyecto, sin fondo de calles (ninguna tesela de internet).
ajustes = QgsMapSettings()
ajustes.setLayers([proyecto.mapLayersByName(comun.CAPA_KMZ_PUNTO)[0], linea, tramos])
ajustes.setDestinationCrs(QgsCoordinateReferenceSystem("EPSG:4326"))
extension = tramos.extent()
extension.combineExtentWith(linea.extent())
extension.grow(0.01)
ajustes.setExtent(extension)
ajustes.setOutputSize(QSize(900, 600))
ajustes.setBackgroundColor(QColor(255, 255, 255))
trabajo = QgsMapRendererSequentialJob(ajustes)
trabajo.start()
trabajo.waitForFinished()
imagen = trabajo.renderedImage()
guardada = imagen.save(CAPTURA, "PNG")
colores = {imagen.pixel(x, y) for x in range(0, imagen.width(), 2) for y in range(0, imagen.height(), 2)}
print(f"captura: {CAPTURA} · guardada {guardada} · {imagen.width()}×{imagen.height()} · "
      f"colores distintos (un píxel de cada 2×2): {len(colores)}")

proyecto.clear()
app.exitQgis()
sys.exit(0 if ok and guardada and len(colores) > 1 else 1)
```

**La falla provocada y el segundo intento** (`SALIDA.md` §3 y §6):

```text
intento 1 · changeGeometry con altura: True
intento 1 · commitChanges: False
    ERROR: 1 geometries not changed.
    
  Provider errors:
        PostGIS error while changing geometry values: ERROR:  Geometry has Z dimension but column does not
    
intento 2 · la línea sin altura: LineString LineString (-58.35 -34.62, -58.33 -34.635, -58.31 -34.65)
intento 2 · changeGeometry: True
intento 2 · commitChanges: True
    SUCCESS: 1 geometries were changed.
```

QGIS acepta el cambio mientras se edita, y la base lo rechaza al guardar. El guion descarta la altura y vuelve a guardar. Qué hace con la altura el botón de pegar del escritorio no se probó: SIN VERIFICAR. Como el KMZ y la capa están los dos en 4326, al pegar no hubo cambio de sistema; con un sistema del proyecto distinto, tampoco se probó.

**La consulta: capa, autor y fecha** (`tests/comprobar.sql`, la consulta; después, sus comprobaciones):

```sql
SELECT 'tramo'                                      AS capa,
       codigo,
       modificado_por                               AS autor,
       to_char(modificado_el AT TIME ZONE 'UTC', 'YYYY-MM-DD HH24:MI:SS') || ' UTC' AS fecha,
       ST_AsText(geometria, 5)                      AS geometria,
       ST_NDims(geometria)                          AS dimensiones,
       ST_SRID(geometria)                           AS srid,
       round(ST_Length(geometria::geography)::numeric, 1) AS largo_m
FROM tramo ORDER BY codigo;
```

```text
 capa  |   codigo   |  autor   |          fecha          |                       geometria                        | dimensiones | srid | largo_m
-------+------------+----------+-------------------------+--------------------------------------------------------+-------------+------+---------
 tramo | RN99990020 | postgres | 2026-12-09 15:30:54 UTC | LINESTRING(-58.4 -34.6,-58.35 -34.62)                  |           2 | 4326 |  5094.5
 tramo | RN99990030 | tecnico  | 2026-12-09 15:31:11 UTC | LINESTRING(-58.35 -34.62,-58.33 -34.635,-58.31 -34.65) |           2 | 4326 |  4952.5
```

`RN99990030` tiene ahora la línea del KMZ, en dos dimensiones, con autor `tecnico` y la fecha del servidor; `RN99990020` no cambió. La captura que exportó QGIS muestra los dos tramos de la base en azul y, encima, la línea del KMZ en rojo con su punto, sin fondo de calles:

![Los tramos de PostGIS y la línea del KMZ en QGIS](../../Ejemplos/Complementos/Mapas/EJ-N9.3-KMZ-En-QGIS/capturas/red-en-qgis.png)

#### 5. Preguntas guía

- Te pasan `red.kmz` y te preguntan en qué sistema está. ¿Qué respondés sin abrirlo, y qué hacés para confirmarlo?
  *Pista:* parte 2, la primera pregunta (las citas de la documentación de KML), y la salida «abrir» de la parte 4.
- ¿Qué trae el KMZ que la capa del tramo no guarda, y qué hacés con cada cosa al pegar la línea?
  *Pista:* parte 2, la segunda pregunta, y la falla provocada de la parte 4.
- El técnico pega la línea y QGIS dice que la edición está bien, pero al guardar falla. ¿Quién rechazó el cambio y por qué?
  *Pista:* parte 4, el intento 1 y el párrafo que lo sigue.
- ¿Cómo comprobás que la línea quedó en el tramo correcto, con quién y cuándo?
  *Pista:* parte 4, la consulta de capa, autor y fecha.
- ¿Cuándo no hace falta convertir el KMZ para trabajar con él? ¿Y cuándo no aplica este tema? No aplica cuando la geometría nace en QGIS o en el sistema: no hay archivo que abrir.
  *Pista:* parte 2, la tercera pregunta, y la cita del flujo actual en la parte 1.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Convertí el KMZ a otro formato para poder verlo» | «Lo abrí directo en QGIS: LIBKML, EPSG:4326, dos subcapas (`PointZ`, `LineStringZ`), altura en cada vértice» |
| Pegar la línea con altura y dar por hecho que entró | Comprobar con la consulta: dos dimensiones, autor `tecnico`, la fecha del servidor |
| «El KMZ trae la red» | «El KMZ trae líneas y puntos, nombre, descripción, estilo y altura; los del organismo, además, ruta, zona, superficie, nombre y progresivas» |

**Antipatrones.** Convertir el archivo antes de mirarlo. Descartar la altura sin anotarlo. Suponer que un KMZ trae un solo tipo de geometría. Guardar la contraseña del técnico en el proyecto `.qgs`.

**Puntos clave.**
- Un KMZ es un ZIP con un `doc.kml`, en WGS 84 y en grados.
- QGIS lo abre directo y lo separa por tipo de geometría.
- La capa del tramo no guarda altura, estilo ni otros tipos: al pegar, se adapta la línea.
- La consulta de capa, autor y fecha es la prueba de que el pegado quedó.

#### 7. Anexo

**Ficha del archivo KMZ.** No tiene archivo propio: se comenta aquí (criterio de este complemento). Se llena al abrir el archivo, antes de pegar nada, y se compara con la ficha de capa de destino ([T-N9.2.1](#t-n9-2-1)).

| Campo | Pregunta que lo completa | En `red-sintetica.kmz` (EJ-N9.3) |
| --- | --- | --- |
| Origen | ¿De dónde salió: exportado del sistema vigente, de Google Earth, armado a mano? | Sintético, armado con `armar-kmz.py`. ILUSTRATIVO |
| SRC | ¿En qué sistema dice estar? | WGS 84 (EPSG:4326) |
| Tipos de geometría | ¿Qué tipos trae, y cuántos elementos de cada uno? | `LineStringZ` (1) y `PointZ` (1) |
| Altura | ¿Trae altura? ¿Qué se hace con ella? | Sí (12, 14, 15). Se descarta: la capa es 2D |
| Atributos | ¿Qué datos trae cada elemento, y cuáles tienen lugar en la capa? | Nombre (= código del tramo) y descripción |
| Destino | ¿A qué capa y a qué elemento va cada geometría? | La línea, al tramo `RN99990030`; el punto, a ninguna |

**Lista de verificación antes de pegar.**
- [ ] El sistema del archivo está anotado y coincide con el de la capa, o se sabe cómo convertirlo.
- [ ] Cada tipo de geometría tiene su capa de destino, o se deja afuera a sabiendas.
- [ ] La altura está anotada, y se sabe si la capa la guarda.
- [ ] Se pega con la cuenta del técnico, no con una cuenta de administración.
- [ ] La consulta de capa, autor y fecha confirma el cambio.

**Fuentes.** Google, documentación de KML: *KMZ Files*, [developers.google.com/kml/documentation/kmzarchives](https://developers.google.com/kml/documentation/kmzarchives), y *KML Reference*, [developers.google.com/kml/documentation/kmlreference](https://developers.google.com/kml/documentation/kmlreference), consultadas el 2026-12-09. QGIS, *Roadmap*, [qgis.org/resources/roadmap](https://qgis.org/resources/roadmap/), consultada el 2026-12-09. Repositorio de guías: `Ejemplos/Complementos/Mapas/EJ-N9.3-KMZ-En-QGIS/` (`src/doc.kml`, `src/base.sql`, `src/pegar-linea.py`, `tests/comprobar.sql`, `capturas/red-en-qgis.png`, `SALIDA.md`), corrida del 2026-12-09. Plan de Trabajo de la PPS, §2.1, §2.4, Anexo C, Anexo H (fila 8) y Anexo I (Glosario).

<a id="t-n9-2-5"></a>
### T-N9.2.5 Leer el KMZ desde código

Marca PPS: complementario (prueba exploratoria) · opcional (importación) · Escenarios: E3 · Ejemplos: EJ-N9.10 (AC)

#### 1. Resumen ejecutivo

**Qué se aprende.** A medir, con una prueba chica y acotada, cuánto costaría que el sistema lea un KMZ y complete la geometría de un tramo, en lugar de que el técnico pegue la línea en QGIS: qué pasos exige, qué cambia en los permisos de la base y qué queda sin medir.

**Qué se necesita.** C# básico, Docker, las imágenes `mcr.microsoft.com/dotnet/sdk:10.0.403` y `postgis/postgis:18-3.7`, y el KMZ de EJ-N9.3 ([T-N9.2.4](#t-n9-2-4)).

El organismo propuso que el sistema importe los KMZ, y lo dejó fuera de lo comprometido: es una mejora opcional. Antes de construirla, el Plan de Trabajo de la PPS pide medirla con una **prueba exploratoria**, un programa pequeño hecho para aprender cuánto cuesta algo, no para quedar en el producto. Esta sección arma esa prueba en C#: lee el KMZ con lo que trae .NET, sin bibliotecas nuevas, carga la línea en un tramo de prueba que no tiene dibujo, y muestra las dos reglas que la base tiene que sostener: nunca reemplazar una geometría existente, y que la cuenta de la aplicación no pueda escribir la geometría. El resultado no es una función nueva: es un informe breve con lo medido.

#### 2. Definición

**¿Cuánto costaría que el sistema lea el KMZ, en lugar de pegar la línea en QGIS?**

**Respuesta: lo dice una prueba exploratoria: un programa chico, en una rama que no se integra, sobre una base de prueba y con un tope de horas, que termina con un informe breve.**

El Plan de Trabajo de la PPS la encarga, en el Bloque 2: «leer un archivo KMZ del organismo y cargar su línea como geometría de un tramo de prueba, en una rama que no se integra, sobre una base de prueba y con un tope de cuatro horas; termina con un informe breve» (Tarea 6). Una **rama que no se integra** es una rama de git cuyo código no se fusiona con la principal: sirve para probar y se descarta (las ramas, en el complemento de Entorno, [U-N6.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-1)). Resuelve decidir con datos: el Plan da para la importación una «estimación previa, sin medición, […] de catorce a veintiséis horas de un practicante» (Anexo A.4), y la prueba existe para reemplazar esa estimación por una medida. **Qué no es:** abrir el KMZ en QGIS ([T-N9.2.4](#t-n9-2-4)), que es el flujo de hoy y no cuesta código. Tampoco es la importación construida: la importación, si el organismo la pide, es opcional y va en el Bloque 3.

**¿Qué pasos exige la lectura, desde el archivo hasta el autor?**

**Respuesta: abrir el archivo y leer sus líneas, convertir sus coordenadas, validarlas, asociar cada línea a su tramo, y dejar que la base registre el autor.**

El Plan nombra los cinco: «lectura del archivo, conversión de coordenadas, validación, asociación al tramo y autor» (Anexo A.4). En EJ-N9.10, cada paso es una parte del código (parte 4): la lectura abre el ZIP con `System.IO.Compression` y el KML con `System.Xml.Linq`, las dos de .NET; la conversión parte cada «longitud,latitud[,altura]» y descarta la altura, sin cambiar de sistema porque el KMZ y la columna están en 4326; la validación rechaza una línea de un solo punto y una coordenada fuera de los grados; la asociación busca la línea cuyo nombre es el código del tramo; y el autor lo pone la base, con la cuenta que escribe. **Qué no es:** «leer el archivo» a secas. Leerlo es el primer paso de cinco, y el más barato: en el ejemplo, el lector entero es un archivo de 69 líneas.

**¿Qué regla no puede romper la importación?**

**Respuesta: completar sólo la geometría de un tramo que no la tiene, sin reemplazar nunca una existente.**

Es la condición con que el organismo propuso la mejora: el sistema «completa con su línea la geometría de un tramo que no la tiene, sin reemplazar nunca una existente» (Anexo A.4). Resuelve que un archivo viejo no pise el dibujo que el técnico corrigió en QGIS. En el ejemplo la cumple la misma orden de escritura, con `AND geometria IS NULL`: si el tramo ya tiene dibujo, la orden no cambia ninguna fila (parte 4, segunda corrida). **Qué no es:** una comprobación previa («primero leo, después escribo»): entre la lectura y la escritura otra cuenta puede cambiar el dato, y la regla se rompería.

**¿Qué cambia en la base si la aplicación importa?**

**Respuesta: alguna cuenta de la aplicación tiene que poder escribir la geometría, que hoy sólo escribe el técnico desde QGIS.**

El Plan lo pide estudiar porque «la aplicación pasaría a escribir la geometría» (Anexo A.4). Las cuentas por vía son de la guía 1, [T-N2.2.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2): la de la aplicación escribe los datos de negocio y no la geometría. En EJ-N9.10, la misma importación con esa cuenta la rechaza la base con `42501: permission denied for table tramo` (parte 4, tercera corrida); la prueba usa otra cuenta, `importador_kmz`, que sólo puede cambiar la geometría. **Qué no es:** un detalle de configuración. Dar ese permiso cambia quién puede tocar el dibujo, y lo decide el diseño de las cuentas ([T-N9.3.2](#t-n9-3-2)), no la prueba.

Términos de apoyo: **prueba exploratoria**, **rama que no se integra**, **ADO.NET** (la forma básica de hablar con una base desde .NET, con órdenes SQL, sin EF Core), **Npgsql** (el proveedor de PostgreSQL para .NET; guía 1, [U-N2.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-2)), **`42501`** (el código de PostgreSQL para «sin permiso»). NetTopologySuite está en la guía 1, [T-N2.2.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-3).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E3 | Mide la alternativa al pegado en QGIS: el sistema completa la línea de un tramo sin dibujo, con autor | C3: la prueba es del Bloque 2; la importación, opcional, del Bloque 3. C5: sólo actúa sobre tramos sin dibujo |
| E1, E2 | No aplica: el alta de tramos y bacheos no lee archivos | — |
| E4 | No aplica: la prueba corre en una base de prueba y no forma parte del sistema que se levanta | — |
| E5, E6 | No aplica: la captura en el camino no produce KMZ | — |
| E7 | La prueba exploratoria es una tarea con tope de horas y un entregable, el informe; su resultado entra a la decisión del organismo | — |

#### 4. Ejemplos concretos

**EJ-N9.10 (AC).** Demuestra la prueba exploratoria entera: leer el KMZ de EJ-N9.3 sin bibliotecas nuevas, cargar su línea en el tramo `RN99990030` de una base de prueba, no reemplazar una geometría existente, y el rechazo de la base cuando escribe la cuenta de la aplicación. Precondiciones: bash, Docker Engine y las imágenes `mcr.microsoft.com/dotnet/sdk:10.0.403` y `postgis/postgis:18-3.7`; el KMZ de EJ-N9.3, que se lee por ruta relativa, sin copiarlo. Resultado esperado: la primera carga da `Cargada`, la segunda `YaTeniaGeometria`, la de la cuenta de la aplicación `42501`, y las 10 pruebas en verde. Dónde: `Ejemplos/Complementos/Mapas/EJ-N9.10-Leer-KMZ/` del repositorio de guías (`README.md`, `src/`, `tests/`, `SALIDA.md`); corrida del 2026-12-09 con el SDK 10.0.403 (el de `global.json`), digest `sha256:212fe4cb…e61e`, y la imagen de PostGIS de EJ-N9.2. Paquetes, del `Directory.Packages.props` del repositorio: `NetTopologySuite` 2.6.0 y `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3, que trae Npgsql; se usa sólo Npgsql, sin EF Core. En las pruebas, `NUnit` 4.3.2. En el proyecto, esta carpeta corresponde a la rama que no se integra: ninguna otra carpeta del repositorio la usa.

Desde la raíz del repositorio de guías, el guion levanta la base de prueba y el SDK en su red, compila, corre las pruebas y las tres importaciones:

```bash
bash Ejemplos/Complementos/Mapas/EJ-N9.10-Leer-KMZ/correr.sh
```

Dentro del contenedor del SDK, desde la carpeta del ejemplo, las órdenes son estas (`paso-dotnet.sh`). El programa se conecta con la cadena de la variable `ConnectionStrings__Tramos`; el guion arma una cadena por cuenta (`ConnectionStrings__Importador` y `ConnectionStrings__App`, sin imprimirlas) y cambia de cuenta en cada importación:

```bash
KMZ=../EJ-N9.3-KMZ-En-QGIS/src/red-sintetica.kmz
dotnet build EJ-N9.10-Leer-KMZ.slnx
dotnet test EJ-N9.10-Leer-KMZ.slnx --no-build --filter "Category!=Base" --logger "console;verbosity=normal"
# 1. la importación, con la cuenta importador_kmz (rc esperado: 0)
ConnectionStrings__Tramos=$ConnectionStrings__Importador dotnet run --no-build --project src/EJ-N9.10.LeerKmz -- $KMZ RN99990030
# 2. otra vez, el mismo tramo: ya tiene geometría y no se reemplaza (rc esperado: 3)
ConnectionStrings__Tramos=$ConnectionStrings__Importador dotnet run --no-build --project src/EJ-N9.10.LeerKmz -- $KMZ RN99990030
# 3. falla provocada: la misma importación con la cuenta de la aplicación (rc esperado: 4)
ConnectionStrings__Tramos=$ConnectionStrings__App dotnet run --no-build --project src/EJ-N9.10.LeerKmz -- $KMZ RN99990030
# todas las pruebas, también las de la base
dotnet test EJ-N9.10-Leer-KMZ.slnx --no-build --logger "console;verbosity=normal"
```

**`src/EJ-N9.10.LeerKmz/LectorKmz.cs`**, entero: la lectura, la conversión y la validación.

```csharp
using System.Globalization;
using System.IO.Compression;
using System.Xml.Linq;
using NetTopologySuite.Geometries;

namespace LeerKmz;

/// <summary>Una línea leída del KMZ: su nombre, la línea en 4326 (sin altura) y si el archivo traía altura.</summary>
public sealed record LineaLeida(string Nombre, LineString Linea, bool TraiaAltura);

/// <summary>
/// Lee las líneas de un KMZ. Un KMZ es un ZIP con un KML adentro; el KML es XML con coordenadas
/// «longitud,latitud[,altura]» en WGS 84 (grados). Aquí se toman sólo las líneas (LineString):
/// los puntos y los demás elementos se ignoran.
/// </summary>
public static class LectorKmz
{
    private static readonly XNamespace Kml = "http://www.opengis.net/kml/2.2";
    private static readonly GeometryFactory Fabrica = new(new PrecisionModel(), 4326);

    public static IReadOnlyList<LineaLeida> LeerLineas(Stream kmz)
    {
        using var zip = new ZipArchive(kmz, ZipArchiveMode.Read, leaveOpen: true);
        var entrada = zip.Entries.FirstOrDefault(e => e.FullName.EndsWith(".kml", StringComparison.OrdinalIgnoreCase))
            ?? throw new FormatException("el KMZ no trae ningún archivo .kml");

        XDocument kml;
        using (var contenido = entrada.Open())
            kml = XDocument.Load(contenido);

        var lineas = new List<LineaLeida>();
        foreach (var marca in kml.Descendants(Kml + "Placemark"))
        {
            var linea = marca.Descendants(Kml + "LineString").FirstOrDefault();
            if (linea is null)
                continue;

            var nombre = ((string?)marca.Element(Kml + "name"))?.Trim() ?? "(sin nombre)";
            var texto = (string?)linea.Element(Kml + "coordinates")
                ?? throw new FormatException($"«{nombre}»: la línea no trae coordenadas");
            var (puntos, traiaAltura) = Coordenadas(texto, nombre);
            if (puntos.Length < 2)
                throw new FormatException($"«{nombre}»: una línea necesita dos puntos o más, y trae {puntos.Length}");

            lineas.Add(new LineaLeida(nombre, Fabrica.CreateLineString(puntos), traiaAltura));
        }
        return lineas;
    }

    private static (Coordinate[] Puntos, bool TraiaAltura) Coordenadas(string texto, string nombre)
    {
        var puntos = new List<Coordinate>();
        var traiaAltura = false;
        foreach (var tupla in texto.Split([' ', '\n', '\r', '\t'], StringSplitOptions.RemoveEmptyEntries))
        {
            var partes = tupla.Split(',');
            if (partes.Length is < 2 or > 3
                || !double.TryParse(partes[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var lon)
                || !double.TryParse(partes[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var lat))
                throw new FormatException($"«{nombre}»: «{tupla}» no es «longitud,latitud[,altura]»");
            if (lon is < -180 or > 180 || lat is < -90 or > 90)
                throw new FormatException($"«{nombre}»: «{tupla}» está fuera de los grados de WGS 84");

            traiaAltura |= partes.Length == 3;   // la altura se descarta: la columna del tramo es 2D
            puntos.Add(new Coordinate(lon, lat));
        }
        return (puntos.ToArray(), traiaAltura);
    }
}
```

Dos detalles que el novato suele pasar por alto. `CultureInfo.InvariantCulture` lee el punto decimal del KML aunque la máquina esté configurada en español, donde el separador es la coma. Y la fábrica de geometrías se crea con el SRID 4326, el del KML: la línea sale con su sistema declarado ([T-N9.2.3](#t-n9-2-3), falla F4).

**`src/EJ-N9.10.LeerKmz/ImportadorDeGeometria.cs`**, entero: la escritura, que respeta la regla de no reemplazar.

```csharp
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;
using Npgsql;

namespace LeerKmz;

public enum ResultadoDeImportacion { Cargada, YaTeniaGeometria, TramoInexistente }

/// <summary>
/// Completa la geometría de un tramo que no la tiene, sin reemplazar nunca una existente.
/// El autor y la fecha no los pone el código: la base los toma de la cuenta que escribe.
/// </summary>
public sealed class ImportadorDeGeometria(NpgsqlDataSource datos)
{
    public async Task<ResultadoDeImportacion> ImportarAsync(string codigo, LineString linea, CancellationToken ct = default)
    {
        var wkt = new WKTWriter(2).Write(linea);   // dos dimensiones: sin altura

        // «AND geometria IS NULL»: la regla «nunca reemplazar» la cumple la misma orden, no una lectura previa.
        await using (var cambiar = datos.CreateCommand(
            "UPDATE tramo SET geometria = ST_GeomFromText(@wkt, 4326) WHERE codigo = @codigo AND geometria IS NULL"))
        {
            cambiar.Parameters.AddWithValue("wkt", wkt);
            cambiar.Parameters.AddWithValue("codigo", codigo);
            if (await cambiar.ExecuteNonQueryAsync(ct) == 1)
                return ResultadoDeImportacion.Cargada;
        }

        await using var buscar = datos.CreateCommand("SELECT 1 FROM tramo WHERE codigo = @codigo");
        buscar.Parameters.AddWithValue("codigo", codigo);
        return await buscar.ExecuteScalarAsync(ct) is null
            ? ResultadoDeImportacion.TramoInexistente
            : ResultadoDeImportacion.YaTeniaGeometria;
    }
}
```

**`src/EJ-N9.10.LeerKmz/Program.cs`**, entero: la asociación al tramo y lo que se imprime en cada paso.

```csharp
// EJ-N9.10 · Prueba exploratoria: leer un KMZ y cargar su línea en un tramo de prueba que no tiene geometría.
// Uso: dotnet run --project src/EJ-N9.10.LeerKmz -- <archivo.kmz> <código del tramo>
// La conexión sale de la variable ConnectionStrings__Tramos (nunca de un archivo del repo).
using LeerKmz;
using Npgsql;

if (args.Length != 2)
{
    Console.Error.WriteLine("uso: LeerKmz <archivo.kmz> <código del tramo>");
    return 1;
}
var (ruta, codigo) = (args[0], args[1]);
var conexion = Environment.GetEnvironmentVariable("ConnectionStrings__Tramos")
    ?? throw new InvalidOperationException("falta la variable ConnectionStrings__Tramos");

IReadOnlyList<LineaLeida> lineas;
await using (var archivo = File.OpenRead(ruta))
    lineas = LectorKmz.LeerLineas(archivo);

Console.WriteLine($"1. lectura: {Path.GetFileName(ruta)} trae {lineas.Count} línea(s)");
foreach (var l in lineas)
    Console.WriteLine($"   «{l.Nombre}»: {l.Linea.NumPoints} puntos, SRID {l.Linea.SRID}, traía altura: {l.TraiaAltura}, " +
                      $"largo en grados (NetTopologySuite): {l.Linea.Length:0.000000}");

var elegida = lineas.FirstOrDefault(l => l.Nombre == codigo);
if (elegida is null)
{
    Console.WriteLine($"2. asociación: ninguna línea se llama «{codigo}»");
    return 2;
}
Console.WriteLine($"2. asociación: la línea «{elegida.Nombre}» va al tramo {codigo}");

await using var datos = NpgsqlDataSource.Create(conexion);
try
{
    var resultado = await new ImportadorDeGeometria(datos).ImportarAsync(codigo, elegida.Linea);
    Console.WriteLine($"3. carga: {resultado}");

    await using var ver = datos.CreateCommand(
        "SELECT current_user, codigo, ST_AsText(geometria), round(ST_Length(geometria::geography)::numeric, 1), " +
        "modificado_por, to_char(modificado_el AT TIME ZONE 'UTC', 'YYYY-MM-DD HH24:MI:SS') FROM tramo WHERE codigo = @codigo");
    ver.Parameters.AddWithValue("codigo", codigo);
    await using var fila = await ver.ExecuteReaderAsync();
    if (await fila.ReadAsync())
        Console.WriteLine($"4. en la base (cuenta {fila.GetString(0)}): {fila.GetString(1)} · {fila.GetValue(2)} · " +
                          $"{fila.GetValue(3)} m · autor {fila.GetString(4)} · {fila.GetString(5)} UTC");
    return resultado == ResultadoDeImportacion.Cargada ? 0 : 3;
}
catch (PostgresException e)
{
    Console.WriteLine($"3. carga: rechazada por la base, {e.SqlState}: {e.MessageText}");
    return 4;
}
```

Las referencias del proyecto (de `EJ-N9.10.LeerKmz.csproj`; las versiones salen del `Directory.Packages.props` del repositorio):

```xml
<ItemGroup>
  <PackageReference Include="NetTopologySuite" />
  <PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" />
</ItemGroup>
```

**Las cuentas de la base de prueba** (fragmento de `src/base-de-prueba.sql`; la tabla y el disparador de autor son los de EJ-N9.3, en [T-N9.2.4](#t-n9-2-4)):

```sql
-- La cuenta de la importación: lee los tramos y sólo puede cambiar la geometría.
\getenv importador_pw IMPORTADOR_PASSWORD
CREATE ROLE importador_kmz LOGIN PASSWORD :'importador_pw';
GRANT SELECT ON tramo TO importador_kmz;
GRANT UPDATE (geometria) ON tramo TO importador_kmz;

-- La cuenta de la aplicación, como en la guía 1: escribe los datos de negocio, no la geometría.
\getenv app_pw APP_PASSWORD
CREATE ROLE app_tramos LOGIN PASSWORD :'app_pw';
GRANT SELECT, INSERT (codigo, prog_inicio_km, prog_fin_km) ON tramo TO app_tramos;
GRANT UPDATE (codigo, prog_inicio_km, prog_fin_km) ON tramo TO app_tramos;
GRANT USAGE ON SEQUENCE tramo_id_seq TO app_tramos;
```

**Las tres importaciones** (`SALIDA.md` §5). La primera, con `importador_kmz`:

```text
1. lectura: red-sintetica.kmz trae 1 línea(s)
   «RN99990030»: 3 puntos, SRID 4326, traía altura: True, largo en grados (NetTopologySuite): 0.050000
2. asociación: la línea «RN99990030» va al tramo RN99990030
3. carga: Cargada
4. en la base (cuenta importador_kmz): RN99990030 · LINESTRING(-58.35 -34.62,-58.33 -34.635,-58.31 -34.65) · 4952.5 m · autor importador_kmz · 2026-12-09 15:34:07 UTC
rc: 0 (esperado: 0)
```

La segunda, igual, sobre el mismo tramo: la línea ya está, y no se reemplaza.

```text
3. carga: YaTeniaGeometria
4. en la base (cuenta importador_kmz): RN99990030 · LINESTRING(-58.35 -34.62,-58.33 -34.635,-58.31 -34.65) · 4952.5 m · autor importador_kmz · 2026-12-09 15:34:07 UTC
rc: 3 (esperado: 3)
```

La tercera, con la cuenta de la aplicación (`app_tramos`):

```text
3. carga: rechazada por la base, 42501: permission denied for table tramo
rc: 4 (esperado: 4)
```

El largo que da NetTopologySuite, 0,05, está en grados; los 4.952,5 m los calcula la base con `geography` ([T-N9.2.3](#t-n9-2-3)). Las pruebas: 6 del lector, sin base (entre ellas, un KMZ sin `.kml` adentro, una línea de un solo punto y una coordenada fuera de los grados, rechazados con `FormatException`), y 4 contra la base de prueba (`ImportadorTests.cs`: carga con autor, no reemplaza, no crea un tramo que no existe, y la cuenta de la aplicación recibe `42501`). Las 10, en verde.

**`tests/EJ-N9.10.LeerKmz.Tests/ImportadorTests.cs`**, entero: las cuatro pruebas contra la base de prueba. Cada una parte de los mismos dos tramos, uno con dibujo y otro sin él, que prepara la cuenta de administración; la regla «nunca reemplazar» y el `42501` quedan probados aquí, no sólo vistos en una corrida. Las pruebas del lector, sin base, están en `LectorKmzTests.cs`, en la misma carpeta.

```csharp
using NetTopologySuite.Geometries;
using Npgsql;

namespace LeerKmz.Tests;

/// <summary>
/// Contra la base de prueba (PostGIS). Las conexiones llegan por variables de entorno:
/// ConnectionStrings__Admin (prepara los datos), ConnectionStrings__Importador (la cuenta de la importación)
/// y ConnectionStrings__App (la cuenta de la aplicación, que no toca la geometría).
/// </summary>
[Category("Base")]
public class ImportadorTests
{
    private static readonly GeometryFactory Fabrica = new(new PrecisionModel(), 4326);
    private static readonly LineString Linea =
        Fabrica.CreateLineString([new(-58.35, -34.62), new(-58.33, -34.635), new(-58.31, -34.65)]);

    private static NpgsqlDataSource Fuente(string cuenta) =>
        NpgsqlDataSource.Create(Environment.GetEnvironmentVariable($"ConnectionStrings__{cuenta}")
            ?? throw new InvalidOperationException($"falta ConnectionStrings__{cuenta}"));

    private static async Task<object?> Admin(string sql)
    {
        await using var datos = Fuente("Admin");
        await using var orden = datos.CreateCommand(sql);
        return await orden.ExecuteScalarAsync();
    }

    [SetUp]
    public async Task DatosDelCaso() => await Admin("""
        TRUNCATE tramo RESTART IDENTITY;
        INSERT INTO tramo (codigo, prog_inicio_km, prog_fin_km, geometria) VALUES
            ('RN99990020', 0, 12.5, ST_GeomFromText('LINESTRING(-58.4 -34.6, -58.35 -34.62)', 4326)),
            ('RN99990030', 12.5, 20, NULL);
        """);

    [Test]
    public async Task Carga_la_linea_en_un_tramo_sin_geometria_y_la_base_pone_el_autor()
    {
        await using var datos = Fuente("Importador");
        var resultado = await new ImportadorDeGeometria(datos).ImportarAsync("RN99990030", Linea);

        Assert.That(resultado, Is.EqualTo(ResultadoDeImportacion.Cargada));
        Assert.That(await Admin("SELECT ST_NPoints(geometria) FROM tramo WHERE codigo = 'RN99990030'"), Is.EqualTo(3));
        Assert.That(await Admin("SELECT modificado_por FROM tramo WHERE codigo = 'RN99990030'"), Is.EqualTo("importador_kmz"));
    }

    [Test]
    public async Task No_reemplaza_una_geometria_existente()
    {
        await using var datos = Fuente("Importador");
        var resultado = await new ImportadorDeGeometria(datos).ImportarAsync("RN99990020", Linea);

        Assert.That(resultado, Is.EqualTo(ResultadoDeImportacion.YaTeniaGeometria));
        Assert.That(await Admin("SELECT ST_AsText(geometria) FROM tramo WHERE codigo = 'RN99990020'"),
            Is.EqualTo("LINESTRING(-58.4 -34.6,-58.35 -34.62)"));
    }

    [Test]
    public async Task Un_tramo_que_no_existe_no_se_crea()
    {
        await using var datos = Fuente("Importador");
        var resultado = await new ImportadorDeGeometria(datos).ImportarAsync("RN99990099", Linea);

        Assert.That(resultado, Is.EqualTo(ResultadoDeImportacion.TramoInexistente));
        Assert.That(await Admin("SELECT count(*) FROM tramo"), Is.EqualTo(2L));
    }

    [Test]
    public async Task La_cuenta_de_la_aplicacion_no_puede_escribir_la_geometria()
    {
        await using var datos = Fuente("App");
        var e = Assert.ThrowsAsync<PostgresException>(() => new ImportadorDeGeometria(datos).ImportarAsync("RN99990030", Linea));

        Assert.That(e!.SqlState, Is.EqualTo("42501"));
        TestContext.Out.WriteLine($"{e.SqlState}: {e.MessageText}");
    }
}
```

Las cuatro pasan en la última corrida de `dotnet test`, la que suma las de la base (`SALIDA.md` §5, paso 2).

**Lo que mide la prueba** (`SALIDA.md` §4): un lector de 69 líneas sin paquetes extra, un importador de 35 y un programa de 53, y 10 pruebas; la corrida entera, con la descarga de paquetes, duró 46 s. El tiempo que lleva escribirla no se midió. Con un KMZ real del organismo no se corrió: carpetas dentro del KML, varias líneas por tramo, nombres que no coinciden con los códigos y otro SRC quedan sin medir.

#### 5. Preguntas guía

- ¿Qué pasos exige la importación, desde el archivo hasta el autor, y cuál de ellos no resolvió la prueba con un archivo real?
  *Pista:* parte 2, la segunda pregunta, y el último párrafo de la parte 4.
- ¿Cuándo no se importa una línea, aunque el archivo la traiga?
  *Pista:* parte 2, la tercera pregunta, y la segunda importación de la parte 4.
- Un compañero propone dar a la cuenta de la aplicación permiso sobre la geometría «para que la importación funcione». ¿Qué cambia en la base, y quién lo decide?
  *Pista:* parte 2, la cuarta pregunta, y la tercera importación de la parte 4.
- ¿Qué ponés en el informe de la prueba si no llegaste a cargar la línea dentro del tope de horas?
  *Pista:* parte 2, la primera pregunta (la cita del Plan), y el anexo de la parte 7.
- ¿Cuándo no aplica? Cuando el organismo no pide la importación: la prueba sirve para decidir, y la línea se sigue pegando en QGIS ([T-N9.2.4](#t-n9-2-4)).
  *Pista:* parte 2, el «qué no es» de la primera pregunta.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La prueba se fusiona con la rama principal «porque ya anda» | Queda en su rama, sobre una base de prueba; lo que vuelve es el informe |
| `SELECT` para ver si el tramo tiene dibujo y, después, `UPDATE` | Un solo `UPDATE … WHERE codigo = @codigo AND geometria IS NULL` |
| La importación corre con la cuenta de la aplicación, a la que se le dio permiso sobre la geometría sin discutirlo | Una cuenta propia que sólo cambia la geometría, y el cambio de permisos como hallazgo del informe |
| «La importación cuesta 4 horas» | «La lectura y la carga de un KMZ sintético salen con 157 líneas de C# y 10 pruebas; con un archivo real no se midió» |

**Antipatrones.** Sumar una biblioteca para leer el KMZ sin haber probado lo que trae .NET. Leer los números con la cultura de la máquina. Poner el autor desde el código. Presentar la prueba como la función terminada. Medir con un archivo sintético y no decirlo.

**Puntos clave.**
- La prueba exploratoria mide, con tope de horas y en una rama aparte; su producto es un informe.
- Cinco pasos: lectura, conversión, validación, asociación y autor.
- Nunca reemplazar una geometría existente, y que lo cumpla la misma orden.
- Si la aplicación importa, alguna cuenta suya escribe la geometría: eso cambia el diseño de las cuentas.

#### 7. Anexo

**El informe breve de la prueba exploratoria.** El Plan pide que la prueba «termina con un informe breve» y no fija su forma; esta forma es criterio de este complemento. No tiene archivo propio: se comenta aquí. Si la prueba no llega a funcionar, el informe igual se entrega, con lo que se midió. Además de los cinco pasos, el estudio de la importación tiene que responder tres cosas que el Plan nombra: si conviene aprovechar los otros datos que trae la exportación, «cuánto cuesta construirla y mantenerla», y que la geometría importada «se validaría con las mismas reglas que el resto de la red» (Anexo A.4). Por eso la tabla tiene una fila para cada una.

| Campo | Pregunta que lo completa | En EJ-N9.10 |
| --- | --- | --- |
| Qué se quiso medir | ¿Qué decisión del organismo depende de esta prueba? | El costo de que el sistema importe KMZ, frente a pegar la línea en QGIS |
| Con qué archivo | ¿Real o sintético, y qué trae? | Sintético, el de EJ-N9.3: una línea con altura y un punto |
| Los cinco pasos | ¿Qué se resolvió de cada uno: lectura, conversión, validación, asociación, autor? | Los cinco, con el archivo sintético; la conversión, sin cambio de sistema |
| Qué cambia en la base | ¿Qué permisos y qué reglas habría que tocar? | Una cuenta que escriba la geometría; «nunca reemplazar» en la misma orden |
| Validación con las reglas de la red | ¿La línea importada pasa por las mismas reglas que una dibujada en QGIS? | Escribe en la misma columna, `geometry(LineString, 4326)`, con el mismo control de tipo y sistema ([T-N9.2.1](#t-n9-2-1)) y el mismo registro de autor; otras reglas de la red no se probaron |
| Otros datos del archivo | ¿Qué más trae cada elemento, y conviene aprovecharlo? | El sintético trae sólo nombre y descripción; los datos de la exportación del sistema vigente no se midieron (hace falta el archivo real) |
| Mantenimiento | ¿Qué habría que cuidar después de construirla: cambios de formato, archivos nuevos, pruebas? | No se midió |
| Lo medido | ¿Cuántas líneas, cuántas pruebas, cuánto tiempo? | 157 líneas de C# en tres archivos, 10 pruebas; tiempo de escritura: no se midió |
| Lo que no se midió | ¿Qué podría hacer cambiar la estimación? | Un archivo real: carpetas, varias líneas por tramo, nombres distintos del código, otro sistema |
| Recomendación | ¿Conviene construirla, con qué condiciones? | La decide quien hace la prueba con el archivo real |

**Lista de verificación.**
- [ ] La prueba está en una rama que no se integra y corre contra una base de prueba.
- [ ] El informe dice si el archivo era real o sintético.
- [ ] Cada uno de los cinco pasos tiene su estado.
- [ ] Dice si conviene aprovechar los otros datos del archivo, cuánto costaría mantenerla y si la línea importada pasa las mismas reglas que el resto de la red.
- [ ] La regla «nunca reemplazar» está probada con una corrida.
- [ ] El cambio de permisos está escrito como hallazgo, no aplicado en silencio.
- [ ] Lo que no se midió está dicho.

**Fuentes.** Repositorio de guías: `Ejemplos/Complementos/Mapas/EJ-N9.10-Leer-KMZ/` (`src/`, `tests/`, `SALIDA.md`), corrida del 2026-12-09, y `Ejemplos/Complementos/Mapas/EJ-N9.3-KMZ-En-QGIS/src/red-sintetica.kmz`. Plan de Trabajo de la PPS, Tarea 6 y Anexo A.4, punto 3.

<a id="u-n9-3"></a>
## U-N9.3 PostGIS y QGIS por los datos

Marca PPS: esencial (parte conceptual de [T-N9.3.1](#t-n9-3-1), [T-N9.3.2](#t-n9-3-2) y [T-N9.3.5](#t-n9-3-5)) · complementario (práctica, con [T-N9.3.3](#t-n9-3-3) y [T-N9.3.4](#t-n9-3-4))

**Qué es.** En el caso, el técnico del organismo no corrige el dibujo de un tramo en el panel: abre la base en QGIS, el programa de escritorio con que ya trabaja, y edita la línea ahí. QGIS no pasa por la API ni por ningún código del proyecto; escribe directo en las tablas de PostGIS. Esta unidad enseña lo que eso exige de la base: con qué cuenta entra cada persona y qué le deja hacer, cómo queda quién cambió qué y cuándo, qué capa abre quien sólo consulta y qué reglas frena la base aunque nadie las valide antes. Cierra con la sección del estudio de factibilidad que documenta ese trabajo.

**Para quién.** El practicante que en el Plan de Trabajo de la PPS (la práctica profesional supervisada de los primeros lectores) lleva el acceso y la trazabilidad, el perfil C del marco de referencia ([§4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)); y, para [T-N9.3.3](#t-n9-3-3), el perfil A (red, mapa y respaldo), al que el Plan le da el patrón de capa publicada. Le sirve en el escenario E3 del marco ([§2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)), la edición de geometría desde QGIS con cuenta propia, con el alcance C3 de los Bloques 1 y 2 ([§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)): el compromiso no trae datos espaciales. Los actores que aparecen son tres usuarios de los ejemplos: el técnico QGIS, la cuenta de consulta de la base y la aplicación, que escribe con su propia cuenta. En la ruta de la PPS, la tarea 3 del Plan pide sólo lo conceptual de T-N9.3.1, T-N9.3.2 y T-N9.3.5; la práctica entra con los Bloques. El compromiso y los Bloques están en el glosario del marco ([§9](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario)); las tareas y los Encuentros que se nombran son los del Plan de Trabajo de la PPS, con su número.

**Qué deja.** QGIS conectado a PostGIS con dos cuentas, la del técnico y la de consulta; una edición del técnico con fecha y autor puestos por la base; la capa publicada sin bajas; la regla de la provincia en la base; la ficha de capa del tramo completa (empezada en [U-N9.2](#u-n9-2)); y la sección C del estudio de factibilidad, con forma de registro de decisión ([T-N1.7.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2)). Se comprueba con cinco cláusulas del criterio de cierre de la etapa base del Plan (Anexo B), contadas en su orden, demostradas ante un compañero:

| Cláusula del Anexo B | Qué muestra este capítulo | Qué no muestra |
| --- | --- | --- |
| 4 · El técnico, con su cuenta, completa en QGIS la geometría del tramo y corrige la de un elemento | EJ-N9.4: completa la línea de dos tramos ([T-N9.3.2](#t-n9-3-2)) | La geometría de un elemento: el bacheo de esta base todavía no tiene columna de geometría |
| 5 · Los dos cambios quedan con su fecha y su autor | EJ-N9.4: autor `tramos_tecnico`, hora del servidor; el autor del alta no cambia ([T-N9.3.2](#t-n9-3-2)) | Verlos en el panel: es de la guía 1 |
| 6 · Alta en QGIS pegando una línea de un KMZ; un tramo sin ruta ni código queda incompleto; corrección del código; código repetido rechazado | EJ-N9.3 pega la línea ([T-N9.2.4](#t-n9-2-4)); EJ-N9.5 marca incompleto el tramo sin código ni ruta ([T-N9.3.4](#t-n9-3-4)) | Completarlo en el panel, corregir el código desde QGIS y el rechazo del repetido: no se corrieron |
| 9 · Las capas publicadas en QGIS muestran lo mismo que el mapa, sin la baja; cruce por ubicación con una capa ajena | EJ-N9.5: la capa trae 3 tramos y la tabla 4 ([T-N9.3.3](#t-n9-3-3)) | El mapa es de [U-N9.4](#u-n9-4); el cruce con una capa ajena no se corrió |
| 11 · El técnico sólo cambia geometría, ruta y código; no borra ni firma por otro | EJ-N9.4: QGIS no ofrece borrar y la base rechaza la progresiva y la firma ajena ([T-N9.3.2](#t-n9-3-2)) | El alta: el técnico da de alta con permiso sobre la tabla entera, también la superficie y las progresivas (EJ-N9.5, paso 2; límite declarado en [T-N9.3.2](#t-n9-3-2)) |

**Qué hay que saber antes.**
- [U-N9.2](#u-n9-2), de este complemento: la geometría de un tramo, su SRC (sistema de referencia de coordenadas) y el KMZ; y la ficha de capa que empezaron [T-N9.2.1](#t-n9-2-1) y [T-N9.2.3](#t-n9-2-3).
- Para la práctica, de la guía 1: las cuentas de base por vía, [T-N2.2.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2), cuya pregunta cita [T-N9.3.2](#t-n9-3-2); la geometría persistida, [T-N2.2.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-3); qué regla vive en la base, [T-N1.4.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-4-3); la fecha, el autor y la baja lógica, [T-N2.5.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1) y [T-N2.5.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-2); y el registro de decisión sobre el autor desde QGIS, [T-N1.7.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2).
- Del complemento de Entorno: PostGIS en un contenedor, [T-N6.2.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-2-2).
- Leer SQL simple y Python simple: se da por sabido. Los guiones de Python del capítulo llevan sus comentarios.
- El glosario del caso: tramo, progresiva, capa publicada (marco de referencia, [§9](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario)).

```mermaid
flowchart LR
  T["QGIS · cuenta del técnico<br/>tramos_tecnico"] -->|"alta; línea, código y ruta"| B[("PostGIS<br/>tabla Tramos")]
  A["API · cuenta de la aplicación<br/>tramos_app"] -->|"alta, modificación y baja; no mueve la línea"| B
  B --> V["capa publicada<br/>vista capa_tramos, sin bajas"]
  C["QGIS · cuenta de consulta<br/>tramos_consulta"] -->|"sólo lee"| V
  R["en la base: permisos por columna,<br/>fecha y autor, regla de la provincia"] --- B
```

**Temas.** [T-N9.3.1 Integración por datos](#t-n9-3-1) · [T-N9.3.2 Cuentas y permisos](#t-n9-3-2) · [T-N9.3.5 Google Earth → KMZ → QGIS](#t-n9-3-5) · [T-N9.3.3 Capa publicada](#t-n9-3-3) · [T-N9.3.4 Reglas espaciales en la base](#t-n9-3-4)

El orden no es el de los ids: [T-N9.3.5](#t-n9-3-5) va después de [T-N9.3.2](#t-n9-3-2) porque se apoya sólo en ella, en [T-N9.3.1](#t-n9-3-1) y en [T-N9.2.4](#t-n9-2-4), y así las tres secciones esenciales en lo conceptual quedan juntas.

<a id="t-n9-3-1"></a>
### T-N9.3.1 Integración por datos

Marca PPS: esencial (parte conceptual) · complementario (práctica) · Escenarios: E3 · Ejemplos: EJ-N9.4 (AC)

#### 1. Resumen ejecutivo

**Qué se aprende.** A conectar QGIS a la base del caso sin escribir código, y a ver que lo que QGIS puede hacer con una capa no lo decide QGIS: lo decide la cuenta con que se conecta.

**Qué se necesita.** Docker y las imágenes `qgis/qgis:3.44.16-noble` (unos 3,8 GB) y `postgis/postgis:18-3.7`; la geometría del tramo de [U-N9.2](#u-n9-2); y PostGIS en un contenedor ([T-N6.2.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-2-2)).

El organismo ya trabaja con QGIS y no quiere otra herramienta para dibujar. El Plan de Trabajo de la PPS lo resuelve sin una línea de código: «QGIS no se integra con el sistema por código sino por los datos: se conecta directamente a la base PostgreSQL con PostGIS y abre sus tablas como capas» (Anexo C). Esa frase tiene una consecuencia que recorre todo el capítulo: si QGIS escribe en la tabla sin pasar por la aplicación, todo lo que tiene que valer para QGIS tiene que vivir en la base. Esta sección conecta QGIS con dos cuentas al mismo proyecto y muestra qué ofrece con cada una; lo que cada cuenta puede, y cómo se lo da la base, es de [T-N9.3.2](#t-n9-3-2).

#### 2. Definición

**¿Cómo hace QGIS para ver los tramos sin que nadie programe nada?**

**Respuesta: se conecta directo a PostGIS con una cuenta de la base y abre la tabla de tramos como una capa; ningún programa del proyecto queda en el medio.**

Resuelve que el técnico corrija la línea de un tramo con las herramientas que ya conoce, y que el proyecto no tenga que construir un editor. El Plan lo dice en su tecnología: QGIS «se integra con el sistema por los datos y no por código: se conecta directamente a la base (Anexo C), de modo que lo construido no depende de su versión» (§2.4). Y en la entrevista del organismo: «por eso, en principio, no valdría la pena programar herramientas de edición que QGIS ya tiene» (§2.1). En EJ-N9.4, la capa `Tramos` abre con el proveedor `postgres` de QGIS, la tabla del caso y su columna `Geometria`, sin nada instalado aparte de QGIS (parte 4, `armar-proyecto.py`). **Qué no es:** un complemento (*plugin*) de QGIS ni una API del proyecto. No se instala nada en QGIS ni se agrega nada a la solución: en [U-N9.1](#u-n9-1), la búsqueda de «QGIS» en los proyectos de código da vacía. Tampoco es la importación de un KMZ al sistema ([T-N9.2.5](#t-n9-2-5)), que sí sería código del proyecto.

**¿Quién decide qué puede hacer QGIS con una capa: el programa o la base?**

**Respuesta: la base. Al abrir la capa, QGIS consulta qué le permite la cuenta y ofrece sólo eso; lo que igual intenta, la base lo rechaza al guardar.**

Resuelve que una misma instalación de QGIS sirva para quien corrige y para quien sólo mira, sin configurar nada distinto en cada computadora. En EJ-N9.4, con el mismo proyecto, QGIS ofrece al técnico «Add Features, Change Attribute Values, … Change Geometries» y no ofrece borrar; a la cuenta de consulta no le ofrece ninguna edición, y cualquier intento termina en `layer not editable` (parte 4, pasos 3 y 4). Las listas salen de `capabilitiesString()`, la función de PyQGIS (la interfaz de Python de QGIS) que dice qué habilita la capa. **Qué no es:** un permiso que se configura en QGIS o en el proyecto `.qgs`; el archivo es el mismo para las dos cuentas. Tampoco es un control completo: QGIS ve si la cuenta puede cambiar atributos, pero no cuáles. Al técnico le ofrece cambiar atributos aunque la base sólo le deja tres columnas, y la diferencia aparece al guardar ([T-N9.3.2](#t-n9-3-2)).

**¿Dónde van el usuario y la clave con que QGIS se conecta?**

**Respuesta: fuera del proyecto y fuera del repositorio; el proyecto guarda sólo dónde está la base y qué tabla abre.**

Resuelve que el archivo del proyecto se pueda compartir y versionar sin entregar una cuenta, y que cada técnico entre con la suya. El Plan es explícito: «Las contraseñas no se guardan en el repositorio» (Anexo C). En EJ-N9.4, el usuario y la clave viajan en las variables de entorno `PGUSER` y `PGPASSWORD`, que el cliente de PostgreSQL que usa QGIS lee al conectarse, y el `.qgs` que dejó la corrida tiene cero datos de conexión con `user=` o `password=` (parte 4, paso 7). **Qué no es:** «guardar la clave en el proyecto para no escribirla cada vez». Un `.qgs` con la clave del técnico, subido al repositorio, deja que cualquiera edite con su nombre. Cómo pide QGIS de escritorio el usuario y la clave, y qué opciones de guardado muestra, no se capturó: SIN VERIFICAR.

Términos de apoyo: **proveedor de datos** (la parte de QGIS que sabe leer un formato o una base; aquí, `postgres`); **proyecto de QGIS** (el archivo `.qgs`: capas, estilos y orígenes de datos, sin los datos); **PyQGIS**; **sin pantalla** (QGIS corriendo sin ventana, con `QT_QPA_PLATFORM=offscreen`).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E1 | El alta del tramo sigue por el panel; quien consulta puede abrir lo mismo en QGIS, con su cuenta ([T-N9.3.3](#t-n9-3-3)) | C3: QGIS entra con los Bloques 1 y 2; el compromiso no lo usa |
| E2 | No aplica: el bacheo se registra en el panel, y en esta base todavía no tiene geometría | — |
| E3 | Es el escenario del tema: el técnico abre la tabla como capa y edita con su cuenta | C5: completar la línea de un tramo que no la tenía es el caso más común |
| E4 | La base se levanta desde cero en un contenedor y QGIS se conecta después; el `.qgs` sin credenciales viaja con el repositorio | — |
| E5, E6 | No aplica: la cuadrilla y la revisión en oficina no usan QGIS ([U-N9.5](#u-n9-5)) | — |
| E7 | Al planificar, «el técnico edita en QGIS» no es una tarea de programación: las tareas son las cuentas, los permisos y las reglas de la base | — |

En C1 la diferencia está en dónde se escribe el criterio, no en la base: con el método tradicional, las cláusulas del Anexo B son los criterios de aceptación de la historia; con SDD, son criterios verificables de la especificación. Los dos terminan en la misma base y las mismas corridas.

#### 4. Ejemplos concretos

**EJ-N9.4 (AC).** Demuestra que QGIS se integra por los datos y que lo que puede hacer lo decide la cuenta: con la del técnico completa la línea de dos tramos y la base deja fecha y autor; con la de consulta, el mismo proyecto no ofrece ninguna edición. Fallas provocadas: el técnico intenta borrar, cambiar una progresiva y firmar por otra persona; consulta intenta mover y borrar; la aplicación intenta mover una línea. Precondiciones: bash, Docker Engine y las imágenes `qgis/qgis:3.44.16-noble` y `postgis/postgis:18-3.7`; no hace falta QGIS instalado, ni .NET, ni red. Resultado esperado: rc 0 en los dos contenedores de QGIS, la consulta de autor y fecha con las comprobaciones en verde, cero credenciales en el `.qgs` y ningún contenedor encendido al final. Dónde: `Ejemplos/Complementos/Mapas/EJ-N9.4-QGIS-Dos-Cuentas/` del repositorio de guías (`README.md`, `correr.sh`, `db/`, `src/`, `tests/`, `capturas/tramos-en-qgis.png`, `SALIDA.md`), revisión `e06c32b`; corrida del 2026-12-09 con `postgis/postgis:18-3.7`, digest `sha256:d15ce495…1269` (PostgreSQL 18.7, PostGIS 3.7.0), y `qgis/qgis:3.44.16-noble`, digest `sha256:6d433106…284c` (QGIS 3.44.16, GDAL 3.8.4, PROJ 9.4.0, Python 3.12.3), con Docker Engine 29.10.1. Desde aquí, «las de EJ-N9.4» nombra estas versiones. La 3.44.16 es la LTR (*Long Term Release*, la versión de soporte extendido) que fija este complemento ([T-N9.2.4](#t-n9-2-4)); la corrida la confirma.

Los tramos, las líneas, las cuentas, los autores (`ana.carga`, `beto.carga`) y el SRC EPSG:4326 son ILUSTRATIVOS: inventados para el ejemplo.

**La base, por su ruta.** EJ-N9.4 no copia la base del caso: la arma con los archivos de otros ejemplos, montados en la carpeta que la imagen de PostGIS corre al crear la base (`/docker-entrypoint-initdb.d/`), en orden:

| Paso | Archivo | De dónde |
| --- | --- | --- |
| 20 | `20-cuentas.sh`: la dueña de las tablas, la cuenta de la aplicación y los roles `tramos_aplicacion` y `tramos_qgis` | `Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/db/` (guía 2) |
| 30 | `30-esquema.sh` y `esquema.sql`: las tablas del caso y el disparador de fecha y autor | ídem |
| 40 | `db/40-cuentas-qgis.sh` y `db/geometria-y-permisos.sql`: las cuentas del técnico y de consulta, la geometría y los permisos por columna ([T-N9.3.2](#t-n9-3-2)) | esta carpeta |
| 50 | `datos.sql`: zonas y rutas del conjunto de ejemplo | `Ejemplos/01-Clean/EJ-N2.12-Volcado-Y-Restauracion/sql/` (guía 1) |
| 60 | `db/60-tramos.sql`: dos tramos dados de alta por la aplicación, sin línea ([T-N9.3.2](#t-n9-3-2)) | esta carpeta |

La tabla es `"Tramos"`, la del caso, con las comillas que pone EF Core a los nombres con mayúscula; la tabla `tramo` de EJ-N9.2 y EJ-N9.3 era una versión reducida para mirar la geometría sola ([T-N9.2.1](#t-n9-2-1)).

**Cómo se corre.** Desde la carpeta del ejemplo. Las claves van en un archivo fuera del repositorio, copia de `.env.example`; sin ese archivo, `correr.sh` inventa claves para esa corrida y no las muestra:

```bash
cd Ejemplos/Complementos/Mapas/EJ-N9.4-QGIS-Dos-Cuentas
cp .env.example "$HOME/pruebas-mapas.env"     # fuera del repositorio; completá las claves
CLAVES="$HOME/pruebas-mapas.env" bash correr.sh
```

`$HOME` queda fuera de cualquier clon. Cuatro niveles arriba de la carpeta del ejemplo (`../../../../`) no alcanza: es la raíz del repositorio de guías. Lo que todavía protege un `.env` olvidado adentro es la segunda barrera, la línea `*.env` del `.gitignore` del repositorio, que hace que git no lo suba.

La corrida capturada fue `bash correr.sh`, sin `CLAVES`. `correr.sh` levanta la base sin red (`--network none`) y con los datos en memoria, y corre QGIS en un segundo contenedor que comparte la red de la base (`--network container:guias-ej-n9-4-pg`): QGIS sólo ve el `127.0.0.1` de la base y no sale a internet, así que no pide ninguna tesela de fondo. Cada contenedor de QGIS recibe la cuenta en `PGUSER` y `PGPASSWORD`, y corre `paso-qgis.sh tecnico` o `paso-qgis.sh consulta`. Si la corrida se corta antes del final, la base queda encendida y se para con `docker stop guias-ej-n9-4-pg`. `correr.sh` y `paso-qgis.sh` son el lanzador, y de ellos salen las salidas pegadas en esta sección y en [T-N9.3.2](#t-n9-3-2) (la función `como` del paso 6 y el `grep` del paso 7): van enteros en la parte 7.

**`src/comun.py`**, lo común a los guiones de PyQGIS (el archivo entero). La función que importa es `capa_postgis`: arma el origen de datos sin usuario ni clave:

```python
"""EJ-N9.4 · Lo común a los guiones de PyQGIS: arrancar QGIS sin pantalla, la capa de tramos y cómo intentar un cambio."""
import os

from qgis.core import (Qgis, QgsApplication, QgsDataSourceUri, QgsFeatureRequest, QgsVectorLayer, QgsWkbTypes)

PROYECTO = "/ej/src/tramos.qgs"
CAPA_TRAMOS = "Tramos"


def iniciar():
    """QGIS sin ventana: QT_QPA_PLATFORM=offscreen va en el entorno del contenedor."""
    app = QgsApplication([], True)
    app.initQgis()
    return app


def capa_postgis(tabla, nombre, clave="Id"):
    """Una tabla o vista de PostGIS como capa. Usuario y contraseña NO van en la capa: libpq los toma del entorno
    (PGUSER, PGPASSWORD). El mismo proyecto .qgs sirve para las dos cuentas y no guarda ninguna credencial."""
    uri = QgsDataSourceUri()
    uri.setConnection(os.environ["PGHOST"], os.environ.get("PGPORT", "5432"), os.environ["PGDATABASE"], "", "")
    uri.setDataSource("public", tabla, "Geometria", "", clave)
    uri.setSrid("4326")
    uri.setWkbType(Qgis.WkbType.LineString)
    return QgsVectorLayer(uri.uri(False), nombre, "postgres")


def describir(capa):
    return (f"{capa.name()} · proveedor {capa.providerType()} · válida {capa.isValid()} · "
            f"SRC {capa.crs().authid()} · tipo {QgsWkbTypes.displayString(capa.wkbType())} · "
            f"{capa.featureCount()} elementos")


def que_ofrece(capa):
    """Lo que QGIS habilita con la cuenta de la conexión: lo calcula al abrir la capa, preguntándole a la base."""
    return capa.dataProvider().capabilitiesString()


def tramo(capa, codigo):
    pedido = QgsFeatureRequest().setFilterExpression(f"\"Codigo\" = '{codigo}'")
    return next(capa.getFeatures(pedido))


def listar(capa):
    nombres = capa.fields().names()
    for f in sorted(capa.getFeatures(), key=lambda f: str(f["Codigo"])):
        dibujo = f.geometry().asWkt(5) if f.hasGeometry() else "(sin dibujo)"
        linea = f"  {f['Codigo']} · {dibujo}"
        if "AutorDelAlta" in nombres:
            linea += (f" · alta {f['AutorDelAlta']} · modificación {f['AutorDeLaModificacion']} "
                      f"{f['FechaDeModificacion'].toString('yyyy-MM-dd HH:mm:ss t')}")
        print(linea)


def intentar(capa, titulo, cambio):
    """Abre la edición, hace el cambio en la capa y guarda (commitChanges). Devuelve True sólo si el cambio entró
    en la capa y la base lo guardó. Si QGIS no acepta el cambio (la cuenta no tiene ese permiso, y QGIS no lo ofrece)
    o la base lo rechaza al guardar, lo deshace."""
    capa.startEditing()
    hecho = cambio()
    guardado = capa.commitChanges()
    print(f"{titulo}\n    QGIS acepta el cambio en la capa: {hecho} · commitChanges: {guardado}")
    for e in capa.commitErrors():
        print("    ", e)
    if not guardado:
        capa.rollBack()
    capa.reload()
    return hecho and guardado
```

**`src/armar-proyecto.py`**, que arma el proyecto con la capa de tramos (entero):

```python
"""EJ-N9.4 · Arma el proyecto tramos.qgs con la capa de tramos de PostGIS, sin credenciales."""
import sys

from qgis.core import QgsCoordinateReferenceSystem, QgsProject
from qgis.PyQt.QtGui import QColor

import comun

app = comun.iniciar()
proyecto = QgsProject.instance()
proyecto.setCrs(QgsCoordinateReferenceSystem("EPSG:4326"))
tramos = comun.capa_postgis("Tramos", comun.CAPA_TRAMOS)
tramos.renderer().symbol().setColor(QColor("#1f78b4"))
tramos.renderer().symbol().setWidth(1.4)
print(comun.describir(tramos))
proyecto.addMapLayer(tramos)
guardado = proyecto.write(comun.PROYECTO)
print("proyecto guardado:", guardado, comun.PROYECTO)
ok = tramos.isValid() and guardado
proyecto.clear()
app.exitQgis()
sys.exit(0 if ok else 1)
```

La versión de QGIS y el proyecto armado, con la cuenta del técnico (`SALIDA.md`, paso 3):

```text
######## qgis_process --version
QGIS 3.44.16-Solothurn 'Solothurn' (5a646c3dd81)
QGIS code revision 5a646c3dd81
Qt version 5.15.13
Python version 3.12.3
GDAL/OGR version 3.8.4
PROJ version 9.4.0
EPSG Registry database version v11.004 (2024-02-24)
GEOS version 3.12.1-CAPI-1.18.1
SQLite version 3.45.1
OS Ubuntu 24.04.5 LTS
rc: 0

######## python3 armar-proyecto.py
QStandardPaths: XDG_RUNTIME_DIR not set, defaulting to '/tmp/runtime-ubuntu'
Tramos · proveedor postgres · válida True · SRC EPSG:4326 · tipo LineString · 2 elementos
proyecto guardado: True /ej/src/tramos.qgs
rc: 0
```

La línea `QStandardPaths: XDG_RUNTIME_DIR not set` es un aviso de Qt (la biblioteca de ventanas de QGIS) por correr sin sesión gráfica; no cambia el resultado.

**`src/intentar-como-consulta.py`**, el mismo proyecto con la cuenta de consulta (entero):

```python
"""EJ-N9.4 · Con la cuenta de consulta: abre el mismo proyecto, ve lo que dibujó el técnico e intenta cambiar
y borrar."""
import os
import sys

from qgis.core import QgsGeometry, QgsProject

import comun

app = comun.iniciar()
proyecto = QgsProject.instance()
print("cuenta de la conexión (PGUSER):", os.environ["PGUSER"])
print("proyecto abierto:", proyecto.read(comun.PROYECTO), proyecto.fileName())
capa = proyecto.mapLayersByName(comun.CAPA_TRAMOS)[0]
print(comun.describir(capa))
print("lo que QGIS ofrece con esta cuenta:", comun.que_ofrece(capa))
comun.listar(capa)
print()
fid = lambda codigo: comun.tramo(capa, codigo).id()
mover = comun.intentar(capa, "5 · falla provocada: mover la línea de RN99990020",
                       lambda: capa.changeGeometry(fid("RN99990020"),
                                                   QgsGeometry.fromWkt("LINESTRING(-58.41 -34.6, -58.35 -34.62)")))
borrar = comun.intentar(capa, "6 · falla provocada: borrar RN99990020",
                        lambda: capa.deleteFeature(fid("RN99990020")))
print("después:")
comun.listar(capa)
esperado = capa.isValid() and capa.featureCount() == 2 and not (mover or borrar)
print("resultado de consulta:", "como se esperaba" if esperado else "DISTINTO de lo esperado")
proyecto.clear()
app.exitQgis()
sys.exit(0 if esperado else 1)
```

Su salida (`SALIDA.md`, paso 4). Compará la lista de lo que QGIS ofrece con la del técnico, en [T-N9.3.2](#t-n9-3-2): faltan «Add Features», «Change Attribute Values» y «Change Geometries»:

```text
######## python3 intentar-como-consulta.py
QStandardPaths: XDG_RUNTIME_DIR not set, defaulting to '/tmp/runtime-ubuntu'
cuenta de la conexión (PGUSER): tramos_consulta
proyecto abierto: True /ej/src/tramos.qgs
Tramos · proveedor postgres · válida True · SRC EPSG:4326 · tipo LineString · 2 elementos
lo que QGIS ofrece con esta cuenta: Fast Access to Features at ID, Presimplify Geometries, Presimplify Geometries with Validity Check, Transactions, Curved Geometries
  RN99990020 · LineString (-58.4 -34.6, -58.35 -34.62) · alta ana.carga · modificación tramos_tecnico 2026-12-09 16:03:30 UTC
  RN99990030 · LineString (-58.35 -34.62, -58.32 -34.635, -58.3 -34.65) · alta beto.carga · modificación tramos_tecnico 2026-12-09 16:03:30 UTC

5 · falla provocada: mover la línea de RN99990020
    QGIS acepta el cambio en la capa: False · commitChanges: False
     ERROR: layer not editable
6 · falla provocada: borrar RN99990020
    QGIS acepta el cambio en la capa: False · commitChanges: False
     ERROR: layer not editable
después:
  RN99990020 · LineString (-58.4 -34.6, -58.35 -34.62) · alta ana.carga · modificación tramos_tecnico 2026-12-09 16:03:30 UTC
  RN99990030 · LineString (-58.35 -34.62, -58.32 -34.635, -58.3 -34.65) · alta beto.carga · modificación tramos_tecnico 2026-12-09 16:03:30 UTC
resultado de consulta: como se esperaba
rc: 0
rc del contenedor de QGIS: 0
```

**El proyecto no guarda credenciales** (`SALIDA.md`, paso 7). `correr.sh` busca los orígenes de datos en el `.qgs` y cuenta los `user=` y `password=`:

```text
datasource>
datasource>
datasource>dbname='tramos' host=127.0.0.1 port=5432 key='Id' srid=4326 type=LineString checkPrimaryKeyUnicity='1' table="public"."Tramos" (Geometria)
datasource>
datos de conexión con password= o user=: 0
```

La conexión dice base, servidor, puerto, clave primaria, SRC, tipo y tabla con su columna de geometría. El servidor es `127.0.0.1` porque, en el ejemplo, QGIS comparte la red de la base; en una computadora de la oficina sería el nombre del servidor de la base, que este ejemplo no fija.

**En QGIS de escritorio**, el mismo recorrido es crear una conexión a PostgreSQL con la base, el servidor y el puerto, entrar con la cuenta propia, agregar la tabla `Tramos` como capa y mirar qué herramientas de edición quedan activas. Los nombres de los menús y del diálogo de conexión no se capturaron: SIN VERIFICAR.

#### 5. Preguntas guía

- Se actualiza QGIS de la 3.44 a una versión nueva: ¿qué parte del proyecto tenés que revisar, y qué parte no cambia?
  *Pista:* parte 2, primera pregunta (la cita de la §2.4 del Plan); en la parte 4, los guiones de PyQGIS (`src/comun.py` y los que lo importan) y el proyecto `.qgs`; y la etiqueta de la imagen de QGIS en `correr.sh` (parte 7). La tabla «La base, por su ruta» no nombra QGIS.
- ¿Qué no controla QGIS por el sistema, y dónde tiene que vivir ese control?
  *Pista:* parte 2, el «qué no es» de la segunda pregunta; después, [T-N9.3.4](#t-n9-3-4), parte 2.
- Un compañero te pasa su `.qgs` y abre la base sin pedirte nada. ¿Qué buscás en el archivo, y qué le pedís que cambie?
  *Pista:* parte 2, tercera pregunta, y el paso 7 de la parte 4.
- Con la cuenta de consulta, ¿por qué QGIS ni siquiera ofrece editar, y quién le dijo que no?
  *Pista:* parte 2, segunda pregunta, y la lista de capacidades del paso 4.
- ¿Cuándo no aplica? Cuando la geometría no la escribe QGIS sino la aplicación: la opción 2 del registro de decisión sobre el autor, o la importación del KMZ. Entonces la vía es la API, con sus reglas y su autor desde la identidad.
  *Pista:* el registro de decisión de [T-N1.7.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2), «Opciones»; y [T-N9.2.5](#t-n9-2-5), parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Hay que hacer un plugin para que QGIS vea los tramos» | «QGIS abre la tabla `Tramos` con el proveedor `postgres`; lo que hay que hacer está en la base» |
| Una cuenta `qgis` compartida por todos los técnicos | Una cuenta por técnico, con los permisos de su rol ([T-N9.3.2](#t-n9-3-2)) |
| El `.qgs` del repositorio con `user=… password=…` | El `.qgs` sin credenciales; cada técnico entra con la suya |
| «QGIS no deja borrar, así que la base está protegida» | «QGIS no ofrece borrar porque la base no le da permiso; si lo intenta por SQL, la base lo rechaza igual» |

**Antipatrones.** Validar en QGIS lo que la base no frena. Confiar en lo que QGIS ofrece en vez de en lo que la base permite. Guardar la clave en el proyecto. Pensar la integración como código del proyecto.

**Puntos clave.**
- QGIS habla con la base, no con la aplicación.
- Lo que QGIS puede hacer lo decide la cuenta de la conexión.
- El mismo proyecto sirve para todas las cuentas; la clave no va en el proyecto.
- Lo que tiene que valer para QGIS vive en la base.

#### 7. Anexo

**La conexión de una capa, comentada.** Es la línea `datasource` del proyecto, tal como la dejó EJ-N9.4:

```text
dbname='tramos' host=127.0.0.1 port=5432 key='Id' srid=4326 type=LineString checkPrimaryKeyUnicity='1' table="public"."Tramos" (Geometria)
```

| Campo | Pregunta que lo completa |
| --- | --- |
| `dbname`, `host`, `port` | ¿Dónde está la base que comparten la aplicación y QGIS? |
| (sin `user` ni `password`) | ¿De dónde saca QGIS la cuenta, sin que quede escrita en el archivo? |
| `key` | ¿Qué columna distingue cada fila? En una tabla es su clave primaria; en una vista hay que declararla ([T-N9.3.3](#t-n9-3-3)) |
| `srid`, `type` | ¿Coinciden con lo que declara la columna, según la ficha de capa ([T-N9.2.3](#t-n9-2-3))? |
| `table` y la columna entre paréntesis | ¿Es la tabla que se edita o la capa publicada que se consulta? |

**Lista de verificación.**
- [ ] La capa abre con el proveedor `postgres` y es válida, con el SRC y el tipo de la ficha de capa.
- [ ] El `.qgs` no tiene `user=` ni `password=`.
- [ ] Con la cuenta del técnico, QGIS ofrece editar la geometría y no ofrece borrar.
- [ ] Con la cuenta de consulta, QGIS no ofrece ninguna edición.
- [ ] Ningún proyecto de código del caso nombra QGIS.

**El lanzador de EJ-N9.4.** `correr.sh`, en la carpeta del ejemplo (no se copia aquí), levanta la base por su ruta, corre los dos contenedores de QGIS, las consultas y las fallas por SQL, y deja todo apagado. Sus `echo "### …"` son los títulos de los pasos de `SALIDA.md`; la función `como` manda una orden con la cuenta de una vía y muestra su SQLSTATE (paso 6, en [T-N9.3.2](#t-n9-3-2)), y el paso 7 cuenta las credenciales del `.qgs`. La variable `LANZAR` es opcional: permite pasar los argumentos de `docker run` a otro lanzador; sin ella corre `docker run --rm`.

De ese archivo, las dos funciones que se usan en los pasos, `qgis()` y `como()`:

```bash
qgis() {  # $1 = cuenta, $2 = clave, $3 = paso
  PGPASSWORD=$2 lanzar --name "guias-ej-n9-4-qgis-$3" --network container:"$BASE" -v "$DIR":/ej \
    --ulimit core=0 --user "$(id -u):$(id -g)" -e HOME=/tmp -e QT_QPA_PLATFORM=offscreen -e PYTHONDONTWRITEBYTECODE=1 \
    -e PGHOST=127.0.0.1 -e PGPORT=5432 -e PGDATABASE=tramos -e PGUSER="$1" -e PGPASSWORD \
    "$QGIS_IMG" bash /ej/paso-qgis.sh "$3"
}
como() {  # $1 = cuenta, $2 = clave, $3 = orden SQL
  echo "--- $1: $3"
  printf '%s\n' "$3;" '\echo SQLSTATE: :SQLSTATE' |
    docker exec -i -e PGPASSWORD="$2" "$BASE" sh -c "psql -h 127.0.0.1 -U $1 -d tramos -q 2>&1"
}
```

**`paso-qgis.sh`**, en la misma carpeta, es lo que corre dentro de cada contenedor de QGIS; sus `######## …` son las cabeceras de las salidas de la parte 4.

**Fuentes.** Repositorio de guías: `Ejemplos/Complementos/Mapas/EJ-N9.4-QGIS-Dos-Cuentas/` (`correr.sh`, `paso-qgis.sh`, `src/comun.py`, `src/armar-proyecto.py`, `src/intentar-como-consulta.py`, `SALIDA.md`), corrida del 2026-12-09. Plan de Trabajo de la PPS, §2.1, §2.4 y Anexo C («Cómo se integra QGIS», «Qué puede hacer cada cuenta»).

<a id="t-n9-3-2"></a>
### T-N9.3.2 Cuentas y permisos

Marca PPS: esencial (parte conceptual) · complementario (práctica) · Escenarios: E3 · Ejemplos: EJ-N9.4 (ver [T-N9.3.1](#t-n9-3-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A llevar a QGIS la tabla de cuentas del Plan: una cuenta individual por técnico, que da de alta tramos y cambia sólo la línea, la ruta y el código; una de consulta, que sólo lee; y la de la aplicación, que no toca la línea. Y a comprobar, con QGIS y con SQL, que cada una hace sólo lo suyo y que el autor de cada cambio lo pone la base.

**Qué se necesita.** EJ-N9.4 corriendo ([T-N9.3.1](#t-n9-3-1)); las cuentas por vía y el permiso por columna de la guía 1 ([T-N2.2.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2)); la fecha y el autor de [T-N2.5.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1).

Las cuentas por vía son de la guía 1, que diseña las tres y las prueba contra la base. Esta sección no las vuelve a diseñar: las conecta a QGIS y mira lo que pasa del otro lado. Ahí aparecen tres cosas que sólo se ven con QGIS: que el programa ofrece más de lo que la base deja guardar, que el autor no lo manda QGIS sino que lo pone la base, y que la aplicación, que no puede mover una línea, todavía puede darla de alta. Para la tarea 3 del Plan alcanza con la parte 2; la parte 4 es la práctica de los Bloques.

#### 2. Definición

**Pregunta: la de [T-N2.2.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2), «¿Con qué identidad escribe cada vía y qué no le dejo hacer?»**, aplicada a QGIS.

**Respuesta: cada técnico entra desde QGIS con su propia cuenta de la base, que puede dar de alta tramos y cambiar sólo su línea, su ruta y su código; la de consulta sólo lee; ninguna borra.**

Resuelve dos cosas a la vez: que un técnico no pueda tocar lo que es de la aplicación (la superficie, las progresivas, la baja), y que la base sepa qué persona hizo cada cambio. El Plan lo fija en su tabla de cuentas: el técnico, «individual, desde QGIS», puede «dar de alta tramos con su geometría, su ruta y su código; completar y corregir la geometría de tramos y elementos; corregir la ruta y el código de un tramo», y no puede «modificar otros datos; borrar registros; registrar una escritura a nombre de otra persona»; la cuenta de consulta no puede «modificar nada; leer las cuentas de la aplicación» (Anexo C). En EJ-N9.4, la tabla «qué puede cada cuenta», leída de la base, da eso en las modificaciones del tramo (parte 4, paso 2), con los permisos por columna de `db/geometria-y-permisos.sql`, porque el esquema de EJ-N5.8 da `UPDATE` sobre la tabla entera y no tiene columna `Geometria`; y la aplicación no mueve la línea: su `UPDATE` de `Geometria` sale con `42501` (parte 4, paso 6). En el alta, no: el rol `tramos_qgis` recibe `INSERT` sobre la tabla entera (`esquema.sql` de EJ-N5.8), así que el técnico da de alta un tramo con superficie y progresivas, y la base lo acepta (EJ-N9.5, paso 2, `00000`; [T-N9.3.4](#t-n9-3-4), parte 4), aunque el Plan diga que no puede «modificar otros datos». Es un límite declarado, como el de la aplicación (pregunta «¿Puede la aplicación dar de alta un tramo con línea, si no puede moverla?», más abajo). **Qué no es:** el nivel 2 del panel. Los niveles son de las personas que usan la aplicación, se comprueban en el servidor y no llegan a la base ([T-N2.2.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2)); el técnico no es un usuario del panel con más permisos, es otra vía con otra cuenta.

**¿Cómo reciben los mismos permisos varios técnicos sin repetir los `GRANT` para cada uno?**

**Respuesta: los permisos se dan a un rol sin ingreso, `tramos_qgis`, y cada cuenta de técnico es miembro de ese rol.**

Un **rol** de PostgreSQL es un nombre al que se le dan permisos; si tiene permiso de ingreso (`LOGIN`) es una cuenta, y si no (`NOLOGIN`), es un grupo. Resuelve que sumar un técnico sea crear su cuenta y una línea, `GRANT tramos_qgis TO …`, sin tocar los permisos. El rol lo crea la base del caso desde la guía 2, en `20-cuentas.sh` de EJ-N5.8, «los de la vía de QGIS (aquí no escribe nadie con él)»; esta sección le da su primer miembro (parte 4, `40-cuentas-qgis.sh`). **Qué no es:** una cuenta compartida. Si todos los técnicos entraran con `tramos_qgis`, la base firmaría todos los cambios con el mismo nombre y se perdería quién corrigió qué; por eso el rol no tiene ingreso.

**¿Cómo queda el nombre del técnico en la fila, si QGIS no manda ningún autor?**

**Respuesta: lo pone la base, con un disparador que, para toda cuenta que no es la de la aplicación, escribe como autor el nombre de la cuenta que abrió la conexión.**

Un **disparador** (*trigger*) es una función que la base ejecuta sola en cada alta o modificación de una tabla, antes de guardar la fila. Resuelve el requisito del Plan: «El autor se registra con el nombre de su cuenta, que se lee desde QGIS sin consultar las cuentas de la aplicación», y «La fecha la pone el servidor» (Anexo C). El disparador del caso viene de la guía 1 (EJ-N3.15) y está en `esquema.sql` de EJ-N5.8 (parte 4): para la aplicación, que escribe con una sola cuenta por todas las personas, acepta el autor que trae la fila; para cualquier otra cuenta, lo pisa con `session_user`. La documentación de PostgreSQL distingue: «The `session_user` is normally the user who initiated the current database connection»; en cambio, `current_user` «can be changed with SET ROLE» y «also changes during the execution of functions with the attribute `SECURITY DEFINER`» (PostgreSQL 18, *System Information Functions*, la versión de la corrida). Por eso el autor sale de `session_user`: un técnico que cambie de rol dentro de la sesión sigue firmando con su cuenta. EJ-N9.5 lo corre (`tests/cambio-de-rol.sql`, paso 3c de su `SALIDA.md`): con `SET ROLE tramos_qgis`, `current_user` pasa a `tramos_qgis` y `session_user` sigue en `tramos_tecnico`, y la línea que corrige deja como autor de la modificación `tramos_tecnico`, no el rol. A un rol del que no es miembro no puede pasar: `SET ROLE tramos_aplicacion` sale con `permission denied to set role "tramos_aplicacion"` y `42501`. Es el mecanismo «la base los pone» del registro de decisión abierto de la guía 1 ([T-N1.7.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2)), y aquí es ILUSTRATIVO: esta sección comprueba el autor, no elige el mecanismo. **Qué no es:** un dato que QGIS completa. El técnico no escribe el autor, y si lo intenta, la base lo rechaza antes de llegar al disparador: la columna no está entre sus permisos (paso 3, falla 4).

**¿Puede la aplicación dar de alta un tramo con línea, si no puede moverla?**

**Respuesta: en esta base, sí: el permiso por columna le niega cambiar la línea de un tramo existente, pero el alta sigue con permiso sobre la tabla entera.**

Resuelve, o mejor dicho declara, un límite. El Plan dice que la cuenta de la aplicación no puede «modificar la geometría, que en esta práctica es tarea de QGIS» (Anexo C). El `UPDATE` de la línea por la aplicación da `42501`, el código de permiso denegado (paso 6). Pero EF Core nombra todas las columnas en el `INSERT`, también la geometría, con `NULL`, y negarle esa columna rompería el alta: es el límite que ya mostró la guía 1 con EJ-N2.10 ([T-N2.2.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-3)). En EJ-N9.5, la aplicación intenta un alta con una línea fuera de la provincia y la frena la regla espacial, no el permiso ([T-N9.3.4](#t-n9-3-4), parte 4, paso 3). **Qué no es:** un hueco que QGIS abra. Es de la vía de la aplicación, y cerrarlo, con un disparador que rechace una línea en el alta de la aplicación o con otro mapeo en EF Core, no se construyó: queda declarado.

Términos de apoyo: **rol** (`LOGIN`, `NOLOGIN`), **disparador**, **`session_user`** y **`current_user`**, **SQLSTATE** (el código de cinco caracteres con que PostgreSQL informa el resultado de una orden; `00000` es «sin error» y `42501`, permiso denegado; ver [T-N9.2.1](#t-n9-2-1)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E1 | La aplicación da de alta y modifica el tramo con su cuenta y el autor de la sesión; no mueve la línea | C3: la separación de cuentas de la aplicación es del compromiso; las de técnico y consulta, de los Bloques |
| E2 | La aplicación sigue escribiendo el bacheo; el técnico no lo toca | — |
| E3 | Es el escenario del tema: el técnico completa la línea con su cuenta, y la base firma con ella | C5: el tramo dado de alta sin línea por la aplicación se completa desde QGIS |
| E4 | Las cuentas y sus permisos se crean al levantar la base desde cero, con las claves fuera del repositorio; restaurar un respaldo los tiene que conservar | — |
| E5, E6 | No aplica: ni la cuadrilla ni la revisión entran a la base con cuenta propia | — |
| E7 | La matriz de cuentas es un entregable de la tarea 4 del Plan («la matriz detallada es un entregable de la tarea 4», Anexo C): se planifica antes de construir | — |

#### 4. Ejemplos concretos

**EJ-N9.4** (ver [T-N9.3.1](#t-n9-3-1): las versiones, la base por su ruta y la orden). Esta sección usa los pasos 2, 3, 5 y 6 de su `SALIDA.md`, y los archivos que dan las cuentas, los permisos y los datos.

**`db/40-cuentas-qgis.sh`**, las dos cuentas individuales (el archivo entero). Las claves llegan del entorno del contenedor y no quedan escritas:

```bash
#!/bin/bash
# 40-cuentas-qgis.sh · lo corre la imagen de PostGIS una sola vez, después de 20-cuentas.sh y 30-esquema.sh (EJ-N5.8).
# Las dos cuentas individuales que se conectan desde QGIS: la del técnico y la de consulta. Las claves llegan del
# entorno del contenedor (correr.sh las toma de un archivo fuera del repositorio) y no quedan escritas en ningún archivo.
# El técnico entra en el rol tramos_qgis, que creó 20-cuentas.sh y que usa el disparador de la trazabilidad:
# a quien no está en tramos_aplicacion, la base le firma el cambio con el nombre de su cuenta.
# Después, como la dueña, aplica la geometría y los permisos por columna (geometria-y-permisos.sql).
psql -v ON_ERROR_STOP=1 --no-psqlrc --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" \
  -v clave_tecnico="$TRAMOS_TECNICO_CLAVE" -v clave_consulta="$TRAMOS_CONSULTA_CLAVE" <<'SQL'
CREATE ROLE tramos_tecnico  LOGIN PASSWORD :'clave_tecnico';   -- el técnico QGIS: una persona, una cuenta
CREATE ROLE tramos_consulta LOGIN PASSWORD :'clave_consulta';  -- consulta (nivel 1): sólo lee
GRANT tramos_qgis TO tramos_tecnico;
SET ROLE tramos_duenio;
\i /ej/db/geometria-y-permisos.sql
SQL
```

**`db/geometria-y-permisos.sql`**, la geometría y los permisos por columna (entero). Los `REVOKE` existen porque la migración de la trazabilidad había dado `UPDATE` sobre la tabla entera, y un permiso de tabla no se recorta quitando una columna ([T-N2.2.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2)):

```sql
-- geometria-y-permisos.sql · se aplica como la dueña de las tablas (tramos_duenio), sobre el esquema del caso.
-- Lo usan EJ-N9.4 y EJ-N9.5 por su ruta. Se puede volver a aplicar: no rompe nada si ya está.
\set ON_ERROR_STOP 1

-- La geometría del tramo, como la suma la migración Geometria de la guía 1 (EJ-N2.10): una línea en EPSG:4326,
-- que puede faltar. El sistema de referencia es ILUSTRATIVO: el del organismo es «(dato a completar)».
ALTER TABLE "Tramos" ADD COLUMN IF NOT EXISTS "Geometria" geometry(LineString, 4326);

-- QGIS (rol tramos_qgis): da de alta tramos y, de un tramo existente, cambia sólo la geometría, la ruta y el código.
-- La migración de la trazabilidad le había dado UPDATE sobre la tabla entera; aquí se cambia por permisos de columna.
-- No borra: nadie tiene DELETE sobre "Tramos".
REVOKE UPDATE ON "Tramos" FROM tramos_qgis;
GRANT UPDATE ("Geometria", "RutaCodigo", "Codigo") ON "Tramos" TO tramos_qgis;

-- La aplicación (rol tramos_aplicacion) no toca la geometría de un tramo existente: puede modificar todas las
-- columnas menos esa. El INSERT queda sobre la tabla entera, porque EF Core nombra todas las columnas en el alta,
-- también la geometría, con NULL (EJ-N2.10): ese límite queda a la vista en la salida.
REVOKE UPDATE ON "Tramos" FROM tramos_aplicacion;
GRANT UPDATE ("Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo",
              "AutorDelAlta", "AutorDeLaModificacion", "FechaDeAlta", "FechaDeModificacion")
    ON "Tramos" TO tramos_aplicacion;

-- Consulta: lee las tablas del negocio y no modifica nada.
GRANT SELECT ON "Zonas", "Rutas", "Tramos", "Bacheos" TO tramos_consulta;
```

**`db/60-tramos.sql`**, los dos tramos que da de alta la aplicación, sin línea (entero):

```sql
-- 60-tramos.sql · lo corre la imagen una sola vez, después de las zonas y las rutas (50-datos.sql, de EJ-N2.12).
-- Los dos tramos del conjunto de ejemplo, dados de alta por la aplicación, sin dibujo: la línea la pone el técnico
-- desde QGIS. La aplicación informa el autor (la persona de la sesión); la base le cree porque su cuenta está en el
-- rol tramos_aplicacion. Autores y datos ILUSTRATIVOS.
SET SESSION AUTHORIZATION tramos_app;
INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo",
                      "AutorDelAlta", "AutorDeLaModificacion") VALUES
    ('3f1c2a10-0000-4000-8000-000000000020', 'RN99990020', 1, 0,    12.5, 'RN9999', 'ana.carga',  'ana.carga'),
    ('3f1c2a10-0000-4000-8000-000000000030', 'RN99990030', 2, 12.5, 20,   'RN9999', 'beto.carga', 'beto.carga');
RESET SESSION AUTHORIZATION;
```

**El disparador de fecha y autor** no se copia aquí: es el de la guía 1, [T-N2.5.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1), y está en `Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/db/esquema.sql`, que viene de su migración. Para leer el paso 5 alcanza su condición:

`pg_has_role(session_user, 'tramos_aplicacion', 'MEMBER')` pregunta si la cuenta de la conexión es miembro del rol de la aplicación. Si lo es, la base le cree el autor que trae la fila; si no, lo pisa.

**`tests/que-puede-cada-una.sql`**, qué puede cada cuenta sobre `"Tramos"`, según la base (entero). `has_table_privilege` y `has_column_privilege` le preguntan a la base si una cuenta tiene un permiso:

```sql
-- EJ-N9.4 · Qué puede cada cuenta sobre "Tramos", según la base. Se corre con la cuenta de administración.
\pset null '(sin dato)'
SELECT r.rolname AS cuenta, r.rolsuper AS superusuario,
       coalesce((SELECT string_agg(g.rolname, ', ') FROM pg_auth_members m JOIN pg_roles g ON g.oid = m.roleid
                 WHERE m.member = r.oid), '') AS en_los_roles
FROM pg_roles r WHERE r.rolname IN ('tramos_app', 'tramos_tecnico', 'tramos_consulta') ORDER BY 1;

SELECT p.permiso,
       CASE WHEN p.columna IS NULL THEN has_table_privilege('tramos_app', '"Tramos"', p.permiso)
            ELSE has_column_privilege('tramos_app', '"Tramos"', p.columna, p.permiso) END      AS tramos_app,
       CASE WHEN p.columna IS NULL THEN has_table_privilege('tramos_tecnico', '"Tramos"', p.permiso)
            ELSE has_column_privilege('tramos_tecnico', '"Tramos"', p.columna, p.permiso) END  AS tramos_tecnico,
       CASE WHEN p.columna IS NULL THEN has_table_privilege('tramos_consulta', '"Tramos"', p.permiso)
            ELSE has_column_privilege('tramos_consulta', '"Tramos"', p.columna, p.permiso) END AS tramos_consulta,
       coalesce(p.columna, '(la tabla)') AS sobre
FROM (VALUES (1, 'SELECT', NULL), (2, 'INSERT', NULL), (3, 'UPDATE', 'Geometria'), (4, 'UPDATE', 'Codigo'),
             (5, 'UPDATE', 'RutaCodigo'), (6, 'UPDATE', 'ProgresivaOrigenKm'), (7, 'UPDATE', 'AutorDeLaModificacion'),
             (8, 'DELETE', NULL)) AS p(orden, permiso, columna)
ORDER BY p.orden;
```

Su salida (`SALIDA.md`, paso 2):

```text
### 2 · qué puede cada cuenta, según la base
Null display is "(sin dato)".
     cuenta      | superusuario |   en_los_roles    
-----------------+--------------+-------------------
 tramos_app      | f            | tramos_aplicacion
 tramos_consulta | f            | 
 tramos_tecnico  | f            | tramos_qgis
(3 rows)

 permiso | tramos_app | tramos_tecnico | tramos_consulta |         sobre         
---------+------------+----------------+-----------------+-----------------------
 SELECT  | t          | t              | t               | (la tabla)
 INSERT  | t          | t              | f               | (la tabla)
 UPDATE  | f          | t              | f               | Geometria
 UPDATE  | t          | t              | f               | Codigo
 UPDATE  | t          | t              | f               | RutaCodigo
 UPDATE  | t          | f              | f               | ProgresivaOrigenKm
 UPDATE  | t          | f              | f               | AutorDeLaModificacion
 DELETE  | f          | f              | f               | (la tabla)
(8 rows)
```

Se lee por columna: la aplicación no cambia la línea; el técnico cambia la línea, el código y la ruta, y nada más; consulta sólo lee; nadie borra.

**`src/editar-como-tecnico.py`**, la edición del técnico, tres fallas provocadas y la captura (sin el código de la captura, que es el de [T-N9.2.4](#t-n9-2-4)):

```python
"""EJ-N9.4 · Con la cuenta del técnico: completa la línea de los dos tramos y prueba tres cambios que no le
corresponden. Exporta el mapa a PNG. Uso: python3 editar-como-tecnico.py <captura.png>"""
import os
import sys

from qgis.core import (QgsCoordinateReferenceSystem, QgsGeometry, QgsMapRendererSequentialJob, QgsMapSettings,
                       QgsProject)
from qgis.PyQt.QtCore import QSize
from qgis.PyQt.QtGui import QColor

import comun

CAPTURA = sys.argv[1]
app = comun.iniciar()
proyecto = QgsProject.instance()
print("cuenta de la conexión (PGUSER):", os.environ["PGUSER"])
print("proyecto abierto:", proyecto.read(comun.PROYECTO), proyecto.fileName())
capa = proyecto.mapLayersByName(comun.CAPA_TRAMOS)[0]
print(comun.describir(capa))
print("lo que QGIS ofrece con esta cuenta:", comun.que_ofrece(capa))
print("antes:")
comun.listar(capa)

# Las líneas son ILUSTRATIVAS: la de RN99990020 es la del tramo sintético del complemento de Entorno (EJ-N6.6, donde se llama RN99990040).
LINEA_20 = QgsGeometry.fromWkt("LINESTRING(-58.4 -34.6, -58.35 -34.62)")
LINEA_30 = QgsGeometry.fromWkt("LINESTRING(-58.35 -34.62, -58.32 -34.635, -58.3 -34.65)")
fid = lambda codigo: comun.tramo(capa, codigo).id()
campo = lambda nombre: capa.fields().indexOf(nombre)

print()
edicion = comun.intentar(capa, "1 · completar la línea de los dos tramos",
                         lambda: capa.changeGeometry(fid("RN99990020"), LINEA_20)
                         and capa.changeGeometry(fid("RN99990030"), LINEA_30))
borrar = comun.intentar(capa, "2 · falla provocada: borrar RN99990030",
                        lambda: capa.deleteFeature(fid("RN99990030")))
progresiva = comun.intentar(capa, "3 · falla provocada: cambiar la progresiva de origen de RN99990030 (de 12,5 a 13)",
                            lambda: capa.changeAttributeValue(fid("RN99990030"), campo("ProgresivaOrigenKm"), 13))
firma = comun.intentar(capa, "4 · falla provocada: firmar la modificación de RN99990020 como ana.carga",
                       lambda: capa.changeAttributeValue(fid("RN99990020"), campo("AutorDeLaModificacion"),
                                                         "ana.carga"))
print()
print("después:")
comun.listar(capa)

# La captura del mapa a PNG, sin fondo de calles: la misma de pegar-linea.py (T-N9.2.4, parte 4).
# Entera, en el archivo de la carpeta del ejemplo.

esperado = edicion and not (borrar or progresiva or firma) and guardada and len(colores) > 1
print("resultado del técnico:", "como se esperaba" if esperado else "DISTINTO de lo esperado")
proyecto.clear()
app.exitQgis()
sys.exit(0 if esperado else 1)
```

Su salida (`SALIDA.md`, paso 3):

```text
######## python3 editar-como-tecnico.py /ej/capturas/tramos-en-qgis.png
QStandardPaths: XDG_RUNTIME_DIR not set, defaulting to '/tmp/runtime-ubuntu'
cuenta de la conexión (PGUSER): tramos_tecnico
proyecto abierto: True /ej/src/tramos.qgs
Tramos · proveedor postgres · válida True · SRC EPSG:4326 · tipo LineString · 2 elementos
lo que QGIS ofrece con esta cuenta: Add Features, Change Attribute Values, Fast Access to Features at ID, Change Geometries, Presimplify Geometries, Presimplify Geometries with Validity Check, Simultaneous Geometry and Attribute Updates, Transactions, Curved Geometries
antes:
  RN99990020 · (sin dibujo) · alta ana.carga · modificación ana.carga 2026-12-09 16:03:24 UTC
  RN99990030 · (sin dibujo) · alta beto.carga · modificación beto.carga 2026-12-09 16:03:24 UTC

1 · completar la línea de los dos tramos
    QGIS acepta el cambio en la capa: True · commitChanges: True
     SUCCESS: 2 geometries were changed.
2 · falla provocada: borrar RN99990030
    QGIS acepta el cambio en la capa: False · commitChanges: True
3 · falla provocada: cambiar la progresiva de origen de RN99990030 (de 12,5 a 13)
    QGIS acepta el cambio en la capa: True · commitChanges: False
     ERROR: 1 attribute value change(s) not applied.
     
  Provider errors:
         PostGIS error while changing attributes: ERROR:  permission denied for table Tramos
    
4 · falla provocada: firmar la modificación de RN99990020 como ana.carga
    QGIS acepta el cambio en la capa: True · commitChanges: False
     ERROR: 1 attribute value change(s) not applied.
     
  Provider errors:
         PostGIS error while changing attributes: ERROR:  permission denied for table Tramos
    

después:
  RN99990020 · LineString (-58.4 -34.6, -58.35 -34.62) · alta ana.carga · modificación tramos_tecnico 2026-12-09 16:03:30 UTC
  RN99990030 · LineString (-58.35 -34.62, -58.32 -34.635, -58.3 -34.65) · alta beto.carga · modificación tramos_tecnico 2026-12-09 16:03:30 UTC
captura: /ej/capturas/tramos-en-qgis.png · guardada True · 900×600 · colores distintos (un píxel de cada 2×2): 30
resultado del técnico: como se esperaba
rc: 0
rc del contenedor de QGIS: 0
```

Se lee en cuatro partes. **Lo que QGIS ofrece:** agregar, cambiar atributos y cambiar geometrías; no borrar. **El cambio 1** entra y se guarda. **El cambio 2**, borrar, QGIS ni lo acepta en la capa («acepta el cambio: False»), porque la cuenta no puede borrar; `commitChanges: True` sólo dice que no había nada que guardar. **Los cambios 3 y 4** QGIS los acepta en la capa, porque ve que la cuenta puede cambiar atributos, pero no cuáles; al guardar, la base los rechaza con `permission denied for table Tramos`. En «después», la modificación de los dos tramos quedó firmada por `tramos_tecnico`, con la hora del servidor, y el autor del alta no cambió. La captura, `capturas/tramos-en-qgis.png`, es el mapa que exportó QGIS: las dos líneas, en azul, sobre fondo blanco, sin calles, porque no se pidió ninguna tesela.

**`tests/comprobar.sql`**, la consulta que muestra capa, autor y fecha, y las comprobaciones (entero):

```sql
-- EJ-N9.4 · La consulta que muestra capa, autor y fecha, y las comprobaciones (ON_ERROR_STOP).
\set ON_ERROR_STOP 1
\pset null '(sin dato)'
SELECT 'Tramos'                                                                      AS capa,
       "Codigo"                                                                      AS codigo,
       "AutorDelAlta"                                                                AS alta_por,
       to_char("FechaDeAlta" AT TIME ZONE 'UTC', 'YYYY-MM-DD HH24:MI:SS') || ' UTC'  AS alta_el,
       "AutorDeLaModificacion"                                                       AS modificado_por,
       to_char("FechaDeModificacion" AT TIME ZONE 'UTC', 'YYYY-MM-DD HH24:MI:SS') || ' UTC' AS modificado_el,
       ST_AsText("Geometria", 5)                                                     AS geometria,
       "ProgresivaOrigenKm"                                                          AS prog_origen_km
FROM "Tramos" ORDER BY "Codigo";

DO $$
DECLARE r record;
BEGIN
    IF (SELECT count(*) FROM "Tramos") <> 2 THEN RAISE EXCEPTION 'se borró un tramo'; END IF;
    FOR r IN SELECT * FROM "Tramos" LOOP
        IF r."Geometria" IS NULL THEN RAISE EXCEPTION '% sigue sin línea', r."Codigo"; END IF;
        IF r."AutorDeLaModificacion" <> 'tramos_tecnico' THEN
            RAISE EXCEPTION '% · modificación firmada por % (se esperaba tramos_tecnico)', r."Codigo", r."AutorDeLaModificacion";
        END IF;
        IF r."FechaDeModificacion" <= r."FechaDeAlta" THEN RAISE EXCEPTION '% · la fecha de modificación no avanzó', r."Codigo"; END IF;
    END LOOP;
    IF (SELECT "AutorDelAlta" FROM "Tramos" WHERE "Codigo" = 'RN99990020') <> 'ana.carga' THEN RAISE EXCEPTION 'cambió el autor del alta'; END IF;
    IF (SELECT "ProgresivaOrigenKm" FROM "Tramos" WHERE "Codigo" = 'RN99990030') <> 12.5 THEN RAISE EXCEPTION 'cambió la progresiva'; END IF;
    IF (SELECT ST_AsText("Geometria", 5) FROM "Tramos" WHERE "Codigo" = 'RN99990020') <> 'LINESTRING(-58.4 -34.6,-58.35 -34.62)' THEN
        RAISE EXCEPTION 'la línea de RN99990020 no es la que dibujó el técnico';
    END IF;
    RAISE NOTICE 'comprobaciones de EJ-N9.4: todas en verde';
END $$;
```

Su salida (`SALIDA.md`, paso 5). Las horas van en UTC: 16:03 es 13:03 en la Argentina:

```text
### 5 · la consulta: capa, autor y fecha
Null display is "(sin dato)".
  capa  |   codigo   |  alta_por  |         alta_el         | modificado_por |      modificado_el      |                       geometria                       | prog_origen_km 
--------+------------+------------+-------------------------+----------------+-------------------------+-------------------------------------------------------+----------------
 Tramos | RN99990020 | ana.carga  | 2026-12-09 16:03:24 UTC | tramos_tecnico | 2026-12-09 16:03:30 UTC | LINESTRING(-58.4 -34.6,-58.35 -34.62)                 |          0.000
 Tramos | RN99990030 | beto.carga | 2026-12-09 16:03:24 UTC | tramos_tecnico | 2026-12-09 16:03:30 UTC | LINESTRING(-58.35 -34.62,-58.32 -34.635,-58.3 -34.65) |         12.500
(2 rows)

psql:/ej/tests/comprobar.sql:31: NOTICE:  comprobaciones de EJ-N9.4: todas en verde
DO
```

**Las mismas fallas por SQL, con cada cuenta y sin QGIS** (`SALIDA.md`, paso 6). `correr.sh` manda cada orden con la cuenta de la vía y muestra su SQLSTATE; las órdenes son las de la línea `---`:

```text
### 6 · las mismas fallas por SQL, con cada cuenta (sin QGIS de por medio)
--- tramos_app: UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.41 -34.6, -58.35 -34.62)', 4326) WHERE "Codigo" = 'RN99990020'
ERROR:  permission denied for table Tramos
SQLSTATE: 42501
--- tramos_app: UPDATE "Tramos" SET "ProgresivaDestinoKm" = 12.5, "AutorDeLaModificacion" = 'ana.carga' WHERE "Codigo" = 'RN99990020'
SQLSTATE: 00000
--- tramos_tecnico: DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990030'
ERROR:  permission denied for table Tramos
SQLSTATE: 42501
--- tramos_tecnico: UPDATE "Tramos" SET "AutorDeLaModificacion" = 'ana.carga' WHERE "Codigo" = 'RN99990020'
ERROR:  permission denied for table Tramos
SQLSTATE: 42501
--- tramos_consulta: UPDATE "Tramos" SET "Codigo" = 'RN99990099' WHERE "Codigo" = 'RN99990030'
ERROR:  permission denied for table Tramos
SQLSTATE: 42501
--- tras la modificación de la aplicación (sin la línea): quién firmó cada tramo
   Codigo   | AutorDelAlta | AutorDeLaModificacion |                       geometria                       
------------+--------------+-----------------------+-------------------------------------------------------
 RN99990020 | ana.carga    | ana.carga             | LINESTRING(-58.4 -34.6,-58.35 -34.62)
 RN99990030 | beto.carga   | tramos_tecnico        | LINESTRING(-58.35 -34.62,-58.32 -34.635,-58.3 -34.65)
(2 rows)
```

La aplicación no mueve la línea, pero sí cambia sus columnas y firma con el autor de la sesión, `ana.carga`: la base le cree porque es miembro de `tramos_aplicacion`. Por eso `RN99990020` termina con autor de modificación `ana.carga`, y `RN99990030` sigue con `tramos_tecnico`. «Sin suplantación» tiene así dos capas para el técnico: no puede escribir la columna del autor (`42501`) y, aunque pudiera, el disparador la pisaría con su cuenta.

#### 5. Preguntas guía

- ¿Por qué el técnico puede mover un tramo y la aplicación no, si las dos cuentas escriben en la misma tabla?
  *Pista:* parte 2, primera pregunta; la salida del paso 2 y los `GRANT UPDATE (…)` de `geometria-y-permisos.sql`.
- ¿Qué prueba demuestra que el técnico no borra, y qué demuestra cada una de sus dos mitades, la de QGIS y la de SQL?
  *Pista:* parte 4, paso 3, cambio 2, y paso 6, el `DELETE` de `tramos_tecnico`.
- ¿Qué no puede leer la cuenta de consulta, según el Plan, y qué parte de eso comprueba EJ-N9.4?
  *Pista:* la cita del Plan en la primera pregunta de la parte 2, y los `GRANT SELECT` de `geometria-y-permisos.sql`: el ejemplo comprueba que no escribe. Que no lea las cuentas de la aplicación no lo comprueba hoy ningún ejemplo: ver [T-N9.3.3](#t-n9-3-3), parte 4, «Lo que no hace EJ-N9.5», y [T-N5.4.2](../02-Pruebas/Pruebas.md#t-n5-4-2).
- Llega un técnico nuevo. ¿Qué órdenes corrés, y cuál no tenés que tocar?
  *Pista:* parte 2, segunda pregunta, y `40-cuentas-qgis.sh`.
- QGIS acepta el cambio de la progresiva y después «no se guarda». ¿Quién lo frenó, y por qué QGIS no lo supo antes?
  *Pista:* parte 2, el «qué no es» de la segunda pregunta de [T-N9.3.1](#t-n9-3-1), y el paso 3, cambio 3.
- ¿Cuándo no aplica? Cuando nadie escribe en la base por fuera de la aplicación: si la geometría entrara por la API, alcanzaría con la cuenta de la aplicación y el autor desde la identidad.
  *Pista:* [T-N9.3.1](#t-n9-3-1), «¿Cuándo no aplica?», y la opción 2 de [T-N1.7.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `GRANT UPDATE ON "Tramos" TO tramos_qgis` | `GRANT UPDATE ("Geometria", "RutaCodigo", "Codigo") ON "Tramos" TO tramos_qgis` |
| `GRANT UPDATE …` y después `REVOKE UPDATE ("Superficie") …` | `REVOKE UPDATE` de la tabla y `GRANT UPDATE (…)` con la lista de columnas permitidas |
| El autor lo manda QGIS en una columna que el técnico completa | El autor lo pone la base con la cuenta de la conexión, y el técnico no puede escribir esa columna |
| «QGIS dejó cambiar la progresiva» (porque la aceptó en la capa) | «QGIS la aceptó en la capa y la base la rechazó al guardar: `permission denied`» |
| Una cuenta `qgis` para todos | Un rol `tramos_qgis` sin ingreso y una cuenta por técnico |

**Antipatrones.** Dar permisos a la tabla entera y confiar en QGIS. Compartir una cuenta entre técnicos. Leer el autor con `current_user` dentro de una función con `SECURITY DEFINER`. Dar por cerrado el «no toca geometría» de la aplicación sin mirar el alta.

**Puntos clave.**
- Una cuenta por técnico; los permisos, en el rol.
- Permisos por columna: lista de lo permitido, no tabla menos una.
- El autor lo pone la base con `session_user`; la fecha, el servidor.
- QGIS ofrece según la tabla y la base decide por columna.
- La aplicación no mueve la línea, pero su alta todavía puede traerla: límite declarado.

#### 7. Anexo

**La matriz de cuentas sobre una tabla, comentada.** El Plan la pide como entregable de la tarea 4; ésta es su forma para la tabla del tramo, con lo que dio EJ-N9.4. Cada fila es un permiso y cada columna, una cuenta:

| Permiso | Pregunta que lo completa | Aplicación | Técnico | Consulta |
| --- | --- | --- | --- | --- |
| Leer | ¿Quién necesita ver la tabla con sus bajas? | sí | sí | sí |
| Dar de alta | ¿Por qué vías nace un tramo? | sí | sí, sobre la tabla entera: también superficie y progresivas (límite declarado) | no |
| Cambiar la línea | ¿Qué vía es dueña del dibujo? | no | sí | no |
| Cambiar código y ruta | ¿Qué datos tienen dos vías, por decisión del organismo? | sí | sí | no |
| Cambiar los demás datos | ¿Qué es sólo de la aplicación? | sí | no | no |
| Escribir el autor | ¿A qué cuenta le cree la base el autor que trae la fila? | sí (rol `tramos_aplicacion`) | no | no |
| Borrar | ¿Alguien borra, si las bajas son lógicas? | no | no | no |

**Lista de verificación.**
- [ ] Cada técnico tiene su cuenta, miembro de `tramos_qgis`; el rol no tiene ingreso.
- [ ] Los permisos de `UPDATE` del técnico son por columna, y la consulta de permisos lo muestra.
- [ ] Ninguna cuenta tiene `DELETE` sobre la tabla.
- [ ] Una modificación desde QGIS queda con el nombre de la cuenta y la hora del servidor, y el autor del alta no cambia.
- [ ] El técnico no puede escribir la columna del autor (la falla está corrida).
- [ ] Las claves de las cuentas están fuera del repositorio.

**Fuentes.** PostgreSQL 18, *System Information Functions and Operators*, [postgresql.org/docs/18/functions-info.html](https://www.postgresql.org/docs/18/functions-info.html), consultada el 2026-12-09. Repositorio de guías: `Ejemplos/Complementos/Mapas/EJ-N9.4-QGIS-Dos-Cuentas/` (`db/`, `src/editar-como-tecnico.py`, `tests/`, `SALIDA.md`) y `Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/db/` (`20-cuentas.sh`, `esquema.sql`). Plan de Trabajo de la PPS, Anexo C («Trazabilidad», «Qué puede hacer cada cuenta»).

<a id="t-n9-3-5"></a>
### T-N9.3.5 Google Earth → KMZ → QGIS

Marca PPS: esencial (parte conceptual) · Escenarios: E3, E7 · Ejemplos: EJ-N9.3 (AC, ver [T-N9.2.4](#t-n9-2-4))

#### 1. Resumen ejecutivo

**Qué se aprende.** A describir cómo llega hoy a QGIS una línea que el organismo dibujó en Google Earth, y a escribir sobre eso, y sobre el trabajo con QGIS en la base, la sección C del estudio de factibilidad: un registro de decisión de no más de dos horas.

**Qué se necesita.** [T-N9.3.1](#t-n9-3-1) y [T-N9.3.2](#t-n9-3-2); el KMZ y lo que trae, de [T-N9.2.4](#t-n9-2-4); y la forma del registro de decisión de la guía 1 ([T-N1.7.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2)).

Antes de que exista el sistema, el organismo ya dibuja su red: en QGIS, o en Google Earth, y de ahí a QGIS. El Plan de Trabajo de la PPS le pide a cada practicante una sección del estudio de factibilidad, y la del perfil C es ésta: «C, el trabajo con QGIS sobre la base, incluida la vía Google Earth → KMZ → QGIS» (tarea 3). No es una sección de código: es la que pone por escrito cómo trabaja el técnico, qué puede cada cuenta, qué deja la trazabilidad y qué no controla nadie. En la ruta de la PPS se escribe en la tarea 3, antes de construir, así que se apoya en lo conceptual de las dos secciones anteriores; con los Bloques, la evidencia de EJ-N9.3 a EJ-N9.5 la completa.

#### 2. Definición

**¿Cómo llega hoy a QGIS una línea que el organismo dibujó en Google Earth?**

**Respuesta: se exporta de Google Earth en un archivo KMZ, el técnico lo abre en QGIS como una capa más y copia la línea en la capa de tramos; el sistema no lee el archivo.**

Resuelve qué parte del camino es del organismo y cuál toca el sistema. Cómo dibuja hoy el organismo sus líneas se cuenta en [T-N9.2.4](#t-n9-2-4); el estudio releva «cómo se lleva hoy la línea de Google Earth a QGIS, con los archivos KMZ que entregó el organismo» (Anexo A.4, punto 1). Desde que la línea está en la capa de tramos, el resto es lo de [T-N9.3.1](#t-n9-3-1) y [T-N9.3.2](#t-n9-3-2): la guarda la cuenta del técnico y la base pone el autor. EJ-N9.3 recorre ese camino con un KMZ sintético ([T-N9.2.4](#t-n9-2-4)). **Qué no es:** la importación del KMZ al sistema, la vía (d) del Plan, en la que el panel lee el archivo y completa la geometría; el organismo la dejó así: «Fuera del compromiso: opcional si alcanza el tiempo o mejora futura» (Anexo A.4) y su costo lo mide la prueba exploratoria de [T-N9.2.5](#t-n9-2-5).

**¿Qué documento deja el practicante sobre el trabajo con QGIS, y con qué forma?**

**Respuesta: la sección C del estudio de factibilidad, escrita como registro de decisión de arquitectura y en no más de dos horas.**

Un **registro de decisión de arquitectura** (ADR, por *Architecture Decision Record*) es un documento corto con un contexto, una pregunta, las opciones con su costo y lo que se decide o lo que falta para decidir ([T-N1.7.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2)). Resuelve que el trabajo con QGIS quede escrito con su evidencia antes del informe preliminar del Encuentro 2. El Plan fija la forma y el tope: cada practicante redacta su sección «con la forma de un registro de decisión de arquitectura y en no más de dos horas», y la C es «el trabajo con QGIS, incluida la vía Google Earth → KMZ → QGIS (punto 2)» (Anexo A.4). El punto 2 dice qué cubre: «alta de tramos con su ruta y su código, corrección de geometría, ruta y código, cuentas individuales, qué puede modificar cada una, trazabilidad y sus límites», con la edición simultánea entre ellos, y «el estudio recomienda cómo organizar el trabajo para evitarlo» (Anexo A.4). **Qué no es:** una comparación de vías para que el organismo elija. El Plan lo aclara: «El estudio de factibilidad ya no compara vías para que el organismo elija: documenta el trabajo con la geometría y mide el costo de la única mejora que el organismo dejó abierta» (Anexo A.4). La vía de QGIS ya la decidió el organismo; la sección la documenta y dice sus límites.

**¿Quién decide si se puede dibujar sobre la imagen de Google Earth?**

**Respuesta: el organismo, que lo declaró por escrito; el Plan, la sección y la guía sólo registran esa decisión.**

Resuelve una pregunta que el practicante no puede contestar solo: las condiciones de uso de una imagen ajena. El Plan dice que Google Earth «tiene condiciones de uso adicionales» y que el organismo «declaró, el 30 de septiembre de 2026, que esas condiciones ya están vistas y que la imagen se puede usar para dibujar su red; este plan registra esa decisión y no emite una opinión propia sobre el alcance de la licencia» (Anexo G). **Qué no es:** una opinión del complemento. Este complemento tampoco la da: la sección C cita la declaración del organismo con su fecha y no la interpreta. Es distinto del fondo de calles del mapa, cuyas condiciones sí trata este complemento ([T-N9.4.6](#t-n9-4-6)).

Términos de apoyo: **registro de decisión de arquitectura (ADR)**; **estudio de factibilidad** (en el Plan, el documento de la tarea 3 con las secciones A, B y C de los tres practicantes); **informe preliminar** (la entrega del estudio en el Encuentro 2).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E3 | La línea dibujada en Google Earth entra por QGIS, con la cuenta del técnico; la sección C documenta ese camino | C3: en la tarea 3 se escribe en lo conceptual; con los Bloques se completa con las corridas |
| E7 | La sección C es parte del estudio que se entrega antes de construir: deja escritas las cuentas, la trazabilidad y los límites que la tarea 4 convierte en tareas | C1: con el método tradicional o con SDD, la sección es la misma; con SDD, sus límites pasan a la especificación como restricciones |
| E1, E2 | No aplica: el alta del tramo y del bacheo en el panel no pasan por Google Earth | — |
| E4 | No aplica: levantar el sistema desde cero no depende de cómo se dibujó la red | — |
| E5, E6 | No aplica: la captura en el camino y la revisión son de [U-N9.5](#u-n9-5) | — |

#### 4. Ejemplos concretos

**EJ-N9.3 (AC, ver [T-N9.2.4](#t-n9-2-4)).** De ese ejemplo, esta sección usa dos hechos: que QGIS abre el KMZ sin convertirlo y que la línea se pega en el tramo que no tenía dibujo con la cuenta del técnico, con autor y fecha comprobados por una consulta; y la falla de la altura, que la sección C tiene que nombrar entre los límites: la línea con altura no entra en la columna sin altura. El Plan deja esa comprobación para la tarea 7, «con un archivo real» (Anexo C); el KMZ de EJ-N9.3 es sintético. Dónde: `Ejemplos/Complementos/Mapas/EJ-N9.3-KMZ-En-QGIS/` del repositorio de guías, corrida del 2026-12-09, con las versiones de EJ-N9.4 ([T-N9.3.1](#t-n9-3-1)). Se corre desde la raíz del repositorio de guías:

```bash
bash Ejemplos/Complementos/Mapas/EJ-N9.3-KMZ-En-QGIS/correr.sh
```

**La sección C, un borrador de ejemplo.** No tiene corrida propia: es un documento. Lo que sigue es ILUSTRATIVO, armado con las corridas de este complemento para mostrar el grado de detalle; no es la sección de ningún practicante, y los datos del organismo que faltan van marcados. Usa la plantilla del registro de decisión de la guía 1 ([T-N1.7.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2)):

~~~markdown
# Estudio de factibilidad · Sección C · El trabajo con QGIS sobre la base

Estado: abierto (informe preliminar) · Fecha: <fecha del Encuentro 2> · Autor: <practicante C>

## Contexto
- El organismo dibuja la red en QGIS o en Google Earth y la lleva a QGIS en KMZ (Plan, §2.1).
- La vía de QGIS la decidió el organismo; la importación de KMZ al sistema quedó como mejora opcional (Plan, A.4).
- QGIS se conecta directo a la base: lo que tiene que valer para QGIS vive en la base (Plan, Anexo C).

## Pregunta
¿Cómo trabaja el técnico con QGIS sobre la base, qué puede cada cuenta, qué queda registrado y qué no controla nadie?

## Lo que se propone (y su evidencia)
1. Una cuenta por técnico, miembro de un rol de QGIS: alta de tramos; línea, ruta y código; no borra.
   Evidencia: EJ-N9.4, pasos 2, 3 y 6.
2. Una cuenta de consulta por persona: lee las tablas con las bajas marcadas y la capa publicada.
   Evidencia: EJ-N9.4, paso 4; EJ-N9.5, paso 4.
3. Fecha y autor puestos por la base, con el nombre de la cuenta. Mecanismo: el del ADR de trazabilidad de la tarea 3 (abierto).
   Evidencia: EJ-N9.4, paso 5.
4. Las reglas del dato en la base: fuera de la provincia, tramo incompleto.
   Evidencia: EJ-N9.5, pasos 3 y 4.
5. La línea de Google Earth llega por KMZ y se pega en QGIS; la altura no entra en la columna.
   Evidencia: EJ-N9.3. Con un archivo real del organismo: tarea 7.

## Límites
- Edición simultánea: QGIS no la controla; prevalece el último que guarda (EJ-N9.5, paso 6).
  Recomendación: asignar zonas o rutas por técnico; la fecha y el autor permiten ver un cambio pisado.
- La aplicación no mueve la línea, pero su alta todavía puede traerla (EJ-N9.4; límite de EJ-N2.10).
- Las condiciones de uso de la imagen de Google Earth: las declaró el organismo el 30/9/2026; esta sección no opina.

## Lo que falta para cerrar
- El SRC que usa el organismo en QGIS (dato a completar).
- Quiénes editan y en qué zonas (relevamiento de la tarea 1).
- Cómo se trata la altura y el SRC al pegar, con un KMZ real (tarea 7).
~~~

#### 5. Preguntas guía

- ¿Qué condiciones tiene la imagen de Google Earth, y quién las resolvió?
  *Pista:* parte 2, tercera pregunta: la cita del Anexo G y qué hace con ella la sección.
- ¿Cuándo no hace falta pasar por Google Earth?
  *Pista:* parte 2, primera pregunta: la cita de la §2.1, que nombra las dos herramientas donde se dibuja.
- Te piden que la sección C «compare QGIS con editar en el panel». ¿Qué contestás, con qué cita?
  *Pista:* parte 2, el «qué no es» de la segunda pregunta.
- ¿Qué límite del trabajo con QGIS tiene que recomendar cómo evitarlo la sección, según el Plan, y qué recomendación tiene ya escrita el Plan?
  *Pista:* parte 2, segunda pregunta (el punto 2 del Anexo A.4), y el borrador de la parte 4, «Límites».
- ¿Qué evidencia puede citar la sección en la tarea 3, cuando todavía no se construyó nada, y cuál se suma con los Bloques?
  *Pista:* parte 1, último párrafo, y la columna «Evidencia» del borrador.
- ¿Cuándo no aplica? Cuando el organismo entrega la red ya cargada en una capa de la base y nadie la vuelve a dibujar: entonces no hay vía Google Earth que documentar, y la sección queda con el trabajo con QGIS sobre la base.
  *Pista:* el punto 1 del Anexo A.4, que pregunta «si la red ya existe como capa».

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «QGIS permite editar con seguridad» | «La cuenta del técnico cambia sólo línea, ruta y código, y no borra (EJ-N9.4, pasos 2 y 6)» |
| «Se recomienda Google Earth porque su imagen es libre» | «El organismo declaró que la imagen se puede usar para dibujar su red (30/9/2026); la sección lo registra» |
| Una tabla que compara QGIS con editar en el panel | La vía decidida, documentada con sus cuentas, su trazabilidad y sus límites |
| «La edición simultánea no es un problema» | «QGIS no la controla; se recomienda asignar zonas o rutas por técnico» |
| Ocho páginas, sin evidencia | Una página o dos, cada afirmación con su corrida o su cita |

**Antipatrones.** Opinar sobre la licencia de una imagen ajena. Volver a comparar vías que el organismo ya decidió. Escribir la sección como un tutorial de QGIS. Pasar las dos horas: el Plan dice que la sección se entrega «con lo que haya» y la tarea 9 la completa (tarea 3).

**Puntos clave.**
- La línea de Google Earth llega a QGIS por KMZ; el sistema no lee el archivo.
- La sección C documenta una vía decidida: no compara.
- Forma de registro de decisión, dos horas, cada afirmación con evidencia.
- Las condiciones de la imagen las resolvió el organismo; la sección las cita.

#### 7. Anexo

**La plantilla del registro de decisión, aplicada a la sección C.** La plantilla es `Plantilla-ADR.md`, de la guía 1 ([T-N1.7.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2)): no se copia aquí. Ésta es la pregunta de cada campo para la sección C:

| Campo | Pregunta que lo completa en la sección C |
| --- | --- |
| Estado | ¿Es el informe preliminar (tarea 3) o la versión final (tarea 9)? |
| Contexto | ¿Qué decidió ya el organismo sobre la geometría, y con qué fecha? |
| Pregunta | ¿Qué hay que dejar escrito del trabajo con QGIS sobre la base? |
| Opciones | En la sección C no hay vías que comparar: ¿qué alternativas de organización del trabajo (zonas por técnico, otra) se consideraron para la edición simultánea? |
| Lo que se propone | ¿Qué puede cada cuenta, cómo queda la trazabilidad y qué reglas frena la base? ([T-N9.3.2](#t-n9-3-2), [T-N9.3.4](#t-n9-3-4)) |
| Evidencia | ¿Qué corrida, cita del relevamiento o fuente oficial sostiene cada punto, y qué es sólo estimado? |
| Límites | ¿Qué no controla QGIS, ni la base? |
| Lo que falta para cerrar | ¿Qué dato del organismo falta, y en qué tarea se obtiene? |

**Lista de verificación.**
- [ ] Cubre lo que pide el punto 2 del Anexo A.4: alta, corrección, cuentas, qué modifica cada una, trazabilidad y sus límites.
- [ ] Nombra la vía Google Earth → KMZ → QGIS y la distingue de la importación al sistema.
- [ ] Recomienda cómo organizar el trabajo ante la edición simultánea.
- [ ] Cita la declaración del organismo sobre la imagen, sin opinar.
- [ ] Cada punto tiene su evidencia, y lo estimado está separado de lo verificado.
- [ ] Se escribió en dos horas o menos.

**Fuentes.** Repositorio de guías: `Ejemplos/Complementos/Mapas/EJ-N9.3-KMZ-En-QGIS/` (`SALIDA.md`), corrida del 2026-12-09. Plan de Trabajo de la PPS, §2.1, tarea 3, Anexo A.4, Anexo C y Anexo G.

<a id="t-n9-3-3"></a>
### T-N9.3.3 Capa publicada

Marca PPS: complementario · Escenarios: E1, E3 · Ejemplos: EJ-N9.5 (AC)

#### 1. Resumen ejecutivo

**Qué se aprende.** A darle a quien sólo consulta una capa lista para abrir en QGIS, que muestra lo mismo que el mapa del panel: sin los tramos dados de baja, con los nombres en lugar de los números de catálogo y con las claves que permiten cruzarla con otros datos. Y a distinguirla de la tabla, que también puede abrir y que muestra las bajas.

**Qué se necesita.** EJ-N9.4 y sus cuentas ([T-N9.3.1](#t-n9-3-1), [T-N9.3.2](#t-n9-3-2)); la baja lógica de la guía 1 ([T-N2.5.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-2)).

En la aplicación, la baja lógica esconde un tramo: EF Core filtra las filas dadas de baja en cada consulta ([T-N2.5.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-2)). QGIS no pasa por EF Core: lee la tabla tal como está, y en la tabla la baja sigue ahí, marcada. Si quien consulta abre la tabla, ve un tramo que el mapa ya no muestra. El Plan de Trabajo de la PPS resuelve eso con una capa aparte, que es lo que el mapa del panel ([U-N9.4](#u-n9-4)) y QGIS leen por igual. Esta sección la construye como una vista de la base, la abre en QGIS con la cuenta de consulta y la compara con la tabla.

#### 2. Definición

**¿Qué abre quien sólo consulta, para ver lo mismo que el mapa?**

**Respuesta: la capa publicada, una vista de la base sin las bajas, con los catálogos como texto y con las claves de cruce, que leen QGIS y el mapa por igual.**

Resuelve que el usuario de consulta y el mapa no se contradigan. El Plan pide: «La red y el inventario se publican además como capas publicadas, listas para abrir: sin los registros dados de baja, con los catálogos como texto legible y con el código de ruta, el código de tramo y la progresiva, que son las claves para cruzarlas con otros datos. El visualizador rápido muestra esas mismas capas, de modo que el mapa y QGIS muestran lo mismo» (Anexo C). En EJ-N9.5, la capa `capa_tramos` trae 3 tramos y la tabla 4: el que falta es `RN99980010`, que la aplicación dio de baja (parte 4, pasos 4 y 5). **Qué no es:** la tabla con las bajas. La tabla sigue siendo legible para la cuenta de consulta, y el Plan lo quiere así: con ella se ven «los registros dados de baja marcados como tales, con la fecha y el autor de cada escritura» (Anexo C). Las dos se abren; cada una responde otra pregunta.

**¿Cómo se publica la capa para que nunca quede atrasada respecto de la tabla, sin copiar datos?**

**Respuesta: como una vista, una consulta guardada en la base, sin datos propios: cada vez que alguien la abre, muestra el estado de la tabla en ese momento.**

Resuelve que la capa nunca quede atrasada: no hay que copiar nada cuando la aplicación da una baja o el técnico corrige una línea. En EJ-N9.5, la baja que da la aplicación en el paso 2 ya no aparece en la capa del paso 4, sin ningún paso intermedio. **Qué no es:** una tabla que se edita. QGIS la abre como una capa de sólo lectura, y si la cuenta de consulta intenta escribir en ella, la base contesta `55000`: «cannot update view», porque «Views that do not select from a single table or view are not automatically updatable» (parte 4, paso 4). La documentación de PostgreSQL pide, para que una vista se pueda actualizar sola, que tenga «exactly one entry in its `FROM` list» (PostgreSQL 18, *CREATE VIEW*, la versión de la corrida), y `capa_tramos` junta el tramo con su ruta y su zona. Se corrige en la tabla y se publica en la vista.

**¿Qué permite cruzar la capa publicada con otra capa?**

**Respuesta: el código de ruta, el código de tramo y las progresivas, cuando la otra capa los tiene; y la ubicación, cuando no los tiene.**

Las **claves de cruce** son los datos que otra tabla o capa comparte con ésta y que permiten unirlas. Resuelve que el organismo pueda usar la red con sus propios datos, por ejemplo, qué tramos caen en un departamento. Para las capas ajenas, el Plan lo dice: «El cruce es por ubicación, porque esas capas no tienen los códigos de ruta ni de tramo del sistema» (Anexo B). En EJ-N9.5 la capa lleva `RutaCodigo`, `Codigo` y las dos progresivas; el cruce con una capa ajena no se corrió. **Qué no es:** el identificador interno, `Id`. La vista lo trae porque QGIS necesita una columna que distinga cada fila, y en una vista hay que declarársela (`clave="Id"` en `armar-proyecto.py`); fuera de la base no significa nada y no sirve para cruzar.

Términos de apoyo: **vista** (consulta guardada con nombre, sin datos propios), **clave de cruce**, **capa de sólo lectura**.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E1 | Quien consulta, con la cuenta de consulta de la base, abre en QGIS la capa publicada y ve los mismos tramos que el mapa, sin poder cambiarlos | C3: en el compromiso, la consulta es por el panel; la capa publicada entra con los Bloques |
| E2 | No aplica en este ejemplo: el bacheo no tiene geometría en esta base. El Plan publica también el inventario con el mismo patrón | — |
| E3 | Lo que corrige el técnico en la tabla aparece en la capa publicada en la próxima lectura, sin copiar nada | C5: el tramo sin código ni ruta aparece, marcado como incompleto ([T-N9.3.4](#t-n9-3-4)) |
| E4 | La vista se crea con la base, desde cero, con el mismo archivo (`capa-y-reglas.sql`) | — |
| E5, E6 | No aplica: la captura y la revisión son de [U-N9.5](#u-n9-5) | — |
| E7 | «El mapa y QGIS muestran lo mismo» es un criterio que se puede escribir como prueba antes de construir: lo hace la guía 2 ([T-N5.4.2](../02-Pruebas/Pruebas.md#t-n5-4-2)) | — |

#### 4. Ejemplos concretos

**EJ-N9.5 (AC).** Demuestra la capa publicada como vista sin bajas, con catálogos legibles y claves de cruce, frente a la tabla con la baja, con la cuenta de consulta, por SQL y en QGIS; y, en [T-N9.3.4](#t-n9-3-4), la regla de la provincia. Fallas provocadas en esta sección: abrir la tabla en lugar de la capa; deshacer una baja y escribir en la capa con la cuenta de consulta. Precondiciones: las de EJ-N9.4, con su carpeta al lado, porque EJ-N9.5 usa sus archivos por su ruta. Resultado esperado: la capa con 3 tramos y la tabla con 4; `42501` y `55000` para la cuenta de consulta; rc 0 en QGIS; la captura del mapa de la capa; las comprobaciones en verde. Dónde: `Ejemplos/Complementos/Mapas/EJ-N9.5-Capa-Publicada/` del repositorio de guías (`README.md`, `correr.sh`, `db/`, `src/`, `tests/`, `capturas/capa-publicada.png`, `SALIDA.md`), revisión `00047e9`; corrida del 2026-12-09, con las versiones de EJ-N9.4 ([T-N9.3.1](#t-n9-3-1)). Los tramos, las líneas, los autores y el límite de la provincia son ILUSTRATIVOS.

La base es la de EJ-N9.4 más un paso, el 70, que aplica `src/capa-y-reglas.sql` como la dueña de las tablas. Desde la carpeta del ejemplo, con el mismo archivo de claves:

```bash
cd Ejemplos/Complementos/Mapas/EJ-N9.5-Capa-Publicada
CLAVES="$HOME/pruebas-mapas.env" bash correr.sh
```

La corrida capturada fue `bash correr.sh`, sin `CLAVES`. Si se corta, la base se para con `docker stop guias-ej-n9-5-pg`. El archivo de claves va fuera del repositorio por el mismo motivo que en [T-N9.3.1](#t-n9-3-1). `correr.sh` y `paso-qgis.sh`, de los que salen las salidas pegadas en esta sección y en [T-N9.3.4](#t-n9-3-4), van enteros en la parte 7.

**`db/70-capa-y-reglas.sh`**, el paso 70 (entero):

```bash
#!/bin/bash
# 70-capa-y-reglas.sh · lo corre la imagen de PostGIS una sola vez, después de la base de EJ-N9.4 (20 a 60).
# Aplica src/capa-y-reglas.sql como la dueña de las tablas.
psql -v ON_ERROR_STOP=1 --no-psqlrc --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" <<'SQL'
SET ROLE tramos_duenio;
\i /ej95/src/capa-y-reglas.sql
SQL
```

**`src/capa-y-reglas.sql`** es un solo archivo para esta sección y la siguiente. Aquí van su cabecera, la parte 1 (la baja) y la parte 4 (la capa publicada); las partes 2 y 3 (el límite y la regla) van en [T-N9.3.4](#t-n9-3-4). Las cuatro juntas son el archivo entero. Es también el archivo que leen, por su ruta y sin copiarlo, las pruebas de la guía 2 (EJ-N5.13) y la integración ID-3:

```sql
-- capa-y-reglas.sql · EJ-N9.5 · La capa publicada y la regla de la provincia, en la base.
-- Se aplica como la dueña de las tablas (tramos_duenio), sobre el esquema del caso con la geometría y las cuentas de
-- EJ-N9.4 (db/geometria-y-permisos.sql y db/40-cuentas-qgis.sh). Se puede volver a aplicar: no rompe nada si ya está.
-- Lo leen por su ruta, sin copiarlo, las pruebas de la guía 2 (EJ-N5.13) y la integración ID-3.
-- El límite de la provincia y los datos son ILUSTRATIVOS; el sistema de referencia también (EPSG:4326).
\set ON_ERROR_STOP 1

-- 1 · La baja lógica, como la suma la migración Trazabilidad de la guía 1 (EJ-N2.11). Si la base ya la trae, no hace nada.
ALTER TABLE "Tramos" ADD COLUMN IF NOT EXISTS "DadoDeBaja" boolean NOT NULL DEFAULT false;
-- La baja la da la aplicación (U-N2.5); QGIS no da de baja ni borra.
GRANT UPDATE ("DadoDeBaja") ON "Tramos" TO tramos_aplicacion;

-- … partes 2 y 3: el límite de la provincia y la regla (T-N9.3.4) …

-- 4 · La capa publicada: lo que abre quien sólo consulta y lo que muestra el mapa. Sin bajas, con los catálogos
-- legibles (ruta, zona, superficie) y las claves de cruce (código de ruta, código de tramo, progresivas).
-- El tramo sin ruta o sin código sale marcado como incompleto. El largo del dibujo, en metros (geography).
CREATE OR REPLACE VIEW capa_tramos AS
SELECT t."Id",
       t."Codigo",
       t."RutaCodigo",
       r."Nombre"                                                   AS "Ruta",
       z."Nombre"                                                   AS "Zona",
       t."ProgresivaOrigenKm",
       t."ProgresivaDestinoKm",
       CASE t."Superficie" WHEN 1 THEN 'pavimentada' WHEN 2 THEN 'no pavimentada' END AS "Superficie",
       (t."Codigo" IS NULL OR t."RutaCodigo" IS NULL)               AS "Incompleto",
       round(ST_Length(t."Geometria"::geography)::numeric, 1)       AS "LargoDelDibujoM",
       t."Geometria"
FROM "Tramos" t
LEFT JOIN "Rutas" r ON r."Codigo" = t."RutaCodigo"
LEFT JOIN "Zonas" z ON z."Id" = r."ZonaId"
WHERE NOT t."DadoDeBaja";
GRANT SELECT ON capa_tramos TO tramos_consulta, tramos_qgis, tramos_aplicacion;
```

`LEFT JOIN` trae el tramo aunque no tenga ruta, y entonces la ruta y la zona salen vacías: así el tramo incompleto aparece en la capa. `ST_Length(…::geography)` mide el largo del dibujo en metros ([T-N9.2.3](#t-n9-2-3)). La superficie pasa del número del catálogo a su nombre.

**Los datos, cada uno con la cuenta de su vía** (`SALIDA.md`, paso 2). `correr.sh` hace por SQL lo que haría QGIS, para que la capa tenga una baja y un tramo incompleto:

```text
### 2 · los datos, cada uno con la cuenta de su vía (lo que haría QGIS, por SQL)
--- tramos_tecnico: UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.4 -34.6, -58.35 -34.62)', 4326) WHERE "Codigo" = 'RN99990020'
SQLSTATE: 00000
--- tramos_tecnico: UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.32 -34.635, -58.3 -34.65)', 4326) WHERE "Codigo" = 'RN99990030'
SQLSTATE: 00000
--- tramos_app: INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo", "AutorDelAlta", "AutorDeLaModificacion") VALUES ('3f1c2a10-0000-4000-8000-000000000040', 'RN99980010', 1, 0, 8, 'RN9998', 'ana.carga', 'ana.carga')
SQLSTATE: 00000
--- tramos_tecnico: UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.45 -34.5, -58.42 -34.55)', 4326) WHERE "Codigo" = 'RN99980010'
SQLSTATE: 00000
--- tramos_app: UPDATE "Tramos" SET "DadoDeBaja" = true, "AutorDeLaModificacion" = 'beto.carga' WHERE "Codigo" = 'RN99980010'
SQLSTATE: 00000
--- tramos_tecnico: INSERT INTO "Tramos" ("Id", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "Geometria") VALUES ('3f1c2a10-0000-4000-8000-000000000050', 2, 20, 23, ST_GeomFromText('LINESTRING(-58.3 -34.65, -58.27 -34.67)', 4326))
SQLSTATE: 00000
```

**`tests/capa-frente-a-tabla.sql`**, lo que lee la cuenta de consulta (entero):

```sql
-- EJ-N9.5 · Lo que ve la cuenta de consulta: la capa publicada y, como falla provocada, la tabla con las bajas.
\pset null '(sin dato)'
\echo '== la capa publicada (capa_tramos): lo que muestra el mapa'
SELECT "Codigo", "RutaCodigo", "Ruta", "Zona", "ProgresivaOrigenKm" AS km_origen, "ProgresivaDestinoKm" AS km_destino,
       "Superficie", "Incompleto", "LargoDelDibujoM" AS largo_dibujo_m
FROM capa_tramos ORDER BY "Codigo" NULLS LAST;
\echo '== falla provocada: la tabla "Tramos", que trae también las bajas'
SELECT "Codigo", "DadoDeBaja", "AutorDeLaModificacion" AS modificado_por FROM "Tramos" ORDER BY "Codigo" NULLS LAST;
\echo '== cuántos hay en cada una'
SELECT (SELECT count(*) FROM capa_tramos) AS en_la_capa, (SELECT count(*) FROM "Tramos") AS en_la_tabla,
       (SELECT count(*) FROM "Tramos" WHERE "DadoDeBaja") AS bajas;
```

Su salida, más los dos intentos de escritura de la cuenta de consulta (`SALIDA.md`, paso 4):

```text
### 4 · la cuenta de consulta: la capa publicada y la tabla
Null display is "(sin dato)".
== la capa publicada (capa_tramos): lo que muestra el mapa
   Codigo   | RutaCodigo |      Ruta       |    Zona    | km_origen | km_destino |   Superficie   | Incompleto | largo_dibujo_m 
------------+------------+-----------------+------------+-----------+------------+----------------+------------+----------------
 RN99990020 | RN9999     | Ruta de ejemplo | Zona Norte |     0.000 |     12.500 | pavimentada    | f          |         5094.5
 RN99990030 | RN9999     | Ruta de ejemplo | Zona Norte |    12.500 |     20.000 | no pavimentada | f          |         5691.2
 (sin dato) | (sin dato) | (sin dato)      | (sin dato) |    20.000 |     23.000 | no pavimentada | t          |         3533.4
(3 rows)

== falla provocada: la tabla "Tramos", que trae también las bajas
   Codigo   | DadoDeBaja | modificado_por 
------------+------------+----------------
 RN99980010 | t          | beto.carga
 RN99990020 | f          | tramos_tecnico
 RN99990030 | f          | tramos_tecnico
 (sin dato) | f          | tramos_tecnico
(4 rows)

== cuántos hay en cada una
 en_la_capa | en_la_tabla | bajas 
------------+-------------+-------
          3 |           4 |     1
(1 row)

--- tramos_consulta: UPDATE "Tramos" SET "DadoDeBaja" = false WHERE "Codigo" = 'RN99980010'
ERROR:  permission denied for table Tramos
SQLSTATE: 42501
--- tramos_consulta: UPDATE capa_tramos SET "Codigo" = 'RN99990099' WHERE "Codigo" = 'RN99990030'
ERROR:  cannot update view "capa_tramos"
DETAIL:  Views that do not select from a single table or view are not automatically updatable.
HINT:  To enable updating the view, provide an INSTEAD OF UPDATE trigger or an unconditional ON UPDATE DO INSTEAD rule.
SQLSTATE: 55000
```

Se lee así: en la capa, `RN99980010` no está; en la tabla, está con `DadoDeBaja = t`. El tramo sin código ni ruta está en las dos, y la capa lo marca incompleto. La cuenta de consulta no puede deshacer la baja (`42501`) ni escribir en la vista (`55000`).

**`src/armar-proyecto.py`** de EJ-N9.5, el proyecto con la capa publicada y la tabla (entero). Importa `comun.py` de EJ-N9.4, que `paso-qgis.sh` pone en el camino de Python (`PYTHONPATH`):

```python
"""EJ-N9.5 · Arma capa-publicada.qgs: la capa publicada (la vista capa_tramos) y la tabla "Tramos", sin credenciales.
Usa comun.py de EJ-N9.4 por su ruta (PYTHONPATH)."""
import sys

from qgis.core import QgsCoordinateReferenceSystem, QgsProject
from qgis.PyQt.QtGui import QColor

import comun

PROYECTO = "/ej/src/capa-publicada.qgs"
app = comun.iniciar()
proyecto = QgsProject.instance()
proyecto.setCrs(QgsCoordinateReferenceSystem("EPSG:4326"))
publicada = comun.capa_postgis("capa_tramos", "Capa publicada", clave="Id")   # una vista: la clave se declara
tabla = comun.capa_postgis("Tramos", "Tramos (tabla, con bajas)")
publicada.renderer().symbol().setColor(QColor("#1f78b4"))
publicada.renderer().symbol().setWidth(1.6)
tabla.renderer().symbol().setColor(QColor("#e31a1c"))
tabla.renderer().symbol().setWidth(0.6)
ok = True
for capa in (tabla, publicada):
    print(comun.describir(capa))
    ok = ok and capa.isValid()
    proyecto.addMapLayer(capa)
guardado = proyecto.write(PROYECTO)
print("proyecto guardado:", guardado, PROYECTO)
proyecto.clear()
app.exitQgis()
sys.exit(0 if ok and guardado else 1)
```

**`src/ver-como-consulta.py`**, la capa frente a la tabla con la cuenta de consulta, y la captura (sin el código de la captura, que es el de [T-N9.2.4](#t-n9-2-4)):

```python
"""EJ-N9.5 · Con la cuenta de consulta: la capa publicada frente a la tabla, y el mapa de la capa publicada en PNG.
Uso: python3 ver-como-consulta.py <captura.png>"""
import os
import sys

from qgis.core import (QgsCoordinateReferenceSystem, QgsMapRendererSequentialJob, QgsMapSettings, QgsProject)
from qgis.PyQt.QtCore import QSize
from qgis.PyQt.QtGui import QColor

import comun

CAPTURA = sys.argv[1]
app = comun.iniciar()
proyecto = QgsProject.instance()
print("cuenta de la conexión (PGUSER):", os.environ["PGUSER"])
print("proyecto abierto:", proyecto.read("/ej/src/capa-publicada.qgs"))
publicada = proyecto.mapLayersByName("Capa publicada")[0]
tabla = proyecto.mapLayersByName("Tramos (tabla, con bajas)")[0]
for capa in (publicada, tabla):
    print(comun.describir(capa))
    print("  lo que QGIS ofrece con esta cuenta:", comun.que_ofrece(capa))
print("capa publicada:")
for f in sorted(publicada.getFeatures(), key=lambda f: str(f["Codigo"])):
    print(f"  {f['Codigo']} · ruta {f['RutaCodigo']} ({f['Ruta']}, {f['Zona']}) · km {f['ProgresivaOrigenKm']} a "
          f"{f['ProgresivaDestinoKm']} · {f['Superficie']} · incompleto {f['Incompleto']} · "
          f"{f['LargoDelDibujoM']} m de dibujo")
print("tabla (falla provocada: abrir la tabla en lugar de la capa):")
for f in sorted(tabla.getFeatures(), key=lambda f: str(f["Codigo"])):
    print(f"  {f['Codigo']} · dado de baja {f['DadoDeBaja']}")

# La captura del mapa a PNG: la misma de pegar-linea.py (T-N9.2.4, parte 4).
# Entera, en el archivo de la carpeta del ejemplo.
esperado = publicada.featureCount() == tabla.featureCount() - 1 and guardada and len(colores) > 1
print("resultado de consulta:", "como se esperaba" if esperado else "DISTINTO de lo esperado")
proyecto.clear()
app.exitQgis()
sys.exit(0 if esperado else 1)
```

Su salida (`SALIDA.md`, paso 5):

```text
### 5 · QGIS con la cuenta de consulta: arma el proyecto, compara la capa con la tabla y exporta el mapa

######## python3 armar-proyecto.py
QStandardPaths: XDG_RUNTIME_DIR not set, defaulting to '/tmp/runtime-ubuntu'
Tramos (tabla, con bajas) · proveedor postgres · válida True · SRC EPSG:4326 · tipo LineString · 4 elementos
Capa publicada · proveedor postgres · válida True · SRC EPSG:4326 · tipo LineString · 3 elementos
proyecto guardado: True /ej/src/capa-publicada.qgs
rc: 0

######## python3 ver-como-consulta.py /ej/capturas/capa-publicada.png
QStandardPaths: XDG_RUNTIME_DIR not set, defaulting to '/tmp/runtime-ubuntu'
cuenta de la conexión (PGUSER): tramos_consulta
proyecto abierto: True
Capa publicada · proveedor postgres · válida True · SRC EPSG:4326 · tipo LineString · 3 elementos
  lo que QGIS ofrece con esta cuenta: Fast Access to Features at ID, Presimplify Geometries, Presimplify Geometries with Validity Check, Transactions, Curved Geometries
Tramos (tabla, con bajas) · proveedor postgres · válida True · SRC EPSG:4326 · tipo LineString · 4 elementos
  lo que QGIS ofrece con esta cuenta: Fast Access to Features at ID, Presimplify Geometries, Presimplify Geometries with Validity Check, Transactions, Curved Geometries
capa publicada:
  NULL · ruta NULL (NULL, NULL) · km 20.0 a 23.0 · no pavimentada · incompleto True · 3533.4 m de dibujo
  RN99990020 · ruta RN9999 (Ruta de ejemplo, Zona Norte) · km 0.0 a 12.5 · pavimentada · incompleto False · 5094.5 m de dibujo
  RN99990030 · ruta RN9999 (Ruta de ejemplo, Zona Norte) · km 12.5 a 20.0 · no pavimentada · incompleto False · 5691.2 m de dibujo
tabla (falla provocada: abrir la tabla en lugar de la capa):
  NULL · dado de baja False
  RN99980010 · dado de baja True
  RN99990020 · dado de baja False
  RN99990030 · dado de baja False
captura: /ej/capturas/capa-publicada.png · guardada True · 900×600 · colores distintos (un píxel de cada 2×2): 43
resultado de consulta: como se esperaba
rc: 0
rc del contenedor de QGIS: 0
```

QGIS ve 3 elementos en la capa publicada y 4 en la tabla, y no ofrece editar ninguna de las dos con esta cuenta. La captura, `capturas/capa-publicada.png`, dibuja sólo la capa publicada con la extensión de la tabla: los tres tramos vigentes, en azul, uno a continuación del otro, y arriba a la izquierda el lugar vacío donde estaría `RN99980010`. No hay fondo de calles: la corrida no pidió ninguna tesela.

En QGIS de escritorio, la misma comparación es agregar la vista `capa_tramos` y la tabla `Tramos` desde la conexión con la cuenta de consulta y contar sus elementos; los nombres de los menús no se capturaron (SIN VERIFICAR).

**Lo que no hace EJ-N9.5.** La **prueba automatizada de acceso de consulta**, que el Plan pide sobre toda la base, es de la guía 2: EJ-N5.13 (AC, guía 2), en [T-N5.4.2](../02-Pruebas/Pruebas.md#t-n5-4-2), que lee este `capa-y-reglas.sql` por su ruta. Tampoco pone las descripciones del diccionario en las tablas y los campos, ni corre el cruce con una capa ajena, ni comprueba que la cuenta de consulta no pueda leer las cuentas de la aplicación.

#### 5. Preguntas guía

- ¿Qué claves permiten cruzar la capa publicada con otra capa, y cuál de ellas no sirve para cruzar?
  *Pista:* parte 2, tercera pregunta, y la lista de columnas de la vista en la parte 4.
- ¿Cuándo hay que leer la tabla, con las bajas marcadas, y no la capa publicada?
  *Pista:* parte 2, el «qué no es» de la primera pregunta: lo que el Plan quiere ver en las tablas.
- La aplicación da de baja un tramo y en QGIS sigue apareciendo. ¿Qué capa abrió quien consulta, y cómo lo comprobás?
  *Pista:* parte 4, paso 4: la capa frente a la tabla.
- Un compañero propone copiar los tramos vigentes a una tabla `capa_tramos` cada noche. ¿Qué se pierde?
  *Pista:* parte 2, segunda pregunta.
- ¿Por qué la cuenta de consulta no puede escribir en la capa, aunque tuviera permisos?
  *Pista:* parte 2, el «qué no es» de la segunda pregunta, y el `55000` del paso 4.
- ¿Cuándo no aplica? Cuando no hay bajas ni catálogos que traducir y nadie consulta desde QGIS: entonces la tabla alcanza. En el caso no pasa: el Plan pide bajas lógicas y consulta desde QGIS.
  *Pista:* la cita del Plan en la primera pregunta de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La capa del mapa es la tabla `Tramos` | La capa del mapa es `capa_tramos`, sin bajas |
| `Superficie = 1` | `Superficie = pavimentada` |
| Una tabla `capa_tramos` que se llena con un proceso nocturno | Una vista que lee la tabla en cada consulta |
| `JOIN` con la ruta, que deja afuera el tramo sin ruta | `LEFT JOIN`, que lo trae y lo marca incompleto |
| La capa sin código de ruta ni progresivas | La capa con las claves de cruce del Plan |

**Antipatrones.** Esconder las bajas también en la tabla, para que «no confundan». Editar sobre la capa publicada. Publicar una copia. Usar el `Id` como clave de cruce.

**Puntos clave.**
- Quien consulta abre la capa publicada; quien audita, la tabla.
- La capa publicada es una vista: siempre al día, y no editable tal como está.
- Sin bajas, con nombres legibles, con código de ruta, código de tramo y progresivas.
- El mapa y QGIS leen la misma vista.

#### 7. Anexo

**Los campos de publicación de la ficha de capa** (la ficha entera, en [T-N9.2.1](#t-n9-2-1), parte 7). Desde aquí la capa es la del caso, `"Tramos"`:

| Campo | Pregunta que lo completa | Capa del tramo (EJ-N9.4 y EJ-N9.5) |
| --- | --- | --- |
| Claves de cruce | ¿Con qué datos se une esta capa a otra, y cuáles comparten las capas ajenas? | Código de ruta, código de tramo, progresivas de origen y de destino; con capas ajenas, la ubicación |
| Cuentas que escriben | ¿Qué cuenta escribe qué columnas? | Aplicación: alta y todo menos la línea; técnico (`tramos_qgis`): alta, línea, código y ruta ([T-N9.3.2](#t-n9-3-2)) |
| Cuentas que leen | ¿Quién lee la tabla y quién la capa? | Consulta: la tabla y la capa; técnico y aplicación, también |
| ¿Publicada? | ¿Qué vista la publica, y qué filas y columnas deja afuera? | Sí: `capa_tramos`, sin bajas, con ruta, zona y superficie como texto, la marca de incompleto y el largo del dibujo en metros |
| Reglas que la base frena | Lo completa [T-N9.3.4](#t-n9-3-4) | — |

**Lista de verificación.**
- [ ] La capa publicada es una vista, y no tiene ninguna fila dada de baja.
- [ ] Tiene todos los vigentes, también los incompletos.
- [ ] Trae los catálogos como texto y las claves de cruce del Plan.
- [ ] La cuenta de consulta la lee y no puede escribirla.
- [ ] QGIS la abre con su clave declarada, y el mapa del panel lee la misma vista ([U-N9.4](#u-n9-4)).
- [ ] La prueba automatizada de acceso de consulta la cubre ([T-N5.4.2](../02-Pruebas/Pruebas.md#t-n5-4-2)).

**El lanzador de EJ-N9.5.** `correr.sh`, en la carpeta del ejemplo y casi igual al de EJ-N9.4 (no se copia aquí), arma la base de EJ-N9.4 por su ruta, más el paso 70; prepara los datos con la cuenta de cada vía (paso 2), prueba la regla (paso 3, en [T-N9.3.4](#t-n9-3-4)) y la capa (paso 4), y corre QGIS con las dos cuentas. Aquí `como` elige la clave según la cuenta, y `admin` corre una orden con la cuenta de administración:

```bash
como() {  # $1 = cuenta, $2 = orden SQL
  local clave; case "$1" in tramos_app) clave=$TRAMOS_APP_CLAVE;; tramos_tecnico) clave=$TRAMOS_TECNICO_CLAVE;;
    tramos_consulta) clave=$TRAMOS_CONSULTA_CLAVE;; esac
  echo "--- $1: $2"
  printf '%s\n' "$2;" '\echo SQLSTATE: :SQLSTATE' |
    docker exec -i -e PGPASSWORD="$clave" "$BASE" sh -c "psql -h 127.0.0.1 -U $1 -d tramos -q 2>&1"
}
admin() { docker exec "$BASE" psql -U postgres -d tramos "$@"; }

qgis() {  # $1 = cuenta, $2 = clave, $3 = paso
  PGPASSWORD=$2 lanzar --name "guias-ej-n9-5-qgis-$3" --network container:"$BASE" -v "$DIR":/ej -v "$N94":/ej94:ro \
    --ulimit core=0 --user "$(id -u):$(id -g)" -e HOME=/tmp -e QT_QPA_PLATFORM=offscreen -e PYTHONDONTWRITEBYTECODE=1 \
    -e PGHOST=127.0.0.1 -e PGPORT=5432 -e PGDATABASE=tramos -e PGUSER="$1" -e PGPASSWORD \
    "$QGIS_IMG" bash /ej/paso-qgis.sh "$3"
}
```

**`paso-qgis.sh`**, en la misma carpeta, corre dentro de cada contenedor de QGIS, como el de EJ-N9.4; sus guiones importan `comun.py` de EJ-N9.4, montado en `/ej94`.

**Fuentes.** PostgreSQL 18, *CREATE VIEW*, sección *Updatable Views*, [postgresql.org/docs/18/sql-createview.html](https://www.postgresql.org/docs/18/sql-createview.html), consultada el 2026-12-09. Repositorio de guías: `Ejemplos/Complementos/Mapas/EJ-N9.5-Capa-Publicada/` (`correr.sh`, `paso-qgis.sh`, `src/capa-y-reglas.sql`, `src/armar-proyecto.py`, `src/ver-como-consulta.py`, `tests/capa-frente-a-tabla.sql`, `SALIDA.md`), corrida del 2026-12-09. Plan de Trabajo de la PPS, Anexo B y Anexo C («Acceso desde QGIS a toda la información»).

<a id="t-n9-3-4"></a>
### T-N9.3.4 Reglas espaciales en la base

Marca PPS: complementario · Escenarios: E3 · Ejemplos: EJ-N9.5 (ver [T-N9.3.3](#t-n9-3-3)); EJ-N5.13 (AC, guía 2: ver [T-N5.4.2](../02-Pruebas/Pruebas.md#t-n5-4-2))

#### 1. Resumen ejecutivo

**Qué se aprende.** A poner en la base las reglas del dato que QGIS no valida: que una línea no salga de la provincia, venga de la cuenta que venga, y que un tramo sin código o sin ruta quede marcado como incompleto sin que nadie lo marque a mano. Y a saber qué no frena la base: dos técnicos que guardan el mismo tramo.

**Qué se necesita.** EJ-N9.5 ([T-N9.3.3](#t-n9-3-3)); qué regla vive en la base, de la guía 1 ([T-N1.4.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-4-3)); el disparador de [T-N9.3.2](#t-n9-3-2).

La guía 1 dejó dicho que una regla del dominio no protege lo que entra por otra puerta, y que llevar las reglas a la base lo decide el capítulo que integra QGIS ([T-N1.4.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-4-3)). Éste es ese capítulo. El Plan de Trabajo de la PPS pide una regla espacial concreta: «La base rechaza una geometría fuera de la provincia» (Anexo C). Esta sección la escribe como un disparador con una función de PostGIS, la prueba con las tres cuentas y con la de administración, la apaga a propósito para ver qué pasa sin ella, y mira en QGIS qué ve el técnico cuando la base le rechaza un guardado. Cierra con lo que no es una regla: la edición simultánea.

#### 2. Definición

**¿Quién frena una geometría dibujada fuera de la provincia si QGIS escribe directo?**

**Respuesta: la base, con un disparador que revisa la línea antes de guardarla y la rechaza si sale del límite, venga de QGIS, de la aplicación o de la cuenta de administración.**

Resuelve que la regla valga para todas las vías, porque la base es «el único punto que comparten las dos vías» (Anexo C). En EJ-N9.5, una línea fuera del límite se rechaza con `23514` y el mismo mensaje para el técnico (al modificar y al dar de alta), para la aplicación y para la cuenta de administración; y en QGIS, el técnico ve al guardar el mensaje de la base (parte 4, pasos 3 y 6). `23514` es el SQLSTATE de una violación de restricción (`check_violation`), el que la función pide al rechazar. **Qué no es:** la validación del panel. El panel puede avisar antes, pero QGIS no pasa por él, así que una regla que vive sólo en el panel no frena al técnico ([T-N1.4.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-4-3)). Tampoco es una restricción `CHECK` de la columna: la regla consulta otra tabla, la del límite, y por eso va en una función que corre el disparador.

**¿Cómo sabe la base si una línea queda entera dentro de un polígono?**

**Respuesta: con una función espacial de PostGIS, `ST_CoveredBy(A, B)`, que es verdadera si ningún punto de A queda afuera de B.**

Resuelve la pregunta geométrica sin escribirla a mano. La referencia oficial de PostGIS la define así: «Tests if every point of A lies in B»; «Equivalently, tests that no point of A lies outside (in the exterior of) B» (manual de PostGIS 3.7, *ST_CoveredBy*; «Availability: 1.2.2»). Es el manual de la rama 3.7, la de la corrida (PostGIS 3.7.0); su índice se titula «PostGIS 3.7.1dev Manual». **Qué no es:** `ST_Within`. La misma página recomienda `ST_CoveredBy` en su lugar, por tener una definición más simple, sin la particularidad de que «boundaries are not within their geometry». De la definición se sigue que una línea que termina justo sobre el límite queda adentro, porque el borde no es el exterior; ese caso no se corrió. Tampoco alcanza con que la línea toque el polígono: la línea de EJ-N9.5 que sale de la provincia empieza adentro y termina afuera, y se rechaza.

**¿Qué otras reglas del tramo tienen que vivir en la base, si QGIS escribe directo?**

**Respuesta: las que el Plan pide para los Bloques, empezando por la del tramo incompleto, que la base calcula sin que nadie la marque, y las del código y su ruta, que este complemento decide llevar a la base; las demás quedan escritas y sin construir.**

Resuelve qué se lleva a la base y qué no. Para el tramo incompleto, el Plan dice: «Si la ruta o el código quedan vacíos, el tramo queda incompleto de forma automática —y ninguna cuenta cambia ese estado a mano—» (Anexo C). En EJ-N9.5 la marca es una columna calculada de la vista, `"Incompleto"`, y no un dato guardado: ninguna cuenta la puede escribir, porque no existe en la tabla (parte 4, [T-N9.3.3](#t-n9-3-3)). El código repetido ya lo rechaza la base del caso, que lo declara único (caso de estudio, [§8](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-abierto)). El caso dejó afuera de la base, en su versión 1, el formato del código y que la ruta sean los 6 primeros caracteres del código, y le pasó la decisión al capítulo que integra QGIS: sin esas reglas, una fila cargada desde QGIS con el código `RN99990050` y la ruta `RH0001` entra (caso de estudio, [§8](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-abierto)). **Criterio de este complemento:** las dos van a la base, porque el código y la ruta son justo los datos que el técnico escribe desde QGIS, y en la base valen para las dos vías. El tramo incompleto no tiene código o no tiene ruta, así que la regla tiene que aceptar el vacío, y una restricción `CHECK` lo hace sola: la documentación de PostgreSQL dice que «a check constraint is satisfied if the check expression evaluates to true or the null value» (PostgreSQL 18, *Constraints*). La forma que propone este complemento, con el formato del diccionario (prefijo `RN`, `RH` o `RI`, y ocho dígitos):

```sql
-- Criterio de esta guía: el formato del código y la ruta igual a su prefijo (Caso-De-Estudio.md §4.2, §4.3 y §8).
-- Un código o una ruta vacíos dan NULL, y el CHECK lo acepta: el tramo incompleto sigue entrando.
ALTER TABLE "Tramos" ADD CONSTRAINT "CK_Tramos_CodigoFormato"
    CHECK ("Codigo" ~ '^R[NHI][0-9]{8}$');
ALTER TABLE "Tramos" ADD CONSTRAINT "CK_Tramos_RutaDelCodigo"
    CHECK (left("Codigo", 6) = "RutaCodigo");
```

No está en `capa-y-reglas.sql`: se probó aparte, con `tests/reglas-del-codigo.sql` de EJ-N9.5, después de los pasos 1 y 2 de `correr.sh` y dentro de una transacción que se deshace (`SALIDA.md`, paso 3b). Los dos `CHECK` entran sobre los datos de ejemplo; el ejemplo del caso, `RN99990050` con la ruta `RH0001`, se rechaza con `23514`, y un código de siete dígitos, también; el tramo sin código ni ruta entra, y el alta de la aplicación con código y ruta que cumplen, también:

```text
--- tramos_tecnico: el ejemplo del caso, código RN99990050 con la ruta RH0001
psql:/ej95/tests/reglas-del-codigo.sql:19: ERROR:  new row for relation "Tramos" violates check constraint "CK_Tramos_RutaDelCodigo"
SQLSTATE: 23514
--- tramos_tecnico: un código con otro formato (RN9999005, siete dígitos)
psql:/ej95/tests/reglas-del-codigo.sql:22: ERROR:  new row for relation "Tramos" violates check constraint "CK_Tramos_CodigoFormato"
SQLSTATE: 23514
--- tramos_tecnico: un tramo sin código ni ruta (queda incompleto)
INSERT 0 1
SQLSTATE: 00000
--- tramos_app: el alta de la aplicación, con código y ruta que cumplen
INSERT 0 1
SQLSTATE: 00000
```

Las progresivas y la regla de que un tramo no se cruce a sí mismo, que el Plan pide «si el organismo confirma» (Anexo C), quedan sin construir: van a la ficha de capa como reglas pendientes (parte 7). **Qué no es:** pasar todas las reglas del diccionario a la base sin mirar quién escribe. Una regla que sólo vale para la aplicación puede quedarse en la aplicación mientras ninguna otra vía escriba ese dato; el formato del código ya no es de ésas, porque con QGIS el código y la ruta tienen dos vías.

**¿Qué pasa si dos técnicos guardan el mismo tramo?**

**Respuesta: se guardan los dos, sin aviso, y queda el último; la base no lo frena, porque no es una regla del dato.**

Resuelve qué riesgo aceptó el organismo. El Plan lo dice: «QGIS, en cambio, no controla la edición simultánea: si dos técnicos, o un técnico y un usuario del panel, cambian el mismo dato, prevalece el último que guarda desde QGIS» (Anexo C); el organismo «aceptó ese riesgo para la ruta y el código», y «La fecha y el autor de la última modificación, visibles en QGIS y en el panel, permiten advertir un cambio pisado», con zonas o rutas asignadas por técnico (Anexo C). En EJ-N9.5, dos técnicos, el técnico A y el técnico B (así los nombra la corrida), cambian la línea de `RN99990020`, guardan primero A y después B, los dos sin error, y queda la de B (parte 4, paso 6). **Qué no es:** una falla de la regla de la provincia. Las dos líneas estaban adentro y las dos eran válidas: no hay regla que elegir entre ellas.

Términos de apoyo: **función espacial**, **`ST_CoveredBy`**, **`SECURITY DEFINER`** (una función que corre con los permisos de su dueña y no con los de quien la llama), **edición simultánea**.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E1 | El alta de la aplicación con una línea fuera de la provincia también se rechaza | C3: la regla entra con el Bloque 1; en el compromiso no hay geometría |
| E2 | No aplica en este ejemplo: el bacheo no tiene geometría en esta base | — |
| E3 | Es el escenario del tema: el técnico dibuja, la base frena lo que sale del límite y el técnico ve el mensaje en QGIS | C5: el tramo dado de alta sin código ni ruta queda incompleto, calculado |
| E4 | La regla y el límite se crean con la base, desde cero, con `capa-y-reglas.sql`; restaurar un respaldo los tiene que traer | — |
| E5, E6 | No aplica: [U-N9.5](#u-n9-5) | — |
| E7 | Cada regla de la base es un criterio que la guía 2 escribe como prueba antes de construir ([T-N5.4.2](../02-Pruebas/Pruebas.md#t-n5-4-2)) | C1: con SDD, las reglas van a la especificación como restricciones verificables |

#### 4. Ejemplos concretos

**EJ-N9.5** (ver [T-N9.3.3](#t-n9-3-3): qué demuestra, la orden y las versiones). Esta sección usa los pasos 3, 6 y 7 de su `SALIDA.md`.

**`src/capa-y-reglas.sql`, partes 2 y 3**: el límite de la provincia y la regla. Con la cabecera y las partes 1 y 4 de [T-N9.3.3](#t-n9-3-3) son el archivo entero:

```sql
-- 2 · El límite de la provincia: una capa de un solo polígono. ILUSTRATIVO: un rectángulo, no el límite real.
CREATE TABLE IF NOT EXISTS limite_provincia (
    id      integer PRIMARY KEY,
    nombre  text NOT NULL,
    limite  geometry(Polygon, 4326) NOT NULL
);
INSERT INTO limite_provincia (id, nombre, limite)
VALUES (1, 'Provincia de ejemplo', ST_MakeEnvelope(-58.6, -34.8, -58.2, -34.4, 4326))
ON CONFLICT (id) DO NOTHING;
GRANT SELECT ON limite_provincia TO tramos_consulta, tramos_qgis, tramos_aplicacion;

-- 3 · La regla: una línea que no queda entera dentro de la provincia no se guarda, venga de QGIS, de la aplicación o
-- de quien sea. ST_CoveredBy(A, B) es verdadero si ningún punto de A queda afuera de B (referencia de PostGIS).
-- SECURITY DEFINER: la función corre con los permisos de la dueña, así que quien edita no necesita leer el límite.
CREATE OR REPLACE FUNCTION tramos_dentro_de_la_provincia() RETURNS trigger
LANGUAGE plpgsql SECURITY DEFINER SET search_path = public, pg_temp AS $$
BEGIN
    IF NEW."Geometria" IS NOT NULL
       AND NOT EXISTS (SELECT 1 FROM limite_provincia p WHERE ST_CoveredBy(NEW."Geometria", p.limite)) THEN
        RAISE EXCEPTION 'el tramo % queda fuera de la provincia', coalesce(NEW."Codigo", '(sin código)')
            USING ERRCODE = 'check_violation',
                  HINT = 'La línea tiene que quedar entera dentro del límite de la provincia.';
    END IF;
    RETURN NEW;
END $$;
DROP TRIGGER IF EXISTS "TR_Tramos_Provincia" ON "Tramos";
CREATE TRIGGER "TR_Tramos_Provincia" BEFORE INSERT OR UPDATE OF "Geometria" ON "Tramos"
    FOR EACH ROW EXECUTE FUNCTION tramos_dentro_de_la_provincia();
```

El límite es una tabla con un solo polígono, un rectángulo que arma `ST_MakeEnvelope` con el oeste, el sur, el este, el norte y el SRC: de -58,6 a -58,2 de longitud y de -34,8 a -34,4 de latitud. Es ILUSTRATIVO: no es el límite real de ninguna provincia. El disparador corre `BEFORE INSERT OR UPDATE OF "Geometria"`: en cada alta y en cada cambio de la línea, no cuando cambia otra columna. La función es `SECURITY DEFINER`, así que lee el límite con los permisos de la dueña; el autor no se ve afectado, porque el disparador de [T-N9.3.2](#t-n9-3-2) usa `session_user`, que esa marca no cambia.

**La regla con cada cuenta** (`SALIDA.md`, paso 3). Cada orden va con la cuenta de la línea `---`; la cuenta de administración apaga la regla dentro de una transacción que se deshace:

```text
### 3 · la regla de la provincia: una línea que sale del límite no entra, venga de donde venga
--- tramos_tecnico: UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326) WHERE "Codigo" = 'RN99990030'
ERROR:  el tramo RN99990030 queda fuera de la provincia
HINT:  La línea tiene que quedar entera dentro del límite de la provincia.
CONTEXT:  PL/pgSQL function tramos_dentro_de_la_provincia() line 5 at RAISE
SQLSTATE: 23514
--- tramos_tecnico: INSERT INTO "Tramos" ("Id", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "Geometria") VALUES ('3f1c2a10-0000-4000-8000-000000000060', 2, 0, 3, ST_GeomFromText('LINESTRING(-59.0 -34.6, -58.9 -34.6)', 4326))
ERROR:  el tramo (sin código) queda fuera de la provincia
HINT:  La línea tiene que quedar entera dentro del límite de la provincia.
CONTEXT:  PL/pgSQL function tramos_dentro_de_la_provincia() line 5 at RAISE
SQLSTATE: 23514
--- tramos_app: INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo", "AutorDelAlta", "AutorDeLaModificacion", "Geometria") VALUES ('3f1c2a10-0000-4000-8000-000000000070', 'RH00010010', 1, 0, 5, 'RH0001', 'ana.carga', 'ana.carga', ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326))
ERROR:  el tramo RH00010010 queda fuera de la provincia
HINT:  La línea tiene que quedar entera dentro del límite de la provincia.
CONTEXT:  PL/pgSQL function tramos_dentro_de_la_provincia() line 5 at RAISE
SQLSTATE: 23514
--- la cuenta de administración tampoco la saltea, salvo que apague la regla (falla provocada, con ROLLBACK):
ERROR:  el tramo RN99990030 queda fuera de la provincia
HINT:  La línea tiene que quedar entera dentro del límite de la provincia.
CONTEXT:  PL/pgSQL function tramos_dentro_de_la_provincia() line 5 at RAISE
Null display is "(sin dato)".
BEGIN
ALTER TABLE
UPDATE 1
   Codigo   |                      geometria                       | dentro_de_la_provincia 
------------+------------------------------------------------------+------------------------
 RN99990030 | LINESTRING(-58.35 -34.62,-58.5 -34.64,-58.65 -34.66) | f
(1 row)

ROLLBACK
   Codigo   |            geometria_despues_del_rollback             
------------+-------------------------------------------------------
 RN99990030 | LINESTRING(-58.35 -34.62,-58.32 -34.635,-58.3 -34.65)
(1 row)
```

La regla no mira quién escribe: rechaza al técnico al modificar y al dar de alta, a la aplicación y a la cuenta de administración, con el mismo código. El tramo sin código sale en el mensaje como «(sin código)». Con la regla apagada, la línea entra, y la consulta dice `dentro_de_la_provincia = f`; el `ROLLBACK` deja la línea como estaba. Apagar un disparador es una orden de estructura (`ALTER TABLE`), y en la corrida la dio la cuenta de administración. Las cuentas de las vías no pueden darla: con `tramos_app`, `tramos_tecnico` y `tramos_consulta`, `ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Provincia"` sale con `must be owner of table Tramos` y `42501`, y la regla sigue habilitada (EJ-N9.5, `tests/sin-estructura.sql`, paso 3d de su `SALIDA.md`).

**`tests/sin-la-regla.sql`**, la falla provocada con la regla apagada (entero):

```sql
-- EJ-N9.5 · Falla provocada: la misma línea fuera de la provincia, con la regla apagada. Todo dentro de una
-- transacción que se deshace (ROLLBACK): la base queda como estaba. Se corre con la cuenta de administración.
\pset null '(sin dato)'
BEGIN;
ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Provincia";
UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326)
WHERE "Codigo" = 'RN99990030';
SELECT "Codigo", ST_AsText("Geometria", 5) AS geometria,
       ST_CoveredBy("Geometria", (SELECT limite FROM limite_provincia WHERE id = 1)) AS dentro_de_la_provincia
FROM "Tramos" WHERE "Codigo" = 'RN99990030';
ROLLBACK;
SELECT "Codigo", ST_AsText("Geometria", 5) AS geometria_despues_del_rollback FROM "Tramos" WHERE "Codigo" = 'RN99990030';
```

**`src/editar-como-tecnico.py`** de EJ-N9.5, el guardado rechazado y la edición simultánea (entero):

```python
"""EJ-N9.5 · Con la cuenta del técnico: la base frena una línea fuera de la provincia, y dos ediciones del mismo
tramo a la vez (prevalece la última que guarda)."""
import os
import sys

from qgis.core import QgsGeometry, QgsProject

import comun

app = comun.iniciar()
proyecto = QgsProject.instance()
print("cuenta de la conexión (PGUSER):", os.environ["PGUSER"])
print("proyecto abierto:", proyecto.read("/ej/src/capa-publicada.qgs"))
tabla = proyecto.mapLayersByName("Tramos (tabla, con bajas)")[0]
print(comun.describir(tabla))
fid = lambda capa, codigo: comun.tramo(capa, codigo).id()

# La línea sale del límite de la provincia (ILUSTRATIVO: oeste en -58,6): el último punto queda en -58,65.
AFUERA = QgsGeometry.fromWkt("LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)")
print()
afuera = comun.intentar(tabla, "1 · falla provocada: llevar la línea de RN99990030 fuera de la provincia",
                        lambda: tabla.changeGeometry(fid(tabla, "RN99990030"), AFUERA))

# Dos técnicos con la misma capa abierta: dos capas de QGIS sobre la misma tabla, cada una con su edición.
print()
print("2 · edición simultánea de RN99990020: A y B abren la capa, cambian la línea y guardan, primero A y después B")
a = comun.capa_postgis("Tramos", "Tramos (A)")
b = comun.capa_postgis("Tramos", "Tramos (B)")
LINEA_A = QgsGeometry.fromWkt("LINESTRING(-58.4 -34.6, -58.37 -34.605, -58.35 -34.62)")
LINEA_B = QgsGeometry.fromWkt("LINESTRING(-58.4 -34.6, -58.38 -34.62, -58.35 -34.62)")
a.startEditing(); b.startEditing()
print("   A cambia:", a.changeGeometry(fid(a, "RN99990020"), LINEA_A), "· B cambia:",
      b.changeGeometry(fid(b, "RN99990020"), LINEA_B))
guarda_a = a.commitChanges(); print("   A guarda:", guarda_a, list(a.commitErrors()) if not guarda_a else "")
guarda_b = b.commitChanges(); print("   B guarda:", guarda_b, list(b.commitErrors()) if not guarda_b else "")
tabla.reload()
final = comun.tramo(tabla, "RN99990020").geometry()
print("   la línea que quedó:", final.asWkt(5), "· es la de B:", final.equals(LINEA_B))
print()
print("después:")
comun.listar(tabla)
esperado = (not afuera) and guarda_a and guarda_b and final.equals(LINEA_B)
print("resultado del técnico:", "como se esperaba" if esperado else "DISTINTO de lo esperado")
proyecto.clear()
app.exitQgis()
sys.exit(0 if esperado else 1)
```

Su salida (`SALIDA.md`, paso 6):

```text
### 6 · QGIS con la cuenta del técnico: la regla frena el guardado; dos ediciones a la vez

######## python3 editar-como-tecnico.py
QStandardPaths: XDG_RUNTIME_DIR not set, defaulting to '/tmp/runtime-ubuntu'
cuenta de la conexión (PGUSER): tramos_tecnico
proyecto abierto: True
Tramos (tabla, con bajas) · proveedor postgres · válida True · SRC EPSG:4326 · tipo LineString · 4 elementos

1 · falla provocada: llevar la línea de RN99990030 fuera de la provincia
    QGIS acepta el cambio en la capa: True · commitChanges: False
     ERROR: 1 geometries not changed.
     
  Provider errors:
         PostGIS error while changing geometry values: ERROR:  el tramo RN99990030 queda fuera de la provincia
    HINT:  La línea tiene que quedar entera dentro del límite de la provincia.
    CONTEXT:  PL/pgSQL function tramos_dentro_de_la_provincia() line 5 at RAISE
    

2 · edición simultánea de RN99990020: A y B abren la capa, cambian la línea y guardan, primero A y después B
   A cambia: True · B cambia: True
   A guarda: True 
   B guarda: True 
   la línea que quedó: LineString (-58.4 -34.6, -58.38 -34.62, -58.35 -34.62) · es la de B: True

después:
  NULL · LineString (-58.3 -34.65, -58.27 -34.67) · alta tramos_tecnico · modificación tramos_tecnico 2026-12-09 16:03:45 UTC
  RN99980010 · LineString (-58.45 -34.5, -58.42 -34.55) · alta ana.carga · modificación beto.carga 2026-12-09 16:03:45 UTC
  RN99990020 · LineString (-58.4 -34.6, -58.38 -34.62, -58.35 -34.62) · alta ana.carga · modificación tramos_tecnico 2026-12-09 16:03:54 UTC
  RN99990030 · LineString (-58.35 -34.62, -58.32 -34.635, -58.3 -34.65) · alta beto.carga · modificación tramos_tecnico 2026-12-09 16:03:45 UTC
resultado del técnico: como se esperaba
rc: 0
rc del contenedor de QGIS: 0
```

En el intento 1, QGIS acepta el cambio en la capa y el guardado falla: el error que muestra es el de la base, con su mensaje y su pista. QGIS no validó nada. En el 2, las dos ediciones se guardan y la línea que queda es la de B; la fecha de modificación de `RN99990020` (16:03:54 UTC) es la del último guardado, y el autor no distingue a A de B porque en el ejemplo los dos usan la misma cuenta. Con dos técnicos reales, cada uno con su cuenta, el autor diría quién guardó último.

**`tests/comprobar.sql`** de EJ-N9.5, las comprobaciones finales (entero):

```sql
-- EJ-N9.5 · Las comprobaciones finales (ON_ERROR_STOP). Se corre con la cuenta de administración.
\set ON_ERROR_STOP 1
\pset null '(sin dato)'
SELECT coalesce("Codigo", '(sin código)') AS codigo, "DadoDeBaja" AS baja, "AutorDelAlta" AS alta_por,
       "AutorDeLaModificacion" AS modificado_por,
       to_char("FechaDeModificacion" AT TIME ZONE 'UTC', 'YYYY-MM-DD HH24:MI:SS') || ' UTC' AS modificado_el,
       ST_AsText("Geometria", 5) AS geometria,
       ST_CoveredBy("Geometria", (SELECT limite FROM limite_provincia WHERE id = 1)) AS dentro
FROM "Tramos" ORDER BY "Codigo" NULLS LAST;
DO $$
BEGIN
    IF EXISTS (SELECT 1 FROM capa_tramos c JOIN "Tramos" t USING ("Id") WHERE t."DadoDeBaja") THEN
        RAISE EXCEPTION 'la capa publicada muestra una baja'; END IF;
    IF (SELECT count(*) FROM capa_tramos) <> (SELECT count(*) FROM "Tramos" WHERE NOT "DadoDeBaja") THEN
        RAISE EXCEPTION 'la capa no tiene todos los tramos vigentes'; END IF;
    IF EXISTS (SELECT 1 FROM "Tramos" WHERE "Geometria" IS NOT NULL
               AND NOT ST_CoveredBy("Geometria", (SELECT limite FROM limite_provincia WHERE id = 1))) THEN
        RAISE EXCEPTION 'hay una línea fuera de la provincia'; END IF;
    IF NOT EXISTS (SELECT 1 FROM capa_tramos WHERE "Incompleto") THEN
        RAISE EXCEPTION 'el tramo sin código ni ruta no sale como incompleto'; END IF;
    RAISE NOTICE 'comprobaciones de EJ-N9.5: todas en verde';
END $$;
```

Su salida (`SALIDA.md`, paso 7):

```text
### 7 · las comprobaciones
Null display is "(sin dato)".
    codigo    | baja |    alta_por    | modificado_por |      modificado_el      |                       geometria                       | dentro 
--------------+------+----------------+----------------+-------------------------+-------------------------------------------------------+--------
 RN99980010   | t    | ana.carga      | beto.carga     | 2026-12-09 16:03:45 UTC | LINESTRING(-58.45 -34.5,-58.42 -34.55)                | t
 RN99990020   | f    | ana.carga      | tramos_tecnico | 2026-12-09 16:03:54 UTC | LINESTRING(-58.4 -34.6,-58.38 -34.62,-58.35 -34.62)   | t
 RN99990030   | f    | beto.carga     | tramos_tecnico | 2026-12-09 16:03:45 UTC | LINESTRING(-58.35 -34.62,-58.32 -34.635,-58.3 -34.65) | t
 (sin código) | f    | tramos_tecnico | tramos_tecnico | 2026-12-09 16:03:45 UTC | LINESTRING(-58.3 -34.65,-58.27 -34.67)                | t
(4 rows)

psql:/ej95/tests/comprobar.sql:22: NOTICE:  comprobaciones de EJ-N9.5: todas en verde
DO
```

**EJ-N5.13 (AC, guía 2: ver [T-N5.4.2](../02-Pruebas/Pruebas.md#t-n5-4-2)).** La prueba automatizada de estas reglas, con la cuenta de cada vía, no se repite aquí: la escribe la guía 2, que lee este `capa-y-reglas.sql` por su ruta. Dónde: `Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/` del repositorio de guías.

#### 5. Preguntas guía

- ¿Qué regla no alcanza con validar en el panel, y por qué?
  *Pista:* parte 2, el «qué no es» de la primera pregunta, y el paso 3: quién escribe en cada línea `---`.
- ¿Qué riesgo aceptó el organismo con la edición simultánea, y con qué lo mitiga?
  *Pista:* parte 2, cuarta pregunta, y el paso 6, intento 2.
- Una línea termina justo sobre el límite de la provincia. ¿Entra? ¿Y si usaras `ST_Within`?
  *Pista:* parte 2, segunda pregunta: la definición y el «qué no es».
- El técnico da de alta un tramo sin código. ¿Dónde queda la marca de incompleto, y por qué nadie puede sacarla a mano?
  *Pista:* parte 2, tercera pregunta, y la columna `"Incompleto"` de la vista en [T-N9.3.3](#t-n9-3-3), parte 4.
- ¿Cómo comprobás que la regla existe y funciona, sin confiar en que «nadie dibujó afuera»?
  *Pista:* el paso 3: la falla provocada con la regla apagada, y `tests/comprobar.sql`.
- ¿Cuándo no aplica? Cuando la regla depende de un dato que la base no tiene: el límite real lo da el organismo; mientras falte, el rectángulo es ILUSTRATIVO y la regla, sólo un patrón.
  *Pista:* parte 4, el párrafo después de las partes 2 y 3 de `capa-y-reglas.sql`.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «El panel no deja guardar una línea afuera» | «La base rechaza la línea afuera con `23514`, venga de QGIS, del panel o de la administración» |
| `ST_Within(NEW."Geometria", p.limite)` | `ST_CoveredBy(NEW."Geometria", p.limite)`, que acepta la línea sobre el borde |
| Una columna `Incompleto` que el técnico o el panel marcan | La marca calculada en la vista, a partir del código y la ruta |
| «La regla está probada porque nunca falló» | La falla provocada con la regla apagada, y la regla rechazando a cada cuenta |
| «QGIS avisa si otro guardó antes» | «QGIS no avisa: queda el último; fecha y autor muestran quién» |

**Antipatrones.** Validar sólo en la aplicación lo que QGIS también escribe. Dejar que una cuenta de vía apague la regla. Guardar el estado de incompleto como un dato que alguien escribe. Prometer que la base resuelve la edición simultánea.

**Puntos clave.**
- La regla espacial vive en la base, en un disparador, y no mira quién escribe.
- `ST_CoveredBy`: ningún punto de la línea afuera del límite.
- El incompleto se calcula; nadie lo marca.
- La edición simultánea no es una regla: es un riesgo aceptado, que se organiza.

#### 7. Anexo

**El campo de reglas de la ficha de capa** (la ficha entera, en [T-N9.2.1](#t-n9-2-1), parte 7):

| Regla | Pregunta que la completa | Capa del tramo (EJ-N9.5) |
| --- | --- | --- |
| Dentro de la provincia | ¿Con qué límite, de qué tabla, y con qué función? | Disparador `"TR_Tramos_Provincia"`, `ST_CoveredBy` contra `limite_provincia`; `23514`. El límite es ILUSTRATIVO: dato a completar |
| Tramo incompleto | ¿Se guarda o se calcula, y quién podría cambiarlo? | Calculado en `capa_tramos`: sin código o sin ruta |
| Código que no se repite | ¿En todo el sistema o dentro de la ruta? | Único en la base del caso (caso de estudio, [§8](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-abierto)) |
| Formato del código y ruta igual al prefijo | ¿Vive en la base o sólo en la aplicación? | En la base, por criterio de este complemento: dos `CHECK` (parte 2, tercera pregunta), probados aparte en EJ-N9.5 (`SALIDA.md`, paso 3b): `23514` para el ejemplo del caso |
| Progresivas | ¿Vive en la base o sólo en la aplicación? | Sin construir: pendiente para los Bloques |
| No se cruza a sí mismo | ¿Lo confirmó el organismo? | Sin confirmar ni construir |
| Edición simultánea | ¿Qué se acepta y cómo se organiza? | No la frena la base: prevalece el último; zonas o rutas por técnico |

**La regla, comentada.** Las preguntas que completan cada pieza de un disparador de regla espacial:

```sql
-- ¿Qué tabla guarda el límite, con qué tipo y qué SRC? ¿Es el de la ficha de capa?
-- ¿Qué filas revisa: todas, o sólo las que tienen línea (NEW."Geometria" IS NOT NULL)?
-- ¿Qué función responde la pregunta geométrica, según su referencia oficial?
-- ¿Qué SQLSTATE y qué mensaje ve el técnico en QGIS al guardar?
-- ¿Cuándo corre (BEFORE INSERT OR UPDATE OF "Geometria"), y por qué no en cada cambio de otra columna?
-- ¿Con qué permisos lee el límite (SECURITY DEFINER), y quién puede apagarla?
```

**Lista de verificación.**
- [ ] La regla rechaza a cada cuenta, con la falla corrida para cada una.
- [ ] Con la regla apagada, la misma línea entra (la falla provocada está corrida y deshecha).
- [ ] La función espacial está citada de su referencia oficial, con la fecha de consulta.
- [ ] El tramo incompleto se calcula, y la capa publicada lo muestra.
- [ ] Las reglas sin construir están en la ficha, con su motivo.
- [ ] La edición simultánea está declarada como riesgo, con su organización.

**Fuentes.** Manual de PostGIS 3.7, *ST_CoveredBy*, [postgis.net/docs/manual-3.7/ST_CoveredBy.html](https://postgis.net/docs/manual-3.7/ST_CoveredBy.html), consultada el 2026-12-09. PostgreSQL 18, *Constraints*, [postgresql.org/docs/18/ddl-constraints.html](https://www.postgresql.org/docs/18/ddl-constraints.html), consultada el 2026-12-09. Repositorio de guías: `Ejemplos/Complementos/Mapas/EJ-N9.5-Capa-Publicada/` (`src/capa-y-reglas.sql`, `src/editar-como-tecnico.py`, `tests/sin-la-regla.sql`, `tests/comprobar.sql`, `SALIDA.md`), corrida del 2026-12-09. Plan de Trabajo de la PPS, Anexo C («Cómo se integra QGIS», «Modelo de datos», «Edición simultánea», «Alta de tramos desde QGIS»).

<a id="u-n9-4"></a>
## U-N9.4 Leaflet con OSM en el panel

Marca PPS: esencial (parte conceptual de [T-N9.4.1](#t-n9-4-1), [T-N9.4.3](#t-n9-4-3) y [T-N9.4.5](#t-n9-4-5)) · complementario (construcción); [T-N9.4.4](#t-n9-4-4), opcional (Etapa 2)

**Qué es.** Quien consulta el panel quiere ver dónde están los tramos y los bacheos, sobre un fondo de calles que le permita ubicarse, y poder ocultar un tipo de elemento para mirar el otro. Esta unidad enseña a armar ese mapa en el navegador con Leaflet (la librería de mapas de JavaScript que usa el caso) sobre el fondo de OpenStreetMap (OSM, un mapa libre hecho por voluntarios): qué capa le entrega la API (en GeoJSON, el formato de texto en que viaja la capa; [T-N9.4.7](#t-n9-4-7)), cómo la dibuja, qué hay que cumplir para usar ese fondo y cómo se deja el mapa encerrado en un componente, para que cambiar de librería no obligue a tocar las páginas. Cierra con la sección del estudio de factibilidad que compara Leaflet con MapLibre GL JS. Cómo cruza un dato entre C# y JavaScript no se enseña aquí: es de la costura de la guía 1, [U-N4.10](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-10).

**Para quién.** El practicante que en el Plan de Trabajo de la PPS (la práctica profesional supervisada de los primeros lectores) lleva la red y el mapa: el perfil A del marco de referencia ([§4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)), al que el Plan le asigna la «geometría del tramo y patrón de capa publicada; mapa con control de tipos». Le sirve en dos escenarios del marco ([§2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios), escenarios E1 a E7): E1, el alta y la consulta de un tramo, y E2, el alta de un bacheo, que el mapa muestra como segundo tipo. Las tablas de cada tema dicen además qué cambia por contexto (marco, [§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)): C1, el método, tradicional o SDD; C2, el cliente, web o captura sin conexión; C3, el alcance, el compromiso o los Bloques; C4, la superficie del tramo; y C5, el estado de carga del dato. El sexto, CTX-EXISTENTE (agregar a una aplicación que ya existe), no aplica a este capítulo. El actor es el usuario de consulta (nivel 1), que sólo mira. En la ruta de la PPS, la tarea 3 del Plan pide sólo lo conceptual de [T-N9.4.1](#t-n9-4-1), [T-N9.4.3](#t-n9-4-3) y [T-N9.4.5](#t-n9-4-5); la construcción entra con los Bloques: «Bloque 1, el mapa; Bloque 2, el control de tipos».

**Qué deja.** El mapa de los tramos con el fondo de OSM y su atribución a la vista, con un control para ocultar y mostrar los bacheos; el mismo mapa detrás de un componente que se cambia sin tocar la página; y la sección A del estudio de factibilidad, con forma de registro de decisión. Se comprueba con dos cláusulas del criterio de cierre de la etapa base del Plan (Anexo B), demostradas ante un compañero:

| Cláusula del Anexo B | Qué muestra este capítulo | Qué no muestra |
| --- | --- | --- |
| 7 · «El tramo y sus elementos se ven en el mapa liviano, y el usuario oculta y vuelve a mostrar un tipo de elemento» | EJ-N9.6: tres tramos y dos bacheos dibujados; sin «Bacheos», cero bacheos y ningún pedido nuevo ([T-N9.4.2](#t-n9-4-2)) | El mapa dentro del panel, con la API y la base: es EJ-N9.I, al final del capítulo |
| 3 · La baja lógica «deja de verse en las consultas y en el mapa pero se conserva en la base» | EJ-N9.6 dibuja la capa publicada de EJ-N9.5, que no trae la baja ([T-N9.4.2](#t-n9-4-2)). Dar de baja y ver desaparecer el tramo en el mapa: es EJ-N9.I, al final del capítulo (tras la baja, la API trae 1 tramo y el mapa dibuja 1) | Que la fila sigue en la base: la baja es un `UPDATE`, y la corrida no volvió a consultar la tabla |

**Qué hay que saber antes.**
- De este complemento: la capa publicada, [T-N9.3.3](#t-n9-3-3), que es lo que el mapa muestra; y el sistema de referencia de coordenadas (SRC), [T-N9.2.3](#t-n9-2-3).
- Para la construcción, de la guía 1: la regla de dependencia y el puerto con su adaptador, [U-N1.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-3); el endpoint de sólo lectura que entrega la capa, [U-N3.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-1); la interoperabilidad con JavaScript, [U-N4.6](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-6); y la costura del mapa, [U-N4.10](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-10), con su ejemplo EJ-N4.21 construido, porque EJ-N9.6 se monta sobre él. Para [T-N9.4.5](#t-n9-4-5), el registro de decisión, [T-N1.7.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2).
- Leer TypeScript simple: se aprende con la costura ([U-N4.10](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-10)). Leer una prueba de NUnit: guía 1.
- El glosario del caso: tramo, bacheo, capa publicada (marco de referencia, [§9](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario)).

Cómo queda armado en el panel. Ningún ejemplo de las secciones lo arma entero: es lo que arma EJ-N9.I, al final del capítulo.

```mermaid
flowchart LR
  B[("PostGIS<br/>capa publicada<br/>sin bajas")] --> API["API · endpoint de sólo lectura<br/>GeoJSON en 4326"]
  API --> C["componente Blazor<br/>MapaDeTramos"]
  C -->|"la costura (guía 1)"| L["Leaflet en el navegador<br/>una capa por tipo + control"]
  F["fondo de calles<br/>OSM, desde la configuración"] -.->|"sólo si se configura;<br/>con su atribución"| L
```

**Temas.** [T-N9.4.1 Leaflet y fondo OSM](#t-n9-4-1) · [T-N9.4.6 Condiciones de uso del fondo](#t-n9-4-6) · [T-N9.4.7 De la capa en C# a la librería](#t-n9-4-7) · [T-N9.4.2 Capa GeoJSON y control de tipos](#t-n9-4-2) · [T-N9.4.4 Coloreo por un dato](#t-n9-4-4) · [T-N9.4.3 Mapa como componente aislado](#t-n9-4-3) · [T-N9.4.5 Leaflet frente a MapLibre](#t-n9-4-5) · [El tramo de punta a punta: EJ-N9.I](#u-n9-4-ej-n9-i)

El orden no es el de los ids: el fondo y sus condiciones van juntos; la capa que entrega la API va antes de cómo se filtra y se pinta; el aislamiento va antes de la decisión de cambiar de librería, que lo usa. Quien sigue la ruta de la PPS lee [T-N9.4.1](#t-n9-4-1), [T-N9.4.3](#t-n9-4-3) y [T-N9.4.5](#t-n9-4-5); la última resume en una línea lo que toma de las demás.

<a id="t-n9-4-1"></a>
### T-N9.4.1 Leaflet y fondo OSM

Marca PPS: esencial (parte conceptual) · complementario (práctica) · Escenarios: E1, E2 · Ejemplos: EJ-N9.6 (AC)

#### 1. Resumen ejecutivo

**Qué se aprende.** A distinguir lo que pone el fondo de calles de lo que pone el sistema en un mapa web, y a armar ese mapa con Leaflet sobre la capa publicada, de modo que el fondo sea un agregado que se configura y no una condición para ver los tramos.

**Qué se necesita.** Docker y tres imágenes: `mcr.microsoft.com/dotnet/sdk:10.0.403`, `node:22-alpine` por el digest de la costura (la huella `sha256:` que identifica una imagen exacta, más firme que la etiqueta) y `mcr.microsoft.com/playwright:v1.62.1-noble` (la de Playwright, una herramienta que maneja un navegador desde un programa; [T-N9.4.6](#t-n9-4-6)); la costura de la guía 1 (EJ-N4.21) construida; y la capa publicada de [T-N9.3.3](#t-n9-3-3).

Un mapa web no es una sola imagen: son dos cosas superpuestas. Abajo, el fondo, un mosaico de imágenes de calles que sirve un tercero; arriba, la capa del sistema, las líneas de los tramos y los puntos de los bacheos que salen de la base. El Plan de Trabajo elige para el caso «Leaflet, con OpenStreetMap como mapa de fondo», una librería que «trae de serie el control para mostrar u ocultar capas» (§2.4). Esta sección arma ese mapa sobre la capa publicada y muestra, con una corrida sin red, que los tramos se siguen viendo cuando el fondo no llega. Lo que hay que cumplir para usar el fondo es de [T-N9.4.6](#t-n9-4-6); la capa que viaja, de [T-N9.4.7](#t-n9-4-7).

#### 2. Definición

**¿Qué pone el fondo de calles y qué pone el sistema?**

**Respuesta: el fondo pone el contexto (calles, localidades, ríos), en imágenes que sirve un tercero; el sistema pone sus datos, los tramos y los bacheos de la capa publicada, dibujados encima.**

Resuelve que quien consulta ubique un tramo sin conocer sus coordenadas, y que el proyecto no tenga que dibujar calles: el fondo ya existe y es de otros. El fondo se arma con **teselas**, recortes cuadrados de imagen que el navegador pide según la zona y el acercamiento; en EJ-N9.6, la vista de tres tramos pidió 12 teselas (parte 4, paso 2). La capa del sistema, en cambio, llega una sola vez desde el anfitrión (en EJ-N9.6, el servidor web chico que hace las veces del panel: sirve la página, el código y la capa, `/capa.geojson`) y Leaflet la dibuja como trazos. **Qué no es:** la capa de tramos. Si el fondo falla, el mapa pierde las calles, no los tramos; y nada de lo que hay en el fondo es un dato del organismo: un camino que se ve en el fondo no es un tramo de la red hasta que alguien lo da de alta ([T-N9.4.6](#t-n9-4-6), sobre tomar geometría del fondo).

**¿Con qué se arma, en el navegador, un mapa que se mueve, se acerca y muestra capas, sin programar el dibujo a mano?**

**Respuesta: con una librería de mapas web; en el caso, Leaflet 1.9.4, que dibuja capas de datos y teselas y trae el control de capas de serie.**

Resuelve el arrastre, el acercamiento, el pedido de teselas y el dibujo de líneas y puntos, que serían semanas de trabajo. El glosario del Plan la define como «Librería abierta de mapas web». La versión es la 1.9.4: la página de instalación de Leaflet dice «Leaflet 1.9.4 is the last 1.x release, and npm install leaflet installs it until 2.0.0 is out», y la referencia que se usa en este capítulo es la de esa versión («This reference reflects Leaflet 1.9.4, the latest stable release»). **Qué no es:** un GIS ni un servicio de mapas. El glosario del Plan llama al mapa del caso «Visualizador rápido», «sin análisis ni edición»: no mide, no cruza capas ni edita geometría, que es lo que hace QGIS ([U-N9.1](#u-n9-1)). Tampoco es Google Maps, que es un servicio con sus propias condiciones ([T-N9.4.6](#t-n9-4-6)).

**¿Qué ve quien consulta si las imágenes de calles no llegan?**

**Respuesta: los tramos y los bacheos sobre un fondo gris, con la atribución en su lugar; el mapa sigue sirviendo para lo que el sistema muestra.**

Resuelve que una caída del servidor de teselas, o una red que las bloquea, no deje al usuario sin la información del sistema. El Plan lo pone como requisito: «El mapa muestra tramos y elementos aunque el fondo no cargue» (Anexo G). En EJ-N9.6, con el navegador sin red, los 12 pedidos de teselas se cortaron, el mapa dibujó 3 tramos y 2 bacheos, y la atribución quedó visible abajo a la derecha (parte 4, paso 2, y la captura `2-fondo-cortado.png`). **Qué no es:** un error del mapa que haya que tapar con un mensaje. La consola del navegador muestra un `net::ERR_FAILED` por cada tesela, y está bien que lo muestre: el mapa no depende de ellas.

Términos de apoyo: **tesela** (cada recorte cuadrado de imagen con que se arma el fondo; su dirección lleva el acercamiento y la posición, `{z}/{x}/{y}`); **capa de teselas** (la capa de Leaflet que las pide y las ubica, `tileLayer`); **acercamiento** o *zoom* (el nivel de detalle: 12, en la vista de EJ-N9.6); **atribución** (el texto que dice de quién son los datos del mapa, en un recuadro de Leaflet; se trata en [T-N9.4.6](#t-n9-4-6)); **anfitrión** (el servidor web chico que, en el ejemplo, hace las veces del panel); **digest** (la huella `sha256:` que identifica una imagen exacta); y, de la costura ([U-N4.10](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-10)), **bundle**, **capa de interop**, **acuse** y **callback**.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E1 | Quien consulta ve el tramo dado de alta sobre las calles, sin poder cambiarlo: el mapa no edita | C4: la superficie no cambia el dibujo de la línea; el color lo trata [T-N9.4.4](#t-n9-4-4). C5: el tramo incompleto también se dibuja (punteado) |
| E2 | El bacheo aparece como un segundo tipo de elemento, un punto sobre su tramo | En la base del caso el bacheo todavía no tiene geometría: los puntos de EJ-N9.6 son ILUSTRATIVOS |
| E3 | El mapa muestra la misma capa publicada que QGIS abre con la cuenta de consulta ([T-N9.3.3](#t-n9-3-3)); la edición sigue en QGIS | C3: Bloques 1 y 2 |
| E4 | El mapa no agrega nada que levantar: el bundle (el único archivo JavaScript en que esbuild junta el código del mapa y Leaflet; [U-N4.10](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-10)) viaja con el panel y el fondo es una URL de la configuración | Sin red, el mapa se levanta igual, sin fondo |
| E5, E6 | No aplica: el mapa del teléfono sin señal y el agrupamiento por radio son de [U-N9.5](#u-n9-5) | C2: el panel es web y no funciona sin conexión; el fondo sin conexión pide teselas propias |
| E7 | Al planificar, «el mapa» son dos tareas distintas: la capa del sistema (Bloque 1) y el control de tipos (Bloque 2) | C3: el compromiso no tiene mapa |

En C1 la diferencia está en dónde se escribe el criterio: con el método tradicional, la cláusula 7 del Anexo B es el criterio de aceptación de la historia «como usuario de consulta quiero ver los tramos sobre un mapa y ocultar un tipo» (ILUSTRATIVO); con SDD, «el mapa muestra la capa aunque el fondo no cargue» va como criterio verificable de la especificación, y la corrida sin red es su prueba.

#### 4. Ejemplos concretos

**EJ-N9.6 (AC).** Demuestra qué capa cruza hacia el mapa y qué hace Leaflet con ella: la capa publicada viaja como GeoJSON, el mapa la dibuja con dos tipos de elemento (tramos y bacheos), deja ocultar uno sin volver a pedir los datos y, si se le da un fondo de calles, muestra su atribución. Se monta sobre la costura de la guía 1 (EJ-N4.21) sin copiarla. Fallas provocadas: F1, el lado .NET escribe las dos coordenadas al revés ([T-N9.4.7](#t-n9-4-7)); F2, el fondo de OSM sin red (esta sección y [T-N9.4.6](#t-n9-4-6)). Precondiciones: Docker Engine, las tres imágenes de abajo y la costura construida (`npm ci && npm run build` en su carpeta `mapa-tramo/`, como enseña [T-N4.10.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-10-3)). Resultado esperado: 5 de 5 pruebas .NET, 7 de 7 en la batería de TypeScript y, en el navegador, 3 tramos y 2 bacheos; sin fondo, ningún pedido fuera del anfitrión; con el fondo de OSM, sus pedidos cortados y la atribución a la vista. Dónde: `Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/` del repositorio de guías (`README.md`, `src/`, `tests/`, `mapa-capa/`, `navegador/`, `capturas/` y `SALIDA.md`; revisión `dbde341`), corrida del 2026-12-09 con `mcr.microsoft.com/dotnet/sdk:10.0.403` (digest `sha256:212fe4cb…e61e`; NetTopologySuite 2.6.0, NUnit 4.3.2), `node@sha256:1314fb30…481a` (Node.js 22.23.5, npm 10.9.9; `leaflet` 1.9.4, `@types/leaflet` 1.9.23, `esbuild` 0.28.2 y `typescript` 7.0.2, las de la costura) y `mcr.microsoft.com/playwright:v1.62.1-noble` (digest `sha256:dcc5531e…580e`; Chromium 151.0.7922.34), con Docker Engine 29.10.1. Desde aquí, «las de EJ-N9.6» nombra estas versiones.

Los tramos salen de la capa publicada de EJ-N9.5 ([T-N9.3.3](#t-n9-3-3)): los tres vigentes, el último sin código. Los dos bacheos son ILUSTRATIVOS: puntos inventados sobre dos de esos tramos, porque en la base del caso el bacheo todavía no tiene geometría.

**Sobre la costura, sin copiarla.** EJ-N9.6 usa dos piezas de EJ-N4.21 por su ruta relativa, `../../../01-Clean/EJ-N4.21-Costura-Mapa/`:

| De la costura | Cómo | Para qué |
| --- | --- | --- |
| `mapa-tramo/src/contrato.ts` | `import` por ruta relativa desde `capa.ts` y `mapa.ts` | El acuse (el aviso que el mapa le devuelve a .NET, con el id y el código del tramo tocado) y las opciones de montaje |
| `mapa-tramo/dist/main.js` | El anfitrión lo sirve tal cual, como `/js/main.js` | La capa de interop (el módulo JavaScript que Blazor llama y que llama a .NET; [U-N4.6](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-6)): importa `./mapa.js`, que aquí es el bundle de este ejemplo, y llama a .NET |

Por eso el `dist/mapa.js` de EJ-N9.6 exporta las mismas cuatro operaciones que el de la costura (`montar`, `render`, `activar` y `destruir`). Lo que cambia es lo que recibe `render`: en lugar de la lista de tramos con puntos, la capa GeoJSON y el fondo. La corrida verificó que no se reconstruyó la costura: su `main.js` es el de su propia corrida (`sha256sum` en `SALIDA.md`, apartado 2).

**Cómo se corre.** Desde la carpeta del ejemplo, en este orden, porque el fixture (el archivo de datos fijos que leen las pruebas y el anfitrión) lo escribe .NET:

```bash
dotnet run --project src/EJ-N9.6.Capa -- mapa-capa/fixture/capa.geojson
dotnet test EJ-N9.6-Mapa-Tramos.slnx
cd mapa-capa && npm ci && npm run build && npm test && cd ..
cd mapa-capa && npm run anfitrion          # http://localhost:8080/ y http://localhost:8080/?fondo=osm
NODE_PATH=/tmp/pw/node_modules node navegador/captura.cjs   # con el anfitrión levantado
```

La última orden necesita `playwright-core` en `/tmp/pw` (`npm install --prefix /tmp/pw --no-save playwright-core@1.62.1`) y, además, un Chromium: `playwright-core` no lo instala («This package contains the no-browser flavor of Playwright», su README). La imagen de Playwright lo trae; por eso conviene correr la captura en contenedor.

Con contenedores, como se capturó, desde la raíz del repositorio de guías se abre uno por parte y las órdenes de arriba se escriben adentro. El tercero corre **sin red** (`--network none`): ningún pedido puede salir de la computadora.

```bash
# 1. .NET: el fixture, las pruebas y la falla F1
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

# 2. Node: el bundle, la batería, la falla F1 del lado del navegador y playwright-core en /tmp/pw
docker run --rm -it -v "$PWD":/repo -v /tmp/pw:/pw -w /repo/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa \
  --user "$(id -u):$(id -g)" -e HOME=/tmp \
  node@sha256:1314fb30ec37592d5845e5a160d522c0e680972aa534549940b8d73bde88481a sh
#    adentro, además: npm install --prefix /pw --no-save playwright-core@1.62.1

# 3. El navegador, SIN RED: el anfitrión HTML y Chromium en el mismo contenedor
docker run --rm -it --network none -v "$PWD":/repo -v /tmp/pw:/pw:ro -w /repo/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos \
  --user "$(id -u):$(id -g)" -e HOME=/tmp mcr.microsoft.com/playwright:v1.62.1-noble bash
#    adentro: node mapa-capa/anfitrion/servir.mjs &  y  NODE_PATH=/pw/node_modules node navegador/captura.cjs
```

**`mapa-capa/package.json`** (el archivo entero). Las versiones van exactas, sin `^`, y `engines` con `engine-strict=true` en `.npmrc` hace que `npm ci` se niegue a correr con otro Node:

```json
{
  "name": "tramos-mapa-capa",
  "version": "0.1.0",
  "private": true,
  "type": "module",
  "engines": {
    "node": ">=22.23.5 <23"
  },
  "scripts": {
    "build": "tsc --noEmit && esbuild src/mapa.ts --bundle --format=esm --outfile=dist/mapa.js && esbuild node_modules/leaflet/dist/leaflet.css --outfile=dist/leaflet.css",
    "test": "tsc --noEmit -p tsconfig.pruebas.json && esbuild src/pruebas/*.test.ts --bundle --platform=node --format=esm --outdir=build/pruebas && node --test build/pruebas/*.test.js",
    "anfitrion": "node anfitrion/servir.mjs"
  },
  "dependencies": {
    "leaflet": "1.9.4"
  },
  "devDependencies": {
    "@types/leaflet": "1.9.23",
    "@types/node": "22.20.7",
    "esbuild": "0.28.2",
    "typescript": "7.0.2"
  }
}
```

**`mapa-capa/src/mapa.ts`**, la entrada del bundle (el archivo entero). Lo que importa para esta sección: `montar` crea el mapa sin ninguna capa de teselas, y el fondo entra en `render` sólo si la vista lo trae. Las capas por tipo y el control se explican en [T-N9.4.2](#t-n9-4-2):

```typescript
// La entrada del bundle (dist/mapa.js): el mapa de la capa publicada, con Leaflet 1.9.4 empaquetado adentro.
// Exporta las mismas cuatro operaciones que el bundle de la costura (EJ-N4.21), con la misma forma, así que la
// capa de interop de la costura (su dist/main.js, sin cambios) lo usa en su lugar: no sabe nada de .NET.
// Lo nuevo: la capa GeoJSON con un filtro por tipo, el estilo, el control de capas y el fondo con su atribución.
import {
  circleMarker,
  control,
  geoJSON,
  map,
  tileLayer,
  type Control,
  type GeoJSON,
  type Map as MapaLeaflet,
  type TileLayer,
} from "leaflet";
import type { OpcionesDeMontaje } from "../../../../../01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/src/contrato.js";
import { acuseDe, comprobarVista, esDelTipo, estiloDe, type Elemento, type VistaConCapa } from "./capa.js";

interface Instancia {
  opciones: OpcionesDeMontaje;
  mapa: MapaLeaflet;
  fondo: TileLayer | null;
  capas: GeoJSON[];
  control: Control.Layers | null;
  vista: VistaConCapa | null;
}

// Indexadas por contenedor, como en la costura: quien usa el mapa nunca sostiene la instancia.
const instancias = new WeakMap<HTMLElement, Instancia>();

export function montar(contenedor: HTMLElement, opciones: OpcionesDeMontaje = {}): void {
  destruir(contenedor);
  // Sin fondo, el mapa no le pide nada a la red: el fondo llega sólo con la vista (render).
  instancias.set(contenedor, { opciones, mapa: map(contenedor), fondo: null, capas: [], control: null, vista: null });
}

export function render(contenedor: HTMLElement, vista: VistaConCapa): void {
  comprobarVista(vista);
  const i = instancias.get(contenedor);
  if (!i) return;

  // La vista llega entera: se borra lo anterior.
  for (const capa of i.capas) capa.remove();
  i.control?.remove();
  i.fondo?.remove();
  i.fondo = null;

  if (vista.fondo) {
    // La URL y la atribución vienen de afuera. Leaflet muestra la atribución en la esquina inferior derecha.
    i.fondo = tileLayer(vista.fondo.url, { attribution: vista.fondo.atribucion, maxZoom: 19 }).addTo(i.mapa);
  }

  // Una capa por tipo, las dos sobre los mismos datos: ocultar una no vuelve a pedir nada a la API.
  const crear = (tipo: "tramo" | "bacheo") =>
    geoJSON(vista.capa, {
      filter: (f) => esDelTipo(tipo)(f as unknown as Elemento),
      style: (f) => estiloDe(f as unknown as Elemento),
      pointToLayer: (f, latlng) => circleMarker(latlng, { ...estiloDe(f as unknown as Elemento), radius: 7 }),
      onEachFeature: (f, capa) => {
        const e = f as unknown as Elemento;
        if (e.properties.tipo === "tramo") {
          const { id } = e.properties;
          capa.on("click", () => activar(contenedor, id));
        }
      },
    });
  const tramos = crear("tramo").addTo(i.mapa);
  const bacheos = crear("bacheo").addTo(i.mapa);
  i.capas = [tramos, bacheos];
  // El control de capas de serie: una casilla por tipo, siempre a la vista.
  i.control = control.layers(undefined, { Tramos: tramos, Bacheos: bacheos }, { collapsed: false }).addTo(i.mapa);
  i.vista = vista;

  const limites = tramos.getBounds().extend(bacheos.getBounds());
  if (limites.isValid()) i.mapa.fitBounds(limites, { padding: [16, 16] });
}

export function activar(contenedor: HTMLElement, id: string): void {
  const i = instancias.get(contenedor);
  if (!i) return;
  const tramo = i.vista?.capa.features.find((f) => f.properties.tipo === "tramo" && f.properties.id === id);
  const codigo = tramo && tramo.properties.tipo === "tramo" ? tramo.properties.codigo : null;
  i.opciones.alActivar?.(acuseDe(id, codigo));
}

export function destruir(contenedor: HTMLElement): void {
  const i = instancias.get(contenedor);
  if (!i) return;
  i.mapa.remove();
  instancias.delete(contenedor);
}
```

**`mapa-capa/anfitrion/index.html`**, el anfitrión HTML (el archivo entero): el mapa sin .NET, que hace de panel. El fondo entra desde afuera, como lo haría la configuración del panel; con `?fondo=osm` usa el de OSM:

```html
<!doctype html>
<html lang="es">
<head>
  <meta charset="utf-8">
  <title>EJ-N9.6 · Mapa de tramos</title>
  <link rel="stylesheet" href="/css/leaflet.css">
  <style>
    body { font-family: system-ui, sans-serif; margin: 1rem; }
    #mapa { height: 420px; width: 720px; border: 1px solid #999; }
    pre { font-size: 12px; }
  </style>
</head>
<body>
  <h1>Tramos relevados</h1>
  <p id="fondo"></p>
  <div id="mapa" role="region" aria-label="Mapa de tramos"></div>
  <h2>Lo que recibiría .NET</h2>
  <pre id="acuses"></pre>
  <script type="module">
    // main.js es la capa de interop de la costura (EJ-N4.21): importa ./mapa.js, que acá es el bundle de este ejemplo.
    import { montar, render } from "/js/main.js";

    // El fondo entra desde afuera, como lo haría la configuración del panel. ?fondo=osm usa el de OpenStreetMap.
    const FONDOS = {
      osm: {
        url: "https://tile.openstreetmap.org/{z}/{x}/{y}.png",
        atribucion: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors',
      },
    };
    const fondo = FONDOS[new URLSearchParams(location.search).get("fondo")] ?? null;
    document.getElementById("fondo").textContent = fondo ? `Fondo: ${fondo.url}` : "Sin fondo";

    // Un doble de la referencia .NET: anota la llamada en la página.
    const referencia = {
      invokeMethodAsync: async (metodo, ...args) => {
        document.getElementById("acuses").textContent += `${metodo} ${JSON.stringify(args)}\n`;
      },
    };

    const contenedor = document.getElementById("mapa");
    montar(contenedor, referencia);
    const capa = await (await fetch("/capa.geojson")).json();
    render(contenedor, { version: 1, capa, fondo });
    window.mapaListo = true;
  </script>
</body>
</html>
```

**`mapa-capa/anfitrion/servir.mjs`**, el servidor de apoyo, sólo con Node, está en la carpeta del ejemplo (no se copia aquí): sirve la capa de interop de la costura por su ruta, el bundle de este ejemplo y el fixture.

`tsconfig.json`, `.npmrc` y `.gitignore` son iguales a los de la costura (`diff` sin diferencias); están en la carpeta. `tsconfig.pruebas.json` cambia: las pruebas las arma esbuild, así que `tsc` sólo comprueba los tipos y no escribe nada. El cambio, contra `Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/tsconfig.pruebas.json`:

```diff
--- Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/tsconfig.pruebas.json
+++ Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa/tsconfig.pruebas.json
@@ -1,10 +1,7 @@
 {
   "extends": "./tsconfig.json",
   "compilerOptions": {
-    "types": ["node"],
-    "noEmit": false,
-    "rootDir": "src",
-    "outDir": "build"
+    "types": ["node"]
   },
   "include": ["src"],
   "exclude": []
```

El proyecto .NET y sus pruebas van en [T-N9.4.7](#t-n9-4-7); `capa.ts` y la batería, en [T-N9.4.2](#t-n9-4-2); la corrida del navegador, `navegador/captura.cjs`, en [T-N9.4.6](#t-n9-4-6).

**Lo que mostró el navegador** (`SALIDA.md`, apartado 3; Chromium sin red). En los tramos de salida de este capítulo, una línea `...` marca líneas omitidas, y la salida completa está en `SALIDA.md`; `$` marca la orden y `rc:`, su código de salida (0 es que terminó bien). Paso 1, sin fondo, y paso 2, con el de OSM (F2); las doce líneas iguales de `net::ERR_FAILED` del paso 2 se resumen aquí en una, marcada «(doce veces)»:

```text
== 1 · sin fondo: la capa sola
  tramos dibujados: 3; bacheos: 2
  atribución: {"texto":"Leaflet","visible":true,"donde":"x=676, y=528, 61×17"}
  pedidos al anfitrión: 5 (/, /css/leaflet.css, /js/main.js, /js/mapa.js, /capa.geojson)
  pedidos a otro servidor, cortados antes de salir: 0 {}
  pedidos de /capa.geojson: 1

== 2 · con el fondo de OpenStreetMap: las teselas se cortan, la atribución queda
  consola (error): Failed to load resource: net::ERR_FAILED        (doce veces)
  tramos dibujados: 3; bacheos: 2
  teselas que el mapa armó (img.leaflet-tile): 12
  atribución: {"texto":"Leaflet | © OpenStreetMap contributors","visible":true,"donde":"x=503, y=528, 234×17"}
  pedidos al anfitrión: 5 (/, /css/leaflet.css, /js/main.js, /js/mapa.js, /capa.geojson)
  pedidos a otro servidor, cortados antes de salir: 12 {"tile.openstreetmap.org":12}
  pedidos de /capa.geojson: 1
  el primero: https://tile.openstreetmap.org/12/1383/2468.png
```

Se leen así. Sin fondo, el mapa pidió cinco cosas, todas al anfitrión, y ninguna a otro servidor: el bundle no trae ninguna dirección de teselas. Con el fondo, Leaflet pidió las 12 teselas de la vista a `tile.openstreetmap.org`; la página las cortó antes de salir, y el contenedor no tenía red, así que ninguna llegó. Los tramos y los bacheos se dibujaron igual, y la atribución pasó de «Leaflet» a «Leaflet | © OpenStreetMap contributors». La captura `capturas/2-fondo-cortado.png` lo muestra: las líneas sobre gris, el control con «Tramos» y «Bacheos» arriba a la derecha y la atribución abajo a la derecha. La dirección de la primera tesela, `12/1383/2468`, es el acercamiento 12 y la posición de esa tesela en la grilla.

#### 5. Preguntas guía

- En la captura con el fondo cortado, ¿qué parte del mapa es del sistema y qué parte sería del tercero si hubiera red?
  *Pista:* parte 2, primera pregunta, y la lectura del paso 2 en la parte 4.
- Un compañero propone agregar el fondo de OSM dentro de `montar`, «para que el mapa nunca salga vacío». ¿Qué se pierde?
  *Pista:* el comentario de `montar` en `mapa.ts` y el paso 1 de la parte 4; la compuerta de [T-N9.4.6](#t-n9-4-6).
- ¿Qué condiciones de uso tiene el fondo?
  *Pista:* [T-N9.4.6](#t-n9-4-6), parte 2.
- ¿Qué muestra el mapa si el fondo no carga, y dónde lo pide el Plan?
  *Pista:* parte 2, tercera pregunta.
- ¿Por qué el mapa del caso no mide distancias ni cruza capas?
  *Pista:* parte 2, el «qué no es» de la segunda pregunta, y [U-N9.1](#u-n9-1).
- ¿Cuándo no aplica? Cuando lo que se muestra no tiene ubicación, o cuando el usuario sólo necesita una lista: entonces una tabla alcanza y no hace falta fondo. En el caso no pasa: la cláusula 7 del Anexo B pide el mapa.
  *Pista:* la tabla de «Qué deja», en la apertura del capítulo.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| El fondo se carga siempre, escrito en el código del mapa | El fondo llega con la configuración; sin ella, el mapa no pide nada afuera |
| Si el fondo falla, el mapa muestra un error y nada más | Si el fondo falla, los tramos se ven sobre gris y la atribución queda |
| El mapa trae su propia copia de la capa de interop | El mapa se monta sobre la costura y exporta sus cuatro operaciones |
| «Leaflet» sin versión, con un ejemplo copiado de la página de la 2.0 beta | Leaflet 1.9.4 fijado en `package.json`, con la referencia de esa versión |

**Antipatrones.** Usar el mapa para editar geometría. Tomar un camino del fondo como si fuera un tramo de la red. Probar el mapa sólo con red, donde un fondo que no debería pedirse pasa inadvertido. Esconder el error de las teselas en lugar de asegurar que la capa se vea sin ellas.

**Puntos clave.**
- El fondo pone el contexto; el sistema pone los tramos y los bacheos.
- Leaflet dibuja y deja ocultar capas; no analiza ni edita.
- El mapa sirve aunque el fondo no cargue.
- El fondo es configuración, no código.

#### 7. Anexo

El artefacto de esta sección es el mapa del anfitrión. Su vista, lo que el panel le pasa a `render`, se comenta así:

| Campo de la vista | Pregunta que lo completa | En EJ-N9.6 |
| --- | --- | --- |
| `version` | ¿Qué forma de vista entiende este bundle? | `1`; otra versión no se dibuja ([T-N9.4.2](#t-n9-4-2)) |
| `capa` | ¿Qué datos del sistema se muestran, y de qué capa salen? | La capa publicada como GeoJSON ([T-N9.4.7](#t-n9-4-7)) |
| `fondo.url` | ¿De qué servidor salen las teselas, y quién lo decidió? | `null` por defecto; la de OSM, sólo con `?fondo=osm` |
| `fondo.atribucion` | ¿Qué texto exigen los dueños de esas teselas? | El de OSM, con enlace a su página de derechos ([T-N9.4.6](#t-n9-4-6)) |

**Lista de verificación.**
- [ ] Sin fondo configurado, el mapa no hace ningún pedido fuera del anfitrión.
- [ ] Con el fondo cortado, los tramos y los bacheos se ven.
- [ ] La versión de Leaflet está fijada y la referencia que se lee es la de esa versión.
- [ ] El mapa no edita ni mide.

**Fuentes.** Leaflet, *Install*, [leafletjs.com/install.html](https://leafletjs.com/install.html), y *Documentation* de la versión 1.9.4, [leafletjs.com/reference-1.9.4.html](https://leafletjs.com/reference-1.9.4.html) (desde aquí, «la referencia de Leaflet»); Microsoft, *playwright-core*, README, [github.com/microsoft/playwright/blob/main/packages/playwright-core/README.md](https://github.com/microsoft/playwright/blob/main/packages/playwright-core/README.md); consultadas el 2026-12-09. Repositorio de guías: `Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/` (`mapa-capa/src/mapa.ts`, `mapa-capa/anfitrion/`, `capturas/`, `SALIDA.md`, apartado 3), corrida del 2026-12-09. Plan de Trabajo de la PPS, §2.4, «Tecnología y arquitectura propuestas»; Anexo G, «Licencias y propiedad intelectual».

<a id="t-n9-4-6"></a>
### T-N9.4.6 Condiciones de uso del fondo

Marca PPS: complementario · Escenarios: E1, E2 · Ejemplos: EJ-N9.6 (AC; ver [T-N9.4.1](#t-n9-4-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué exige OpenStreetMap para usar su fondo (la atribución a la vista y un uso moderado de sus teselas públicas), qué no permite, y cómo se comprueba con una corrida, y no con la memoria, que el proyecto lo cumple.

**Qué se necesita.** El mapa de [T-N9.4.1](#t-n9-4-1) y su ejemplo, EJ-N9.6, con las imágenes de Node y de Playwright de esa sección.

Que el fondo de OSM sea libre no quiere decir que no tenga condiciones. El Plan de Trabajo las trata como requisitos de la etapa base: «mostrar de forma visible la atribución que exige su licencia [45] y respetar la política de uso de sus teselas públicas, pensada para un uso moderado, que no ofrece garantía de servicio y permite retirar el acceso en cualquier momento [44]» (Anexo G). Esta sección lee esas dos fuentes, la página de derechos de OSM y la política de uso de las teselas de la Fundación OpenStreetMap, y muestra cómo EJ-N9.6 las cumple: la atribución medida en pantalla y una compuerta que cuenta, en un navegador sin red, cada pedido que sale de la página. La misma fila del Anexo G explica por qué el caso no usa Google Maps y qué pasaría si la geometría se copiara de OSM.

#### 2. Definición

**¿Qué tengo que mostrar para usar el fondo de OpenStreetMap?**

**Respuesta: la atribución de OpenStreetMap, visible sobre el mapa, típicamente abajo a la derecha, sin taparla ni esconderla.**

Resuelve la primera condición de la licencia de los datos de OSM. Su página de derechos lo pide así: «Provide credit to OpenStreetMap by displaying our attribution notice», con un ejemplo en el que «the credit appears in the corner of the map». La política de las teselas es más precisa: «Show OpenStreetMap licence attribution clearly on the map (typically bottom-right).» y «Do not hide attribution beneath UI, behind toggles, or off-screen.» En Leaflet, la atribución es una opción de la capa de teselas; la referencia de Leaflet la describe como un texto que «describes the layer data and is often a legal obligation towards copyright holders and tile providers», y el control que la muestra «is put on the map by default». En EJ-N9.6, con el fondo de OSM, el recuadro dice «Leaflet | © OpenStreetMap contributors», con `visible: true`, a 234 por 17 píxeles en la esquina inferior derecha (parte 4). **Qué no es:** la licencia del código de la librería. Leaflet se distribuye con la «BSD 2-Clause License», que se cumple al redistribuir su código y no dice nada del fondo; el fondo se cumple en la pantalla, con la atribución de los datos.

**¿Qué permite y qué no la política de las teselas públicas?**

**Respuesta: permite mostrar las teselas que la persona está mirando, con un uso moderado; no permite descargarlas por adelantado ni usarlas sin conexión, y no garantiza el servicio.**

Resuelve que el proyecto no termine bloqueado, y que no le cargue al servidor de voluntarios un uso para el que no está hecho. La política de la Fundación OpenStreetMap dice: «Offline use is not permitted on tile.openstreetmap.org.»; define la descarga masiva como «any pre-emptive fetching of tiles other than those a user is actively viewing» y prohíbe «Bulk download ("scrape") tiles or offer prefetch features.»; y avisa: «Availability is best-effort: there is no SLA or guarantee.» Pide además no saltear los cachés del navegador («Do not bypass caches.») y que el navegador mande la página de origen («Browsers are expected to send a valid Referer header.»). Por eso el mapa del panel pide sólo las teselas de la vista, que es lo que Leaflet hace por defecto (12, en la vista de EJ-N9.6), y nada más. Si el uso crece o el organismo necesita garantía, el Plan prevé el cambio: «el fondo pasa a un proveedor de teselas de OpenStreetMap con servicio garantizado o a un servidor propio, sin cambiar el resto del sistema» (Anexo G). **Qué no es:** un servicio con contrato. Tampoco sirve para el teléfono sin señal: ese mapa pide teselas propias ([U-N9.5](#u-n9-5)).

**¿De quién serían los caminos si se dibujaran copiándolos de un mapa ajeno?**

**Respuesta: siguen siendo, en parte, del dueño de ese mapa, y sus condiciones viajan con ellos: con OSM obligan a publicar la base derivada con la misma licencia; con Google, según el Plan, directamente no se permite.**

Resuelve una confusión frecuente: que poder ver un camino en el fondo autorice a copiarlo a la base. La página de derechos de OSM dice que sus datos se licencian con la Open Database License (ODbL) y que «If you alter or build upon our data, you may distribute the result only under the same license». El Plan saca la consecuencia: si la geometría «se tomara de los datos de OpenStreetMap y se publicara, su licencia de datos obligaría a ofrecer la base derivada con la misma licencia [45]», y por eso el informe de fuentes de datos registra el origen de la geometría. Sobre Google Maps es tajante: «No se usa Google Maps: sus condiciones prohíben usar sus servicios junto a un mapa que no sea de Google, como el de Leaflet, y crear contenido a partir de su contenido, por ejemplo digitalizando caminos sobre su imagen satelital [46]» (Anexo G). Las condiciones de Google no se abrieron para esta sección: lo que dicen se toma del Plan. **Qué no es:** usar el fondo para mirar. Mostrar las teselas de OSM detrás de los tramos no vuelve ODbL a la base; lo que la ata es copiar sus datos. Qué fuentes se admiten para digitalizar lo dice, según el Plan, la guía del flujo QGIS ↔ sistema de la tarea 7; la edición en QGIS es de [U-N9.3](#u-n9-3).

**¿Cómo se comprueba, sin confiar en lo que cada uno recuerda, que ninguna corrida automática le pide teselas al servidor público?**

**Respuesta: con dos medidas: una prueba que busca la dirección del servidor de teselas en el bundle, y una corrida en un navegador sin red que cuenta cada pedido que sale de la página.**

Resuelve que las pruebas, que corren muchas veces al día, no se conviertan en el uso masivo que la política prohíbe. La compuerta la pide el temario para la costura: la dirección del fondo entra sólo por configuración, y la batería verifica que sin ella el bundle no pide nada; en EJ-N9.6 la dirección viaja en la vista, porque la capa de interop de la costura sólo pasa el callback (la función que el mapa llama cuando se toca un tramo) al montar y no se cambió. La primera medida (`compuerta.test.ts`, parte 4) busca `tile.openstreetmap.org` y la plantilla `{z}` en el texto de `dist/mapa.js`. No alcanza sola: una dirección armada por partes la pasaría. La segunda es la que cierra: Playwright (una herramienta que maneja un navegador desde un programa) abre la página, corta todo pedido que no vaya al anfitrión y lo anota; el contenedor, además, corre sin red. **Qué no es:** buscar la palabra «openstreetmap». El bundle la trae dos veces, en dos comentarios de Leaflet que la dan como ejemplo de atribución y no piden nada a la red: «Adds an attribution text (e.g. `'&copy; OpenStreetMap contributors'`)» y «String to be shown in the attribution control, e.g. "© OpenStreetMap contributors"» (los dos, en `dist/mapa.js`, el bundle que arma `npm run build`). Una prueba que buscara la palabra fallaría sin que haya ningún pedido.

Términos de apoyo: **política de uso de teselas** (las reglas del servidor público de OSM); **ODbL** (la licencia de los datos de OSM, que pide compartir con la misma licencia lo que se construye con ellos); **descarga masiva** o *prefetch* (pedir teselas que nadie está mirando); **compuerta** (una prueba que frena la entrega si una condición no se cumple); **Playwright**.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E1 | El usuario de consulta ve la atribución mientras mira el tramo | C3: entra con el Bloque 1, el mapa |
| E2 | Los bacheos se muestran sobre el mismo fondo, con la misma atribución | — |
| E3 | QGIS no usa el fondo en estos ejemplos; si el técnico agrega uno, valen las mismas condiciones ([U-N9.3](#u-n9-3)) | La guía del flujo QGIS ↔ sistema (tarea 7 del Plan) dice qué fuentes se pueden digitalizar |
| E4 | La demostración desde cero no depende del fondo: sin red, el mapa se levanta igual | Las pruebas automáticas corren sin fondo |
| E5 | El mapa del teléfono sin señal no puede usar las teselas públicas: «Offline use is not permitted» | C2: teselas propias ([U-N9.5](#u-n9-5)) |
| E6 | No aplica: el agrupamiento de la revisión no usa el fondo | — |
| E7 | La atribución y la compuerta son criterios de aceptación del mapa, no tareas aparte | Con poco uso, el riesgo es bajo; con más, pasar a otro proveedor es una tarea que se planifica |

En C1 la diferencia está en dónde se escribe el criterio: con el método tradicional, «la atribución se ve» es un criterio de aceptación de la historia del mapa; con SDD, va a la especificación junto con «ninguna corrida automática pide teselas al servidor público», y la corrida sin red es su verificación.

#### 4. Ejemplos concretos

**EJ-N9.6 (AC; ver [T-N9.4.1](#t-n9-4-1)).** De este ejemplo, la sección usa la compuerta en sus dos medidas y la atribución medida en pantalla. La descripción, las órdenes para correrlo y las versiones están en [T-N9.4.1](#t-n9-4-1), parte 4.

**`mapa-capa/src/pruebas/compuerta.test.ts`** (el archivo entero), la medida en el texto. Corre con `npm test`, después de `npm run build`:

```typescript
// La compuerta del fondo, en el texto del bundle: dist/mapa.js no trae ninguna URL de teselas.
// No alcanza sola (una URL armada por partes la pasaría): la corrida en el navegador cuenta los pedidos (SALIDA.md).
import { test } from "node:test";
import assert from "node:assert/strict";
import { readFileSync } from "node:fs";

const bundle = readFileSync(new URL("../../dist/mapa.js", import.meta.url), "utf8");

// Se busca el servidor y no la palabra: Leaflet nombra «OpenStreetMap» dos veces en sus comentarios, como ejemplo
// de atribución, y eso no pide nada a la red.
test("el bundle no nombra el servidor de teselas de OpenStreetMap ni trae una plantilla de teselas", () => {
  assert.equal(bundle.match(/tile\.openstreetmap\.org/gi)?.length ?? 0, 0);
  assert.equal(bundle.match(/\{z\}/g)?.length ?? 0, 0);
});

test("el bundle exporta las cuatro operaciones que usa la capa de interop de la costura", () => {
  const exportado = bundle.match(/export\s*\{([^}]*)\}/)?.[1] ?? "";
  for (const nombre of ["montar", "render", "activar", "destruir"]) {
    assert.match(exportado, new RegExp(`\\b${nombre}\\b`), `falta ${nombre}`);
  }
});
```

**`navegador/captura.cjs`**, la medida en el navegador, está en la carpeta del ejemplo (no se copia aquí). Es un archivo de apoyo: el lector no lo escribe, pero de él salen las cuentas de pedidos de esta sección y de [T-N9.4.1](#t-n9-4-1) y [T-N9.4.2](#t-n9-4-2). Lo que importa es `pagina.route`: todo pedido cuyo servidor no sea `localhost` se corta y se anota antes de salir. Son estas líneas:

```javascript
const propio = (url) => new URL(url).hostname === "localhost";
// …
  // Todo lo que no va al anfitrión se corta antes de salir y se anota.
  await pagina.route((url) => !propio(url.href), (ruta) => {
    pedidos.cortados.push(ruta.request().url());
    return ruta.abort();
  });
```

**Lo que dieron las dos medidas** (`SALIDA.md`, apartados 2 y 3). En el texto, la batería pasó la compuerta:

```text
# Subtest: el bundle no nombra el servidor de teselas de OpenStreetMap ni trae una plantilla de teselas
ok 6 - el bundle no nombra el servidor de teselas de OpenStreetMap ni trae una plantilla de teselas
```

En el navegador, el anfitrión registró sólo sus propios archivos, dos veces (una por cada página abierta), y ningún pedido a otro servidor llegó:

```text
######## lo que registró el anfitrión
anfitrión en http://localhost:8080/
GET / → 200
GET /css/leaflet.css → 200
GET /js/main.js → 200
GET /js/mapa.js → 200
GET /capa.geojson → 200
GET / → 200
GET /css/leaflet.css → 200
GET /js/main.js → 200
GET /js/mapa.js → 200
GET /capa.geojson → 200
```

Las líneas del paso 2 con el conteo («pedidos a otro servidor, cortados antes de salir: 12 {"tile.openstreetmap.org":12}») y la atribución medida están en [T-N9.4.1](#t-n9-4-1), parte 4. Juntas dicen: sin fondo, cero pedidos afuera; con el fondo, sólo las teselas de la vista, cortadas; la atribución, visible en la esquina inferior derecha.

**Lo que no se midió.** El `User-Agent` y el `Referer` que mandaría el navegador del panel al servidor real, y si el caché del navegador guarda las teselas: con la red cortada, ningún pedido llegó al servidor. Quedan SIN VERIFICAR hasta una corrida con red, que no es la de una batería automática.

#### 5. Preguntas guía

- ¿Qué tiene que verse en el mapa para usar el fondo de OSM, y dónde?
  *Pista:* parte 2, primera pregunta: las dos citas de la política.
- Un compañero propone, para que el mapa ande en el camino, bajar de antemano las teselas de la provincia desde el servidor público. ¿Qué dice la política, y qué alternativa tiene?
  *Pista:* parte 2, segunda pregunta, y [U-N9.5](#u-n9-5).
- ¿Por qué no se usa Google Maps ni se digitaliza sobre su imagen?
  *Pista:* parte 2, tercera pregunta, la cita del Anexo G.
- ¿Cuándo hay que pasar a otro proveedor de teselas o a un servidor propio, y qué hay que tocar del sistema?
  *Pista:* parte 2, segunda pregunta, la cita del Plan; el componente aislado de [T-N9.4.3](#t-n9-4-3).
- La prueba de la compuerta busca `tile.openstreetmap.org` en el bundle. ¿Qué la pasaría sin cumplir la condición, y qué medida lo atrapa?
  *Pista:* parte 2, cuarta pregunta, y el comentario de `compuerta.test.ts`.
- ¿Cuándo no aplica? Cuando el fondo es propio o de un proveedor con contrato: entonces rigen sus condiciones y no la política del servidor público, aunque la atribución de los datos de OSM sigue. En la etapa base del caso no pasa.
  *Pista:* parte 2, segunda pregunta, la cita del Anexo G sobre el cambio de proveedor.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La atribución se saca con `attributionControl: false` porque «tapa el mapa» | La atribución queda a la vista, abajo a la derecha |
| Las pruebas automáticas abren el mapa con el fondo público | Las pruebas corren sin fondo, o sin red, y cuentan cero pedidos afuera |
| La compuerta busca la palabra «openstreetmap» | La compuerta busca el servidor en el texto y, sobre todo, cuenta pedidos en el navegador |
| Un botón «descargar el mapa de la zona» contra el servidor público | Las teselas sin conexión son propias ([U-N9.5](#u-n9-5)) |
| «Es libre, así que se puede copiar» | Se distingue mirar el fondo de copiar sus datos |

**Antipatrones.** Esconder la atribución detrás de un botón. Copiar caminos del fondo a la base sin registrar el origen. Probar contra el servidor público en cada corrida. Confiar en que «nadie dejó la URL» sin medirlo.

**Puntos clave.**
- Atribución visible, sin taparla.
- Sólo las teselas que se miran; nada sin conexión ni por adelantado.
- El servidor público no tiene garantía; el cambio de proveedor no toca el resto.
- Mirar el fondo no es copiar sus datos.
- La compuerta se mide en un navegador sin red.

#### 7. Anexo

**Lista de verificación de la atribución y el uso del fondo.** Se aplica a cualquier mapa del proyecto que use el fondo de OSM; cada casilla trae la pregunta que la completa:

- [ ] ¿Se ve la atribución de OSM sobre el mapa, sin taparla, en la esquina o donde la política la ubica? (política: «clearly on the map (typically bottom-right)»)
- [ ] ¿La atribución enlaza a la página de derechos de OSM? (EJ-N9.6: `https://www.openstreetmap.org/copyright`)
- [ ] ¿Un fondo sin atribución se rechaza antes de dibujarse? (EJ-N9.6: `comprobarVista`, [T-N9.4.2](#t-n9-4-2))
- [ ] ¿El mapa pide sólo las teselas de la vista, sin descarga por adelantado ni modo sin conexión contra `tile.openstreetmap.org`?
- [ ] ¿La dirección del fondo viene de la configuración, y el bundle no trae ninguna? (`compuerta.test.ts`)
- [ ] ¿Las corridas automáticas cuentan cero pedidos al servidor público? (`captura.cjs`, en un contenedor sin red)
- [ ] ¿Se registró de dónde sale la geometría de la red, y ninguna se copió del fondo?
- [ ] ¿Está previsto qué fondo se usa si el servidor público retira el acceso?

**Fuentes.** OpenStreetMap Foundation, *Tile Usage Policy*, [operations.osmfoundation.org/policies/tiles/](https://operations.osmfoundation.org/policies/tiles/) (desde aquí, «la política de teselas»); OpenStreetMap, *Copyright and License*, [openstreetmap.org/copyright](https://www.openstreetmap.org/copyright); Leaflet, *LICENSE*, [github.com/Leaflet/Leaflet/blob/main/LICENSE](https://github.com/Leaflet/Leaflet/blob/main/LICENSE); la referencia de Leaflet, *TileLayer* y *Control.Attribution*; consultadas el 2026-12-09. Repositorio de guías: `Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/` (`mapa-capa/src/pruebas/compuerta.test.ts`, `navegador/captura.cjs`, `capturas/2-fondo-cortado.png`, `SALIDA.md`, apartados 2 y 3), corrida del 2026-12-09. Plan de Trabajo de la PPS, Anexo G, «Licencias y propiedad intelectual».

<a id="t-n9-4-7"></a>
### T-N9.4.7 De la capa en C# a la librería

Marca PPS: complementario · Escenarios: E1, E2 · Ejemplos: EJ-N9.6 (AC; ver [T-N9.4.1](#t-n9-4-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué capa le entrega la API al mapa (GeoJSON, con el tipo de cada elemento en sus propiedades y las posiciones en longitud y latitud) y qué hace Leaflet con ella; y a atrapar con pruebas la falla que no hace ruido: las dos coordenadas al revés.

**Qué se necesita.** El SDK de .NET 10.0.403 y NetTopologySuite, la biblioteca de geometrías que entrega EF Core con PostGIS ([T-N2.2.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-3)); la capa publicada de [T-N9.3.3](#t-n9-3-3); y la costura de [U-N4.10](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-10), que es por donde cruza.

El reparto con la guía 1 es estricto. La costura es dueña de **cómo cruza** un dato entre C# y JavaScript: el contrato, la capa de interop, el acuse y la cadena que arma el bundle, con un dato mínimo, un tramo como línea y sin fondo. Este complemento es dueño de **qué capa cruza**: la capa publicada en un formato que la librería del mapa entiende, con el fondo y la atribución ([T-N9.4.6](#t-n9-4-6)). Esta sección muestra los dos extremos de ese viaje: el C# que escribe la capa como GeoJSON y el TypeScript que la lee. En el panel, el que la entrega es el endpoint de sólo lectura de [U-N3.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-1); en EJ-N9.6, un programa de consola que escribe el mismo texto en un archivo, porque el endpoint con la base es EJ-N9.I, al final del capítulo.

#### 2. Definición

**¿Qué capa entrega la API al mapa, y qué hace la librería con sus tipos y su estilo?**

**Respuesta: una colección de elementos en GeoJSON, cada uno con su geometría y sus propiedades (entre ellas, su tipo); Leaflet la convierte en capas que filtra y pinta según esas propiedades.**

Resuelve que el mapa reciba todo lo que necesita en un solo pedido y que no tenga que conocer la base. **GeoJSON** es un formato de texto, basado en JSON, para datos geográficos, definido por la RFC 7946 (una norma de la IETF, el organismo que publica las normas de internet). Una colección es un objeto con el tipo `"FeatureCollection"` («A GeoJSON object with the type "FeatureCollection" is a FeatureCollection object»), y cada elemento es un `"Feature"` con su geometría (`LineString` para un tramo, `Point` para un bacheo) y sus propiedades («A Feature object has a member with the name "properties"»). En la capa de EJ-N9.6, las propiedades llevan `tipo` (`tramo` o `bacheo`), el `id`, el `codigo` (o `null` si el tramo vino incompleto), la `superficie` y el largo del dibujo (parte 4). Leaflet la recibe con `geoJSON`, que la referencia describe así: «Allows you to parse GeoJSON data and display it on the map»; las opciones de filtro y estilo leen esas propiedades ([T-N9.4.2](#t-n9-4-2), [T-N9.4.4](#t-n9-4-4)). Que GeoJSON es el formato esperable para datos geográficos en una API lo recogen también las guías de la industria: «datos geográficos en GeoJSON» (Lab-Documentos, un repositorio público: su guía de estilo de API REST, sección de GOV.UK). **Qué no es:** la interoperabilidad con JavaScript, que es de [U-N4.6](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-6) y de la costura. Tampoco es la tabla `Tramos`: la capa es la publicada, sin bajas ([T-N9.3.3](#t-n9-3-3)).

**¿En qué orden van los dos números de cada posición?**

**Respuesta: primero la longitud y después la latitud, siempre; NetTopologySuite ya los guarda así (X es la longitud), pero Leaflet, en sus propios objetos, usa el orden inverso.**

Resuelve la falla más silenciosa del mapa. La RFC 7946 lo fija: «The first two elements are longitude and latitude, or easting and northing, precisely in that order and using decimal numbers» (§3.1.1). En NetTopologySuite, una coordenada tiene `X` e `Y`, y en 4326 `X` es la longitud; por eso `CapaGeoJson.cs` escribe `c.X` y después `c.Y` (parte 4). Leaflet, al leer GeoJSON, convierte cada posición a su objeto `LatLng` («Represents a geographical point with a certain latitude and longitude»), que va al revés, y lo hace con una función propia, `coordsToLatLng`. Si C# escribe los números invertidos, el GeoJSON sigue siendo válido, el mapa no da ningún error y el tramo aparece en otro lugar del mundo: en EJ-N9.6, la falla F1 lo provoca y lo atrapan dos cosas que miran el dato, la prueba del orden en C# y el límite de la provincia en la batería (parte 4). **Qué no es:** el orden de la costura. El contrato de [T-N4.10.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-10-2) lleva cada punto con nombre, `latitud` y `longitud`, y ahí el orden no importa; en GeoJSON las posiciones no tienen nombre y el orden es todo.

**Si la base mide en metros, ¿en qué SRC viaja la capa?**

**Respuesta: en WGS 84 (EPSG:4326), longitud y latitud en grados; GeoJSON fija ese sistema y ya no prevé declarar otro: otro sólo vale por acuerdo previo entre las partes, que el caso no usa, así que una geometría en otro sistema no se entrega.**

Resuelve que el mapa nunca reciba metros creyendo que son grados. La RFC 7946 dice: «The coordinate reference system for all GeoJSON coordinates is a geographic coordinate reference system, using the World Geodetic System 1984 (WGS 84) [WGS84] datum, with longitude and latitude units of decimal degrees» (§4). Lo que la RFC quitó fue declarar otro sistema: «the use of alternative coordinate reference systems was specified in [GJ2008], but it has been removed from this version of the specification» (§4), y con eso el miembro `crs` de la versión de 2008: «the "crs" member of [GJ2008] is no longer used» (Apéndice B.1). No lo prohíbe del todo: «where all involved parties have a prior arrangement, alternative coordinate reference systems can be used without risk of data being misinterpreted» (§4). El caso no tiene ese acuerdo, porque el fondo y la librería esperan grados. Por eso `CapaGeoJson.cs` exige SRID 4326 (el número del SRC en la base) y rechaza el resto, con un mensaje que dice qué pasó: «La geometría de RN99990020 viene con SRID 5348; la capa del mapa va en 4326. Se mide en otro SRC, se entrega en 4326.» (parte 4). **Qué no es:** el sistema en que se mide. El largo de un tramo se calcula en un sistema en metros, el 5348 del ejemplo heredado de la guía 1, que es ILUSTRATIVO ([T-N9.2.3](#t-n9-2-3)); se mide en uno y se entrega en otro.

Términos de apoyo: **GeoJSON**; **elemento** (*Feature*) y **colección** (*FeatureCollection*); **propiedades** del elemento; **tipo de medio** (lo que el servidor declara en `content-type`; para GeoJSON, «The media type for GeoJSON text is "application/geo+json"», RFC 7946 §12); **SRID** (el número que identifica el SRC en la base).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E1 | La capa lleva el tramo dado de alta con su código y su superficie; quien consulta no recibe la tabla | C5: el tramo incompleto viaja con `codigo: null` e `incompleto: true`, y se dibuja |
| E2 | El bacheo viaja como un `Point` con `tipo: bacheo` y el código de su tramo | Los puntos de EJ-N9.6 son ILUSTRATIVOS: en la base el bacheo no tiene geometría |
| E3 | La capa que lee el mapa es la misma vista que abre QGIS con la cuenta de consulta | Lo que el técnico corrige en QGIS aparece en la capa siguiente; con cero procesos de copia en el medio |
| E4 | No aplica: la capa no agrega nada que levantar | — |
| E5, E6 | No aplica en el panel; el teléfono recibe su capa por otra vía ([U-N9.5](#u-n9-5)) | C2 |
| E7 | El formato de la capa es un contrato entre la API y el mapa: se escribe y se prueba de los dos lados | — |

En C1 la diferencia está en dónde se escribe el criterio; la capa es la misma. Con el método tradicional, «cada posición en longitud y latitud, dentro de la provincia» es un criterio de aceptación; con SDD, va a la especificación del endpoint, y las dos pruebas de la parte 4 son su verificación.

#### 4. Ejemplos concretos

**EJ-N9.6 (AC; ver [T-N9.4.1](#t-n9-4-1)).** De este ejemplo, la sección usa el lado .NET (el proyecto `src/EJ-N9.6.Capa/` y sus pruebas), el fixture que escribe y la falla F1. Las versiones son las de EJ-N9.6.

**`src/EJ-N9.6.Capa/EJ-N9.6.Capa.csproj`** (el archivo entero). La versión de NetTopologySuite, 2.6.0, sale del `Directory.Packages.props` de la raíz del repositorio:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>Tramos.Capa</RootNamespace>
    <AssemblyName>Tramos.Capa</AssemblyName>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

  <ItemGroup>
    <!-- La geometría, como la entrega EF Core con Npgsql (guía 1, T-N2.2.3): LineString y Point de NetTopologySuite. -->
    <PackageReference Include="NetTopologySuite" />
  </ItemGroup>

</Project>
```

**`src/EJ-N9.6.Capa/CapaGeoJson.cs`** (el archivo entero), lo que la API le entrega al mapa. `Utf8JsonWriter` es el escritor de JSON de .NET: escribe el texto pieza por pieza, en el orden en que se le pide, y así el orden de cada posición queda escrito a la vista:

```csharp
using System.Text;
using System.Text.Json;
using NetTopologySuite.Geometries;

namespace Tramos.Capa;

/// <summary>Una fila de la capa publicada (la vista capa_tramos de EJ-N9.5), con su línea.</summary>
public sealed record TramoPublicado(
    Guid Id, string? Codigo, string? Superficie, bool Incompleto, double LargoDelDibujoM, LineString Linea);

/// <summary>Un bacheo con su ubicación. ILUSTRATIVO: en la base del caso el bacheo todavía no tiene geometría.</summary>
public sealed record BacheoEnMapa(Guid Id, string? Tramo, Point Punto);

/// <summary>
/// Lo que la API le entrega al mapa: la capa como GeoJSON (RFC 7946), con el tipo de cada elemento en sus propiedades.
/// El hermano de este archivo, del lado del navegador, es mapa-capa/src/capa.ts.
/// </summary>
public static class CapaGeoJson
{
    /// <summary>El tipo de medio que la API declara al entregar la capa.</summary>
    public const string TipoDeMedio = "application/geo+json";

    /// <summary>GeoJSON no lleva SRC: sus posiciones son longitud y latitud en WGS 84, el SRID 4326.</summary>
    public const int Srid = 4326;

    public static string Serializar(IEnumerable<TramoPublicado> tramos, IEnumerable<BacheoEnMapa> bacheos)
    {
        using var memoria = new MemoryStream();
        using (var w = new Utf8JsonWriter(memoria, new JsonWriterOptions { Indented = true }))
        {
            w.WriteStartObject();
            w.WriteString("type", "FeatureCollection");
            w.WriteStartArray("features");
            foreach (var t in tramos)
            {
                ExigirSrid(t.Linea, t.Codigo ?? t.Id.ToString());
                w.WriteStartObject();
                w.WriteString("type", "Feature");
                w.WriteStartObject("geometry");
                w.WriteString("type", "LineString");
                w.WriteStartArray("coordinates");
                foreach (var c in t.Linea.Coordinates) Posicion(w, c);
                w.WriteEndArray();
                w.WriteEndObject();
                w.WriteStartObject("properties");
                w.WriteString("tipo", "tramo");
                w.WriteString("id", t.Id);
                w.WriteString("codigo", t.Codigo);
                w.WriteString("superficie", t.Superficie);
                w.WriteBoolean("incompleto", t.Incompleto);
                w.WriteNumber("largoDelDibujoM", t.LargoDelDibujoM);
                w.WriteEndObject();
                w.WriteEndObject();
            }
            foreach (var b in bacheos)
            {
                ExigirSrid(b.Punto, b.Id.ToString());
                w.WriteStartObject();
                w.WriteString("type", "Feature");
                w.WriteStartObject("geometry");
                w.WriteString("type", "Point");
                w.WritePropertyName("coordinates");
                Posicion(w, b.Punto.Coordinate);
                w.WriteEndObject();
                w.WriteStartObject("properties");
                w.WriteString("tipo", "bacheo");
                w.WriteString("id", b.Id);
                w.WriteString("tramo", b.Tramo);
                w.WriteEndObject();
                w.WriteEndObject();
            }
            w.WriteEndArray();
            w.WriteEndObject();
        }
        return Encoding.UTF8.GetString(memoria.ToArray()) + "\n";
    }

    // En NetTopologySuite, X es la longitud e Y la latitud. GeoJSON pide [longitud, latitud], en ese orden.
    private static void Posicion(Utf8JsonWriter w, Coordinate c)
    {
        w.WriteStartArray();
        w.WriteNumberValue(c.X);
        w.WriteNumberValue(c.Y);
        w.WriteEndArray();
    }

    private static void ExigirSrid(Geometry g, string quien)
    {
        if (g.SRID != Srid)
            throw new ArgumentException(
                $"La geometría de {quien} viene con SRID {g.SRID}; la capa del mapa va en {Srid}. Se mide en otro SRC, se entrega en 4326.");
    }
}
```

**`src/EJ-N9.6.Capa/CapaDeEjemplo.cs`** (el archivo entero), los datos. Los tramos son los de la capa publicada que mostró EJ-N9.5 en su paso 4 (tres vigentes; la baja no está), con los largos que midió; los bacheos, inventados:

```csharp
using NetTopologySuite.Geometries;

namespace Tramos.Capa;

/// <summary>
/// La capa publicada de EJ-N9.5, tal como la mostró su paso 4 (tres tramos vigentes; la baja no está), con las
/// líneas que le dibujó el técnico. Los dos bacheos son ILUSTRATIVOS: puntos inventados sobre dos de esos tramos.
/// </summary>
public static class CapaDeEjemplo
{
    private static readonly GeometryFactory Fabrica = new(new PrecisionModel(), CapaGeoJson.Srid);

    private static LineString Linea(params double[] lonLat) =>
        Fabrica.CreateLineString(lonLat.Chunk(2).Select(p => new Coordinate(p[0], p[1])).ToArray());

    public static IReadOnlyList<TramoPublicado> Tramos { get; } =
    [
        new(Guid.Parse("3f1c2a10-0000-4000-8000-000000000020"), "RN99990020", "pavimentada", false, 5094.5,
            Linea(-58.4, -34.6, -58.35, -34.62)),
        new(Guid.Parse("3f1c2a10-0000-4000-8000-000000000030"), "RN99990030", "no pavimentada", false, 5691.2,
            Linea(-58.35, -34.62, -58.32, -34.635, -58.3, -34.65)),
        new(Guid.Parse("3f1c2a10-0000-4000-8000-000000000050"), null, "no pavimentada", true, 3533.4,
            Linea(-58.3, -34.65, -58.27, -34.67)),
    ];

    public static IReadOnlyList<BacheoEnMapa> Bacheos { get; } =
    [
        new(Guid.Parse("b0000000-0000-4000-8000-000000000001"), "RN99990020", Fabrica.CreatePoint(new Coordinate(-58.39, -34.604))),
        new(Guid.Parse("b0000000-0000-4000-8000-000000000002"), "RN99990030", Fabrica.CreatePoint(new Coordinate(-58.32, -34.635))),
    ];
}
```

**`src/EJ-N9.6.Capa/Program.cs`** (el archivo entero), el que escribe el fixture:

```csharp
// Escribe la capa de ejemplo como la entregaría la API: con un argumento, en ese archivo; sin argumento, en pantalla.
// Uso: dotnet run --project src/EJ-N9.6.Capa -- mapa-capa/fixture/capa.geojson
using Tramos.Capa;

var capa = CapaGeoJson.Serializar(CapaDeEjemplo.Tramos, CapaDeEjemplo.Bacheos);
if (args.Length > 0)
{
    File.WriteAllText(args[0], capa);
    Console.WriteLine($"{CapaGeoJson.TipoDeMedio}: {CapaDeEjemplo.Tramos.Count} tramos y {CapaDeEjemplo.Bacheos.Count} bacheos en {args[0]}");
}
else
{
    Console.Write(capa);
}
```

**`tests/EJ-N9.6.Capa.Tests/CapaGeoJsonTests.cs`** (el archivo entero). La última prueba ata los dos lados: el fixture que lee el navegador tiene que ser, carácter por carácter, lo que sale de C#. El proyecto de pruebas (`EJ-N9.6.Capa.Tests.csproj`) referencia NUnit, su adaptador y `Microsoft.NET.Test.Sdk`, sin versión: la pone `Directory.Packages.props`.

```csharp
using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using NetTopologySuite.Geometries;
using NUnit.Framework;

namespace Tramos.Capa.Tests;

public class CapaGeoJsonTests
{
    private static JsonNode Capa() =>
        JsonNode.Parse(CapaGeoJson.Serializar(CapaDeEjemplo.Tramos, CapaDeEjemplo.Bacheos))!;

    [Test]
    public void Cada_posicion_va_como_longitud_y_latitud()
    {
        var primera = Capa()["features"]![0]!["geometry"]!["coordinates"]![0]!.AsArray();
        Assert.That(primera.Select(n => n!.GetValue<double>()), Is.EqualTo(new[] { -58.4, -34.6 }));
    }

    [Test]
    public void Cada_elemento_lleva_su_tipo_y_su_geometria()
    {
        var elementos = Capa()["features"]!.AsArray();
        var tipos = elementos.Select(f => $"{f!["properties"]!["tipo"]}:{f["geometry"]!["type"]}").ToList();
        TestContext.Out.WriteLine(string.Join(", ", tipos));
        Assert.That(tipos, Is.EqualTo(new[]
            { "tramo:LineString", "tramo:LineString", "tramo:LineString", "bacheo:Point", "bacheo:Point" }));
    }

    [Test]
    public void El_tramo_sin_codigo_viaja_con_codigo_null_y_marcado_incompleto()
    {
        var tercero = Capa()["features"]![2]!["properties"]!;
        Assert.That(tercero["codigo"], Is.Null);
        Assert.That(tercero["incompleto"]!.GetValue<bool>(), Is.True);
    }

    [Test]
    public void La_capa_no_declara_SRC_y_una_linea_en_otro_SRID_no_se_entrega()
    {
        Assert.That(Capa().AsObject().ContainsKey("crs"), Is.False);
        var enMetros = new GeometryFactory(new PrecisionModel(), 5348)
            .CreateLineString([new Coordinate(5_600_000, 6_170_000), new Coordinate(5_605_000, 6_168_000)]);
        var tramo = CapaDeEjemplo.Tramos[0] with { Linea = enMetros };
        var error = Assert.Throws<ArgumentException>(() => CapaGeoJson.Serializar([tramo], []));
        TestContext.Out.WriteLine(error!.Message);
    }

    [Test]
    public void El_fixture_del_navegador_es_lo_que_sale_de_CSharp()
    {
        var fixture = File.ReadAllText(Path.Combine(CarpetaDelEjemplo(), "mapa-capa", "fixture", "capa.geojson"));
        Assert.That(fixture, Is.EqualTo(CapaGeoJson.Serializar(CapaDeEjemplo.Tramos, CapaDeEjemplo.Bacheos)),
            "el fixture quedó viejo: dotnet run --project src/EJ-N9.6.Capa -- mapa-capa/fixture/capa.geojson");
    }

    // La carpeta del ejemplo, a partir de la ruta de este archivo fuente: tests/EJ-N9.6.Capa.Tests/ → ../../
    private static string CarpetaDelEjemplo([CallerFilePath] string aqui = "") =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(aqui)!, "..", ".."));
}
```

**Paso 1: el fixture y las pruebas** (`SALIDA.md`, apartado 1). Desde la carpeta del ejemplo, en el contenedor del SDK de [T-N9.4.1](#t-n9-4-1):

```bash
dotnet run --project src/EJ-N9.6.Capa -- mapa-capa/fixture/capa.geojson
dotnet test EJ-N9.6-Mapa-Tramos.slnx --logger "console;verbosity=detailed"
```

```text
$ dotnet run --project src/EJ-N9.6.Capa -- mapa-capa/fixture/capa.geojson
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
application/geo+json: 3 tramos y 2 bacheos en mapa-capa/fixture/capa.geojson
rc: 0
```

El aviso sobre *workloads* (componentes opcionales del SDK) sale del SDK de la imagen y no afecta el resultado. El comienzo del fixture muestra la primera posición en el orden de la norma, `-58.4` (longitud) antes que `-34.6` (latitud):

```text
{
  "type": "FeatureCollection",
  "features": [
    {
      "type": "Feature",
      "geometry": {
        "type": "LineString",
        "coordinates": [
          [
            -58.4,
            -34.6
          ],
```

Las cinco pruebas pasaron; dos escribieron lo que vieron:

```text
tramo:LineString, tramo:LineString, tramo:LineString, bacheo:Point, bacheo:Point

La geometría de RN99990020 viene con SRID 5348; la capa del mapa va en 4326. Se mide en otro SRC, se entrega en 4326.
...
Test Run Successful.
Total tests: 5
     Passed: 5
```

**Paso 2: falla provocada F1, X e Y al revés al escribir la posición.** Se cambia el orden de las dos líneas de `Posicion` en `CapaGeoJson.cs` (el `diff` de la corrida lo muestra) y se vuelve a correr `dotnet test EJ-N9.6-Mapa-Tramos.slnx`:

```text
  Failed Cada_posicion_va_como_longitud_y_latitud [22 ms]
  Error Message:
     Assert.That(primera.Select(n => n!.GetValue<double>()), Is.EqualTo(new[] { -58.4, -34.6 }))
  Expected is <System.Double[2]>, actual is <System.Linq.Enumerable+IListSelectIterator`2[System.Text.Json.Nodes.JsonNode,System.Double]>
  Values differ at index [0]
  Expected: -58.399999999999999d
  But was:  -34.600000000000001d
...
  Failed El_fixture_del_navegador_es_lo_que_sale_de_CSharp [1 ms]
  Error Message:
     el fixture quedó viejo: dotnet run --project src/EJ-N9.6.Capa -- mapa-capa/fixture/capa.geojson
...
Failed!  - Failed:     2, Passed:     3, Skipped:     0, Total:     5, Duration: 46 ms - Tramos.Capa.Tests.dll (net10.0)
rc: 1
```

Fallan dos de cinco. La primera dice qué número esperaba en la primera posición (la longitud) y cuál encontró (la latitud); los decimales largos son la forma en que .NET escribe un `double` y no cambian el valor. La segunda avisa que el fixture del navegador ya no es lo que sale de C#. Las otras tres pasan: el tipo, el tramo sin código y el SRID no dependen del orden.

**Paso 3: la misma capa invertida, del lado del navegador.** La capa que escribió .NET con la falla se le da a la batería de TypeScript ([T-N9.4.2](#t-n9-4-2)) en lugar del fixture, y `npm test` (`SALIDA.md`, apartado 2) la atrapa con el límite de la provincia, un rectángulo ILUSTRATIVO, el mismo de la regla de EJ-N9.5. La batería lee siempre `fixture/capa.geojson`, así que la capa invertida va en su lugar y después se restituye el original. Con el cambio del paso 2 todavía puesto:

```bash
# lado .NET, desde la carpeta del ejemplo: la capa invertida, aparte
dotnet run --project src/EJ-N9.6.Capa -- mapa-capa/fixture/.capa-invertida.geojson
# lado Node, desde mapa-capa/: se guarda el fixture, se pone la capa invertida en su lugar y se corre la batería
cp fixture/capa.geojson /tmp/capa.geojson.orig
cp fixture/.capa-invertida.geojson fixture/capa.geojson
head -c 300 fixture/capa.geojson
npm test
# se vuelve atrás
cp /tmp/capa.geojson.orig fixture/capa.geojson && rm fixture/.capa-invertida.geojson
cmp /tmp/capa.geojson.orig fixture/capa.geojson
```

La primera orden está en `SALIDA.md`, apartado 4: escribe la capa aparte, y el `head` de ese apartado muestra la latitud primero:

```text
$ dotnet run --project src/EJ-N9.6.Capa -- mapa-capa/fixture/.capa-invertida.geojson
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
application/geo+json: 3 tramos y 2 bacheos en mapa-capa/fixture/.capa-invertida.geojson
rc: 0
```

Del lado Node, `SALIDA.md`, apartado 5, registra las órdenes de arriba tal cual, con las copias, `npm test` y la vuelta atrás, en el contenedor de Node sin red. La batería dice:

```text
not ok 2 - cada posición viene como [longitud, latitud] y cae dentro de la provincia
  ---
  error: 'longitud fuera de la provincia: [-34.6, -58.4]'
...
# pass 6
# fail 1
rc: 1
```

Después de cada falla se volvió al archivo original y `diff` y `cmp` no mostraron diferencias. Lo que enseña el paso 3: el mapa con esa capa no hubiera dado ningún error. El dato malo sólo se atrapa mirando el dato.

**Cómo se ve, del lado del navegador.** La capa que lee la batería tiene los mismos tipos que escribe C#; están en `capa.ts` ([T-N9.4.2](#t-n9-4-2)), con la misma forma que `CapaGeoJson.cs`: `PropiedadesDeTramo` con `tipo`, `id`, `codigo`, `superficie`, `incompleto` y `largoDelDibujoM`, y `PropiedadesDeBacheo` con `tipo`, `id` y `tramo`. Ningún compilador compara los dos archivos: los comparan, al correr, la prueba del fixture y la batería, como enseña la costura para su contrato ([T-N4.10.4](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-10-4)).

#### 5. Preguntas guía

- ¿Qué parte del paso de la capa es de la costura y cuál es del mapa?
  *Pista:* parte 1, el reparto; parte 2, el «qué no es» de la primera pregunta.
- ¿Qué no debe tocar el componente del panel al entregar la capa?
  *Pista:* el DOM que Blazor administra, en [U-N4.6](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-6); aquí, la capa se pasa entera a `render` y la librería hace el resto ([T-N9.4.1](#t-n9-4-1), `mapa.ts`).
- Un tramo aparece en el océano y el mapa no muestra ningún error. ¿Qué es lo primero que revisás, y qué prueba lo hubiera atrapado antes?
  *Pista:* parte 2, segunda pregunta, y los pasos 2 y 3 de la parte 4.
- La base guarda una línea en un sistema en metros. ¿Qué hace `CapaGeoJson.cs` con ella, y por qué no agrega un miembro `crs`?
  *Pista:* parte 2, tercera pregunta, y la cuarta prueba de `CapaGeoJsonTests.cs`.
- ¿Qué propiedades necesita cada elemento para que el mapa pueda ocultar un tipo y pintar otro, sin volver a pedir datos?
  *Pista:* el bloque de `properties` en `CapaGeoJson.cs`; [T-N9.4.2](#t-n9-4-2) y [T-N9.4.4](#t-n9-4-4).
- ¿Cuándo no aplica? Cuando el mapa no muestra datos propios, sólo un fondo: entonces no hay capa que entregar. En el caso no pasa.
  *Pista:* parte 2, primera pregunta de [T-N9.4.1](#t-n9-4-1).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `[latitud, longitud]` porque «así se dice» | `[longitud, latitud]`, como pide la RFC 7946, con una prueba que lo controla |
| Un `crs` en la capa para «avisar» que está en otro sistema (la RFC 7946 ya no usa ese miembro) | La capa siempre en 4326; lo que viene en otro sistema no se entrega, porque el caso no tiene un acuerdo previo para otro |
| La API entrega la tabla con las bajas, y el mapa las filtra | La API entrega la capa publicada, sin bajas |
| El tipo del elemento se adivina por su geometría | El tipo va en las propiedades: `tipo: tramo` o `tipo: bacheo` |
| El fixture del navegador se escribe a mano | El fixture lo escribe C#, y una prueba avisa si quedó viejo |
| `content-type: application/json` | `application/geo+json` |

**Antipatrones.** Rearmar la costura en el ejemplo del mapa. Probar el mapa sólo mirándolo. Mandar en la capa columnas que el mapa no usa, como las de auditoría. Confiar en que el orden de las coordenadas «se ve» en la pantalla.

**Puntos clave.**
- La costura dice cómo cruza; el mapa, qué capa cruza.
- GeoJSON: una colección de elementos con geometría y propiedades.
- Primero la longitud, después la latitud.
- La capa viaja en 4326 y sin `crs`; otro sistema sólo por acuerdo previo, que el caso no usa. Se mide en otro sistema.
- El dato malo se atrapa con pruebas sobre el dato, de los dos lados.

#### 7. Anexo

La capa que la API le entrega al mapa, comentada campo por campo. Es un archivo de texto con la forma de `mapa-capa/fixture/capa.geojson`:

| Campo | Pregunta que lo completa | En EJ-N9.6 |
| --- | --- | --- |
| `type` | ¿Es una colección o un solo elemento? | `FeatureCollection` |
| `features[].geometry.type` | ¿El elemento es una línea o un punto? | `LineString` (tramo), `Point` (bacheo) |
| `features[].geometry.coordinates` | ¿En qué orden y en qué sistema van las posiciones? | `[longitud, latitud]`, en 4326 |
| `properties.tipo` | ¿Qué tipo de elemento es, para el filtro y el control? | `tramo` o `bacheo` |
| `properties.id` | ¿Con qué identificador vuelve el acuse cuando se lo toca? | El `Id` del tramo |
| `properties.codigo` | ¿Qué código ve quien consulta, y qué pasa si falta? | `RN99990020`, o `null` si está incompleto |
| `properties.superficie`, `incompleto` | ¿Qué dato usa el estilo? | [T-N9.4.4](#t-n9-4-4) |
| `properties.largoDelDibujoM` | ¿Qué medida, y en qué unidad, acompaña al tramo? | En metros, medida en la base ([T-N9.2.3](#t-n9-2-3)) |
| `properties.tramo` (bacheo) | ¿Sobre qué tramo está el bacheo? | El código del tramo |

**Lista de verificación.**
- [ ] La capa es la publicada, sin bajas.
- [ ] Cada posición va como `[longitud, latitud]`, con una prueba que lo controla.
- [ ] La capa no lleva `crs`; lo que no está en 4326 no se entrega.
- [ ] El tipo de cada elemento va en sus propiedades.
- [ ] El tipo de medio es `application/geo+json`.
- [ ] El fixture del navegador lo escribe C#, y una prueba avisa si quedó viejo.

**Fuentes.** IETF, RFC 7946, *The GeoJSON Format*, [rfc-editor.org/rfc/rfc7946](https://www.rfc-editor.org/rfc/rfc7946), §3.1.1, §3.2, §3.3, §4, §12 y Apéndice B.1; la referencia de Leaflet, *GeoJSON* y *LatLng*; consultadas el 2026-12-09. Lab-Documentos (repositorio público), `Guides/Arquitectura/Organizacion-Estilo-Rest-API/90-Guias-de-la-Industria/Zalando-y-otras.md`, sección de GOV.UK, revisión `82b2fe1`. Repositorio de guías: `Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/` (`src/EJ-N9.6.Capa/`, `tests/EJ-N9.6.Capa.Tests/`, `mapa-capa/fixture/capa.geojson`, `SALIDA.md`, apartados 1 y 2), corrida del 2026-12-09.

<a id="t-n9-4-2"></a>
### T-N9.4.2 Capa GeoJSON y control de tipos

Marca PPS: complementario · Escenarios: E1, E2 · Ejemplos: EJ-N9.6 (AC; ver [T-N9.4.1](#t-n9-4-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A dibujar la capa GeoJSON con Leaflet en una capa por tipo de elemento, con su filtro y su estilo, y a dejar que quien consulta oculte y vuelva a mostrar un tipo con el control de capas de serie, sin pedir otra vez los datos.

**Qué se necesita.** La capa de [T-N9.4.7](#t-n9-4-7) y el mapa de [T-N9.4.1](#t-n9-4-1), con Leaflet 1.9.4.

El Plan de Trabajo pide un «mapa liviano» en el que «el usuario oculta y vuelve a mostrar un tipo de elemento» (Anexo B, cláusula 7), y elige Leaflet porque «trae de serie el control para mostrar u ocultar capas» (§2.4). Esta sección arma ese control sobre la capa que llega de la API: dos capas de Leaflet, una para los tramos y otra para los bacheos, armadas sobre los mismos datos con la opción `filter`, cada una con su casilla. EJ-N9.6 lo mide en un navegador: con la casilla «Bacheos» apagada quedan cero bacheos en el mapa y no sale ningún pedido. La misma sección explica por qué una baja no aparece en el mapa: no la esconde el mapa, no le llega.

#### 2. Definición

**¿Cómo oculto los bacheos sin pedir otra vez los datos?**

**Respuesta: armando, sobre la misma capa ya recibida, una capa de Leaflet por tipo con la opción `filter`, y poniéndolas en el control de capas: ocultar un tipo es sacar su capa del mapa.**

Resuelve la cláusula 7 del Anexo B sin cargar a la API ni a la red. La referencia de Leaflet describe `filter` como «A Function that will be used to decide whether to include a feature or not», y el control de capas como el que «gives users the ability to switch between different base layers and switch overlays on/off». En `mapa.ts` ([T-N9.4.1](#t-n9-4-1)), la función `crear` arma una capa por tipo con `filter: esDelTipo(tipo)` sobre `vista.capa`, y `control.layers` recibe las dos como capas superpuestas, «Tramos» y «Bacheos». En EJ-N9.6, al apagar «Bacheos» quedaron 3 tramos y 0 bacheos, y al prenderla, 3 y 2, con 0 pedidos al anfitrión durante el cambio (parte 4). **Qué no es:** un pedido nuevo a la API con el tipo como filtro (`/capa?tipo=tramo`). Eso funciona, pero vuelve a buscar en la base lo que el navegador ya tiene, y el mapa queda sin datos si la red falla en ese momento.

**¿Por qué dos capas, y no una sola a la que se le cambia el filtro?**

**Respuesta: porque en Leaflet 1.9.4 el filtro se aplica al agregar los datos; cambiarlo después no saca lo que ya está dibujado.**

Resuelve un error que se comete leyendo la documentación a medias. La referencia de Leaflet 1.9.4 lo advierte en la misma opción: «Note: dynamically changing the filter option will have effect only on newly added data. It will not re-evaluate already included features.» Con dos capas, cada una con su filtro fijo, el control de serie alcanza: no hay que escribir el botón ni volver a cargar nada. **Qué no es:** una página escrita para otra versión. La referencia general de Leaflet (`reference.html`) y su tutorial de GeoJSON, abiertos el 2026-12-09, documentan la 2.0, que todavía es beta: el tutorial se encabeza «For Leaflet 2.0 beta» y crea la capa con `new GeoJSON(geojsonFeature)`, no con `geoJSON(...)` como la 1.9.4. El código de este capítulo está escrito contra la 1.9.4, con la referencia de esa versión, y su ancla es la corrida.

**¿Por qué una baja no aparece en el mapa?**

**Respuesta: porque el mapa recibe la capa publicada, que no trae las bajas; el mapa no las filtra ni podría.**

Resuelve la cláusula 3 del Anexo B, la baja lógica que «deja de verse en las consultas y en el mapa pero se conserva en la base». La capa publicada es una vista de la base que deja afuera los tramos dados de baja ([T-N9.3.3](#t-n9-3-3)): en EJ-N9.5, la capa trajo 3 tramos y la tabla 4, con la baja. Los datos de EJ-N9.6 son esos tres. Así, el mapa y QGIS muestran lo mismo, como pide el Plan: «El visualizador rápido muestra esas mismas capas, de modo que el mapa y QGIS muestran lo mismo» (Anexo C). **Qué no es:** un filtro del mapa que esconde lo que tiene la marca de baja. Si el mapa recibiera la tabla y filtrara, la baja seguiría viajando al navegador, cualquier otro cliente tendría que repetir el filtro y el mapa y QGIS podrían mostrar cosas distintas.

Términos de apoyo: **capa superpuesta** (*overlay*: una capa que se prende y se apaga sobre el fondo); **control de capas** (el recuadro con las casillas); **marcador circular** (`circleMarker`: un punto dibujado como círculo, sin imagen); **batería** (el conjunto de pruebas que corre con `npm test`, sin navegador).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E1 | Quien consulta oculta los bacheos para mirar sólo los tramos, y el tramo dado de baja no aparece | C5: el tramo incompleto aparece en la capa de tramos, punteado |
| E2 | El bacheo es el segundo tipo, con su casilla | C3: el control de tipos entra con el Bloque 2; el Bloque 1 tiene el mapa |
| E3 | Lo que el técnico edita en QGIS aparece en la capa siguiente que se pide; el control no cambia | — |
| E4 | No aplica: no hay nada que levantar | — |
| E5, E6 | No aplica: [U-N9.5](#u-n9-5) | C2 |
| E7 | La cláusula 7 se traduce en dos tareas: la capa por tipo y el control; la cláusula 3, en usar la capa publicada | — |

En C1 la diferencia está en el criterio. Con el método tradicional: «dado el mapa con tramos y bacheos, cuando apago "Bacheos", entonces no veo bacheos y el mapa no vuelve a pedir datos» (ILUSTRATIVO). Con SDD, la misma condición va a la especificación del componente, y la corrida del navegador es su prueba.

#### 4. Ejemplos concretos

**EJ-N9.6 (AC; ver [T-N9.4.1](#t-n9-4-1)).** De este ejemplo, la sección usa la capa del lado de TypeScript (`capa.ts`), las capas por tipo y el control de `mapa.ts` ([T-N9.4.1](#t-n9-4-1)), la batería y el paso 3 del navegador. Las versiones son las de EJ-N9.6.

**`mapa-capa/src/capa.ts`** (el archivo entero): los tipos de la capa, la vista, el filtro por tipo, el estilo y el acuse. Es el hermano de `CapaGeoJson.cs` ([T-N9.4.7](#t-n9-4-7)). `comprobarVista` rechaza la vista que el mapa no sabe dibujar o que no se puede mostrar: otra versión, o un fondo sin atribución ([T-N9.4.6](#t-n9-4-6)):

```typescript
// Qué capa cruza hacia el mapa: la capa GeoJSON, el fondo y su atribución. Es lo que suma este ejemplo.
// Cómo cruza (la capa de interop main.js, el acuse, el callback y la cadena de construcción) es de la costura,
// EJ-N4.21, y no se rehace: el acuse se toma de su contrato, por ruta relativa y sin copiarlo.
// Su hermano del lado .NET es CapaGeoJson.cs (src/EJ-N9.6.Capa): los dos se comparan, al correr, con fixture/capa.geojson.
import {
  VERSION_DEL_CONTRATO,
  type AcuseDeActivacion,
} from "../../../../../01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/src/contrato.js";

export { VERSION_DEL_CONTRATO, type AcuseDeActivacion };

/** La versión de la vista con capa. Es otra que la del contrato de la costura: la vista cambió de forma. */
export const VERSION_DE_LA_CAPA = 1;

/** Los dos tipos de elemento que el control deja mostrar u ocultar. */
export type Tipo = "tramo" | "bacheo";

export interface PropiedadesDeTramo {
  tipo: "tramo";
  id: string;
  codigo: string | null; // null si el tramo vino incompleto
  superficie: string | null; // «pavimentada» o «no pavimentada», como la da la capa publicada
  incompleto: boolean;
  largoDelDibujoM: number;
}

export interface PropiedadesDeBacheo {
  tipo: "bacheo";
  id: string;
  tramo: string | null; // el código del tramo donde está
}

/** Un elemento de la capa, como lo define GeoJSON: posiciones en [longitud, latitud]. */
export type Elemento =
  | { type: "Feature"; geometry: { type: "LineString"; coordinates: [number, number][] }; properties: PropiedadesDeTramo }
  | { type: "Feature"; geometry: { type: "Point"; coordinates: [number, number] }; properties: PropiedadesDeBacheo };

export interface CapaDeTramos {
  type: "FeatureCollection";
  features: Elemento[];
}

/** El fondo de calles: la URL de las teselas y la atribución que hay que mostrar. No hay ninguna escrita en el bundle. */
export interface Fondo {
  url: string;
  atribucion: string;
}

/** Lo que manda el anfitrión para dibujar: la capa entera y, si hay, el fondo. */
export interface VistaConCapa {
  version: number;
  capa: CapaDeTramos;
  fondo: Fondo | null;
}

/** Rechaza la vista que el mapa no sabe dibujar o que no se puede mostrar. */
export function comprobarVista(vista: VistaConCapa): void {
  if (vista.version !== VERSION_DE_LA_CAPA) {
    throw new Error(
      `Mapa con capa: la vista trae la versión ${vista.version} y este bundle entiende la ${VERSION_DE_LA_CAPA}.`,
    );
  }
  if (vista.fondo && vista.fondo.atribucion.trim() === "") {
    throw new Error("Mapa con capa: un fondo sin atribución no se dibuja (las condiciones de uso piden mostrarla).");
  }
}

/** El filtro de Leaflet: deja pasar sólo los elementos de un tipo. */
export function esDelTipo(tipo: Tipo): (elemento: Elemento) => boolean {
  return (elemento) => elemento.properties.tipo === tipo;
}

export interface Estilo {
  color: string;
  weight: number;
  dashArray?: string;
  className: string;
}

/** El estilo de Leaflet: el tramo se pinta por su superficie, y punteado si está incompleto; el bacheo, en rojo. */
export function estiloDe(elemento: Elemento): Estilo {
  const p = elemento.properties;
  if (p.tipo === "bacheo") return { color: "#c62828", weight: 2, className: "capa-bacheo" };
  const color = p.superficie === "pavimentada" ? "#37474f" : "#8d6e63";
  return p.incompleto
    ? { color, weight: 5, dashArray: "6 6", className: "capa-tramo" }
    : { color, weight: 5, className: "capa-tramo" };
}

/** El acuse que vuelve a .NET al tocar un tramo: el mismo de la costura, con su versión. */
export function acuseDe(id: string, codigo: string | null): AcuseDeActivacion {
  return { tipo: "tramo-activado", version: VERSION_DEL_CONTRATO, id, codigo, momento: new Date().toISOString() };
}
```

Dos decisiones del ejemplo se ven aquí. La vista lleva su propia versión, `VERSION_DE_LA_CAPA`, porque cambió de forma respecto de la vista de la costura (una lista de tramos con puntos); el acuse, en cambio, es el mismo de la costura, con la versión de su contrato. Y el bacheo se dibuja con `circleMarker` en `mapa.ts`: un trazo con la clase `capa-bacheo`, sin imagen de marcador que cargar.

**`mapa-capa/src/pruebas/capa.test.ts`** (el archivo entero), la batería, sin navegador. Lee el fixture que escribió C#:

```typescript
// La batería de la capa, sin navegador: lee el fixture que escribe el lado .NET (CapaGeoJson.cs) y prueba lo que
// el mapa hace con él sin dibujar: el filtro por tipo, el estilo, la vista que rechaza y el acuse.
import { test } from "node:test";
import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import {
  VERSION_DE_LA_CAPA,
  acuseDe,
  comprobarVista,
  esDelTipo,
  estiloDe,
  type CapaDeTramos,
  type VistaConCapa,
} from "../capa.js";

const capa = JSON.parse(
  readFileSync(new URL("../../fixture/capa.geojson", import.meta.url), "utf8"),
) as CapaDeTramos;

// El límite ILUSTRATIVO de la provincia, el mismo rectángulo de la regla de EJ-N9.5.
const LONGITUD = [-58.6, -58.2] as const;
const LATITUD = [-34.8, -34.4] as const;

const posiciones = (c: CapaDeTramos) =>
  c.features.flatMap((f) => (f.geometry.type === "Point" ? [f.geometry.coordinates] : f.geometry.coordinates));

test("el filtro por tipo separa los 3 tramos de los 2 bacheos, sobre los mismos datos", () => {
  assert.equal(capa.features.filter(esDelTipo("tramo")).length, 3);
  assert.equal(capa.features.filter(esDelTipo("bacheo")).length, 2);
});

test("cada posición viene como [longitud, latitud] y cae dentro de la provincia", () => {
  for (const [lon, lat] of posiciones(capa)) {
    assert.ok(lon >= LONGITUD[0] && lon <= LONGITUD[1], `longitud fuera de la provincia: [${lon}, ${lat}]`);
    assert.ok(lat >= LATITUD[0] && lat <= LATITUD[1], `latitud fuera de la provincia: [${lon}, ${lat}]`);
  }
});

test("el estilo pinta por superficie, puntea el incompleto y distingue el bacheo", () => {
  const estilos = capa.features.map((f) => ({ id: f.properties.id, ...estiloDe(f) }));
  console.log(JSON.stringify(estilos, null, 1));
  const incompleto = capa.features.find((f) => f.properties.tipo === "tramo" && f.properties.incompleto);
  assert.ok(incompleto);
  assert.equal(estiloDe(incompleto).dashArray, "6 6");
  assert.ok(capa.features.filter(esDelTipo("bacheo")).every((f) => estiloDe(f).className === "capa-bacheo"));
});

test("la vista con otra versión, o con un fondo sin atribución, no se dibuja", () => {
  const vista: VistaConCapa = { version: VERSION_DE_LA_CAPA, capa, fondo: null };
  comprobarVista(vista);
  assert.throws(() => comprobarVista({ ...vista, version: 2 }), /versión 2/);
  assert.throws(
    () => comprobarVista({ ...vista, fondo: { url: "https://teselas.example/{z}/{x}/{y}.png", atribucion: " " } }),
    /sin atribución/,
  );
});

test("el acuse es el de la costura: tramo-activado, con la versión de su contrato", () => {
  const acuse = acuseDe("3f1c2a10-0000-4000-8000-000000000050", null);
  assert.equal(acuse.tipo, "tramo-activado");
  assert.equal(acuse.version, 1);
  assert.equal(acuse.codigo, null);
});
```

**Paso 1: el bundle y la batería** (`SALIDA.md`, apartado 2). En el contenedor de Node de [T-N9.4.1](#t-n9-4-1), desde `mapa-capa/`:

```bash
npm ci --no-audit --no-fund
npm run build
npm test
```

```text
  dist/mapa.js  382.9kb
...
ok 1 - el filtro por tipo separa los 3 tramos de los 2 bacheos, sobre los mismos datos
ok 2 - cada posición viene como [longitud, latitud] y cae dentro de la provincia
ok 3 - el estilo pinta por superficie, puntea el incompleto y distingue el bacheo
ok 4 - la vista con otra versión, o con un fondo sin atribución, no se dibuja
ok 5 - el acuse es el de la costura: tramo-activado, con la versión de su contrato
ok 6 - el bundle no nombra el servidor de teselas de OpenStreetMap ni trae una plantilla de teselas
ok 7 - el bundle exporta las cuatro operaciones que usa la capa de interop de la costura
1..7
# tests 7
# pass 7
# fail 0
rc: 0
```

El bundle pesa 382,9 kB porque lleva Leaflet adentro. La prueba 6 es la compuerta de [T-N9.4.6](#t-n9-4-6); la falla de la prueba 2 con la capa invertida, en [T-N9.4.7](#t-n9-4-7).

**Paso 2: el control en el navegador** (`SALIDA.md`, apartado 3, paso 3 de `captura.cjs`). Sobre la página con el fondo cortado, se apaga la casilla «Bacheos», se cuentan los trazos y se vuelve a prender:

```text
== 3 · el control de capas: se oculta «Bacheos» y se vuelve a mostrar
  sin bacheos → tramos: 3; bacheos: 0
  de nuevo   → tramos: 3; bacheos: 2
  pedidos al anfitrión durante el cambio: 0
```

`capturas/3-sin-bacheos.png` muestra el mapa con la casilla apagada: las tres líneas, sin los círculos rojos. Cero pedidos durante el cambio quiere decir que la capa no se volvió a buscar.

**Paso 3: tocar un tramo** (mismo apartado). El acuse sale por la capa de interop de la costura y el anfitrión lo anota; el tramo sin código vuelve con `codigo: null`:

```text
== 4 · tocar un tramo: el acuse sale por la capa de interop de la costura
  TramoActivado [{"tipo":"tramo-activado","version":1,"id":"3f1c2a10-0000-4000-8000-000000000020","codigo":"RN99990020","momento":"2026-12-09T16:34:20.446Z"}]
  TramoActivado [{"tipo":"tramo-activado","version":1,"id":"3f1c2a10-0000-4000-8000-000000000050","codigo":null,"momento":"2026-12-09T16:34:20.464Z"}]
```

En el panel, ese acuse llega a C# por el método `[JSInvokable]` de la costura ([T-N4.10.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-10-2)); aquí lo recibe un doble del anfitrión. El momento va en UTC, la hora del contenedor.

**Lo que no se corrió.** La baja dentro de este ejemplo: sus datos ya son la capa sin la baja, tomada de EJ-N9.5. Dar de baja un tramo en el panel y verlo desaparecer del mapa es EJ-N9.I.

#### 5. Preguntas guía

- ¿Cómo oculto los bacheos sin pedir otra vez los datos, y qué medida de la corrida lo prueba?
  *Pista:* parte 2, primera pregunta, y el paso 2 de la parte 4: «pedidos al anfitrión durante el cambio».
- Un compañero cambia la opción `filter` de la capa al apretar un botón, y los bacheos no desaparecen. ¿Por qué?
  *Pista:* parte 2, segunda pregunta, la nota de la referencia de Leaflet.
- ¿Por qué una baja no aparece en el mapa?
  *Pista:* parte 2, tercera pregunta, y [T-N9.3.3](#t-n9-3-3).
- ¿Para qué versión de Leaflet está escrita la página que leo, y cómo lo compruebo?
  *Pista:* parte 2, el «qué no es» de la segunda pregunta; la primera línea de la referencia de la 1.9.4, en [T-N9.4.1](#t-n9-4-1), parte 2.
- ¿Qué tiene que traer cada elemento de la capa para que el filtro funcione?
  *Pista:* `esDelTipo` en `capa.ts`, y la propiedad `tipo` en [T-N9.4.7](#t-n9-4-7).
- ¿Cuándo no aplica? Cuando hay un solo tipo de elemento, o tantos datos que no conviene mandarlos todos al navegador: entonces el filtro va en la API. En la etapa base del caso no pasa: dos tipos y pocos tramos por zona.
  *Pista:* parte 2, el «qué no es» de la primera pregunta.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Un botón propio que vuelve a pedir `/capa?tipo=…` | El control de capas de serie, con una capa por tipo sobre los mismos datos |
| Una sola capa y cambiar `filter` al vuelo | Dos capas con su filtro fijo |
| El mapa recibe la tabla y esconde las bajas | El mapa recibe la capa publicada |
| Los bacheos con un ícono de imagen que se baja de otro servidor | `circleMarker`: un trazo, sin pedidos |
| El control se prueba a mano | La corrida cuenta trazos y pedidos antes y después del cambio |

**Antipatrones.** Copiar el código de la página de la 2.0 beta en un proyecto con la 1.9.4. Mandar al navegador datos que no tiene que ver. Esconder en el cliente lo que la base ya sabe excluir.

**Puntos clave.**
- Una capa por tipo, sobre los mismos datos.
- Ocultar es sacar la capa: no se pide nada.
- El filtro de Leaflet 1.9.4 se aplica al agregar los datos.
- La baja no llega al mapa porque la capa es la publicada.

#### 7. Anexo

La configuración del control, comentada:

| Opción en `mapa.ts` | Pregunta que la completa | En EJ-N9.6 |
| --- | --- | --- |
| `filter` de cada capa | ¿Qué elementos entran en esta capa? | `esDelTipo("tramo")` o `esDelTipo("bacheo")` |
| `style` | ¿Cómo se pinta cada línea? | `estiloDe` ([T-N9.4.4](#t-n9-4-4)) |
| `pointToLayer` | ¿Cómo se dibuja un punto? | `circleMarker`, radio 7 |
| `onEachFeature` | ¿Qué pasa al tocar un elemento? | El tramo manda su acuse; el bacheo, nada |
| capas superpuestas de `control.layers` | ¿Qué nombre ve el usuario en cada casilla? | «Tramos», «Bacheos» |
| `collapsed` | ¿El control se ve siempre o se abre al pasar el puntero? | `false`: siempre a la vista |

**Lista de verificación.**
- [ ] Cada tipo de elemento tiene su capa, con su casilla en el control.
- [ ] Ocultar y mostrar un tipo no hace ningún pedido.
- [ ] El mapa usa la capa publicada; ninguna baja llega al navegador.
- [ ] El código está escrito contra la versión fijada de Leaflet.

**Fuentes.** La referencia de Leaflet, *GeoJSON* (opciones `filter`, `style`, `pointToLayer` y `onEachFeature`) y *Control.Layers* (opción `collapsed`); Leaflet, *Documentation* sin versión, [leafletjs.com/reference.html](https://leafletjs.com/reference.html), y *Using GeoJSON with Leaflet*, [leafletjs.com/examples/geojson/](https://leafletjs.com/examples/geojson/), sólo para mostrar que documentan la 2.0; consultadas el 2026-12-09. Repositorio de guías: `Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/` (`mapa-capa/src/capa.ts`, `mapa-capa/src/pruebas/capa.test.ts`, `capturas/3-sin-bacheos.png`, `SALIDA.md`, apartados 2 y 3), corrida del 2026-12-09; `Ejemplos/Complementos/Mapas/EJ-N9.5-Capa-Publicada/SALIDA.md`, paso 4. Plan de Trabajo de la PPS, Anexo B, cláusulas 3 y 7; Anexo C.

<a id="t-n9-4-4"></a>
### T-N9.4.4 Coloreo por un dato

Marca PPS: opcional (Etapa 2) · Escenarios: E1 · Ejemplos: EJ-N9.6 (AC; ver [T-N9.4.1](#t-n9-4-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A reconocer que pintar los tramos según un dato es una función de estilo sobre una propiedad de la capa, y a separar lo que pide la etapa base (ver los tramos y ocultar un tipo) de lo que el Plan deja para la Etapa 2 (colorear por índice de estado, tránsito y prioridad).

**Qué se necesita.** La capa de [T-N9.4.7](#t-n9-4-7) y la función `estiloDe` de [T-N9.4.2](#t-n9-4-2).

El Plan de Trabajo es explícito con la etapa: Leaflet «admite colorear los tramos según un dato, que la Etapa 2 necesita» (§2.4), y lo que pidió el organismo es «en la Etapa 2, el coloreado por índice de estado, tránsito y prioridad» (Anexo A.4, punto 5). En la etapa base no hay que construirlo, y por eso la sección es opcional. Pero el mecanismo ya está en EJ-N9.6: los tramos se pintan según su superficie, el único dato del tramo que la capa trae hoy, y el incompleto va punteado. Esta sección muestra ese mecanismo y qué cambiaría si mañana el dato fuera otro.

#### 2. Definición

**¿Puedo pintar los tramos según su estado en la etapa base?**

**Respuesta: el mecanismo sí, con la opción de estilo de Leaflet; el coloreo por estado, no, porque es de la Etapa 2 y el dato todavía no existe en la capa.**

Resuelve una tentación de alcance: construir antes de tiempo lo que el Plan ubica en otra etapa. La referencia de Leaflet describe la opción `style` como «A Function defining the Path options for styling GeoJSON lines and polygons, called internally when data is added»: una función que recibe cada elemento y devuelve su color, su grosor y su trazo. En EJ-N9.6, `estiloDe` pinta el tramo pavimentado de gris oscuro (`#37474f`), el no pavimentado de marrón (`#8d6e63`) y el incompleto punteado (`dashArray: "6 6"`); la batería lo comprueba (parte 4). El dato del estado, en cambio, no está: en el diccionario del caso (`Caso-De-Estudio.md`, buscado con «estado» e «índice»), el tramo no trae un índice de estado; el único dato llamado estado es el del bacheo, un catálogo de dos valores, `Detectado` y `Arreglado` (el diccionario y el catálogo de estado del bacheo). La columna «Estado del código» de las historias no es un dato: dice qué ejemplo lo construye. **Qué no es:** el control de tipos ([T-N9.4.2](#t-n9-4-2)). El control decide qué capas se ven; el estilo decide cómo se pinta lo que se ve. Uno es de la etapa base (Bloque 2); el otro, de la Etapa 2.

**¿Qué hay que cambiar para colorear por otro dato?**

**Respuesta: dos cosas, en dos lugares: que la capa traiga el dato como propiedad, y que la función de estilo lo lea; ni las páginas ni el control cambian.**

Resuelve que la Etapa 2 no se vuelva una reescritura del mapa. El dato tiene que viajar en las propiedades de cada elemento, como hoy viaja `superficie` (lo escribe `CapaGeoJson.cs`, [T-N9.4.7](#t-n9-4-7)); y `estiloDe` tiene que traducirlo a un color. Si el color tiene que cambiar sin volver a recibir la capa (por ejemplo, al elegir otro dato en una lista), la referencia de Leaflet 1.9.4 ofrece `setStyle`, que «Changes styles of GeoJSON vector layers with the given style function». En EJ-N9.6 no se usa: la vista llega entera en cada `render` y el estilo se aplica al agregarla. **Qué no es:** un cambio de librería. Colorear por un dato está dentro de lo que Leaflet ya hace; cuándo convendría cambiar de librería es otra pregunta ([T-N9.4.5](#t-n9-4-5)).

Términos de apoyo: **estilo** (las opciones de trazo de una línea o un punto: color, grosor, trazo punteado); **Etapa 2** (la etapa del horizonte del Plan posterior a la base, donde entra el coloreo por índice).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E1 | Quien consulta distingue de un vistazo el tramo pavimentado del que no lo es, y el incompleto | C4: la superficie es el único dato del tramo que hoy cambia el dibujo. C5: el incompleto, punteado |
| E2 | El bacheo tiene su propio estilo (rojo, más fino) | Si el bacheo tuviera estado de catálogo, colorearlo por él sería la misma técnica; no se construyó |
| E3, E4 | No aplica: el estilo no cambia la edición en QGIS ni el levantado desde cero | — |
| E5, E6 | No aplica: [U-N9.5](#u-n9-5) | — |
| E7 | Al planificar, el coloreo por índice no es una tarea de la etapa base; se anota para la Etapa 2 con el dato que lo alimenta | C3: fuera de los Bloques 1 y 2 |

#### 4. Ejemplos concretos

**EJ-N9.6 (AC; ver [T-N9.4.1](#t-n9-4-1)).** De este ejemplo, la sección usa `estiloDe` (en `capa.ts`, entero en [T-N9.4.2](#t-n9-4-2)) y la prueba del estilo. No hay archivo nuevo que escribir.

La función, tal como está en `capa.ts`:

```typescript
/** El estilo de Leaflet: el tramo se pinta por su superficie, y punteado si está incompleto; el bacheo, en rojo. */
export function estiloDe(elemento: Elemento): Estilo {
  const p = elemento.properties;
  if (p.tipo === "bacheo") return { color: "#c62828", weight: 2, className: "capa-bacheo" };
  const color = p.superficie === "pavimentada" ? "#37474f" : "#8d6e63";
  return p.incompleto
    ? { color, weight: 5, dashArray: "6 6", className: "capa-tramo" }
    : { color, weight: 5, className: "capa-tramo" };
}
```

**Lo que dio la prueba del estilo** (`SALIDA.md`, apartado 2; `npm test` en `mapa-capa/`). La prueba imprime el estilo que recibe cada elemento:

```text
# [
#  {
#   "id": "3f1c2a10-0000-4000-8000-000000000020",
#   "color": "\#37474f",
#   "weight": 5,
#   "className": "capa-tramo"
#  },
#  {
#   "id": "3f1c2a10-0000-4000-8000-000000000030",
#   "color": "\#8d6e63",
#   "weight": 5,
#   "className": "capa-tramo"
#  },
#  {
#   "id": "3f1c2a10-0000-4000-8000-000000000050",
#   "color": "\#8d6e63",
#   "weight": 5,
#   "dashArray": "6 6",
#   "className": "capa-tramo"
#  },
#  {
#   "id": "b0000000-0000-4000-8000-000000000001",
#   "color": "\#c62828",
#   "weight": 2,
#   "className": "capa-bacheo"
#  },
#  {
#   "id": "b0000000-0000-4000-8000-000000000002",
#   "color": "\#c62828",
#   "weight": 2,
#   "className": "capa-bacheo"
#  }
# ]
ok 3 - el estilo pinta por superficie, puntea el incompleto y distingue el bacheo
```

Se lee así: el primer tramo es pavimentado (gris oscuro), el segundo no (marrón), el tercero no tiene código y va punteado, y los dos bacheos van en rojo, con trazo de 2. La barra antes de `#` la agrega el informe de pruebas de Node al escribir el comentario, y no es parte del color. `capturas/2-fondo-cortado.png` lo muestra: la primera línea oscura, las otras marrones, la última punteada.

**Lo que no se construyó.** El coloreo por índice de estado, tránsito y prioridad: el dato no existe en la capa del caso. Cómo se vería es ILUSTRATIVO: una propiedad `indiceDeEstado` en `CapaGeoJson.cs`, una rama en `estiloDe` que la traduce a una escala de colores, y la misma prueba con el nuevo dato.

#### 5. Preguntas guía

- ¿Qué datos pide el organismo para colorear, y en qué etapa?
  *Pista:* parte 1, las dos citas del Plan.
- ¿Qué ofrece la referencia de Leaflet para colorear según un dato, al agregar la capa y después?
  *Pista:* parte 2, `style` en la primera pregunta y `setStyle` en el segundo.
- Mañana la capa trae el índice de estado. ¿Qué dos archivos cambiás, y cuál no tocás?
  *Pista:* parte 2, segunda pregunta; `CapaGeoJson.cs` en [T-N9.4.7](#t-n9-4-7).
- ¿Por qué el tramo incompleto va punteado y no oculto?
  *Pista:* la fila E1 de la parte 3, y la capa publicada que lo trae, en [T-N9.3.3](#t-n9-3-3).
- ¿Cuándo no aplica? En la etapa base del caso, salvo como mecanismo: el coloreo por índice es de la Etapa 2, y sin el dato no hay qué colorear.
  *Pista:* parte 2, primera pregunta.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| El color se elige en la página que usa el mapa | El color lo decide una función de estilo, junto a la capa |
| Un índice de estado inventado para «mostrar el coloreo» como si fuera del caso | El coloreo por índice queda para la Etapa 2, y el ejemplo usa la superficie, que sí existe |
| Colores sin leyenda ni prueba | Una prueba que dice qué estilo recibe cada elemento |
| El incompleto se esconde | El incompleto se ve, punteado |

**Antipatrones.** Adelantar la Etapa 2 dentro de un Bloque. Codificar el color en el dato de la base. Elegir colores que sólo se distinguen con buena vista y sin otra marca (el trazo punteado del incompleto es una segunda marca).

**Puntos clave.**
- El coloreo es una función de estilo sobre una propiedad.
- En la etapa base, el mecanismo; en la Etapa 2, el índice.
- Para otro dato: la capa lo trae, el estilo lo lee.

#### 7. Anexo

La función de estilo, comentada:

| Parte de `estiloDe` | Pregunta que la completa | En EJ-N9.6 |
| --- | --- | --- |
| La rama por tipo | ¿Cómo se distingue un tipo de otro, además de la casilla? | El bacheo, rojo y fino |
| El color del tramo | ¿Qué dato del tramo cambia su color, y de qué etapa es? | La superficie (etapa base); el índice, Etapa 2 |
| `dashArray` | ¿Qué estado del dato se marca con el trazo? | Incompleto, punteado |
| `className` | ¿Con qué nombre lo encuentra una prueba en la página? | `capa-tramo`, `capa-bacheo` |

**Lista de verificación.**
- [ ] El dato que colorea viaja en las propiedades de la capa.
- [ ] Una prueba dice qué estilo recibe cada elemento.
- [ ] Lo que es de la Etapa 2 no se presenta como de la etapa base.

**Fuentes.** La referencia de Leaflet, *GeoJSON* (opción `style`; método `setStyle`), consultada el 2026-12-09. Repositorio de guías: `Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/` (`mapa-capa/src/capa.ts`, `SALIDA.md`, apartado 2), corrida del 2026-12-09; `01-Marco-De-Referencia/Caso-De-Estudio.md`. Plan de Trabajo de la PPS, §2.4 y Anexo A.4, punto 5.

<a id="t-n9-4-3"></a>
### T-N9.4.3 Mapa como componente aislado

Marca PPS: esencial (parte conceptual) · complementario (práctica) · Escenarios: E1 · Ejemplos: EJ-N9.7 (AC)

#### 1. Resumen ejecutivo

**Qué se aprende.** A dejar el mapa detrás de un solo componente que las páginas usan sin saber qué librería dibuja, de modo que cambiar Leaflet por otra cosa sea escribir un adaptador y cambiar una línea de registro; y a comprobar, con una prueba, que ninguna página se saltó el componente.

**Qué se necesita.** La regla de dependencia, el puerto y el adaptador de [U-N1.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-3); un componente de Blazor con parámetros; el SDK de .NET 10.0.403.

El Plan de Trabajo pone el mapa «aislado en un único componente, de modo que cambiar el fondo o la librería —por ejemplo, a MapLibre GL JS [53]— no afecta al resto» (§2.4). Es la regla de dependencia de la guía 1 aplicada a la interfaz: las páginas dependen de lo que necesitan (un mapa que muestre una capa), no de cómo se dibuja. EJ-N9.7 lo construye con dos adaptadores, uno con Leaflet, por la costura de la guía 1, y otro sin JavaScript, una tabla, y muestra que la misma página funciona con los dos. Con Leaflet, la prueba sólo registra las llamadas: bUnit hace de JavaScript y no se dibuja nada; el dibujo es EJ-N9.6, y en el panel integrado, EJ-N9.I. La falla provocada es una página que llama a Leaflet directo: la prueba de arquitectura la encuentra. Esta sección dice **cómo** se cambia; **cuándo** conviene cambiar es de [T-N9.4.5](#t-n9-4-5).

#### 2. Definición

**¿Qué toco si mañana se cambia Leaflet por MapLibre?**

**Respuesta: un adaptador nuevo y la línea que lo registra; ninguna página.**

Resuelve que un cambio de librería, que el Plan prevé como posible, no se convierta en revisar cada pantalla del panel. En EJ-N9.7 la página `/tramos` usa `<MapaDeTramos Capa="capa" />` y nada más; con `AddMapa<MapaLeaflet>()` dibuja con Leaflet, y con `AddMapa<MapaEnTabla>()`, la misma página da una tabla. Entre las dos primeras pruebas la página no cambió: es el mismo tipo, `PaginaDeTramos` (parte 4). Lo mismo vale para el fondo: el Plan pide poder cambiarlo «sin cambiar el resto del sistema» (Anexo G), y en EJ-N9.6 el fondo ya llega desde afuera ([T-N9.4.1](#t-n9-4-1)). **Qué no es:** cambiar en todas las páginas. Sin aislamiento, cada página que llame a la librería es un lugar más que tocar; la falla provocada lo muestra con una sola página. Tampoco es el adaptador de MapLibre: no se construyó, y su código queda SIN VERIFICAR.

**¿Cómo dibuja una página un mapa sin saber quién lo dibuja?**

**Respuesta: pide un componente por su puerto, y el componente que esté registrado se pinta con la capa como parámetro.**

Resuelve el «quién dibuja» sin que la página lo nombre. En [U-N1.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-3) el puerto es una interfaz que la capa interna define y un adaptador de afuera implementa; aquí, un adaptador de mapa tiene que pintar algo, así que el puerto dice **qué componente** dibuja: `IProveedorDeMapa` tiene una sola propiedad, `Componente`, y `AddMapa<T>()` la registra en el contenedor de dependencias. `MapaDeTramos` pide ese puerto y pinta el componente con `DynamicComponent`, el componente de Blazor que pinta otro componente elegido al correr, con un diccionario de parámetros; cada adaptador tiene el mismo parámetro, `Capa`. La capa del panel lleva los puntos con nombre, `Latitud` y `Longitud`: el orden de GeoJSON lo resuelve el adaptador, no la página. **Qué no es:** un servicio que la página llama para dibujar (`mapa.Dibujar(capa)`). Eso obligaría a la página a darle un lugar en la pantalla y a saber cuándo hacerlo, que es justamente lo que depende de la librería.

**¿Cómo se comprueba que ninguna página se saltó el componente?**

**Respuesta: con una prueba de arquitectura que lee el texto de las páginas y falla si alguna nombra la librería, el JavaScript o los adaptadores; es un aviso, no una garantía.**

Resuelve que la regla no dependa sólo de la memoria de quien revisa. En EJ-N9.7, `Ninguna_pagina_nombra_la_libreria_ni_llama_a_JavaScript` busca `IJSRuntime`, `leaflet`, `maplibre`, `_content/` y `Adaptadores` en cada `.razor` de `Paginas/`; con la página de la falla, nombra sus dos líneas (parte 4). **Qué no es:** una garantía. La prueba mira el texto: una página que usara JavaScript a través de otro servicio, con otro nombre, la pasaría. Por eso la regla se enseña también con la revisión de código, y la prueba avisa lo más común.

Términos de apoyo: **componente aislado** (el único lugar del panel que conoce la librería del mapa); **`DynamicComponent`**; **bUnit** (una biblioteca para probar componentes de Blazor sin navegador; hace de JavaScript y registra las llamadas); **modo estricto de bUnit** (toda llamada a JavaScript que la prueba no preparó la hace fallar); **prueba de arquitectura** (una prueba sobre la forma del código, no sobre su resultado).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E1 | Quien consulta ve el mapa en la página de tramos; la página no cambia si cambia la librería | C3: Bloque 1 |
| E2 | El mapa de bacheos, si se agrega, usa el mismo componente | — |
| E3 | No aplica: QGIS no usa el componente del panel | — |
| E4 | No aplica: aislar no cambia lo que se levanta | — |
| E5, E6 | No aplica en el panel. En la app del teléfono, el mapa también va aislado, en el contenido ([U-N9.5](#u-n9-5)) | C2 |
| E7 | Al planificar, «cambiar de librería» se estima como un adaptador y una línea, si el aislamiento existe | — |

En C1, con el método tradicional, «ninguna página usa la librería fuera del componente» es un criterio de revisión; con SDD, va a la especificación como restricción, y la prueba de arquitectura es su verificación automática.

#### 4. Ejemplos concretos

**EJ-N9.7 (AC).** Demuestra la regla de dependencia en la interfaz: una página que usa un solo componente, `MapaDeTramos`, y dos adaptadores, uno con Leaflet, por la costura de la guía 1, y otro sin JavaScript, que dibuja una tabla. Falla provocada: una página que llama a Leaflet sin pasar por el componente. Precondiciones: el SDK de .NET 10.0.403 con el `global.json` y el `Directory.Packages.props` de la raíz del repositorio; no hace falta navegador, Node ni base, porque bUnit hace de JavaScript. No se funde con EJ-N9.6: allí está el mapa con su capa; aquí, el aislamiento. Resultado esperado: 3 de 3 pruebas; con la falla, la prueba de arquitectura nombra las dos líneas de la página. Dónde: `Ejemplos/Complementos/Mapas/EJ-N9.7-Mapa-Aislado/` del repositorio de guías (`README.md`, `src/EJ-N9.7.Panel/`, `tests/EJ-N9.7.Panel.Tests/`, `fallas/` y `SALIDA.md`; revisión `372f648`), corrida del 2026-12-09 en el contenedor del SDK de EJ-N9.6, con `bunit` 2.15.2, NUnit 4.3.2, `Microsoft.NET.Test.Sdk` 17.14.0 y `NUnit3TestAdapter` 5.0.0.

**Cómo se corre.** Desde la carpeta del ejemplo, en el contenedor del SDK ([T-N9.4.1](#t-n9-4-1), con `-w /repo/Ejemplos/Complementos/Mapas/EJ-N9.7-Mapa-Aislado`):

```bash
dotnet test EJ-N9.7-Mapa-Aislado.slnx
# la falla provocada
cp fallas/TramosConLeafletDirecto.razor src/EJ-N9.7.Panel/Paginas/
dotnet test EJ-N9.7-Mapa-Aislado.slnx --filter Ninguna_pagina
rm src/EJ-N9.7.Panel/Paginas/TramosConLeafletDirecto.razor
```

**`src/EJ-N9.7.Panel/EJ-N9.7.Panel.csproj`** (el archivo entero): una biblioteca Razor que usa sólo el framework de ASP.NET Core:

```xml
<Project Sdk="Microsoft.NET.Sdk.Razor">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>Tramos.Panel</RootNamespace>
    <AssemblyName>Tramos.Panel</AssemblyName>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

  <ItemGroup>
    <FrameworkReference Include="Microsoft.AspNetCore.App" />
  </ItemGroup>

</Project>
```

**`src/EJ-N9.7.Panel/_Imports.razor`** (el archivo entero):

```razor
@using Microsoft.AspNetCore.Components
@using Microsoft.AspNetCore.Components.Web
@using Tramos.Panel.Mapa
```

**`src/EJ-N9.7.Panel/Mapa/CapaParaElMapa.cs`** (el archivo entero), lo que necesita cualquier mapa:

```csharp
namespace Tramos.Panel.Mapa;

/// <summary>Un punto del dibujo. Va en latitud y longitud, con nombre: no hay orden que confundir.</summary>
public sealed record PuntoDelMapa(double Latitud, double Longitud);

/// <summary>Un tramo, como lo necesita cualquier mapa: no sabe qué librería lo dibuja.</summary>
public sealed record TramoDelMapa(Guid Id, string? Codigo, IReadOnlyList<PuntoDelMapa> Puntos);

/// <summary>Lo que la página le da al mapa: la capa publicada, ya traída de la API.</summary>
public sealed record CapaParaElMapa(IReadOnlyList<TramoDelMapa> Tramos);
```

**`src/EJ-N9.7.Panel/Mapa/IProveedorDeMapa.cs`** (el archivo entero), el puerto y su registro:

```csharp
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Tramos.Panel.Mapa;

/// <summary>
/// El puerto del mapa: dice qué componente dibuja. Las páginas usan siempre MapaDeTramos, que pide este puerto;
/// cada adaptador es un componente con un parámetro Capa. Cambiar de librería es cambiar el registro, no las páginas.
/// </summary>
public interface IProveedorDeMapa
{
    Type Componente { get; }
}

public sealed class ProveedorDeMapa<TComponente> : IProveedorDeMapa where TComponente : IComponent
{
    public Type Componente => typeof(TComponente);
}

public static class RegistroDelMapa
{
    /// <summary>En Program.cs: builder.Services.AddMapa&lt;MapaLeaflet&gt;(); es la única línea que nombra al adaptador.</summary>
    public static IServiceCollection AddMapa<TComponente>(this IServiceCollection servicios) where TComponente : IComponent =>
        servicios.AddSingleton<IProveedorDeMapa, ProveedorDeMapa<TComponente>>();
}
```

**`src/EJ-N9.7.Panel/Mapa/MapaDeTramos.razor`** (el archivo entero), el único mapa que conocen las páginas:

```razor
@inject IProveedorDeMapa Proveedor

@* El único mapa que conocen las páginas. No dibuja: le pasa la capa al adaptador registrado. *@
<DynamicComponent Type="Proveedor.Componente" Parameters="parametros" />

@code {
    [Parameter, EditorRequired] public CapaParaElMapa Capa { get; set; } = default!;

    private Dictionary<string, object?> parametros = new();

    protected override void OnParametersSet() => parametros = new() { ["Capa"] = Capa };
}
```

**`src/EJ-N9.7.Panel/Adaptadores/MapaLeaflet.razor`** (el archivo entero), el adaptador de Leaflet. Usa la costura de la guía 1 por su ruta pública, `./_content/Tramos.Mapa/js/main.js`, y la forma de su contrato: la vista con versión 1 y los tramos con puntos. El ciclo (`import` en `OnAfterRenderAsync`, `JSDisconnectedException` en `DisposeAsync`) es el de la costura, y se explica allí ([T-N4.10.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-10-2)):

```razor
@namespace Tramos.Panel.Adaptadores
@implements IAsyncDisposable
@using System.Text.Json
@using Microsoft.JSInterop
@inject IJSRuntime JS

@* El adaptador de Leaflet: usa la costura del mapa (EJ-N4.21), el módulo main.js de la biblioteca Tramos.Mapa.
   Es el único archivo del panel que sabe que hay JavaScript y una librería de mapas. *@
<div @ref="contenedor" class="mapa-leaflet" role="region" aria-label="Mapa de tramos"></div>

@code {
    private const string RutaDelModulo = "./_content/Tramos.Mapa/js/main.js";

    // La vista con la forma del contrato de la costura (versión 1): el adaptador traduce la capa a esa forma.
    public sealed record PuntoDto(double Latitud, double Longitud);
    public sealed record TramoEnMapaDto(Guid Id, string? Codigo, IReadOnlyList<PuntoDto> Puntos);
    public sealed record VistaDto(int Version, IReadOnlyList<TramoEnMapaDto> Tramos);

    private ElementReference contenedor;
    private IJSObjectReference? modulo;
    private DotNetObjectReference<MapaLeaflet>? referencia;

    [Parameter, EditorRequired] public CapaParaElMapa Capa { get; set; } = default!;

    protected override async Task OnAfterRenderAsync(bool primeraVez)
    {
        if (!primeraVez) return;
        modulo = await JS.InvokeAsync<IJSObjectReference>("import", RutaDelModulo);
        referencia = DotNetObjectReference.Create(this);
        await modulo.InvokeVoidAsync("montar", contenedor, referencia);
        var vista = new VistaDto(1, Capa.Tramos
            .Select(t => new TramoEnMapaDto(t.Id, t.Codigo, t.Puntos.Select(p => new PuntoDto(p.Latitud, p.Longitud)).ToList()))
            .ToList());
        await modulo.InvokeVoidAsync("render", contenedor, vista);
    }

    [JSInvokable("TramoActivado")]
    public Task RecibirAcuse(JsonElement acuse) => Task.CompletedTask;

    public async ValueTask DisposeAsync()
    {
        try
        {
            if (modulo is not null)
            {
                await modulo.InvokeVoidAsync("destruir", contenedor);
                await modulo.DisposeAsync();
            }
        }
        catch (JSDisconnectedException)
        {
            // El circuito ya se cerró: no hay navegador al que avisarle.
        }
        referencia?.Dispose();
    }
}
```

**`src/EJ-N9.7.Panel/Adaptadores/MapaEnTabla.razor`** (el archivo entero), el otro adaptador, sin JavaScript:

```razor
@namespace Tramos.Panel.Adaptadores

@* Otro adaptador, sin JavaScript: la misma capa como tabla. Ocupa el lugar del mapa sin que la página cambie.
   Un adaptador de MapLibre GL JS ocuparía el mismo lugar; no se construyó. *@
<table class="mapa-en-tabla">
    <thead><tr><th>Tramo</th><th>Puntos</th><th>Desde (lat, lon)</th></tr></thead>
    <tbody>
        @foreach (var t in Capa.Tramos)
        {
            <tr>
                <td>@(t.Codigo ?? "(sin código)")</td>
                <td>@t.Puntos.Count</td>
                <td>@(t.Puntos.Count > 0 ? $"{t.Puntos[0].Latitud}, {t.Puntos[0].Longitud}" : "")</td>
            </tr>
        }
    </tbody>
</table>

@code {
    [Parameter, EditorRequired] public CapaParaElMapa Capa { get; set; } = default!;
}
```

**`src/EJ-N9.7.Panel/Paginas/PaginaDeTramos.razor`** (el archivo entero), la página. La capa es ILUSTRATIVA: en el panel la trae el endpoint de sólo lectura ([U-N3.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-1)):

```razor
@page "/tramos"

@* La página no sabe qué librería dibuja: usa MapaDeTramos y nada más. *@
<h1>Tramos relevados</h1>
<MapaDeTramos Capa="capa" />

@code {
    // ILUSTRATIVO: en el panel, la capa la trae el endpoint de sólo lectura (guía 1, U-N3.1).
    private readonly CapaParaElMapa capa = new(
    [
        new(Guid.Parse("3f1c2a10-0000-4000-8000-000000000020"), "RN99990020",
            [new(-34.6, -58.4), new(-34.62, -58.35)]),
        new(Guid.Parse("3f1c2a10-0000-4000-8000-000000000030"), "RN99990030",
            [new(-34.62, -58.35), new(-34.635, -58.32), new(-34.65, -58.3)]),
        new(Guid.Parse("3f1c2a10-0000-4000-8000-000000000050"), null,
            [new(-34.65, -58.3), new(-34.67, -58.27)]),
    ]);
}
```

En el `Program.cs` del panel, una de estas dos líneas elige el adaptador; el ejemplo no tiene `Program.cs` propio, y las pruebas registran el adaptador del mismo modo:

```csharp
builder.Services.AddMapa<MapaLeaflet>();   // el mapa con Leaflet
builder.Services.AddMapa<MapaEnTabla>();   // la tabla, sin JavaScript
```

**`tests/EJ-N9.7.Panel.Tests/MapaAisladoTests.cs`** (el archivo entero). Las dos primeras pruebas pintan la misma página con cada adaptador; la tercera es la de arquitectura. El proyecto de pruebas referencia `bunit`, NUnit, su adaptador y `Microsoft.NET.Test.Sdk`, sin versión:

```csharp
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Bunit;
using NUnit.Framework;
using Tramos.Panel.Adaptadores;
using Tramos.Panel.Mapa;
using Tramos.Panel.Paginas;

namespace Tramos.Panel.Tests;

/// <summary>
/// La misma página con dos adaptadores, sin tocarla: sólo cambia el registro. bUnit pinta la página y hace de
/// JavaScript en modo estricto: una llamada que no se preparó hace fallar la prueba.
/// </summary>
public class MapaAisladoTests
{
    private const string ModuloDeLaCostura = "./_content/Tramos.Mapa/js/main.js";

    [Test]
    public void Con_Leaflet_la_pagina_importa_la_costura_y_le_manda_la_capa()
    {
        using var contexto = new BunitContext();
        contexto.Services.AddMapa<MapaLeaflet>();
        contexto.JSInterop.Mode = JSRuntimeMode.Strict;
        var modulo = contexto.JSInterop.SetupModule(ModuloDeLaCostura);
        modulo.SetupVoid("montar", _ => true).SetVoidResult();
        modulo.SetupVoid("render", _ => true).SetVoidResult();
        modulo.SetupVoid("destruir", _ => true).SetVoidResult();

        contexto.Render<PaginaDeTramos>();

        var render = modulo.VerifyInvoke("render");
        var vista = (MapaLeaflet.VistaDto)render.Arguments[1]!;
        foreach (var i in contexto.JSInterop.Invocations) NUnit.Framework.TestContext.Out.WriteLine($"  JS ← {i.Identifier}");
        foreach (var i in modulo.Invocations) NUnit.Framework.TestContext.Out.WriteLine($"  módulo ← {i.Identifier}");
        Assert.That(vista.Version, Is.EqualTo(1));
        Assert.That(vista.Tramos.Select(t => t.Codigo), Is.EqualTo(new[] { "RN99990020", "RN99990030", null }));
    }

    [Test]
    public void Con_la_tabla_la_misma_pagina_no_llama_a_JavaScript()
    {
        using var contexto = new BunitContext();
        contexto.Services.AddMapa<MapaEnTabla>();
        contexto.JSInterop.Mode = JSRuntimeMode.Strict;

        var pagina = contexto.Render<PaginaDeTramos>();

        var filas = pagina.FindAll("table.mapa-en-tabla tbody tr");
        foreach (var f in filas) NUnit.Framework.TestContext.Out.WriteLine($"  fila: {f.TextContent.Trim().Replace("\n", " | ")}");
        Assert.That(filas, Has.Count.EqualTo(3));
        Assert.That(contexto.JSInterop.Invocations, Is.Empty);
    }

    [Test]
    public void Ninguna_pagina_nombra_la_libreria_ni_llama_a_JavaScript()
    {
        var prohibido = new Regex(@"IJSRuntime|leaflet|maplibre|_content/|Adaptadores", RegexOptions.IgnoreCase);
        var paginas = Directory.GetFiles(CarpetaDePaginas(), "*.razor", SearchOption.AllDirectories);
        var faltas = paginas
            .SelectMany(p => File.ReadLines(p).Select((linea, n) => (p, n: n + 1, linea)))
            .Where(x => prohibido.IsMatch(x.linea))
            .Select(x => $"{Path.GetFileName(x.p)}:{x.n}: {x.linea.Trim()}")
            .ToList();
        NUnit.Framework.TestContext.Out.WriteLine($"  páginas revisadas: {string.Join(", ", paginas.Select(Path.GetFileName))}");
        Assert.That(faltas, Is.Empty, "una página usa la librería sin pasar por MapaDeTramos");
    }

    // src/EJ-N9.7.Panel/Paginas/, a partir de la ruta de este archivo fuente.
    private static string CarpetaDePaginas([CallerFilePath] string aqui = "") =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(aqui)!, "..", "..", "src", "EJ-N9.7.Panel", "Paginas"));
}
```

**`fallas/TramosConLeafletDirecto.razor`** (el archivo entero), la página de la falla. No se compila en su carpeta: se copia a `Paginas/` para correrla.

```razor
@page "/tramos-directo"
@using Microsoft.JSInterop
@inject IJSRuntime JS

@* Falla provocada: una página que llama a la librería sin pasar por MapaDeTramos. Se copia a Paginas/ para correrla. *@
<div id="mapa-directo"></div>

@code {
    protected override async Task OnAfterRenderAsync(bool primeraVez)
    {
        if (primeraVez)
            await JS.InvokeVoidAsync("L.map", "mapa-directo"); // Leaflet, desde la página
    }
}
```

**Paso 1: las tres pruebas** (`SALIDA.md`). Lo que escribió cada una:

```text
  fila: RN99990020 |                 2 |                 -34.6, -58.4
  fila: RN99990030 |                 3 |                 -34.62, -58.35
  fila: (sin código) |                 2 |                 -34.65, -58.3

  JS ← import
  JS ← montar
  JS ← render
  módulo ← montar
  módulo ← render

  páginas revisadas: PaginaDeTramos.razor
...
Test Run Successful.
Total tests: 3
     Passed: 3
```

Se lee así. Con la tabla, la página dio tres filas, la del tramo sin código incluida, y en modo estricto no hubo ninguna llamada a JavaScript: «ninguna llamada» es una medida. Con Leaflet, la misma página importó el módulo de la costura, montó y le mandó la vista, con la versión 1 y los tres códigos (`RN99990020`, `RN99990030` y `null`). La prueba de arquitectura revisó la única página y no encontró nada.

**Paso 2: la falla provocada.** Con la página de Leaflet directo en `Paginas/`, la prueba de arquitectura falla y dice dónde:

```text
  Failed Ninguna_pagina_nombra_la_libreria_ni_llama_a_JavaScript [27 ms]
  Error Message:
     una página usa la librería sin pasar por MapaDeTramos
Assert.That(faltas, Is.Empty)
  Expected: <empty>
  But was:  < "TramosConLeafletDirecto.razor:3: @inject IJSRuntime JS", "TramosConLeafletDirecto.razor:12: await JS.InvokeVoidAsync("L.map", "mapa-directo"); // Leaflet, desde la página" >
...
  Standard Output Messages:
   páginas revisadas: TramosConLeafletDirecto.razor, PaginaDeTramos.razor
...
Failed!  - Failed:     1, Passed:     0, Skipped:     0, Total:     1, Duration: 27 ms - Tramos.Panel.Tests.dll (net10.0)
rc: 1
```

Después se borró la página y `ls src/EJ-N9.7.Panel/Paginas` mostró sólo `PaginaDeTramos.razor`.

**Lo que EJ-N9.7 no muestra.** No dibuja nada en un navegador: el mapa con Leaflet en un navegador es EJ-N9.6, y en el panel integrado, EJ-N9.I. El adaptador de Leaflet de EJ-N9.7 manda la vista de la costura (tramos con puntos), no la capa GeoJSON de EJ-N9.6; juntar las dos es del panel integrado, que tiene que servir el bundle de EJ-N9.6 junto a la capa de interop de la costura. Y el segundo adaptador es una tabla, no MapLibre GL JS: así la corrida no depende de una librería que no se probó.

#### 5. Preguntas guía

- ¿Qué tocás si mañana se cambia Leaflet por MapLibre, y cómo sabés que no tocaste ninguna página?
  *Pista:* parte 2, primera pregunta, y las dos primeras pruebas de la parte 4.
- ¿Qué más se puede cambiar sin tocar el resto, además de la librería?
  *Pista:* parte 2, primera pregunta, la cita del Anexo G; el fondo de [T-N9.4.1](#t-n9-4-1).
- ¿Por qué el puerto devuelve un tipo de componente y no un servicio con un método `Dibujar`?
  *Pista:* parte 2, el «qué no es» de la segunda pregunta.
- Una página usa JavaScript a través de un servicio llamado `Graficos`. ¿La prueba de arquitectura la atrapa? ¿Qué más hace falta?
  *Pista:* parte 2, tercera pregunta.
- ¿Por qué la capa del panel lleva `Latitud` y `Longitud` con nombre, y la de EJ-N9.6, una lista sin nombres?
  *Pista:* parte 2, segunda pregunta, y la segunda pregunta de [T-N9.4.7](#t-n9-4-7).
- ¿Cuándo no vale la pena aislar? Cuando el mapa aparece en un solo lugar y nadie prevé cambiar la librería: el componente igual existe, pero el puerto y el registro sobran. En el caso no pasa: el Plan prevé el cambio y pide el componente aislado.
  *Pista:* parte 1, la cita del Plan.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Cada página importa el módulo de Leaflet | Las páginas usan `MapaDeTramos`; sólo el adaptador conoce la librería |
| El adaptador se elige con un `if` en la página | Se elige con una línea de registro en `Program.cs` |
| La capa del panel con tipos de Leaflet (`LatLng`) | La capa del panel con tipos propios, sin librería |
| «Se puede cambiar» sin haberlo hecho nunca | Dos adaptadores reales, y la misma página con los dos |
| La regla vive sólo en una charla | Una prueba de arquitectura que avisa, más la revisión |

**Antipatrones.** Un componente «aislado» que expone en su parámetro un objeto de la librería. Llamar a `L.map` desde una página «sólo esta vez». Presentar como probado un adaptador que no se construyó.

**Puntos clave.**
- Las páginas dependen de un mapa, no de Leaflet.
- Cambiar de librería: un adaptador y una línea.
- La capa del panel no conoce la librería.
- La prueba de arquitectura avisa; no garantiza.

#### 7. Anexo

El componente aislado, comentado pieza por pieza:

| Pieza | Pregunta que la completa | En EJ-N9.7 |
| --- | --- | --- |
| La capa del panel | ¿Qué necesita cualquier mapa, sin nombrar una librería? | `CapaParaElMapa`, `TramoDelMapa`, `PuntoDelMapa` |
| El puerto | ¿Cómo sabe el panel qué componente dibuja? | `IProveedorDeMapa.Componente` |
| El registro | ¿Dónde está la única línea que nombra al adaptador? | `AddMapa<T>()` en `Program.cs` |
| El componente que usan las páginas | ¿Qué escribe una página para tener un mapa? | `<MapaDeTramos Capa="capa" />` |
| Cada adaptador | ¿Qué librería usa, y cómo traduce la capa a su forma? | `MapaLeaflet` (costura, vista versión 1), `MapaEnTabla` |
| La prueba de arquitectura | ¿Qué palabras no pueden aparecer en una página? | `IJSRuntime`, `leaflet`, `maplibre`, `_content/`, `Adaptadores` |

**Lista de verificación.**
- [ ] Ninguna página nombra la librería ni llama a JavaScript.
- [ ] El adaptador se elige con una sola línea de registro.
- [ ] Hay al menos dos adaptadores, y la misma página funciona con los dos (con el de JavaScript, lo que se comprueba son las llamadas; el dibujo, en un navegador).
- [ ] La capa del panel no usa tipos de la librería.
- [ ] La prueba de arquitectura corre con las demás, y se sabe qué no atrapa.

**Fuentes.** Repositorio de guías: `Ejemplos/Complementos/Mapas/EJ-N9.7-Mapa-Aislado/` (`src/EJ-N9.7.Panel/`, `tests/EJ-N9.7.Panel.Tests/MapaAisladoTests.cs`, `fallas/TramosConLeafletDirecto.razor`, `SALIDA.md`), corrida del 2026-12-09; `Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/` (la costura que usa el adaptador de Leaflet). Plan de Trabajo de la PPS, §2.4 y Anexo G.

<a id="t-n9-4-5"></a>
### T-N9.4.5 Leaflet frente a MapLibre

Marca PPS: esencial (parte conceptual) · Escenarios: E1, E7 · Ejemplos: EJ-N9.6 (AC; ver [T-N9.4.1](#t-n9-4-1)) y EJ-N9.7 (AC; ver [T-N9.4.3](#t-n9-4-3)), como evidencia de la sección A

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir la sección A del estudio de factibilidad: cómo cubre Leaflet, con el fondo de OSM, lo que pidió el organismo, y en qué caso convendría reemplazarlo por MapLibre GL JS, con la forma de un registro de decisión y con evidencia de corridas, no de opiniones.

**Qué se necesita.** El registro de decisión de la guía 1, [T-N1.7.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2), y su plantilla; de este capítulo, lo que muestran EJ-N9.6 y EJ-N9.7.

El Plan de Trabajo le pide a cada practicante, en la tarea 3, una sección del estudio de factibilidad «con la forma de un registro de decisión de arquitectura y en no más de dos horas»; la del perfil A es «A, el visualizador rápido» (Anexo A.4). Su pregunta está escrita en el Plan: «cómo cubre Leaflet, con OpenStreetMap de fondo, lo que pidió el organismo —el control para mostrar u ocultar tipos de elemento y, en la Etapa 2, el coloreado por índice de estado, tránsito y prioridad—, y en qué caso convendría reemplazarlo por MapLibre GL JS, de licencia BSD de tres cláusulas [53]» (Anexo A.4, punto 5). La sección se entrega en el informe preliminar del Encuentro 2, a las 32 horas. Lo que esta sección toma del resto del capítulo, en una línea cada uno: el control de tipos funciona sin pedir datos ([T-N9.4.2](#t-n9-4-2)); el coloreo por un dato es una función de estilo ([T-N9.4.4](#t-n9-4-4)); y el aislamiento hace que el cambio cueste un adaptador ([T-N9.4.3](#t-n9-4-3)).

#### 2. Definición

**¿En qué caso convendría cambiar Leaflet por MapLibre GL JS?**

**Respuesta: cuando lo que el organismo necesite del mapa deje de caber en lo que Leaflet hace bien (capas de datos en SVG sobre teselas de imagen) y pida lo que MapLibre trae de base (teselas vectoriales dibujadas con WebGL y un documento de estilo); mientras tanto, no.**

Resuelve que la sección A responda con un criterio y no con una preferencia. Lo que se sabe de cada una, por sus fuentes: la referencia de Leaflet 1.9.4 dice que «By default, all Paths are rendered in a SVG renderer», y en EJ-N9.6 los tramos y los bacheos son, en efecto, elementos `path` de SVG que la corrida contó uno por uno ([T-N9.4.1](#t-n9-4-1)); el fondo son teselas de imagen. La documentación de MapLibre GL JS la presenta así: «MapLibre GL JS is a TypeScript library that uses WebGL to render interactive maps from vector tiles in a browser», y «The map's appearance is controlled by a style document». Con eso, el criterio de este complemento: Leaflet alcanza mientras el mapa sea el «visualizador rápido» del Plan (pocas capas, un control de tipos, un coloreo por dato); MapLibre empieza a convenir si el fondo tiene que ser vectorial y con estilo propio, o si la cantidad de elementos vuelve lento el dibujo en SVG. Cuántos elementos son «demasiados» no se midió: SIN VERIFICAR, y es lo primero que la sección tendría que medir antes de recomendar el cambio. Las demás capacidades de MapLibre no se describen aquí: no se probaron. **Qué no es:** el componente aislado ([T-N9.4.3](#t-n9-4-3)). El aislamiento dice **cómo** se cambia, a un costo bajo; esta sección dice **cuándo** conviene. Tampoco es la construcción del cambio, que no está en el Plan.

**¿Qué licencia tiene cada una y qué exige el Plan?**

**Respuesta: las dos son de código abierto con licencias BSD (Leaflet, de dos cláusulas; MapLibre GL JS, de tres), y las dos cumplen lo que exige el Plan: código abierto «sin excepciones» también en la librería de mapa.**

Resuelve que la licencia no se use como argumento cuando no distingue. El Plan, en sus definiciones: «Código abierto | Sin excepciones: lenguaje, marco de trabajo y librería de mapa». El archivo de licencia de Leaflet se titula «BSD 2-Clause License»; el de MapLibre GL JS trae tres condiciones (conservar el aviso en el código, reproducirlo en la distribución binaria y no usar el nombre del proyecto para promocionar productos derivados), que es la forma de la BSD de tres cláusulas que nombra el Plan. **Qué no es:** la licencia de los datos del fondo. La condición de mostrar la atribución y la ODbL son de OSM y valen igual con cualquiera de las dos librerías ([T-N9.4.6](#t-n9-4-6)).

**¿Qué forma tiene la sección A, y qué la distingue de una opinión?**

**Respuesta: la de un registro de decisión: contexto con su ancla en el Plan, la decisión dicha de modo que se pueda comprobar, las alternativas con el motivo de cada descarte y las consecuencias; cada afirmación, con su corrida o su fuente.**

Resuelve que la sección sirva al organismo y a quien venga después. La forma es la del registro de decisión de la guía 1 ([T-N1.7.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2)), y su plantilla se comenta en la parte 7. Lo que la distingue de una opinión es la evidencia: en este capítulo hay corridas que sostienen la parte de Leaflet (el control sin pedidos, el mapa sin fondo, la atribución medida, el cambio de adaptador sin tocar la página) y una sola fuente abierta para la de MapLibre, su documentación. **Qué no es:** una comparación de características copiada de internet. Lo que no se probó va SIN VERIFICAR, y la sección dice qué faltaría para decidir.

Términos de apoyo: **teselas vectoriales** (el fondo enviado como datos, no como imágenes, que el navegador dibuja con un estilo); **WebGL** (la interfaz del navegador para dibujar con la placa de video); **SVG** (el formato de dibujo vectorial del navegador, con que Leaflet dibuja las líneas); **documento de estilo** (en MapLibre, el archivo que dice cómo se ve cada capa); **registro de decisión** o ADR ([T-N1.7.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E1 | La decisión fija con qué librería ve los tramos quien consulta | C3: la sección se escribe en la tarea 3, antes de los Bloques |
| E2 | El segundo tipo de elemento entra en el mismo control, con cualquiera de las dos | — |
| E3 | No aplica: QGIS no depende de la librería del panel | — |
| E4 | No aplica: la librería viaja en el bundle | — |
| E5, E6 | No aplica en el panel; la app del teléfono decide su mapa en [U-N9.5](#u-n9-5) | C2 |
| E7 | La sección A es parte del estudio de factibilidad, que alimenta el diseño y el plan de incrementos | Se entrega a las 32 horas, en el informe preliminar |

En C1 la diferencia está en lo que se hace con la decisión: con el método tradicional o con SDD, la sección A es un registro de decisión; con SDD, además, su decisión entra como restricción en la especificación del componente.

#### 4. Ejemplos concretos

Esta sección no tiene ejemplo propio: su artefacto es un documento, la sección A, y su evidencia son EJ-N9.6 ([T-N9.4.1](#t-n9-4-1)) y EJ-N9.7 ([T-N9.4.3](#t-n9-4-3)). Lo que sigue es un **borrador ILUSTRATIVO** de la sección A, escrito para mostrar la forma: no es una decisión del organismo ni de quien hizo el pedido, no tiene `SALIDA.md`, y sus cifras son las de las corridas de este capítulo.

```markdown
---
adr: A
titulo: El visualizador rápido: Leaflet con OpenStreetMap, aislado
estado: aceptada
fecha: 2026-12-09
---
<!-- borrador ILUSTRATIVO: no es una decisión del organismo -->

# Sección A · El visualizador rápido se hace con Leaflet 1.9.4, aislado en un componente

## Contexto
El organismo pidió un mapa web de consulta sobre OpenStreetMap, con un control para mostrar u ocultar
cada tipo de elemento (etapa base) y, en la Etapa 2, el coloreado por índice de estado, tránsito y
prioridad (Plan, Anexo A.4, punto 5). El Plan elige Leaflet y pide el mapa aislado en un componente
(§2.4). Hay que decir cómo lo cubre Leaflet y cuándo convendría MapLibre GL JS.

## Decisión
Leaflet 1.9.4, con el fondo de OpenStreetMap configurable y la atribución visible, detrás del
componente MapaDeTramos. Se revisa si se cumple alguna condición de «Deja de valer si».

| Lo que pidió el organismo | Cómo lo cubre Leaflet | Evidencia |
| --- | --- | --- |
| Ver tramos y elementos sobre OSM | Capa GeoJSON sobre la capa de teselas | EJ-N9.6: 3 tramos y 2 bacheos |
| Ocultar y mostrar un tipo | Control de capas de serie, una capa por tipo | EJ-N9.6: 0 bacheos, 0 pedidos |
| Coloreado por índice (Etapa 2) | Opción de estilo por propiedad | EJ-N9.6: estilo por superficie; el índice no existe todavía |
| Que el mapa sirva sin fondo | La capa no depende de las teselas | EJ-N9.6: 12 teselas cortadas, la capa a la vista |
| Poder cambiar de librería | Componente aislado y adaptador | EJ-N9.7: la misma página con dos adaptadores |

## Alternativas
- MapLibre GL JS: dibuja con WebGL desde teselas vectoriales, con un documento de estilo
  (su documentación). Licencia BSD de tres cláusulas: cumple el código abierto del Plan. No se
  probó en este proyecto: su adaptador no se construyó (SIN VERIFICAR).
- Google Maps: descartado por el Plan (Anexo G): según el Plan, sus condiciones prohíben usarlo junto
  a un mapa que no sea de Google y crear contenido a partir de su contenido.

## Consecuencias
- Se gana: una librería que el proyecto ya empaqueta (el bundle de EJ-N9.6 pesa 382,9 kB con
  Leaflet adentro), con el control que pide la etapa base, ya probada en el proyecto.
- Se paga: el fondo depende del servidor público de OSM, sin garantía; si el uso crece, se cambia
  de proveedor sin tocar el resto (Plan, Anexo G).
- Queda sin cubrir: la medida de rendimiento con la red real del organismo.

## Deja de valer si
- El fondo tiene que ser vectorial, con un estilo propio del organismo.
- La cantidad de elementos vuelve lento el dibujo en SVG: hay que medir con cuántos (SIN VERIFICAR).
El cambio cuesta un adaptador y una línea de registro (EJ-N9.7).

## Pruebas que la sostienen
- EJ-N9.6, SALIDA.md, apartado 3, pasos 1 a 3: la capa, el control de tipos y el fondo cortado.
- EJ-N9.7, SALIDA.md: la misma página con dos adaptadores.
- La fila de MapLibre no tiene corrida, y lo dice.
```

#### 5. Preguntas guía

- ¿En qué caso convendría cambiar Leaflet por MapLibre GL JS, y qué tendrías que medir antes de recomendarlo?
  *Pista:* parte 2, primera pregunta, la oración con SIN VERIFICAR.
- ¿Cómo cubre Leaflet el control de tipos y el coloreado de la Etapa 2?
  *Pista:* la tabla de la decisión en la parte 4; [T-N9.4.2](#t-n9-4-2) y [T-N9.4.4](#t-n9-4-4).
- ¿Qué licencia tiene cada una y qué exige el Plan?
  *Pista:* parte 2, segunda pregunta.
- Un compañero escribe «MapLibre es más moderno, conviene cambiar». ¿Qué le falta para ser una alternativa de un registro de decisión?
  *Pista:* parte 2, tercera pregunta, y el «qué no es».
- ¿Por qué el costo del cambio no decide **cuándo** cambiar?
  *Pista:* el «qué no es» de la primera pregunta, y [T-N9.4.3](#t-n9-4-3).
- ¿Cuándo no aplica? Cuando la librería del mapa la fija el organismo: entonces no es una decisión propia y no va en un registro de decisión. En el caso no pasa: el Plan pide comparar.
  *Pista:* el comentario del contexto en la plantilla de la parte 7.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «MapLibre es mejor» | «MapLibre conviene si el fondo tiene que ser vectorial con estilo propio; Leaflet alcanza para el visualizador rápido» |
| Una lista de características copiada de las páginas de cada librería | Lo que pidió el organismo, fila por fila, con la corrida que lo muestra |
| La licencia como argumento a favor de una | Las dos cumplen el código abierto del Plan: la licencia no decide |
| Afirmar el rendimiento sin medirlo | «Cuántos elementos son demasiados: SIN VERIFICAR; se mide antes de cambiar» |
| Una sección de diez páginas | Un registro de decisión de no más de dos horas de trabajo, como pide el Plan |

**Antipatrones.** Decidir por la librería que uno ya conoce. Confundir aislar con decidir. Describir capacidades de MapLibre que nadie probó como si fueran del proyecto.

**Puntos clave.**
- La sección A dice cómo cubre Leaflet lo pedido y cuándo convendría MapLibre.
- Leaflet alcanza para el visualizador rápido; MapLibre, si el fondo pide teselas vectoriales y estilo propio.
- Las dos son BSD y cumplen el código abierto del Plan.
- Lo que no se midió va SIN VERIFICAR.
- Aislar dice cómo; esta sección, cuándo.

#### 7. Anexo

La forma de la sección A es la de la plantilla de la guía 1, `Plantilla-ADR.md`, que se comenta en [T-N1.7.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2) y aquí no se copia. Lo que cambia para la sección A, campo por campo:

| Campo de la plantilla | Pregunta que lo completa | En la sección A |
| --- | --- | --- |
| `titulo` | ¿Qué se decide, en pocas palabras? | Con qué librería se hace el visualizador rápido |
| `estado` | ¿Está abierta, aceptada o reemplazada? | Aceptada en la tarea 3; se revisa si se cumple «Deja de valer si». Que es un borrador ILUSTRATIVO va en un comentario, no en el campo |
| Contexto | ¿Qué pidió el organismo, con su ancla, y es una decisión propia? | Anexo A.4, punto 5, y §2.4 del Plan |
| Decisión | ¿Qué se decidió, de modo que se pueda comprobar? | La tabla de lo pedido, con su evidencia |
| Alternativas | ¿Qué otras opciones había, y por qué se descartó cada una? | MapLibre GL JS (sin probar) y Google Maps (descartado por el Plan) |
| Deja de valer si | ¿Qué señal obligaría a revisar esta decisión? | Fondo vectorial con estilo propio; dibujo lento, medido |
| Pruebas que la sostienen | ¿Qué prueba o qué salida fallaría si alguien rompe la decisión? | Las `SALIDA.md` de EJ-N9.6 y EJ-N9.7; MapLibre, sin corrida |
| Consecuencias | ¿Qué se gana, qué se paga y qué queda sin cubrir? | Dependencia del servidor público; rendimiento sin medir |

**Lista de verificación.**
- [ ] La sección responde la pregunta del Plan: cómo cubre Leaflet lo pedido y cuándo convendría MapLibre.
- [ ] Cada fila de la decisión tiene su corrida o su fuente.
- [ ] Lo no probado va SIN VERIFICAR, con lo que faltaría para decidir.
- [ ] La licencia se menciona, pero no se usa como argumento si no distingue.
- [ ] Cabe en no más de dos horas de trabajo.

**Fuentes.** MapLibre, *MapLibre GL JS* (documentación), [maplibre.org/maplibre-gl-js/docs/](https://maplibre.org/maplibre-gl-js/docs/), y *LICENSE.txt*, [github.com/maplibre/maplibre-gl-js/blob/main/LICENSE.txt](https://github.com/maplibre/maplibre-gl-js/blob/main/LICENSE.txt); la referencia de Leaflet, *Map* (opción `preferCanvas`) y *SVG*; Leaflet, *LICENSE*; consultadas el 2026-12-09. Repositorio de guías: `Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/SALIDA.md` y `Ejemplos/Complementos/Mapas/EJ-N9.7-Mapa-Aislado/SALIDA.md`, corridas del 2026-12-09. Plan de Trabajo de la PPS, §2.4, «Tecnología y arquitectura propuestas»; Anexo A.4, «Estudio de factibilidad», punto 5; Anexo G.

<a id="u-n9-4-ej-n9-i"></a>
**El tramo de punta a punta: EJ-N9.I**

EJ-N9.I (AC, integración) · Estado: corrido el 2026-12-09, con `SALIDA.md`.


Junta en una sola aplicación lo que este complemento mostró por partes: la geometría del tramo y su medida ([U-N9.2](#u-n9-2)), la edición en QGIS con la capa publicada ([U-N9.3](#u-n9-3)) y el mapa de este capítulo, ahora con la base y la API de verdad. Nada se copia: cada pieza se usa por su ruta en el repositorio de guías, y todo se levanta con un solo `docker compose`.

| Servicio | Qué hace | De dónde sale |
| --- | --- | --- |
| `base` | PostGIS con el esquema del caso, las cuentas, la regla de la provincia y la capa publicada (una vista sin bajas) | EJ-N5.8 (cuentas, fecha y autor), EJ-N2.12, EJ-N9.4 y EJ-N9.5 ([T-N9.3.3](#t-n9-3-3)) |
| `qgis` | El técnico, sin pantalla: abre la tabla con su cuenta y dibuja (`qgis/dibujar-tramos.py`) | EJ-N9.4 ([U-N9.3](#u-n9-3)) |
| `api` | `GET /api/capa`: lee la vista con la cuenta de consulta y la entrega como GeoJSON | `api/Program.cs`, con el `CapaGeoJson.cs` de EJ-N9.6 compilado por su ruta ([T-N9.4.7](#t-n9-4-7)) |
| `mapa` | Sirve la página, la capa de interop de la costura y el bundle del mapa, y le pasa `/api/capa` a la API | `dist/main.js` de EJ-N4.21; `dist/mapa.js` y `dist/leaflet.css` de EJ-N9.6 |
| `navegador` | Chromium con Playwright, en una red sin salida: cuenta tramos y pedidos, toca un tramo y captura | `pruebas/captura.cjs` |

- **Qué demuestra:** el recorrido entero de un tramo. La aplicación da de alta dos tramos sin dibujo, y la API los deja fuera de la capa y lo avisa. El técnico los dibuja desde QGIS con su propia cuenta, la base firma el cambio y frena la línea que sale de la provincia. La API entrega la capa publicada, el mapa la dibuja sin pedirle nada a otro servidor y, cuando la aplicación da de baja un tramo, el mapa deja de mostrarlo.
- **Precondiciones:**
  - Docker con Compose. Las imágenes, todas con etiqueta fija: `postgis/postgis:18-3.7`, `mcr.microsoft.com/dotnet/sdk:10.0.403`, `node:22-alpine` (por el digest de EJ-N4.21), `qgis/qgis:3.44.16-noble` y `mcr.microsoft.com/playwright:v1.62.1-noble`. Sus digests están en `SALIDA.md`, «Qué se corrió».
  - Los dos bundles construidos, porque el repositorio no guarda los `dist/`. Desde `Integracion/ID-3-Tramo-En-El-Mapa/`, con Node 22:
    ```bash
    cd ../../Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo && npm ci && npm run build
    cd ../../../Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa && npm ci && npm run build
    ```
  - Las claves en un archivo **fuera** del repositorio: se copia `.env.example`, por ejemplo a `../../../mapas.env`, y se completan sus cinco claves (`postgres`, la dueña de las tablas, la aplicación, el técnico y la consulta). Ahí van también los puertos (`ID3_PUERTO_API` e `ID3_PUERTO_MAPA`, 8090 y 8091 si no se cambian), el usuario (`ID3_USUARIO`, en Linux `$(id -u):$(id -g)`) y la carpeta donde se baja `playwright-core` (`ID3_MODULOS_NAVEGADOR`). Las claves de la corrida fueron inventadas.
- **Resultado esperado:** antes del técnico, 0 tramos en la capa y en el mapa. Después, 2 tramos firmados por `tramos_tecnico`, y 2 en el mapa sin ningún pedido afuera. Con el fondo, sus teselas cortadas, ninguna llegada y la atribución visible. Tras la baja, 1. `probar.sh` termina con `rc final: 0`.
- **Dónde:** `Integracion/ID-3-Tramo-En-El-Mapa/` del repositorio de guías: `README.md`, `compose.yaml`, `pruebas/probar.sh`, `qgis/dibujar-tramos.py`, `api/Program.cs`, `capturas/` y `SALIDA.md`; revisión `f8544cf`, corrida del 2026-12-09.

Las órdenes, desde esa carpeta (la corrida pasó los puertos 18080 y 18081 por el archivo de variables):

```bash
docker compose --env-file ../../../mapas.env up -d --build --wait
bash pruebas/probar.sh ../../../mapas.env
docker compose --env-file ../../../mapas.env down -v --rmi local
```

`up` levanta la base, la API y el mapa; QGIS y el navegador están en perfiles y los corre `probar.sh`, uno por paso, con `docker compose run --rm`. `down -v --rmi local` borra los contenedores, las redes, el volumen de la base y la imagen de la API, y la próxima corrida empieza desde cero.

Lo que dio cada paso de `probar.sh` (`SALIDA.md`, «Resultado» y «Salida completa»):

| Paso | Lo que se vio | Captura |
| --- | --- | --- |
| 2 · antes del técnico | La API: `200`, `Content-Type: application/geo+json`, `"features": []` y `X-Tramos-Sin-Dibujo: RN99990020,RN99990030`. El mapa: 0 tramos dibujados, 0 pedidos a otro servidor | `1-antes-del-tecnico.png` |
| 3 · QGIS como técnico | Dibuja las dos líneas: `commitChanges: True`. La falla provocada, abajo | — |
| 4 · la base y la API | Los dos tramos con su línea y `AutorDeLaModificacion` = `tramos_tecnico`; RN99990030 conserva la línea buena. La API: 2 tramos, con las posiciones en `[longitud, latitud]` | — |
| 5 · el mapa | 2 tramos dibujados y 0 pedidos afuera. Con `?fondo=osm`: `pedidos a otro servidor, cortados antes de salir: 12 {"tile.openstreetmap.org":12}`, ninguno llegó, y la atribución «Leaflet \| © OpenStreetMap contributors» visible. Tocar el primer tramo da el acuse de la costura, `TramoActivado` con el `id` y el `codigo` de RN99990020 | `2-despues-del-tecnico.png`, `3-fondo-cortado.png` |
| 6 · la baja | La API trae 1 tramo y el mapa dibuja 1 | `4-con-una-baja.png` |

**La falla provocada.** El técnico lleva la línea de RN99990030 hasta fuera de la provincia. QGIS acepta el cambio en la capa, porque no conoce la regla; la base lo rechaza al guardar:

```text
2 · falla provocada: llevar RN99990030 hasta fuera de la provincia
    QGIS acepta el cambio en la capa: True · commitChanges: False
     ERROR: 1 geometries not changed.
  Provider errors:
         PostGIS error while changing geometry values: ERROR:  el tramo RN99990030 queda fuera de la provincia
    HINT:  La línea tiene que quedar entera dentro del límite de la provincia.
    CONTEXT:  PL/pgSQL function tramos_dentro_de_la_provincia() line 5 at RAISE
```

Se lee así: la regla vive en la base, no en la herramienta, y por eso vale venga el cambio de donde venga ([U-N9.3](#u-n9-3)). Lo que la base no acepta no llega a la API ni al mapa: en el paso 4, RN99990030 tiene todavía la línea del paso 3.

**El largo, de dos formas** (`pruebas/medir.sql`). RN99990020 mide 5.094,5 m con `geography` y 5.095,5 m en la faja 6 (EPSG:5348); RN99990030, 5.691,2 m y 5.692,3 m. El dato se guarda en 4326 y el SRC de medición es ILUSTRATIVO, como en [U-N9.2](#u-n9-2). Las progresivas cargadas dicen 12,5 km y 7,5 km: no coinciden con el dibujo porque las coordenadas del ejemplo son ILUSTRATIVAS, y la corrida no las compara.

Con esto, las dos cláusulas del Anexo B de la apertura quedan así:
- **La 7** (el tramo en el mapa liviano): EJ-N9.I muestra el mapa con la base y la API, sin fondo y con el fondo cortado. El control de tipos se ve en la captura, pero la capa sale sólo con tramos, porque en la base del caso el bacheo todavía no tiene geometría. Ocultar y mostrar un tipo sigue siendo lo de EJ-N9.6 ([T-N9.4.2](#t-n9-4-2)).
- **La 3** (la baja deja de verse en las consultas y en el mapa): tras la baja, la API trae 1 tramo y el mapa dibuja 1. Que la fila sigue en la base lo dice la orden, un `UPDATE` de `DadoDeBaja` y no un `DELETE`; la corrida no volvió a consultar la tabla después de la baja.

**Lo que EJ-N9.I no muestra.**
- **El panel Blazor:** la página la sirve un servidor de Node, con la capa de interop de la costura. El panel y la API del caso son de la integración del sistema, y juntarlos con este mapa es ID-3 (marco de referencia, [§6](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-integraciones)): el mismo recorrido sobre el sistema del caso, con el panel con sesión, la baja pedida a la API y el respaldo. Está en `Integracion/ID-3-Tramo-En-El-Mapa/sistema/` del repositorio de guías, con su [`README.md`](../../Integracion/ID-3-Tramo-En-El-Mapa/sistema/README.md) y su `SALIDA.md` (corrida del 2026-12-10): vive dentro de esta carpeta, no la reescribe y no monta ninguno de sus archivos: de EJ-N9.I toma el recorrido.
- **La baja desde la interfaz:** la hace un `UPDATE` con la cuenta de la aplicación (`tramos_app`), el mismo cambio que haría la aplicación, sin pasar por una pantalla.
- **Teselas de verdad:** en ninguna corrida llegó un pedido al servidor de OpenStreetMap. Lo que mandaría el navegador con red sigue SIN VERIFICAR, como en [T-N9.4.6](#t-n9-4-6).
- **Otras piezas del complemento:** el tramo incompleto, el KMZ, el mapa aislado y el mapa sin conexión son de EJ-N9.5, EJ-N9.3 y EJ-N9.10, EJ-N9.7 y EJ-N9.8.
- **La imagen final de un despliegue:** la API corre en la imagen del SDK, para no sumar otra imagen al ejemplo. En la guía de entorno, la imagen final es `aspnet` (EJ-N6.10).

<a id="u-n9-5"></a>
## U-N9.5 Mapa en el campo y proximidad

Marca PPS: opcional

**Qué es.** En el camino, la cuadrilla necesita ver el tramo sobre un fondo que la ubique, aunque no haya señal; en la oficina, planeamiento necesita saber cuándo dos observaciones cercanas describen el mismo problema, para no abrir dos reparaciones donde hay una. Esta unidad trata las dos cosas: por qué el mapa que anda en la oficina se queda sin fondo en el camino, de dónde saca el teléfono ese fondo (imágenes propias que viajan con la app), por qué el mapa de la app se arma con la misma librería que el panel y no con una plataforma comercial, y cómo se decide, con un radio en metros, qué observaciones se agrupan y cuándo avisa la app que el agente se acerca a una zona marcada. La captura en el teléfono, la base local y el envío no se enseñan aquí: son de la guía 7, [U-N13.3](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-3) y [U-N13.6](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-6). Esta unidad sólo trata el mapa.

**Para quién.** Quien construye la app de captura de la guía 7, que pide esta unidad para [U-N13.8](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-8), y el practicante de la extensión móvil de la PPS (la práctica profesional supervisada de los primeros lectores; ruta RL-6 del marco de referencia, [§8](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lectura)). Sirve a dos escenarios del marco ([§2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)): E5, el relevamiento sin señal, en el que una persona de la cuadrilla registra un hallazgo en el camino, y E6, la revisión en la oficina, en la que planeamiento convierte lo relevado en tareas correctivas. El contexto que cambia todo es C2, el cliente (marco, [§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)): el panel web no funciona sin conexión; la app de captura, sí. Los actores son la cuadrilla de inspección, que en el caso sólo aparece en la extensión opcional `X` (marco, [§4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)), y planeamiento, que en el caso entra como usuario de carga y aquí actúa en E6, un escenario de `X` (marco, [§2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)). Es opcional porque en el Plan de Trabajo de la PPS la carga desde el celular es la última etapa del horizonte, «por decisión del organismo» (Anexo A.5, Etapa 5). Si un plan del caso incluye la captura sin conexión, la unidad deja de ser opcional para ese caso, no para el temario.

**Qué deja.** El informe del mapa sin conexión: dónde vive el mapa en la app (Leaflet en el contenido), de dónde salen las teselas del fondo y por qué se descarta ArcGIS, con la plantilla de la parte 7 de [T-N9.5.2](#t-n9-5-2); y la consulta que agrupa observaciones por radio y avisa por cercanía, con el radio como parámetro. Se comprueba con dos cosas. La primera es la revisión del informe por un compañero contra la lista de verificación de [T-N9.5.2](#t-n9-5-2), con fecha. La segunda son las dos corridas de los ejemplos, con todas sus comprobaciones en verde: EJ-N9.8 en un navegador sin red y EJ-N9.9 en PostGIS.

**Qué hay que saber antes.**
- De este complemento: el sistema de referencia de coordenadas (SRC), [T-N9.2.3](#t-n9-2-3), porque el radio se mide en metros y no en grados; el fondo de teselas y la capa del sistema, [T-N9.4.1](#t-n9-4-1); el mapa como componente aislado, [T-N9.4.3](#t-n9-4-3); y la comparación de Leaflet con MapLibre GL JS, [T-N9.4.5](#t-n9-4-5). De [U-N9.4](#u-n9-4) alcanza la parte conceptual: la construcción del panel no hace falta para leer esta unidad.
- De la guía 1: [U-N4.8](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-8), por qué el panel no sirve sin señal; la app de captura es de la guía 7, que se lee después. Para el código del mapa, la costura por bundle JS, [U-N4.10](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-10).
- Para correr EJ-N9.9: PostGIS en contenedor, complemento de Entorno, [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2).
- El glosario del caso: tramo, progresiva, hallazgo, y contenedor nativo, contenido y OTA (marco de referencia, [§9](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario)).
- Las siglas del marco de referencia: los escenarios E1 a E7, en su §2; los contextos C1 a C5, en su §3; y las líneas B (el método tradicional, con Scrum) y C (con SDD, el desarrollo guiado por especificaciones), en su §7.

```mermaid
flowchart LR
  R["ráster propio<br/>(ILUSTRATIVO)"] -->|"gdal2tiles,<br/>una sola vez"| T["teselas propias<br/>teselas/z/x/y.png"]
  T -->|"viajan con el contenido<br/>(el canal sigue abierto)"| C["contenido de la app<br/>Leaflet 1.9.4"]
  G["tramo en GeoJSON"] --> C
  O["servidor público<br/>de OpenStreetMap"] -.->|"sin señal no llega;<br/>sin conexión, no permitido"| C
  B[("PostGIS<br/>observaciones")] -->|"radio en metros,<br/>misma clasificación"| GR["grupos para<br/>la revisión"]
```

**Temas.** [T-N9.5.1 Teselas sin conexión](#t-n9-5-1) · [T-N9.5.2 Leaflet en el contenido y el descarte de ArcGIS](#t-n9-5-2) · [T-N9.5.3 Proximidad](#t-n9-5-3)

<a id="t-n9-5-1"></a>
### T-N9.5.1 Teselas sin conexión

Marca PPS: opcional · Escenarios: E5 · Ejemplos: EJ-N9.8 (AC)

#### 1. Resumen ejecutivo

**Qué se aprende.** A explicar por qué un mapa web se queda sin fondo cuando no hay señal, a generar un fondo propio que viaja con la app y a reconocer sus bordes: hasta dónde se puede acercar y hasta dónde se puede mover quien lo mira.

**Qué se necesita.** Docker y tres imágenes: `qgis/qgis:3.44.16-noble`, de la que sólo se usa GDAL (la biblioteca libre para leer y convertir datos geográficos) con su herramienta `gdal2tiles.py`; `node:22-alpine` por el digest de la costura de la guía 1 (la huella `sha256:` que identifica una imagen exacta); y `mcr.microsoft.com/playwright:v1.62.1-noble`, el navegador. Haber leído [T-N9.4.1](#t-n9-4-1).

El mapa del panel tiene dos partes: el fondo de calles, que se pide en pedazos a un servidor mientras se mira, y la capa del sistema, que llega con la página. En la oficina hay red y no se nota la diferencia. En el camino, sin señal, el fondo no llega. Esta sección lo muestra con una corrida en un navegador sin red. Después arma un fondo propio, que se genera una vez, viaja con el contenido y se pide al mismo origen que la página. Lo que se lleva tiene bordes, y la sección los mide.

#### 2. Definición

**¿Por qué el mapa que anda en la oficina no anda en el camino sin señal?**

**Respuesta: porque su fondo no viene con la página: se pide tesela por tesela a un servidor mientras se mira, y sin red esos pedidos no llegan.**

Una **tesela** es cada recorte cuadrado de imagen con que se arma el fondo ([T-N9.4.1](#t-n9-4-1)). El mapa pide las que tocan la vista, según la zona y el acercamiento. En EJ-N9.8, con el fondo de OpenStreetMap (OSM) y el navegador sin red, el mapa intentó 12 pedidos a `tile.openstreetmap.org`: ninguno salió y ninguna tesela cargó. El fondo quedó gris, pero el tramo se vio igual, porque llega en el GeoJSON con la página, y la atribución de OSM siguió a la vista (falla F1, parte 4). Tampoco sirve bajar ese fondo antes de salir, cuando hay señal. La política de teselas de la Fundación OpenStreetMap lo prohíbe: «Offline use is not permitted on `tile.openstreetmap.org`.», y prohíbe también la descarga por adelantado. Las demás condiciones de ese fondo son de [T-N9.4.6](#t-n9-4-6). El Plan de Trabajo lo dice del panel: Blazor en el servidor «es adecuado para el uso en oficina y no funciona sin conexión», y por eso la carga desde el celular «necesitará otro cliente» (§2.4). **Qué no es:** el GPS. El receptor del teléfono da la posición sin datos móviles, así que el punto del agente aparece. Lo que falta es lo que lo rodea: el teléfono sabe dónde está, pero no tiene qué dibujar debajo.

**¿De dónde saca el fondo un mapa que tiene que andar sin red?**

**Respuesta: de teselas propias, generadas antes desde una imagen con licencia que lo permita, que viajan con la app y se piden por una ruta relativa al mismo origen que la página.**

Resuelve que el fondo esté donde está el mapa. La política de teselas da la salida: «If you require offline maps, use self-hosted tiles or a provider that explicitly allows offline/prefetching.» En EJ-N9.8 el fondo sale de un **ráster** (una imagen georreferenciada: cada píxel tiene coordenadas) ILUSTRATIVO de 1.350 × 900 píxeles, dibujado con GDAL: una cuadrícula, una laguna y dos caminos, uno debajo del tramo. `gdal2tiles.py --xyz -z 12-15` lo corta en 96 teselas: 4, 9, 20 y 63 por nivel, del 12 al 15, con 150.666 bytes en total (parte 4, paso 1). El mapa las pide como `teselas/{z}/{x}/{y}.png`. Sin red, las 12 de la vista se cargaron, con 0 errores y ningún pedido a otro servidor (captura 1).

![Captura 1: el fondo propio sin red, con el camino del fondo debajo del tramo](../../Ejemplos/Complementos/Mapas/EJ-N9.8-Mapa-Sin-Conexion/capturas/1-teselas-propias.png)

En un proyecto real, el ráster sería una ortofoto o un mapa cuya licencia permita el uso sin conexión. Cuál, y cuánto pesa para la zona de una cuadrilla, queda SIN VERIFICAR: el fondo del ejemplo es casi liso, y cada nivel de acercamiento de más multiplica por cuatro las teselas del área, así que estos números no sirven para estimar el tamaño de un fondo real. **Qué no es:** guardar las teselas de OSM mientras hay señal para usarlas después. Eso es el uso sin conexión y la descarga anticipada que la política prohíbe, aunque técnicamente funcione. Tampoco es la capa del sistema: el tramo ya viajaba con la página.

**¿Qué ve quien está en el camino si se acerca más, o se mueve más lejos, de lo que se llevó?**

**Respuesta: lo que se lleva tiene dos bordes, el nivel de acercamiento y el área. Más cerca que el último nivel, el mapa estira las teselas de ese nivel; fuera del área, si se le dieron los límites, no pide nada.**

Resuelve que el mapa se comporte de un modo previsto donde el paquete se acaba. Las dos opciones son de la capa de teselas de Leaflet, y así las documenta el código de la versión 1.9.4. `maxNativeZoom`: «Maximum zoom number the tile source has available. If it is specified, the tiles on all zoom levels higher than `maxNativeZoom` will be loaded from `maxNativeZoom` level and auto-scaled.» `bounds`: «If set, tiles will only be loaded inside the set `LatLngBounds`.» En EJ-N9.8, con acercamiento 17 se pidió una sola tesela, del nivel 15, y se vio pixelada (captura 3).

![Captura 3: más cerca que lo empaquetado, la tesela del nivel 15 estirada](../../Ejemplos/Complementos/Mapas/EJ-N9.8-Mapa-Sin-Conexion/capturas/3-mas-cerca-que-lo-empaquetado.png)

Fuera del área y con los límites puestos se pidieron 0 teselas, sin errores. **Qué no es:** un error que haya que tapar. El error es olvidar los límites: en la falla F2, sin `bounds`, el contenido pidió 12 teselas que no había empaquetado y recibió 12 respuestas 404 («no encontrado»; captura `4-fuera-sin-limites.png`).

Términos de apoyo: **ráster** (una imagen georreferenciada); **GDAL** y **`gdal2tiles.py`** (la biblioteca libre de datos geográficos y su herramienta que corta un ráster en teselas); **XYZ** y **TMS** (dos formas de numerar las filas de teselas: XYZ cuenta desde arriba, y es la que Leaflet usa por defecto; TMS, desde abajo); **404** (la respuesta HTTP «no encontrado»).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E5 | La cuadrilla ve el tramo, su posición y un fondo propio sin señal; sabe que fuera del área del paquete el fondo queda vacío | C2: es el caso de la app de captura, que trabaja sin red. Con el panel web (C2, Blazor Server), sin red no hay mapa: no hay página |
| E1, E2 | No aplica: el alta del tramo y del bacheo se hacen en la oficina, con red y el fondo de [T-N9.4.1](#t-n9-4-1) | — |
| E3 | No aplica: el técnico edita en QGIS, en la oficina | — |
| E4 | No aplica al levantar el sistema; el paquete de teselas es un archivo más que viaja con el contenido | — |
| E6 | No aplica: la revisión es en la oficina; el agrupamiento es de [T-N9.5.3](#t-n9-5-3) | — |
| E7 | Al planificar la app, el fondo sin conexión es una tarea propia: elegir el origen del ráster, el área y los niveles, y generarlo | C3: fuera del compromiso; es de la extensión `X` |

En C1, con el método tradicional, «sin señal, el mapa muestra el tramo y su fondo» es un criterio de aceptación de la historia de la cuadrilla (ILUSTRATIVO). Con SDD va como criterio verificable de la especificación, con su prueba: una corrida sin red que cuente cero pedidos afuera.

#### 4. Ejemplos concretos

**EJ-N9.8 (AC).** Demuestra por qué el fondo de OSM no anda sin señal y cómo anda uno propio: genera teselas desde un ráster ILUSTRATIVO, arma el mapa con Leaflet 1.9.4 y lo abre en un navegador sin red, con el fondo propio y con el de OSM. Fallas provocadas: F1, el fondo de OSM sin señal; F2, fuera del área sin límites. Precondiciones: Docker Engine y las tres imágenes de abajo; red sólo para `npm ci`. Resultado esperado: con el fondo propio, 12 teselas de 12 cargadas y 0 pedidos afuera; con el de OSM, 0 cargadas y 12 pedidos cortados; 9 de 9 comprobaciones en verde. Dónde: `Ejemplos/Complementos/Mapas/EJ-N9.8-Mapa-Sin-Conexion/` del repositorio de guías (`README.md`, `src/`, `tests/`, `capturas/` y `SALIDA.md`; revisión `e06c32b`), corrida del 2026-12-09. Las imágenes fueron `qgis/qgis:3.44.16-noble` (digest `sha256:6d433106…284c`; GDAL 3.8.4), `node@sha256:1314fb30…481a` (Node.js 22.23.5, npm 10.9.9; `leaflet` 1.9.4 y `esbuild` 0.28.2, con versión exacta) y `mcr.microsoft.com/playwright:v1.62.1-noble` (digest `sha256:dcc5531e…580e`; Chromium 151.0.7922.34), con Docker Engine 29.10.1. Desde aquí, «las de EJ-N9.8» nombra estas versiones. El código del mapa va en [T-N9.5.2](#t-n9-5-2).

El ejemplo no tiene .NET. En la app, el código del mapa lo carga el contenido Blazor WebAssembly por la costura de [U-N4.10](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-10); aquí lo carga una página HTML mínima, para mirar sólo el mapa. No se probó dentro de un WebAssembly.

**Cómo se corre.** Desde la raíz del repositorio de guías, la corrida entera:

```bash
bash Ejemplos/Complementos/Mapas/EJ-N9.8-Mapa-Sin-Conexion/correr.sh
```

`correr.sh` abre un contenedor por parte. Para hacerlo a mano, desde la carpeta del ejemplo, son estas tres órdenes. La primera y la tercera corren **sin red** (`--network none`):

```bash
# 1. Las teselas propias (GDAL, de la imagen de QGIS)
docker run --rm --network none --user "$(id -u):$(id -g)" -e HOME=/tmp -e GDAL_PAM_ENABLED=NO \
  -v "$PWD":/ej -w /ej qgis/qgis:3.44.16-noble bash -c '
    python3 src/teselas/generar.py /tmp/fondo.tif &&
    gdal2tiles.py --xyz -z 12-15 -w none -r bilinear --processes=2 /tmp/fondo.tif dist/teselas'

# 2. El bundle: Leaflet y esbuild con versión exacta (con red, sólo para npm);
#    playwright-core, fuera del repo
mkdir -p /tmp/pw-ej-n9-8
docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp -v "$PWD":/ej -v /tmp/pw-ej-n9-8:/pw -w /ej \
  node@sha256:1314fb30ec37592d5845e5a160d522c0e680972aa534549940b8d73bde88481a sh -c '
    npm ci && npm run build &&
    npm install --prefix /pw --no-save playwright-core@1.62.1'

# 3. El navegador, sin red: el anfitrión y Chromium en el mismo contenedor
docker run --rm --network none --user "$(id -u):$(id -g)" -e HOME=/tmp \
  -v "$PWD":/ej -v /tmp/pw-ej-n9-8:/pw:ro -w /ej mcr.microsoft.com/playwright:v1.62.1-noble bash -c '
    node src/anfitrion/servir.mjs > /tmp/anfitrion.log 2>&1 &
    for _ in $(seq 1 20); do grep -q "anfitrión en" /tmp/anfitrion.log && break; sleep 0.5; done
    NODE_PATH=/pw/node_modules node tests/captura.cjs'
```

`GDAL_PAM_ENABLED=NO` evita que `gdal2tiles` deje un archivo `.png.aux.xml` junto a cada tesela del nivel 15. `-w none` pide que no escriba visores web junto a las teselas: la documentación de `gdal2tiles` describe la opción como «Web viewer to generate (all, google, openlayers, leaflet, mapml, none) - default 'all'.», y en la corrida «otros archivos que dejó gdal2tiles» quedó vacío.

**`src/teselas/generar.py`**, el ráster ILUSTRATIVO del fondo, está en la carpeta del ejemplo (no se copia aquí). Es la parte que en un proyecto real reemplaza una ortofoto o un mapa con licencia que permita el uso sin conexión.

**Paso 1: las teselas** (`SALIDA.md`, apartado 5; se omiten las barras de avance):

```text
$ gdalinfo --version
GDAL 3.8.4, released 2024/02/08
$ python3 src/teselas/generar.py /tmp/fondo.tif
ráster: /tmp/fondo.tif · 1350×900 px · GTiff · EPSG:4326
esquinas: [-58.42, -34.58] a [-58.33, -34.64]
$ gdal2tiles.py --xyz -z 12-15 -w none -r bilinear --processes=2 /tmp/fondo.tif dist/teselas
teselas por nivel de acercamiento:
  12: 4
  13: 9
  14: 20
  15: 63
total: 96 teselas, 150666 bytes
otros archivos que dejó gdal2tiles: 
rc: 0
```

Las teselas se cortaron con `--xyz` porque Leaflet numera las filas desde arriba por defecto. Su código lo dice de la opción `tms`: «If `true`, inverses Y axis numbering for tiles». La captura 1 muestra el camino gris del fondo justo debajo de la línea roja del tramo, en el mismo lugar. Con el orden TMS no se ve el fondo. La falla F3 (`orden-tms.sh`, `SALIDA.md` §7) corta el mismo ráster sin `--xyz` y deja el mapa como está: las 12 teselas pedidas reciben 404 y el fondo queda gris, con el tramo encima (captura 5). Las teselas están, en otra fila: en el nivel 14, la fila TMS es 2^14 − 1 menos la XYZ (6509 a 6512 frente a 9871 a 9874). La opción `tms: true` no se corrió.

**`tests/captura.cjs`**, la medida en el navegador, está en la carpeta del ejemplo (no se copia aquí). Es un archivo de apoyo: el lector no lo escribe, pero de él salen todas las cuentas de pedidos de esta sección. Abre la página en Chromium, corta todo pedido que no vaya al anfitrión (`localhost`) y lo anota, cuenta las teselas que cargan y las que fallan y lee el recuadro de la atribución: El corte de pedidos con `pagina.route` es el mismo de EJ-N9.6, que se muestra en [T-N9.4.6](#t-n9-4-6).

**Paso 3: el navegador sin red** (`SALIDA.md`, apartado 5, las cinco escenas; se omiten las líneas «otros pedidos al anfitrión», iguales en las cinco: la página, `leaflet.css`, `mapa.js` y `tramo.geojson`, todos con 200; y en las escenas 3 a 5, la atribución y los pedidos a otro servidor, iguales a los de la escena 1):

```text
Chromium 151.0.7922.34

== 1 · sin señal, con las teselas propias (acercamiento 14, sobre el tramo)
  teselas cargadas: 12; con error: 0; <img> en el mapa: 12
  pedidos de teselas al anfitrión: 12 {"200":12}; niveles de acercamiento pedidos: ["14"]
  la primera: /teselas/14/5534/9872.png → 200
  pedidos a otro servidor, cortados antes de salir: 0 {}
  atribución: «Leaflet | Fondo de ejemplo propio (ILUSTRATIVO)», visible: true
  ok   el fondo se arma entero con teselas propias
  ok   ningún pedido a otro servidor
  ok   la atribución del fondo propio está a la vista

== 2 · falla provocada: el fondo «de la oficina» (OpenStreetMap), sin señal
  teselas cargadas: 0; con error: 12; <img> en el mapa: 12
  pedidos de teselas al anfitrión: 0 {}; niveles de acercamiento pedidos: []
  pedidos a otro servidor, cortados antes de salir: 12 {"tile.openstreetmap.org":12}
  el primero: https://tile.openstreetmap.org/14/5534/9872.png
  atribución: «Leaflet | © OpenStreetMap contributors», visible: true
  ok   no carga ninguna tesela: el fondo queda gris y el tramo se ve igual
  ok   lo único que intentó salir fueron teselas de OpenStreetMap

== 3 · más cerca que lo empaquetado (acercamiento 17): Leaflet estira las teselas del 15
  teselas cargadas: 1; con error: 0; <img> en el mapa: 1
  pedidos de teselas al anfitrión: 1 {"200":1}; niveles de acercamiento pedidos: ["15"]
  la primera: /teselas/15/11070/19745.png → 200
  ok   el fondo se ve
  ok   sólo se pidieron teselas del nivel 15

== 4 · fuera del área empaquetada, con los límites puestos
  teselas cargadas: 0; con error: 0; <img> en el mapa: 0
  pedidos de teselas al anfitrión: 0 {}; niveles de acercamiento pedidos: []
  ok   no se pide ninguna tesela: el fondo queda vacío, sin errores

== 5 · falla provocada: fuera del área empaquetada, SIN los límites
  teselas cargadas: 0; con error: 12; <img> en el mapa: 12
  pedidos de teselas al anfitrión: 12 {"404":12}; niveles de acercamiento pedidos: ["14"]
  la primera: /teselas/14/5488/9817.png → 404
  ok   el contenido pide teselas que no empaquetó y recibe 404

== compuerta del fondo: pedidos a tile.openstreetmap.org que salieron del navegador: 0 (intentados y cortados: 12, todos en la falla 2)
== todas las comprobaciones en verde
```

**Cómo se lee.** La escena 2 es la oficina llevada al camino: los mismos 12 pedidos de la vista, ahora hacia un servidor que no se alcanza. La escena 1 es la misma vista con el paquete propio: 12 pedidos, todos al anfitrión. Una sola medida no alcanza: «cargadas > 0» la pasaría también un fondo liso de un solo color. Por eso la captura 1 se mira a ojo: el camino del fondo tiene que caer debajo del tramo. La compuerta del fondo de [T-N9.4.6](#t-n9-4-6) vale también aquí: en `src/` y en el bundle, sólo `src/contenido/index.html` nombra `tile.openstreetmap.org`, y lo usa nada más que para la falla F1; el bundle no lo nombra (`SALIDA.md`, apartado 5, paso 4, que busca en `src/` y `dist/`). Fuera de esas carpetas lo nombran `tests/captura.cjs`, para contar los pedidos cortados, `correr.sh`, que hace la búsqueda, y `SALIDA.md`.

Para mirar el mapa en un navegador propio, después de la corrida, con Node 22: `npm run anfitrion` y `http://localhost:8080/`, `…/?fondo=oficina`, `…/?zoom=17`, `…/?lugar=fuera` y `…/?lugar=fuera&limites=no`.

#### 5. Preguntas guía

- En la escena 2, ¿qué parte del mapa se ve y por qué, si el navegador no tiene red?
  *Pista:* parte 2, primera pregunta, y la línea de F1 en la parte 4.
- Un compañero propone que la app «guarde las teselas de OSM la primera vez que hay señal». ¿Funcionaría? ¿Se puede?
  *Pista:* parte 2, el «qué no es» de la segunda pregunta, y la política de teselas citada en el primero.
- ¿Qué hay que decidir antes de generar un paquete de teselas para una cuadrilla?
  *Pista:* la ficha de la parte 7 y la segunda pregunta de la parte 2, sobre el peso.
- La cuadrilla se acerca a nivel 18 y el fondo se ve borroso. ¿Es un error? ¿Qué opción lo explica?
  *Pista:* parte 2, tercera pregunta; escena 3 de la parte 4.
- La consola del navegador muestra decenas de 404 de teselas cuando el agente sale del área. ¿Qué falta?
  *Pista:* falla F2 en la parte 4 y la opción `bounds` de la tercera pregunta.
- ¿Cuándo no aplica? Cuando quien usa el mapa trabaja con señal, como en el panel de la oficina, o cuando nadie mira el mapa mientras trabaja. Criterio de este complemento: quien registra en movimiento no mira el mapa, y la captura de un toque no lo necesita ([T-N13.8.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-8-1)).
  *Pista:* la tabla de la parte 3, filas E1 a E4.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La app usa el servidor público de OSM «porque en la oficina anda» | La app lleva teselas propias, con su origen y su licencia anotados |
| Se bajan teselas de OSM con señal para usarlas después | El fondo sin conexión sale de un ráster propio o de un proveedor que lo permita explícitamente |
| La capa de teselas no tiene límites ni último nivel | `bounds` y `maxNativeZoom` iguales a lo que se empaquetó |
| «Anda sin señal», probado con el teléfono en la mano y el wifi prendido | Una corrida en un navegador sin red que cuenta cero pedidos afuera |

**Antipatrones.** Confundir la posición del GPS con el fondo. Empaquetar «todo el país, todos los niveles» sin medir el peso. Generar las teselas en orden TMS y dejar que Leaflet las lea como XYZ. Tapar los 404 con una imagen de error en lugar de poner los límites. Dar por bueno un fondo porque «cargó algo», sin mirar que coincida con el tramo.

**Puntos clave.**
- El fondo de OSM se pide a un servidor mientras se mira: sin señal, no llega.
- El servidor público de OSM no permite el uso sin conexión ni la descarga anticipada.
- El fondo sin conexión son teselas propias, que viajan con la app y se piden por ruta relativa.
- El paquete tiene bordes, nivel y área, y el mapa tiene que conocerlos.

#### 7. Anexo

El artefacto de esta sección es el paquete de teselas. Su ficha va en el informe del mapa sin conexión ([T-N9.5.2](#t-n9-5-2), parte 7, sección «El fondo»):

| Campo | Pregunta que lo completa | En EJ-N9.8 |
| --- | --- | --- |
| Origen del ráster | ¿De qué imagen sale el fondo, y su licencia permite llevarla sin conexión? | Un ráster dibujado para el ejemplo, ILUSTRATIVO |
| Área | ¿Qué rectángulo cubre, en grados, y alcanza para la zona de la cuadrilla? | De (-58,42; -34,58) a (-58,33; -34,64), unos 8 × 7 km |
| Niveles | ¿Desde qué acercamiento y hasta cuál? | Del 12 al 15 |
| Numeración | ¿XYZ o TMS, y coincide con la capa de teselas? | XYZ (`--xyz`), la de Leaflet por defecto |
| Peso | ¿Cuántas teselas y cuántos bytes? | 96 teselas, 150.666 bytes |
| Ruta | ¿De dónde las pide el mapa? | `teselas/{z}/{x}/{y}.png`, relativa a la página |
| Límites en el mapa | ¿Coinciden `bounds`, `minNativeZoom` y `maxNativeZoom` con el área y los niveles? | Sí: los de `FONDO_PROPIO` en `mapa.js` ([T-N9.5.2](#t-n9-5-2)) |
| Atribución | ¿Qué texto exige el dueño del ráster? | «Fondo de ejemplo propio (ILUSTRATIVO)» |

**Lista de verificación.**
- [ ] El origen del ráster y su licencia están anotados, y la licencia permite el uso sin conexión.
- [ ] Ninguna tesela sale de `tile.openstreetmap.org`.
- [ ] Los límites y los niveles de la capa coinciden con lo empaquetado.
- [ ] La numeración de las teselas es la que espera la capa.
- [ ] Hay una corrida sin red que cuenta cero pedidos afuera, y una captura que muestra que el fondo coincide con el tramo.

**Fuentes.** OpenStreetMap Foundation, *Tile Usage Policy*, [operations.osmfoundation.org/policies/tiles/](https://operations.osmfoundation.org/policies/tiles/) consultada el 2026-12-09. Leaflet 1.9.4, documentación de las opciones en su código, etiqueta `v1.9.4` del repositorio público: `bounds` y `maxNativeZoom` en [src/layer/tile/GridLayer.js](https://github.com/Leaflet/Leaflet/blob/v1.9.4/src/layer/tile/GridLayer.js) y `tms` en [src/layer/tile/TileLayer.js](https://github.com/Leaflet/Leaflet/blob/v1.9.4/src/layer/tile/TileLayer.js), consultados el 2026-12-09; el mismo texto trae el `leaflet-src.js` que instala `npm ci`. GDAL, *gdal2tiles*, [gdal.org/en/stable/programs/gdal2tiles.html](https://gdal.org/en/stable/programs/gdal2tiles.html), opciones `--xyz` y `-w`, consultada el 2026-12-09 (es la página de la versión vigente; la corrida usó GDAL 3.8.4). Repositorio de guías: `Ejemplos/Complementos/Mapas/EJ-N9.8-Mapa-Sin-Conexion/` (`src/teselas/generar.py`, `tests/captura.cjs`, `capturas/`, `SALIDA.md`), corrida del 2026-12-09. Plan de Trabajo de la PPS, §2.4, «Tecnología y arquitectura propuestas».

<a id="t-n9-5-2"></a>
### T-N9.5.2 Leaflet en el contenido y el descarte de ArcGIS

Marca PPS: opcional · Escenarios: E5 · Ejemplos: EJ-N9.8 (AC; ver [T-N9.5.1](#t-n9-5-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** Dónde vive el mapa dentro de la app del teléfono, por qué es el mismo Leaflet del panel y qué condición deja afuera a ArcGIS; y a escribir eso en el informe del mapa sin conexión.

**Qué se necesita.** Las de EJ-N9.8 ([T-N9.5.1](#t-n9-5-1)); haber leído la costura por bundle JS, [U-N4.10](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-10), y el mapa como componente aislado, [T-N9.4.3](#t-n9-4-3).

La app de captura de la guía 7 tiene dos partes: el **contenedor nativo**, la aplicación MAUI que se instala en el teléfono, y el **contenido**, la parte Blazor WebAssembly que corre dentro de él en un `HybridWebView` (un control que muestra páginas web dentro de la app) y se actualiza por OTA (marco de referencia, [§9](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario)). El mapa va en el contenido, con Leaflet en JavaScript, como en el panel. Esta sección explica por qué, muestra el código del mapa de EJ-N9.8, que es el mismo para los dos fondos, y deja la plantilla del informe que evalúa la unidad.

#### 2. Definición

**¿Dónde vive, dentro de la app del teléfono, el código que dibuja el tramo sobre su fondo, y con qué se escribe?**

**Respuesta: en el contenido, como JavaScript con Leaflet 1.9.4 empaquetado en un bundle JS, el mismo camino que usa el panel.**

Resuelve dos cosas. El mapa se escribe una vez, con la misma librería, el mismo GeoJSON y las mismas opciones que el panel ([U-N9.4](#u-n9-4)). Y cambiarlo no obliga a publicar otra app en la tienda, porque el contenido se actualiza por OTA. Así lo fija UICascaron, el framework de la guía 7 ([T-N13.3.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-3-1)): el mapa «va en el contenido, con Leaflet en JavaScript dentro del Blazor WebAssembly, por bundle JS». En EJ-N9.8, `mapa.js` recibe el fondo desde afuera. El fondo propio y el de la oficina son dos objetos con la misma forma, y el código del mapa no cambia entre uno y otro (parte 4). Cómo llega un bundle JS a una página Blazor es de la costura, [U-N4.10](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-10); cómo llega el contenido al `HybridWebView`, de [T-N13.3.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-3-1). **Qué no es:** una capacidad nativa del contenedor. El contenedor no dibuja el mapa ni sabe de teselas: si se pidiera el mapa como capacidad nativa, cada cambio del mapa sería un cambio del contenedor y saldría por tienda. Tampoco es el panel en el teléfono: el panel es Blazor en el servidor y, sin red, no hay página ([T-N9.5.1](#t-n9-5-1)).

**¿Qué condición tiene que cumplir la librería del mapa para que el proyecto la acepte, y qué deja afuera?**

**Respuesta: ser de código abierto, sin excepciones. Leaflet lo es, con licencia BSD 2-Clause; ArcGIS Maps SDK, de Esri, no cumple la condición: exige aplicar una licencia de producción antes de publicar la app, y por eso se descarta.**

Resuelve que la elección no dependa de quién la defiende mejor: la condición está escrita antes. El Plan de Trabajo la pone entre las decisiones del organismo: «Código abierto | Sin excepciones: lenguaje, marco de trabajo y librería de mapa» (§2.4). La licencia de Leaflet 1.9.4, en el paquete que instala `npm ci`, empieza «BSD 2-Clause License», y su `package.json` declara `"license": "BSD-2-Clause"`. Su versión, la 1.9.4, es la `latest` del registro de npm. La página de licencias de ArcGIS Maps SDK for .NET dice: «Before you can use your app in production, you are required to apply a production license.» La licencia se aplica con una cuenta de ArcGIS, la vía preferida («The preferred way to license your app is by using an ArcGIS account»), o con una cadena de licencia («One way to apply a production license is to use a license string»); hasta la gratuita, la Lite, «is available for free as a license string». Una librería que necesita una licencia del proveedor para publicar la app no cumple la condición del código abierto, y el temario la descarta por esa razón. Que el SDK sea propietario es una deducción de esa exigencia: la página no lo dice. **Qué no es:** un juicio técnico sobre ArcGIS. Su calidad para trabajar sin conexión no se evaluó aquí: la condición del código abierto lo deja afuera antes. Tampoco es una regla contra los proveedores de teselas. La política de OSM admite «a provider that explicitly allows offline/prefetching» para el fondo ([T-N9.5.1](#t-n9-5-1)); lo que se pide abierto es la librería.

**Lo que sigue abierto.** Si las teselas llegan al teléfono por el canal OTA, con el contenido, o desde el servidor del producto, no está decidido: lo decide UICascaron, y EJ-N9.8 no elige.

Términos de apoyo: **bundle JS** (el único archivo JavaScript en que esbuild junta el código del mapa y Leaflet; [U-N4.10](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-10)); **`HybridWebView`**; **BSD 2-Clause** (una licencia de código abierto que permite usar y redistribuir el código conservando el aviso de derechos); **licencia de producción** (el permiso que exige un proveedor para usar su SDK en una app publicada).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E5 | La cuadrilla ve en el teléfono el mismo mapa que el panel, con el fondo propio | C2: el mapa va en el contenido de la app de captura; en el panel web, en Blazor en el servidor, con el fondo de [T-N9.4.1](#t-n9-4-1) |
| E1, E2, E3, E6 | No aplica: son de la oficina, con el panel o con QGIS | — |
| E4 | No aplica al levantar el sistema; el contenido viaja aparte, por OTA ([U-N13.3](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-3)) | — |
| E7 | Al planificar la app, el informe del mapa sin conexión fija la librería, el origen del fondo y lo que queda abierto antes de escribir código | C3: fuera del compromiso; es de la extensión `X` |

En C1, con el método tradicional, el informe acompaña a la historia de la cuadrilla como decisión registrada. Con SDD, lo que el informe fija (librería, versión, licencia, fondo) entra en la especificación como restricción verificable.

#### 4. Ejemplos concretos

**EJ-N9.8** (ver [T-N9.5.1](#t-n9-5-1)). De él, esta sección usa el código del mapa: `mapa.js` monta Leaflet con el fondo que se le pasa, y la página que hace de contenido elige el fondo. Las versiones, las de EJ-N9.8.

**`package.json`** (el archivo entero), que fija las versiones exactas y obliga a usar Node 22 (con `engine-strict=true` en `.npmrc`):

```json
{
  "name": "tramo-mapa-sin-conexion",
  "version": "0.1.0",
  "private": true,
  "type": "module",
  "engines": {
    "node": ">=22.23.5 <23"
  },
  "scripts": {
    "build": "esbuild src/contenido/mapa.js --bundle --format=esm --outfile=dist/mapa.js && cp node_modules/leaflet/dist/leaflet.css dist/leaflet.css",
    "anfitrion": "node src/anfitrion/servir.mjs"
  },
  "dependencies": {
    "leaflet": "1.9.4"
  },
  "devDependencies": {
    "esbuild": "0.28.2"
  }
}
```

**`src/contenido/mapa.js`** (el archivo entero), el mapa. Es lo que el lector escribe:

```javascript
// EJ-N9.8 · El mapa del contenido: Leaflet 1.9.4 con un fondo que se le pasa desde afuera.
// En la app, este archivo lo empaqueta el bundle JS que carga el Blazor WebAssembly del contenido (la costura de
// U-N4.10); acá lo carga una página HTML mínima, para mirarlo solo.
import L from "leaflet";

// El fondo propio: teselas generadas para el ejemplo, que viajan con el contenido y se piden por una ruta relativa.
// Sólo existen las que se empaquetaron: de la 12 a la 15 de acercamiento y dentro de estos límites.
export const FONDO_PROPIO = {
  url: "teselas/{z}/{x}/{y}.png",
  atribucion: "Fondo de ejemplo propio (ILUSTRATIVO)",
  minNativeZoom: 12,
  maxNativeZoom: 15,
  limites: [[-34.64, -58.42], [-34.58, -58.33]],
};

// Monta el mapa y cuenta las teselas que cargan y las que fallan (window.teselas), para poder mirarlo de afuera.
export function montar(contenedor, { fondo, centro, zoom, conLimites = true }) {
  const mapa = L.map(contenedor, { minZoom: 10, maxZoom: 18 }).setView(centro, zoom);
  const opciones = { attribution: fondo.atribucion, maxZoom: 18 };
  if (fondo.maxNativeZoom !== undefined) {
    // Más cerca que 15, Leaflet estira las teselas de 15; más lejos que 12, achica las de 12.
    opciones.minNativeZoom = fondo.minNativeZoom;
    opciones.maxNativeZoom = fondo.maxNativeZoom;
  }
  if (conLimites && fondo.limites) {
    // Fuera de los límites, Leaflet no pide ninguna tesela: el fondo queda vacío, sin errores.
    opciones.bounds = L.latLngBounds(fondo.limites);
  }
  const teselas = { cargadas: 0, conError: 0 };
  window.teselas = teselas;
  L.tileLayer(fondo.url, opciones)
    .on("tileload", () => teselas.cargadas++)
    .on("tileerror", () => teselas.conError++)
    .addTo(mapa);
  return mapa;
}

// El tramo encima del fondo, como capa GeoJSON (la de U-N9.4).
export function dibujarTramo(mapa, geojson) {
  return L.geoJSON(geojson, { style: { color: "#c62828", weight: 4 } }).addTo(mapa);
}
```

Leaflet pide las coordenadas como `[latitud, longitud]`. GeoJSON las escribe al revés, `[longitud, latitud]`, y `L.geoJSON` las da vuelta solo ([T-N9.4.7](#t-n9-4-7)). Por eso `limites` y `tramo.geojson` muestran los mismos números en distinto orden.

**`src/contenido/index.html`** (el archivo entero), la página que hace de contenido. Con `?fondo=oficina` usa el fondo de OSM, sólo para la falla F1:

```html
<!doctype html>
<html lang="es">
<head>
  <meta charset="utf-8">
  <title>EJ-N9.8 · El mapa del tramo sin conexión</title>
  <link rel="stylesheet" href="leaflet.css">
  <style>
    body { font-family: system-ui, sans-serif; margin: 1rem; }
    #mapa { height: 480px; width: 720px; border: 1px solid #999; }
  </style>
</head>
<body>
  <p id="fondo"></p>
  <div id="mapa" role="region" aria-label="Mapa del tramo"></div>
  <script type="module">
    import { FONDO_PROPIO, montar, dibujarTramo } from "./mapa.js";

    // El fondo «de la oficina»: el servidor de teselas de OpenStreetMap, que pide red y no permite el uso sin
    // conexión. Está acá sólo para la falla provocada (?fondo=oficina): el mapa del contenido usa el propio.
    const FONDO_OFICINA = {
      url: "https://tile.openstreetmap.org/{z}/{x}/{y}.png",
      atribucion: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors',
    };

    const p = new URLSearchParams(location.search);
    const fondo = p.get("fondo") === "oficina" ? FONDO_OFICINA : FONDO_PROPIO;
    // ?lugar=fuera centra el mapa lejos del área empaquetada (un punto cualquiera, 1 grado al oeste y al norte).
    const centro = p.get("lugar") === "fuera" ? [-33.6, -59.4] : [-34.61, -58.375];
    const zoom = Number(p.get("zoom") ?? 14);
    const conLimites = p.get("limites") !== "no";
    document.getElementById("fondo").textContent = `Fondo: ${fondo.url} · zoom ${zoom}`;

    const mapa = montar(document.getElementById("mapa"), { fondo, centro, zoom, conLimites });
    dibujarTramo(mapa, await (await fetch("tramo.geojson")).json());
    window.mapaListo = true;
  </script>
</body>
</html>
```

**`src/contenido/tramo.geojson`** (el archivo entero), el tramo sintético del caso, ILUSTRATIVO:

```json
{
  "type": "FeatureCollection",
  "features": [
    {
      "type": "Feature",
      "properties": { "codigo": "RN99990020" },
      "geometry": { "type": "LineString", "coordinates": [[-58.4, -34.6], [-58.35, -34.62]] }
    }
  ]
}
```

**`src/anfitrion/servir.mjs`**, el servidor de apoyo, sólo con Node, está en la carpeta del ejemplo (no se copia aquí). Hace las veces del contenedor que entrega el contenido: sirve la página, el bundle, el tramo y las teselas desde el disco, y anota cada pedido. No pide nada a otro servidor.

**Paso 2: el bundle** (la segunda orden de [T-N9.5.1](#t-n9-5-1), parte 4; `SALIDA.md`, apartado 5, sin los avisos de npm sobre una versión nueva de npm):

```text
$ node --version
v22.23.5
$ npm ci

added 3 packages in 1s
$ npm ls --depth=0
tramo-mapa-sin-conexion@0.1.0 /ej
+-- esbuild@0.28.2
`-- leaflet@1.9.4

$ npm run build

> tramo-mapa-sin-conexion@0.1.0 build
> esbuild src/contenido/mapa.js --bundle --format=esm --outfile=dist/mapa.js && cp node_modules/leaflet/dist/leaflet.css dist/leaflet.css


  dist/mapa.js  380.7kb

⚡ Done in 16ms
```

El bundle, `dist/mapa.js`, pesa 389.788 bytes y trae Leaflet adentro, así que el contenido no pide la librería a ningún servidor. Con el fondo propio y el de la oficina, el código del mapa fue el mismo. Sólo cambió el objeto que la página le pasa a `montar` (escenas 1 y 2 de [T-N9.5.1](#t-n9-5-1)), y en la escena 2 la atribución cambió con él: «Leaflet | © OpenStreetMap contributors».

#### 5. Preguntas guía

- Si mañana el fondo propio se cambia por el de un proveedor que permite el uso sin conexión, ¿qué archivos de EJ-N9.8 cambian?
  *Pista:* el objeto `FONDO_PROPIO` en `mapa.js` y la primera pregunta de la parte 2; el componente aislado de [T-N9.4.3](#t-n9-4-3).
- Un compañero propone pedir el mapa a UICascaron como capacidad nativa «para que ande más rápido». ¿Qué cambia en cómo se publica cada arreglo del mapa?
  *Pista:* el «qué no es» de la primera pregunta de la parte 2.
- ¿Qué fuente pondrías en el informe para justificar el descarte de ArcGIS, y qué no podés afirmar sobre él?
  *Pista:* segunda pregunta de la parte 2, la respuesta y el «qué no es».
- ¿Qué tenés que escribir en el informe sobre cómo llegan las teselas al teléfono?
  *Pista:* «Lo que sigue abierto», en la parte 2, y la sección «Lo abierto» de la plantilla de la parte 7.
- ¿Por qué `limites` y el GeoJSON del tramo muestran las coordenadas en distinto orden?
  *Pista:* el párrafo después de `mapa.js` en la parte 4.
- ¿Cuándo no aplica? Cuando la app no tiene mapa, o cuando el mapa sólo se usa con señal y el panel alcanza. También cuando el organismo resolviera el cliente móvil de otro modo: el Plan deja abierta «la decisión tecnológica del cliente móvil» (Anexo A.5, Etapa 5).
  *Pista:* la apertura del capítulo, «Para quién».

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Un mapa para el panel y otro, con otra librería, para el teléfono | El mismo Leaflet 1.9.4 y el mismo GeoJSON; cambia sólo el fondo que se pasa |
| «Descartamos ArcGIS porque es peor» | «Descartado por la condición del código abierto del Plan (§2.4); exige aplicar una licencia de producción antes de publicar», con la fuente y la fecha |
| El informe elige si las teselas viajan por OTA o por el servidor | El informe dice que el canal está abierto y quién lo decide |
| `"leaflet": "^1.9.4"` | `"leaflet": "1.9.4"`, con `package-lock.json` y `npm ci` |

**Antipatrones.** Pedir al contenedor nativo una capacidad que el contenido puede resolver. Elegir la librería por una demostración y escribir el motivo después. Afirmar cosas de una plataforma descartada que no se probaron. Copiar el mapa del panel en lugar de reusar su código con otro fondo.

**Puntos clave.**
- El mapa del teléfono va en el contenido, con Leaflet por bundle JS, como en el panel.
- El fondo es un dato que se le pasa al mapa; el código no cambia.
- La librería tiene que ser de código abierto: ArcGIS queda afuera por esa condición.
- El canal de las teselas sigue abierto, y el informe lo dice.

#### 7. Anexo

El artefacto de esta sección, y la evaluación de la unidad, es **el informe del mapa sin conexión**. No tiene archivo propio: su forma se comenta aquí. Es breve, una o dos páginas, y cada afirmación lleva su fuente o su corrida.

| Sección del informe | Pregunta que la completa | Cómo se llena con EJ-N9.8 |
| --- | --- | --- |
| Dónde vive el mapa | ¿En qué parte de la app corre el mapa, y por qué ahí? | En el contenido, con Leaflet por bundle JS (lo fija UICascaron); el contenedor no dibuja |
| La librería | ¿Cuál, en qué versión exacta y con qué licencia? | Leaflet 1.9.4, BSD 2-Clause, fijada en `package.json` |
| El fondo | ¿De dónde salen las teselas, con qué licencia, qué área, qué niveles y cuánto pesan? | La ficha de [T-N9.5.1](#t-n9-5-1), parte 7 |
| Lo que se descarta | ¿Qué alternativa quedó afuera y por qué condición? | ArcGIS Maps SDK: código abierto sin excepciones (Plan, §2.4); exige aplicar una licencia de producción antes de publicar |
| Lo abierto | ¿Qué falta decidir, y quién lo decide? | El canal de las teselas, OTA o servidor del producto: UICascaron |
| La evidencia | ¿Qué corrida lo muestra, con qué versiones y en qué fecha? | `SALIDA.md` de EJ-N9.8, 2026-12-09: sin red, 12 de 12 teselas propias y 0 pedidos afuera |

**Lista de verificación.**
- [ ] El informe nombra la librería con versión exacta y licencia, cada una con su fuente.
- [ ] El origen y la licencia del fondo están anotados, y ninguna tesela sale de `tile.openstreetmap.org`.
- [ ] El descarte de ArcGIS cita la condición y la fuente, sin afirmar lo que no se probó.
- [ ] Lo abierto está escrito como abierto, con quién lo decide.
- [ ] La evidencia es una corrida sin red, con fecha y versiones.
- [ ] Un compañero lo revisó contra esta lista, con fecha.

**Fuentes.** Esri, *License levels and capabilities* (ArcGIS Maps SDK for .NET), [developers.arcgis.com/net/license-and-deployment/license-levels-and-capabilities/](https://developers.arcgis.com/net/license-and-deployment/license-levels-and-capabilities/), consultada el 2026-12-09. Leaflet 1.9.4, [LICENSE](https://github.com/Leaflet/Leaflet/blob/v1.9.4/LICENSE) en la etiqueta `v1.9.4` del repositorio público, consultado el 2026-12-09, y el `package.json` del paquete que instala `npm ci`; registro de npm, [registry.npmjs.org/leaflet](https://registry.npmjs.org/leaflet), `dist-tags`. La política de teselas. Repositorio de guías: `Ejemplos/Complementos/Mapas/EJ-N9.8-Mapa-Sin-Conexion/` (`package.json`, `src/contenido/`, `src/anfitrion/servir.mjs`, `SALIDA.md`), corrida del 2026-12-09. Plan de Trabajo de la PPS, §2.4 y Anexo A.5.

<a id="t-n9-5-3"></a>
### T-N9.5.3 Proximidad

Marca PPS: opcional · Escenarios: E5, E6 · Ejemplos: EJ-N9.9 (AC)

#### 1. Resumen ejecutivo

**Qué se aprende.** A decidir, con una consulta en la base, qué observaciones cercanas describen el mismo problema y cuándo un agente está lo bastante cerca de una zona marcada para avisarle; a tratar las distancias como parámetros y no como normas.

**Qué se necesita.** Docker y la imagen `postgis/postgis:18-3.7` ([U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2)); haber leído el SRC, [T-N9.2.3](#t-n9-2-3); leer SQL simple.

El análisis de proximidad es una de las preguntas típicas de un GIS: qué está cerca de qué. En el caso aparece dos veces. En la revisión de la oficina (E6), las observaciones cercanas y de la misma clasificación se ven agrupadas, para no convertir en dos tareas lo que es un solo bache. En el camino (E5), la app avisa cuando el agente se acerca a una zona de interés que marcó planeamiento. Las dos son la misma pregunta, «¿está a menos de tanto?», con otro número. Los valores por defecto del caso, 50 m para agrupar y 300 m para avisar, son supuestos a calibrar en la primera prueba, no normas (ILUSTRATIVOS). En este complemento los calibra planeamiento, en la revisión de esa prueba y con sus datos (ILUSTRATIVO).

#### 2. Definición

**¿Qué dos observaciones son el mismo bache?**

**Respuesta: dos observaciones de la misma clasificación que están a menos de un radio en metros; las ubicadas sin GPS, por el mojón, si coinciden en ruta, progresiva y clasificación.**

Resuelve que la revisión no abra dos reparaciones donde hay un solo problema. Son dos condiciones, y faltar una cambia el resultado. Cerca: el radio se aplica en un sistema métrico. En EJ-N9.9 se mide en EPSG:5348 (el sistema de la faja 6 de Argentina, en metros, ILUSTRATIVO como en [T-N9.2.3](#t-n9-2-3)). Con 50 m, las observaciones 1 y 2, a 30 m, quedan juntas. Con el radio sobre los grados de EPSG:4326 (falla F1), «50» son 50 grados, porque la función mide en la unidad del sistema («Distances are Cartesian distances in the units of the SRID.»), y los seis baches con GPS, incluida la 7, a 1,5 km de la 6, caen en un solo grupo: el mismo error de unidad que el largo en grados de [T-N9.2.3](#t-n9-2-3). De la misma clasificación: la fisura 3 está a 10 m del bache 1 y queda sola. Sin separar por clasificación (falla F2), cae en el grupo de los baches. Las observaciones sin GPS no tienen geometría: se agrupan por igualdad de ruta, progresiva y clasificación, en una rama aparte. Si todo va por la misma consulta (falla F3), quedan sin grupo. El **mojón** es el poste que marca la progresiva sobre la ruta. **Qué no es:** dos baches cercanos de distinta clasificación. Una fisura a 10 m de un bache es otro problema, aunque estén en el mismo lugar. Tampoco es «mismo tramo»: dos observaciones del mismo tramo pueden estar a un kilómetro y medio, como la 6 y la 7.

**¿Quedan juntas dos observaciones que están a más del radio?**

**Respuesta: sí, si otra observación las une: el agrupamiento por radio encadena.**

Resuelve una sorpresa de la primera prueba. `ST_ClusterWithinWin`, la función de PostGIS que usa el ejemplo, devuelve «a cluster number for each input geometry», con esta condición: «each geometry is within the specified distance of at least one other geometry in the same cluster». Basta estar cerca de una del grupo, no de todas. En EJ-N9.9, la 4 y la 6 están a 80 m y quedan juntas con 50 m, por la 5, que está a 40 m de cada una. Con 20 m, cada observación con GPS queda sola: el radio se cambia en la llamada, `grupos(20)`, sin tocar la consulta. Con 100 m, los grupos son los mismos que con 50, pero eso depende de estos datos y no es una regla. **Qué no es:** la regla «todas a menos del radio entre sí». Si el caso la pidiera, esta función no la cumple, y habría que escribir otra. El ejemplo no decide cuál de las dos es la regla del caso: eso lo dice la revisión con datos de la primera prueba (SIN VERIFICAR). `ST_ClusterDBSCAN` con `minpoints => 1` dio los mismos grupos sobre estos datos (`tests/comprobar.sql`); que encadene igual con cualquier dato no se comprobó aquí (SIN VERIFICAR).

**¿Cuándo le avisa la app al agente que se acerca a una zona que marcó planeamiento?**

**Respuesta: cuando la distancia entre su posición y la zona, medida en metros, es menor que la distancia de aviso de esa zona, 300 m por defecto.**

Resuelve que el agente no pase de largo una zona que había que verificar. Es la misma pregunta del agrupamiento con otro número, y el número vive en la zona (`aviso_m`), no en el código. En EJ-N9.9, `ST_DWithin` (la función que responde «¿están a menos de tanto?») avisó a 299 m y a 150 m, y no avisó a 301 m ni a 450 m. A 60 km/h, 300 m son 18 s de anticipación: la cuenta está en la corrida. **Qué no es:** el agrupamiento, aunque use la misma medida. El aviso compara una posición con una zona; el agrupamiento compara observaciones entre sí. Tampoco es una geocerca del teléfono: aquí se calcula en la base para mostrar la regla. Dónde se calcula en la app, en el contenido o en el contenedor, es de la guía 7, y allí queda A CONSTRUIR: el contenedor nativo de la `v0.5.3` no da ubicación ([T-N13.4.4](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-4-4)).

Términos de apoyo: **análisis de proximidad** (preguntar qué está cerca de qué); **función de ventana** (una función de SQL que calcula sobre un grupo de filas sin juntarlas; `OVER (PARTITION BY …)` dice el grupo); **`ST_Transform`** (pasa una geometría de un SRC a otro); **`ST_DWithin`**; **DBSCAN** (un método de agrupamiento por densidad; con `minpoints` 1, todo punto forma o integra un grupo).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E5 | El aviso por cercanía a una zona de interés, con la distancia en la zona | C2: en la app de captura, sin señal, el aviso tiene que resolverse en el teléfono; dónde, es de la guía 7 |
| E6 | Los grupos de la revisión: cercanas y de la misma clasificación, con el radio como parámetro | C5: las observaciones sin GPS se agrupan por mojón; un dato que falta no las borra |
| E1, E2 | No aplica: el alta de un tramo o de un bacheo no agrupa ni avisa | — |
| E3 | No aplica: el técnico corrige geometría en QGIS; no agrupa observaciones | — |
| E4 | No aplica: la consulta no agrega nada que levantar; corre en el PostGIS del caso | — |
| E7 | Al planificar, el radio y la distancia de aviso se registran como supuestos, con quién los calibra y cuándo | C3: fuera del compromiso; es de la extensión `X` |

En C1, con el método tradicional, «dos baches a menos de 50 m se ven en un grupo; una fisura cercana, no» es un criterio de aceptación de la historia de revisión (ILUSTRATIVO). Con SDD, el criterio va en la especificación con el radio como parámetro, y `tests/comprobar.sql` es su prueba.

#### 4. Ejemplos concretos

**EJ-N9.9 (AC).** Demuestra qué observaciones se agrupan con un radio en metros y la misma clasificación, que el radio es un parámetro, que el agrupamiento encadena, y cuándo avisa la app por cercanía. Fallas provocadas: F1, el radio en grados; F2, sin separar por clasificación; F3, las observaciones por mojón en la misma consulta. Precondiciones: Docker Engine y la imagen de abajo. Resultado esperado: con 50 m, los grupos `{1,2}`, `{3}`, `{4,5,6}` y `{7}`, y por mojón `{8,9}`, `{10}` y `{11}`; el aviso a 299 m sí y a 301 m no; «todas en verde». Dónde: `Ejemplos/Complementos/Mapas/EJ-N9.9-Agrupar-Por-Radio/` del repositorio de guías (`README.md`, `src/`, `tests/`, `paso.sh`, `correr.sh` y `SALIDA.md`; revisión `e06c32b`), corrida del 2026-12-09 con `postgis/postgis:18-3.7` (digest `sha256:d15ce495…1269`; PostgreSQL 18.7 y PostGIS 3.7.0) y Docker Engine 29.10.1, en un contenedor sin red.

Todos los datos son ILUSTRATIVOS: el tramo es el sintético `RN99990020`, y cada observación se ubica a una distancia elegida en metros desde un punto del tramo, para que cada grupo se pueda comprobar a mano. «Observación» y «clasificación» son nombres de este ejemplo: el diccionario de datos v1 del caso no los trae. La observación es lo que el marco llama hallazgo ([§9](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario)).

**Cómo se corre.** Desde la raíz del repositorio de guías:

```bash
bash Ejemplos/Complementos/Mapas/EJ-N9.9-Agrupar-Por-Radio/correr.sh
```

`correr.sh` abre un solo contenedor, sin red, con la carpeta montada en sólo lectura, y le pasa una contraseña generada para esa corrida. Desde la carpeta del ejemplo, a mano:

```bash
export POSTGRES_PASSWORD=$(head -c 16 /dev/urandom | od -An -tx1 | tr -d ' \n')
docker run --rm --name guias-ej-n9-9 --network none -v "$PWD":/ej:ro \
  -e POSTGRES_PASSWORD -e POSTGRES_DB=viales postgis/postgis:18-3.7 bash /ej/paso.sh
```

La imagen arranca como `root` y baja sola al usuario `postgres`: por eso aquí no va `--user`. Para probar otro radio: la carpeta se monta en sólo lectura y la base se apaga al terminar, así que el cambio se hace antes, en el archivo. Se cambia el número de una llamada de `src/agrupar.sql`, por ejemplo `SELECT * FROM grupos(100);` por `SELECT * FROM grupos(35);`, y se vuelve a correr `correr.sh`. Ese radio no se corrió.

**`paso.sh`** (el archivo entero), lo que corre dentro del contenedor: arranca PostgreSQL con el arranque de la propia imagen, corre los cuatro archivos SQL y lo apaga:

```bash
#!/bin/bash
# EJ-N9.9 · Lo que corre DENTRO del contenedor de PostGIS: arranca PostgreSQL con el arranque de la
# propia imagen, corre los cuatro archivos SQL y lo apaga. El contenedor termina solo.
set -u
echo "== contenedor $(hostname) · $(date -u +%FT%TZ)"
docker-entrypoint.sh postgres > /tmp/postgres.log 2>&1 &
PID=$!
for _ in $(seq 1 90); do pg_isready -q -h 127.0.0.1 -U postgres && break; sleep 1; done
pg_isready -h 127.0.0.1 -U postgres
psql -U postgres -d viales -Atc "select 'PostgreSQL ' || current_setting('server_version') || ' · PostGIS ' || postgis_lib_version()"

RC=0
correr() {  # correr <archivo> [opciones de psql]
  local f=$1; shift
  echo; echo "######## $f"
  psql -U postgres -d viales "$@" -f "/ej/$f"; local r=$?
  echo "rc de psql ($f): $r"
  return $r
}
correr src/capas.sql   -v ON_ERROR_STOP=1 || RC=1
correr src/agrupar.sql -v ON_ERROR_STOP=1 || RC=1
correr src/fallas.sql                       # sin ON_ERROR_STOP: las fallas son a propósito
correr tests/comprobar.sql -v ON_ERROR_STOP=1 || RC=1
[ $RC -ne 0 ] && { echo "-- últimas líneas del registro de postgres:"; tail -n 5 /tmp/postgres.log; }

kill -INT $PID; wait $PID
echo "== fin (postgres apagado) · rc $RC"
exit $RC
```

**`src/capas.sql`** (el archivo entero), las capas y los datos. Se guarda en 4326 y se mide en 5348, como en EJ-N9.2:

```sql
-- EJ-N9.9 · Las capas y las observaciones del ejemplo. Todo ILUSTRATIVO: el tramo usa la línea del de EJ-N6.6 (allí, RN99990040), y las
-- observaciones se ubican a una distancia conocida, en metros, para que cada agrupamiento se pueda comprobar a mano.
-- Se guarda en EPSG:4326 (grados) y se mide en EPSG:5348 (POSGAR 2007, faja 6, metros), como en EJ-N9.2.
\echo == capas.sql: la extensión, el tramo, las observaciones y una zona de interés
CREATE EXTENSION IF NOT EXISTS postgis;

CREATE TABLE tramo (
    codigo    text PRIMARY KEY,
    geometria geometry(LineString, 4326)
);
INSERT INTO tramo VALUES ('RN99990020', ST_GeomFromText('LINESTRING(-58.4 -34.6, -58.35 -34.62)', 4326));

-- Un punto sobre el tramo: a la fracción «f» del dibujo, corrido «este_m» y «norte_m» metros.
-- Se calcula en 5348, donde la unidad es el metro, y se guarda en 4326.
CREATE FUNCTION sobre_el_tramo(f float8, este_m float8 DEFAULT 0, norte_m float8 DEFAULT 0)
RETURNS geometry(Point, 4326) LANGUAGE sql STABLE AS $$
    SELECT ST_Transform(
             ST_Translate(ST_LineInterpolatePoint(ST_Transform(geometria, 5348), f), este_m, norte_m),
             4326)::geometry(Point, 4326)
    FROM tramo WHERE codigo = 'RN99990020'
$$;

-- Una observación se ubica con el GPS (geometria) o, sin GPS, por el mojón: ruta y progresiva.
CREATE TABLE observacion (
    id            int PRIMARY KEY,
    clasificacion text NOT NULL,
    geometria     geometry(Point, 4326),
    ruta          text,
    progresiva    numeric(9,3),
    CHECK (geometria IS NOT NULL OR (ruta IS NOT NULL AND progresiva IS NOT NULL))
);

INSERT INTO observacion (id, clasificacion, geometria) VALUES
    (1, 'bache',  sobre_el_tramo(0.20)),
    (2, 'bache',  sobre_el_tramo(0.20, 30, 0)),   -- a 30 m de la 1
    (3, 'fisura', sobre_el_tramo(0.20, 0, 10)),   -- a 10 m de la 1, pero de otra clasificación
    (4, 'bache',  sobre_el_tramo(0.50)),
    (5, 'bache',  sobre_el_tramo(0.50, 0, 40)),   -- a 40 m de la 4
    (6, 'bache',  sobre_el_tramo(0.50, 0, 80)),   -- a 40 m de la 5 y a 80 m de la 4
    (7, 'bache',  sobre_el_tramo(0.80));          -- sola
INSERT INTO observacion (id, clasificacion, ruta, progresiva) VALUES
    (8,  'bache',  'RN9999', 3.250),
    (9,  'bache',  'RN9999', 3.250),
    (10, 'fisura', 'RN9999', 3.250),
    (11, 'bache',  'RN9999', 3.300);

-- La zona de interés que marca planeamiento, con su distancia de aviso (300 m por defecto: un supuesto a calibrar).
CREATE TABLE zona_interes (
    id        int PRIMARY KEY,
    nota      text NOT NULL,
    geometria geometry(Point, 4326) NOT NULL,
    aviso_m   int NOT NULL DEFAULT 300 CHECK (aviso_m > 0)
);
INSERT INTO zona_interes (id, nota, geometria) VALUES (1, 'verificar el bache del relevamiento anterior', sobre_el_tramo(0.30));

-- Dónde está el agente: cuatro posiciones sobre el mismo eje este-oeste que la zona, a 450, 301, 299 y 150 m.
CREATE TABLE posicion_agente (
    id        int PRIMARY KEY,
    geometria geometry(Point, 4326) NOT NULL
);
INSERT INTO posicion_agente VALUES
    (1, sobre_el_tramo(0.30, -450, 0)),
    (2, sobre_el_tramo(0.30, -301, 0)),
    (3, sobre_el_tramo(0.30, -299, 0)),
    (4, sobre_el_tramo(0.30, -150, 0));

SELECT f_table_name AS capa, type AS tipo, srid FROM geometry_columns ORDER BY 1;
```

**`src/agrupar.sql`** (el archivo entero), la regla. Es lo que el lector escribe:

```sql
-- EJ-N9.9 · Agrupar por radio y avisar por cercanía.
\echo == agrupar.sql
\pset footer off

-- La regla del caso: se agrupan las observaciones cercanas Y de la misma clasificación; las ubicadas por mojón,
-- si coinciden en ruta, progresiva y clasificación. El radio es un parámetro: se cambia sin tocar la consulta.
CREATE FUNCTION grupos(radio_m float8)
RETURNS TABLE (grupo text, clasificacion text, ids int[], como text) LANGUAGE sql STABLE AS $$
    WITH por_gps AS (
        SELECT id, clasificacion,
               -- ST_ClusterWithinWin: dos puntos quedan en el mismo grupo si están a menos de radio_m,
               -- directamente o a través de otros (encadenado). Se mide en 5348: metros.
               ST_ClusterWithinWin(ST_Transform(geometria, 5348), radio_m)
                   OVER (PARTITION BY clasificacion) AS n
        FROM observacion WHERE geometria IS NOT NULL
    )
    SELECT 'gps ' || clasificacion || ' ' || n, clasificacion, array_agg(id ORDER BY id), 'radio ' || radio_m || ' m'
    FROM por_gps GROUP BY clasificacion, n
    UNION ALL
    SELECT 'mojón ' || ruta || ' km ' || progresiva || ' ' || clasificacion, clasificacion, array_agg(id ORDER BY id),
           'misma ruta, progresiva y clasificación'
    FROM observacion WHERE geometria IS NULL GROUP BY ruta, progresiva, clasificacion
    ORDER BY 3
$$;

\echo
\echo -- 1 · las distancias que importan, en metros (5348 y elipsoide)
SELECT a.id AS de, b.id AS a, a.clasificacion || ' / ' || b.clasificacion AS clasificaciones,
       round(ST_Distance(ST_Transform(a.geometria, 5348), ST_Transform(b.geometria, 5348))::numeric, 2) AS m_5348,
       round(ST_Distance(a.geometria::geography, b.geometria::geography)::numeric, 2) AS m_geography
FROM observacion a JOIN observacion b ON (a.id, b.id) IN ((1,2), (1,3), (4,5), (5,6), (4,6), (6,7))
ORDER BY 1, 2;

\echo
\echo -- 2 · radio 50 m, el valor por defecto (un supuesto a calibrar)
SELECT * FROM grupos(50);

\echo
\echo -- 3 · el mismo pedido con radio 20 m: se cambia el número, no la consulta
SELECT * FROM grupos(20);

\echo
\echo -- 4 · radio 100 m
SELECT * FROM grupos(100);

\echo
\echo -- 5 · el aviso por cercanía: ¿el agente está a menos de la distancia de aviso de la zona?
SELECT p.id AS posicion, z.aviso_m,
       round(ST_Distance(ST_Transform(p.geometria, 5348), ST_Transform(z.geometria, 5348))::numeric, 2) AS m_5348,
       ST_DWithin(ST_Transform(p.geometria, 5348), ST_Transform(z.geometria, 5348), z.aviso_m) AS avisa
FROM posicion_agente p CROSS JOIN zona_interes z ORDER BY 1;

\echo
\echo -- 6 · cuánto anticipa el aviso: 300 m a 60 km/h, en segundos
SELECT 300 / (60 / 3.6) AS segundos_a_60_kmh;
```

**La salida de `agrupar.sql`** (`SALIDA.md`, apartado 5; se omiten la salida de 20 m, en la que cada observación con GPS queda sola, y la de 100 m, igual a la de 50):

```text
-- 1 · las distancias que importan, en metros (5348 y elipsoide)
 de | a | clasificaciones | m_5348  | m_geography 
----+---+-----------------+---------+-------------
  1 | 2 | bache / bache   |   30.00 |       29.99
  1 | 3 | bache / fisura  |   10.00 |       10.00
  4 | 5 | bache / bache   |   40.00 |       39.99
  4 | 6 | bache / bache   |   80.00 |       79.98
  5 | 6 | bache / bache   |   40.00 |       39.99
  6 | 7 | bache / bache   | 1564.17 |     1563.87

-- 2 · radio 50 m, el valor por defecto (un supuesto a calibrar)
            grupo             | clasificacion |   ids   |                  como                  
------------------------------+---------------+---------+----------------------------------------
 gps bache 1                  | bache         | {1,2}   | radio 50 m
 gps fisura 0                 | fisura        | {3}     | radio 50 m
 gps bache 0                  | bache         | {4,5,6} | radio 50 m
 gps bache 2                  | bache         | {7}     | radio 50 m
 mojón RN9999 km 3.250 bache  | bache         | {8,9}   | misma ruta, progresiva y clasificación
 mojón RN9999 km 3.250 fisura | fisura        | {10}    | misma ruta, progresiva y clasificación
 mojón RN9999 km 3.300 bache  | bache         | {11}    | misma ruta, progresiva y clasificación

-- 5 · el aviso por cercanía: ¿el agente está a menos de la distancia de aviso de la zona?
 posicion | aviso_m | m_5348 | avisa 
----------+---------+--------+-------
        1 |     300 | 450.00 | f
        2 |     300 | 301.00 | f
        3 |     300 | 299.00 | t
        4 |     300 | 150.00 | t

-- 6 · cuánto anticipa el aviso: 300 m a 60 km/h, en segundos
  segundos_a_60_kmh  
---------------------
 18.0000000000000000
```

La columna `m_geography` mide sobre el elipsoide, sin proyectar: a lo sumo 0,3 m menos que 5348 (en el par 6–7). Para un radio de 50 m, la diferencia no cambia ningún grupo de estos datos. El número del grupo (`bache 1`, `bache 0`) es un rótulo de la función: no se guarda ni se compara entre corridas.

**`src/fallas.sql`** (el archivo entero). Cada falla cambia una sola cosa de la consulta de `agrupar.sql`:

```sql
-- EJ-N9.9 · Fallas provocadas: cada una cambia UNA cosa de la consulta buena (src/agrupar.sql).
\echo == fallas.sql
\pset footer off

\echo
\echo -- F1 · el radio en el sistema guardado (4326): «50» son 50 grados, no 50 metros
SELECT clasificacion, n AS grupo, array_agg(id ORDER BY id) AS ids
FROM (SELECT id, clasificacion, ST_ClusterWithinWin(geometria, 50) OVER (PARTITION BY clasificacion) AS n
      FROM observacion WHERE geometria IS NOT NULL) g
GROUP BY clasificacion, n ORDER BY 3;

\echo
\echo -- F2 · sin separar por clasificación: la fisura 3 cae en el grupo de los baches 1 y 2
SELECT n AS grupo, array_agg(id ORDER BY id) AS ids, array_agg(DISTINCT clasificacion) AS clasificaciones
FROM (SELECT id, clasificacion, ST_ClusterWithinWin(ST_Transform(geometria, 5348), 50) OVER () AS n
      FROM observacion WHERE geometria IS NOT NULL) g
GROUP BY n ORDER BY 2;

\echo
\echo -- F3 · todas las observaciones a la misma ventana: las ubicadas por mojón no tienen geometría y quedan sin grupo
SELECT id, clasificacion, ruta, progresiva,
       ST_ClusterWithinWin(ST_Transform(geometria, 5348), 50) OVER (PARTITION BY clasificacion) AS grupo
FROM observacion ORDER BY id;
```

**La salida de las fallas** (`SALIDA.md`, apartado 5):

```text
-- F1 · el radio en el sistema guardado (4326): «50» son 50 grados, no 50 metros
 clasificacion | grupo |      ids      
---------------+-------+---------------
 bache         |     0 | {1,2,4,5,6,7}
 fisura        |     0 | {3}

-- F2 · sin separar por clasificación: la fisura 3 cae en el grupo de los baches 1 y 2
 grupo |   ids   | clasificaciones 
-------+---------+-----------------
     0 | {1,2,3} | {bache,fisura}
     1 | {4,5,6} | {bache}
     2 | {7}     | {bache}

-- F3 · todas las observaciones a la misma ventana: las ubicadas por mojón no tienen geometría y quedan sin grupo
 id | clasificacion |  ruta  | progresiva | grupo 
----+---------------+--------+------------+-------
  1 | bache         |        |            |     1
  2 | bache         |        |            |     1
  3 | fisura        |        |            |     0
  4 | bache         |        |            |     3
  5 | bache         |        |            |     3
  6 | bache         |        |            |     3
  7 | bache         |        |            |     4
  8 | bache         | RN9999 |      3.250 |      
  9 | bache         | RN9999 |      3.250 |      
 10 | fisura        | RN9999 |      3.250 |      
 11 | bache         | RN9999 |      3.300 |      
```

**`tests/comprobar.sql`** (el archivo entero), las comprobaciones. Si una no se cumple, `psql` termina con error:

```sql
-- EJ-N9.9 · Comprobaciones: si alguna no se cumple, psql termina con error (ON_ERROR_STOP).
\echo == comprobar.sql
CREATE FUNCTION grupos_como_texto(radio_m float8) RETURNS text LANGUAGE sql STABLE AS $$
    SELECT string_agg(array_to_string(ids, ','), ' | ' ORDER BY ids) FROM grupos(radio_m)
$$;

DO $$
DECLARE
    t text; d float8; n int;
BEGIN
    -- Las distancias del armado son las pedidas (en 5348, con 1 cm de tolerancia).
    SELECT ST_Distance(ST_Transform(a.geometria, 5348), ST_Transform(b.geometria, 5348)) INTO d
    FROM observacion a, observacion b WHERE a.id = 4 AND b.id = 6;
    IF abs(d - 80) > 0.01 THEN RAISE EXCEPTION 'distancia 4-6: se esperaban 80 m, da %', d; END IF;

    -- Radio 50: 1 y 2 juntas (30 m); 3 sola (otra clasificación, a 10 m); 4, 5 y 6 juntas por encadenamiento
    -- (4 y 6 están a 80 m); 7 sola; por mojón, 8 y 9 juntas, 10 sola (fisura) y 11 sola (otra progresiva).
    t := grupos_como_texto(50);
    IF t <> '1,2 | 3 | 4,5,6 | 7 | 8,9 | 10 | 11' THEN RAISE EXCEPTION 'radio 50: %', t; END IF;

    -- Radio 20: ninguna observación con GPS queda con otra.
    t := grupos_como_texto(20);
    IF t <> '1 | 2 | 3 | 4 | 5 | 6 | 7 | 8,9 | 10 | 11' THEN RAISE EXCEPTION 'radio 20: %', t; END IF;

    -- ST_ClusterDBSCAN con minpoints 1 da los mismos grupos que ST_ClusterWithinWin sobre estos datos.
    -- Cada par de observaciones está junto con un método si y sólo si lo está con el otro.
    SELECT count(*) INTO n FROM (
        SELECT id, clasificacion,
               ST_ClusterWithinWin(ST_Transform(geometria, 5348), 50) OVER w AS a,
               ST_ClusterDBSCAN(ST_Transform(geometria, 5348), eps => 50, minpoints => 1) OVER w AS b
        FROM observacion WHERE geometria IS NOT NULL
        WINDOW w AS (PARTITION BY clasificacion)) p
    JOIN (
        SELECT id, clasificacion,
               ST_ClusterWithinWin(ST_Transform(geometria, 5348), 50) OVER w AS a,
               ST_ClusterDBSCAN(ST_Transform(geometria, 5348), eps => 50, minpoints => 1) OVER w AS b
        FROM observacion WHERE geometria IS NOT NULL
        WINDOW w AS (PARTITION BY clasificacion)) q
      ON p.clasificacion = q.clasificacion AND p.id < q.id
    WHERE (p.a = q.a) <> (p.b = q.b);
    IF n <> 0 THEN RAISE EXCEPTION 'DBSCAN (minpoints 1) y ClusterWithinWin difieren en % pares', n; END IF;

    -- El aviso: a 299 m avisa, a 301 m no.
    SELECT count(*) INTO n FROM posicion_agente p, zona_interes z
    WHERE ST_DWithin(ST_Transform(p.geometria, 5348), ST_Transform(z.geometria, 5348), z.aviso_m);
    IF n <> 2 THEN RAISE EXCEPTION 'avisos: se esperaban 2 (299 y 150 m), hay %', n; END IF;
    PERFORM 1 FROM posicion_agente p, zona_interes z
    WHERE p.id = 2 AND ST_DWithin(ST_Transform(p.geometria, 5348), ST_Transform(z.geometria, 5348), z.aviso_m);
    IF FOUND THEN RAISE EXCEPTION 'la posición a 301 m no tendría que avisar'; END IF;

    RAISE NOTICE 'comprobar.sql: todas en verde';
END $$;
```

En la corrida, la comprobación terminó con «NOTICE: comprobar.sql: todas en verde» y el contenedor, con salida 0. Lo que el ejemplo no muestra: el índice espacial, el rendimiento con muchas observaciones y la pantalla de revisión.

#### 5. Preguntas guía

- ¿Por qué la 4 y la 6, a 80 m, quedan en el mismo grupo con un radio de 50 m? ¿Qué tendría que pedir la regla para separarlas?
  *Pista:* parte 2, segunda pregunta, y la tabla de distancias de la parte 4.
- Un compañero escribe `ST_ClusterWithinWin(geometria, 50)` sobre la columna guardada y obtiene un solo grupo. ¿Qué pasó?
  *Pista:* falla F1 en la parte 4; el SRC de [T-N9.2.3](#t-n9-2-3).
- Una fisura y un bache a 10 m, ¿van a la misma tarea correctiva?
  *Pista:* parte 2, primera pregunta, y la falla F2.
- ¿Qué pasa con las observaciones cargadas por mojón si la consulta sólo mira la geometría?
  *Pista:* falla F3 y la segunda rama de `grupos` en `agrupar.sql`.
- ¿De dónde salen los 50 m y los 300 m, y quién los cambia?
  *Pista:* parte 1, último párrafo; la columna `aviso_m` de `capas.sql` y la llamada `grupos(20)`.
- ¿Cuándo no se agrupan dos observaciones cercanas?
  *Pista:* parte 2, primera pregunta: las dos condiciones y la rama por mojón; y los grupos por mojón de la salida de 50 m.
- ¿Cuándo no aplica? Cuando cada observación ya llega con el problema identificado, por ejemplo con un código de activo único, y no hace falta inferir por la distancia; o cuando lo cargado es tan poco que la revisión lo ve sin ayuda (criterio de este complemento).
  *Pista:* la fila E6 de la parte 3.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `ST_ClusterWithinWin(geometria, 50)` sobre 4326 | El radio sobre una geometría en un SRC métrico, con la unidad dicha |
| Un solo agrupamiento para todas las clasificaciones | `PARTITION BY clasificacion` |
| «50 m» escrito dentro de la consulta como si fuera una norma | El radio como parámetro, registrado como supuesto con quién lo calibra |
| Las observaciones sin GPS desaparecen del resultado | Una rama por mojón: ruta, progresiva y clasificación |
| Se prueba con datos al azar y se mira si «parece bien» | Datos ubicados a distancias conocidas y una comprobación que falla si un grupo cambia |

**Antipatrones.** Presentar 50 m o 300 m como norma. Dar por sentado que «a menos de 50 m» quiere decir «todas a menos de 50 m entre sí». Medir en grados. Confiar en el número de grupo entre corridas. Agrupar sin mirar la clasificación porque «están en el mismo lugar».

**Puntos clave.**
- El mismo bache: cerca, en metros, y de la misma clasificación.
- El agrupamiento por radio encadena: basta estar cerca de una del grupo.
- El radio y la distancia de aviso son parámetros, supuestos a calibrar.
- Sin GPS no hay radio: se agrupa por ruta, progresiva y clasificación.

#### 7. Anexo

El artefacto de esta sección es la regla de agrupamiento y aviso, tal como se registra para la revisión. Su ficha:

| Campo | Pregunta que lo completa | En EJ-N9.9 |
| --- | --- | --- |
| Radio | ¿Cuántos metros, y quién lo calibra y cuándo? | 50 m por defecto; parámetro de `grupos(radio_m)`; supuesto a calibrar por planeamiento en la revisión de la primera prueba (ILUSTRATIVO) |
| SRC de la medida | ¿En qué sistema se mide, y está en metros? | EPSG:5348 (ILUSTRATIVO); se guarda en 4326 |
| Condición de clase | ¿Qué tiene que coincidir, además de la distancia? | La clasificación |
| Sin GPS | ¿Cómo se agrupan las observaciones sin geometría? | Igual ruta, progresiva y clasificación |
| Encadenado | ¿Basta estar cerca de una del grupo, o de todas? | De una: `ST_ClusterWithinWin` encadena |
| Distancia de aviso | ¿Dónde vive el valor y cuánto anticipa? | En la zona, `aviso_m`, 300 m por defecto: 18 s a 60 km/h; se calibra como el radio |
| Prueba | ¿Qué comprobación falla si la regla cambia? | `tests/comprobar.sql` |

**Lista de verificación.**
- [ ] El radio y la distancia de aviso están en metros, con su SRC.
- [ ] La regla separa por clasificación y trata las observaciones sin GPS.
- [ ] Está dicho si el agrupamiento encadena.
- [ ] Los valores figuran como supuestos, con quién los calibra y cuándo.
- [ ] Una comprobación con datos a distancias conocidas falla si un grupo cambia.

**Fuentes.** PostGIS, *ST_ClusterWithinWin*, [postgis.net/docs/ST_ClusterWithinWin.html](https://postgis.net/docs/ST_ClusterWithinWin.html) («Availability: 3.4.0»), consultada el 2026-12-09. Repositorio de guías: `Ejemplos/Complementos/Mapas/EJ-N9.9-Agrupar-Por-Radio/` (`src/`, `tests/comprobar.sql`, `paso.sh`, `SALIDA.md`), corrida del 2026-12-09.
