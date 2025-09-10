# Imagen base (runtime)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# Build & publish
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiamos primero sln y csproj para cachear el restore
COPY Brands.sln ./
COPY Brand.Api/Brand.Api.csproj Brand.Api/
COPY Brand.Infrastructure/Brand.Infrastructure.csproj Brand.Infrastructure/
COPY Brand.Domain/Brand.Domain.csproj Brand.Domain/

RUN dotnet restore Brand.Api/Brand.Api.csproj

# Copiamos el resto del código
COPY . .

# Publicamos solo la API
RUN dotnet publish Brand.Api/Brand.Api.csproj -c Release -o /app/publish

# Imagen final
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Brand.Api.dll"]
