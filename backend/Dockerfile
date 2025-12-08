# Stage 1: Build
# Utilise l'image SDK .NET 8 pour compiler l'application
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS builder

WORKDIR /src

# Copie le fichier projet
COPY ["MyApp.Api/MyApp.Api.csproj", "MyApp.Api/"]

# Restaure les dépendances NuGet
RUN dotnet restore "MyApp.Api/MyApp.Api.csproj"

# Copie tout le code source
COPY MyApp.Api/. MyApp.Api/

# Compile l'application en mode Release
RUN dotnet build "MyApp.Api/MyApp.Api.csproj" -c Release -o /app/build

# Publie l'application
RUN dotnet publish "MyApp.Api/MyApp.Api.csproj" -c Release -o /app/publish


# Stage 2: Runtime
# Utilise l'image runtime légère Alpine pour exécuter l'application
FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine

WORKDIR /app

# Copie les fichiers publiés depuis le stage de build
COPY --from=builder /app/publish .

# Copie le fichier de configuration Docker
COPY ["MyApp.Api/appsettings.Docker.json", "."]

# Expose le port de l'API
EXPOSE 5000

# Configure l'URL d'écoute de l'application ASP.NET Core
ENV ASPNETCORE_URLS=http://+:5000
ENV ASPNETCORE_ENVIRONMENT=Production

# Lance l'application
ENTRYPOINT ["dotnet", "MyApp.Api.dll"]
