# La imagen del panel del tramo (EJ-N3.16, Blazor), en dos etapas.
# Se construye desde la raíz del repositorio, que es el contexto:
#   docker build -f Ejemplos/Complementos/Entorno/EJ-N6.10/panel/Dockerfile -t tramos-panel:0.1.0 .
# El código no se copia a esta carpeta: la etapa de compilación lo toma por su ruta en el repositorio.

# Etapa 1, «build»: el mismo SDK que la API, con etiqueta de parche fija.
FROM mcr.microsoft.com/dotnet/sdk:10.0.403 AS build
ARG EJ=Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src
# El prefijo de los proyectos del paso de la cadena que se construye; ID-1 pasa EJ y PREFIJO de su incremento.
ARG PREFIJO=EJ-N3.16
WORKDIR /src

# El panel sólo referencia Contracts: son los dos únicos proyectos que necesita.
COPY global.json Directory.Packages.props ./
COPY ${EJ}/${PREFIJO}.Tramos.Contracts/${PREFIJO}.Tramos.Contracts.csproj ${EJ}/${PREFIJO}.Tramos.Contracts/
COPY ${EJ}/${PREFIJO}.Tramos.Panel/${PREFIJO}.Tramos.Panel.csproj         ${EJ}/${PREFIJO}.Tramos.Panel/
RUN dotnet restore ${EJ}/${PREFIJO}.Tramos.Panel/${PREFIJO}.Tramos.Panel.csproj

COPY ${EJ}/${PREFIJO}.Tramos.Contracts/ ${EJ}/${PREFIJO}.Tramos.Contracts/
COPY ${EJ}/${PREFIJO}.Tramos.Panel/     ${EJ}/${PREFIJO}.Tramos.Panel/
RUN dotnet publish ${EJ}/${PREFIJO}.Tramos.Panel/${PREFIJO}.Tramos.Panel.csproj -c Release -o /app --no-restore

# Etapa 2, la imagen final: el runtime de ASP.NET Core y lo publicado (con wwwroot).
FROM mcr.microsoft.com/dotnet/aspnet:10.0.14
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Tramos.Panel.dll"]
