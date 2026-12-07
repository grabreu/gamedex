using Microsoft.Azure.Cosmos;

namespace Gamedex.Api.Data;

public class CosmosContainers(CosmosClient client)
{
    public const string DatabaseName = "gamedex";
    public const string GamesContainerName = "games";

    public Container Games => client.GetContainer(DatabaseName, GamesContainerName);
}
