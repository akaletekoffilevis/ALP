FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/Alp.Ingestion/Alp.Ingestion.csproj .
RUN dotnet restore Alp.Ingestion.csproj
COPY src/Alp.Ingestion/ .
RUN dotnet publish Alp.Ingestion.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
RUN apt-get update && apt-get install -y --no-install-recommends curl && rm -rf /var/lib/apt/lists/*
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Alp.Ingestion.dll"]
