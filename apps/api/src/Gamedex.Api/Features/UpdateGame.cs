using System.Net;
using Desfecho;
using FluentValidation;
using Gamedex.Api.Data;
using Gamedex.Api.Data.Entities;
using Gamedex.Api.Services;
using Mediator;
using Microsoft.Azure.Cosmos;

namespace Gamedex.Api.Features;

public record UpdateGameCommand(Guid GameId, string Title, string Description) : ICommand<Result<GameDto>>;

public class UpdateGameValidator : AbstractValidator<UpdateGameCommand>
{
    public UpdateGameValidator()
    {
        RuleFor(x => x.GameId)
            .NotEmpty();

        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(2000);
    }
}

public class UpdateGameHandler(CosmosContainers containers, IEmbeddingService embeddingService) : ICommandHandler<UpdateGameCommand, Result<GameDto>>
{
    public async ValueTask<Result<GameDto>> Handle(UpdateGameCommand command, CancellationToken cancellationToken)
    {
        var id = command.GameId.ToString();
        var partitionKey = new PartitionKey(id);

        try
        {
            var response = await containers.Games.ReadItemAsync<Game>(
                id,
                partitionKey,
                cancellationToken: cancellationToken);

            var game = response.Resource;

            if (game.Title != command.Title || game.Description != command.Description)
            {
                game.Title = command.Title;
                game.Description = command.Description;
                game.Embedding = await embeddingService.GetEmbeddingAsync(game, cancellationToken);

                await containers.Games.ReplaceItemAsync(game, id, partitionKey, cancellationToken: cancellationToken);
            }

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

public static class UpdateGameEndpoint
{
    public static RouteHandlerBuilder MapUpdateGameEndpoint(this IEndpointRouteBuilder endpoints)
    {
        return endpoints
            .MapPut("/games/{gameId:guid}", HandleAsync)
            .WithTags("Games")
            .WithName("UpdateGame")
            .WithSummary("Update Game")
            .WithDescription("Replaces all the details of an existing game.")
            .Produces<GameDto>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .RequireAuthorization();
    }

    private static ValueTask<IResult> HandleAsync(Guid gameId, UpdateGameRequest request, ISender sender, CancellationToken cancellationToken)
    {
        var command = new UpdateGameCommand(gameId, request.Title, request.Description);
        return sender.Send(command, cancellationToken).ToOk();
    }
}

public record UpdateGameRequest(string Title, string Description);
