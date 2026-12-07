# gamedex

[![api](https://github.com/grabreu/gamedex/actions/workflows/api.yml/badge.svg?branch=main)](https://github.com/grabreu/gamedex/actions/workflows/api.yml)
[![infra](https://github.com/grabreu/gamedex/actions/workflows/infra.yml/badge.svg?branch=main)](https://github.com/grabreu/gamedex/actions/workflows/infra.yml)
[![License](https://img.shields.io/github/license/grabreu/gamedex)](LICENSE)

Game catalog API with .NET, Azure Cosmos DB and Azure OpenAI embeddings. Semantic search is planned.

API: <https://api.gamedex.grabreu.dev>

## Architecture

```mermaid
flowchart LR
  client((Client)) -->|X-Api-Key| api[API<br/>.NET<br/>Azure Container Apps]
  api -->|managed identity| cosmos[(Azure Cosmos DB)]
  api -->|managed identity| openai[Azure OpenAI]
  api -->|managed identity| kv[Key Vault]
  ci[GitHub Actions] -->|image| ghcr[(GHCR)]
  ghcr --> api
  ci -->|OIDC| api
```

| Component | Stack     | Path                   |
| --------- | --------- | ---------------------- |
| API       | .NET      | [`apps/api`](apps/api) |
| Infra     | Terraform | [`infra`](infra)       |

Domain model and request flow are in [`docs/architecture/overview.md`](docs/architecture/overview.md). Decisions are recorded in [`docs/adr`](docs/adr).

## License

Licensed under the [MIT License](LICENSE).
