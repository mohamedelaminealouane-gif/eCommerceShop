# --- Build ---
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ECommerceShop/ECommerceShop.csproj ECommerceShop/
RUN dotnet restore ECommerceShop/ECommerceShop.csproj
COPY ECommerceShop/ ECommerceShop/
RUN dotnet publish ECommerceShop/ECommerceShop.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

# --- Runtime ---
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_ENVIRONMENT=Production \
    PORT=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "ECommerceShop.dll"]
