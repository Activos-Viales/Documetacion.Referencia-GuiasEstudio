# ID-2C · id2c-i1, el punto de partida: el estado de EJ-N8.5 — salida

## Índice

1. [Qué es este incremento](#1-qué-es-este-incremento)
2. [Qué se corrió](#2-qué-se-corrió)
3. [Resultado, paso por paso](#3-resultado-paso-por-paso)
4. [Lo que esta corrida no prueba](#4-lo-que-esta-corrida-no-prueba)
5. [Salida completa](#5-salida-completa)
6. [Cómo se reproduce](#6-cómo-se-reproduce)

## 1. Qué es este incremento

- **Una copia declarada, no una corrida nueva de Spec Kit.** `id2c-i1` es el estado en que EJ-N8.5 dejó el repositorio: el esqueleto de seis capas de la guía 1 (EJ-N1.11), con `.specify/` y las skills que dejó `specify init` (Spec Kit 1.4.9) y la constitución que escribió el agente con `/speckit-constitution`. Cómo se instaló Spec Kit, la orden de `specify init` y los principios que se le pasaron al agente están en `Ejemplos/05-SDD/EJ-N8.5-Constitucion/SALIDA.md`; acá no se repiten.
- **De dónde sale:** `Ejemplos/05-SDD/EJ-N8.5-Constitucion/`, en la revisión `a9d26fc` de este repositorio, tomado con `git archive` (los archivos tal como están guardados, con fin de línea LF).
- **Qué no se copió:** el `README.md` y el `SALIDA.md` de EJ-N8.5, que describen ese ejemplo y no son parte del repositorio de trabajo.
- **Qué se sumó:** `ID-2C-Con-SDD.slnx`, la solución propia de ID-2C. Tiene los mismos diez proyectos y, como archivos, la constitución y los dos archivos de configuración de Spec Kit (`.specify/init-options.json` e `.specify/integration.json`).
- **Qué se dejó como estaba, a propósito:** los proyectos conservan sus nombres `EJ-N1.11.Tramos.*` y `EJ-N1.11-Esqueleto.slnx` sigue en la carpeta. La spec 001 que entra en `id2c-i2` (la de EJ-N8.9) nombra esa solución y esos proyectos en su plan («Un único comando: `dotnet test EJ-N1.11-Esqueleto.slnx`»): cambiarles el nombre separaría el código de su spec.
- **Así crece:** cada incremento parte del anterior en el mismo repositorio de trabajo, y la carpeta `C-Con-SDD/` muestra el último, sin `.git`. Cada incremento deja su `SALIDA-I<n>.md`.

## 2. Qué se corrió

- **Fecha:** 2026-12-09, de 20:40 a 20:41 (hora de Argentina), en un equipo Linux con Docker Engine 29.10.1.
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`, creada el 2026-11-05. Con el usuario del equipo (`--user`), no `root`, y `HOME=/tmp`.
- **Versiones fijadas:** el `global.json` y el `Directory.Packages.props` son los de la raíz del repositorio de guías (`diff` sin diferencias).
- **Qué se corrió:** listar la solución, compilarla en `Release`, correr sus pruebas y listar las referencias del panel.
- **El cotejo con el origen** (`diff -rq --strip-trailing-cr`, fuera del contenedor): fuera de `ID-2C-Con-SDD.slnx` y de los dos archivos que no se copiaron, la carpeta es igual a EJ-N8.5. Sin `--strip-trailing-cr` aparecen cuatro archivos de `src/EJ-N1.11.Tramos.WebAPI/`: en la copia de trabajo del origen tienen CRLF y en el repositorio, LF (`.gitattributes`: `* text=auto`). El contenido es el mismo.

## 3. Resultado, paso por paso

| Paso | Qué se mira | Resultado |
| --- | --- | --- |
| 1 | La solución propia trae el esqueleto entero | `dotnet sln list`: 6 proyectos de `src/` y 4 de `tests/` |
| 2 | Compila con el SDK fijado | `Build succeeded`, 0 avisos, 0 errores |
| 3 | Las pruebas de la regla de dependencia y de la superficie | 5 en verde: Domain 1, Application 1, Infrastructure 1, WebAPI 2 |
| 4 | El panel sólo referencia Contracts | una sola referencia: `EJ-N1.11.Tramos.Contracts` |
| 5 | La constitución está | `.specify/memory/constitution.md`, 9.830 bytes, versión 1.0.0, ratificada el 2026-12-09 |
| 6 | Spec Kit quedó fijado | `.specify/integration.json`: `"version": "1.4.9"`, integración `claude`, guiones `sh` |

## 4. Lo que esta corrida no prueba

- **No vuelve a correr `specify init` ni `/speckit-constitution`.** Lo que hicieron esas órdenes se toma de EJ-N8.5, que las registró; acá sólo se comprueba que el resultado copiado compila y pasa sus pruebas.
- **No levanta la base ni la API.** El esqueleto no trae `compose.yaml`; el sistema con PostGIS entra con la spec 001, en `id2c-i2`.
- **No compara con ID-1.** El cotejo de esta copia con EJ-N1.11 y con el contrato lo hace la prueba de concepto PdC-6.
- El aviso «An issue was encountered verifying workloads» sale de la imagen del SDK, que no tiene cargas de trabajo instaladas; no cambia el resultado.

## 5. Salida completa

```text
### fecha: 2026-12-09T23:40:16Z
### $ dotnet --version
10.0.403
### $ dotnet sln ID-2C-Con-SDD.slnx list
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
Project(s)
----------
src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj
src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj
src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj
src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj
src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj
tests/EJ-N1.11.Tramos.Application.Tests/EJ-N1.11.Tramos.Application.Tests.csproj
tests/EJ-N1.11.Tramos.Domain.Tests/EJ-N1.11.Tramos.Domain.Tests.csproj
tests/EJ-N1.11.Tramos.Infrastructure.Tests/EJ-N1.11.Tramos.Infrastructure.Tests.csproj
tests/EJ-N1.11.Tramos.WebAPI.Tests/EJ-N1.11.Tramos.WebAPI.Tests.csproj
### $ dotnet build ID-2C-Con-SDD.slnx -c Release

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:27.14
### salida: 0
### $ dotnet test ID-2C-Con-SDD.slnx -c Release --no-build
Test run for /repo/tests/EJ-N1.11.Tramos.Application.Tests/bin/Release/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
Test run for /repo/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Release/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 3 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/tests/EJ-N1.11.Tramos.Infrastructure.Tests/bin/Release/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 57 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /repo/tests/EJ-N1.11.Tramos.WebAPI.Tests/bin/Release/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.
Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 7 ms - Tramos.Infrastructure.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 604 ms - Tramos.WebAPI.Tests.dll (net10.0)
### salida: 0
### $ dotnet list src/EJ-N1.11.Tramos.Panel reference
Project reference(s)
--------------------
../EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
```

La salida de `dotnet build` se recortó a sus últimas líneas (`-v q`, `tail -n 25`); las líneas en blanco de `dotnet test` se quitaron.

## 6. Cómo se reproduce

Desde la raíz de esta carpeta, con Docker (o con el SDK 10.0.403 instalado, sin el contenedor):

```bash
docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp -v "$PWD":/repo -w /repo \
  mcr.microsoft.com/dotnet/sdk:10.0.403 \
  bash -c 'dotnet build ID-2C-Con-SDD.slnx -c Release && dotnet test ID-2C-Con-SDD.slnx -c Release --no-build'
```

Para rehacer la copia desde el repositorio de guías:

```bash
mkdir mi-repo-c && git archive a9d26fc:Ejemplos/05-SDD/EJ-N8.5-Constitucion | tar -x -C mi-repo-c
cd mi-repo-c && rm README.md SALIDA.md && git init
```

y sumarle `ID-2C-Con-SDD.slnx` de esta carpeta. Los datos del caso son ILUSTRATIVOS. Los archivos de `.specify/` y `.claude/skills/` son de Spec Kit (GitHub, licencia MIT, «Copyright GitHub, Inc.»), en la etiqueta `v1.4.9`.
