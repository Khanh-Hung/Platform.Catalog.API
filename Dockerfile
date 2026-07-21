FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["main_repo/Catalog.API.csproj", "Catalog.API/"]
COPY ["Api/Api.csproj", "Api/"]
COPY ["Application/Application.csproj", "Application/"]
COPY ["Domain/Domain.csproj", "Domain/"]
COPY ["BuildingBlocks/BuildingBlocks.csproj", "BuildingBlocks/"]
COPY ["Contracts/Contracts.csproj", "Contracts/"]
COPY ["Infrastructure/Infrastructure.csproj", "Infrastructure/"]
COPY ["Messaging/Messaging.csproj", "Messaging/"]
COPY ["SystemContext/SystemContext.csproj", "SystemContext/"]

RUN dotnet restore "Catalog.API/Catalog.API.csproj"

COPY ["main_repo/", "Catalog.API/"]
COPY ["Api/", "Api/"]
COPY ["Application/", "Application/"]
COPY ["Domain/", "Domain/"]
COPY ["BuildingBlocks/", "BuildingBlocks/"]
COPY ["Contracts/", "Contracts/"]
COPY ["Infrastructure/", "Infrastructure/"]
COPY ["Messaging/", "Messaging/"]
COPY ["SystemContext/", "SystemContext/"]

WORKDIR "/src/Catalog.API"
RUN dotnet publish "Catalog.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Catalog.API.dll"]
