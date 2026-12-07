using Gamedex.Api.Data.Entities;
using Microsoft.Extensions.AI;

namespace Gamedex.Api.Services;

public class EmbeddingService(IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator) : IEmbeddingService
{
    private const int EmbeddingDimensions = 1536;

    public async Task<float[]> GetEmbeddingAsync(string text, CancellationToken cancellationToken)
    {
        var options = new EmbeddingGenerationOptions
        {
            Dimensions = EmbeddingDimensions
        };

        var vector = await embeddingGenerator.GenerateVectorAsync(text, options, cancellationToken);

        return vector.ToArray();
    }

    public Task<float[]> GetEmbeddingAsync(Game game, CancellationToken cancellationToken)
    {
        var text = $"""
            Title: {game.Title}
            Description: {game.Description}
            """;

        return GetEmbeddingAsync(text, cancellationToken);
    }
}
