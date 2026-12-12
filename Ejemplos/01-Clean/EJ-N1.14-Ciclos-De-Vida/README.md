# EJ-N1.14 · Cuánto vive lo que entrega el contenedor

**Qué demuestra.** Los tres ciclos de vida del contenedor de .NET (Singleton, Scoped y Transient), elegidos y justificados en el registro de cada capa, y la dependencia cautiva: un caso de uso registrado como Singleton se queda con la unidad de trabajo que recibió la primera vez y la usa en todos los pedidos. Las pruebas miran el registro real de `Program.cs`, y cada ámbito (`CreateScope`) hace de un pedido.

**Tema.** T-N1.3.3 (capítulo de U-N1.3). Lo usa también T-N1.3.2: `Program.cs` es el composition root, el único lugar que junta las capas.

**Es EJ-N1.13 más el registro.** Esta carpeta es la solución completa en este paso: una copia de EJ-N1.13 a la que se suma:

| Se suma | Dónde |
| --- | --- |
| `AddApplication`: el caso de uso del alta, Scoped | `src/EJ-N1.14.Tramos.Application/DependencyInjection.cs` |
| `AddInfrastructure`: los adaptadores de los puertos, en memoria, cada uno con su ciclo de vida | `src/EJ-N1.14.Tramos.Infrastructure/DependencyInjection.cs` y `EnMemoria/` |
| las dos llamadas, en el composition root | `src/EJ-N1.14.Tramos.WebAPI/Program.cs` |
| cuatro pruebas de los ciclos de vida | `tests/EJ-N1.14.Tramos.WebAPI.Tests/CiclosDeVidaTests.cs` |
| el paquete `Microsoft.Extensions.DependencyInjection.Abstractions` (para `IServiceCollection`) | `Application` e `Infrastructure`; la versión, en `Directory.Packages.props` de la raíz |

Lo demás no cambia.

**Qué vive cuánto.**

| Servicio | Ciclo de vida | Por qué |
| --- | --- | --- |
| `AlmacenDeTramos` (hace de base, en memoria) | Singleton | lo confirmado en un pedido tiene que existir en el siguiente |
| `UnidadDeTrabajoEnMemoria` (`IUnidadDeTrabajo`) y `TramoRepositoryEnMemoria` (`ITramoRepository`) | Scoped | lo que un pedido prepara no lo ve ni lo confirma otro; el repositorio y el caso de uso del mismo pedido comparten la unidad |
| `ConsultaDeRutasEnMemoria` (`IConsultaDeRutas`) | Transient | no guarda nada propio |
| `AltaDeTramoHandler` | Scoped | recibe servicios Scoped: no puede vivir más que ellos |

La base en memoria es un recurso de este ejemplo: la base de verdad llega con EF Core, en la guía de persistencia. Ningún cliente (el panel) referencia `Infrastructure`: sólo la WebAPI, y sólo en `Program.cs`.

**Datos.** Los de la historia del alta del caso de estudio: rutas `RN9999`, `RN9998` y `RH0001`; altas de `RN99990040` (pavimentado, km 20 a 31,5) y `RN99990050` (no pavimentado, km 31,5 a 40). ILUSTRATIVOS.

**Precondiciones.** El SDK de `global.json` (10.0.403), o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, y red para el primer restore. Paquetes: los de `Directory.Packages.props`, en la raíz del repo.

**Cómo se corre** (desde esta carpeta):

```bash
dotnet test EJ-N1.14-Ciclos-De-Vida.slnx
```

**Resultado esperado.** Todas las pruebas en verde. La falla provocada (el caso de uso registrado como Singleton), lo que dice cada prueba y qué unidad de trabajo confirmó cada alta están en `SALIDA.md`.
