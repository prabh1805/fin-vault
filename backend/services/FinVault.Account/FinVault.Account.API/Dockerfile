FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["services/FinVault.Account/FinVault.Account.API/FinVault.Account.API.csproj", "services/FinVault.Account/FinVault.Account.API/"]
COPY ["services/FinVault.Account/FinVault.Account.Application/FinVault.Account.Application.csproj", "services/FinVault.Account/FinVault.Account.Application/"]
COPY ["services/FinVault.Account/FinVault.Account.Domain/FinVault.Account.Domain.csproj", "services/FinVault.Account/FinVault.Account.Domain/"]
COPY ["services/FinVault.Account/FinVault.Account.Infrastructure/FinVault.Account.Infrastructure.csproj", "services/FinVault.Account/FinVault.Account.Infrastructure/"]
RUN dotnet restore "services/FinVault.Account/FinVault.Account.API/FinVault.Account.API.csproj"
COPY . .
WORKDIR "/src/services/FinVault.Account/FinVault.Account.API"
RUN dotnet build -c Release -o /app/build
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "FinVault.Account.API.dll"]
