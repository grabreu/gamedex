# Architecture

## Behavior

- **Games:** a title (up to 200 characters) and a description (up to 2000), created, read, replaced and deleted by id.
- **Embeddings:** generated from the title and description when a game is created, and again only when one of them changes. See [ADR 0002](../adr/0002-embedding-model-and-dimensions.md).
- **Search:** the text is turned into an embedding and the closest games come first, each with its similarity score. 5 results by default, 20 at most.
- **No partial saves:** if the embedding cannot be generated, the game is not created or updated.
- **Internal only:** the embedding is stored with the game and never returned by the API.
- **Access:** the search is public and rate limited; every other game endpoint needs the API key. See [ADR 0001](../adr/0001-single-api-key.md) and [ADR 0003](../adr/0003-public-search.md).

## Domain Model

`Game` is the only entity, stored in the `games` container and partitioned by `id`.

```mermaid
classDiagram
    class Game {
        +Guid Id
        +string Title
        +string Description
        +float[] Embedding
    }
```

## Search Flow

The query runs over a vector index on `embedding`. Its cost in request units is logged.

```mermaid
sequenceDiagram
    participant Client
    participant API
    participant AI as Azure OpenAI
    participant DB as Cosmos DB (games)

    Client->>API: GET /games/search?query=...
    alt over the rate limit
        API-->>Client: 429 Too Many Requests
    else
        API->>AI: generate embedding of the text
        AI-->>API: vector
        API->>DB: closest games by VectorDistance
        DB-->>API: games and scores
        API-->>Client: 200 OK
    end
```

## Update Flow

The game is read before anything else, so a missing game or an unchanged one never reaches the model.

```mermaid
sequenceDiagram
    participant Client
    participant API
    participant DB as Cosmos DB (games)
    participant AI as Azure OpenAI

    Client->>API: PUT /games/{gameId}
    API->>DB: read by id
    alt game not found
        API-->>Client: 404 Not Found
    else title or description changed
        API->>AI: generate embedding
        AI-->>API: vector
        API->>DB: replace game
        API-->>Client: 200 OK
    else nothing changed
        API-->>Client: 200 OK
    end
```
