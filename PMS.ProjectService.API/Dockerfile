FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["PMS.ProjectService.API/PMS.ProjectService.API.csproj", "PMS.ProjectService.API/"]
COPY ["PMS.ProjectService.Application/PMS.ProjectService.Application.csproj", "PMS.ProjectService.Application/"]
COPY ["PMS.ProjectService.Domain/PMS.ProjectService.Domain.csproj", "PMS.ProjectService.Domain/"]
COPY ["PMS.ProjectService.Infrastructure/PMS.ProjectService.Infrastructure.csproj", "PMS.ProjectService.Infrastructure/"]
RUN dotnet restore "PMS.ProjectService.API/PMS.ProjectService.API.csproj"
COPY . .
WORKDIR "/src/PMS.ProjectService.API"
RUN dotnet build "./PMS.ProjectService.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./PMS.ProjectService.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PMS.ProjectService.API.dll"]
