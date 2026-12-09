# EJ-N1.11 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, de 00:10:09 a 00:10:46 (hora de Argentina; el contenedor la muestra en UTC).
- **Turno:** 894, perfil `prioritario`, 2 CPU y 4 GB; cerrado «terminado».
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, la misma del piloto, con `--user` del usuario y `HOME=/tmp`. `dotnet --version` da 10.0.403, el único SDK de la imagen.
- **Repo:** montado sólo para lectura y copiado a `/tmp/rg`, en el commit `79d501f` (base técnica). El ejemplo se generó dentro del contenedor con `dotnet new` y se exportó sin `bin/` ni `obj/`: lo que está en esta carpeta es lo que generó y compiló esta corrida.
- **Red:** sólo para el restore de NuGet.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet new sln`, cuatro `classlib`, `web` y `blazor --empty --interactivity Server` | 0 | seis proyectos; la solución es `.slnx` |
| 2 | Renombrar el `.csproj` con el id y fijar `RootNamespace` y `AssemblyName` | — | `EJ-N1.11.Tramos.<Capa>.csproj`, ensamblado `Tramos.<Capa>` |
| 4 | `dotnet sln add` y `dotnet add … reference` | 0 | las referencias de la tabla del `README.md` |
| 5 | `dotnet build EJ-N1.11-Esqueleto.slnx` | 0 | 0 avisos, 0 errores |
| 6 | `curl /capas` con la WebAPI corriendo | 0 | `["Domain","Application","Infrastructure","Contracts"]`, HTTP 200 |
| 7 | **Falla provocada 1:** `Domain` nombra `Tramos.Infrastructure.Capa` | **1** | `error CS0234: The type or namespace name 'Infrastructure' does not exist in the namespace 'Tramos'` |
| 8 | **Falla provocada 2:** se agrega `Domain → Infrastructure` | **1** | `dotnet add` sale con 0, pero el build da `error MSB4006: There is a circular dependency in the target dependency graph` |
| 8 | `dotnet remove … reference <ruta al .csproj>` | 0 | quita la referencia y la solución vuelve a compilar |
| 9 | **Lo que el compilador no ve:** `Panel → Infrastructure` | **0** | compila sin errores: la referencia está prohibida por la tabla, pero no forma ciclo |
| 10 | Estado final | 0 | compila; el panel vuelve a referenciar sólo `Contracts` |

## Lo que sirve a quien escribe

- **La falla 1 es la regla misma:** sin referencia, el tipo no existe para el compilador (CS0234). La misma falla que registra la captura L03 del laboratorio de la guía de arquitectura de Lab-Documentos, ahora con el SDK 10.0.403.
- **La falla 2 es la trampa:** `dotnet add reference` acepta la referencia prohibida (rc 0) y el error aparece recién en el build, en el restore, y señalado en `Application`, no en `Domain`. Como la captura L04 del mismo laboratorio, con el SDK 10.0.403.
- **La falla 3 no es una falla:** el paso 9 compila. Es el «qué no es» de las referencias: no impiden una referencia prohibida que no forma ciclo. Lo detecta la prueba de arquitectura (K-I.2, T-N5.7.3).
- **Quitar una referencia:** con la ruta del `.csproj` funciona (pasos 8 y 9). Con la carpeta no la encuentra y sale con 0 (salida del piloto, EJ-N1.1).
- **Avisos del SDK:** `dotnet new sln` imprime «An issue was encountered verifying workloads»; no afecta el build.

## Cómo se reproduce

El guion que corrió en el contenedor, tal cual (el repo en `/src`, sólo lectura; `/out`, la carpeta exportada):

```bash
#!/bin/bash
# EJ-N1.11 — esqueleto de Tramos con la tabla de referencias (fase 1202, eslabón 1).
# Corre dentro de mcr.microsoft.com/dotnet/sdk:10.0.403. RG/ montado en /src (sólo lectura); /out, salida.
set -u
paso(){ echo; echo "### $*"; }
run(){ echo "\$ $*"; "$@" 2>&1; local rc=$?; echo "[rc=$rc]"; return 0; }
date -Iseconds
paso "Copia de RG/ a /tmp/rg (RG/ queda intacto)"
mkdir -p /tmp/rg && cp -a /src/. /tmp/rg/ && echo copiado
cd /tmp/rg
run git -c safe.directory='*' log -1 --format='%h %s'
run dotnet --version
run dotnet --list-sdks
E=/tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto
mkdir -p $E && cd $E

paso "1. La solución y los seis proyectos"
run dotnet new sln -n EJ-N1.11-Esqueleto
for capa in Domain Application Infrastructure Contracts; do
  run dotnet new classlib -n Tramos.$capa -o src/EJ-N1.11.Tramos.$capa --framework net10.0 --no-restore
done
run dotnet new web -n Tramos.WebAPI -o src/EJ-N1.11.Tramos.WebAPI --framework net10.0 --no-restore
run dotnet new blazor -n Tramos.Panel -o src/EJ-N1.11.Tramos.Panel --framework net10.0 --empty --interactivity Server --no-restore

paso "2. El nombre del proyecto lleva el id del ejemplo; el espacio de nombres y el ensamblado, no"
for capa in Domain Application Infrastructure Contracts WebAPI Panel; do
  d=src/EJ-N1.11.Tramos.$capa
  mv $d/Tramos.$capa.csproj $d/EJ-N1.11.Tramos.$capa.csproj
  sed -i "0,/<\/TargetFramework>/s||</TargetFramework>\n    <RootNamespace>Tramos.$capa</RootNamespace>\n    <AssemblyName>Tramos.$capa</AssemblyName>|" $d/EJ-N1.11.Tramos.$capa.csproj
  rm -f $d/Class1.cs
  echo "== $d/EJ-N1.11.Tramos.$capa.csproj"; cat $d/EJ-N1.11.Tramos.$capa.csproj
done

paso "3. Una marca por capa (para ver, al compilar, qué alcanza cada proyecto)"
for capa in Domain Application Infrastructure Contracts; do
cat > src/EJ-N1.11.Tramos.$capa/Capa.cs <<EOF
namespace Tramos.$capa;

/// <summary>
/// Marca de la capa. No es lógica del caso: sirve para ver, al compilar, qué capas alcanza
/// cada proyecto por sus referencias.
/// </summary>
public static class Capa
{
    public const string Nombre = "$capa";
}
EOF
done
cat > src/EJ-N1.11.Tramos.WebAPI/Program.cs <<'EOF'
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Las capas que la WebAPI alcanza por sus referencias. Domain no está referenciado
// directamente: llega a través de Application, porque las referencias son transitivas.
app.MapGet("/capas", () => new[]
{
    Tramos.Domain.Capa.Nombre,
    Tramos.Application.Capa.Nombre,
    Tramos.Infrastructure.Capa.Nombre,
    Tramos.Contracts.Capa.Nombre,
});

app.Run();
EOF
run cat src/EJ-N1.11.Tramos.WebAPI/Program.cs

paso "4. Las referencias permitidas (tabla de referencias; el panel consume la API, K-I.1)"
run dotnet sln add src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj
P(){ echo src/EJ-N1.11.Tramos.$1/EJ-N1.11.Tramos.$1.csproj; }
run dotnet add $(P Application) reference $(P Domain)
run dotnet add $(P Infrastructure) reference $(P Application)
run dotnet add $(P WebAPI) reference $(P Application) $(P Infrastructure) $(P Contracts)
run dotnet add $(P Panel) reference $(P Contracts)
for capa in Domain Application Infrastructure Contracts WebAPI Panel; do run dotnet list $(P $capa) reference; done
run dotnet sln list
run cat EJ-N1.11-Esqueleto.slnx

paso "5. Compila"
run dotnet build EJ-N1.11-Esqueleto.slnx

paso "6. Corre: la WebAPI responde las capas que alcanza"
dotnet run --project $(P WebAPI) --no-build --urls http://127.0.0.1:5080 > /tmp/webapi.log 2>&1 &
PID=$!
for i in $(seq 1 30); do curl -s -o /dev/null http://127.0.0.1:5080/capas && break; sleep 1; done
run curl -s -w '\nHTTP %{http_code}\n' http://127.0.0.1:5080/capas
kill $PID; wait $PID 2>/dev/null
echo "--- log de la WebAPI"; cat /tmp/webapi.log

paso "7. Falla provocada 1: el dominio nombra un tipo de Infrastructure sin referencia"
cat > src/EJ-N1.11.Tramos.Domain/Intento.cs <<'EOF'
namespace Tramos.Domain;

// Falla provocada: el dominio intenta usar un tipo de Infrastructure.
public static class Intento
{
    public static string Infraestructura() => Tramos.Infrastructure.Capa.Nombre;
}
EOF
run cat src/EJ-N1.11.Tramos.Domain/Intento.cs
run dotnet build $(P Domain)

paso "8. Falla provocada 2: «arreglarlo» con la referencia prohibida Domain -> Infrastructure"
run dotnet add $(P Domain) reference $(P Infrastructure)
run dotnet build $(P Domain)
run dotnet remove $(P Domain) reference $(P Infrastructure)
rm src/EJ-N1.11.Tramos.Domain/Intento.cs
run dotnet list $(P Domain) reference
run dotnet build EJ-N1.11-Esqueleto.slnx

paso "9. Lo que el compilador NO ve: Panel -> Infrastructure compila"
run dotnet add $(P Panel) reference $(P Infrastructure)
run dotnet build EJ-N1.11-Esqueleto.slnx
run dotnet remove $(P Panel) reference $(P Infrastructure)
run dotnet list $(P Panel) reference

paso "10. Estado final: compila otra vez"
run dotnet build EJ-N1.11-Esqueleto.slnx

paso "11. Se exporta el código (sin bin ni obj)"
find . -type d \( -name bin -o -name obj \) -prune -exec rm -rf {} +
cp -a . /out/
find . -type f | sort
date -Iseconds
exit 0
```

## Salida completa

```text
2026-12-09T03:10:09+00:00

### Copia de RG/ a /tmp/rg (RG/ queda intacto)
copiado
$ git -c safe.directory=* log -1 --format=%h %s
79d501f Base técnica: aplica la revisión (etapa 0)
[rc=0]
$ dotnet --version
10.0.403
[rc=0]
$ dotnet --list-sdks
10.0.403 [/usr/share/dotnet/sdk]
[rc=0]

### 1. La solución y los seis proyectos
$ dotnet new sln -n EJ-N1.11-Esqueleto
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
The template "Solution File" was created successfully.

[rc=0]
$ dotnet new classlib -n Tramos.Domain -o src/EJ-N1.11.Tramos.Domain --framework net10.0 --no-restore
The template "Class Library" was created successfully.

[rc=0]
$ dotnet new classlib -n Tramos.Application -o src/EJ-N1.11.Tramos.Application --framework net10.0 --no-restore
The template "Class Library" was created successfully.

[rc=0]
$ dotnet new classlib -n Tramos.Infrastructure -o src/EJ-N1.11.Tramos.Infrastructure --framework net10.0 --no-restore
The template "Class Library" was created successfully.

[rc=0]
$ dotnet new classlib -n Tramos.Contracts -o src/EJ-N1.11.Tramos.Contracts --framework net10.0 --no-restore
The template "Class Library" was created successfully.

[rc=0]
$ dotnet new web -n Tramos.WebAPI -o src/EJ-N1.11.Tramos.WebAPI --framework net10.0 --no-restore
The template "ASP.NET Core Empty" was created successfully.

[rc=0]
$ dotnet new blazor -n Tramos.Panel -o src/EJ-N1.11.Tramos.Panel --framework net10.0 --empty --interactivity Server --no-restore
The template "Blazor Web App" was created successfully.
This template contains technologies from parties other than Microsoft, see https://aka.ms/aspnetcore/10.0-third-party-notices for details.

[rc=0]

### 2. El nombre del proyecto lleva el id del ejemplo; el espacio de nombres y el ensamblado, no
== src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj
﻿<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>Tramos.Domain</RootNamespace>
    <AssemblyName>Tramos.Domain</AssemblyName>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

</Project>
== src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj
﻿<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>Tramos.Application</RootNamespace>
    <AssemblyName>Tramos.Application</AssemblyName>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

</Project>
== src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj
﻿<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>Tramos.Infrastructure</RootNamespace>
    <AssemblyName>Tramos.Infrastructure</AssemblyName>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

</Project>
== src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
﻿<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>Tramos.Contracts</RootNamespace>
    <AssemblyName>Tramos.Contracts</AssemblyName>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

</Project>
== src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj
<Project Sdk="Microsoft.NET.Sdk.Web">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>Tramos.WebAPI</RootNamespace>
    <AssemblyName>Tramos.WebAPI</AssemblyName>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

</Project>
== src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj
<Project Sdk="Microsoft.NET.Sdk.Web">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>Tramos.Panel</RootNamespace>
    <AssemblyName>Tramos.Panel</AssemblyName>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <BlazorDisableThrowNavigationException>true</BlazorDisableThrowNavigationException>
  </PropertyGroup>

</Project>

### 3. Una marca por capa (para ver, al compilar, qué alcanza cada proyecto)
$ cat src/EJ-N1.11.Tramos.WebAPI/Program.cs
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Las capas que la WebAPI alcanza por sus referencias. Domain no está referenciado
// directamente: llega a través de Application, porque las referencias son transitivas.
app.MapGet("/capas", () => new[]
{
    Tramos.Domain.Capa.Nombre,
    Tramos.Application.Capa.Nombre,
    Tramos.Infrastructure.Capa.Nombre,
    Tramos.Contracts.Capa.Nombre,
});

app.Run();
[rc=0]

### 4. Las referencias permitidas (tabla de referencias; el panel consume la API, K-I.1)
$ dotnet sln add src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj
Project `src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj` added to the solution.
Project `src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj` added to the solution.
Project `src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj` added to the solution.
Project `src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj` added to the solution.
Project `src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj` added to the solution.
Project `src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj` added to the solution.
[rc=0]
$ dotnet add src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj reference src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj
Reference `..\EJ-N1.11.Tramos.Domain\EJ-N1.11.Tramos.Domain.csproj` added to the project.
[rc=0]
$ dotnet add src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj reference src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj
Reference `..\EJ-N1.11.Tramos.Application\EJ-N1.11.Tramos.Application.csproj` added to the project.
[rc=0]
$ dotnet add src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj reference src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
Reference `..\EJ-N1.11.Tramos.Application\EJ-N1.11.Tramos.Application.csproj` added to the project.
Reference `..\EJ-N1.11.Tramos.Infrastructure\EJ-N1.11.Tramos.Infrastructure.csproj` added to the project.
Reference `..\EJ-N1.11.Tramos.Contracts\EJ-N1.11.Tramos.Contracts.csproj` added to the project.
[rc=0]
$ dotnet add src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj reference src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
Reference `..\EJ-N1.11.Tramos.Contracts\EJ-N1.11.Tramos.Contracts.csproj` added to the project.
[rc=0]
$ dotnet list src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj reference
There are no Project to Project references in project src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj.
[rc=0]
$ dotnet list src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj reference
Project reference(s)
--------------------
../EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj
[rc=0]
$ dotnet list src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj reference
Project reference(s)
--------------------
../EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj
[rc=0]
$ dotnet list src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj reference
There are no Project to Project references in project src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj.
[rc=0]
$ dotnet list src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj reference
Project reference(s)
--------------------
../EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj
../EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj
../EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
[rc=0]
$ dotnet list src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj reference
Project reference(s)
--------------------
../EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
[rc=0]
$ dotnet sln list
Project(s)
----------
src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj
src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj
src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj
src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj
src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj
[rc=0]
$ cat EJ-N1.11-Esqueleto.slnx
<Solution>
  <Folder Name="/src/">
    <Project Path="src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj" />
    <Project Path="src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj" />
    <Project Path="src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj" />
    <Project Path="src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj" />
    <Project Path="src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj" />
    <Project Path="src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj" />
  </Folder>
</Solution>
[rc=0]

### 5. Compila
$ dotnet build EJ-N1.11-Esqueleto.slnx
  Determining projects to restore...
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj (in 105 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj (in 2 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj (in 1 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj (in 0.7 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj (in 2 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj (in 2.09 sec).
  EJ-N1.11.Tramos.Contracts -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.11.Tramos.Domain -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.11.Tramos.Application -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.11.Tramos.Panel -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N1.11.Tramos.Infrastructure -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.11.Tramos.WebAPI -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:13.49
[rc=0]

### 6. Corre: la WebAPI responde las capas que alcanza
$ curl -s -w \nHTTP %{http_code}\n http://127.0.0.1:5080/capas
["Domain","Application","Infrastructure","Contracts"]
HTTP 200
[rc=0]
--- log de la WebAPI
Using launch settings from src/EJ-N1.11.Tramos.WebAPI/Properties/launchSettings.json...
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://127.0.0.1:5080'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://127.0.0.1:5080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...

### 7. Falla provocada 1: el dominio nombra un tipo de Infrastructure sin referencia
$ cat src/EJ-N1.11.Tramos.Domain/Intento.cs
namespace Tramos.Domain;

// Falla provocada: el dominio intenta usar un tipo de Infrastructure.
public static class Intento
{
    public static string Infraestructura() => Tramos.Infrastructure.Capa.Nombre;
}
[rc=0]
$ dotnet build src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj
  Determining projects to restore...
  All projects are up-to-date for restore.
/tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/Intento.cs(6,47): error CS0234: The type or namespace name 'Infrastructure' does not exist in the namespace 'Tramos' (are you missing an assembly reference?) [/tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj]

Build FAILED.

/tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/Intento.cs(6,47): error CS0234: The type or namespace name 'Infrastructure' does not exist in the namespace 'Tramos' (are you missing an assembly reference?) [/tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj]
    0 Warning(s)
    1 Error(s)

Time Elapsed 00:00:01.13
[rc=1]

### 8. Falla provocada 2: «arreglarlo» con la referencia prohibida Domain -> Infrastructure
$ dotnet add src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj reference src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj
Reference `..\EJ-N1.11.Tramos.Infrastructure\EJ-N1.11.Tramos.Infrastructure.csproj` added to the project.
[rc=0]
$ dotnet build src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj
  Determining projects to restore...
/usr/share/dotnet/sdk/10.0.403/NuGet.targets(1298,5): error MSB4006: There is a circular dependency in the target dependency graph involving target "_GenerateRestoreProjectPathWalk". [/tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj]

Build FAILED.

/usr/share/dotnet/sdk/10.0.403/NuGet.targets(1298,5): error MSB4006: There is a circular dependency in the target dependency graph involving target "_GenerateRestoreProjectPathWalk". [/tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj]
    0 Warning(s)
    1 Error(s)

Time Elapsed 00:00:00.41
[rc=1]
$ dotnet remove src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj reference src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj
Project reference `../EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj` removed.
[rc=0]
$ dotnet list src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj reference
There are no Project to Project references in project src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj.
[rc=0]
$ dotnet build EJ-N1.11-Esqueleto.slnx
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.11.Tramos.Contracts -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.11.Tramos.Domain -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.11.Tramos.Panel -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N1.11.Tramos.Application -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.11.Tramos.Infrastructure -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.11.Tramos.WebAPI -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.35
[rc=0]

### 9. Lo que el compilador NO ve: Panel -> Infrastructure compila
$ dotnet add src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj reference src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj
Reference `..\EJ-N1.11.Tramos.Infrastructure\EJ-N1.11.Tramos.Infrastructure.csproj` added to the project.
[rc=0]
$ dotnet build EJ-N1.11-Esqueleto.slnx
  Determining projects to restore...
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj (in 202 ms).
  5 of 6 projects are up-to-date for restore.
  EJ-N1.11.Tramos.Contracts -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.11.Tramos.Domain -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.11.Tramos.Application -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.11.Tramos.Infrastructure -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.11.Tramos.Panel -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N1.11.Tramos.WebAPI -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.93
[rc=0]
$ dotnet remove src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj reference src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj
Project reference `../EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj` removed.
[rc=0]
$ dotnet list src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj reference
Project reference(s)
--------------------
../EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
[rc=0]

### 10. Estado final: compila otra vez
$ dotnet build EJ-N1.11-Esqueleto.slnx
  Determining projects to restore...
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj (in 194 ms).
  5 of 6 projects are up-to-date for restore.
  EJ-N1.11.Tramos.Contracts -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.11.Tramos.Domain -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.11.Tramos.Panel -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N1.11.Tramos.Application -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.11.Tramos.Infrastructure -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.11.Tramos.WebAPI -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.69
[rc=0]

### 11. Se exporta el código (sin bin ni obj)
./EJ-N1.11-Esqueleto.slnx
./src/EJ-N1.11.Tramos.Application/Capa.cs
./src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj
./src/EJ-N1.11.Tramos.Contracts/Capa.cs
./src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
./src/EJ-N1.11.Tramos.Domain/Capa.cs
./src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj
./src/EJ-N1.11.Tramos.Infrastructure/Capa.cs
./src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj
./src/EJ-N1.11.Tramos.Panel/Components/App.razor
./src/EJ-N1.11.Tramos.Panel/Components/Layout/MainLayout.razor
./src/EJ-N1.11.Tramos.Panel/Components/Layout/MainLayout.razor.css
./src/EJ-N1.11.Tramos.Panel/Components/Layout/ReconnectModal.razor
./src/EJ-N1.11.Tramos.Panel/Components/Layout/ReconnectModal.razor.css
./src/EJ-N1.11.Tramos.Panel/Components/Layout/ReconnectModal.razor.js
./src/EJ-N1.11.Tramos.Panel/Components/Pages/Error.razor
./src/EJ-N1.11.Tramos.Panel/Components/Pages/Home.razor
./src/EJ-N1.11.Tramos.Panel/Components/Pages/NotFound.razor
./src/EJ-N1.11.Tramos.Panel/Components/Routes.razor
./src/EJ-N1.11.Tramos.Panel/Components/_Imports.razor
./src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj
./src/EJ-N1.11.Tramos.Panel/Program.cs
./src/EJ-N1.11.Tramos.Panel/Properties/launchSettings.json
./src/EJ-N1.11.Tramos.Panel/appsettings.Development.json
./src/EJ-N1.11.Tramos.Panel/appsettings.json
./src/EJ-N1.11.Tramos.Panel/wwwroot/app.css
./src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj
./src/EJ-N1.11.Tramos.WebAPI/Program.cs
./src/EJ-N1.11.Tramos.WebAPI/Properties/launchSettings.json
./src/EJ-N1.11.Tramos.WebAPI/appsettings.Development.json
./src/EJ-N1.11.Tramos.WebAPI/appsettings.json
2026-12-09T03:10:46+00:00
```
