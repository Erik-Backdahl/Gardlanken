# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app
COPY . .

# Publish the app (creates /app/publish)
RUN dotnet publish -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

# Copy published output
COPY --from=build /app/publish .

EXPOSE 5000
ENTRYPOINT ["dotnet", "MaakerDb.dll"]  # Replace with your DLL name