# ---- Build stage ----
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Restore first (better layer caching)
COPY g2soir2026/g2soir2026.csproj g2soir2026/
RUN dotnet restore g2soir2026/g2soir2026.csproj

# Build & publish
COPY g2soir2026/ g2soir2026/
RUN dotnet publish g2soir2026/g2soir2026.csproj -c Release -o /app/publish /p:UseAppHost=false

# ---- Runtime stage ----
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
# Render injects $PORT at runtime; Program.cs binds it. 8080 is the local fallback.
EXPOSE 8080

ENTRYPOINT ["dotnet", "g2soir2026.dll"]
