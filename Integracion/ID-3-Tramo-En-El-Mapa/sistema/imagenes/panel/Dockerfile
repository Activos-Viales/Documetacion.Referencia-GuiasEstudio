# La imagen del panel de ID-3: el panel de ID-1 (I5) con la página del mapa. Tres etapas, porque el mapa son dos
# bundles de JavaScript que el repositorio no guarda: se construyen aquí, con el Node de la costura (EJ-N4.21).
# Se construye desde la raíz del repositorio, que es el contexto (compose.yaml lo hace con «build»):
#   docker build -f Integracion/ID-3-Tramo-En-El-Mapa/sistema/imagenes/panel/Dockerfile -t tramos-id3-panel .

# Etapa 1, «bundles»: Node 22.23.5 por su digest. npm ci respeta el package-lock.json de cada carpeta.
FROM node:22-alpine@sha256:1314fb30ec37592d5845e5a160d522c0e680972aa534549940b8d73bde88481a AS bundles
ARG COSTURA=Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo
ARG CAPA=Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa
WORKDIR /src
COPY ${COSTURA}/ ${COSTURA}/
COPY ${CAPA}/ ${CAPA}/
RUN cd ${COSTURA} && npm ci --no-audit --no-fund && npm run build
RUN cd ${CAPA} && npm ci --no-audit --no-fund && npm run build

# Etapa 2, «build»: el SDK con etiqueta fija. Los dist/ llegan de la etapa anterior, en su lugar del repositorio.
FROM mcr.microsoft.com/dotnet/sdk:10.0.403@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e AS build
ARG ID3=Integracion/ID-3-Tramo-En-El-Mapa/sistema
WORKDIR /src
COPY . .
COPY --from=bundles /src/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/dist/ Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/dist/
COPY --from=bundles /src/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa/dist/ Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa/dist/
RUN dotnet restore ${ID3}/src/ID-3.Tramos.Panel/ID-3.Tramos.Panel.csproj
RUN dotnet publish ${ID3}/src/ID-3.Tramos.Panel/ID-3.Tramos.Panel.csproj -c Release -o /app --no-restore

# Etapa 3, la imagen final: el runtime de ASP.NET Core y lo publicado (con wwwroot y los dos bundles).
FROM mcr.microsoft.com/dotnet/aspnet:10.0.14@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c
WORKDIR /app
COPY --from=build /app .
RUN mkdir /claves && chown $APP_UID /claves
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Tramos.Panel.dll"]
