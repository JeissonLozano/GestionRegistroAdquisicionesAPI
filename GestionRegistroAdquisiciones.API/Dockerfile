
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["GestionRegistroAdquisiciones.API/GestionRegistroAdquisiciones.API.csproj", "GestionRegistroAdquisiciones.API/"]
RUN dotnet restore "./GestionRegistroAdquisiciones.API/GestionRegistroAdquisiciones.API.csproj"
COPY . .
WORKDIR "/src/GestionRegistroAdquisiciones.API"
RUN dotnet build "./GestionRegistroAdquisiciones.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./GestionRegistroAdquisiciones.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "GestionRegistroAdquisiciones.API.dll"]