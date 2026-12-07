using Gamedex.Api.Data.Entities;

namespace Gamedex.Api.Services;

public interface IEmbeddingService
{
    Task<float[]> GetEmbeddingAsync(Game game, CancellationToken cancellationToken);
}
