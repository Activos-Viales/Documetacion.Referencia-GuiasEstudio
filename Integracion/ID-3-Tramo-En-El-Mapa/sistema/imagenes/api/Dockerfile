# La imagen de la API de ID-3: la WebAPI de ID-1 (I5) con la baja lógica y la capa publicada, compilada desde la ruta
# de cada proyecto. Se construye desde la raíz del repositorio, que es el contexto (compose.yaml lo hace con «build»):
#   docker build -f Integracion/ID-3-Tramo-En-El-Mapa/sistema/imagenes/api/Dockerfile -t tramos-id3-api .

# Etapa 1, «build»: el SDK con etiqueta fija, el mismo de global.json.
FROM mcr.microsoft.com/dotnet/sdk:10.0.403@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e AS build
ARG ID3=Integracion/ID-3-Tramo-En-El-Mapa/sistema
WORKDIR /src
# Entra sólo lo que la API compila, más las versiones (ver Dockerfile.dockerignore).
COPY . .
RUN dotnet restore ${ID3}/src/ID-3.Tramos.WebAPI/ID-3.Tramos.WebAPI.csproj
RUN dotnet publish ${ID3}/src/ID-3.Tramos.WebAPI/ID-3.Tramos.WebAPI.csproj -c Release -o /app --no-restore

# Etapa 2, la imagen final: el runtime de ASP.NET Core y lo publicado.
FROM mcr.microsoft.com/dotnet/aspnet:10.0.14@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c
WORKDIR /app
COPY --from=build /app .
# La carpeta del anillo de claves de la sesión, del usuario «app» (como en ID-1).
RUN mkdir /claves && chown $APP_UID /claves
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Tramos.WebAPI.dll"]
