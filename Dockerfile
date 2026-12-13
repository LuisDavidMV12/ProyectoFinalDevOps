
# Etapa 1: Construcción de la aplicación
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY ProyectoFinalDevOps.Api/ProyectoFinalDevOps.Api.csproj ProyectoFinalDevOps.Api/

RUN dotnet restore ProyectoFinalDevOps.Api/ProyectoFinalDevOps.Api.csproj

COPY ProyectoFinalDevOps.Api/ ProyectoFinalDevOps.Api/

WORKDIR /src/ProyectoFinalDevOps.Api

RUN dotnet publish -c Release -o /app/publish

# Etapa 2: Ejecución de la aplicación
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "ProyectoFinalDevOps.Api.dll"]

