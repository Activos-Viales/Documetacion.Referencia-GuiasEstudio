# Ejemplos de las guías de estudio

El catálogo de los ejemplos puntuales: cada uno demuestra un tema de una guía y remite a él por su id. Un ejemplo no explica teoría.

## Índice

- [Cómo se abre](#cómo-se-abre)
- [Cómo se corre](#cómo-se-corre)
- [Carpetas](#carpetas)
- [Catálogo](#catálogo)

## Cómo se abre

- **En Visual Studio (Windows):** abrí `Ejemplos/Ejemplos.sln`. Las carpetas de la solución son las mismas que las del disco: una por guía y, dentro, un ejemplo por carpeta.
- **En la terminal (Windows, Linux o macOS):** desde la raíz del repo, `dotnet sln Ejemplos/Ejemplos.sln list`.
- **El SDK** lo fija `global.json`, en la raíz del repo; las versiones de los paquetes, `Directory.Packages.props`. Comprobá tu SDK con `dotnet --version` desde la raíz.

## Cómo se corre

- **Todo .NET de un tirón:** `dotnet build Ejemplos/Ejemplos.sln` y `dotnet test Ejemplos/Ejemplos.sln`.
- **Las pruebas que piden base, navegador o modelo** llevan categoría, para correr las demás sin ellas.
- **Lo que no es .NET** (Python, Node, QGIS) entra como archivo de la solución y se corre desde la terminal, con las instrucciones del `README.md` de su ejemplo.
- **Cada ejemplo** trae `README.md` (qué demuestra, precondiciones, cómo se corre y resultado esperado), `src/`, `tests/` y `SALIDA.md` (la salida capturada y el SDK con que se obtuvo).

## Carpetas

| Carpeta | Guía |
| --- | --- |
| `01-Clean/` | 1 · Arquitectura .NET Clean |
| `02-Pruebas/` | 2 · Pruebas: unitarias, de integración y E2E |
| `03-Tradicional/` | 3 · Desarrollo tradicional |
| `04-Agentes/` | 4 · Agentes, orquestación, skills y memoria (`00-Comun/`: datos inventados, tareas y verificación) |
| `05-SDD/` | 5 · Desarrollo con SDD |
| `06-Capa-IA/` | 6 · Capa de IA y aplicaciones conversacionales |
| `07-Movil/` | 7 · Aplicaciones móviles con UICascaron |
| `Complementos/` | Complementos: entorno, contenedores, Git y CI; mapas y GIS |

## Catálogo

| Id | Qué demuestra | Tema que lo usa | Estado | Carpeta |
| --- | --- | --- | --- | --- |
