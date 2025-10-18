# Build
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /app

# Copiar archivos de proyecto y restaurar dependencias
COPY src/TravelRequests.Domain/*.csproj ./src/TravelRequests.Domain/
COPY src/TravelRequests.Application/*.csproj ./src/TravelRequests.Application/
COPY src/TravelRequests.Infrastructure/*.csproj ./src/TravelRequests.Infrastructure/
COPY src/TravelRequests.Api/*.csproj ./src/TravelRequests.Api/

RUN dotnet restore ./src/TravelRequests.Api/TravelRequests.Api.csproj

# Copiar todo el código fuente
COPY . .

# Build de la aplicación
WORKDIR /app/src/TravelRequests.Api
RUN dotnet publish -c Release -o /app/publish

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS runtime
WORKDIR /app

# Copiar archivos publicados
COPY --from=build /app/publish .

# Exponer puerto
EXPOSE 80
EXPOSE 443

# Punto de entrada
ENTRYPOINT ["dotnet", "TravelRequests.Api.dll"]
