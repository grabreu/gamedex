using System.Net;
using Gamedex.Api.Infrastructure;
using Shouldly;

namespace Gamedex.Api.Tests.Integration.Infrastructure;

[Collection(nameof(IntegrationTests))]
public class AuthenticationTests(CustomWebApplicationFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task RequestsWithAWrongApiKeyAreRejected()
    {
        _client.DefaultRequestHeaders.Remove(ApiKeyAuthenticationDefaults.HeaderName);
        _client.DefaultRequestHeaders.Add(ApiKeyAuthenticationDefaults.HeaderName, "wrong-key");

        var response = await _client.GetAsync($"/games/{Guid.CreateVersion7()}", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
