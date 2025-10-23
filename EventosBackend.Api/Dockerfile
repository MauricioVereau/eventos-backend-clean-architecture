# Imagen base para .NET 8 ASP.NET Core
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# SDK para compilar el proyecto
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiamos los archivos de la solución
COPY ["EventosBackend.Api/EventosBackend.Api.csproj", "EventosBackend.Api/"]
COPY ["EventosBackend.Application/EventosBackend.Application.csproj", "EventosBackend.Application/"]
COPY ["EventosBackend.Domain/EventosBackend.Domain.csproj", "EventosBackend.Domain/"]
COPY ["EventosBackend.Infrastructure/EventosBackend.Infrastructure.csproj", "EventosBackend.Infrastructure/"]

# Restauramos dependencias
RUN dotnet restore "EventosBackend.Api/EventosBackend.Api.csproj"

# Copiamos todo el código y compilamos
COPY . .
WORKDIR "/src/EventosBackend.Api"
RUN dotnet build "EventosBackend.Api.csproj" -c Release -o /app/build

# Publicamos la app
FROM build AS publish
RUN dotnet publish "EventosBackend.Api.csproj" -c Release -o /app/publish

# Imagen final para ejecutar
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EventosBackend.Api.dll"]
