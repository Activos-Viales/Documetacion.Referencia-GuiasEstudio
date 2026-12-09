# La imagen del panel de ID-1 desde I2 (el panel de EJ-N4.20, Blazor), en dos etapas.
# Este panel usa la biblioteca de componentes EJ-N4.20.Componentes (Dialog y Wizard), que la receta del panel
# de EJ-N6.10 no copia: por eso ID-1 tiene la suya.
# Se construye desde la raíz del repositorio, que es el contexto (compose.yaml lo hace con «build»):
#   docker build -f Integracion/ID-1-Compromiso-Desde-Cero/imagenes/panel/Dockerfile -t tramos-panel:i2 .

# Etapa 1, «build»: el mismo SDK que la API, con etiqueta fija.
FROM mcr.microsoft.com/dotnet/sdk:10.0.403 AS build
ARG EJ=Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src
ARG PREFIJO=EJ-N4.20
WORKDIR /src

# El panel referencia Contracts y la biblioteca de componentes: no necesita Application, Infrastructure ni Domain.
COPY global.json Directory.Packages.props ./
COPY ${EJ}/${PREFIJO}.Tramos.Contracts/${PREFIJO}.Tramos.Contracts.csproj ${EJ}/${PREFIJO}.Tramos.Contracts/
COPY ${EJ}/${PREFIJO}.Componentes/${PREFIJO}.Componentes.csproj           ${EJ}/${PREFIJO}.Componentes/
COPY ${EJ}/${PREFIJO}.Tramos.Panel/${PREFIJO}.Tramos.Panel.csproj         ${EJ}/${PREFIJO}.Tramos.Panel/
RUN dotnet restore ${EJ}/${PREFIJO}.Tramos.Panel/${PREFIJO}.Tramos.Panel.csproj

COPY ${EJ}/${PREFIJO}.Tramos.Contracts/ ${EJ}/${PREFIJO}.Tramos.Contracts/
COPY ${EJ}/${PREFIJO}.Componentes/      ${EJ}/${PREFIJO}.Componentes/
COPY ${EJ}/${PREFIJO}.Tramos.Panel/     ${EJ}/${PREFIJO}.Tramos.Panel/
RUN dotnet publish ${EJ}/${PREFIJO}.Tramos.Panel/${PREFIJO}.Tramos.Panel.csproj -c Release -o /app --no-restore

# Etapa 2, la imagen final: el runtime de ASP.NET Core y lo publicado (con wwwroot y los recursos de la biblioteca).
FROM mcr.microsoft.com/dotnet/aspnet:10.0.14
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
# La dirección de la API llega por variable al correr (Api__BaseUrl).
ENTRYPOINT ["dotnet", "Tramos.Panel.dll"]
