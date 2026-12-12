# EJ-N9.10 · Leer el KMZ desde código — salida

## Índice

1. Qué se corrió
2. Resultado, paso por paso
3. Las fallas provocadas
4. Lo que sirve a quien escribe
5. Salida completa
6. Cómo se reproduce

## 1. Qué se corrió

- **Fecha:** 2026-12-09, de 12:33:38 a 12:34:24 (hora de Argentina; la base registra 15:34 UTC). Una sola corrida, sobre la carpeta como está.
- **Imágenes:**
  - `mcr.microsoft.com/dotnet/sdk:10.0.403`, digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`; `dotnet --version` da 10.0.403, el que fija `global.json`.
  - `postgis/postgis:18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`: PostgreSQL 18.7 y PostGIS 3.7.0.
- **Paquetes,** del `Directory.Packages.props` de la raíz: `NetTopologySuite` 2.6.0 y `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3, que trae Npgsql; se usa sólo Npgsql (ADO.NET), sin EF Core. En las pruebas, `NUnit` 4.3.2, `NUnit3TestAdapter` 5.0.0 y `Microsoft.NET.Test.Sdk` 17.14.0. Para leer el KMZ no hace falta ningún paquete: `System.IO.Compression` y `System.Xml.Linq`, de .NET.
- **Motor:** Docker Engine 29.10.1.
- **Contenedores:** dos, con `--rm`, 2 CPU y 4 GB cada uno, sin puertos publicados.
  - `guias-ej-n9-10-pg`, la base de prueba, en segundo plano, con esta carpeta en `/ej` sólo para lectura.
  - `guias-ej-n9-10-sdk`, el SDK, en la red de la base (`--network container:guias-ej-n9-10-pg`), con la raíz del repo en `/repo`, `--user` del anfitrión y `HOME=/tmp`. Sale a internet sólo para el restore de NuGet.
- **Cuentas de la base de prueba:** `importador_kmz` lee los tramos y sólo puede cambiar la geometría; `app_tramos`, la de la aplicación, escribe los datos de negocio y no la geometría, como en la guía 1 (T-N2.2.2). Las contraseñas se generan al azar en cada corrida y llegan por el entorno; las cadenas de conexión se arman dentro del contenedor y no se imprimen.
- **Autor y fecha:** un disparador de la base, ILUSTRATIVO (en el caso lo decide el registro de decisión de la guía 1).
- **El KMZ** es el de EJ-N9.3, `../EJ-N9.3-KMZ-En-QGIS/src/red-sintetica.kmz`, leído por ruta relativa, sin copiarlo. Datos ILUSTRATIVOS.

## 2. Resultado, paso por paso

| Paso | Qué | rc (esperado) | Resultado |
| --- | --- | --- | --- |
| base | `src/base-de-prueba.sql` | — | `RN99990020` con dibujo, `RN99990030` sin dibujo; cuentas `importador_kmz` y `app_tramos` |
| 1 | `dotnet --version` | 0 (0) | 10.0.403 |
| 2 | `dotnet build` | 0 (0) | 0 avisos, 0 errores |
| 3 | `dotnet test --filter "Category!=Base"` | 0 (0) | 6 en verde, sin base: las pruebas del lector |
| 4 | La importación, con `importador_kmz` | 0 (0) | Lectura: 1 línea, «RN99990030», 3 puntos, SRID 4326, traía altura, 0,050000 de largo en grados. Carga: `Cargada`. En la base: la línea en 2D, 4.952,5 m, autor `importador_kmz` |
| 5 | La misma importación, otra vez | 3 (3) | `YaTeniaGeometria`: no reemplaza; la línea y el autor siguen iguales |
| 6 | La importación con `app_tramos` | 4 (4) | Rechazada por la base: `42501: permission denied for table tramo` |
| 7 | `dotnet test`, todas | 0 (0) | 10 en verde: 6 del lector y 4 contra la base |
| 8 | Cierre | — | 0 contenedores `guias-ej-n9-10*` |

## 3. Las fallas provocadas

- **En el lector** (pruebas sin base): un KMZ sin `.kml` adentro, una línea de un solo punto y una coordenada fuera de los grados de WGS 84 se rechazan con `FormatException`; un KMZ sin líneas devuelve cero.
- **Un tramo que ya tiene dibujo no se reemplaza** (paso 5 y la prueba `No_reemplaza_una_geometria_existente`): la orden lleva `AND geometria IS NULL`, así que la regla la cumple la misma escritura.
- **La cuenta de la aplicación no puede escribir la geometría** (paso 6 y la prueba `La_cuenta_de_la_aplicacion_no_puede_escribir_la_geometria`): `42501`. Para que el sistema importe, la aplicación pasaría a escribir la geometría y habría que darle ese permiso a alguna cuenta.

## 4. Lo que sirve a quien escribe

- **Los pasos de la lectura, desde el archivo hasta el autor:** abrir el ZIP, buscar el `.kml`, leer las líneas (`Placemark` con `LineString`), partir las coordenadas «longitud,latitud[,altura]», validar, descartar la altura, elegir la línea por el nombre del tramo, escribirla sólo si el tramo no tiene dibujo y dejar que la base ponga autor y fecha.
- **La conversión de coordenadas fue sólo de forma:** el KMZ está en 4326 y la columna también, así que no hubo reproyección. La altura se descarta (EJ-N9.3 muestra que la columna no la acepta).
- **El largo que da NetTopologySuite está en grados** (0,05): el largo en metros, 4.952,5 m, lo da la base con `geography` (EJ-N9.2).
- **Lo que mide la prueba exploratoria:** un lector de 69 líneas sin paquetes extra, un importador de 35 y un programa de 53 (`wc -l`), y 10 pruebas; la corrida entera, con el restore, duró 46 s. Con un KMZ real del organismo no se corrió: carpetas, varias líneas por tramo, nombres que no coinciden con los códigos y otro SRC quedan sin medir.
- **Esta carpeta es la prueba exploratoria, no el sistema:** en el proyecto va en una rama que no se integra y sobre una base de prueba. Ninguna otra carpeta del repo la usa.

## 5. Salida completa

La salida de `correr.sh`, sin las líneas del lanzador del entorno de la corrida.

```text
### 0 · el motor
Docker Engine 29.10.1 (cliente 29.10.1)

### 1 · la base de prueba, en segundo plano
127.0.0.1:5432 - accepting connections
PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5) · PostGIS 3.7.0
psql:/ej/src/base-de-prueba.sql:5: NOTICE:  extension "postgis" already exists, skipping
CREATE EXTENSION
CREATE TABLE
CREATE FUNCTION
CREATE TRIGGER
INSERT 0 2
CREATE ROLE
GRANT
GRANT
CREATE ROLE
GRANT
GRANT
GRANT
   codigo   | sin_geometria 
------------+---------------
 RN99990020 | f
 RN99990030 | t
(2 rows)

### 2 · el SDK, en la red de la base

$ dotnet --version
10.0.403
rc: 0 (esperado: 0)

$ dotnet build EJ-N9.10-Leer-KMZ.slnx
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/Complementos/Mapas/EJ-N9.10-Leer-KMZ/tests/EJ-N9.10.LeerKmz.Tests/EJ-N9.10.LeerKmz.Tests.csproj (in 6.79 sec).
  Restored /repo/Ejemplos/Complementos/Mapas/EJ-N9.10-Leer-KMZ/src/EJ-N9.10.LeerKmz/EJ-N9.10.LeerKmz.csproj (in 6.79 sec).
  EJ-N9.10.LeerKmz -> /repo/Ejemplos/Complementos/Mapas/EJ-N9.10-Leer-KMZ/src/EJ-N9.10.LeerKmz/bin/Debug/net10.0/LeerKmz.dll
  EJ-N9.10.LeerKmz.Tests -> /repo/Ejemplos/Complementos/Mapas/EJ-N9.10-Leer-KMZ/tests/EJ-N9.10.LeerKmz.Tests/bin/Debug/net10.0/LeerKmz.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:10.64
rc: 0 (esperado: 0)

$ dotnet test EJ-N9.10-Leer-KMZ.slnx --no-build --filter Category!=Base --logger console;verbosity=normal
Test run for /repo/Ejemplos/Complementos/Mapas/EJ-N9.10-Leer-KMZ/tests/EJ-N9.10.LeerKmz.Tests/bin/Debug/net10.0/LeerKmz.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/Complementos/Mapas/EJ-N9.10-Leer-KMZ/tests/EJ-N9.10.LeerKmz.Tests/bin/Debug/net10.0/LeerKmz.Tests.dll
   NUnit3TestExecutor discovered 6 of 6 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Passed La_altura_del_KMZ_se_anota_y_se_descarta [15 ms]
  Passed Lee_la_linea_del_KMZ_de_EJ_N9_3_y_deja_el_punto [6 ms]
  Passed Un_KMZ_sin_KML_adentro_se_rechaza [21 ms]
  Passed Un_KMZ_sin_lineas_no_devuelve_ninguna [< 1 ms]
  Passed Una_coordenada_fuera_de_los_grados_se_rechaza [1 ms]
  Passed Una_linea_de_un_solo_punto_se_rechaza [1 ms]

Test Run Successful.
Total tests: 6
     Passed: 6
 Total time: 1.0146 Seconds
rc: 0 (esperado: 0)

== la importación, con la cuenta importador_kmz

$ dotnet run --no-build --project src/EJ-N9.10.LeerKmz -- ../EJ-N9.3-KMZ-En-QGIS/src/red-sintetica.kmz RN99990030
1. lectura: red-sintetica.kmz trae 1 línea(s)
   «RN99990030»: 3 puntos, SRID 4326, traía altura: True, largo en grados (NetTopologySuite): 0.050000
2. asociación: la línea «RN99990030» va al tramo RN99990030
3. carga: Cargada
4. en la base (cuenta importador_kmz): RN99990030 · LINESTRING(-58.35 -34.62,-58.33 -34.635,-58.31 -34.65) · 4952.5 m · autor importador_kmz · 2026-12-09 15:34:07 UTC
rc: 0 (esperado: 0)

== otra vez, el mismo tramo: ya tiene geometría y no se reemplaza

$ dotnet run --no-build --project src/EJ-N9.10.LeerKmz -- ../EJ-N9.3-KMZ-En-QGIS/src/red-sintetica.kmz RN99990030
1. lectura: red-sintetica.kmz trae 1 línea(s)
   «RN99990030»: 3 puntos, SRID 4326, traía altura: True, largo en grados (NetTopologySuite): 0.050000
2. asociación: la línea «RN99990030» va al tramo RN99990030
3. carga: YaTeniaGeometria
4. en la base (cuenta importador_kmz): RN99990030 · LINESTRING(-58.35 -34.62,-58.33 -34.635,-58.31 -34.65) · 4952.5 m · autor importador_kmz · 2026-12-09 15:34:07 UTC
rc: 3 (esperado: 3)

== falla provocada: la misma importación con la cuenta de la aplicación

$ dotnet run --no-build --project src/EJ-N9.10.LeerKmz -- ../EJ-N9.3-KMZ-En-QGIS/src/red-sintetica.kmz RN99990030
1. lectura: red-sintetica.kmz trae 1 línea(s)
   «RN99990030»: 3 puntos, SRID 4326, traía altura: True, largo en grados (NetTopologySuite): 0.050000
2. asociación: la línea «RN99990030» va al tramo RN99990030
3. carga: rechazada por la base, 42501: permission denied for table tramo
rc: 4 (esperado: 4)

== todas las pruebas, también las de la base

$ dotnet test EJ-N9.10-Leer-KMZ.slnx --no-build --logger console;verbosity=normal
Test run for /repo/Ejemplos/Complementos/Mapas/EJ-N9.10-Leer-KMZ/tests/EJ-N9.10.LeerKmz.Tests/bin/Debug/net10.0/LeerKmz.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /repo/Ejemplos/Complementos/Mapas/EJ-N9.10-Leer-KMZ/tests/EJ-N9.10.LeerKmz.Tests/bin/Debug/net10.0/LeerKmz.Tests.dll
   NUnit3TestExecutor discovered 10 of 10 NUnit test cases using Current Discovery mode, Non-Explicit run
42501: permission denied for table tramo

  Passed Carga_la_linea_en_un_tramo_sin_geometria_y_la_base_pone_el_autor [280 ms]
  Passed La_cuenta_de_la_aplicacion_no_puede_escribir_la_geometria [60 ms]
  Passed No_reemplaza_una_geometria_existente [71 ms]
  Passed Un_tramo_que_no_existe_no_se_crea [54 ms]
  Passed La_altura_del_KMZ_se_anota_y_se_descarta [19 ms]
  Passed Lee_la_linea_del_KMZ_de_EJ_N9_3_y_deja_el_punto [3 ms]
  Passed Un_KMZ_sin_KML_adentro_se_rechaza [7 ms]
  Passed Un_KMZ_sin_lineas_no_devuelve_ninguna [1 ms]
  Passed Una_coordenada_fuera_de_los_grados_se_rechaza [< 1 ms]
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Una_linea_de_un_solo_punto_se_rechaza [< 1 ms]

Test Run Successful.
Total tests: 10
     Passed: 10
 Total time: 1.1260 Seconds
rc: 0 (esperado: 0)

== rc final: 0
rc del contenedor del SDK: 0

### 3 · cierre: se para la base y no queda nada
contenedores guias-ej-n9-10 que quedan: 0
["postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269"]
["mcr.microsoft.com/dotnet/sdk@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e"]
```

## 6. Cómo se reproduce

Desde la raíz del repo de guías, con bash y Docker Engine:

```bash
bash Ejemplos/Complementos/Mapas/EJ-N9.10-Leer-KMZ/correr.sh
```

No crea volúmenes ni publica puertos. Si se corta antes del final, la base queda corriendo: se para con `docker stop guias-ej-n9-10-pg`. Las carpetas `bin/` y `obj/` que deja la compilación están en `.gitignore`.
