using Desfecho;
using FluentValidation;
using Gamedex.Api.Data;
using Gamedex.Api.Data.Entities;
using Gamedex.Api.Services;
using Mediator;
using Microsoft.Azure.Cosmos;

namespace Gamedex.Api.Features;

public record GameDto(Guid Id, string Title, string Description);

public record CreateGameCommand(string Title, string Description) : ICommand<Result<GameDto>>;

public class CreateGameValidator : AbstractValidator<CreateGameCommand>
{
    public CreateGameValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(2000);
    }
}

public class CreateGameHandler(CosmosContainers containers, IEmbeddingService embeddingService) : ICommandHandler<CreateGameCommand, Result<GameDto>>
{
    public async ValueTask<Result<GameDto>> Handle(CreateGameCommand command, CancellationToken cancellationToken)
    {
        var game = new Game
        {
            Id = Guid.CreateVersion7(),
            Title = command.Title,
            Description = command.Description
        };

        game.Embedding = await embeddingService.GetEmbeddingAsync(game, cancellationToken);

        await containers.Games.CreateItemAsync(
            game,
            new PartitionKey(game.Id.ToString()),
            cancellationToken: cancellationToken);

        return new GameDto(
            game.Id,
            game.Title,
            game.Description);
    }
}

public static class CreateGameEndpoint
{
    public static RouteHandlerBuilder MapCreateGameEndpoint(this IEndpointRouteBuilder endpoints)
    {
        return endpoints
            .MapPost("/games", HandleAsync)
            .WithTags("Games")
            .WithName("CreateGame")
            .WithSummary("Create Game")
            .WithDescription("Creates a new game in the catalog.")
            .Produces<GameDto>(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .RequireAuthorization();
    }

    private static ValueTask<IResult> HandleAsync(CreateGameRequest request, ISender sender, CancellationToken cancellationToken)
    {
        var command = new CreateGameCommand(request.Title, request.Description);
        return sender.Send(command, cancellationToken).ToCreated(game => $"/games/{game.Id}");
    }
}

public record CreateGameRequest(string Title, string Description);
