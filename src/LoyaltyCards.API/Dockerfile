FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5000

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["LoyaltyCards.sln", "./"]
COPY ["src/LoyaltyCards.API/LoyaltyCards.API.csproj", "src/LoyaltyCards.API/"]
COPY ["src/LoyaltyCards.Application/LoyaltyCards.Application.csproj", "src/LoyaltyCards.Application/"]
COPY ["src/LoyaltyCards.Domain/LoyaltyCards.Domain.csproj", "src/LoyaltyCards.Domain/"]
COPY ["src/LoyaltyCards.Infrastructure/LoyaltyCards.Infrastructure.csproj", "src/LoyaltyCards.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "LoyaltyCards.sln"

# Copy everything else
COPY . .

# Build
WORKDIR "/src/src/LoyaltyCards.API"
RUN dotnet build "LoyaltyCards.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "LoyaltyCards.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "LoyaltyCards.API.dll"]
