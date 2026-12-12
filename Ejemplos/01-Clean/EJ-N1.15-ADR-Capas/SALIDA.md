# EJ-N1.15 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, de 05:45:45 a 05:46:08 (hora de Argentina; 08:45:45 a 08:46:08 UTC, como la muestra el contenedor en la primera y la última línea de la salida).
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`. `dotnet --version` da 10.0.403, el que fija `global.json`.
- **Cómo se abre el contenedor** (desde la raíz del repo; las órdenes de abajo se escriben adentro):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N1.15-ADR-Capas/alternativa-carpetas \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

- **Red:** sólo para el restore de NuGet. No hay base.
- **Las fallas provocadas** escriben `Domain/TramoQueSeGuarda.cs`: el `cat` muestra el archivo tal como quedó, y el paso siguiente lo reemplaza o lo borra. El contraste (paso 5) trabaja sobre una copia de EJ-N1.11 en `/tmp` del contenedor; la carpeta de EJ-N1.11 no se toca.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build EJ-N1.15-Alternativa-Carpetas.slnx` | 0 | un proyecto con las capas como carpetas y su proyecto de pruebas; 0 avisos, 0 errores |
| 2 | `dotnet test --no-build` | 0 | 2 pruebas en verde: el alta y la de arquitectura |
| 3 | **Falla provocada 1:** una propiedad del dominio de tipo `Infrastructure.RepositorioDeTramosEnMemoria` | build **0**, prueba **1** | compila sin avisos; la prueba de arquitectura falla: `But was: < "TramoQueSeGuarda -> Tramos.Carpetas.Infrastructure.RepositorioDeTramosEnMemoria", … >` (cuatro veces) |
| 4 | **Falla provocada 2:** el dominio crea un `RepositorioDeTramosEnMemoria` dentro de un método | build **0**, prueba **0** | compila sin avisos y las 2 pruebas pasan: la regla está rota y nadie lo ve |
| 5 | **Contraste:** una falla equivalente, dentro de un método del dominio, en una copia de EJ-N1.11 (una capa por proyecto) | **1** | `error CS0234: The type or namespace name 'Infrastructure' does not exist in the namespace 'Tramos'` |
| 6 | Estado final: `Domain/` sólo con `Tramo.cs`, y `dotnet test` | 0 | las 2 pruebas en verde |

## Lo que sirve a quien escribe

- **Con carpetas, el compilador no ve la regla** (pasos 3 y 4): las dos fallas compilan con 0 avisos y 0 errores. Es lo que dice la guía de arquitectura de Lab-Documentos, §8.2, ahora con una corrida del caso.
- **La prueba ve sólo lo que mira** (paso 3 contra paso 4). Esta prueba lee las firmas por reflexión: encuentra el tipo prohibido en la propiedad y no lo encuentra dentro del cuerpo de un método. Una prueba que leyera el código compilado de los métodos lo vería; ésa no se construyó ni se corrió acá.
- **Por qué la falla 1 aparece cuatro veces:** la propiedad automática deja cuatro lugares con el tipo, y la prueba los cuenta a todos. Según la reflexión de .NET serían el campo oculto que la guarda, la propiedad, el valor que devuelve su `get` y el parámetro de su `set`. Ese desglose no se imprimió en la corrida: va SIN VERIFICAR.
- **Con proyectos, una falla equivalente no compila** (paso 5): `Domain` no referencia `Infrastructure`, así que el tipo no existe para el compilador. Es el mismo `CS0234` del paso 5 de `EJ-N1.11-Esqueleto/SALIDA.md`, ahora con la falla dentro de un método.
- **El límite del lado de los proyectos** no está en esta corrida: una referencia prohibida que no forma ciclo (`Domain → Contracts`) compila. Está en `EJ-N1.11-Esqueleto/SALIDA.md`, paso 7, y el ADR lo cita.
- **Aviso del SDK:** el primer build imprimió «An issue was encountered verifying workloads»; no afecta el build.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera y la última línea son la hora de inicio y de fin.

```text
2026-12-09T08:45:45+00:00

### 0. El SDK
$ dotnet --version
10.0.403
[rc=0]

### 1. Compila: un solo proyecto con las capas como carpetas, y sus pruebas
$ dotnet build EJ-N1.15-Alternativa-Carpetas.slnx
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N1.15-ADR-Capas/alternativa-carpetas/src/EJ-N1.15.Tramos.Carpetas/EJ-N1.15.Tramos.Carpetas.csproj (in 62 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.15-ADR-Capas/alternativa-carpetas/tests/EJ-N1.15.Tramos.Carpetas.Tests/EJ-N1.15.Tramos.Carpetas.Tests.csproj (in 5.14 sec).
  EJ-N1.15.Tramos.Carpetas -> /repo/Ejemplos/01-Clean/EJ-N1.15-ADR-Capas/alternativa-carpetas/src/EJ-N1.15.Tramos.Carpetas/bin/Debug/net10.0/Tramos.Carpetas.dll
  EJ-N1.15.Tramos.Carpetas.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.15-ADR-Capas/alternativa-carpetas/tests/EJ-N1.15.Tramos.Carpetas.Tests/bin/Debug/net10.0/Tramos.Carpetas.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:08.78
[rc=0]

### 2. Las pruebas: el alta y la prueba de arquitectura, en verde
$ dotnet test EJ-N1.15-Alternativa-Carpetas.slnx --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N1.15-ADR-Capas/alternativa-carpetas/tests/EJ-N1.15.Tramos.Carpetas.Tests/bin/Debug/net10.0/Tramos.Carpetas.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 42 ms - Tramos.Carpetas.Tests.dll (net10.0)
[rc=0]

### 3. Falla provocada 1: el dominio nombra Infrastructure en una propiedad
$ cat src/EJ-N1.15.Tramos.Carpetas/Domain/TramoQueSeGuarda.cs
namespace Tramos.Carpetas.Domain;

public class TramoQueSeGuarda
{
    public Infrastructure.RepositorioDeTramosEnMemoria? Repositorio { get; set; }
}
[rc=0]

$ dotnet build EJ-N1.15-Alternativa-Carpetas.slnx
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N1.15-ADR-Capas/alternativa-carpetas/src/EJ-N1.15.Tramos.Carpetas/EJ-N1.15.Tramos.Carpetas.csproj (in 151 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.15-ADR-Capas/alternativa-carpetas/tests/EJ-N1.15.Tramos.Carpetas.Tests/EJ-N1.15.Tramos.Carpetas.Tests.csproj (in 287 ms).
  EJ-N1.15.Tramos.Carpetas -> /repo/Ejemplos/01-Clean/EJ-N1.15-ADR-Capas/alternativa-carpetas/src/EJ-N1.15.Tramos.Carpetas/bin/Debug/net10.0/Tramos.Carpetas.dll
  EJ-N1.15.Tramos.Carpetas.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.15-ADR-Capas/alternativa-carpetas/tests/EJ-N1.15.Tramos.Carpetas.Tests/bin/Debug/net10.0/Tramos.Carpetas.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.64
[rc=0]

$ dotnet test EJ-N1.15-Alternativa-Carpetas.slnx --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N1.15-ADR-Capas/alternativa-carpetas/tests/EJ-N1.15.Tramos.Carpetas.Tests/bin/Debug/net10.0/Tramos.Carpetas.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Failed El_dominio_no_nombra_Application_ni_Infrastructure [21 ms]
  Error Message:
     Assert.That(prohibidos, Is.Empty)
  Expected: <empty>
  But was:  < "TramoQueSeGuarda -> Tramos.Carpetas.Infrastructure.RepositorioDeTramosEnMemoria", "TramoQueSeGuarda -> Tramos.Carpetas.Infrastructure.RepositorioDeTramosEnMemoria", "TramoQueSeGuarda -> Tramos.Carpetas.Infrastructure.RepositorioDeTramosEnMemoria", "TramoQueSeGuarda -> Tramos.Carpetas.Infrastructure.RepositorioDeTramosEnMemoria" >

  Stack Trace:
     at Tramos.Carpetas.Tests.ArquitecturaTests.El_dominio_no_nombra_Application_ni_Infrastructure() in /repo/Ejemplos/01-Clean/EJ-N1.15-ADR-Capas/alternativa-carpetas/tests/EJ-N1.15.Tramos.Carpetas.Tests/ArquitecturaTests.cs:line 37

1)    at Tramos.Carpetas.Tests.ArquitecturaTests.El_dominio_no_nombra_Application_ni_Infrastructure() in /repo/Ejemplos/01-Clean/EJ-N1.15-ADR-Capas/alternativa-carpetas/tests/EJ-N1.15.Tramos.Carpetas.Tests/ArquitecturaTests.cs:line 37



Failed!  - Failed:     1, Passed:     1, Skipped:     0, Total:     2, Duration: 34 ms - Tramos.Carpetas.Tests.dll (net10.0)
[rc=1]

### 4. Falla provocada 2: el dominio usa Infrastructure dentro de un método
$ cat src/EJ-N1.15.Tramos.Carpetas/Domain/TramoQueSeGuarda.cs
namespace Tramos.Carpetas.Domain;

public class TramoQueSeGuarda
{
    public void Guardar(Tramo tramo)
    {
        var repositorio = new Infrastructure.RepositorioDeTramosEnMemoria();
        repositorio.Guardar(tramo);
    }
}
[rc=0]

$ dotnet build EJ-N1.15-Alternativa-Carpetas.slnx
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.15.Tramos.Carpetas -> /repo/Ejemplos/01-Clean/EJ-N1.15-ADR-Capas/alternativa-carpetas/src/EJ-N1.15.Tramos.Carpetas/bin/Debug/net10.0/Tramos.Carpetas.dll
  EJ-N1.15.Tramos.Carpetas.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.15-ADR-Capas/alternativa-carpetas/tests/EJ-N1.15.Tramos.Carpetas.Tests/bin/Debug/net10.0/Tramos.Carpetas.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.22
[rc=0]

$ dotnet test EJ-N1.15-Alternativa-Carpetas.slnx --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N1.15-ADR-Capas/alternativa-carpetas/tests/EJ-N1.15.Tramos.Carpetas.Tests/bin/Debug/net10.0/Tramos.Carpetas.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 6 ms - Tramos.Carpetas.Tests.dll (net10.0)
[rc=0]

$ rm src/EJ-N1.15.Tramos.Carpetas/Domain/TramoQueSeGuarda.cs
[rc=0]

### 5. Contraste: una falla equivalente a la 2 en una copia de EJ-N1.11, con una capa por proyecto
$ cp -r ../../EJ-N1.11-Esqueleto /tmp/EJ-N1.11-copia && rm -rf /tmp/EJ-N1.11-copia/src/*/bin /tmp/EJ-N1.11-copia/src/*/obj
[rc=0]

$ cat /tmp/EJ-N1.11-copia/src/EJ-N1.11.Tramos.Domain/TramoQueSeGuarda.cs
namespace Tramos.Domain;

public class TramoQueSeGuarda
{
    public string Guardar()
    {
        return Tramos.Infrastructure.Capa.Nombre;
    }
}
[rc=0]

$ dotnet build /tmp/EJ-N1.11-copia/src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj
  Determining projects to restore...
  Restored /tmp/EJ-N1.11-copia/src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj (in 56 ms).
/tmp/EJ-N1.11-copia/src/EJ-N1.11.Tramos.Domain/TramoQueSeGuarda.cs(7,16): error CS0234: The type or namespace name 'Infrastructure' does not exist in the namespace 'Tramos' (are you missing an assembly reference?) [/tmp/EJ-N1.11-copia/src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj]

Build FAILED.

/tmp/EJ-N1.11-copia/src/EJ-N1.11.Tramos.Domain/TramoQueSeGuarda.cs(7,16): error CS0234: The type or namespace name 'Infrastructure' does not exist in the namespace 'Tramos' (are you missing an assembly reference?) [/tmp/EJ-N1.11-copia/src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj]
    0 Warning(s)
    1 Error(s)

Time Elapsed 00:00:01.48
[rc=1]

### 6. Estado final
$ ls src/EJ-N1.15.Tramos.Carpetas/Domain
Tramo.cs
[rc=0]

$ dotnet test EJ-N1.15-Alternativa-Carpetas.slnx
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.15.Tramos.Carpetas -> /repo/Ejemplos/01-Clean/EJ-N1.15-ADR-Capas/alternativa-carpetas/src/EJ-N1.15.Tramos.Carpetas/bin/Debug/net10.0/Tramos.Carpetas.dll
  EJ-N1.15.Tramos.Carpetas.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.15-ADR-Capas/alternativa-carpetas/tests/EJ-N1.15.Tramos.Carpetas.Tests/bin/Debug/net10.0/Tramos.Carpetas.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.15-ADR-Capas/alternativa-carpetas/tests/EJ-N1.15.Tramos.Carpetas.Tests/bin/Debug/net10.0/Tramos.Carpetas.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 5 ms - Tramos.Carpetas.Tests.dll (net10.0)
[rc=0]

2026-12-09T08:46:08+00:00
```
