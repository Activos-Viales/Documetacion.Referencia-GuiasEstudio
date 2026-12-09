# EJ-N9.1 · Las piezas del mapa — salida

## 1. Qué se corrió

- **Fecha:** 2026-12-09, a las 12:21 (UTC−3).
- **Qué:** el commit y ocho búsquedas de texto, desde la raíz del repositorio. No se construye ni se corre nada: el ejemplo es una tabla, y las búsquedas comprueban su columna «Dónde está en esta solución».
- **Entorno:** bash 5.2.37 y `git` 2.47.3. El `grep` de la máquina donde se corrió es ugrep 7.8.4, compatible con las opciones que se usan (`-n`, `-r`, `-l`, `-i`, `--include`, `--exclude-dir`). Con GNU grep las órdenes son las mismas.
- **Repo:** commit `8c097dc`, con esta carpeta sin commitear. Los archivos que se buscan están todos en ese commit.
- **`rc`:** el código de salida de cada `grep`. 0 = encontró algo; 1 = no encontró nada. En las búsquedas de lo que **no** tiene que estar, el resultado esperado es `rc=1`.

## 2. Resultado

| # | Qué comprueba | Fila de `Piezas.md` | Resultado |
| --- | --- | --- | --- |
| 1 | el commit | — | `8c097dc` |
| 2 | Leaflet es una dependencia del proyecto del mapa | Leaflet | `"leaflet": "1.9.4"` en `package.json`, línea 15 |
| 3 | EJ-N4.21 todavía no pone una capa de teselas | Teselas de OpenStreetMap | ninguna llamada a `tileLayer` (`rc=1`) |
| 4 | ningún ejemplo pide teselas al servidor público de OpenStreetMap | Teselas de OpenStreetMap | ningún archivo (`rc=1`) |
| 5 | los paquetes de geometría y sus versiones | NetTopologySuite | `NetTopologySuite` 2.6.0 y `Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite` 10.0.3 |
| 6 | el tipo de la geometría del tramo en C# | La API .NET; NetTopologySuite | `public LineString? Geometria` en `Tramo.cs`, línea 36 |
| 7 | la imagen de la base espacial, con etiqueta fija | PostgreSQL con PostGIS | `postgis/postgis:18-3.7` en cinco líneas de cuatro archivos, uno por ejemplo |
| 8 | la base ya prevé la cuenta de QGIS | QGIS | el rol `tramos_qgis`, con lectura de zonas y rutas y escritura de tramos |
| 9 | ningún proyecto de código depende de QGIS | QGIS | ningún `.csproj` ni `package.json` lo nombra (`rc=1`) |

Las ocho búsquedas dan lo que dice la tabla. Las búsquedas 3 y 4 no prueban que el fondo esté bien puesto: prueban que todavía no hay fondo. Lo prueba EJ-N9.6, cuando lo monte.

## 3. Salida completa

Las órdenes, tal como se escriben en la terminal desde la raíz del repositorio, y lo que respondieron. Después de cada búsqueda se imprimió su código de salida con `echo "rc=$?"`.

```text
$ git rev-parse --short HEAD
8c097dc

$ grep -n "\"leaflet\"" Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/package.json
15:    "leaflet": "1.9.4"
rc=0

$ grep -n "L.tileLayer\|tileLayer(" Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/src/*.ts
rc=1

$ grep -rln "tile.openstreetmap.org" Ejemplos --exclude-dir=node_modules --exclude-dir=bin --exclude-dir=obj
rc=1

$ grep -n "NetTopologySuite" Directory.Packages.props | grep PackageVersion
22:    <PackageVersion Include="Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite" Version="10.0.3" />
46:    <PackageVersion Include="NetTopologySuite" Version="2.6.0" />
rc=0

$ grep -n "LineString" Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/src/EJ-N2.10.Tramos.Domain/Tramo.cs
36:    public LineString? Geometria { get; private set; }
rc=0

$ grep -rn "postgis/postgis:" Ejemplos --include=*.sh --include=*.yaml
Ejemplos/Complementos/Entorno/EJ-N6.6/correr.sh:11:IMAGEN=postgis/postgis:18-3.7          # etiqueta fija, nunca latest
Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/compose.yaml:15:    image: postgis/postgis:18-3.7          # etiqueta fija, nunca latest; la misma de la base del sistema
Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/compose.yaml:8:    image: postgis/postgis:18-3.7
Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/compose.yaml:32:      IMAGEN_DE_LA_BASE: postgis/postgis:18-3.7
Ejemplos/01-Clean/EJ-N2.12-Volcado-Y-Restauracion/comun.sh:1:# comun.sh: lo cargan los otros guiones, que corren dentro de un contenedor postgis/postgis:18-3.7.
rc=0

$ grep -n "tramos_qgis" Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/db/esquema.sql
82:  IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'tramos_qgis') THEN
83:    CREATE ROLE tramos_qgis NOLOGIN;
87:GRANT SELECT ON "Zonas", "Rutas" TO tramos_aplicacion, tramos_qgis;
88:GRANT SELECT, INSERT, UPDATE ON "Tramos" TO tramos_aplicacion, tramos_qgis;
rc=0

$ grep -rli "qgis" Ejemplos --include=*.csproj --include=package.json --exclude-dir=node_modules
rc=1
```

## 4. Cómo se reproduce

Desde la raíz del repositorio, las órdenes de §3, una por una. Con otro commit, los números de línea de las búsquedas 2, 5, 6, 7 y 8 pueden cambiar. Los ejemplos que se sumen pueden agregar archivos a la 7. Las búsquedas 4 y 9 tienen que seguir dando `rc=1`.
