# EJ-N5.4 · Pruebas de componentes con bUnit, sin navegador (ejemplo existente)

**Qué demuestra.** Las pruebas de componentes de Blazor del laboratorio público: bUnit pinta el componente en memoria, la prueba busca elementos por `data-testid`, escribe en un campo, envía el formulario y comprueba lo que quedó en pantalla, sin abrir un navegador. Son 22 pruebas en cinco clases: el panel del asistente, el alta y la baja de localidades que llegan por la dirección (`?alta=…`, `?baja=…`), la página de resultados y el texto con negrita. La salida suma una falla provocada: si la negrita deja de escapar lo que trae, las tres pruebas de seguridad de `TextoMarcadoTests` quedan en rojo.

**Tema.** T-N5.5.2 (componentes con bUnit), en el capítulo de U-N5.5.

**De dónde sale.** No se copia: se cita en su repositorio público, con su revisión. Esta carpeta sólo trae este `README.md` y la salida capturada (`SALIDA.md`).
- Repositorio: https://github.com/hdcm-dev/Lab-E2E.WebBlazor
- Revisión: `1f02f402054f8b256489e875e10879852dcfc16d` (`main`, 2026-11-22). El último cambio de `tests/MovilidadUrbana.UnitTests/Componentes/` es `690a2b9` (2026-11-11).
- Archivos, en `tests/MovilidadUrbana.UnitTests/`:

| Archivo | Qué prueba |
| --- | --- |
| `Componentes/ContextoDeComponentes.cs` | La base común: un `BunitContext` con los servicios de la aplicación, tomados del arnés de `Dobles/Arnes.cs` |
| `Componentes/PanelTests.cs` | El panel del asistente (6 pruebas): aviso sin modelo configurado, negrita sin marcas crudas, aclaración, encendido, voto y apagado |
| `Componentes/LocalidadesDeeplinkTests.cs` | La página de localidades abierta con `?alta=…`, `?baja=…` o un filtro en la dirección (5 pruebas) |
| `Componentes/ResultadosPaginaTests.cs` | La página de resultados: sin encuestas, muestra chica, vista de medios y vista desconocida (4 pruebas) |
| `Componentes/TextoConMarcasTests.cs` | `TextoConMarcasTests` (4 casos, sin pintar: la función que separa la negrita) y `TextoMarcadoTests` (3 casos, con bUnit: lo que va en negrita llega como texto, nunca como marcado) |

- Paquetes del proyecto de pruebas (de su `.csproj`): bunit 2.15.2, NUnit 4.3.2, NUnit3TestAdapter 5.0.0, NUnit.Analyzers 4.7.0 y Microsoft.NET.Test.Sdk 17.14.0.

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
  --filter "FullyQualifiedName~MovilidadUrbana.UnitTests.Componentes" --logger "console;verbosity=normal"
```

La falla provocada y la vuelta al original están en `SALIDA.md`, con sus órdenes.

**Resultado esperado.** Las 22 pruebas de componentes en verde. Con la negrita sin escapar, las 3 de `TextoMarcadoTests` en rojo; de vuelta al original, otra vez en verde. Todo, con la salida completa, en `SALIDA.md`.
