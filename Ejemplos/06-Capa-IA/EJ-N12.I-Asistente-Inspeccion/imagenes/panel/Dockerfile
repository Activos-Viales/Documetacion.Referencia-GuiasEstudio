# La imagen del panel con la consola conversacional (EJ-N12.26), en dos etapas.
# Se construye desde la raíz del repositorio, que es el contexto:
#   docker build -f Ejemplos/06-Capa-IA/EJ-N12.I-Asistente-Inspeccion/imagenes/panel/Dockerfile -t guias-g6-panel:local .
# El panel de EJ-N12.26 es el ABM de EJ-N4.20 más la consola. Referencia, sin copiarlos, los contratos y los
# componentes de EJ-N4.20 y la raíz de IA de EJ-N12.25 (que a su vez usa el puerto de EJ-N12.20).
FROM mcr.microsoft.com/dotnet/sdk:10.0.403 AS build
ARG ABM=Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src
ARG IA=Ejemplos/06-Capa-IA
WORKDIR /src

COPY global.json Directory.Packages.props ./
COPY ${ABM}/EJ-N4.20.Tramos.Contracts/EJ-N4.20.Tramos.Contracts.csproj ${ABM}/EJ-N4.20.Tramos.Contracts/
COPY ${ABM}/EJ-N4.20.Componentes/EJ-N4.20.Componentes.csproj           ${ABM}/EJ-N4.20.Componentes/
COPY ${IA}/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Domain/EJ-N12.20.Tramos.Domain.csproj                 ${IA}/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Domain/
COPY ${IA}/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Application/EJ-N12.20.Tramos.Application.csproj       ${IA}/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Application/
COPY ${IA}/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Infrastructure/EJ-N12.20.Tramos.Infrastructure.csproj ${IA}/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Infrastructure/
COPY ${IA}/EJ-N12.25-Tres-Proveedores/src/EJ-N12.25.Proveedores/EJ-N12.25.Proveedores.csproj ${IA}/EJ-N12.25-Tres-Proveedores/src/EJ-N12.25.Proveedores/
COPY ${IA}/EJ-N12.26-Consola-Panel/src/EJ-N12.26.Consola/EJ-N12.26.Consola.csproj             ${IA}/EJ-N12.26-Consola-Panel/src/EJ-N12.26.Consola/
COPY ${IA}/EJ-N12.26-Consola-Panel/src/EJ-N12.26.Tramos.Panel/EJ-N12.26.Tramos.Panel.csproj   ${IA}/EJ-N12.26-Consola-Panel/src/EJ-N12.26.Tramos.Panel/
RUN dotnet restore ${IA}/EJ-N12.26-Consola-Panel/src/EJ-N12.26.Tramos.Panel/EJ-N12.26.Tramos.Panel.csproj

COPY ${ABM}/EJ-N4.20.Tramos.Contracts/ ${ABM}/EJ-N4.20.Tramos.Contracts/
COPY ${ABM}/EJ-N4.20.Componentes/      ${ABM}/EJ-N4.20.Componentes/
COPY ${IA}/EJ-N12.20-Puerto-Extractor/src/   ${IA}/EJ-N12.20-Puerto-Extractor/src/
COPY ${IA}/EJ-N12.25-Tres-Proveedores/src/   ${IA}/EJ-N12.25-Tres-Proveedores/src/
COPY ${IA}/EJ-N12.26-Consola-Panel/src/      ${IA}/EJ-N12.26-Consola-Panel/src/
# Sin --no-restore, a diferencia de la API. Con --no-restore la imagen se construye igual, pero el navegador recibe 404
# por _framework/blazor.web.js y la página nunca pasa a interactiva (la primera corrida, en SALIDA.md, G).
# Lo medido: después del restore de arriba, que corre con sólo los .csproj, obj/project.assets.json del panel no nombraba
# Microsoft.AspNetCore.App.Internal.Assets; el restore de este publish vuelve a restaurar sólo el proyecto del panel
# («7 of 8 projects are up-to-date for restore») y el guion responde 200. Por qué el primero no lo sumó no se averiguó.
RUN dotnet publish ${IA}/EJ-N12.26-Consola-Panel/src/EJ-N12.26.Tramos.Panel/EJ-N12.26.Tramos.Panel.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0.14
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
# La dirección de la API y la configuración de la consola llegan por variable (compose.ia.yaml).
ENTRYPOINT ["dotnet", "Tramos.Panel.dll"]
