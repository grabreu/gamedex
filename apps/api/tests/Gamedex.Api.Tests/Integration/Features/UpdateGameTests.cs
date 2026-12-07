using System.Net;
using Gamedex.Api.Features;
using Gamedex.Api.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Shouldly;

namespace Gamedex.Api.Tests.Integration.Features;

[Collection(nameof(IntegrationTests))]
public class UpdateGameTests(CustomWebApplicationFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task UpdatingAGameReturnsItsNewDetails()
    {
        var createGameResponse = await _client.PostAsJsonAsync(
            "/games",
            new CreateGameRequest("Dark Souls 3", "Challenging action RPG set in a decaying world."),
            TestContext.Current.CancellationToken);

        createGameResponse.StatusCode.ShouldBe(HttpStatusCode.Created);
        createGameResponse.Headers.Location.ShouldNotBeNull();

        var updateGameRequest = new UpdateGameRequest("Hollow Knight", "Hand-drawn action adventure through a ruined insect kingdom.");

        var updateGameResponse = await _client.PutAsJsonAsync(
            createGameResponse.Headers.Location,
            updateGameRequest,
            TestContext.Current.CancellationToken);

        updateGameResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

        var updatedGame = await updateGameResponse.Content.ReadFromJsonAsync<GameDto>(TestContext.Current.CancellationToken);
        updatedGame.ShouldNotBeNull();
        updatedGame.Title.ShouldBe(updateGameRequest.Title);
        updatedGame.Description.ShouldBe(updateGameRequest.Description);

        var storedGame = await _client.GetFromJsonAsync<GameDto>(
            createGameResponse.Headers.Location,
            TestContext.Current.CancellationToken);

        storedGame.ShouldBe(updatedGame);
    }

    [Fact]
    public async Task UpdatingAGameWithoutAnApiKeyIsRejected()
    {
        _client.DefaultRequestHeaders.Remove(ApiKeyAuthenticationDefaults.HeaderName);

        var updateGameResponse = await _client.PutAsJsonAsync(
            $"/games/{Guid.CreateVersion7()}",
            new UpdateGameRequest("Dark Souls 3", "Challenging action RPG set in a decaying world."),
            TestContext.Current.CancellationToken);

        updateGameResponse.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task UpdatingAGameWithInvalidDataIsRejected()
    {
        var updateGameResponse = await _client.PutAsJsonAsync(
            $"/games/{Guid.CreateVersion7()}",
            new UpdateGameRequest(string.Empty, "Challenging action RPG set in a decaying world."),
            TestContext.Current.CancellationToken);

        updateGameResponse.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        var validationProblemDetails = await updateGameResponse.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken);
        validationProblemDetails.ShouldNotBeNull();
        validationProblemDetails.Errors.ShouldContainKey("Title");
    }

    [Fact]
    public async Task UpdatingAGameThatDoesNotExistReturnsNotFound()
    {
        var updateGameResponse = await _client.PutAsJsonAsync(
            $"/games/{Guid.CreateVersion7()}",
            new UpdateGameRequest("Dark Souls 3", "Challenging action RPG set in a decaying world."),
            TestContext.Current.CancellationToken);

        updateGameResponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }
}
