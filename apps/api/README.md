# api

Requires the .NET 11 SDK and Docker. Run the commands from `apps/api`.

## Run

The API needs the Cosmos DB emulator with the database `gamedex` and the container `games`, partition key `/id` (Data Explorer: <http://localhost:1234>).

```bash
docker run --detach --publish 8081:8081 --publish 1234:1234 mcr.microsoft.com/cosmosdb/linux/azure-cosmos-emulator:vnext-latest
dotnet user-secrets set "ConnectionStrings:Cosmos" "AccountEndpoint=http://localhost:8081/;AccountKey=<emulator-key>" --project src/Gamedex.Api
dotnet user-secrets set "Authentication:Schemes:ApiKey:Key" "<api-key>" --project src/Gamedex.Api
dotnet run --project src/Gamedex.Api
```

API reference: <http://localhost:5263>. The game endpoints require the `X-Api-Key` header.

## Checks

```bash
dotnet format --verify-no-changes
dotnet test
docker build --tag gamedex .
```

The integration tests start their own emulator with Testcontainers.

## Deploy

A merge to `main` publishes the image to GHCR and deploys it to `prd`.
