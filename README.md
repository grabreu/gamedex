# gamedex

[![api](https://github.com/grabreu/gamedex/actions/workflows/api.yml/badge.svg?branch=main)](https://github.com/grabreu/gamedex/actions/workflows/api.yml)
[![infra](https://github.com/grabreu/gamedex/actions/workflows/infra.yml/badge.svg?branch=main)](https://github.com/grabreu/gamedex/actions/workflows/infra.yml)
[![License](https://img.shields.io/github/license/grabreu/gamedex)](LICENSE)

Semantic search over a game catalog with .NET, Azure Cosmos DB and Azure OpenAI embeddings.

## Architecture

| Component | Stack     | Path                   |
| --------- | --------- | ---------------------- |
| API       | .NET      | [`apps/api`](apps/api) |
| Infra     | Terraform | [`infra`](infra)       |

Decisions are recorded in [`docs/adr`](docs/adr).

## License

Licensed under the [MIT License](LICENSE).
