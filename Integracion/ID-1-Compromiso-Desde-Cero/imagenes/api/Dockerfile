# La imagen de la API de ID-1 desde I2 (el paso EJ-N4.20 de la cadena), en dos etapas. Es la receta de EJ-N6.10
# (guía de Entorno) con el paso de la cadena que usa ID-1 en este incremento.
# Se construye desde la raíz del repositorio, que es el contexto (compose.yaml lo hace con «build»):
#   docker build -f Integracion/ID-1-Compromiso-Desde-Cero/imagenes/api/Dockerfile -t tramos-api:i2 .
# El código no se copia a esta carpeta: la etapa de compilación lo toma por su ruta en el repositorio.

# Etapa 1, «build»: el SDK de la versión del global.json de la raíz (10.0.403), con etiqueta fija.
FROM mcr.microsoft.com/dotnet/sdk:10.0.403 AS build
ARG EJ=Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src
ARG PREFIJO=EJ-N4.20
WORKDIR /src

# Primero lo que decide las versiones y los proyectos, para que el restore se reuse del caché.
COPY global.json Directory.Packages.props ./
COPY ${EJ}/${PREFIJO}.Tramos.Domain/${PREFIJO}.Tramos.Domain.csproj                 ${EJ}/${PREFIJO}.Tramos.Domain/
COPY ${EJ}/${PREFIJO}.Tramos.Application/${PREFIJO}.Tramos.Application.csproj       ${EJ}/${PREFIJO}.Tramos.Application/
COPY ${EJ}/${PREFIJO}.Tramos.Infrastructure/${PREFIJO}.Tramos.Infrastructure.csproj ${EJ}/${PREFIJO}.Tramos.Infrastructure/
COPY ${EJ}/${PREFIJO}.Tramos.Contracts/${PREFIJO}.Tramos.Contracts.csproj           ${EJ}/${PREFIJO}.Tramos.Contracts/
COPY ${EJ}/${PREFIJO}.Tramos.WebAPI/${PREFIJO}.Tramos.WebAPI.csproj                 ${EJ}/${PREFIJO}.Tramos.WebAPI/
RUN dotnet restore ${EJ}/${PREFIJO}.Tramos.WebAPI/${PREFIJO}.Tramos.WebAPI.csproj

# Después, el código de las cinco capas.
COPY ${EJ}/ ${EJ}/
RUN dotnet publish ${EJ}/${PREFIJO}.Tramos.WebAPI/${PREFIJO}.Tramos.WebAPI.csproj -c Release -o /app --no-restore

# Etapa 2, la imagen final: el runtime de ASP.NET Core que trae el SDK 10.0.403, y lo publicado.
FROM mcr.microsoft.com/dotnet/aspnet:10.0.14
WORKDIR /app
COPY --from=build /app .
# El usuario sin privilegios «app» que traen las imágenes de .NET.
USER $APP_UID
EXPOSE 8080
# Ninguna clave ni cadena de conexión aquí: ConnectionStrings__Tramos llega por variable al correr.
ENTRYPOINT ["dotnet", "Tramos.WebAPI.dll"]
