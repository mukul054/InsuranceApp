# Multi-stage Dockerfile for WebApplicationMVC (.NET 10)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy csproj and restore for layer caching
COPY ["WebApplicationMVC/WebApplicationMVC.csproj", "WebApplicationMVC/"]
RUN dotnet restore "WebApplicationMVC/WebApplicationMVC.csproj"

# Copy everything and publish
COPY . .
WORKDIR /src/WebApplicationMVC
RUN dotnet publish "WebApplicationMVC.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80
ENTRYPOINT ["dotnet", "WebApplicationMVC.dll"]
