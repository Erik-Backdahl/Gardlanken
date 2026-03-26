FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app
COPY . .
RUN dotnet build -c Release

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/bin/Release/net9.0/publish .

EXPOSE 5000
ENTRYPOINT ["dotnet", "MaakerDb.dll"]  # Replace with your dll name