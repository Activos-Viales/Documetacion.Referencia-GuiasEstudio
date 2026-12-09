# La imagen de la API del tramo (EJ-N3.16), en dos etapas.
# Se construye desde la raíz del repositorio, que es el contexto:
#   docker build -f Ejemplos/Complementos/Entorno/EJ-N6.10/api/Dockerfile -t tramos-api:0.1.0 .
# El código no se copia a esta carpeta: la etapa de compilación lo toma por su ruta en el repositorio.

# Etapa 1, «build»: tiene el SDK, compila y publica. No llega a la imagen final.
# Etiqueta de parche fija: la del global.json de la raíz (10.0.403). Nunca «latest» ni «10.0», que se mueven.
FROM mcr.microsoft.com/dotnet/sdk:10.0.403 AS build
ARG EJ=Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src
WORKDIR /src

# Primero lo que decide las versiones y los proyectos: si sólo cambia el código, esta capa
# y la del restore se reusan del caché y no se vuelven a bajar los paquetes.
COPY global.json Directory.Packages.props ./
COPY ${EJ}/EJ-N3.16.Tramos.Domain/EJ-N3.16.Tramos.Domain.csproj                 ${EJ}/EJ-N3.16.Tramos.Domain/
COPY ${EJ}/EJ-N3.16.Tramos.Application/EJ-N3.16.Tramos.Application.csproj       ${EJ}/EJ-N3.16.Tramos.Application/
COPY ${EJ}/EJ-N3.16.Tramos.Infrastructure/EJ-N3.16.Tramos.Infrastructure.csproj ${EJ}/EJ-N3.16.Tramos.Infrastructure/
COPY ${EJ}/EJ-N3.16.Tramos.Contracts/EJ-N3.16.Tramos.Contracts.csproj           ${EJ}/EJ-N3.16.Tramos.Contracts/
COPY ${EJ}/EJ-N3.16.Tramos.WebAPI/EJ-N3.16.Tramos.WebAPI.csproj                 ${EJ}/EJ-N3.16.Tramos.WebAPI/
RUN dotnet restore ${EJ}/EJ-N3.16.Tramos.WebAPI/EJ-N3.16.Tramos.WebAPI.csproj

# Después, el código.
COPY ${EJ}/ ${EJ}/
RUN dotnet publish ${EJ}/EJ-N3.16.Tramos.WebAPI/EJ-N3.16.Tramos.WebAPI.csproj -c Release -o /app --no-restore

# Etapa 2, la imagen final: sólo el runtime de ASP.NET Core y lo publicado. Sin SDK y sin código fuente.
# aspnet:10.0.14 es el runtime que trae el SDK 10.0.403.
FROM mcr.microsoft.com/dotnet/aspnet:10.0.14
WORKDIR /app
COPY --from=build /app .
# El usuario sin privilegios «app» (uid 1654) que traen las imágenes de .NET.
USER $APP_UID
# La imagen escucha en el 8080 (ASPNETCORE_HTTP_PORTS=8080 viene de la imagen base).
EXPOSE 8080
# Ninguna clave ni cadena de conexión aquí: ConnectionStrings__Tramos llega por variable al correr.
ENTRYPOINT ["dotnet", "Tramos.WebAPI.dll"]
