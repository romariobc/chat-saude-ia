using ChatSaude.Application.Interfaces;
using ChatSaude.Domain.Entities;
using ChatSaude.Domain.Interfaces;

namespace ChatSaude.Application.UseCases.IngestDocument;

public class IngestDocumentHandler(
    IEmbeddingProvider embeddingProvider,
    IVectorStore vectorStore,
    IDocumentRepository documentRepo)
{
    private const int ChunkSize = 500;
    private const int Overlap = 50;

    public async Task HandleAsync(IngestDocumentCommand command, CancellationToken ct = default)
    {
        var chunks = ChunkText(command.RawContent).ToList();
        var embeddings = await embeddingProvider.EmbedBatchAsync(chunks, ct);
        var chunkIndex = 0;

        foreach (var (chunk, embedding) in chunks.Zip(embeddings))
        {
            var doc = new Document(command.SessionId, command.Title, chunk, chunkIndex);
            await documentRepo.SaveAsync(doc, ct);
            await vectorStore.UpsertAsync(
                doc.Id.ToString(),
                embedding,
                chunk,
                new Dictionary<string, string> { ["sessionId"] = command.SessionId, ["title"] = command.Title },
                ct);
            chunkIndex++;
        }
    }

    private static IEnumerable<string> ChunkText(string text)
    {
        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var i = 0;
        while (i < words.Length)
        {
            yield return string.Join(" ", words.Skip(i).Take(ChunkSize));
            i += ChunkSize - Overlap;
        }
    }
}
