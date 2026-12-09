# EJ-N1.12 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, de 00:11:52 a 00:12:10 (hora de Argentina; el contenedor la muestra en UTC).
- **Turno:** 896, perfil `prioritario`, 2 CPU y 4 GB; cerrado «terminado».
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, con `--user` del usuario y `HOME=/tmp`. SDK 10.0.403.
- **Repo:** montado sólo para lectura y copiado a `/tmp/rg` (base técnica `79d501f` más los archivos de este ejemplo, todavía sin commit). El código de esta carpeta se escribió a mano; la corrida no lo cambia.
- **Red:** sólo para el restore de NuGet (NUnit 4.3.2 de la raíz; `Microsoft.NET.Test.Sdk` 17.14.0 y `NUnit3TestAdapter` 5.0.0 de `tests/Directory.Packages.props`).

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build EJ-N1.12-Entidad-Tramo.slnx` | 0 | 0 avisos, 0 errores; `Tramos.Domain` sin referencias a otros proyectos |
| 2 | `dotnet test` | 0 | 11 pruebas, 11 en verde |
| 3 | **Falla provocada:** asignar `ProgresivaDestinoKm` desde afuera y crear un `Tramo` con `new` | **1** | `error CS0200: Property or indexer 'Tramo.ProgresivaDestinoKm' cannot be assigned to -- it is read only` y `error CS1729: 'Tramo' does not contain a constructor that takes 0 arguments` |
| 4 | Estado final, `dotnet test` | 0 | `Passed!  - Failed: 0, Passed: 11` |

## Lo que sirve a quien escribe

- **Los códigos de error medidos** son CS0200 (no CS0272) y CS1729 (no CS0122): desde otro ensamblado, el `private set` se informa como «read only», y el constructor privado, como «no hay constructor sin argumentos». Medido con el SDK 10.0.403.
- **Qué es invariante y qué no:** las progresivas y la superficie se controlan en `Tramo.Crear`; el código no, porque un tramo incompleto existe. Que el alta desde la aplicación exija el código y que no se repita es del caso de uso (EJ-N1.13). Que el código no se repita en la base es un índice único, de la parte de persistencia.
- **Excepción o resultado:** este ejemplo rechaza lanzando `DomainException`, como el laboratorio de la guía de arquitectura. La variante que devuelve un resultado no está construida.
- **Superficie empieza en 1:** así `default(Superficie)` (0) significa «sin elegir», y la prueba `Crear_sin_elegir_la_superficie_se_rechaza` lo comprueba.

## Cómo se reproduce

El guion que corrió en el contenedor, tal cual (el repo en `/src`, sólo lectura):

```bash
#!/bin/bash
# EJ-N1.12 — la entidad Tramo con sus reglas (fase 1202, eslabón 1). RG/ en /src, sólo lectura.
set -u
paso(){ echo; echo "### $*"; }
run(){ echo "\$ $*"; "$@" 2>&1; local rc=$?; echo "[rc=$rc]"; return 0; }
date -Iseconds
paso "Copia de RG/ a /tmp/rg (RG/ queda intacto)"
mkdir -p /tmp/rg && cp -a /src/. /tmp/rg/ && echo copiado
cd /tmp/rg
run dotnet --version
cd Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo
run find . -type f -not -path '*/bin/*' -not -path '*/obj/*'

paso "1. Compila (Domain sin referencias; las pruebas, con NUnit)"
run dotnet build EJ-N1.12-Entidad-Tramo.slnx
run dotnet list src/EJ-N1.12.Tramos.Domain/EJ-N1.12.Tramos.Domain.csproj reference

paso "2. Las reglas del tramo, probadas sin base"
run dotnet test EJ-N1.12-Entidad-Tramo.slnx --no-build --logger "console;verbosity=normal"

paso "3. Falla provocada: cambiar el tramo desde afuera, o crearlo sin pasar por sus reglas"
cat > tests/EJ-N1.12.Tramos.Domain.Tests/Intento.cs <<'EOF'
namespace Tramos.Domain.Tests;

// Falla provocada: dos atajos que las reglas del tramo no dejan tomar.
public static class Intento
{
    public static void AcortarDesdeAfuera(Tramo tramo) => tramo.ProgresivaDestinoKm = 1m;

    public static Tramo CrearSinReglas() => new Tramo();
}
EOF
run cat tests/EJ-N1.12.Tramos.Domain.Tests/Intento.cs
run dotnet build tests/EJ-N1.12.Tramos.Domain.Tests/EJ-N1.12.Tramos.Domain.Tests.csproj
rm tests/EJ-N1.12.Tramos.Domain.Tests/Intento.cs

paso "4. Estado final: compila y las pruebas pasan"
run dotnet test EJ-N1.12-Entidad-Tramo.slnx
date -Iseconds
exit 0
```

## Salida completa

```text
2026-12-09T03:11:52+00:00

### Copia de RG/ a /tmp/rg (RG/ queda intacto)
copiado
$ dotnet --version
10.0.403
[rc=0]
$ find . -type f -not -path */bin/* -not -path */obj/*
./tests/Directory.Packages.props
./tests/EJ-N1.12.Tramos.Domain.Tests/TramoTests.cs
./tests/EJ-N1.12.Tramos.Domain.Tests/EJ-N1.12.Tramos.Domain.Tests.csproj
./tests/EJ-N1.12.Tramos.Domain.Tests/CodigoDeTramoTests.cs
./src/EJ-N1.12.Tramos.Domain/Tramo.cs
./src/EJ-N1.12.Tramos.Domain/Superficie.cs
./src/EJ-N1.12.Tramos.Domain/CodigoDeTramo.cs
./src/EJ-N1.12.Tramos.Domain/DomainException.cs
./src/EJ-N1.12.Tramos.Domain/EJ-N1.12.Tramos.Domain.csproj
./src/EJ-N1.12.Tramos.Domain/ITramoRepository.cs
./EJ-N1.12-Entidad-Tramo.slnx
[rc=0]

### 1. Compila (Domain sin referencias; las pruebas, con NUnit)
$ dotnet build EJ-N1.12-Entidad-Tramo.slnx
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/EJ-N1.12.Tramos.Domain.csproj (in 56 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/EJ-N1.12.Tramos.Domain.Tests.csproj (in 5.37 sec).
  EJ-N1.12.Tramos.Domain -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.12.Tramos.Domain.Tests -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:09.39
[rc=0]
$ dotnet list src/EJ-N1.12.Tramos.Domain/EJ-N1.12.Tramos.Domain.csproj reference
There are no Project to Project references in project src/EJ-N1.12.Tramos.Domain/EJ-N1.12.Tramos.Domain.csproj.
[rc=0]

### 2. Las reglas del tramo, probadas sin base
$ dotnet test EJ-N1.12-Entidad-Tramo.slnx --no-build --logger console;verbosity=normal
Test run for /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
   NUnit3TestExecutor discovered 11 of 11 NUnit test cases using Current Discovery mode, Non-Explicit run
  Passed Dos_codigos_con_el_mismo_texto_son_el_mismo_codigo [8 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("RN9999002") [2 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("RX99990020") [< 1 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("RN9999002A") [< 1 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("") [< 1 ms]
  Passed Crear_con_datos_validos_da_un_tramo_completo_con_su_longitud [1 ms]
  Passed Crear_con_el_destino_antes_del_origen_se_rechaza(20.0d,12.5d) [< 1 ms]
  Passed Crear_con_el_destino_antes_del_origen_se_rechaza(10.0d,10.0d) [< 1 ms]
  Passed Crear_con_progresiva_de_origen_negativa_se_rechaza [< 1 ms]
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Crear_sin_codigo_da_un_tramo_incompleto [< 1 ms]
  Passed Crear_sin_elegir_la_superficie_se_rechaza [< 1 ms]

Test Run Successful.
Total tests: 11
     Passed: 11
 Total time: 0.8317 Seconds
[rc=0]

### 3. Falla provocada: cambiar el tramo desde afuera, o crearlo sin pasar por sus reglas
$ cat tests/EJ-N1.12.Tramos.Domain.Tests/Intento.cs
namespace Tramos.Domain.Tests;

// Falla provocada: dos atajos que las reglas del tramo no dejan tomar.
public static class Intento
{
    public static void AcortarDesdeAfuera(Tramo tramo) => tramo.ProgresivaDestinoKm = 1m;

    public static Tramo CrearSinReglas() => new Tramo();
}
[rc=0]
$ dotnet build tests/EJ-N1.12.Tramos.Domain.Tests/EJ-N1.12.Tramos.Domain.Tests.csproj
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.12.Tramos.Domain -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
/tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/Intento.cs(6,59): error CS0200: Property or indexer 'Tramo.ProgresivaDestinoKm' cannot be assigned to -- it is read only [/tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/EJ-N1.12.Tramos.Domain.Tests.csproj]
/tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/Intento.cs(8,49): error CS1729: 'Tramo' does not contain a constructor that takes 0 arguments [/tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/EJ-N1.12.Tramos.Domain.Tests.csproj]

Build FAILED.

/tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/Intento.cs(6,59): error CS0200: Property or indexer 'Tramo.ProgresivaDestinoKm' cannot be assigned to -- it is read only [/tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/EJ-N1.12.Tramos.Domain.Tests.csproj]
/tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/Intento.cs(8,49): error CS1729: 'Tramo' does not contain a constructor that takes 0 arguments [/tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/EJ-N1.12.Tramos.Domain.Tests.csproj]
    0 Warning(s)
    2 Error(s)

Time Elapsed 00:00:01.48
[rc=1]

### 4. Estado final: compila y las pruebas pasan
$ dotnet test EJ-N1.12-Entidad-Tramo.slnx
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.12.Tramos.Domain -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.12.Tramos.Domain.Tests -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    11, Skipped:     0, Total:    11, Duration: 23 ms - Tramos.Domain.Tests.dll (net10.0)
[rc=0]
2026-12-09T03:12:10+00:00
```
