# Avisos de terceros

Los componentes de terceros que el sistema de esta carpeta usa al correr, con su licencia. Es la continuación de la tabla del repositorio del caso (EJ-N6.3): cada componente nuevo entra en la misma rama que lo agrega, y aquí entra con `compose.yaml` la imagen de la base.

| Componente | Versión | Licencia | Dónde se verificó | Se entrega |
| --- | --- | --- | --- | --- |
| .NET (runtimes `Microsoft.NETCore.App` y `Microsoft.AspNetCore.App`) | 10.0.14, de la imagen `mcr.microsoft.com/dotnet/aspnet:10.0.14` | MIT | `/usr/share/dotnet/LICENSE.txt` dentro de la imagen de la API («The MIT License (MIT)») | dentro de las imágenes de la API y del panel, que se construyen en cada instalación |
| Imagen `postgis/postgis` (sus Dockerfile y guiones de inicio) | etiqueta `18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269` | MIT | etiqueta `org.opencontainers.image.source` de la imagen: `https://github.com/postgis/docker-postgis`; su `LICENSE`, con la API de GitHub (`spdx_id: MIT`), el 2026-12-09 | no: cada instalación la baja de Docker Hub |
| PostgreSQL | 18.7 (`PG_VERSION=18.7-1.pgdg13+5`) | PostgreSQL (más BSD-3-Clause y otras para partes) | `/usr/share/doc/postgresql-18/copyright` dentro de la imagen de la base | no, como la imagen |
| PostGIS | 3.7.0 (`POSTGIS_VERSION=3.7.0+dfsg-2.pgdg13+1`) | GPL-2+ (más Apache-2.0, Expat y BSL-1.0 para partes) | `/usr/share/doc/postgresql-18-postgis-3/copyright` dentro de la imagen de la base | no, como la imagen |

La imagen de la base trae además el sistema Debian y sus paquetes, cada uno con su archivo en `/usr/share/doc/<paquete>/copyright`. No se listan uno por uno porque el sistema no los entrega: los baja quien instala, con la imagen.
