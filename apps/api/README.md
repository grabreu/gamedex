# api

Requires the .NET 11 SDK and Docker. Run the commands from `apps/api`.

## Run

```bash
dotnet run --project src/Gamedex.Api
```

API reference: <http://localhost:5263>.

## Checks

```bash
dotnet format --verify-no-changes
dotnet test
docker build --tag gamedex .
```

## Deploy

A merge to `main` publishes the image to GHCR and deploys it to `prd`.
