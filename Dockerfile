# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

# Restore in its own layer so it is cached until the project file changes
COPY AeroFleetLens.csproj ./
RUN dotnet restore

COPY . .
RUN dotnet publish -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

# SQLite needs a directory the non-root user can write to
RUN mkdir -p /app/data && chown "$APP_UID" /app/data

ENV ASPNETCORE_HTTP_PORTS=8080 \
    ConnectionStrings__DefaultConnection="Data Source=/app/data/aerofleetlens.db"

VOLUME /app/data
EXPOSE 8080
USER $APP_UID

ENTRYPOINT ["dotnet", "AeroFleetLens.dll"]
