# EJ-N1.15 · El ADR «capas como proyectos», con la alternativa descartada

**Qué demuestra.** Cómo se escribe un ADR del caso con su decisión, su contexto, sus alternativas y sus consecuencias, y cómo una alternativa se descarta con una corrida y no con una opinión. El ADR está en `docs/adr/0001-capas-como-proyectos.md`. La alternativa descartada, las capas como carpetas de un solo proyecto vigiladas por una prueba, está armada en `alternativa-carpetas/` para verla fallar.

**Tema.** T-N1.7.2 (capítulo de U-N1.7). Usa como prueba la salida de EJ-N1.11 (T-N1.2.1 y T-N1.6.1), que no se modifica.

**Precondiciones.** El SDK que fija `global.json` en la raíz del repo (10.0.403), o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`. No pide base; pide red para el primer restore.

**Qué hay en la carpeta.**

| Ruta | Qué es |
| --- | --- |
| `docs/adr/0001-capas-como-proyectos.md` | el ADR |
| `alternativa-carpetas/src/EJ-N1.15.Tramos.Carpetas/` | un solo proyecto con las capas como carpetas: `Domain/Tramo.cs`, `Application/IRepositorioDeTramos.cs`, `Infrastructure/RepositorioDeTramosEnMemoria.cs` |
| `alternativa-carpetas/tests/EJ-N1.15.Tramos.Carpetas.Tests/` | `AltaTests` (el repositorio guarda un tramo) y `ArquitecturaTests`, la prueba que vigila la regla: mira la firma de cada tipo del dominio (campos, propiedades, parámetros y retornos) |
| `SALIDA.md` | la corrida, con las fallas provocadas y el contraste con EJ-N1.11 |

**Cómo se corre** (desde `alternativa-carpetas/`):

```bash
dotnet build EJ-N1.15-Alternativa-Carpetas.slnx
dotnet test EJ-N1.15-Alternativa-Carpetas.slnx
```

**Las fallas que se provocan** (`SALIDA.md`, pasos 3 a 5). Se agrega `Domain/TramoQueSeGuarda.cs`, que nombra un tipo de `Infrastructure`:
1. en una propiedad: compila, y la prueba de arquitectura falla;
2. dentro de un método: compila, y la prueba pasa, porque no mira el cuerpo de los métodos;
3. una falla equivalente en una copia de EJ-N1.11, con una capa por proyecto: no compila (`CS0234`).

Después de cada falla se borra el archivo: el estado final es el de la carpeta.

**Resultado esperado.** Con carpetas, la regla depende de lo que la prueba mire; con proyectos, el compilador rechaza la falla. Es la consecuencia que registra el ADR.
