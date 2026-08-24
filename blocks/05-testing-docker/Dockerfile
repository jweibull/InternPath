FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY NuGet.config ./
COPY src/InternPath.Domain/InternPath.Domain.csproj src/InternPath.Domain/
COPY src/InternPath.Application/InternPath.Application.csproj src/InternPath.Application/
COPY src/InternPath.Infrastructure/InternPath.Infrastructure.csproj src/InternPath.Infrastructure/
COPY src/InternPath.Api/InternPath.Api.csproj src/InternPath.Api/
RUN dotnet restore src/InternPath.Api/InternPath.Api.csproj
COPY src/ src/
RUN dotnet publish src/InternPath.Api/InternPath.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "InternPath.Api.dll"]
