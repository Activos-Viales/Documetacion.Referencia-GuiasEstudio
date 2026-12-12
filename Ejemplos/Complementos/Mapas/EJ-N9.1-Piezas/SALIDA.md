# EJ-N9.1 · Las piezas del mapa — salida

## 1. Qué se corrió

- **Fecha:** 2026-12-09, a las 20:46 (UTC−3). La primera corrida, a las 12:21, fue sobre `8c097dc`; esta la repite sobre el commit que trae el ejemplo.
- **Qué:** el commit y ocho búsquedas de texto, desde la raíz del repositorio. No se construye ni se corre nada: el ejemplo es una tabla, y las búsquedas comprueban su columna «Dónde está en esta solución».
- **Entorno:** bash 5.2.37 y `git` 2.47.3. El `grep` de la máquina donde se corrió es ugrep 7.8.4, compatible con las opciones que se usan (`-n`, `-r`, `-l`, `-i`, `--include`, `--exclude-dir`). Con GNU grep las órdenes son las mismas.
- **Repo:** commit `372f648`, el que trae este ejemplo, en un clon limpio posicionado en ese commit (sin cambios locales). Los archivos que se buscan están todos en ese commit.
- **`rc`:** el código de salida de cada `grep`. 0 = encontró algo; 1 = no encontró nada. En las búsquedas de lo que **no** tiene que estar, el resultado esperado es `rc=1`.

## 2. Resultado

| # | Qué comprueba | Fila de `Piezas.md` | Resultado |
| --- | --- | --- | --- |
| 1 | el commit | — | `372f648` |
| 2 | Leaflet es una dependencia del proyecto del mapa | Leaflet | `"leaflet": "1.9.4"` en `package.json`, línea 15 |
| 3 | EJ-N4.21 todavía no pone una capa de teselas | Teselas de OpenStreetMap | ninguna llamada a `tileLayer` (`rc=1`) |
| 4 | qué código nombra el servidor público de OpenStreetMap (sólo `.ts`, `.js`, `.razor`, `.cs` y `.html`) | Teselas de OpenStreetMap | dos páginas del complemento: la de EJ-N9.6 (el fondo, con `?fondo=osm`) y la de EJ-N9.8 (sólo su falla provocada); ninguna de EJ-N4.21 (`rc=0`) |
| 5 | los paquetes de geometría y sus versiones | NetTopologySuite | `NetTopologySuite` 2.6.0 y `Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite` 10.0.3 |
| 6 | el tipo de la geometría del tramo en C# | La API .NET; NetTopologySuite | `public LineString? Geometria` en `Tramo.cs`, línea 36 |
| 7 | la imagen de la base espacial, con etiqueta fija | PostgreSQL con PostGIS | `postgis/postgis:18-3.7` en once líneas de diez archivos, uno por ejemplo |
| 8 | la base ya prevé la cuenta de QGIS | QGIS | el rol `tramos_qgis`, con lectura de zonas y rutas y escritura de tramos |
| 9 | ningún proyecto de código depende de QGIS | QGIS | un `.csproj` lo nombra, y no es una dependencia: el de pruebas de EJ-N9.10 copia el KMZ de la carpeta `EJ-N9.3-KMZ-En-QGIS` (`<None Include=…>`, línea 30); ningún `PackageReference` ni dependencia de `package.json` (`rc=0`) |

Las ocho búsquedas dan lo que dice la tabla. La 3 prueba que EJ-N4.21 todavía no tiene fondo, y la 4, que sólo lo piden al servidor público los ejemplos del complemento. Ninguna prueba que el fondo esté bien puesto: eso lo muestra EJ-N9.6. La 4 va restringida al código: sin el `--include`, encuentra también los textos que la citan, como este archivo.

## 3. Salida completa

Las órdenes, tal como se escriben en la terminal desde la raíz del repositorio, y lo que respondieron. Después de cada búsqueda se imprimió su código de salida con `echo "rc=$?"`.

```text
$ git rev-parse --short HEAD
372f648

$ grep -n "\"leaflet\"" Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/package.json
15:    "leaflet": "1.9.4"
rc=0

$ grep -n "L.tileLayer\|tileLayer(" Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/src/*.ts
rc=1

$ grep -rln "tile.openstreetmap.org" Ejemplos --include=*.ts --include=*.js --include=*.razor --include=*.cs --include=*.html --exclude-dir=node_modules --exclude-dir=bin --exclude-dir=obj
Ejemplos/Complementos/Mapas/EJ-N9.8-Mapa-Sin-Conexion/src/contenido/index.html
Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa/anfitrion/index.html
rc=0

$ grep -n "NetTopologySuite" Directory.Packages.props | grep PackageVersion
22:    <PackageVersion Include="Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite" Version="10.0.3" />
46:    <PackageVersion Include="NetTopologySuite" Version="2.6.0" />
rc=0

$ grep -n "LineString" Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/src/EJ-N2.10.Tramos.Domain/Tramo.cs
36:    public LineString? Geometria { get; private set; }
rc=0

$ grep -rn "postgis/postgis:" Ejemplos --include=*.sh --include=*.yaml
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

$ grep -n "tramos_qgis" Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/db/esquema.sql
82:  IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'tramos_qgis') THEN
83:    CREATE ROLE tramos_qgis NOLOGIN;
87:GRANT SELECT ON "Zonas", "Rutas" TO tramos_aplicacion, tramos_qgis;
88:GRANT SELECT, INSERT, UPDATE ON "Tramos" TO tramos_aplicacion, tramos_qgis;
rc=0

$ grep -rli "qgis" Ejemplos --include=*.csproj --include=package.json --exclude-dir=node_modules
Ejemplos/Complementos/Mapas/EJ-N9.10-Leer-KMZ/tests/EJ-N9.10.LeerKmz.Tests/EJ-N9.10.LeerKmz.Tests.csproj
rc=0
```

## 4. Cómo se reproduce

Desde la raíz del repositorio, las órdenes de §3, una por una. Con otro commit, los números de línea de las búsquedas 2, 5, 6, 7 y 8 pueden cambiar. Los ejemplos que se sumen pueden agregar archivos a la 4 y a la 7, y el orden de los archivos en las búsquedas con `-r` puede variar de una corrida a otra. Lo que no puede aparecer es EJ-N4.21 en la 4 (hasta que monte su fondo) ni una dependencia de QGIS en la 9.
