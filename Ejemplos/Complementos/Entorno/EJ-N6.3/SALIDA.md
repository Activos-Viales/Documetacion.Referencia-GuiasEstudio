# EJ-N6.3 · Salida

## Índice

1. Qué se corrió
2. Resultado, paso por paso
3. Lo que no se capturó
4. Salida completa de la corrida
5. Salida de la sonda de licencias
6. Cómo se reproduce

## 1. Qué se corrió

- **Fecha:** 2026-12-09, de 00:34:47 a 00:35:05 (-03:00). Es la segunda corrida: la de 00:10:52 (turno 895) se rehízo al corregir el parche, que decía «12 paquetes» donde la lista da 13.
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`, con `--rm`, `--user` del usuario local y `-e HOME=/tmp`. Trae `git version 2.43.0`.
- **SDK:** `dotnet --version` da `10.0.403`, con el `global.json` de la raíz del repo de guías. Runtime que trae: `Microsoft.NETCore.App 10.0.14`.
- **Repo de guías:** montado sólo para lectura, en el commit `79d501f` (rama `construccion/base-tecnica`). El repositorio del caso se armó en `/tmp/caso-ej-n6-3`, dentro del contenedor, y se borró con él.
- **Turnos:** 902, la corrida de la sección 4 (2 CPU, 4 GB, cerrado «terminado»); 892, la sonda de licencias de la sección 5 (igual imagen; cerrado «terminado»). Antes, 895 (la primera corrida, reemplazada) y 901 (una prueba con la salida de errores aparte, descartada).

## 2. Resultado, paso por paso

| Paso | Qué se vio |
| --- | --- |
| 1. Commit inicial | 10 archivos agregados, a nombre de Ana Gómez: los cinco que declaran el repositorio, `README.md`, `global.json`, `Directory.Packages.props` y la consola |
| 2. `.env` y `.gitignore` | Sin `.env` cargado, la consola dice «Falta POSTGRES_PASSWORD…»; con `.env` cargado, «POSTGRES_PASSWORD está definida (el valor no se muestra).». `git status --ignored` marca `!!` en `.env`, `bin/` y `obj/`, y `git check-ignore -v` dice qué línea de `.gitignore` ignora cada uno |
| Falla provocada | `git add .env` sale con rc 1: «The following paths are ignored by one of your .gitignore files: .env». No queda nada preparado para el próximo commit: `git status --short` sale vacío |
| 3. Rama corta | `feature/2-acceso-postgresql`: el parche agrega 8 líneas en 2 archivos; compila con 0 errores. El proveedor `Npgsql.EntityFrameworkCore.PostgreSQL 10.0.3` trae 14 paquetes más: `Npgsql 10.0.3` (licencia PostgreSQL) y 13 paquetes `Microsoft.*` 10.0.4 (MIT), según el `<license>` de cada `.nuspec`. Commit a nombre de Bruno Díaz |
| 4. Integración | `git merge --no-ff`, a nombre de Carla Ruiz: «Merge made by the 'ort' strategy.»; la rama se borra con `git branch -d` |
| 5. Historia | `git log --graph` muestra el commit inicial, la rama con un commit y el merge; `git blame` atribuye las líneas 1 a 7 de los avisos a Ana y las 8 a 10 a Bruno |

## 3. Lo que no se capturó

- **El pull request.** En GitHub flow, el paso 4 es un PR revisado y su merge. Se captura con la publicación del repo de guías; hasta entonces, esta salida no lo predice.
- **La hora de cada commit** varía en cada corrida; los hashes (`5f0bf7c`, `f33031e`, `b1c99d7`) también, porque incluyen la hora.

## 4. Salida completa de la corrida

Se omitieron sólo las dos líneas del lanzador del turno. Las líneas `$` son el eco que imprime el guion (`corre` y `como`, con `$*`), y ese eco no conserva las comillas de los argumentos: las órdenes exactas, con sus comillas, están en `demostrar.sh` (por ejemplo, `--format='%h %an  %s'` en L74). La salida se deja como salió.

```text

### Herramientas

$ git --version
git version 2.43.0
[rc=0]
$ dotnet --version
10.0.403
[rc=0]

### 1. El repositorio y el commit inicial (Ana)

$ git init -b main
Initialized empty Git repository in /tmp/caso-ej-n6-3/.git/
[rc=0]
$ git add .
[rc=0]
$ git status --short
A  .env.example
A  .gitignore
A  AUTHORS.md
A  Directory.Packages.props
A  LICENSE
A  README.md
A  THIRD-PARTY-NOTICES.md
A  global.json
A  src/Viales.Consola/Program.cs
A  src/Viales.Consola/Viales.Consola.csproj
[rc=0]
$ git commit -q -m Repositorio del caso: licencia, autores, avisos de terceros, .gitignore y .env.example   # como Ana Gómez
[rc=0]

### 2. El .env local y lo que no entra

$ cp .env.example .env
[rc=0]
$ sed -i s/^POSTGRES_PASSWORD=$/POSTGRES_PASSWORD=clave-local-de-prueba/ .env
[rc=0]
$ dotnet build src/Viales.Consola -nologo -v q
An issue was encountered verifying workloads. For more information, run "dotnet workload update".

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.23
[rc=0]
$ dotnet run --project src/Viales.Consola --no-build   # sin cargar .env
Falta POSTGRES_PASSWORD: copiá .env.example a .env y completalo.
[rc=0]
$ (set -a; . ./.env; set +a; dotnet run --project src/Viales.Consola --no-build)   # con .env cargado
POSTGRES_PASSWORD está definida (el valor no se muestra).
[rc=0]
$ git status --short --ignored
!! .env
!! src/Viales.Consola/bin/
!! src/Viales.Consola/obj/
[rc=0]
$ git check-ignore -v .env src/Viales.Consola/bin src/Viales.Consola/obj
.gitignore:4:.env	.env
.gitignore:7:bin/	src/Viales.Consola/bin
.gitignore:8:obj/	src/Viales.Consola/obj
[rc=0]
# Falla provocada: intentar versionar el .env
$ git add .env
The following paths are ignored by one of your .gitignore files:
.env
hint: Use -f if you really want to add them.
hint: Turn this message off by running
hint: "git config advice.addIgnoredFile false"
[rc=1]
$ git status --short
[rc=0]

### 3. La rama corta (Bruno): agrega el proveedor de PostgreSQL y su aviso

$ git switch -c feature/2-acceso-postgresql
Switched to a new branch 'feature/2-acceso-postgresql'
[rc=0]
$ git apply /rg/Ejemplos/Complementos/Entorno/EJ-N6.3/cambios/0001-acceso-postgresql.patch
[rc=0]
$ git diff --stat
 THIRD-PARTY-NOTICES.md                   | 3 +++
 src/Viales.Consola/Viales.Consola.csproj | 5 +++++
 2 files changed, 8 insertions(+)
[rc=0]
$ dotnet build src/Viales.Consola -nologo -v q

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:05.55
[rc=0]
$ dotnet list src/Viales.Consola package --include-transitive
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'Viales.Consola' has the following package references
   [net10.0]: 
   Top-level Package                            Requested   Resolved
   > Npgsql.EntityFrameworkCore.PostgreSQL      10.0.3      10.0.3  

   Transitive Package                                           Resolved
   > Microsoft.EntityFrameworkCore                              10.0.4  
   > Microsoft.EntityFrameworkCore.Abstractions                 10.0.4  
   > Microsoft.EntityFrameworkCore.Analyzers                    10.0.4  
   > Microsoft.EntityFrameworkCore.Relational                   10.0.4  
   > Microsoft.Extensions.Caching.Abstractions                  10.0.4  
   > Microsoft.Extensions.Caching.Memory                        10.0.4  
   > Microsoft.Extensions.Configuration.Abstractions            10.0.4  
   > Microsoft.Extensions.DependencyInjection                   10.0.4  
   > Microsoft.Extensions.DependencyInjection.Abstractions      10.0.4  
   > Microsoft.Extensions.Logging                               10.0.4  
   > Microsoft.Extensions.Logging.Abstractions                  10.0.4  
   > Microsoft.Extensions.Options                               10.0.4  
   > Microsoft.Extensions.Primitives                            10.0.4  
   > Npgsql                                                     10.0.3  

[rc=0]
# La licencia que declara cada paquete (su .nuspec, en la caché de NuGet)
Npgsql.EntityFrameworkCore.PostgreSQL 10.0.3  <license type="expression">PostgreSQL</license>
Microsoft.EntityFrameworkCore 10.0.4  <license type="expression">MIT</license>
Microsoft.EntityFrameworkCore.Abstractions 10.0.4  <license type="expression">MIT</license>
Microsoft.EntityFrameworkCore.Analyzers 10.0.4  <license type="expression">MIT</license>
Microsoft.EntityFrameworkCore.Relational 10.0.4  <license type="expression">MIT</license>
Microsoft.Extensions.Caching.Abstractions 10.0.4  <license type="expression">MIT</license>
Microsoft.Extensions.Caching.Memory 10.0.4  <license type="expression">MIT</license>
Microsoft.Extensions.Configuration.Abstractions 10.0.4  <license type="expression">MIT</license>
Microsoft.Extensions.DependencyInjection 10.0.4  <license type="expression">MIT</license>
Microsoft.Extensions.DependencyInjection.Abstractions 10.0.4  <license type="expression">MIT</license>
Microsoft.Extensions.Logging 10.0.4  <license type="expression">MIT</license>
Microsoft.Extensions.Logging.Abstractions 10.0.4  <license type="expression">MIT</license>
Microsoft.Extensions.Options 10.0.4  <license type="expression">MIT</license>
Microsoft.Extensions.Primitives 10.0.4  <license type="expression">MIT</license>
Npgsql 10.0.3  <license type="expression">PostgreSQL</license>
$ git add -A
[rc=0]
$ git commit -q -m Agrega el proveedor de PostgreSQL y su aviso de terceros   # como Bruno Díaz
[rc=0]
$ git log --oneline main..feature/2-acceso-postgresql
f33031e Agrega el proveedor de PostgreSQL y su aviso de terceros
[rc=0]

### 4. La integración (Carla revisa e integra)

# En GitHub, este paso es el pull request revisado y su merge: se captura con la publicación.
$ git switch main
Switched to branch 'main'
[rc=0]
$ git merge --no-ff feature/2-acceso-postgresql -m Integra feature/2-acceso-postgresql (revisó Carla Ruiz)   # como Carla Ruiz
Merge made by the 'ort' strategy.
 THIRD-PARTY-NOTICES.md                   | 3 +++
 src/Viales.Consola/Viales.Consola.csproj | 5 +++++
 2 files changed, 8 insertions(+)
[rc=0]
$ git branch -d feature/2-acceso-postgresql
Deleted branch feature/2-acceso-postgresql (was f33031e).
[rc=0]

### 5. La historia: quién cambió qué

$ git log --graph --format=%h %an  %s
*   b1c99d7 Carla Ruiz  Integra feature/2-acceso-postgresql (revisó Carla Ruiz)
|\  
| * f33031e Bruno Díaz  Agrega el proveedor de PostgreSQL y su aviso de terceros
|/  
* 5f0bf7c Ana Gómez  Repositorio del caso: licencia, autores, avisos de terceros, .gitignore y .env.example
[rc=0]
$ git log --format=%h %an <%ae>  %s -- THIRD-PARTY-NOTICES.md
f33031e Bruno Díaz <bruno.diaz@example.com>  Agrega el proveedor de PostgreSQL y su aviso de terceros
5f0bf7c Ana Gómez <ana.gomez@example.com>  Repositorio del caso: licencia, autores, avisos de terceros, .gitignore y .env.example
[rc=0]
$ git blame --date=short THIRD-PARTY-NOTICES.md
^5f0bf7c (Ana Gómez  2026-12-09  1) # Avisos de terceros
^5f0bf7c (Ana Gómez  2026-12-09  2) 
^5f0bf7c (Ana Gómez  2026-12-09  3) Los componentes de terceros que este repositorio usa y entrega, con su licencia. Cada componente nuevo entra en la misma rama que lo agrega.
^5f0bf7c (Ana Gómez  2026-12-09  4) 
^5f0bf7c (Ana Gómez  2026-12-09  5) | Componente | Versión | Licencia | Dónde se verificó | Se entrega |
^5f0bf7c (Ana Gómez  2026-12-09  6) | --- | --- | --- | --- | --- |
^5f0bf7c (Ana Gómez  2026-12-09  7) | .NET (runtime `Microsoft.NETCore.App`) | 10.0.14, el que trae el SDK 10.0.403 | MIT | `LICENSE.txt` de la instalación de .NET | sí, con la aplicación |
f33031e1 (Bruno Díaz 2026-12-09  8) | Npgsql.EntityFrameworkCore.PostgreSQL | 10.0.3 | PostgreSQL | `<license>` del paquete NuGet | sí, con la aplicación |
f33031e1 (Bruno Díaz 2026-12-09  9) | Npgsql (dependencia del anterior) | 10.0.3 | PostgreSQL | `<license>` del paquete NuGet | sí, con la aplicación |
f33031e1 (Bruno Díaz 2026-12-09 10) | Microsoft.EntityFrameworkCore y Microsoft.Extensions.* (13 paquetes, dependencias del proveedor) | 10.0.4 | MIT | `<license>` de cada paquete NuGet | sí, con la aplicación |
[rc=0]
$ git status --short --ignored
!! .env
!! src/Viales.Consola/bin/
!! src/Viales.Consola/obj/
[rc=0]
```

## 5. Salida de la sonda de licencias

Una corrida previa, con la misma imagen, para verificar la licencia de .NET y el runtime que trae el SDK, antes de escribir `LICENSE` y la primera fila de `THIRD-PARTY-NOTICES.md`. `LICENSE` toma el texto MIT de ese archivo y cambia la línea de copyright; el formato «Copyright <YEAR> <COPYRIGHT HOLDER>», sin «All rights reserved», es el de https://opensource.org/license/mit (consultada el 2026-12-09). Se muestran las órdenes `cat /usr/share/dotnet/LICENSE.txt`, `dotnet --list-runtimes` y `git --version`; el resto de la sonda repite la lista de paquetes de la sección 4.

```text
== LICENSE.txt de .NET
The MIT License (MIT)

Copyright (c) .NET Foundation and Contributors

All rights reserved.

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
== runtimes
Microsoft.AspNetCore.App 10.0.14 [/usr/share/dotnet/shared/Microsoft.AspNetCore.App]
Microsoft.NETCore.App 10.0.14 [/usr/share/dotnet/shared/Microsoft.NETCore.App]
== git
git version 2.43.0
```

## 6. Cómo se reproduce

```bash
docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp -v "$PWD:/rg:ro" -w /rg \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash Ejemplos/Complementos/Entorno/EJ-N6.3/demostrar.sh
```

Desde la raíz del repo de guías. La corrida capturada sumó `--cpus 2 --memory 4g`.
