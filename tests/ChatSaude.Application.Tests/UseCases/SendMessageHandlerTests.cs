using ChatSaude.Application.Interfaces;
using ChatSaude.Application.UseCases.SendMessage;
using ChatSaude.Domain.Entities;
using ChatSaude.Domain.Interfaces;
using ChatSaude.Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace ChatSaude.Application.Tests.UseCases;

public class SendMessageHandlerTests
{
    private readonly Mock<IAIProvider> _aiProvider = new();
    private readonly Mock<IVectorStore> _vectorStore = new();
    private readonly Mock<IConversationRepository> _conversationRepo = new();
    private readonly Mock<IEmbeddingProvider> _embeddingProvider = new();

    [Fact]
    public async Task Handle_WithoutDocuments_ShouldUseLlmDirect()
    {
        var sessionId = "session-1";
        var conversation = new Conversation(sessionId);

        _conversationRepo.Setup(r => r.GetBySessionAsync(sessionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(conversation);
        _conversationRepo.Setup(r => r.SaveAsync(It.IsAny<Conversation>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _vectorStore.Setup(v => v.HasDocumentsAsync(sessionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _aiProvider.Setup(p => p.StreamAsync(It.IsAny<string>(), It.IsAny<IEnumerable<Message>>(), It.IsAny<CancellationToken>()))
            .Returns(AsyncChunks("Resposta", " do", " LLM"));

        var handler = new SendMessageHandler(_aiProvider.Object, _vectorStore.Object, _conversationRepo.Object, _embeddingProvider.Object);
        var command = new SendMessageCommand("Olá", sessionId, null);

        var chunks = new List<string>();
        await foreach (var chunk in handler.Handle(command, CancellationToken.None))
            chunks.Add(chunk);

        chunks.Should().Equal("Resposta", " do", " LLM");
        _conversationRepo.Verify(r => r.SaveAsync(It.IsAny<Conversation>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithDocuments_ShouldUseRagPipeline()
    {
        var sessionId = "session-2";
        var conversation = new Conversation(sessionId);

        _conversationRepo.Setup(r => r.GetBySessionAsync(sessionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(conversation);
        _conversationRepo.Setup(r => r.SaveAsync(It.IsAny<Conversation>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _vectorStore.Setup(v => v.HasDocumentsAsync(sessionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _vectorStore.Setup(v => v.SearchAsync(It.IsAny<float[]>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([new VectorMatch("id1", "contexto médico", 0.9, new Dictionary<string, string>())]);
        _aiProvider.Setup(p => p.StreamAsync(It.IsAny<string>(), It.IsAny<IEnumerable<Message>>(), It.IsAny<CancellationToken>()))
            .Returns(AsyncChunks("Resposta", " com RAG"));
        _embeddingProvider.Setup(e => e.EmbedAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new float[] { 0.1f, 0.2f });

        var handler = new SendMessageHandler(_aiProvider.Object, _vectorStore.Object, _conversationRepo.Object, _embeddingProvider.Object);
        var command = new SendMessageCommand("Qual o risco?", sessionId, null);

        var chunks = new List<string>();
        await foreach (var chunk in handler.Handle(command, CancellationToken.None))
            chunks.Add(chunk);

        chunks.Should().Equal("Resposta", " com RAG");
        _vectorStore.Verify(v => v.SearchAsync(It.IsAny<float[]>(), 5, It.IsAny<CancellationToken>()), Times.Once);
    }

    private static async IAsyncEnumerable<string> AsyncChunks(params string[] chunks)
    {
        foreach (var chunk in chunks)
        {
            yield return chunk;
            await Task.Yield();
        }
    }
}
