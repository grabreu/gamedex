# 0003. Make the search public

- **Status:** accepted
- **Date:** 2026-12-07

## Context

[ADR 0001](0001-single-api-key.md) put every game endpoint behind the API key. The search is what the project is about, and with a key nobody else can try it. Unlike the other endpoints, an anonymous search costs money (one embedding call) and request units on each request.

## Decision

`GET /games/search` needs no API key. Creating, reading, updating and deleting games still do.

The search is limited to 30 requests per minute across all callers, 200 characters of text and 20 results.

There is no daily usage limit: the request limit, the tokens per minute of the model deployment, the provisioned throughput of the container and the subscription budget alert already bound the cost.

## Consequences

- Anyone can try the search.
- One caller can use up the request limit and leave the search unavailable to others until the next window.
- The budget alert is delayed and does not stop anything; shutting off abuse is manual.
