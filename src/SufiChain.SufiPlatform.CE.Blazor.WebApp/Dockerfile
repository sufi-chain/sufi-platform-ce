FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore src/SufiChain.SufiPlatform.CE.Blazor.WebApp/SufiChain.SufiPlatform.CE.Blazor.WebApp.csproj
RUN dotnet publish src/SufiChain.SufiPlatform.CE.Blazor.WebApp/SufiChain.SufiPlatform.CE.Blazor.WebApp.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
VOLUME ["/app/data"]
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "SufiChain.SufiPlatform.CE.Blazor.WebApp.dll"]
