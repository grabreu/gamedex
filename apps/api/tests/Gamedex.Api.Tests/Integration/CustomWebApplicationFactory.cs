using Gamedex.Api.Data;
using Gamedex.Api.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.CosmosDb;

namespace Gamedex.Api.Tests.Integration;

public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly CosmosDbContainer _container = new CosmosDbBuilder("mcr.microsoft.com/cosmosdb/linux/azure-cosmos-emulator:vnext-latest").Build();
    private readonly FakeEmbeddingGenerator _embeddingGenerator = new();

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync();

        var client = Services.GetRequiredService<CosmosClient>();

        var response = await client.CreateDatabaseIfNotExistsAsync(CosmosContainers.DatabaseName);
        await response.Database.CreateContainerIfNotExistsAsync(CosmosContainers.GamesContainerName, "/id");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        builder.UseSetting("ConnectionStrings:Cosmos", _container.GetConnectionString());
        builder.UseSetting("Authentication:Schemes:ApiKey:Key", "test-key");

        builder.ConfigureTestServices(services => services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>>(_embeddingGenerator));
    }

    protected override void ConfigureClient(HttpClient client)
    {
        base.ConfigureClient(client);

        client.DefaultRequestHeaders.Add(ApiKeyAuthenticationDefaults.HeaderName, "test-key");
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _container.DisposeAsync();
    }
}
