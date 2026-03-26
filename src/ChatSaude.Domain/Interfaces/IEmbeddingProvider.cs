namespace ChatSaude.Domain.Interfaces;

public interface IEmbeddingProvider
{
    Task<float[]> EmbedAsync(string text, CancellationToken ct = default);
    Task<IEnumerable<float[]>> EmbedBatchAsync(IEnumerable<string> texts, CancellationToken ct = default);
}
