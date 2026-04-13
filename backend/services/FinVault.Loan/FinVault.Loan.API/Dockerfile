FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["services/FinVault.Loan/FinVault.Loan.API/FinVault.Loan.API.csproj", "services/FinVault.Loan/FinVault.Loan.API/"]
COPY ["services/FinVault.Loan/FinVault.Loan.Application/FinVault.Loan.Application.csproj", "services/FinVault.Loan/FinVault.Loan.Application/"]
COPY ["services/FinVault.Loan/FinVault.Loan.Domain/FinVault.Loan.Domain.csproj", "services/FinVault.Loan/FinVault.Loan.Domain/"]
COPY ["services/FinVault.Loan/FinVault.Loan.Infrastructure/FinVault.Loan.Infrastructure.csproj", "services/FinVault.Loan/FinVault.Loan.Infrastructure/"]
RUN dotnet restore "services/FinVault.Loan/FinVault.Loan.API/FinVault.Loan.API.csproj"
COPY . .
WORKDIR "/src/services/FinVault.Loan/FinVault.Loan.API"
RUN dotnet build -c Release -o /app/build
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "FinVault.Loan.API.dll"]
