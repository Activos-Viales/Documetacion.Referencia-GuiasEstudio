# EJ-N12.2 · El cambio de adaptador · Salida sin modelo

EJ-N12.2 es un ejemplo existente: no vive en este repositorio, sino en la guía de integración de IA de Lab-Documentos (público), en `Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Examples/02-Cambio-De-Adaptador/`. Esta guía no lo copia: registra acá la corrida de sus pruebas sin modelo, que el ejemplo no tiene registrada. La usa U-N12.1, en T-N12.1.2.

## Qué se corrió

- **Revisión:** Lab-Documentos en `19fa5b9b4edd788e3c94485f5fa160e2df16af5d`; el último commit que toca la carpeta del ejemplo y `Examples/_Comun` es `acfb9bd` (2026-11-02). La carpeta de la guía estaba sin cambios locales.
- **Fecha:** 2026-12-09, de 18:45:35 a 18:45:55 UTC.
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`; `dotnet --version` = `10.0.403`. Lab-Documentos no trae `global.json`. Con `--user` y `HOME=/tmp`, en una máquina Linux.
- **Paquetes:** los de `Examples/Directory.Packages.props` de esa guía: los mismos de EJ-N12.20 más `Microsoft.Extensions.AI.OpenAI` 10.11.0.
- **Sin modelo:** sólo `dotnet test --filter "Category!=LLM"`. No se corrió `dotnet run -- --fake` ni nada contra un servidor; sin red, salvo la restauración de NuGet.
- **Cómo se corrió:** la carpeta de la guía entera se montó en sólo lectura y se copió dentro del contenedor a `/tmp/guia`, para no dejar `bin/` ni `obj/` en el clon; por eso las rutas de la salida empiezan así.

## La orden

Desde la carpeta de la guía de Lab-Documentos:

```bash
git clone https://github.com/hdcm-dev/Lab-Documentos.git
git -C Lab-Documentos checkout 19fa5b9
cd Lab-Documentos/Guides/IA/Dot-Net-Integration-AI-Layer-Guide
docker run --rm -u $(id -u):$(id -g) -e HOME=/tmp -v "$PWD":/guia -w /guia/Examples/02-Cambio-De-Adaptador \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet test --filter "Category!=LLM"
```

Se monta la carpeta de la guía, no sólo `Examples/`, porque una prueba usa un script de `tools/`.

## La salida

Sin líneas en blanco:

```text
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /tmp/guia/Examples/_Comun/MovilidadUrbana.Dominio/MovilidadUrbana.Dominio.csproj (in 63 ms).
  Restored /tmp/guia/Examples/_Comun/MovilidadUrbana.Asistente.Comun/MovilidadUrbana.Asistente.Comun.csproj (in 3.62 sec).
  Restored /tmp/guia/Examples/02-Cambio-De-Adaptador/02-Cambio-De-Adaptador.csproj (in 6.4 sec).
  MovilidadUrbana.Dominio -> /tmp/guia/Examples/_Comun/MovilidadUrbana.Dominio/bin/Debug/net10.0/MovilidadUrbana.Dominio.dll
  MovilidadUrbana.Asistente.Comun -> /tmp/guia/Examples/_Comun/MovilidadUrbana.Asistente.Comun/bin/Debug/net10.0/MovilidadUrbana.Asistente.Comun.dll
  02-Cambio-De-Adaptador -> /tmp/guia/Examples/02-Cambio-De-Adaptador/bin/Debug/net10.0/CambioDeAdaptador.dll
Test run for /tmp/guia/Examples/02-Cambio-De-Adaptador/bin/Debug/net10.0/CambioDeAdaptador.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
Passed!  - Failed:     0, Passed:    18, Skipped:     0, Total:    18, Duration: 1 s - CambioDeAdaptador.dll (net10.0)
```

Las 18, por nombre:

```text
  Passed ElModoFalso_ConservaLosMetadatosDelAdaptadorElegido [12 ms]
  Passed LasOpcionesDelRegistro_SonLasQueVeElEspia(OllamaSharp) [12 ms]
  Passed LasOpcionesDelRegistro_SonLasQueVeElEspia(OpenAIv1) [< 1 ms]
  Passed LaVia_SeEligePorArgumento([],2) [2 ms]
  Passed LaVia_SeEligePorArgumento(["--adaptador", "ollamasharp"],1) [< 1 ms]
  Passed LaVia_SeEligePorArgumento(["--adaptador", "openai-v1"],1) [< 1 ms]
  Passed LosDosAdaptadores_InformanProveedoresDistintos_SinRed [5 ms]
  Passed SoloProgramCs_NombraLosAdaptadores [2 ms]
  Passed UnaViaDesconocida_SeRechaza [< 1 ms]
  Passed ViaNativa_LlevaNumCtxYRazonamientoApagado [< 1 ms]
  Passed ViaV1_NoLlevaNumCtx_PeroSiRazonamientoApagado [< 1 ms]
  Passed ElMensajeTool_ViajaEnElFormatoDeCadaVia [274 ms]
  Passed LaCredencial_NoViajaEnElCuerpo(OllamaSharp) [360 ms]
  Passed LaCredencial_NoViajaEnElCuerpo(OpenAIv1) [101 ms]
  Passed LosCuerposCapturados_PasanLaCompuertaDeCabeceras [20 ms]
  Passed ToolChoice_LoEnviaElClientePorV1_YNoExisteEnLaNativa [2 ms]
  Passed ViaNativa_LlevaNumCtxTopKYNumPredict [1 ms]
  Passed ViaV1_DescartaTopKYNumCtx_YTraduceMaxOutputTokens [1 ms]
```

## Lo que mostró, y lo que no se corrió

- **Con sólo `Examples/` montada**, en una corrida anterior del mismo día, pasaron 17 y se saltó `LosCuerposCapturados_PasanLaCompuertaDeCabeceras`, con el motivo «no se encontró tools/compuerta-cabeceras.sh (ARNES_GUIA vacía y fuera del árbol de la guía)». Con la carpeta de la guía entera, pasa. La imagen no trae `jq`, y la prueba pasó igual.
- **El README del ejemplo no da un número de pruebas:** el 18 es de esta corrida.
- **`SoloProgramCs_NombraLosAdaptadores` pasa.** Comprueba por texto que sólo `Program.cs` nombra los adaptadores; EJ-N12.20 comprueba lo mismo con `ArquitecturaTests`, por las referencias de los ensamblados.
- **No se corrió:** `dotnet run -- --fake`, cuya «Salida esperada» está en el `README.md` del ejemplo, ni la corrida con modelo. El ejemplo registra esa corrida como «no medido»: «el pedido por /v1 con tope de salida no respondió en 600 s» (`README.md`, «Corrida vigente»). Con modelo, es SIN VERIFICAR.
