using System.Net;
using Gamedex.Api.Features;
using Gamedex.Api.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Shouldly;

namespace Gamedex.Api.Tests.Integration.Features;

[Collection(nameof(IntegrationTests))]
public class CreateGameTests(CustomWebApplicationFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task CreatingAGameReturnsItsDetailsAndLocation()
    {
        var createGameRequest = new CreateGameRequest("Dark Souls 3", "Challenging action RPG set in a decaying world.");

        var createGameResponse = await _client.PostAsJsonAsync(
            "/games",
            createGameRequest,
            TestContext.Current.CancellationToken);

        createGameResponse.StatusCode.ShouldBe(HttpStatusCode.Created);

        var createdGame = await createGameResponse.Content.ReadFromJsonAsync<GameDto>(TestContext.Current.CancellationToken);
        createdGame.ShouldNotBeNull();
        createdGame.Title.ShouldBe(createGameRequest.Title);
        createdGame.Description.ShouldBe(createGameRequest.Description);

        createGameResponse.Headers.Location.ShouldNotBeNull();
        createGameResponse.Headers.Location.ToString().ShouldBe($"/games/{createdGame.Id}");
    }

    [Fact]
    public async Task CreatingAGameWithoutAnApiKeyIsRejected()
    {
        _client.DefaultRequestHeaders.Remove(ApiKeyAuthenticationDefaults.HeaderName);

        var createGameResponse = await _client.PostAsJsonAsync(
            "/games",
            new CreateGameRequest("Dark Souls 3", "Challenging action RPG set in a decaying world."),
            TestContext.Current.CancellationToken);

        createGameResponse.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CreatingAGameWithInvalidDataIsRejected()
    {
        var createGameResponse = await _client.PostAsJsonAsync(
            "/games",
            new CreateGameRequest(string.Empty, "Challenging action RPG set in a decaying world."),
            TestContext.Current.CancellationToken);

        createGameResponse.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        var validationProblemDetails = await createGameResponse.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken);
        validationProblemDetails.ShouldNotBeNull();
        validationProblemDetails.Errors.ShouldContainKey("Title");
    }
}
