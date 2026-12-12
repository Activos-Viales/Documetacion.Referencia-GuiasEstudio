# EJ-N9.10 · Leer el KMZ desde código (prueba exploratoria)

Ejemplo puntual y complementario del complemento de Mapas y GIS, capítulo U-N9.2 (T-N9.2.5). Estado: A CONSTRUIR, construido y corrido el 2026-12-09.

**Es una prueba exploratoria:** en el proyecto va en una rama que no se integra, sobre una base de prueba. Sirve para estimar cuánto costaría que el sistema lea el KMZ en vez de pegar la línea en QGIS (EJ-N9.3). No es parte del sistema.

## Qué demuestra

- Leer un KMZ con .NET sin paquetes extra: un ZIP (`System.IO.Compression`) con un KML (`System.Xml.Linq`).
- Validar la línea (dos puntos o más, grados de WGS 84), descartar la altura y cargarla en un tramo de prueba que no tiene dibujo.
- **Nunca reemplazar una geometría existente:** la regla va en la misma orden de escritura.
- El autor y la fecha los pone la base, con la cuenta que escribe.
- **Falla provocada:** con la cuenta de la aplicación, que no toca la geometría, la base rechaza la carga (`42501`).

Datos ILUSTRATIVOS. El KMZ es el de EJ-N9.3, leído por ruta relativa.

## Qué hay en la carpeta

| Ruta | Qué es |
| --- | --- |
| `EJ-N9.10-Leer-KMZ.slnx` | La solución: un proyecto de consola y uno de pruebas |
| `src/EJ-N9.10.LeerKmz/LectorKmz.cs` | El lector: del KMZ a las líneas, con su validación |
| `src/EJ-N9.10.LeerKmz/ImportadorDeGeometria.cs` | La carga: sólo si el tramo no tiene dibujo |
| `src/EJ-N9.10.LeerKmz/Program.cs` | La consola: `LeerKmz <archivo.kmz> <código del tramo>`, con la conexión en `ConnectionStrings__Tramos` |
| `src/base-de-prueba.sql` | La base de prueba: la capa `tramo`, el autor y la fecha, y las cuentas `importador_kmz` y `app_tramos` |
| `tests/EJ-N9.10.LeerKmz.Tests/` | 6 pruebas del lector, sin base, y 4 contra la base (`Category=Base`) |
| `correr.sh`, `paso-base.sh`, `paso-dotnet.sh` | La corrida en dos contenedores: la base y el SDK |
| `SALIDA.md` | La salida capturada, con las imágenes, sus digests y la fecha |

## Precondiciones

- Docker Engine y las imágenes `mcr.microsoft.com/dotnet/sdk:10.0.403` y `postgis/postgis:18-3.7` (etiquetas fijas, nunca `latest`).
- Acceso a NuGet para el restore. Las versiones salen del `Directory.Packages.props` de la raíz del repo, y el SDK, del `global.json`.

## Cómo se corre

Desde la raíz del repo de guías:

```bash
bash Ejemplos/Complementos/Mapas/EJ-N9.10-Leer-KMZ/correr.sh
```

Las pruebas sin base se corren solas con `dotnet test --filter "Category!=Base"` desde esta carpeta.

## Resultado

Ver `SALIDA.md`.
