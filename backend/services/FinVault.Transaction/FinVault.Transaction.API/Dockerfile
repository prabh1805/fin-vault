FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["services/FinVault.Transaction/FinVault.Transaction.API/FinVault.Transaction.API.csproj", "services/FinVault.Transaction/FinVault.Transaction.API/"]
COPY ["services/FinVault.Transaction/FinVault.Transaction.Application/FinVault.Transaction.Application.csproj", "services/FinVault.Transaction/FinVault.Transaction.Application/"]
COPY ["services/FinVault.Transaction/FinVault.Transaction.Domain/FinVault.Transaction.Domain.csproj", "services/FinVault.Transaction/FinVault.Transaction.Domain/"]
COPY ["services/FinVault.Transaction/FinVault.Transaction.Infrastructure/FinVault.Transaction.Infrastructure.csproj", "services/FinVault.Transaction/FinVault.Transaction.Infrastructure/"]
RUN dotnet restore "services/FinVault.Transaction/FinVault.Transaction.API/FinVault.Transaction.API.csproj"
COPY . .
WORKDIR "/src/services/FinVault.Transaction/FinVault.Transaction.API"
RUN dotnet build -c Release -o /app/build
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "FinVault.Transaction.API.dll"]
