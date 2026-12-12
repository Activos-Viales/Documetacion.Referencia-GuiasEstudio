# EJ-N1.1 · Salida

Una solución con dos proyectos: la biblioteca `Viales.Dominio`, con la clase `Tramo`, y la consola `Viales.Consola`, que la usa. Demuestra que la consola ve la clase sólo si tiene la referencia al proyecto, y que sin ella el `using` no compila. Los nombres, el código `RN-0001-A` y los 12,5 km son ILUSTRATIVO: inventados para el ejemplo.

El ejemplo no guarda código en esta carpeta: se arma desde cero, dentro del contenedor, con las órdenes de abajo, y se borra con él.

## Qué se corrió

- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e` (el mismo en las dos corridas). `dotnet --version` da 10.0.403, el que fija el `global.json` del repo; en la imagen hay un solo SDK.
- **Dos corridas:**
  - **Corrida 1**, 2026-12-08, de 21:01:06 a 21:02:14 (hora de Argentina): los pasos 1.2 a 1.11. La falla provocada no apareció, porque la orden de quitar la referencia llevaba la ruta de la carpeta (ver «La trampa»).
  - **Corrida 2**, 2026-12-09, de 05:43:29 a 05:43:42 (hora de Argentina; 08:43:29 a 08:43:42 UTC, como la muestra el contenedor en la primera y la última línea): los mismos pasos, más la falla provocada con la ruta del `.csproj`. **Es la que sigue la guía.**
  - **Corrida 3**, 2026-12-09, a las 10:09:19 (hora de Argentina; 13:09:19 UTC): un `global.json` que pide un SDK que la imagen no tiene. Es aparte: no arma la solución ni usa el repo.
- **Cómo se corre** (desde la raíz del repo, con el guion de la corrida 2 guardado como `ej-n1-1.sh`; el repo se monta sólo para leer, y del repo se usa sólo `global.json`):

```bash
docker run --rm -v "$PWD":/src:ro -w /tmp \
  --user "$(id -u):$(id -g)" -e HOME=/tmp \
  mcr.microsoft.com/dotnet/sdk:10.0.403 \
  bash -c "$(cat ej-n1-1.sh)"
```

- **Red:** sólo para el restore de NuGet, que en este ejemplo no baja paquetes. No hay base.
- **Aviso del SDK:** en las dos corridas el contenedor escribió por la salida de error «An issue was encountered verifying workloads. For more information, run "dotnet workload update".». Es ajeno al ejemplo y no afecta el build; no está en las salidas de abajo.

## Resultado, paso por paso (corrida 2)

| Paso | Orden | rc | Resultado |
| --- | --- | --- | --- |
| 1.2 | `dotnet --version` | 0 | `10.0.403`. El título del paso en la salida dice «respeta global.json», pero con un solo SDK en la imagen eso no se distingue: la misma orden da lo mismo sin el archivo. Lo que pasa cuando el archivo pide un SDK que no está, en la corrida 3 |
| 1.3 | `dotnet new sln -n Viales` | 0 | crea `Viales.slnx` (con el SDK 10, `.slnx`, no `.sln`; se ve en la corrida 1) |
| 1.4 | `dotnet new classlib -n Viales.Dominio -o src/Viales.Dominio --framework net10.0` | 0 | biblioteca creada y restaurada |
| 1.5 | `dotnet new console -n Viales.Consola -o src/Viales.Consola --framework net10.0` | 0 | consola creada y restaurada |
| 1.6 | `dotnet sln add src/Viales.Dominio src/Viales.Consola` | 0 | los dos proyectos en la solución |
| 1.7 | `dotnet add src/Viales.Consola reference src/Viales.Dominio` | 0 | `<ProjectReference Include="..\Viales.Dominio\Viales.Dominio.csproj" />` en el `.csproj` de la consola (se ve en la corrida 1) |
| 1.8 | `dotnet build` y `dotnet run --project src/Viales.Consola --no-build` | 0 | `Build succeeded.`, 0 avisos y 0 errores; `Viales.Dominio` se compila antes que `Viales.Consola`. La corrida escribe `Tramo RN-0001-A: 12.5 km` |
| 1.10a | **La trampa:** `dotnet remove src/Viales.Consola reference src/Viales.Dominio` | **0** | **no quita nada:** «Project reference `../../Viales.Dominio/Viales.Dominio.csproj` could not be found.», y `dotnet list` sigue mostrando la referencia |
| 1.10b | **La falla provocada:** `dotnet remove src/Viales.Consola reference src/Viales.Dominio/Viales.Dominio.csproj` y `dotnet build src/Viales.Consola` | remove 0, build **1** | «Project reference … removed.»; el `using` queda, y el build da `error CS0246: The type or namespace name 'Viales' could not be found (are you missing a using directive or an assembly reference?)` |
| 1.11 | `dotnet add … reference …`, `dotnet build src/Viales.Consola` y `dotnet run` | 0 | vuelve la referencia, compila y escribe `Tramo RN-0001-A: 12.5 km` |

## Lo que sirve a quien lee

- **La falla es la regla misma:** sin la referencia en el `.csproj`, el espacio de nombres `Viales` no existe para el compilador, aunque el proyecto esté en la misma solución y el `using` esté escrito. `(1,7)` es la línea y la columna; la pista está al final del mensaje: *assembly reference*.
- **La trampa:** `dotnet add … reference` acepta la carpeta, pero `dotnet remove … reference` con la carpeta responde «could not be found», **sale con 0** y no toca el `.csproj`: el build siguiente compila y la falla no aparece. Pasó en las dos corridas con el SDK 10.0.403, y antes con el SDK 10.0.400, en el laboratorio público `hdcm-dev/Lab-Documentos` (`Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/capturas/L05-quitar-con-carpeta.txt`, revisión `203ebd7`). Para quitar una referencia se usa la ruta del `.csproj`, y se lee el mensaje, no sólo el código de salida.
- **Si `global.json` pide un SDK que no está, `dotnet` no arranca** (corrida 3): ni `dotnet --version` ni `dotnet new` corren, salen con 155 y dicen «A compatible .NET SDK was not found.», con la versión pedida, la ruta del archivo y los SDK instalados. Con `latestPatch`, un parche anterior no sirve: el archivo pide 10.0.404 y la imagen tiene 10.0.403. En una carpeta sin `global.json`, la misma imagen da `10.0.403`.
- **El separador decimal:** en el contenedor la corrida escribe `12.5`; en una computadora configurada en español puede verse `12,5`.

## Salida completa (corrida 2)

Sin cortes.

```text

### 0. Entorno

$ date -Is
2026-12-09T08:43:29+00:00
[rc=0]
$ cat /src/global.json
{
  "sdk": {
    "version": "10.0.403",
    "rollForward": "latestPatch",
    "allowPrerelease": false
  }
}
[rc=0]
$ dotnet --list-sdks
10.0.403 [/usr/share/dotnet/sdk]
[rc=0]

### 1.1 Carpeta de trabajo con el global.json del repo

global.json
[rc=0]

### 1.2 dotnet --version (respeta global.json)

$ dotnet --version
10.0.403
[rc=0]

### 1.3 dotnet new sln

$ dotnet new sln -n Viales
The template "Solution File" was created successfully.

[rc=0]

### 1.4 dotnet new classlib

$ dotnet new classlib -n Viales.Dominio -o src/Viales.Dominio --framework net10.0
The template "Class Library" was created successfully.

Processing post-creation actions...
Restoring /tmp/ej/src/Viales.Dominio/Viales.Dominio.csproj:
  Determining projects to restore...
  Restored /tmp/ej/src/Viales.Dominio/Viales.Dominio.csproj (in 54 ms).
Restore succeeded.


[rc=0]

### 1.5 dotnet new console

$ dotnet new console -n Viales.Consola -o src/Viales.Consola --framework net10.0
The template "Console App" was created successfully.

Processing post-creation actions...
Restoring /tmp/ej/src/Viales.Consola/Viales.Consola.csproj:
  Determining projects to restore...
  Restored /tmp/ej/src/Viales.Consola/Viales.Consola.csproj (in 63 ms).
Restore succeeded.


[rc=0]

### 1.6 dotnet sln add

$ dotnet sln add src/Viales.Dominio src/Viales.Consola
Project `src/Viales.Dominio/Viales.Dominio.csproj` added to the solution.
Project `src/Viales.Consola/Viales.Consola.csproj` added to the solution.
[rc=0]

### 1.7 dotnet add reference

$ dotnet add src/Viales.Consola reference src/Viales.Dominio
Reference `..\Viales.Dominio\Viales.Dominio.csproj` added to the project.
[rc=0]

### 1.8 Build y corrida

$ dotnet build
  Determining projects to restore...
  Restored /tmp/ej/src/Viales.Consola/Viales.Consola.csproj (in 124 ms).
  1 of 2 projects are up-to-date for restore.
  Viales.Dominio -> /tmp/ej/src/Viales.Dominio/bin/Debug/net10.0/Viales.Dominio.dll
  Viales.Consola -> /tmp/ej/src/Viales.Consola/bin/Debug/net10.0/Viales.Consola.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.83
[rc=0]
$ dotnet run --project src/Viales.Consola --no-build
Tramo RN-0001-A: 12.5 km
[rc=0]

### 1.10a Trampa: quitar la referencia con la ruta de la carpeta

$ dotnet remove src/Viales.Consola reference src/Viales.Dominio
Project reference `../../Viales.Dominio/Viales.Dominio.csproj` could not be found.
[rc=0]
$ dotnet list src/Viales.Consola reference
Project reference(s)
--------------------
../Viales.Dominio/Viales.Dominio.csproj
[rc=0]

### 1.10b Falla provocada: quitar la referencia con la ruta del .csproj y compilar con el using

$ dotnet remove src/Viales.Consola reference src/Viales.Dominio/Viales.Dominio.csproj
Project reference `../Viales.Dominio/Viales.Dominio.csproj` removed.
[rc=0]
$ dotnet list src/Viales.Consola reference
There are no Project to Project references in project src/Viales.Consola.
[rc=0]
--- src/Viales.Consola/Viales.Consola.csproj
﻿<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

</Project>
--- el using sigue en Program.cs:
using Viales.Dominio;
$ dotnet build src/Viales.Consola
  Determining projects to restore...
  Restored /tmp/ej/src/Viales.Consola/Viales.Consola.csproj (in 71 ms).
/tmp/ej/src/Viales.Consola/Program.cs(1,7): error CS0246: The type or namespace name 'Viales' could not be found (are you missing a using directive or an assembly reference?) [/tmp/ej/src/Viales.Consola/Viales.Consola.csproj]

Build FAILED.

/tmp/ej/src/Viales.Consola/Program.cs(1,7): error CS0246: The type or namespace name 'Viales' could not be found (are you missing a using directive or an assembly reference?) [/tmp/ej/src/Viales.Consola/Viales.Consola.csproj]
    0 Warning(s)
    1 Error(s)

Time Elapsed 00:00:00.99
[rc=1]

### 1.11 Vuelta atras: se repone la referencia, compila y corre

$ dotnet add src/Viales.Consola reference src/Viales.Dominio
Reference `..\Viales.Dominio\Viales.Dominio.csproj` added to the project.
[rc=0]
$ dotnet build src/Viales.Consola
  Determining projects to restore...
  Restored /tmp/ej/src/Viales.Consola/Viales.Consola.csproj (in 111 ms).
  1 of 2 projects are up-to-date for restore.
  Viales.Dominio -> /tmp/ej/src/Viales.Dominio/bin/Debug/net10.0/Viales.Dominio.dll
  Viales.Consola -> /tmp/ej/src/Viales.Consola/bin/Debug/net10.0/Viales.Consola.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.43
[rc=0]
$ dotnet run --project src/Viales.Consola --no-build
Tramo RN-0001-A: 12.5 km
[rc=0]

### Fin

$ date -Is
2026-12-09T08:43:42+00:00
[rc=0]
```

### El guion de la corrida 2 (`ej-n1-1.sh`)

```bash
set -u
paso(){ echo; echo "### $1"; echo; }
fin(){ echo "[rc=$1]"; }
corre(){ echo "\$ $*"; "$@"; r=$?; fin $r; return $r; }
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1

paso "0. Entorno"
corre date -Is
corre cat /src/global.json
corre dotnet --list-sdks

paso "1.1 Carpeta de trabajo con el global.json del repo"
mkdir -p /tmp/ej && cp /src/global.json /tmp/ej/ && cd /tmp/ej && ls -A; fin $?
paso "1.2 dotnet --version (respeta global.json)"
corre dotnet --version
paso "1.3 dotnet new sln"
corre dotnet new sln -n Viales
paso "1.4 dotnet new classlib"
corre dotnet new classlib -n Viales.Dominio -o src/Viales.Dominio --framework net10.0
rm -f src/Viales.Dominio/Class1.cs
cat > src/Viales.Dominio/Tramo.cs <<'CS'
namespace Viales.Dominio;

public class Tramo
{
    public string Codigo { get; }
    public double LongitudKm { get; }

    public Tramo(string codigo, double longitudKm)
    {
        Codigo = codigo;
        LongitudKm = longitudKm;
    }

    public string Describir() => $"Tramo {Codigo}: {LongitudKm} km";
}
CS
paso "1.5 dotnet new console"
corre dotnet new console -n Viales.Consola -o src/Viales.Consola --framework net10.0
cat > src/Viales.Consola/Program.cs <<'CS'
using Viales.Dominio;

var tramo = new Tramo("RN-0001-A", 12.5);
Console.WriteLine(tramo.Describir());
CS
paso "1.6 dotnet sln add"
corre dotnet sln add src/Viales.Dominio src/Viales.Consola
paso "1.7 dotnet add reference"
corre dotnet add src/Viales.Consola reference src/Viales.Dominio
paso "1.8 Build y corrida"
corre dotnet build
corre dotnet run --project src/Viales.Consola --no-build

paso "1.10a Trampa: quitar la referencia con la ruta de la carpeta"
corre dotnet remove src/Viales.Consola reference src/Viales.Dominio
corre dotnet list src/Viales.Consola reference
paso "1.10b Falla provocada: quitar la referencia con la ruta del .csproj y compilar con el using"
corre dotnet remove src/Viales.Consola reference src/Viales.Dominio/Viales.Dominio.csproj
corre dotnet list src/Viales.Consola reference
echo "--- src/Viales.Consola/Viales.Consola.csproj"; cat src/Viales.Consola/Viales.Consola.csproj
echo "--- el using sigue en Program.cs:"; head -1 src/Viales.Consola/Program.cs
corre dotnet build src/Viales.Consola
paso "1.11 Vuelta atras: se repone la referencia, compila y corre"
corre dotnet add src/Viales.Consola reference src/Viales.Dominio
corre dotnet build src/Viales.Consola
corre dotnet run --project src/Viales.Consola --no-build
paso "Fin"
corre date -Is
```

## Salida completa (corrida 1)

La primera corrida, sin cortes. Muestra lo que la corrida 2 no imprime (el `Viales.slnx`, el código de `Tramo.cs` y `Program.cs`, la lista de la solución y el `.csproj` con la referencia), y la trampa: en el paso 1.10 la orden de quitar llevaba la carpeta, no quitó nada, y el build compiló. El paso 0 lee la rama del repo montado.

```text

### 0. Entorno

$ cat /src/global.json
{
  "sdk": {
    "version": "10.0.403",
    "rollForward": "latestPatch",
    "allowPrerelease": false
  }
}
[rc=0]
$ git -C /src rev-parse --abbrev-ref HEAD
construccion/base-tecnica
[rc=0]
$ dotnet --list-sdks
10.0.403 [/usr/share/dotnet/sdk]
[rc=0]

### 1.1 Carpeta de trabajo con el global.json de RG/

global.json
[rc=0]

### 1.2 dotnet --version (desde /tmp/ej, respeta global.json)

$ dotnet --version
10.0.403
[rc=0]

### 1.3 dotnet new sln

$ dotnet new sln -n Viales
The template "Solution File" was created successfully.

[rc=0]
Viales.slnx
global.json

### 1.4 dotnet new classlib

$ dotnet new classlib -n Viales.Dominio -o src/Viales.Dominio --framework net10.0
The template "Class Library" was created successfully.

Processing post-creation actions...
Restoring /tmp/ej/src/Viales.Dominio/Viales.Dominio.csproj:
  Determining projects to restore...
  Restored /tmp/ej/src/Viales.Dominio/Viales.Dominio.csproj (in 91 ms).
Restore succeeded.


[rc=0]
--- src/Viales.Dominio/Tramo.cs
namespace Viales.Dominio;

public class Tramo
{
    public string Codigo { get; }
    public double LongitudKm { get; }

    public Tramo(string codigo, double longitudKm)
    {
        Codigo = codigo;
        LongitudKm = longitudKm;
    }

    public string Describir() => $"Tramo {Codigo}: {LongitudKm} km";
}

### 1.5 dotnet new console

$ dotnet new console -n Viales.Consola -o src/Viales.Consola --framework net10.0
The template "Console App" was created successfully.

Processing post-creation actions...
Restoring /tmp/ej/src/Viales.Consola/Viales.Consola.csproj:
  Determining projects to restore...
  Restored /tmp/ej/src/Viales.Consola/Viales.Consola.csproj (in 68 ms).
Restore succeeded.


[rc=0]
--- src/Viales.Consola/Program.cs
using Viales.Dominio;

var tramo = new Tramo("RN-0001-A", 12.5);
Console.WriteLine(tramo.Describir());

### 1.6 dotnet sln add

$ dotnet sln add src/Viales.Dominio src/Viales.Consola
Project `src/Viales.Dominio/Viales.Dominio.csproj` added to the solution.
Project `src/Viales.Consola/Viales.Consola.csproj` added to the solution.
[rc=0]
$ dotnet sln list
Project(s)
----------
src/Viales.Consola/Viales.Consola.csproj
src/Viales.Dominio/Viales.Dominio.csproj
[rc=0]

### 1.7 dotnet add reference (la consola apunta al dominio)

$ dotnet add src/Viales.Consola reference src/Viales.Dominio
Reference `..\Viales.Dominio\Viales.Dominio.csproj` added to the project.
[rc=0]
$ dotnet list src/Viales.Consola reference
Project reference(s)
--------------------
../Viales.Dominio/Viales.Dominio.csproj
[rc=0]
--- src/Viales.Consola/Viales.Consola.csproj
﻿<Project Sdk="Microsoft.NET.Sdk">

  <ItemGroup>
    <ProjectReference Include="..\Viales.Dominio\Viales.Dominio.csproj" />
  </ItemGroup>

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

</Project>

### 1.8 Build

$ dotnet build
  Determining projects to restore...
  Restored /tmp/ej/src/Viales.Consola/Viales.Consola.csproj (in 123 ms).
  1 of 2 projects are up-to-date for restore.
  Viales.Dominio -> /tmp/ej/src/Viales.Dominio/bin/Debug/net10.0/Viales.Dominio.dll
  Viales.Consola -> /tmp/ej/src/Viales.Consola/bin/Debug/net10.0/Viales.Consola.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:06.99
[rc=0]

### 1.9 Corrida

$ dotnet run --project src/Viales.Consola --no-build
Tramo RN-0001-A: 12.5 km
[rc=0]

### 1.10 Falla provocada: el using sin la referencia

$ dotnet remove src/Viales.Consola reference src/Viales.Dominio
Project reference `../../Viales.Dominio/Viales.Dominio.csproj` could not be found.
[rc=0]
$ dotnet list src/Viales.Consola reference
Project reference(s)
--------------------
../Viales.Dominio/Viales.Dominio.csproj
[rc=0]
--- el using sigue en Program.cs:
using Viales.Dominio;
$ dotnet build src/Viales.Consola
  Determining projects to restore...
  All projects are up-to-date for restore.
  Viales.Dominio -> /tmp/ej/src/Viales.Dominio/bin/Debug/net10.0/Viales.Dominio.dll
  Viales.Consola -> /tmp/ej/src/Viales.Consola/bin/Debug/net10.0/Viales.Consola.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.38
[rc=0]

### 1.11 Vuelta atras: se repone la referencia y compila de nuevo

$ dotnet add src/Viales.Consola reference src/Viales.Dominio
Project already has a reference to `..\Viales.Dominio\Viales.Dominio.csproj`.
[rc=0]
$ dotnet build src/Viales.Consola
  Determining projects to restore...
  All projects are up-to-date for restore.
  Viales.Dominio -> /tmp/ej/src/Viales.Dominio/bin/Debug/net10.0/Viales.Dominio.dll
  Viales.Consola -> /tmp/ej/src/Viales.Consola/bin/Debug/net10.0/Viales.Consola.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.42
[rc=0]

```

### El guion de la corrida 1

Se corrió con la misma orden de `docker run` (con `-e DOTNET_CLI_TELEMETRY_OPTOUT=1`, que el guion igual exporta). Son los pasos 0 y 1 del guion, literales; lo que seguía en ese guion no es de este ejemplo y no cambia esta salida.

```bash
set -u
paso(){ echo; echo "### $1"; echo; }
fin(){ echo "[rc=$1]"; }
corre(){ echo "\$ $*"; "$@"; r=$?; fin $r; return $r; }
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1

paso "0. Entorno"
corre cat /src/global.json
corre git -C /src rev-parse --abbrev-ref HEAD 2>/dev/null || echo "(git no disponible en la imagen o repo sin acceso)"
corre dotnet --list-sdks

# ================================================================ 1. EJ-N1.1
paso "1.1 Carpeta de trabajo con el global.json de RG/"
mkdir -p /tmp/ej && cp /src/global.json /tmp/ej/ && cd /tmp/ej && ls -A; fin $?
paso "1.2 dotnet --version (desde /tmp/ej, respeta global.json)"
corre dotnet --version
paso "1.3 dotnet new sln"
corre dotnet new sln -n Viales
ls -A
paso "1.4 dotnet new classlib"
corre dotnet new classlib -n Viales.Dominio -o src/Viales.Dominio --framework net10.0
rm -f src/Viales.Dominio/Class1.cs
cat > src/Viales.Dominio/Tramo.cs <<'CS'
namespace Viales.Dominio;

public class Tramo
{
    public string Codigo { get; }
    public double LongitudKm { get; }

    public Tramo(string codigo, double longitudKm)
    {
        Codigo = codigo;
        LongitudKm = longitudKm;
    }

    public string Describir() => $"Tramo {Codigo}: {LongitudKm} km";
}
CS
echo "--- src/Viales.Dominio/Tramo.cs"; cat src/Viales.Dominio/Tramo.cs
paso "1.5 dotnet new console"
corre dotnet new console -n Viales.Consola -o src/Viales.Consola --framework net10.0
cat > src/Viales.Consola/Program.cs <<'CS'
using Viales.Dominio;

var tramo = new Tramo("RN-0001-A", 12.5);
Console.WriteLine(tramo.Describir());
CS
echo "--- src/Viales.Consola/Program.cs"; cat src/Viales.Consola/Program.cs
paso "1.6 dotnet sln add"
corre dotnet sln add src/Viales.Dominio src/Viales.Consola
corre dotnet sln list
paso "1.7 dotnet add reference (la consola apunta al dominio)"
corre dotnet add src/Viales.Consola reference src/Viales.Dominio
corre dotnet list src/Viales.Consola reference
echo "--- src/Viales.Consola/Viales.Consola.csproj"; cat src/Viales.Consola/Viales.Consola.csproj
paso "1.8 Build"
corre dotnet build
paso "1.9 Corrida"
corre dotnet run --project src/Viales.Consola --no-build
paso "1.10 Falla provocada: el using sin la referencia"
corre dotnet remove src/Viales.Consola reference src/Viales.Dominio
corre dotnet list src/Viales.Consola reference
echo "--- el using sigue en Program.cs:"; head -1 src/Viales.Consola/Program.cs
corre dotnet build src/Viales.Consola
paso "1.11 Vuelta atras: se repone la referencia y compila de nuevo"
corre dotnet add src/Viales.Consola reference src/Viales.Dominio
corre dotnet build src/Viales.Consola
```

## Salida completa (corrida 3): un global.json que pide un SDK ausente

Sin cortes. Se corre sin montar el repo, con el guion de abajo guardado como `sdk-ausente.sh`:

```bash
docker run --rm -w /tmp \
  --user "$(id -u):$(id -g)" -e HOME=/tmp \
  mcr.microsoft.com/dotnet/sdk:10.0.403 \
  bash -c "$(cat sdk-ausente.sh)"
```

El guion junta la salida de error con la normal (`exec 2>&1`). `dotnet` escribe el aviso por la de error y la lista de SDK por la normal; por eso `10.0.403 [/usr/share/dotnet/sdk]` aparece al final de cada aviso, separado de «Installed SDKs:».

```text
2026-12-09T13:09:19+00:00

### 3.1 Un global.json que pide un SDK que no está: 10.0.404, con latestPatch

$ cat global.json
{
  "sdk": {
    "version": "10.0.404",
    "rollForward": "latestPatch",
    "allowPrerelease": false
  }
}
[rc=0]
$ dotnet --list-sdks
10.0.403 [/usr/share/dotnet/sdk]
[rc=0]

### 3.2 dotnet --version en esa carpeta

$ dotnet --version
The command could not be loaded, possibly because:
  * You intended to execute a .NET application:
      The application '--version' does not exist or is not a managed .dll or .exe.
  * You intended to execute a .NET SDK command:
      A compatible .NET SDK was not found.

Requested SDK version: 10.0.404
global.json file: /tmp/ausente/global.json

Installed SDKs:

Install the [10.0.404] .NET SDK or update [/tmp/ausente/global.json] to match an installed SDK.

Learn about SDK resolution:
https://aka.ms/dotnet/sdk-not-found
10.0.403 [/usr/share/dotnet/sdk]
[rc=155]

### 3.3 dotnet new console en esa carpeta

$ dotnet new console -n Prueba -o Prueba --framework net10.0
The command could not be loaded, possibly because:
  * You intended to execute a .NET application:
      The application 'new' does not exist or is not a managed .dll or .exe.
  * You intended to execute a .NET SDK command:
      A compatible .NET SDK was not found.

Requested SDK version: 10.0.404
global.json file: /tmp/ausente/global.json

Installed SDKs:

Install the [10.0.404] .NET SDK or update [/tmp/ausente/global.json] to match an installed SDK.

Learn about SDK resolution:
https://aka.ms/dotnet/sdk-not-found
10.0.403 [/usr/share/dotnet/sdk]
[rc=155]

### 3.4 La misma orden en una carpeta sin global.json

$ dotnet --version
10.0.403
[rc=0]

2026-12-09T13:09:19+00:00
```

### El guion de la corrida 3 (`sdk-ausente.sh`)

```bash
set -u
paso(){ echo; echo "### $1"; echo; }
fin(){ echo "[rc=$1]"; }
corre(){ echo "\$ $*"; "$@"; r=$?; fin $r; return $r; }
exec 2>&1
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
date -Is

paso "3.1 Un global.json que pide un SDK que no está: 10.0.404, con latestPatch"
mkdir -p /tmp/ausente && cd /tmp/ausente
cat > global.json <<'EOF'
{
  "sdk": {
    "version": "10.0.404",
    "rollForward": "latestPatch",
    "allowPrerelease": false
  }
}
EOF
corre cat global.json
corre dotnet --list-sdks

paso "3.2 dotnet --version en esa carpeta"
corre dotnet --version

paso "3.3 dotnet new console en esa carpeta"
corre dotnet new console -n Prueba -o Prueba --framework net10.0

paso "3.4 La misma orden en una carpeta sin global.json"
mkdir -p /tmp/sin && cd /tmp/sin
corre dotnet --version

echo; date -Is
```
