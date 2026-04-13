FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["services/FinVault.Notification/FinVault.Notification.API/FinVault.Notification.API.csproj", "services/FinVault.Notification/FinVault.Notification.API/"]
COPY ["services/FinVault.Notification/FinVault.Notification.Application/FinVault.Notification.Application.csproj", "services/FinVault.Notification/FinVault.Notification.Application/"]
COPY ["services/FinVault.Notification/FinVault.Notification.Domain/FinVault.Notification.Domain.csproj", "services/FinVault.Notification/FinVault.Notification.Domain/"]
COPY ["services/FinVault.Notification/FinVault.Notification.Infrastructure/FinVault.Notification.Infrastructure.csproj", "services/FinVault.Notification/FinVault.Notification.Infrastructure/"]
RUN dotnet restore "services/FinVault.Notification/FinVault.Notification.API/FinVault.Notification.API.csproj"
COPY . .
WORKDIR "/src/services/FinVault.Notification/FinVault.Notification.API"
RUN dotnet build -c Release -o /app/build
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "FinVault.Notification.API.dll"]
