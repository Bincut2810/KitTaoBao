# ===== Build =====
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY KitTaoBao.sln ./
COPY src/KitTaoBao.Domain/KitTaoBao.Domain.csproj src/KitTaoBao.Domain/
COPY src/KitTaoBao.Application/KitTaoBao.Application.csproj src/KitTaoBao.Application/
COPY src/KitTaoBao.Infrastructure/KitTaoBao.Infrastructure.csproj src/KitTaoBao.Infrastructure/
COPY src/KitTaoBao.Web/KitTaoBao.Web.csproj src/KitTaoBao.Web/

RUN dotnet restore src/KitTaoBao.Web/KitTaoBao.Web.csproj

COPY src/ src/
WORKDIR /src/src/KitTaoBao.Web
RUN dotnet publish -c Release -o /app/publish --no-restore /p:UseAppHost=false

# ===== Runtime =====
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# Base image already provides non-root user "app".
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_URLS=http://0.0.0.0:8080 \
    PORT=8080 \
    DOTNET_EnableDiagnostics=0

EXPOSE 8080

COPY --from=build /app/publish .
COPY docker-entrypoint.sh /app/docker-entrypoint.sh
RUN chmod +x /app/docker-entrypoint.sh \
    && mkdir -p /app/logs /app/dataprotection-keys \
    && chown -R app:app /app

USER app

HEALTHCHECK --interval=30s --timeout=5s --start-period=60s --retries=3 \
  CMD curl -f http://127.0.0.1:${PORT:-8080}/health || exit 1

ENTRYPOINT ["/app/docker-entrypoint.sh"]
