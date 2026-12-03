FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore src/SufiChain.SufiPlatform.CE.DbMigrator/SufiChain.SufiPlatform.CE.DbMigrator.csproj
RUN dotnet publish src/SufiChain.SufiPlatform.CE.DbMigrator/SufiChain.SufiPlatform.CE.DbMigrator.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app
VOLUME ["/app/data"]
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "SufiChain.SufiPlatform.CE.DbMigrator.dll"]
