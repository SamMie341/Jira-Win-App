# Stage 1: Build & Publish เฉพาะฝั่ง Backend (ไม่รวม Desktop WPF)
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY src/MyJira.Domain/MyJira.Domain.csproj src/MyJira.Domain/
COPY src/MyJira.Application/MyJira.Application.csproj src/MyJira.Application/
COPY src/MyJira.Infrastructure/MyJira.Infrastructure.csproj src/MyJira.Infrastructure/
COPY src/MyJira.Api/MyJira.Api.csproj src/MyJira.Api/
RUN dotnet restore src/MyJira.Api/MyJira.Api.csproj

COPY src/MyJira.Domain/ src/MyJira.Domain/
COPY src/MyJira.Application/ src/MyJira.Application/
COPY src/MyJira.Infrastructure/ src/MyJira.Infrastructure/
COPY src/MyJira.Api/ src/MyJira.Api/
RUN dotnet publish src/MyJira.Api/MyJira.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "MyJira.Api.dll"]