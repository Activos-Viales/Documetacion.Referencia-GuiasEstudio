# La imagen de la API del tramo en el mapa, en dos etapas.
# Se construye desde la raíz del repositorio, que es el contexto (compose.yaml lo hace con «up --build»):
#   docker build -f Integracion/ID-3-Tramo-En-El-Mapa/api/Dockerfile -t guias-id3-api:0.1.0 .
# Dockerfile.dockerignore, al lado de este archivo, deja entrar al contexto sólo lo que se compila.

# Etapa 1: compila y publica. Etiqueta de parche fija, la del global.json de la raíz; nunca «latest».
FROM mcr.microsoft.com/dotnet/sdk:10.0.403 AS build
WORKDIR /src
COPY global.json Directory.Packages.props ./
COPY Integracion/ID-3-Tramo-En-El-Mapa/api/Tramos.Id3.Api.csproj Integracion/ID-3-Tramo-En-El-Mapa/api/
RUN dotnet restore Integracion/ID-3-Tramo-En-El-Mapa/api/Tramos.Id3.Api.csproj
# La capa GeoJSON de EJ-N9.6 entra por su ruta: el proyecto la compila con <Compile Include>, sin copia en el repositorio.
COPY Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/src/EJ-N9.6.Capa/CapaGeoJson.cs Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/src/EJ-N9.6.Capa/
COPY Integracion/ID-3-Tramo-En-El-Mapa/api/ Integracion/ID-3-Tramo-En-El-Mapa/api/
RUN dotnet publish Integracion/ID-3-Tramo-En-El-Mapa/api/Tramos.Id3.Api.csproj -c Release -o /app --no-restore

# Etapa 2: lo publicado. La imagen final de la guía de entorno es aspnet:10.0.14 (EJ-N6.10); aquí se reusa la del SDK
# para no sumar otra imagen al ejemplo. Corre con el usuario sin privilegios «app» que traen las imágenes de .NET.
FROM mcr.microsoft.com/dotnet/sdk:10.0.403
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
# Ninguna clave aquí: ConnectionStrings__Capa llega por variable al correr.
ENTRYPOINT ["dotnet", "Tramos.Id3.Api.dll"]
