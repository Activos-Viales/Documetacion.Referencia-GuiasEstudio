# La imagen de la API de ID-1 desde I3, en dos etapas. Es la receta de EJ-N6.10 (guía de Entorno) con los proyectos
# de ID-1, que compilan los archivos de EJ-N4.20 (el tramo) y de EJ-N4.11 (el bacheo) por su ruta.
# Se construye desde la raíz del repositorio, que es el contexto (compose.yaml lo hace con «build»):
#   docker build -f Integracion/ID-1-Compromiso-Desde-Cero/imagenes/api/Dockerfile -t tramos-api:i3 .
# El código no se copia a la carpeta de ID-1: la etapa de compilación lo toma por su ruta en el repositorio.

# Etapa 1, «build»: el SDK de la versión del global.json de la raíz (10.0.403), con etiqueta fija.
FROM mcr.microsoft.com/dotnet/sdk:10.0.403 AS build
ARG ID1=Integracion/ID-1-Compromiso-Desde-Cero
WORKDIR /src

# Todo lo que deja entrar el .dockerignore: las versiones (global.json, Directory.Packages.props), los proyectos de
# ID-1 y las capas de EJ-N4.20 y EJ-N4.11. Los .csproj de ID-1 nombran archivos de esas carpetas, así que la
# restauración necesita verlas: no hay una capa de caché sólo con los .csproj, como en EJ-N6.10.
COPY . .
RUN dotnet restore ${ID1}/src/ID-1.Tramos.WebAPI/ID-1.Tramos.WebAPI.csproj
RUN dotnet publish ${ID1}/src/ID-1.Tramos.WebAPI/ID-1.Tramos.WebAPI.csproj -c Release -o /app --no-restore

# Etapa 2, la imagen final: el runtime de ASP.NET Core que trae el SDK 10.0.403, y lo publicado.
FROM mcr.microsoft.com/dotnet/aspnet:10.0.14
WORKDIR /app
COPY --from=build /app .
# Desde I4: la carpeta del anillo de claves de la sesión, del usuario «app». Un volumen nombrado que se monta aquí
# vacío toma el dueño de esta carpeta, y así la API y el panel pueden escribir y leer las claves sin ser root.
RUN mkdir /claves && chown $APP_UID /claves
# El usuario sin privilegios «app» que traen las imágenes de .NET.
USER $APP_UID
EXPOSE 8080
# Ninguna clave ni cadena de conexión aquí: ConnectionStrings__Tramos llega por variable al correr.
ENTRYPOINT ["dotnet", "Tramos.WebAPI.dll"]
