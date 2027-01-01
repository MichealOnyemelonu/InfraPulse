# Stage 1: Build the application
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY InfraPulse.Api.csproj ./

RUN dotnet restore InfraPulse.Api.csproj

COPY . ./

RUN dotnet publish InfraPulse.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore


# Stage 2: Run the application
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

COPY --from=build /app/publish ./

ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "InfraPulse.Api.dll"]