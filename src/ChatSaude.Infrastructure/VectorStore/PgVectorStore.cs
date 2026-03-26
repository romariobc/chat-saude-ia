using ChatSaude.Domain.Interfaces;
using ChatSaude.Domain.ValueObjects;
using ChatSaude.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ChatSaude.Infrastructure.VectorStore;

public class PgVectorStore(ChatSaudeDbContext db) : IVectorStore
{
    public async Task UpsertAsync(string id, float[] embedding, string content, Dictionary<string, string> metadata, CancellationToken ct = default)
    {
        var vectorStr = $"[{string.Join(",", embedding)}]";
        await db.Database.ExecuteSqlRawAsync(
            $"UPDATE documents SET embedding = '{vectorStr}'::vector WHERE id = '{id}'",
            ct);
    }

    public async Task<IEnumerable<VectorMatch>> SearchAsync(float[] queryEmbedding, int topK, CancellationToken ct = default)
    {
        var vectorStr = $"[{string.Join(",", queryEmbedding)}]";
        var results = await db.Documents
            .FromSqlRaw($"SELECT *, embedding <=> '{vectorStr}'::vector AS score FROM documents ORDER BY embedding <=> '{vectorStr}'::vector LIMIT {topK}")
            .ToListAsync(ct);

        return results.Select(r => new VectorMatch(
            r.Id.ToString(),
            r.Content,
            1.0,
            new Dictionary<string, string> { ["sessionId"] = r.SessionId, ["title"] = r.Title }));
    }

    public async Task<bool> HasDocumentsAsync(string sessionId, CancellationToken ct = default) =>
        await db.Documents.AnyAsync(d => d.SessionId == sessionId, ct);
}
