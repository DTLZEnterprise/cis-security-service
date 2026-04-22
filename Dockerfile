# Dockerfile for cis-security-service
# Multi-stage build: compile + runtime

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS builder
WORKDIR /src

# Copy project files
COPY ["cis-security-service/src/Cis.Security.API/Cis.Security.API.csproj", "Cis.Security.API/"]
COPY ["cis-security-service/src/Cis.Security.Application/Cis.Security.Application.csproj", "Cis.Security.Application/"]
COPY ["cis-security-service/src/Cis.Security.Infrastructure/Cis.Security.Infrastructure.csproj", "Cis.Security.Infrastructure/"]
COPY ["cis-security-service/src/Cis.Security.Domain/Cis.Security.Domain.csproj", "Cis.Security.Domain/"]

# Restore
RUN dotnet restore "Cis.Security.API/Cis.Security.API.csproj"

# Copy all source files
COPY cis-security-service/src/ .

# Build
RUN dotnet build "Cis.Security.API/Cis.Security.API.csproj" -c Release -o /app/build

# Publish
RUN dotnet publish "Cis.Security.API/Cis.Security.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=builder /app/publish .

ENV ASPNETCORE_URLS=http://+:5003
ENV ASPNETCORE_ENVIRONMENT=Development

EXPOSE 5003

HEALTHCHECK --interval=30s --timeout=3s --start-period=10s --retries=3 \
    CMD curl -f http://localhost:5003/health || exit 1

ENTRYPOINT ["dotnet", "Cis.Security.API.dll"]
