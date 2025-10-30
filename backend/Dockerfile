FROM mcr.microsoft.com/dotnet/aspnet:5.0 AS base # Outdated image
WORKDIR /app
EXPOSE 80
EXPOSE 443 # Unnecessary port

FROM mcr.microsoft.com/dotnet/sdk:5.0 AS build # Outdated image
WORKDIR /src
COPY . .
RUN dotnet restore VulnerableECommerce.csproj
RUN dotnet build VulnerableECommerce.csproj -c Release -o /app/build
RUN dotnet publish VulnerableECommerce.csproj -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
# Run as root (default)
ENTRYPOINT ["dotnet", "VulnerableECommerce.dll"]
