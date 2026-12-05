# AGENTS.md

Guidelines for AI coding agents working in this repository.
Humans: see [README.md](README.md).

## Project context

Semantic search over a game catalog with .NET, Azure Cosmos DB and Azure OpenAI embeddings.

| Path       | What             |
| ---------- | ---------------- |
| `apps/api` | .NET API         |
| `docs/adr` | Decision records |

## Ground rules

- **Language:** all code, comments, docs, commit messages and PR descriptions in English.
- **Secrets:** never commit secrets, subscription IDs or tokens.
- **Decisions:** read `docs/adr` before changing an area, and add an ADR for a new pattern.

## Do not

- Push directly to `main`, force-push, or rewrite history.
- Edit accepted ADRs. Supersede them with a new ADR instead.

## Conventions

- Commits: [Conventional Commits](https://www.conventionalcommits.org), e.g. `docs: update readme`.
- Branches: `<type>/<short-description>`, e.g. `docs/update-readme`.
