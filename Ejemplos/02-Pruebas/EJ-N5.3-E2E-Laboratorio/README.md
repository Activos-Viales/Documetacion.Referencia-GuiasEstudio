# EJ-N5.3 · La suite E2E del laboratorio, con Playwright (ejemplo existente, vuelto a correr)

**Qué demuestra.** Una suite de punta a punta completa en Blazor Server con Playwright para .NET, la del laboratorio público: 22 casos en tres clases (9 del ABM de localidades, 4 de navegación y 9 de una encuesta en tres pasos). Cada caso abre la aplicación en un Chromium real, actúa como la persona y verifica lo que ella vería. La salida suma una falla provocada: si el alta de una localidad no se guarda, el aviso igual dice «Se agregó la localidad Goya.», y la suite queda en rojo en los dos casos que esperan ver la fila nueva.

**Tema.** T-N5.5.1 (E2E con Playwright); T-N5.5.4 usa su clase base, `E2ETestBase`. Capítulo U-N5.5.

**De dónde sale.** No se copia: se cita en su repositorio público, con su revisión. Esta carpeta sólo trae este `README.md` y la salida capturada (`SALIDA.md`).
- Repositorio: https://github.com/hdcm-dev/Lab-E2E.WebBlazor
- Revisión: `59399ba6678c56c3219988a5f9666fc4e0047160` (2026-10-27), la del clon que usan las guías. El último cambio de `tests/MovilidadUrbana.E2ETests/` es `946d023` (2026-09-18).
- Archivos, en `tests/MovilidadUrbana.E2ETests/`:

| Archivo | Qué es |
| --- | --- |
| `LocalidadesTests.cs` | El ABM de localidades (9 casos); entre ellos, `DaDeAltaUnaLocalidadYLaPersisteTrasRecargar` |
| `NavigationTests.cs` | La navegación entre páginas (4 casos) |
| `EncuestaTests.cs` | La encuesta en tres pasos (9 casos) |
| `Infrastructure/E2ETestBase.cs` | La base de todos los casos: una sesión propia por prueba, la espera al circuito y la traza de los casos que fallan |
| `Infrastructure/TestAppServer.cs` | Antes de la primera prueba: instala el navegador (`Microsoft.Playwright.Program.Main(["install", …])`), publica la aplicación (`dotnet publish`, incremental) y la levanta en un puerto libre |
| `Infrastructure/AssemblyParallelism.cs` | El alcance del paralelismo; el número de hilos está en `pruebas.runsettings` |

- Paquetes del proyecto de pruebas (de su `.csproj`): Microsoft.Playwright.NUnit 1.62.0, NUnit 4.3.2, NUnit3TestAdapter 5.0.0, NUnit.Analyzers 4.7.0, Microsoft.NET.Test.Sdk 17.14.0 y coverlet.collector 6.0.4.

**Precondiciones.** Git, Docker y red. El script del laboratorio, `scripts/pruebas.sh`, corre todo en la imagen `mcr.microsoft.com/playwright:v1.62.1-noble`, y la primera vez baja el SDK de .NET a `.dotnet/` y el navegador a `.navegadores/`, dentro de la copia. El SDK no está fijo: el script pide el canal 10.0 (`dotnet-install.sh --channel 10.0`), y baja la última versión de ese canal; en la corrida fue la 10.0.405. El laboratorio no trae `global.json`.

**Cómo se corre.** La copia sale con `git archive` desde un clon del laboratorio, sin tocar el clon:

```bash
git clone https://github.com/hdcm-dev/Lab-E2E.WebBlazor.git
mkdir lab && git -C Lab-E2E.WebBlazor archive 59399ba | tar -x -C lab
cd lab
scripts/pruebas.sh chromium
```

La falla provocada borra, en la copia, el `SaveChangesAsync` del alta de `LocalidadRepository.cs` y vuelve a correr el mismo script; las órdenes están en `SALIDA.md`.

**Resultado esperado.** 22 de 22 en verde. Con el alta sin guardar, 2 de 22 en rojo (`DaDeAltaUnaLocalidadYLaPersisteTrasRecargar` y `CadaPruebaTrabajaSobreSuPropioConjuntoDeDatos`), las dos en la espera de la tercera fila. Todo, con la salida completa, en `SALIDA.md`.
