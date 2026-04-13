FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["services/FinVault.Identity/FinVault.Identity.API/FinVault.Identity.API.csproj", "services/FinVault.Identity/FinVault.Identity.API/"]
COPY ["services/FinVault.Identity/FinVault.Identity.Application/FinVault.Identity.Application.csproj", "services/FinVault.Identity/FinVault.Identity.Application/"]
COPY ["services/FinVault.Identity/FinVault.Identity.Domain/FinVault.Identity.Domain.csproj", "services/FinVault.Identity/FinVault.Identity.Domain/"]
COPY ["services/FinVault.Identity/FinVault.Identity.Infrastructure/FinVault.Identity.Infrastructure.csproj", "services/FinVault.Identity/FinVault.Identity.Infrastructure/"]
RUN dotnet restore "services/FinVault.Identity/FinVault.Identity.API/FinVault.Identity.API.csproj"
COPY . .
WORKDIR "/src/services/FinVault.Identity/FinVault.Identity.API"
RUN dotnet build -c Release -o /app/build
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "FinVault.Identity.API.dll"]
