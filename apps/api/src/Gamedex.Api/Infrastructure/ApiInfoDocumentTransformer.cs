using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Gamedex.Api.Infrastructure;

public class ApiInfoDocumentTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        document.Info = new OpenApiInfo
        {
            Title = "Gamedex API",
            Version = "v1",
            Description = "Semantic search over a game catalog with .NET, Azure Cosmos DB and Azure OpenAI embeddings.",
            Contact = new() { Name = "Gabriel Abreu", Url = new("https://grabreu.dev") }
        };

        return Task.CompletedTask;
    }
}
