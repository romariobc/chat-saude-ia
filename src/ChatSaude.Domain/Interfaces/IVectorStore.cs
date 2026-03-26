using ChatSaude.Domain.ValueObjects;

namespace ChatSaude.Domain.Interfaces;

public interface IVectorStore
{
    Task UpsertAsync(string id, float[] embedding, string content, Dictionary<string, string> metadata, CancellationToken ct = default);
    Task<IEnumerable<VectorMatch>> SearchAsync(float[] queryEmbedding, int topK, CancellationToken ct = default);
    Task<bool> HasDocumentsAsync(string sessionId, CancellationToken ct = default);
}
