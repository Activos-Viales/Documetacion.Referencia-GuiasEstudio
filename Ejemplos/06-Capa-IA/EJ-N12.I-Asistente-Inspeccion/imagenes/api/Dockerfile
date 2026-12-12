# La imagen de la API con el ABM de tramos (EJ-N4.20), en dos etapas, como la de ID-1 (EJ-N6.10).
# Se construye desde la raíz del repositorio, que es el contexto:
#   docker build -f Ejemplos/06-Capa-IA/EJ-N12.I-Asistente-Inspeccion/imagenes/api/Dockerfile -t guias-g6-api:local .
# Cambia sólo el código que compila: el de EJ-N4.20 en lugar del de EJ-N3.16. Las migraciones y el esquema son
# los mismos, así que la base de ID-1 sirve tal cual.
FROM mcr.microsoft.com/dotnet/sdk:10.0.403 AS build
ARG EJ=Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src
WORKDIR /src

# Primero lo que decide las versiones y los proyectos, para que el restore quede en el caché.
COPY global.json Directory.Packages.props ./
COPY ${EJ}/EJ-N4.20.Tramos.Domain/EJ-N4.20.Tramos.Domain.csproj                 ${EJ}/EJ-N4.20.Tramos.Domain/
COPY ${EJ}/EJ-N4.20.Tramos.Application/EJ-N4.20.Tramos.Application.csproj       ${EJ}/EJ-N4.20.Tramos.Application/
COPY ${EJ}/EJ-N4.20.Tramos.Infrastructure/EJ-N4.20.Tramos.Infrastructure.csproj ${EJ}/EJ-N4.20.Tramos.Infrastructure/
COPY ${EJ}/EJ-N4.20.Tramos.Contracts/EJ-N4.20.Tramos.Contracts.csproj           ${EJ}/EJ-N4.20.Tramos.Contracts/
COPY ${EJ}/EJ-N4.20.Tramos.WebAPI/EJ-N4.20.Tramos.WebAPI.csproj                 ${EJ}/EJ-N4.20.Tramos.WebAPI/
RUN dotnet restore ${EJ}/EJ-N4.20.Tramos.WebAPI/EJ-N4.20.Tramos.WebAPI.csproj

# Después, el código.
COPY ${EJ}/ ${EJ}/
RUN dotnet publish ${EJ}/EJ-N4.20.Tramos.WebAPI/EJ-N4.20.Tramos.WebAPI.csproj -c Release -o /app --no-restore

# La imagen final: el runtime de ASP.NET Core que trae el SDK 10.0.403, y lo publicado.
FROM mcr.microsoft.com/dotnet/aspnet:10.0.14
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
# Ninguna clave aquí: ConnectionStrings__Tramos llega por variable al correr (compose.yaml de ID-1).
ENTRYPOINT ["dotnet", "Tramos.WebAPI.dll"]
