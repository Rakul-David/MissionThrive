# syntax=docker/dockerfile:1
# Build context: the `backend/` directory.

# ---------- Build stage ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore first (better layer caching) by copying only project files.
COPY src/MissionThrive.Arise.Api/MissionThrive.Arise.Api.csproj src/MissionThrive.Arise.Api/
COPY src/MissionThrive.Arise.Application/MissionThrive.Arise.Application.csproj src/MissionThrive.Arise.Application/
COPY src/MissionThrive.Arise.Domain/MissionThrive.Arise.Domain.csproj src/MissionThrive.Arise.Domain/
COPY src/MissionThrive.Arise.Infrastructure/MissionThrive.Arise.Infrastructure.csproj src/MissionThrive.Arise.Infrastructure/
RUN dotnet restore src/MissionThrive.Arise.Api/MissionThrive.Arise.Api.csproj

# Copy the rest of the source and publish.
COPY . .
RUN dotnet publish src/MissionThrive.Arise.Api/MissionThrive.Arise.Api.csproj \
    -c Release -o /app/publish /p:UseAppHost=false

# ---------- Runtime stage ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# curl is needed for the container health check (not in the base image).
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_URLS=http://+:8080 \
    DOTNET_RUNNING_IN_CONTAINER=true

EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=5s --start-period=60s --retries=3 \
    CMD curl -fsS http://localhost:8080/health || exit 1

# Run as the non-root user provided by the .NET image.
USER $APP_UID

ENTRYPOINT ["dotnet", "MissionThrive.Arise.Api.dll"]
