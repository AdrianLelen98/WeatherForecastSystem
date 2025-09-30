# ========= base runtime =========
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

# ========= build & publish =========
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY WeatherForecastAggregator.csproj ./
RUN dotnet restore ./WeatherForecastAggregator.csproj

COPY . ./
RUN dotnet publish ./WeatherForecastAggregator.csproj \
    -c Release -o /out /p:UseAppHost=false

# ========= final image =========
FROM base AS final
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet","WeatherForecastAggregator.dll"]
