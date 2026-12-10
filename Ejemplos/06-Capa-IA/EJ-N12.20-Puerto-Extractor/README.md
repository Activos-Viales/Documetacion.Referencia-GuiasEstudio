# EJ-N12.20 · El puerto del extractor

Una API mínima que recibe el texto del inspector («Anotá un bacheo de 0,60 m² en el km 3,2 del tramo RN99990020.») y devuelve una propuesta de bacheo lista para revisar. El modelo queda detrás de un **puerto propio de Application**, `IExtractorDeBacheo`, y lo implementa un adaptador de `Infrastructure/AI` que sólo conoce `IChatClient`. Las reglas viven en Application y en el dominio, y se prueban sin modelo.

Los datos son ILUSTRATIVOS: los dos tramos del conjunto de ejemplo de las guías (`RN99990020`, de 0 a 12,5 km, y `RN99990030`, de 12,5 a 20 km), en memoria.

## Dónde vive cada pieza

| Capa | Proyecto | Qué tiene | Paquetes de IA |
| --- | --- | --- | --- |
| Domain | `src/EJ-N12.20.Tramos.Domain` | `Tramo` (reducido) y `Bacheo`, con sus reglas: progresiva dentro del tramo, área mayor que cero, nace `Detectado` | ninguno |
| Application | `src/EJ-N12.20.Tramos.Application` | el puerto `IExtractorDeBacheo`, `PropuestaDeBacheo` (todo anulable) y el caso de uso `ProponerBacheoDesdeTexto` | ninguno |
| Infrastructure | `src/EJ-N12.20.Tramos.Infrastructure` | `AI/ExtractorDeBacheo` (el adaptador), `AI/ClienteGuionado` (un `IChatClient` sin red), `AI/OpcionesDeIA` y `DependencyInjection`, el único archivo que nombra un proveedor | `Microsoft.Extensions.AI`, `OllamaSharp` |
| Presentation | `src/EJ-N12.20.Tramos.WebAPI` | `Program.cs`: la raíz de composición y el endpoint `POST /api/bacheos/propuesta-desde-texto`, que llama al caso de uso | ninguno |

El caso de uso no guarda nada: devuelve una propuesta. Un dato que el texto no dice se trata como ausente aunque el extractor lo haya dado, y se pide.

## La configuración

Todo sale de la sección `IA`, que se pasa por variable de entorno. `appsettings.json` sólo dice `"Proveedor": "guion"`: ni dirección ni modelo ni clave.

| Variable | Valores | Para qué |
| --- | --- | --- |
| `IA__Proveedor` | `guion` (el de `appsettings.json`) u `ollama` | elige el `IChatClient`: el guionado, sin red, o el del servidor Ollama local |
| `IA__Endpoint` | una dirección completa, `http://…` | la dirección del servidor; con `ollama`, obligatoria |
| `IA__Modelo` | por ejemplo `qwen3.5:4b` | el modelo del servidor; con `ollama`, obligatorio |

Con `ollama` y sin `IA__Endpoint` o sin `IA__Modelo`, la API no arranca y dice qué falta.

## Cómo se corre

Con Docker y la imagen del SDK fijada, desde esta carpeta. Se monta la raíz del repo, porque ahí están `global.json` y `Directory.Packages.props`:

```bash
docker run --rm -u $(id -u):$(id -g) -e HOME=/tmp \
  -v "$PWD/../../..":/repo -w /repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet test --filter "Category!=LLM"
```

La API, con el guion, publicada sólo en el loopback:

```bash
docker run --rm -u $(id -u):$(id -g) -e HOME=/tmp -p 127.0.0.1:8080:8080 -e ASPNETCORE_URLS=http://+:8080 \
  -v "$PWD/../../..":/repo -w /repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet run --project src/EJ-N12.20.Tramos.WebAPI --no-launch-profile
```

Y desde otra terminal:

```bash
curl -s -H 'Content-Type: application/json' \
  -d '{"texto":"Anotá un bacheo de 0,60 m² en el km 3,2 del tramo RN99990020."}' \
  http://127.0.0.1:8080/api/bacheos/propuesta-desde-texto
```

Para usar el servidor Ollama local se agregan `-e IA__Proveedor=ollama -e IA__Endpoint=<dirección del servidor> -e IA__Modelo=qwen3.5:4b`, sin recompilar. Cómo llega un contenedor a ese servidor lo muestra EJ-N12.25: este ejemplo no se corrió contra un modelo.

## Las pruebas

- **Sin modelo** (`dotnet test --filter "Category!=LLM"`): el caso de uso con un extractor fijo, sin `IChatClient`; el adaptador con el cliente guionado; la configuración; la arquitectura (Domain, Application y WebAPI no referencian paquetes de IA); y la API entera con el guion.
- **Con modelo** (`[Category("LLM")]`, `ConModeloTests`): contra el servidor de `IA__Endpoint`, con el modelo de `IA__Modelo`; ninguna de las dos tiene valor por omisión. Si falta alguna, o si el servidor no responde, se salta con el motivo. Afirma lo que garantiza el código, no lo que dice el modelo: con un texto que no trae el área, la propuesta no puede quedar lista.

## Las fallas provocadas

1. **El modelo en Application.** Copiá `falla/ExtractorEnApplication.cs` a `src/EJ-N12.20.Tramos.Application/` y agregá `<PackageReference Include="Microsoft.Extensions.AI" />` al `.csproj` de Application. Compila y la API anda; `Application_NoReferenciaIA` da rojo. Para volver atrás, borrá el archivo y la línea.
2. **Un proveedor sin dirección.** `IA__Proveedor=ollama` sin `IA__Endpoint`: la API no arranca.

Las órdenes y su salida están en `SALIDA.md`.
