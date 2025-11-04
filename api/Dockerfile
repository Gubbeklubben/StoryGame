# Steg 1: Bygge-steget
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Kopier .csproj og gjenopprett dependencies
COPY api/*.csproj .
RUN dotnet restore "./api.csproj"

# Kopier resten av kildekoden og publiser
COPY api/. .
RUN dotnet publish "./api.csproj" -c Release -o /app/publish

# ---

# Steg 2: Runtime-steget
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Kestrel lytter på port 8080 som standard i containere
EXPOSE 8080
ENTRYPOINT ["dotnet", "api.dll"]