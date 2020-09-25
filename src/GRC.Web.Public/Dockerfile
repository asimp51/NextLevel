#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/core/aspnet:3.1-buster-slim AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/core/sdk:3.1-buster AS build
WORKDIR /src
COPY ["src/GRC.Web.Public/GRC.Web.Public.csproj", "src/GRC.Web.Public/"]
COPY ["src/GRC.Web.Core/GRC.Web.Core.csproj", "src/GRC.Web.Core/"]
COPY ["src/GRC.Application/GRC.Application.csproj", "src/GRC.Application/"]
COPY ["src/GRC.Application.Shared/GRC.Application.Shared.csproj", "src/GRC.Application.Shared/"]
COPY ["src/GRC.Core.Shared/GRC.Core.Shared.csproj", "src/GRC.Core.Shared/"]
COPY ["src/GRC.Core/GRC.Core.csproj", "src/GRC.Core/"]
COPY ["src/GRC.EntityFrameworkCore/GRC.EntityFrameworkCore.csproj", "src/GRC.EntityFrameworkCore/"]
COPY ["src/GRC.GraphQL/GRC.GraphQL.csproj", "src/GRC.GraphQL/"]
RUN dotnet restore "src/GRC.Web.Public/GRC.Web.Public.csproj"
COPY . .
WORKDIR "/src/src/GRC.Web.Public"
RUN dotnet build "GRC.Web.Public.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "GRC.Web.Public.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "GRC.Web.Public.dll"]
