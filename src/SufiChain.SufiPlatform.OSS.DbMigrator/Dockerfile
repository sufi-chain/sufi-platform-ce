FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
# Restore from the public nuget.org feed only. No private feed and no Harbor.
RUN dotnet restore src/SufiChain.SufiPlatform.OSS.DbMigrator/SufiChain.SufiPlatform.OSS.DbMigrator.csproj --source https://api.nuget.org/v3/index.json
RUN dotnet publish src/SufiChain.SufiPlatform.OSS.DbMigrator/SufiChain.SufiPlatform.OSS.DbMigrator.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app
VOLUME ["/app/data"]
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "SufiChain.SufiPlatform.OSS.DbMigrator.dll"]
