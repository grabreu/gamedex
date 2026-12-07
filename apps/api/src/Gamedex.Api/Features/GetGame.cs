using System.Net;
using Desfecho;
using FluentValidation;
using Gamedex.Api.Data;
using Gamedex.Api.Data.Entities;
using Mediator;
using Microsoft.Azure.Cosmos;

namespace Gamedex.Api.Features;

public record GetGameQuery(Guid GameId) : IQuery<Result<GameDto>>;

public class GetGameValidator : AbstractValidator<GetGameQuery>
{
    public GetGameValidator()
    {
        RuleFor(x => x.GameId)
            .NotEmpty();
    }
}

public class GetGameHandler(CosmosContainers containers) : IQueryHandler<GetGameQuery, Result<GameDto>>
{
    public async ValueTask<Result<GameDto>> Handle(GetGameQuery query, CancellationToken cancellationToken)
    {
        var id = query.GameId.ToString();

        try
        {
            var response = await containers.Games.ReadItemAsync<Game>(
                id,
                new PartitionKey(id),
                cancellationToken: cancellationToken);

            var game = response.Resource;

            return new GameDto(
                game.Id,
                game.Title,
                game.Description);
        }
        catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            return Result.NotFound("Game not found.");
        }
    }
}

public static class GetGameEndpoint
{
    public static RouteHandlerBuilder MapGetGameEndpoint(this IEndpointRouteBuilder endpoints)
    {
        return endpoints
            .MapGet("/games/{gameId:guid}", HandleAsync)
            .WithTags("Games")
            .WithName("GetGame")
            .WithSummary("Get Game")
            .WithDescription("Retrieves a game by its unique identifier.")
            .Produces<GameDto>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .RequireAuthorization();
    }

    private static ValueTask<IResult> HandleAsync(Guid gameId, ISender sender, CancellationToken cancellationToken)
    {
        var query = new GetGameQuery(gameId);
        return sender.Send(query, cancellationToken).ToOk();
    }
}
