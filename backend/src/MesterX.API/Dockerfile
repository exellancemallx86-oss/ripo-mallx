# MallX API — Production Dockerfile
# Compatible with Render.com (PORT env var) and Docker Compose

FROM mcr.microsoft.com/dotnet/sdk:8.0-alpine AS build
WORKDIR /src

COPY ["src/MesterX.API/MesterX.API.csproj",                     "src/MesterX.API/"]
COPY ["src/MesterX.Application/MesterX.Application.csproj",     "src/MesterX.Application/"]
COPY ["src/MesterX.Domain/MesterX.Domain.csproj",               "src/MesterX.Domain/"]
COPY ["src/MesterX.Infrastructure/MesterX.Infrastructure.csproj","src/MesterX.Infrastructure/"]

RUN dotnet restore "src/MesterX.API/MesterX.API.csproj" --runtime linux-musl-x64

COPY . .

RUN dotnet publish "src/MesterX.API/MesterX.API.csproj" \
    --configuration Release \
    --runtime linux-musl-x64 \
    --self-contained false \
    --output /publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine AS final
WORKDIR /app

RUN adduser --disabled-password --gecos '' mallx && chown -R mallx /app
USER mallx

# PORT read from environment — Render sets it to 10000, local Docker uses 5000
ENV PORT=5000
ENV ASPNETCORE_URLS=http://+:${PORT}
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE ${PORT}

HEALTHCHECK --interval=30s --timeout=10s --start-period=60s --retries=3 \
    CMD wget -q --spider http://localhost:${PORT}/health || exit 1

COPY --from=build /publish .
ENTRYPOINT ["sh", "-c", "ASPNETCORE_URLS=http://+:${PORT} ./MesterX.API"]
