# Salida de la verificación de la base técnica

- **Qué se corrió:** un contenedor `mcr.microsoft.com/dotnet/sdk:10.0.403`, el 2026-12-08, con el repo montado sólo para lectura y copiado a `/tmp/rg`.
- **Qué comprueba:** el SDK que elige `global.json`, que `Ejemplos/Ejemplos.sln` se lista y se compila, y que cada versión de `Directory.Packages.props` existe en nuget.org (una biblioteca de clases de sonda que referencia todos los paquetes sin versión y hace `dotnet restore`).
- **Resultado:**
  - `dotnet --version` da `10.0.403`.
  - La solución se lista («No projects found in the solution.») y compila con 0 errores; el aviso «Unable to find a project to restore!» es el esperado en una solución sin proyectos.
  - Las 22 versiones fijadas existen: ninguna da NU1101 ni NU1102, y las 22 quedan en la caché.
  - El restore de la sonda falla con **NU1605**: `bunit` 2.15.2 pide `Microsoft.AspNetCore.Components.WebAssembly` 10.0.13 o más, y la guía 7 fija 10.0.11. Afecta sólo a un proyecto que referencie los dos paquetes. Queda como pregunta abierta para el piloto (comentario en `Directory.Packages.props`).
- **Lo que se omitió:** las líneas del lanzador, ajenas a la verificación.
- **Cambio posterior a la corrida:** `global.json` pasó de `rollForward: latestFeature` a `latestPatch`, para que todos compilen con la misma banda de SDK (10.0.4xx). La salida de abajo muestra el `global.json` con el que se corrió. En la imagen hay un solo SDK, 10.0.403 (lo muestra `dotnet --list-sdks`), y las dos políticas eligen ese mismo; la diferencia aparece en una máquina con dos bandas y se verifica en el piloto.
- **Cómo se reproduce:** al final, el guion literal y la orden que lo corre.

## Salida completa

```text

### Copia de /src a /tmp/rg

.git
.gitattributes
.gitignore
Directory.Packages.props
Ejemplos
README.md
global.json
tools
[rc=0]

### dotnet --version (desde /tmp/rg, respeta global.json)

{
  "sdk": {
    "version": "10.0.403",
    "rollForward": "latestFeature",
    "allowPrerelease": false
  }
}
10.0.403
[rc=0]
10.0.403 [/usr/share/dotnet/sdk]

### dotnet sln Ejemplos/Ejemplos.sln list

An issue was encountered verifying workloads. For more information, run "dotnet workload update".
No projects found in the solution.
[rc=0]

### dotnet build Ejemplos/Ejemplos.sln

  Determining projects to restore...
/usr/share/dotnet/sdk/10.0.403/NuGet.targets(198,5): warning : Unable to find a project to restore! [/tmp/rg/Ejemplos/Ejemplos.sln]

Build succeeded.

/usr/share/dotnet/sdk/10.0.403/NuGet.targets(198,5): warning : Unable to find a project to restore! [/tmp/rg/Ejemplos/Ejemplos.sln]
    1 Warning(s)
    0 Error(s)

Time Elapsed 00:00:00.57
[rc=0]

### Sonda: classlib en /tmp/sonda con cada paquete de Directory.Packages.props, sin version

The template "Class Library" was created successfully.

Processing post-creation actions...
Restoring /tmp/sonda/Sonda.csproj:
  Determining projects to restore...
  Restored /tmp/sonda/Sonda.csproj (in 104 ms).
Restore succeeded.


[rc=0]
Paquetes: 22
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><TargetFramework>net10.0</TargetFramework><Nullable>enable</Nullable></PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Design" />
    <PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" />
    <PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite" />
    <PackageReference Include="Riok.Mapperly" />
    <PackageReference Include="Microsoft.Playwright.NUnit" />
    <PackageReference Include="NUnit" />
    <PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" />
    <PackageReference Include="bunit" />
    <PackageReference Include="Testcontainers.PostgreSql" />
    <PackageReference Include="Microsoft.Extensions.AI" />
    <PackageReference Include="Microsoft.Extensions.AI.OpenAI" />
    <PackageReference Include="Microsoft.Extensions.AI.Evaluation" />
    <PackageReference Include="Microsoft.Agents.AI" />
    <PackageReference Include="ModelContextProtocol" />
    <PackageReference Include="OllamaSharp" />
    <PackageReference Include="OpenTelemetry" />
    <PackageReference Include="Microsoft.SemanticKernel" />
    <PackageReference Include="Anthropic" />
    <PackageReference Include="Microsoft.Maui.Controls" />
    <PackageReference Include="Microsoft.AspNetCore.Components.WebAssembly" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" />
  </ItemGroup>
</Project>

### dotnet restore de la sonda

  Determining projects to restore...
/tmp/sonda/Sonda.csproj : error NU1605: Warning As Error: Detected package downgrade: Microsoft.AspNetCore.Components.WebAssembly from 10.0.13 to 10.0.11. Reference the package directly from the project to select a different version. 
/tmp/sonda/Sonda.csproj : error NU1605:  Sonda -> bunit 2.15.2 -> Microsoft.AspNetCore.Components.WebAssembly (>= 10.0.13) 
/tmp/sonda/Sonda.csproj : error NU1605:  Sonda -> Microsoft.AspNetCore.Components.WebAssembly (>= 10.0.11)
  Failed to restore /tmp/sonda/Sonda.csproj (in 44.35 sec).
[rc=1]

### Existencia de cada version fijada en la cache de NuGet

| Paquete | Version | En la cache |
| --- | --- | --- |
| Microsoft.EntityFrameworkCore | 10.0.12 | si |
| Microsoft.EntityFrameworkCore.Design | 10.0.12 | si |
| Npgsql.EntityFrameworkCore.PostgreSQL | 10.0.3 | si |
| Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite | 10.0.3 | si |
| Riok.Mapperly | 4.3.1 | si |
| Microsoft.Playwright.NUnit | 1.62.0 | si |
| NUnit | 4.3.2 | si |
| Microsoft.AspNetCore.Mvc.Testing | 10.0.11 | si |
| bunit | 2.15.2 | si |
| Testcontainers.PostgreSql | 4.17.0 | si |
| Microsoft.Extensions.AI | 10.11.0 | si |
| Microsoft.Extensions.AI.OpenAI | 10.11.0 | si |
| Microsoft.Extensions.AI.Evaluation | 10.11.0 | si |
| Microsoft.Agents.AI | 1.26.0 | si |
| ModelContextProtocol | 2.3.0 | si |
| OllamaSharp | 5.5.0 | si |
| OpenTelemetry | 1.20.1 | si |
| Microsoft.SemanticKernel | 1.81.0 | si |
| Anthropic | 13.18.0 | si |
| Microsoft.Maui.Controls | 10.0.20 | si |
| Microsoft.AspNetCore.Components.WebAssembly | 10.0.11 | si |
| Microsoft.EntityFrameworkCore.Sqlite | 10.0.11 | si |

### Fin

restore rc=1
```

## Cómo se reproduce

Desde la raíz de un clon, con Docker y la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, se guarda el guion de abajo en un archivo fuera del clon (por ejemplo `/tmp/verificar.sh`) y se corre:

```bash
docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -v "$PWD":/src:ro -w /tmp mcr.microsoft.com/dotnet/sdk:10.0.403 \
  bash -lc "$(cat /tmp/verificar.sh)"
```

El repo entra sólo para lectura y se copia a `/tmp/rg`. Con `HOME=/tmp`, la caché de NuGet queda en `/tmp/.nuget/packages`: la tabla «En la cache» marca «si» cuando existe la carpeta `<id en minúsculas>/<versión>` del paquete después del restore.

El guion, literal:

```bash
set -u
paso(){ echo; echo "### $1"; echo; }
fin(){ echo "[rc=$1]"; }
paso "Copia de /src a /tmp/rg"
cp -a /src /tmp/rg && cd /tmp/rg && ls -A; fin $?
paso "dotnet --version (desde /tmp/rg, respeta global.json)"
cat global.json; dotnet --version; fin $?
dotnet --list-sdks
paso "dotnet sln Ejemplos/Ejemplos.sln list"
dotnet sln Ejemplos/Ejemplos.sln list; fin $?
paso "dotnet build Ejemplos/Ejemplos.sln"
dotnet build Ejemplos/Ejemplos.sln -nologo; fin $?
paso "Sonda: classlib en /tmp/sonda con cada paquete de Directory.Packages.props, sin version"
mkdir -p /tmp/sonda && cp /tmp/rg/Directory.Packages.props /tmp/rg/global.json /tmp/sonda/ && cd /tmp/sonda
dotnet new classlib -n Sonda -o /tmp/sonda --framework net10.0; fin $?
PAQ=$(grep -o "PackageVersion Include=\"[^\"]*\" Version=\"[^\"]*\"" Directory.Packages.props | sed -E "s/PackageVersion Include=\"([^\"]*)\" Version=\"([^\"]*)\"/\1 \2/")
echo "Paquetes: $(echo "$PAQ" | wc -l)"
REFS=$(echo "$PAQ" | awk "{printf \"    <PackageReference Include=\\\"%s\\\" />\\n\", \$1}")
{ echo "<Project Sdk=\"Microsoft.NET.Sdk\">"; echo "  <PropertyGroup><TargetFramework>net10.0</TargetFramework><Nullable>enable</Nullable></PropertyGroup>"; echo "  <ItemGroup>"; echo "$REFS"; echo "  </ItemGroup>"; echo "</Project>"; } > Sonda.csproj
cat Sonda.csproj
paso "dotnet restore de la sonda"
dotnet restore Sonda.csproj; RCR=$?; fin $RCR
paso "Existencia de cada version fijada en la cache de NuGet"
echo "| Paquete | Version | En la cache |"; echo "| --- | --- | --- |"
echo "$PAQ" | while read -r id v; do d=/tmp/.nuget/packages/$(echo "$id" | tr A-Z a-z)/$v; if [ -f "$d/$(echo "$id" | tr A-Z a-z).nuspec" ] || [ -d "$d" ]; then e=si; else e=NO; fi; echo "| $id | $v | $e |"; done
paso "Fin"
echo "restore rc=$RCR"
```
