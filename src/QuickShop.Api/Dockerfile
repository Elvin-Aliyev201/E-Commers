FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/QuickShop.Api/QuickShop.Api.csproj", "src/QuickShop.Api/"]
COPY ["src/QuickShop.Application/QuickShop.Application.csproj", "src/QuickShop.Application/"]
COPY ["src/QuickShop.Domain/QuickShop.Domain.csproj", "src/QuickShop.Domain/"]
COPY ["src/QuickShop.Infrastructure/QuickShop.Infrastructure.csproj", "src/QuickShop.Infrastructure/"]
RUN dotnet restore "src/QuickShop.Api/QuickShop.Api.csproj"
COPY . .
WORKDIR "/src/src/QuickShop.Api"
RUN dotnet build "QuickShop.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "QuickShop.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "QuickShop.Api.dll"]