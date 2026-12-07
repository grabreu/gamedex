# gamedex

[![api](https://github.com/grabreu/gamedex/actions/workflows/api.yml/badge.svg?branch=main)](https://github.com/grabreu/gamedex/actions/workflows/api.yml)
[![infra](https://github.com/grabreu/gamedex/actions/workflows/infra.yml/badge.svg?branch=main)](https://github.com/grabreu/gamedex/actions/workflows/infra.yml)
[![License](https://img.shields.io/github/license/grabreu/gamedex)](LICENSE)

Game catalog API with semantic search: find games by meaning ("dark action RPG"), not only by title. Built with .NET, Azure Cosmos DB vector search and Azure OpenAI embeddings.

API: <https://api.gamedex.grabreu.dev>

The search is public:

```text
GET https://api.gamedex.grabreu.dev/games/search?query=dark%20action%20RPG
```

## Architecture

```mermaid
flowchart LR
  client((Client)) -->|search, or X-Api-Key to manage| api[API<br/>.NET<br/>Azure Container Apps]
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
