
# -----------------------------------------------
# 1. Runtime : environnement d'exécution
# -----------------------------------------------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base

WORKDIR /app

EXPOSE 8080

ENV ASPNETCORE_HTTP_PORTS=8080


# -----------------------------------------------
# 2. Build : environnement de compilation
# -----------------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

# Copier les fichiers des projets pour restaurer NuGet
COPY ["BugTracker.API/BugTracker.API.csproj", "BugTracker.API/"]
COPY ["BugTracker.Application/BugTracker.Application.csproj", "BugTracker.Application/"]
COPY ["BugTracker.Domain/BugTracker.Domain.csproj", "BugTracker.Domain/"]
COPY ["BugTracker.Infrastructure/BugTracker.Infrastructure.csproj", "BugTracker.Infrastructure/"]

# Restaurer les dépendances NuGet
RUN dotnet restore "BugTracker.API/BugTracker.API.csproj"

# Copier le reste du code source
COPY . .

# Se placer dans le projet API
WORKDIR /src/BugTracker.API

# Compiler et publier l'application
RUN dotnet publish "BugTracker.API.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false


# -----------------------------------------------
# 3. Final : image finale d'exécution
# -----------------------------------------------
FROM base AS final

WORKDIR /app

# Récupérer uniquement les fichiers publiés
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "BugTracker.API.dll"]
