# La imagen del panel de ID-1 desde I3 (Blazor), en dos etapas: el panel de EJ-N4.20 con las pantallas del bacheo de
# EJ-N4.11 y la modificación de ID-1, compilados desde su ruta. Usa la biblioteca EJ-N4.20.Componentes (Dialog y
# Wizard), que la receta del panel de EJ-N6.10 no copia: por eso ID-1 tiene la suya.
# Se construye desde la raíz del repositorio, que es el contexto (compose.yaml lo hace con «build»):
#   docker build -f Integracion/ID-1-Compromiso-Desde-Cero/imagenes/panel/Dockerfile -t tramos-panel:i3 .

# Etapa 1, «build»: el mismo SDK que la API, con etiqueta fija.
FROM mcr.microsoft.com/dotnet/sdk:10.0.403 AS build
ARG ID1=Integracion/ID-1-Compromiso-Desde-Cero
WORKDIR /src

# El panel referencia Contracts y la biblioteca de componentes: no necesita Application, Infrastructure ni Domain.
# Entra sólo eso, más las versiones (ver su .dockerignore).
COPY . .
RUN dotnet restore ${ID1}/src/ID-1.Tramos.Panel/ID-1.Tramos.Panel.csproj
RUN dotnet publish ${ID1}/src/ID-1.Tramos.Panel/ID-1.Tramos.Panel.csproj -c Release -o /app --no-restore

# Etapa 2, la imagen final: el runtime de ASP.NET Core y lo publicado (con wwwroot y los recursos de la biblioteca).
FROM mcr.microsoft.com/dotnet/aspnet:10.0.14
WORKDIR /app
COPY --from=build /app .
# Desde I4: la carpeta del anillo de claves de la sesión, del usuario «app». Un volumen nombrado que se monta aquí
# vacío toma el dueño de esta carpeta, y así la API y el panel pueden escribir y leer las claves sin ser root.
RUN mkdir /claves && chown $APP_UID /claves
USER $APP_UID
EXPOSE 8080
# La dirección de la API llega por variable al correr (Api__BaseUrl).
ENTRYPOINT ["dotnet", "Tramos.Panel.dll"]
