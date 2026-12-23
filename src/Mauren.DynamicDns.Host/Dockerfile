# Build from the repository root:
#   docker build -f src/Mauren.DynamicDns.Host/Dockerfile -t mauren-dynamicdns .

# Runtime image used by the final stage and by Visual Studio fast mode.
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081
ENV ConnectionStrings__DefaultConnection="Data Source=/data/dynamicdns.db" \
    DataProtection__KeyRingPath="/data/keys"


# The SDK stage always runs on the build machine's architecture and cross-publishes for TARGETARCH,
# which avoids slow emulated restores when building arm64 images on amd64.
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
ARG TARGETARCH
WORKDIR /src

# Copy only the files that affect restore first so the restore layer is cached until a project file changes.
COPY ["NuGet.Config", "global.json", "./"]
COPY ["src/Mauren.DynamicDns.Core/Mauren.DynamicDns.Core.csproj", "src/Mauren.DynamicDns.Core/"]
COPY ["src/Mauren.DynamicDns.Application/Mauren.DynamicDns.Application.csproj", "src/Mauren.DynamicDns.Application/"]
COPY ["src/Mauren.DynamicDns.Infrastructure/Mauren.DynamicDns.Infrastructure.csproj", "src/Mauren.DynamicDns.Infrastructure/"]
COPY ["src/Mauren.DynamicDns.Host/Mauren.DynamicDns.Host.csproj", "src/Mauren.DynamicDns.Host/"]
RUN case "${TARGETARCH:-amd64}" in amd64) echo x64 > /arch ;; *) echo "${TARGETARCH:-amd64}" > /arch ;; esac \
    && dotnet restore "src/Mauren.DynamicDns.Host/Mauren.DynamicDns.Host.csproj" -a "$(cat /arch)"

COPY src/ src/
RUN mkdir -p /data/keys \
    && dotnet publish "src/Mauren.DynamicDns.Host/Mauren.DynamicDns.Host.csproj" \
    -c $BUILD_CONFIGURATION -a "$(cat /arch)" --no-restore -o /app/publish /p:UseAppHost=false


FROM base AS final
WORKDIR /app
COPY --from=build --chown=$APP_UID:$APP_UID --chmod=700 /data /data
COPY --from=build /app/publish .
VOLUME ["/data"]
ENTRYPOINT ["dotnet", "Mauren.DynamicDns.Host.dll"]
