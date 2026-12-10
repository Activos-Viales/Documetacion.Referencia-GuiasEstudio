# EJ-N5.14 · La prueba de arquitectura: lo que el compilador no impide (ejemplo existente)

**Qué demuestra.** Una prueba que falla cuando alguien agrega una referencia prohibida entre capas. En el laboratorio público las capas son carpetas de un solo proyecto (`Domain/`, `Application/`, `Infrastructure/`), y su ADR 0003 lo dice así: «Lo que el compilador no impide lo impide `ArquitecturaTests`». La salida lo muestra con dos fallas provocadas: un `using` de Infrastructure en un archivo de Application, y uno del SDK de IA en el dominio. En las dos el proyecto **compila sin avisos**, y la prueba queda en rojo nombrando el archivo.

**Tema.** T-N5.7.3 (requisitos no funcionales verificables: la dirección de dependencias entre capas como forma verificable de la mantenibilidad), en el capítulo de U-N5.7. La guía 1 la nombra desde U-N1.6.

**De dónde sale.** No se copia: se cita en su repositorio público, con su revisión. Esta carpeta sólo trae este `README.md` y la salida capturada (`SALIDA.md`).
- Repositorio: https://github.com/hdcm-dev/Lab-E2E.WebBlazor
- Revisión: `1f02f402054f8b256489e875e10879852dcfc16d` (`main`, 2026-11-22). El último cambio de `tests/MovilidadUrbana.UnitTests/Arquitectura/` es `83f4bf1` (2026-11-11).
- Archivos:

| Archivo | Qué es |
| --- | --- |
| `tests/MovilidadUrbana.UnitTests/Arquitectura/ArquitecturaTests.cs` | Las 7 pruebas. Tres son de capas: `Application_SinInfrastructure` (ningún archivo de `Application/` nombra `MovilidadUrbana.Web.Infrastructure` ni `Microsoft.EntityFrameworkCore`), `Domain_SinDependenciasDeIa` (ni el código del dominio ni sus tipos nombran el SDK de IA) y `SdkDeIa_SoloEnInfrastructureAIyRaiz`. Las otras cuatro vigilan reglas del asistente: las funciones de lectura no reciben repositorios y son de sólo lectura, el asistente no lee los votos, y el repositorio no nombra un modelo ni la dirección de un servidor |
| `tests/MovilidadUrbana.UnitTests/Arquitectura/Repositorio.cs` | Ubica la raíz del repositorio y lista los `.cs` y `.razor` de una carpeta de la web, sin `bin/` ni `obj/` |
| `docs/adr/0003-capas.md` | La decisión: capas como carpetas de un ensamblado, vigiladas por la prueba, y las tres pruebas que la sostienen |

- **Cómo mira:** casi todo es texto. Lee cada archivo fuente, saltea los comentarios y busca el nombre prohibido en las líneas que quedan. `Domain_SinDependenciasDeIa` mira además, por reflexión, los tipos que usan los campos, las propiedades y los métodos del dominio.
- Paquetes del proyecto de pruebas (de su `.csproj`): NUnit 4.3.2, NUnit3TestAdapter 5.0.0, NUnit.Analyzers 4.7.0, Microsoft.NET.Test.Sdk 17.14.0 y bunit 2.15.2. La web usa Microsoft.Extensions.AI 10.11.0 y OllamaSharp 5.5.0, los dos nombres que la prueba prohíbe fuera de su lugar.

**Precondiciones.** Git y Docker, o el SDK de .NET 10. El laboratorio no fija el SDK con `global.json`; la salida se obtuvo con `mcr.microsoft.com/dotnet/sdk:10.0.403`. No hace falta base, navegador ni modelo.

**Cómo se corre.** La copia sale con `git archive` desde un clon del laboratorio, sin tocar el clon:

```bash
git clone https://github.com/hdcm-dev/Lab-E2E.WebBlazor.git
mkdir lab && git -C Lab-E2E.WebBlazor archive 1f02f40 | tar -x -C lab
cd lab
docker run --rm -it -v "$PWD":/w/lab -w /w/lab --user "$(id -u):$(id -g)" -e HOME=/tmp \
  -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 mcr.microsoft.com/dotnet/sdk:10.0.403 bash
# dentro del contenedor:
dotnet test tests/MovilidadUrbana.UnitTests/MovilidadUrbana.UnitTests.csproj \
  --filter "FullyQualifiedName~MovilidadUrbana.UnitTests.Arquitectura" --logger "console;verbosity=normal"
```

Las tres fallas provocadas y la vuelta al original están en `SALIDA.md`, con sus órdenes.

**Resultado esperado.** Las 7 pruebas en verde. Con `Application` nombrando Infrastructure, compila y `Application_SinInfrastructure` queda en rojo; con el dominio nombrando el SDK de IA, compila y quedan en rojo `Domain_SinDependenciasDeIa` y `SdkDeIa_SoloEnInfrastructureAIyRaiz`. De vuelta al original, las 7 en verde.

**Lo que no es.** No es la versión del caso de estudio. En el caso las capas son proyectos: una referencia que forma un ciclo no compila (MSB4006), pero una prohibida sin ciclo, como `Domain → Contracts`, compila, y la ve sólo una prueba (EJ-N1.11, falla 3, en la guía 1). La prueba de arquitectura de la solución del caso, en .NET 10, queda A CONSTRUIR.
