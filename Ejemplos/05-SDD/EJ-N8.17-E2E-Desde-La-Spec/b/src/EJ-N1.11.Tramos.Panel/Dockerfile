# Panel de tramos (constitución IX, R-18). Se construye desde la raíz del repositorio (contexto de compose.yaml).
# Las mismas imágenes que la API: el SDK de global.json (10.0.403) y el runtime que trae ese SDK (10.0.14).
FROM mcr.microsoft.com/dotnet/sdk:10.0.403 AS compilacion
WORKDIR /repo
COPY global.json Directory.Packages.props ./
COPY src/ src/
RUN dotnet publish src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0.14
WORKDIR /app
COPY --from=compilacion /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Tramos.Panel.dll"]
