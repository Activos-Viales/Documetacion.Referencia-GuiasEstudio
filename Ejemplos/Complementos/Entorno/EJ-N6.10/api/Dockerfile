# La imagen de la API del tramo (EJ-N3.16), en dos etapas.
# Se construye desde la raíz del repositorio, que es el contexto:
#   docker build -f Ejemplos/Complementos/Entorno/EJ-N6.10/api/Dockerfile -t tramos-api:0.1.0 .
# El código no se copia a esta carpeta: la etapa de compilación lo toma por su ruta en el repositorio.

# Etapa 1, «build»: tiene el SDK, compila y publica. No llega a la imagen final.
# Etiqueta de parche fija: la del global.json de la raíz (10.0.403). Nunca «latest» ni «10.0», que se mueven.
FROM mcr.microsoft.com/dotnet/sdk:10.0.403 AS build
ARG EJ=Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src
# El prefijo de los proyectos del paso de la cadena que se construye; ID-1 pasa EJ y PREFIJO de su incremento.
ARG PREFIJO=EJ-N3.16
WORKDIR /src

# Primero lo que decide las versiones y los proyectos: si sólo cambia el código, esta capa
# y la del restore se reusan del caché y no se vuelven a bajar los paquetes.
COPY global.json Directory.Packages.props ./
COPY ${EJ}/${PREFIJO}.Tramos.Domain/${PREFIJO}.Tramos.Domain.csproj                 ${EJ}/${PREFIJO}.Tramos.Domain/
COPY ${EJ}/${PREFIJO}.Tramos.Application/${PREFIJO}.Tramos.Application.csproj       ${EJ}/${PREFIJO}.Tramos.Application/
COPY ${EJ}/${PREFIJO}.Tramos.Infrastructure/${PREFIJO}.Tramos.Infrastructure.csproj ${EJ}/${PREFIJO}.Tramos.Infrastructure/
COPY ${EJ}/${PREFIJO}.Tramos.Contracts/${PREFIJO}.Tramos.Contracts.csproj           ${EJ}/${PREFIJO}.Tramos.Contracts/
COPY ${EJ}/${PREFIJO}.Tramos.WebAPI/${PREFIJO}.Tramos.WebAPI.csproj                 ${EJ}/${PREFIJO}.Tramos.WebAPI/
RUN dotnet restore ${EJ}/${PREFIJO}.Tramos.WebAPI/${PREFIJO}.Tramos.WebAPI.csproj

# Después, el código.
COPY ${EJ}/ ${EJ}/
RUN dotnet publish ${EJ}/${PREFIJO}.Tramos.WebAPI/${PREFIJO}.Tramos.WebAPI.csproj -c Release -o /app --no-restore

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
