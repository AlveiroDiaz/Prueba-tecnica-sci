FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["ProductsApi.sln", "./"]
COPY ["src/ProductsApi.Domain/ProductsApi.Domain.csproj", "src/ProductsApi.Domain/"]
COPY ["src/ProductsApi.Application/ProductsApi.Application.csproj", "src/ProductsApi.Application/"]
COPY ["src/ProductsApi.Infrastructure/ProductsApi.Infrastructure.csproj", "src/ProductsApi.Infrastructure/"]
COPY ["src/ProductsApi.API/ProductsApi.API.csproj", "src/ProductsApi.API/"]
COPY ["tests/ProductsApi.Application.Tests/ProductsApi.Application.Tests.csproj", "tests/ProductsApi.Application.Tests/"]
RUN dotnet restore "ProductsApi.sln"

COPY . .
WORKDIR /src/src/ProductsApi.API
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "ProductsApi.API.dll"]
