# 0001. Authenticate with a single API key

- **Status:** accepted
- **Date:** 2026-12-07

## Context

The API is public on the internet and runs on a Cosmos DB free tier with a capped throughput. Anyone able to call it could use up the request units. For now it has a single user (the owner) and no front end.

## Decision

Protect the game endpoints with a single API key, sent in the `X-Api-Key` header, so that only the owner uses them. The key is kept in .NET user secrets locally and in Key Vault in Azure.

## Consequences

- No identity provider, user accounts or token handling.
- Whoever has the key has full access; there is no per-user identity.
- A second user or a front end means superseding this decision.
