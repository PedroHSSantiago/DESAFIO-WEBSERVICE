# ---------- Etapa de build ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/EnergyMonitor.Api/EnergyMonitor.Api.csproj", "src/EnergyMonitor.Api/"]
COPY ["src/EnergyMonitor.Application/EnergyMonitor.Application.csproj", "src/EnergyMonitor.Application/"]
COPY ["src/EnergyMonitor.Infrastructure/EnergyMonitor.Infrastructure.csproj", "src/EnergyMonitor.Infrastructure/"]
COPY ["src/EnergyMonitor.Domain/EnergyMonitor.Domain.csproj", "src/EnergyMonitor.Domain/"]

RUN dotnet restore "src/EnergyMonitor.Api/EnergyMonitor.Api.csproj"

COPY . .

WORKDIR /src/src/EnergyMonitor.Api
RUN dotnet publish "EnergyMonitor.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# ---------- Etapa final (runtime) ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "EnergyMonitor.Api.dll"]
