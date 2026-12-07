# 0002. Use text-embedding-3-small with 1536 dimensions

- **Status:** accepted
- **Date:** 2026-12-07

## Context

Games need embeddings from Azure OpenAI for the planned semantic search. Options considered:

- `text-embedding-3-small` at its default 1536 dimensions.
- `text-embedding-3-small` reduced to 500 dimensions: would fit the Cosmos DB `flat` index (505 dimensions at most), which gives exact results, at a possible loss of search quality.
- `text-embedding-3-large`: bigger vectors and a more expensive model, hard to justify for a catalog of this size.

## Decision

Embeddings come from Azure OpenAI `text-embedding-3-small` at its default 1536 dimensions.

## Consequences

- It is the standard configuration of the model and stays valid if the catalog grows.
- Changing the model or the dimensions later means embedding every game again.
