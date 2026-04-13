FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["services/FinVault.Report/FinVault.Report.API/FinVault.Report.API.csproj", "services/FinVault.Report/FinVault.Report.API/"]
COPY ["services/FinVault.Report/FinVault.Report.Application/FinVault.Report.Application.csproj", "services/FinVault.Report/FinVault.Report.Application/"]
COPY ["services/FinVault.Report/FinVault.Report.Domain/FinVault.Report.Domain.csproj", "services/FinVault.Report/FinVault.Report.Domain/"]
COPY ["services/FinVault.Report/FinVault.Report.Infrastructure/FinVault.Report.Infrastructure.csproj", "services/FinVault.Report/FinVault.Report.Infrastructure/"]
RUN dotnet restore "services/FinVault.Report/FinVault.Report.API/FinVault.Report.API.csproj"
COPY . .
WORKDIR "/src/services/FinVault.Report/FinVault.Report.API"
RUN dotnet build -c Release -o /app/build
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "FinVault.Report.API.dll"]
