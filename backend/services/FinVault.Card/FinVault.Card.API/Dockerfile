FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["services/FinVault.Card/FinVault.Card.API/FinVault.Card.API.csproj", "services/FinVault.Card/FinVault.Card.API/"]
COPY ["services/FinVault.Card/FinVault.Card.Application/FinVault.Card.Application.csproj", "services/FinVault.Card/FinVault.Card.Application/"]
COPY ["services/FinVault.Card/FinVault.Card.Domain/FinVault.Card.Domain.csproj", "services/FinVault.Card/FinVault.Card.Domain/"]
COPY ["services/FinVault.Card/FinVault.Card.Infrastructure/FinVault.Card.Infrastructure.csproj", "services/FinVault.Card/FinVault.Card.Infrastructure/"]
RUN dotnet restore "services/FinVault.Card/FinVault.Card.API/FinVault.Card.API.csproj"
COPY . .
WORKDIR "/src/services/FinVault.Card/FinVault.Card.API"
RUN dotnet build -c Release -o /app/build
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "FinVault.Card.API.dll"]
