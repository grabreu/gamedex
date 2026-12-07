using Desfecho;
using FluentValidation;
using Gamedex.Api.Data;
using Gamedex.Api.Services;
using Mediator;
using Microsoft.Azure.Cosmos;

namespace Gamedex.Api.Features;

public record GameSearchResultDto(Guid Id, string Title, string Description, double Score);

public record SearchGamesQuery(string Query, int Limit) : IQuery<Result<IReadOnlyList<GameSearchResultDto>>>;

public class SearchGamesValidator : AbstractValidator<SearchGamesQuery>
{
    public SearchGamesValidator()
    {
        RuleFor(x => x.Query)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Limit)
            .InclusiveBetween(1, 20);
    }
}

public partial class SearchGamesHandler(CosmosContainers containers, IEmbeddingService embeddingService, ILogger<SearchGamesHandler> logger) : IQueryHandler<SearchGamesQuery, Result<IReadOnlyList<GameSearchResultDto>>>
{
    public async ValueTask<Result<IReadOnlyList<GameSearchResultDto>>> Handle(SearchGamesQuery query, CancellationToken cancellationToken)
    {
        var embedding = await embeddingService.GetEmbeddingAsync(query.Query.Trim(), cancellationToken);

        var definition = new QueryDefinition(
            """
            SELECT TOP @limit
                c.id,
                c.title,
                c.description,
                VectorDistance(c.embedding, @embedding) AS score
            FROM c
            ORDER BY VectorDistance(c.embedding, @embedding)
            """)
            .WithParameter("@limit", query.Limit)
            .WithParameter("@embedding", embedding);

        var requestCharge = 0d;
        var results = new List<GameSearchResultDto>();

        using var iterator = containers.Games.GetItemQueryIterator<GameSearchResultDto>(definition);

        while (iterator.HasMoreResults)
        {
            var page = await iterator.ReadNextAsync(cancellationToken);
            requestCharge += page.RequestCharge;
            results.AddRange(page);
        }

        LogSearchCompleted(results.Count, requestCharge);

        return results;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Game search returned {Count} results for {RequestCharge} RUs")]
    private partial void LogSearchCompleted(int count, double requestCharge);
}

public static class SearchGamesEndpoint
{
    public const string RateLimitPolicy = "search";

    public static RouteHandlerBuilder MapSearchGamesEndpoint(this IEndpointRouteBuilder endpoints)
    {
        return endpoints
            .MapGet("/games/search", HandleAsync)
            .WithTags("Games")
            .WithName("SearchGames")
            .WithSummary("Search Games")
            .WithDescription("Searches games by meaning, from the most to the least similar.")
            .Produces<IReadOnlyList<GameSearchResultDto>>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status429TooManyRequests)
            .RequireRateLimiting(RateLimitPolicy);
    }

    private static ValueTask<IResult> HandleAsync(string query, ISender sender, CancellationToken cancellationToken, int limit = 5)
    {
        var searchQuery = new SearchGamesQuery(query, limit);
        return sender.Send(searchQuery, cancellationToken).ToOk();
    }
}
