FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["src/CvInteractive.Web/CvInteractive.Web.csproj", "CvInteractive.Web/"]
COPY ["src/CvInteractive.Core/CvInteractive.Core.csproj", "CvInteractive.Core/"]
COPY ["src/CvInteractive.Infrastructure/CvInteractive.Infrastructure.csproj", "CvInteractive.Infrastructure/"]

RUN dotnet restore "CvInteractive.Web/CvInteractive.Web.csproj"

COPY src/ .

WORKDIR "/src/CvInteractive.Web"
RUN dotnet build "CvInteractive.Web.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "CvInteractive.Web.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

RUN mkdir -p /app/wwwroot/demos /app/wwwroot/thumbnails

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:8080

HEALTHCHECK --interval=30s --timeout=10s --start-period=5s --retries=3 \
    CMD curl -f http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "CvInteractive.Web.dll"]
