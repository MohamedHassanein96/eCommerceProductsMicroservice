# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
 # will contain runtime engine of asp 10
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base 
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
# next line will contain only .net core
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build 
ARG BUILD_CONFIGURATION=Release     # default variable and default value we can override them while using docker run command
WORKDIR /src
COPY ["ProductsService.API/ProductsService.API.csproj", "ProductsService.API/"]
RUN dotnet restore "./ProductsService.API/ProductsService.API.csproj" # will cause installation of needed nuget packegs
COPY . . 
WORKDIR "/src/ProductsService.API"
RUN dotnet build "./ProductsService.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ProductsService.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV MYSQL_HOST=localhost
ENV MYSQL_PORT=3306
ENV MYSQL_DATABASE=ecommerceproductsdatabase
ENV MYSQL_USER=root
ENV MYSQL_PASSWORD=mysql
ENTRYPOINT ["dotnet", "ProductsService.API.dll"]