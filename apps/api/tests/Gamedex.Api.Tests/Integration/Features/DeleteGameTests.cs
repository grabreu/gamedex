using System.Net;
using Gamedex.Api.Features;
using Gamedex.Api.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Shouldly;

namespace Gamedex.Api.Tests.Integration.Features;

[Collection(nameof(IntegrationTests))]
public class DeleteGameTests(CustomWebApplicationFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task DeletingAGameRemovesIt()
    {
        var createGameResponse = await _client.PostAsJsonAsync(
            "/games",
            new CreateGameRequest("Dark Souls 3", "Challenging action RPG set in a decaying world."),
            TestContext.Current.CancellationToken);

        createGameResponse.StatusCode.ShouldBe(HttpStatusCode.Created);
        createGameResponse.Headers.Location.ShouldNotBeNull();

        var deleteGameResponse = await _client.DeleteAsync(
            createGameResponse.Headers.Location,
            TestContext.Current.CancellationToken);

        deleteGameResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var getGameResponse = await _client.GetAsync(
            createGameResponse.Headers.Location,
            TestContext.Current.CancellationToken);

        getGameResponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeletingAGameWithoutAnApiKeyIsRejected()
    {
        _client.DefaultRequestHeaders.Remove(ApiKeyAuthenticationDefaults.HeaderName);

        var deleteGameResponse = await _client.DeleteAsync(
            $"/games/{Guid.CreateVersion7()}",
            TestContext.Current.CancellationToken);

        deleteGameResponse.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task DeletingAGameWithAnEmptyGameIdIsRejected()
    {
        var deleteGameResponse = await _client.DeleteAsync(
            $"/games/{Guid.Empty}",
            TestContext.Current.CancellationToken);

        deleteGameResponse.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        var validationProblemDetails = await deleteGameResponse.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken);
        validationProblemDetails.ShouldNotBeNull();
        validationProblemDetails.Errors.ShouldContainKey("GameId");
    }

    [Fact]
    public async Task DeletingAGameThatDoesNotExistReturnsNotFound()
    {
        var deleteGameResponse = await _client.DeleteAsync(
            $"/games/{Guid.CreateVersion7()}",
            TestContext.Current.CancellationToken);

        deleteGameResponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }
}
