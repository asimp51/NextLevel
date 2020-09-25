#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/core/aspnet:3.1-buster-slim AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/core/sdk:3.1-buster AS build
WORKDIR /src
COPY ["src/GRC.Migrator/GRC.Migrator.csproj", "src/GRC.Migrator/"]
COPY ["src/GRC.EntityFrameworkCore/GRC.EntityFrameworkCore.csproj", "src/GRC.EntityFrameworkCore/"]
COPY ["src/GRC.Core/GRC.Core.csproj", "src/GRC.Core/"]
COPY ["src/GRC.Core.Shared/GRC.Core.Shared.csproj", "src/GRC.Core.Shared/"]
RUN dotnet restore "src/GRC.Migrator/GRC.Migrator.csproj"
COPY . .
WORKDIR "/src/src/GRC.Migrator"
RUN dotnet build "GRC.Migrator.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "GRC.Migrator.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "GRC.Migrator.dll"]
