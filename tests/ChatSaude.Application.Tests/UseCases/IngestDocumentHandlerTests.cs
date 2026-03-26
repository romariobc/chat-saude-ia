using ChatSaude.Application.Interfaces;
using ChatSaude.Application.UseCases.IngestDocument;
using ChatSaude.Domain.Entities;
using ChatSaude.Domain.Interfaces;
using ChatSaude.Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace ChatSaude.Application.Tests.UseCases;

public class IngestDocumentHandlerTests
{
    private readonly Mock<IEmbeddingProvider> _embeddingProvider = new();
    private readonly Mock<IVectorStore> _vectorStore = new();
    private readonly Mock<IDocumentRepository> _documentRepo = new();

    [Fact]
    public async Task HandleAsync_ShouldChunkTextAndUpsertToVectorStore()
    {
        var sessionId = "session-ingest";
        var title = "Test Document";
        var rawContent = string.Join(" ", Enumerable.Range(1, 10).Select(i => $"word{i}"));

        _embeddingProvider.Setup(e => e.EmbedBatchAsync(It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { new float[] { 0.1f, 0.2f } });
        _documentRepo.Setup(r => r.SaveAsync(It.IsAny<Document>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _vectorStore.Setup(v => v.UpsertAsync(It.IsAny<string>(), It.IsAny<float[]>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var handler = new IngestDocumentHandler(_embeddingProvider.Object, _vectorStore.Object, _documentRepo.Object);
        var command = new IngestDocumentCommand(sessionId, title, rawContent);

        await handler.HandleAsync(command, CancellationToken.None);

        _documentRepo.Verify(r => r.SaveAsync(It.IsAny<Document>(), It.IsAny<CancellationToken>()), Times.Once);
        _vectorStore.Verify(v => v.UpsertAsync(It.IsAny<string>(), It.IsAny<float[]>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
