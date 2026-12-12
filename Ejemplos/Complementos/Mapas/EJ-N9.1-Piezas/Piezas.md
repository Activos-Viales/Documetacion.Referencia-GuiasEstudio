# Las piezas del mapa: qué muestra y qué gestiona

La tabla clasifica cada pieza del proyecto de relevamiento de tramos viales. Hay dos clases:

- **API de mapas** (o servicio de mapas): muestra dónde está algo sobre un fondo cartográfico, sin que el proyecto tenga que construir la cartografía.
- **GIS** (o SIG, sistema de información geográfica): guarda, gestiona, relaciona y analiza información que tiene ubicación.

Una pieza que no hace ninguna de las dos cosas es **ninguna**. En ese caso, la columna «Por qué» dice qué hace.

## 1. La tabla

| Pieza | Qué hace en el proyecto | Clase | Por qué: la necesidad que cubre | Capa del esquema (§2) | Dónde está en esta solución | Qué no es |
| --- | --- | --- | --- | --- | --- | --- |
| **Leaflet 1.9.4** (biblioteca de JavaScript) | Dibuja cada tramo como una línea sobre el mapa del panel | API de mapas, del lado del navegador | Mostrar dónde está un tramo, sin escribir el dibujo de un mapa | Aplicación → servicios de mapas | `Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/package.json` (la dependencia); el mapa completo, en EJ-N9.6 | No guarda ni analiza. Tampoco sabe si un tramo está vigente: lo que dibuja se lo pasa el panel |
| **Teselas de OpenStreetMap** (el fondo de calles) | Pone las calles y los lugares debajo de los tramos | Servicio de mapas (el proveedor del fondo) | Que quien mira reconozca dónde está el tramo | Servicios de mapas | Todavía no: EJ-N4.21 dibuja sin fondo. El fondo entra en EJ-N9.6, con la atribución visible | No es una base del proyecto. Su servidor público tiene una política de uso: la tratan U-N9.4 y U-N9.5 |
| **El componente de mapa del panel** (`MapaTramo`, en Blazor) | Aloja a Leaflet en el panel y le pasa los tramos | Ninguna: es la aplicación que usa la API de mapas | Es el «visualizador rápido» que pide el organismo: un mapa de consulta, «sin análisis ni edición» | Aplicación | `Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/src/EJ-N4.21.Tramos.Mapa/MapaTramo.razor` | No edita geometrías: eso se hace en QGIS |
| **La API .NET** (ASP.NET Core, el marco de .NET para servicios web) | Expone los tramos, con su geometría, a quien los pide | Ninguna: es el backend del proyecto | Entregar sólo lo que el mapa debe ver (lo vigente) y aplicar las reglas del caso | Backend / API | La geometría del tramo, en `Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/src/EJ-N2.10.Tramos.Domain/Tramo.cs`; la capa que lee el mapa, en EJ-N9.5 | No dibuja ni analiza: entrega datos |
| **NetTopologySuite 2.6.0 y su traductor para Npgsql 10.0.3** (paquetes NuGet) | Representan la línea del tramo en C# (`LineString`) y la traducen a las columnas de PostGIS | Ninguna: son una biblioteca de geometría | Que el código de C# tenga un tipo para la geometría | Backend / API → base | `Directory.Packages.props` (raíz) y `Tramo.cs` de EJ-N2.10 | No son un GIS: no guardan nada por su cuenta |
| **PostgreSQL con PostGIS** (imagen `postgis/postgis:18-3.7`) | Guarda la geometría de cada tramo, la mide en metros y hace cumplir las reglas del dato | GIS: la base de datos espacial | Que la geometría quede guardada una sola vez y que la base la mida y la cruce | Base de datos espacial | `Ejemplos/Complementos/Entorno/EJ-N6.6/correr.sh` y `Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/compose.yaml`; la columna `geometry(LineString, 4326)`, en EJ-N2.10 | No muestra un mapa a nadie |
| **QGIS 3.44.16 LTR** (programa de escritorio) | El técnico crea y corrige la geometría de un tramo; el organismo consulta y analiza la base | GIS: el de escritorio | Corregir un dibujo sin programar, y cruzar la red con una capa externa | Análisis GIS | En ningún paquete: se conecta a la base y no al código. El rol del que son miembros las cuentas de los técnicos ya existe en `Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/db/esquema.sql` (`tramos_qgis`). Sus ejemplos son EJ-N9.3 y EJ-N9.4 | No es «el mapa» del panel: el visualizador muestra y QGIS gestiona |

**Contraste, ILUSTRATIVO (no es una pieza del proyecto).** Un visor de otro sistema, hecho con Leaflet y el complemento `esri-leaflet`, que consulta un servidor ArcGIS. Es una API de mapas que lee de un servidor GIS comercial. Este proyecto no lo usa, porque el Plan de Trabajo de la PPS pide código abierto «sin excepciones: lenguaje, marco de trabajo y librería de mapa». No es una recomendación de proveedor, ni a favor ni en contra.

## 2. El esquema de capas, con las piezas del proyecto

El esquema general separa dos caminos. Por uno, la aplicación usa un servicio de mapas. Por el otro, usa servicios geoespaciales propios: un backend, una base espacial y el análisis. En el proyecto queda así:

```mermaid
flowchart TD
    A["Panel web (Blazor) con el componente de mapa"]
    A -->|API de mapas| B["Leaflet 1.9.4"]
    B --> C["Teselas de OpenStreetMap: el fondo, con su atribución"]
    A -->|servicios propios| D["API .NET, con NetTopologySuite"]
    D --> E[("PostgreSQL con PostGIS")]
    Q["QGIS, el GIS de escritorio"] -->|por los datos, sin código| E
```

QGIS no cuelga de la API, sino de la base: el Plan lo integra «por los datos, no por código». Por eso la base tiene cuentas y reglas propias. Lo que QGIS escribe no pasa por la aplicación.

## 3. Lo que el esquema general trae y el proyecto no usa

| Del esquema general | Por qué no entra |
| --- | --- |
| Geocodificación (de una dirección a coordenadas, y al revés) | Un tramo no tiene dirección postal. Se ubica por su ruta, su progresiva (la distancia en kilómetros desde el origen de la ruta) y su geometría |
| Cálculo de rutas para ir de un punto a otro (*routing*) | El proyecto registra tramos; no guía a nadie por un camino |
| Análisis territoriales construidos en el sistema (densidades, coberturas, estadística) | El sistema no construye análisis: el Plan sólo comprueba que el cruce por ubicación con una capa externa sea posible, y el análisis, también el más avanzado, lo hace el organismo en QGIS |
| Una base espacial de otra marca | La base del proyecto es PostgreSQL con PostGIS |

## 4. Cómo se defiende

Cada fila se defiende ante un compañero con su necesidad: qué hace falta en el proyecto que esa pieza cubre. Un ejemplo con el criterio:
- **Malo:** «QGIS es un mapa».
- **Bueno:** «QGIS es el GIS del organismo: con él se corrige y se analiza la geometría guardada en PostGIS. El visualizador del panel sólo la muestra, sin editarla».

## Fuentes

- Leaflet, página principal, https://leafletjs.com/, consultada el 2026-12-09: «Leaflet is the leading open-source JavaScript library for building powerful interactive maps.» La cita sale de una extracción automática de la página.
- PostGIS, página principal, https://postgis.net/, consultada el 2026-12-09: «PostGIS is the open-source spatial extension for PostgreSQL.» La cita sale de una extracción automática de la página.
- Plan de Trabajo de la PPS: la tabla de decisiones («Código abierto: sin excepciones: lenguaje, marco de trabajo y librería de mapa»), la tabla de piezas (PostgreSQL con PostGIS; Leaflet con fondo OpenStreetMap; QGIS «integrado por los datos, no por código») y el glosario: «visualizador rápido», «sin análisis ni edición»; QGIS, el SIG libre con el que los técnicos «crean y corrigen la geometría» y «el organismo consulta y analiza la base».
