# EJ-N12.20 · Salida

El puerto del extractor, sin modelo: las pruebas, la API con el cliente guionado, el mismo binario con otro proveedor elegido por variable y dos fallas provocadas.

## Qué se corrió

- **Fecha:** 2026-12-09 (hora de Argentina). Paso 1, entre las 20:29 y las 20:32, repetido después de quitar de `ConModeloTests` los valores por omisión de la dirección y del modelo; pasos 2 y 5, de 15:32:35 a 15:33:06; los registros completos de la API (pasos 3 y 4), a las 15:44; el paso 2, otra vez, el 2026-12-10 a las 01:18 (ver «Cómo se corrió»).
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`); `dotnet --version` = `10.0.403`. Con `--user` y `HOME=/tmp`, 2 CPU y 4 GB, en una máquina Linux.
- **Paquetes**, los de `Directory.Packages.props` de la raíz: `Microsoft.Extensions.AI` 10.11.0, `OllamaSharp` 5.5.0, `Microsoft.AspNetCore.Mvc.Testing` 10.0.11, `NUnit` 4.3.2, `NUnit3TestAdapter` 5.0.0 y `Microsoft.NET.Test.Sdk` 17.14.0.
- **Sin modelo:** todo corre con el proveedor `guion`. El paso 3 elige `ollama` pero no llama al servidor. Ninguna prueba `[Category("LLM")]` se corrió: lo que hace un modelo de verdad con este puerto queda SIN VERIFICAR aquí y se mide en EJ-N12.25.
- **Cómo se corrió:** el paso 1, tal como está escrito, con la raíz del repositorio montada en `/repo`. Los pasos 3 a 5, con la carpeta del ejemplo, `global.json` y `Directory.Packages.props` copiados dentro del contenedor a `/tmp/repo`; por eso sus rutas empiezan así. El paso 2 se volvió a correr el 2026-12-10, de 01:17:44 a 01:19:21 (hora de Argentina), tal como está escrito: la orden `docker run` de abajo, con `--name`, 2 CPU y 4 GB, y los cuatro `curl` desde la máquina, afuera del contenedor, contra el puerto publicado en `127.0.0.1:8080`. Las cuatro respuestas fueron las mismas que en la primera corrida, que mandó los `curl` desde adentro del contenedor.
- **Recortes:** en el paso 1 se quitaron las líneas en blanco. Los pasos 3 y 4 usan `--no-build`: van después del paso 1, que compila.

## Resultado, paso por paso

| Paso | Qué | Resultado |
| --- | --- | --- |
| 1 | `dotnet test --filter "Category!=LLM"` | 18 pruebas, 18 pasan; la de modelo, sin variables, se salta con su motivo |
| 2 | la API con el guion, cuatro pedidos | completo y válido: 200 con la propuesta; área inventada: 422 «Falta: área.»; km 13: 422 por la regla del tramo; texto sin datos: 422 «No se pudo interpretar el pedido» |
| 3 | el mismo binario con `IA__Proveedor=ollama` | arranca y registra «proveedor ollama, modelo qwen3.5:4b», sin recompilar |
| 4 | falla provocada: `ollama` sin `IA__Endpoint` | no arranca: `OptionsValidationException` con el mensaje de lo que falta; código de salida 134 |
| 5 | falla provocada: el modelo en Application | compila; `Application_NoReferenciaIA` da rojo y nombra `Microsoft.Extensions.AI.Abstractions` |

## 1. Las pruebas sin modelo

Desde esta carpeta:

```bash
docker run --rm -u $(id -u):$(id -g) -e HOME=/tmp \
  -v "$PWD/../../..":/repo -w /repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet test --filter "Category!=LLM"
```

```text
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Domain/EJ-N12.20.Tramos.Domain.csproj (in 89 ms).
  Restored /repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Application/EJ-N12.20.Tramos.Application.csproj (in 34 ms).
  Restored /repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.WebAPI/EJ-N12.20.Tramos.WebAPI.csproj (in 3.7 sec).
  Restored /repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Infrastructure/EJ-N12.20.Tramos.Infrastructure.csproj (in 12 ms).
  Restored /repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/tests/EJ-N12.20.Tramos.Tests/EJ-N12.20.Tramos.Tests.csproj (in 7.62 sec).
  EJ-N12.20.Tramos.Domain -> /repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N12.20.Tramos.Application -> /repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N12.20.Tramos.Infrastructure -> /repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N12.20.Tramos.WebAPI -> /repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N12.20.Tramos.Tests -> /repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/tests/EJ-N12.20.Tramos.Tests/bin/Debug/net10.0/Tramos.Tests.dll
Test run for /repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/tests/EJ-N12.20.Tramos.Tests/bin/Debug/net10.0/Tramos.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
Passed!  - Failed:     0, Passed:    18, Skipped:     0, Total:    18, Duration: 773 ms - Tramos.Tests.dll (net10.0)
```

Las 18, por nombre (`--logger "console;verbosity=normal"`):

```text
  Passed Application_NoReferenciaIA [5 ms]
  Passed Domain_NoReferenciaIA [< 1 ms]
  Passed Infrastructure_EsLaQueReferenciaIA [2 ms]
  Passed WebAPI_NoReferenciaIA [< 1 ms]
  Passed ConOllama_ElModeloSaleDeLaConfiguracion [28 ms]
  Passed ConOllama_SinEndpoint_NoArranca [18 ms]
  Passed SinProveedor_NoArranca [< 1 ms]
  Passed AreaInventada_422ConLoQueFalta [162 ms]
  Passed PedidoCompleto_200ConLaPropuesta [5 ms]
  Passed ElJsonDelModelo_SeVuelvePropuesta [2 ms]
  Passed LosNullDelModelo_LleganComoNull [< 1 ms]
  Passed UnaRespuestaQueNoEsJson_DaNull [1 ms]
  Passed Completa_Y_Valida_QuedaLista [1 ms]
  Passed FueraDelTramo_LaReglaDelDominioLaRechaza [1 ms]
  Passed SinInterpretacion_QuedaElFormulario [< 1 ms]
  Passed TramoQueNoExiste_SeRechaza [< 1 ms]
  Passed UnDatoEnNull_SePide [1 ms]
  Passed UnDatoQueElTextoNoDice_SePide [< 1 ms]
```

La prueba con modelo, sin `IA__Endpoint` ni `IA__Modelo`, en la misma corrida:

```bash
docker run --rm -u $(id -u):$(id -g) -e HOME=/tmp \
  -v "$PWD/../../..":/repo -w /repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet test --no-build --filter "Category=LLM" --logger "console;verbosity=normal"
```

```text
Test run for /repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/tests/EJ-N12.20.Tramos.Tests/bin/Debug/net10.0/Tramos.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/tests/EJ-N12.20.Tramos.Tests/bin/Debug/net10.0/Tramos.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
ConElModelo_NingunDatoInventadoLlegaALaPropuesta: Sin IA__Endpoint o sin IA__Modelo: esta prueba no tiene valores por omisión.
NUnit Adapter 5.0.0.0: Test execution complete
  Skipped ConElModelo_NingunDatoInventadoLlegaALaPropuesta [16 ms]
Test Run Successful.
Total tests: 1
    Skipped: 1
 Total time: 0.9026 Seconds
```

Sin las dos variables, la prueba no inventa un servidor: se salta y dice qué falta.

## 2. La API con el guion

```bash
docker run --rm -u $(id -u):$(id -g) -e HOME=/tmp -p 127.0.0.1:8080:8080 -e ASPNETCORE_URLS=http://+:8080 \
  -v "$PWD/../../..":/repo -w /repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet run --project src/EJ-N12.20.Tramos.WebAPI --no-launch-profile
```

El registro de la API, completo (con la orden de arriba; se cortó con `docker stop` después de los cuatro pedidos):

```text
info: Tramos.WebAPI[0]
      Capa de IA: proveedor guion, modelo (ninguno), servidor (ninguno)
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://+:8080'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://[::]:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Production
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.WebAPI
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
```

Los cuatro pedidos, desde la máquina, cada uno con su respuesta y su código HTTP:

```console
$ curl -s -w '\n[HTTP %{http_code}]\n' -H 'Content-Type: application/json' \
    -d '{"texto":"Anotá un bacheo de 0,60 m² en el km 3,2 del tramo RN99990020."}' \
    http://127.0.0.1:8080/api/bacheos/propuesta-desde-texto
{"codigoDeTramo":"RN99990020","progresivaKm":3.2,"areaM2":0.60,"estado":"Detectado"}
[HTTP 200]
```

```console
$ curl -s -w '\n[HTTP %{http_code}]\n' -H 'Content-Type: application/json' \
    -d '{"texto":"Anotá un bacheo en el km 3,2 del tramo RN99990020. No medí el área."}' \
    http://127.0.0.1:8080/api/bacheos/propuesta-desde-texto
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"Faltan datos","status":422,"detail":"Falta: área.","faltan":["área"]}
[HTTP 422]
```

```console
$ curl -s -w '\n[HTTP %{http_code}]\n' -H 'Content-Type: application/json' \
    -d '{"texto":"Anotá un bacheo de 0,5 m² en el km 13 del tramo RN99990020."}' \
    http://127.0.0.1:8080/api/bacheos/propuesta-desde-texto
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"La propuesta no cumple las reglas","status":422,"detail":"El bacheo tiene que estar dentro del tramo: entre 0 y 12.5 km."}
[HTTP 422]
```

```console
$ curl -s -w '\n[HTTP %{http_code}]\n' -H 'Content-Type: application/json' \
    -d '{"texto":"Hay un pozo grande cerca del puente."}' \
    http://127.0.0.1:8080/api/bacheos/propuesta-desde-texto
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"No se pudo interpretar el pedido","status":422,"detail":"Cargalo con el formulario de alta."}
[HTTP 422]
```

Qué mirar:
- En el segundo pedido el guion hace de modelo malo: devuelve `"areaM2":1.0`, que el texto no dice. El caso de uso lo trata como ausente y lo pide.
- En el tercero, los tres datos están en el texto, pero la regla del dominio rechaza el km 13 en un tramo de 0 a 12,5 km.
- El cuarto texto no está en el guion: el cliente responde «No entendí el pedido.», que no es JSON, y el extractor devuelve `null`.

## 3. El mismo binario, otro proveedor

Sin recompilar (`--no-build`), con tres variables:

```bash
docker run --rm -u $(id -u):$(id -g) -e HOME=/tmp -p 127.0.0.1:8080:8080 -e ASPNETCORE_URLS=http://+:8080 \
  -e IA__Proveedor=ollama -e IA__Endpoint=http://host.docker.internal:11435 -e IA__Modelo=qwen3.5:4b \
  -v "$PWD/../../..":/repo -w /repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet run --no-build --project src/EJ-N12.20.Tramos.WebAPI --no-launch-profile
```

```text
info: Tramos.WebAPI[0]
      Capa de IA: proveedor ollama, modelo qwen3.5:4b, servidor http://host.docker.internal:11435
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://127.0.0.1:8080'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://127.0.0.1:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Production
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.WebAPI
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
```

La API arranca con el otro proveedor y no llama al servidor hasta el primer pedido; no se mandó ninguno. Que la dirección `http://host.docker.internal:11435` responda desde el contenedor no se probó aquí.

## 4. Falla provocada: un proveedor sin dirección

```bash
docker run --rm -u $(id -u):$(id -g) -e HOME=/tmp -e IA__Proveedor=ollama -e IA__Modelo=qwen3.5:4b \
  -v "$PWD/../../..":/repo -w /repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet run --no-build --project src/EJ-N12.20.Tramos.WebAPI --no-launch-profile
```

```text
Unhandled exception. Microsoft.Extensions.Options.OptionsValidationException: Con el proveedor «ollama», IA__Endpoint es obligatorio y tiene que ser una dirección completa (http://…).
   at Microsoft.Extensions.Options.OptionsFactory`1.Create(String name)
   at Microsoft.Extensions.Options.UnnamedOptionsManager`1.get_Value()
   at Program.<Main>$(String[] args) in /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.WebAPI/Program.cs:line 27
[código de salida: 134]
```

El código de salida 134 es el de un proceso abortado por una excepción sin manejar. El mensaje es el de la validación de `OpcionesDeIA` en `DependencyInjection.cs`.

## 5. Falla provocada: el modelo en Application

Sobre una copia de la carpeta (para no ensuciar el repo):

```bash
cp falla/ExtractorEnApplication.cs src/EJ-N12.20.Tramos.Application/
sed -i "s|</Project>|  <ItemGroup><PackageReference Include=\"Microsoft.Extensions.AI\" /></ItemGroup>\n</Project>|" \
  src/EJ-N12.20.Tramos.Application/EJ-N12.20.Tramos.Application.csproj
tail -n 3 src/EJ-N12.20.Tramos.Application/EJ-N12.20.Tramos.Application.csproj
```

```text
  <ItemGroup><PackageReference Include="Microsoft.Extensions.AI" /></ItemGroup>
</Project>
```

```bash
docker run --rm -u $(id -u):$(id -g) -e HOME=/tmp \
  -v "$PWD/../../..":/repo -w /repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor \
  mcr.microsoft.com/dotnet/sdk:10.0.403 \
  sh -c 'dotnet test --filter "FullyQualifiedName~Arquitectura" 2>&1 | grep -E "Failed |Passed |error|Expected|But was|Failed!|Passed!"'
```

```text
  Failed Application_NoReferenciaIA [19 ms]
  Expected: <empty>
  But was:  < "Microsoft.Extensions.AI.Abstractions" >
Failed!  - Failed:     1, Passed:     3, Skipped:     0, Total:     4, Duration: 21 ms - Tramos.Tests.dll (net10.0)
```

La clase compila y la API seguiría andando: el compilador no lo impide. La prueba mira las referencias del ensamblado compilado, y lo que aparece es `Microsoft.Extensions.AI.Abstractions`, donde vive `IChatClient`.

## Lo que no se corrió

- `ConModeloTests` (`[Category("LLM")]`), contra el servidor Ollama local: SIN VERIFICAR. Sin `IA__Endpoint` o sin `IA__Modelo` se salta (paso 1). Si se corre, la respuesta del modelo no es determinista y se registran el modelo, la versión del servidor y la fecha.
