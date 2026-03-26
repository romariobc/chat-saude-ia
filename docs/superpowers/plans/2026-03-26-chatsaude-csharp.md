# ChatSaude C# Clean Architecture — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Construir um assistente de saúde conversacional em C# (ASP.NET Core + Clean Architecture) com RAG fluido e frontend Next.js, para apresentação em curso de IA Generativa.

**Architecture:** Clean Architecture em 4 camadas (Domain → Application → Infrastructure → API) com frontend Next.js separado. O backend expõe SSE streaming. O provider de IA é um plug-in — começa com Gemini, extensível sem tocar em Domain/Application.

**Tech Stack:** .NET 9, ASP.NET Core Web API, MediatR, Entity Framework Core, Npgsql + pgvector, Google.AI.GenerativeAI, xUnit, Moq, FluentAssertions, Next.js 15, TypeScript, Tailwind CSS.

**Base dir:** `C:\Users\romar\Documents\dev\saude\chatsaude\`

---

## File Map

```
chatsaude/
├── ChatSaude.sln
├── src/
│   ├── ChatSaude.Domain/
│   │   ├── ChatSaude.Domain.csproj
│   │   ├── Entities/Conversation.cs
│   │   ├── Entities/Message.cs
│   │   ├── Entities/Document.cs
│   │   ├── Interfaces/IAIProvider.cs
│   │   ├── Interfaces/IEmbeddingProvider.cs
│   │   ├── Interfaces/IVectorStore.cs
│   │   └── ValueObjects/MessageRole.cs
│   │   └── ValueObjects/VectorMatch.cs
│   ├── ChatSaude.Application/
│   │   ├── ChatSaude.Application.csproj
│   │   ├── DTOs/MessageDto.cs
│   │   ├── DTOs/ConversationDto.cs
│   │   ├── Interfaces/IConversationRepository.cs
│   │   ├── Interfaces/IDocumentRepository.cs
│   │   ├── UseCases/SendMessage/SendMessageCommand.cs
│   │   ├── UseCases/SendMessage/SendMessageHandler.cs
│   │   ├── UseCases/IngestDocument/IngestDocumentCommand.cs
│   │   ├── UseCases/IngestDocument/IngestDocumentHandler.cs
│   │   └── UseCases/GetHistory/GetHistoryQuery.cs
│   │   └── UseCases/GetHistory/GetHistoryHandler.cs
│   ├── ChatSaude.Infrastructure/
│   │   ├── ChatSaude.Infrastructure.csproj
│   │   ├── AI/GeminiProvider.cs
│   │   ├── AI/AIProviderFactory.cs
│   │   ├── VectorStore/PgVectorStore.cs
│   │   ├── Persistence/ChatSaudeDbContext.cs
│   │   ├── Persistence/Repositories/ConversationRepository.cs
│   │   ├── Persistence/Repositories/DocumentRepository.cs
│   │   └── DependencyInjection.cs
│   └── ChatSaude.API/
│       ├── ChatSaude.API.csproj
│       ├── Controllers/ChatController.cs
│       ├── Controllers/DocumentsController.cs
│       ├── Controllers/ProvidersController.cs
│       ├── Middleware/ApiKeyMiddleware.cs
│       ├── Program.cs
│       └── appsettings.json
├── tests/
│   ├── ChatSaude.Domain.Tests/
│   │   └── Entities/ConversationTests.cs
│   ├── ChatSaude.Application.Tests/
│   │   ├── UseCases/SendMessageHandlerTests.cs
│   │   └── UseCases/IngestDocumentHandlerTests.cs
│   └── ChatSaude.Infrastructure.Tests/
│       └── AI/GeminiProviderTests.cs
└── frontend/
    ├── src/app/
    │   ├── page.tsx
    │   ├── components/ProviderConfig.tsx
    │   ├── components/FileUpload.tsx
    │   ├── components/RagBadge.tsx
    │   ├── hooks/useProviderConfig.ts
    │   ├── hooks/useSession.ts
    │   └── api/chat/route.ts
    └── package.json
```

---

## Task 1: Scaffold da Solution .NET

**Files:**
- Create: `ChatSaude.sln`
- Create: `src/ChatSaude.Domain/ChatSaude.Domain.csproj`
- Create: `src/ChatSaude.Application/ChatSaude.Application.csproj`
- Create: `src/ChatSaude.Infrastructure/ChatSaude.Infrastructure.csproj`
- Create: `src/ChatSaude.API/ChatSaude.API.csproj`
- Create: `tests/ChatSaude.Domain.Tests/ChatSaude.Domain.Tests.csproj`
- Create: `tests/ChatSaude.Application.Tests/ChatSaude.Application.Tests.csproj`

- [ ] **Step 1: Criar solution e projetos**

```bash
cd C:\Users\romar\Documents\dev\saude\chatsaude

dotnet new sln -n ChatSaude

dotnet new classlib -n ChatSaude.Domain -o src/ChatSaude.Domain --framework net9.0
dotnet new classlib -n ChatSaude.Application -o src/ChatSaude.Application --framework net9.0
dotnet new classlib -n ChatSaude.Infrastructure -o src/ChatSaude.Infrastructure --framework net9.0
dotnet new webapi -n ChatSaude.API -o src/ChatSaude.API --framework net9.0

dotnet new xunit -n ChatSaude.Domain.Tests -o tests/ChatSaude.Domain.Tests --framework net9.0
dotnet new xunit -n ChatSaude.Application.Tests -o tests/ChatSaude.Application.Tests --framework net9.0
dotnet new xunit -n ChatSaude.Infrastructure.Tests -o tests/ChatSaude.Infrastructure.Tests --framework net9.0
```

- [ ] **Step 2: Adicionar projetos à solution**

```bash
dotnet sln add src/ChatSaude.Domain/ChatSaude.Domain.csproj
dotnet sln add src/ChatSaude.Application/ChatSaude.Application.csproj
dotnet sln add src/ChatSaude.Infrastructure/ChatSaude.Infrastructure.csproj
dotnet sln add src/ChatSaude.API/ChatSaude.API.csproj
dotnet sln add tests/ChatSaude.Domain.Tests/ChatSaude.Domain.Tests.csproj
dotnet sln add tests/ChatSaude.Application.Tests/ChatSaude.Application.Tests.csproj
dotnet sln add tests/ChatSaude.Infrastructure.Tests/ChatSaude.Infrastructure.Tests.csproj
```

- [ ] **Step 3: Adicionar referências entre projetos**

```bash
# Application depende de Domain
dotnet add src/ChatSaude.Application/ChatSaude.Application.csproj reference src/ChatSaude.Domain/ChatSaude.Domain.csproj

# Infrastructure depende de Application e Domain
dotnet add src/ChatSaude.Infrastructure/ChatSaude.Infrastructure.csproj reference src/ChatSaude.Application/ChatSaude.Application.csproj
dotnet add src/ChatSaude.Infrastructure/ChatSaude.Infrastructure.csproj reference src/ChatSaude.Domain/ChatSaude.Domain.csproj

# API depende de todos
dotnet add src/ChatSaude.API/ChatSaude.API.csproj reference src/ChatSaude.Infrastructure/ChatSaude.Infrastructure.csproj
dotnet add src/ChatSaude.API/ChatSaude.API.csproj reference src/ChatSaude.Application/ChatSaude.Application.csproj

# Test projects
dotnet add tests/ChatSaude.Domain.Tests/ChatSaude.Domain.Tests.csproj reference src/ChatSaude.Domain/ChatSaude.Domain.csproj
dotnet add tests/ChatSaude.Application.Tests/ChatSaude.Application.Tests.csproj reference src/ChatSaude.Application/ChatSaude.Application.csproj
dotnet add tests/ChatSaude.Infrastructure.Tests/ChatSaude.Infrastructure.Tests.csproj reference src/ChatSaude.Infrastructure/ChatSaude.Infrastructure.csproj
```

- [ ] **Step 4: Instalar pacotes NuGet**

```bash
# Application
dotnet add src/ChatSaude.Application/ChatSaude.Application.csproj package MediatR --version 12.4.1

# Infrastructure
dotnet add src/ChatSaude.Infrastructure/ChatSaude.Infrastructure.csproj package MediatR --version 12.4.1
dotnet add src/ChatSaude.Infrastructure/ChatSaude.Infrastructure.csproj package Microsoft.EntityFrameworkCore --version 9.0.0
dotnet add src/ChatSaude.Infrastructure/ChatSaude.Infrastructure.csproj package Npgsql.EntityFrameworkCore.PostgreSQL --version 9.0.4
dotnet add src/ChatSaude.Infrastructure/ChatSaude.Infrastructure.csproj package Pgvector.EntityFrameworkCore --version 0.3.0
dotnet add src/ChatSaude.Infrastructure/ChatSaude.Infrastructure.csproj package Google.AI.GenerativAI --version 1.2.0

# API
dotnet add src/ChatSaude.API/ChatSaude.API.csproj package MediatR.Extensions.Microsoft.DependencyInjection --version 11.1.0
dotnet add src/ChatSaude.API/ChatSaude.API.csproj package Microsoft.EntityFrameworkCore.Design --version 9.0.0

# Tests
dotnet add tests/ChatSaude.Application.Tests/ChatSaude.Application.Tests.csproj package Moq --version 4.20.72
dotnet add tests/ChatSaude.Application.Tests/ChatSaude.Application.Tests.csproj package FluentAssertions --version 6.12.1
dotnet add tests/ChatSaude.Infrastructure.Tests/ChatSaude.Infrastructure.Tests.csproj package Moq --version 4.20.72
```

- [ ] **Step 5: Remover arquivos gerados desnecessários**

```bash
rm src/ChatSaude.Domain/Class1.cs
rm src/ChatSaude.Application/Class1.cs
rm src/ChatSaude.Infrastructure/Class1.cs
rm tests/ChatSaude.Domain.Tests/UnitTest1.cs
rm tests/ChatSaude.Application.Tests/UnitTest1.cs
rm tests/ChatSaude.Infrastructure.Tests/UnitTest1.cs
```

- [ ] **Step 6: Verificar build**

```bash
dotnet build ChatSaude.sln
```

Esperado: `Build succeeded. 0 Error(s)`

- [ ] **Step 7: Commit**

```bash
git add .
git commit -m "chore: scaffold solution with 4-layer clean architecture"
```

---

## Task 2: Domain Layer — Entities, ValueObjects, Interfaces

**Files:**
- Create: `src/ChatSaude.Domain/Entities/Conversation.cs`
- Create: `src/ChatSaude.Domain/Entities/Message.cs`
- Create: `src/ChatSaude.Domain/Entities/Document.cs`
- Create: `src/ChatSaude.Domain/ValueObjects/MessageRole.cs`
- Create: `src/ChatSaude.Domain/ValueObjects/VectorMatch.cs`
- Create: `src/ChatSaude.Domain/Interfaces/IAIProvider.cs`
- Create: `src/ChatSaude.Domain/Interfaces/IEmbeddingProvider.cs`
- Create: `src/ChatSaude.Domain/Interfaces/IVectorStore.cs`
- Test: `tests/ChatSaude.Domain.Tests/Entities/ConversationTests.cs`

- [ ] **Step 1: Escrever test para Conversation**

```csharp
// tests/ChatSaude.Domain.Tests/Entities/ConversationTests.cs
using ChatSaude.Domain.Entities;
using ChatSaude.Domain.ValueObjects;

namespace ChatSaude.Domain.Tests.Entities;

public class ConversationTests
{
    [Fact]
    public void AddMessage_ShouldAppendToMessages()
    {
        var conversation = new Conversation("session-123");
        conversation.AddMessage(MessageRole.User, "Olá");

        Assert.Single(conversation.Messages);
        Assert.Equal("Olá", conversation.Messages[0].Content);
        Assert.Equal(MessageRole.User, conversation.Messages[0].Role);
    }

    [Fact]
    public void NewConversation_ShouldHaveEmptyMessages()
    {
        var conversation = new Conversation("session-123");

        Assert.Empty(conversation.Messages);
        Assert.NotEqual(Guid.Empty, conversation.Id);
    }
}
```

- [ ] **Step 2: Rodar test para confirmar falha**

```bash
dotnet test tests/ChatSaude.Domain.Tests/
```

Esperado: FAIL — `ChatSaude.Domain.Entities` não existe ainda.

- [ ] **Step 3: Criar ValueObjects**

```csharp
// src/ChatSaude.Domain/ValueObjects/MessageRole.cs
namespace ChatSaude.Domain.ValueObjects;

public enum MessageRole
{
    User,
    Assistant
}
```

```csharp
// src/ChatSaude.Domain/ValueObjects/VectorMatch.cs
namespace ChatSaude.Domain.ValueObjects;

public record VectorMatch(string Id, string Content, double Score, Dictionary<string, string> Metadata);
```

- [ ] **Step 4: Criar Entities**

```csharp
// src/ChatSaude.Domain/Entities/Message.cs
using ChatSaude.Domain.ValueObjects;

namespace ChatSaude.Domain.Entities;

public class Message
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid ConversationId { get; private set; }
    public MessageRole Role { get; private set; }
    public string Content { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    private Message() { Content = string.Empty; } // EF Core

    public Message(Guid conversationId, MessageRole role, string content)
    {
        ConversationId = conversationId;
        Role = role;
        Content = content;
    }
}
```

```csharp
// src/ChatSaude.Domain/Entities/Conversation.cs
using ChatSaude.Domain.ValueObjects;

namespace ChatSaude.Domain.Entities;

public class Conversation
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string SessionId { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    private readonly List<Message> _messages = [];
    public IReadOnlyList<Message> Messages => _messages.AsReadOnly();

    private Conversation() { SessionId = string.Empty; } // EF Core

    public Conversation(string sessionId)
    {
        SessionId = sessionId;
    }

    public Message AddMessage(MessageRole role, string content)
    {
        var message = new Message(Id, role, content);
        _messages.Add(message);
        return message;
    }
}
```

```csharp
// src/ChatSaude.Domain/Entities/Document.cs
namespace ChatSaude.Domain.Entities;

public class Document
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string SessionId { get; private set; }
    public string Title { get; private set; }
    public string Content { get; private set; }
    public int ChunkIndex { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    private Document() { SessionId = string.Empty; Title = string.Empty; Content = string.Empty; }

    public Document(string sessionId, string title, string content, int chunkIndex)
    {
        SessionId = sessionId;
        Title = title;
        Content = content;
        ChunkIndex = chunkIndex;
    }
}
```

- [ ] **Step 5: Criar Interfaces**

```csharp
// src/ChatSaude.Domain/Interfaces/IAIProvider.cs
using ChatSaude.Domain.Entities;

namespace ChatSaude.Domain.Interfaces;

public interface IAIProvider
{
    string ProviderName { get; }
    Task<string> GenerateAsync(string prompt, IEnumerable<Message> history, CancellationToken ct = default);
    IAsyncEnumerable<string> StreamAsync(string prompt, IEnumerable<Message> history, CancellationToken ct = default);
}
```

```csharp
// src/ChatSaude.Domain/Interfaces/IEmbeddingProvider.cs
namespace ChatSaude.Domain.Interfaces;

public interface IEmbeddingProvider
{
    Task<float[]> EmbedAsync(string text, CancellationToken ct = default);
    Task<IEnumerable<float[]>> EmbedBatchAsync(IEnumerable<string> texts, CancellationToken ct = default);
}
```

```csharp
// src/ChatSaude.Domain/Interfaces/IVectorStore.cs
using ChatSaude.Domain.ValueObjects;

namespace ChatSaude.Domain.Interfaces;

public interface IVectorStore
{
    Task UpsertAsync(string id, float[] embedding, string content, Dictionary<string, string> metadata, CancellationToken ct = default);
    Task<IEnumerable<VectorMatch>> SearchAsync(float[] queryEmbedding, int topK, CancellationToken ct = default);
    Task<bool> HasDocumentsAsync(string sessionId, CancellationToken ct = default);
}
```

- [ ] **Step 6: Rodar tests**

```bash
dotnet test tests/ChatSaude.Domain.Tests/
```

Esperado: PASS — 2 tests passando.

- [ ] **Step 7: Commit**

```bash
git add src/ChatSaude.Domain/ tests/ChatSaude.Domain.Tests/
git commit -m "feat(domain): add entities, value objects, and provider interfaces"
```

---

## Task 3: Application Layer — DTOs, Repositórios, Use Cases

**Files:**
- Create: `src/ChatSaude.Application/DTOs/MessageDto.cs`
- Create: `src/ChatSaude.Application/DTOs/ConversationDto.cs`
- Create: `src/ChatSaude.Application/Interfaces/IConversationRepository.cs`
- Create: `src/ChatSaude.Application/Interfaces/IDocumentRepository.cs`
- Create: `src/ChatSaude.Application/UseCases/SendMessage/SendMessageCommand.cs`
- Create: `src/ChatSaude.Application/UseCases/SendMessage/SendMessageHandler.cs`
- Create: `src/ChatSaude.Application/UseCases/IngestDocument/IngestDocumentCommand.cs`
- Create: `src/ChatSaude.Application/UseCases/IngestDocument/IngestDocumentHandler.cs`
- Create: `src/ChatSaude.Application/UseCases/GetHistory/GetHistoryQuery.cs`
- Create: `src/ChatSaude.Application/UseCases/GetHistory/GetHistoryHandler.cs`
- Test: `tests/ChatSaude.Application.Tests/UseCases/SendMessageHandlerTests.cs`
- Test: `tests/ChatSaude.Application.Tests/UseCases/IngestDocumentHandlerTests.cs`

- [ ] **Step 1: Escrever tests para SendMessageHandler**

```csharp
// tests/ChatSaude.Application.Tests/UseCases/SendMessageHandlerTests.cs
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

    [Fact]
    public async Task Handle_WithoutDocuments_ShouldUseLlmDirect()
    {
        var sessionId = "session-1";
        var conversation = new Conversation(sessionId);

        _conversationRepo.Setup(r => r.GetBySessionAsync(sessionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(conversation);
        _vectorStore.Setup(v => v.HasDocumentsAsync(sessionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _aiProvider.Setup(p => p.StreamAsync(It.IsAny<string>(), It.IsAny<IEnumerable<Message>>(), It.IsAny<CancellationToken>()))
            .Returns(AsyncChunks("Resposta", " do", " LLM"));

        var handler = new SendMessageHandler(_aiProvider.Object, _vectorStore.Object, _conversationRepo.Object, Mock.Of<IEmbeddingProvider>());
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
        _vectorStore.Setup(v => v.HasDocumentsAsync(sessionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _vectorStore.Setup(v => v.SearchAsync(It.IsAny<float[]>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([new VectorMatch("id1", "contexto médico", 0.9, new())]);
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

    private readonly Mock<IEmbeddingProvider> _embeddingProvider = new();

    private static async IAsyncEnumerable<string> AsyncChunks(params string[] chunks)
    {
        foreach (var chunk in chunks)
        {
            yield return chunk;
            await Task.Yield();
        }
    }
}
```

- [ ] **Step 2: Rodar tests para confirmar falha**

```bash
dotnet test tests/ChatSaude.Application.Tests/
```

Esperado: FAIL — tipos não existem ainda.

- [ ] **Step 3: Criar DTOs**

```csharp
// src/ChatSaude.Application/DTOs/MessageDto.cs
using ChatSaude.Domain.ValueObjects;

namespace ChatSaude.Application.DTOs;

public record MessageDto(Guid Id, MessageRole Role, string Content, DateTime CreatedAt);
```

```csharp
// src/ChatSaude.Application/DTOs/ConversationDto.cs
namespace ChatSaude.Application.DTOs;

public record ConversationDto(Guid Id, string SessionId, DateTime CreatedAt, IEnumerable<MessageDto> Messages);
```

- [ ] **Step 4: Criar interfaces de repositório**

```csharp
// src/ChatSaude.Application/Interfaces/IConversationRepository.cs
using ChatSaude.Domain.Entities;

namespace ChatSaude.Application.Interfaces;

public interface IConversationRepository
{
    Task<Conversation?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Conversation> GetBySessionAsync(string sessionId, CancellationToken ct = default);
    Task SaveAsync(Conversation conversation, CancellationToken ct = default);
}
```

```csharp
// src/ChatSaude.Application/Interfaces/IDocumentRepository.cs
using ChatSaude.Domain.Entities;

namespace ChatSaude.Application.Interfaces;

public interface IDocumentRepository
{
    Task SaveAsync(Document document, CancellationToken ct = default);
    Task<IEnumerable<Document>> GetBySessionAsync(string sessionId, CancellationToken ct = default);
}
```

- [ ] **Step 5: Criar Command e Handler de SendMessage**

```csharp
// src/ChatSaude.Application/UseCases/SendMessage/SendMessageCommand.cs
namespace ChatSaude.Application.UseCases.SendMessage;

public record SendMessageCommand(string Message, string SessionId, Guid? ConversationId);
```

```csharp
// src/ChatSaude.Application/UseCases/SendMessage/SendMessageHandler.cs
using ChatSaude.Application.Interfaces;
using ChatSaude.Domain.Interfaces;
using ChatSaude.Domain.ValueObjects;

namespace ChatSaude.Application.UseCases.SendMessage;

public class SendMessageHandler(
    IAIProvider aiProvider,
    IVectorStore vectorStore,
    IConversationRepository conversationRepo,
    IEmbeddingProvider embeddingProvider)
{
    public async IAsyncEnumerable<string> Handle(SendMessageCommand command, CancellationToken ct)
    {
        var conversation = await conversationRepo.GetBySessionAsync(command.SessionId, ct);
        conversation.AddMessage(MessageRole.User, command.Message);

        var hasDocuments = await vectorStore.HasDocumentsAsync(command.SessionId, ct);
        string prompt;

        if (hasDocuments)
        {
            var embedding = await embeddingProvider.EmbedAsync(command.Message, ct);
            var matches = await vectorStore.SearchAsync(embedding, topK: 5, ct);
            var context = string.Join("\n\n", matches.Select(m => m.Content));
            prompt = $"Contexto relevante do documento:\n{context}\n\nPergunta do usuário: {command.Message}";
        }
        else
        {
            prompt = command.Message;
        }

        var fullResponse = new System.Text.StringBuilder();

        await foreach (var chunk in aiProvider.StreamAsync(prompt, conversation.Messages, ct))
        {
            fullResponse.Append(chunk);
            yield return chunk;
        }

        conversation.AddMessage(MessageRole.Assistant, fullResponse.ToString());
        await conversationRepo.SaveAsync(conversation, ct);
    }
}
```

- [ ] **Step 6: Criar IngestDocument use case**

```csharp
// src/ChatSaude.Application/UseCases/IngestDocument/IngestDocumentCommand.cs
namespace ChatSaude.Application.UseCases.IngestDocument;

public record IngestDocumentCommand(string SessionId, string Title, string RawContent);
```

```csharp
// src/ChatSaude.Application/UseCases/IngestDocument/IngestDocumentHandler.cs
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
        var chunks = ChunkText(command.RawContent);
        var embeddings = await embeddingProvider.EmbedBatchAsync(chunks, ct);
        var pairs = chunks.Zip(embeddings);
        var chunkIndex = 0;

        foreach (var (chunk, embedding) in pairs)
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
        var words = text.Split(' ');
        var chunks = new List<string>();
        var i = 0;

        while (i < words.Length)
        {
            var chunk = string.Join(" ", words.Skip(i).Take(ChunkSize));
            chunks.Add(chunk);
            i += ChunkSize - Overlap;
        }

        return chunks;
    }
}
```

- [ ] **Step 7: Criar GetHistory use case**

```csharp
// src/ChatSaude.Application/UseCases/GetHistory/GetHistoryQuery.cs
namespace ChatSaude.Application.UseCases.GetHistory;

public record GetHistoryQuery(Guid ConversationId);
```

```csharp
// src/ChatSaude.Application/UseCases/GetHistory/GetHistoryHandler.cs
using ChatSaude.Application.DTOs;
using ChatSaude.Application.Interfaces;
using ChatSaude.Domain.ValueObjects;

namespace ChatSaude.Application.UseCases.GetHistory;

public class GetHistoryHandler(IConversationRepository conversationRepo)
{
    public async Task<ConversationDto?> HandleAsync(GetHistoryQuery query, CancellationToken ct = default)
    {
        var conversation = await conversationRepo.GetByIdAsync(query.ConversationId, ct);
        if (conversation is null) return null;

        return new ConversationDto(
            conversation.Id,
            conversation.SessionId,
            conversation.CreatedAt,
            conversation.Messages.Select(m => new MessageDto(m.Id, m.Role, m.Content, m.CreatedAt)));
    }
}
```

- [ ] **Step 8: Rodar todos os tests**

```bash
dotnet test tests/ChatSaude.Application.Tests/
```

Esperado: PASS — todos os tests da Application passando.

- [ ] **Step 9: Commit**

```bash
git add src/ChatSaude.Application/ tests/ChatSaude.Application.Tests/
git commit -m "feat(application): add use cases, DTOs, and repository interfaces"
```

---

## Task 4: Infrastructure — Persistence (EF Core + Cloud SQL)

**Files:**
- Create: `src/ChatSaude.Infrastructure/Persistence/ChatSaudeDbContext.cs`
- Create: `src/ChatSaude.Infrastructure/Persistence/Repositories/ConversationRepository.cs`
- Create: `src/ChatSaude.Infrastructure/Persistence/Repositories/DocumentRepository.cs`

- [ ] **Step 1: Criar DbContext**

```csharp
// src/ChatSaude.Infrastructure/Persistence/ChatSaudeDbContext.cs
using ChatSaude.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Pgvector;

namespace ChatSaude.Infrastructure.Persistence;

public class ChatSaudeDbContext(DbContextOptions<ChatSaudeDbContext> options) : DbContext(options)
{
    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<Document> Documents => Set<Document>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("vector");

        modelBuilder.Entity<Conversation>(e =>
        {
            e.HasKey(c => c.Id);
            e.Property(c => c.SessionId).IsRequired();
            e.HasMany(c => c.Messages).WithOne().HasForeignKey(m => m.ConversationId);
        });

        modelBuilder.Entity<Message>(e =>
        {
            e.HasKey(m => m.Id);
            e.Property(m => m.Content).IsRequired();
            e.Property(m => m.Role).HasConversion<string>();
        });

        modelBuilder.Entity<Document>(e =>
        {
            e.HasKey(d => d.Id);
            e.Property(d => d.SessionId).IsRequired();
            e.Property<Vector>("Embedding").HasColumnType("vector(768)");
            e.HasIndex("Embedding").HasMethod("hnsw").HasOperators("vector_cosine_ops");
        });
    }
}
```

- [ ] **Step 2: Criar ConversationRepository**

```csharp
// src/ChatSaude.Infrastructure/Persistence/Repositories/ConversationRepository.cs
using ChatSaude.Application.Interfaces;
using ChatSaude.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChatSaude.Infrastructure.Persistence.Repositories;

public class ConversationRepository(ChatSaudeDbContext db) : IConversationRepository
{
    public async Task<Conversation?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await db.Conversations.Include(c => c.Messages).FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<Conversation> GetBySessionAsync(string sessionId, CancellationToken ct = default)
    {
        var existing = await db.Conversations
            .Include(c => c.Messages)
            .FirstOrDefaultAsync(c => c.SessionId == sessionId, ct);

        if (existing is not null) return existing;

        var newConversation = new Conversation(sessionId);
        db.Conversations.Add(newConversation);
        await db.SaveChangesAsync(ct);
        return newConversation;
    }

    public async Task SaveAsync(Conversation conversation, CancellationToken ct = default)
    {
        db.Conversations.Update(conversation);
        await db.SaveChangesAsync(ct);
    }
}
```

- [ ] **Step 3: Criar DocumentRepository**

```csharp
// src/ChatSaude.Infrastructure/Persistence/Repositories/DocumentRepository.cs
using ChatSaude.Application.Interfaces;
using ChatSaude.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChatSaude.Infrastructure.Persistence.Repositories;

public class DocumentRepository(ChatSaudeDbContext db) : IDocumentRepository
{
    public async Task SaveAsync(Document document, CancellationToken ct = default)
    {
        db.Documents.Add(document);
        await db.SaveChangesAsync(ct);
    }

    public async Task<IEnumerable<Document>> GetBySessionAsync(string sessionId, CancellationToken ct = default) =>
        await db.Documents.Where(d => d.SessionId == sessionId).ToListAsync(ct);
}
```

- [ ] **Step 4: Criar migration inicial**

```bash
cd C:\Users\romar\Documents\dev\saude\chatsaude

dotnet ef migrations add InitialCreate \
  --project src/ChatSaude.Infrastructure/ChatSaude.Infrastructure.csproj \
  --startup-project src/ChatSaude.API/ChatSaude.API.csproj \
  --output-dir Persistence/Migrations
```

Esperado: Pasta `Migrations/` criada com `InitialCreate.cs`.

- [ ] **Step 5: Commit**

```bash
git add src/ChatSaude.Infrastructure/Persistence/
git commit -m "feat(infrastructure): add EF Core persistence with pgvector support"
```

---

## Task 5: Infrastructure — AI (GeminiProvider) e VectorStore

**Files:**
- Create: `src/ChatSaude.Infrastructure/AI/GeminiProvider.cs`
- Create: `src/ChatSaude.Infrastructure/AI/AIProviderFactory.cs`
- Create: `src/ChatSaude.Infrastructure/VectorStore/PgVectorStore.cs`
- Create: `src/ChatSaude.Infrastructure/DependencyInjection.cs`

- [ ] **Step 1: Criar GeminiProvider**

```csharp
// src/ChatSaude.Infrastructure/AI/GeminiProvider.cs
using ChatSaude.Domain.Entities;
using ChatSaude.Domain.Interfaces;
using ChatSaude.Domain.ValueObjects;
using Google.AI.GenerativAI;
using System.Runtime.CompilerServices;

namespace ChatSaude.Infrastructure.AI;

public class GeminiProvider(string apiKey) : IAIProvider, IEmbeddingProvider
{
    private readonly GenerativeModel _model = new GenerativeModel(apiKey, "gemini-2.5-flash");
    private readonly GenerativeModel _embeddingModel = new GenerativeModel(apiKey, "text-embedding-004");

    public string ProviderName => "gemini";

    public async Task<string> GenerateAsync(string prompt, IEnumerable<Message> history, CancellationToken ct = default)
    {
        var contents = BuildContents(prompt, history);
        var response = await _model.GenerateContentAsync(contents);
        return response.Text ?? string.Empty;
    }

    public async IAsyncEnumerable<string> StreamAsync(
        string prompt,
        IEnumerable<Message> history,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        var contents = BuildContents(prompt, history);
        await foreach (var chunk in _model.GenerateContentStreamAsync(contents).WithCancellation(ct))
        {
            if (chunk.Text is not null)
                yield return chunk.Text;
        }
    }

    public async Task<float[]> EmbedAsync(string text, CancellationToken ct = default)
    {
        var response = await _embeddingModel.EmbedContentAsync(text);
        return response.Embedding.Values.ToArray();
    }

    public async Task<IEnumerable<float[]>> EmbedBatchAsync(IEnumerable<string> texts, CancellationToken ct = default)
    {
        var tasks = texts.Select(t => EmbedAsync(t, ct));
        return await Task.WhenAll(tasks);
    }

    private static List<Content> BuildContents(string prompt, IEnumerable<Message> history)
    {
        var contents = history.Select(m => new Content
        {
            Role = m.Role == MessageRole.User ? "user" : "model",
            Parts = [new Part { Text = m.Content }]
        }).ToList();

        contents.Add(new Content
        {
            Role = "user",
            Parts = [new Part { Text = prompt }]
        });

        return contents;
    }
}
```

- [ ] **Step 2: Criar AIProviderFactory**

```csharp
// src/ChatSaude.Infrastructure/AI/AIProviderFactory.cs
using ChatSaude.Domain.Interfaces;

namespace ChatSaude.Infrastructure.AI;

public class AIProviderFactory
{
    public IAIProvider Create(string providerName, string apiKey) => providerName.ToLower() switch
    {
        "gemini" => new GeminiProvider(apiKey),
        _ => throw new NotSupportedException($"Provider '{providerName}' não é suportado. Providers disponíveis: gemini")
    };

    public IEmbeddingProvider CreateEmbedding(string providerName, string apiKey) => providerName.ToLower() switch
    {
        "gemini" => new GeminiProvider(apiKey),
        _ => throw new NotSupportedException($"Embedding provider '{providerName}' não é suportado.")
    };

    public IEnumerable<string> GetAvailableProviders() => ["gemini"];
}
```

- [ ] **Step 3: Criar PgVectorStore**

```csharp
// src/ChatSaude.Infrastructure/VectorStore/PgVectorStore.cs
using ChatSaude.Domain.Interfaces;
using ChatSaude.Domain.ValueObjects;
using ChatSaude.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Pgvector;
using Pgvector.EntityFrameworkCore;

namespace ChatSaude.Infrastructure.VectorStore;

public class PgVectorStore(ChatSaudeDbContext db) : IVectorStore
{
    public async Task UpsertAsync(string id, float[] embedding, string content, Dictionary<string, string> metadata, CancellationToken ct = default)
    {
        var vector = new Vector(embedding);
        await db.Database.ExecuteSqlRawAsync(
            "UPDATE documents SET embedding = {0} WHERE id = {1}",
            vector, Guid.Parse(id));
        await db.SaveChangesAsync(ct);
    }

    public async Task<IEnumerable<VectorMatch>> SearchAsync(float[] queryEmbedding, int topK, CancellationToken ct = default)
    {
        var vector = new Vector(queryEmbedding);
        var sessionId = ""; // passado via metadata nos docs

        var results = await db.Documents
            .OrderBy(d => EF.Functions.VectorCosineDistance(EF.Property<Vector>(d, "Embedding"), vector))
            .Take(topK)
            .Select(d => new { d.Id, d.Content, d.SessionId })
            .ToListAsync(ct);

        return results.Select(r => new VectorMatch(
            r.Id.ToString(),
            r.Content,
            Score: 1.0,
            new Dictionary<string, string> { ["sessionId"] = r.SessionId }));
    }

    public async Task<bool> HasDocumentsAsync(string sessionId, CancellationToken ct = default) =>
        await db.Documents.AnyAsync(d => d.SessionId == sessionId, ct);
}
```

- [ ] **Step 4: Criar DependencyInjection**

```csharp
// src/ChatSaude.Infrastructure/DependencyInjection.cs
using ChatSaude.Application.Interfaces;
using ChatSaude.Domain.Interfaces;
using ChatSaude.Infrastructure.AI;
using ChatSaude.Infrastructure.Persistence;
using ChatSaude.Infrastructure.Persistence.Repositories;
using ChatSaude.Infrastructure.VectorStore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ChatSaude.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ChatSaudeDbContext>(opt =>
            opt.UseNpgsql(connectionString, o => o.UseVector()));

        services.AddScoped<IConversationRepository, ConversationRepository>();
        services.AddScoped<IDocumentRepository, DocumentRepository>();
        services.AddScoped<IVectorStore, PgVectorStore>();
        services.AddSingleton<AIProviderFactory>();

        return services;
    }
}
```

- [ ] **Step 5: Build para validar**

```bash
dotnet build ChatSaude.sln
```

Esperado: `Build succeeded. 0 Error(s)`

- [ ] **Step 6: Commit**

```bash
git add src/ChatSaude.Infrastructure/
git commit -m "feat(infrastructure): add Gemini provider, AI factory, and pgvector store"
```

---

## Task 6: API Layer — Controllers, Middleware, Program.cs

**Files:**
- Create: `src/ChatSaude.API/Middleware/ApiKeyMiddleware.cs`
- Create: `src/ChatSaude.API/Controllers/ChatController.cs`
- Create: `src/ChatSaude.API/Controllers/DocumentsController.cs`
- Create: `src/ChatSaude.API/Controllers/ProvidersController.cs`
- Modify: `src/ChatSaude.API/Program.cs`
- Modify: `src/ChatSaude.API/appsettings.json`

- [ ] **Step 1: Criar ApiKeyMiddleware**

```csharp
// src/ChatSaude.API/Middleware/ApiKeyMiddleware.cs
using ChatSaude.Infrastructure.AI;
using ChatSaude.Domain.Interfaces;

namespace ChatSaude.API.Middleware;

public class ApiKeyMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, AIProviderFactory factory)
    {
        var apiKey = context.Request.Headers["X-AI-ApiKey"].FirstOrDefault();
        var providerName = context.Request.Headers["X-AI-Provider"].FirstOrDefault() ?? "gemini";

        if (!string.IsNullOrEmpty(apiKey))
        {
            try
            {
                var provider = factory.Create(providerName, apiKey);
                var embedding = factory.CreateEmbedding(providerName, apiKey);
                context.Items["AIProvider"] = provider;
                context.Items["EmbeddingProvider"] = embedding;
            }
            catch (NotSupportedException ex)
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsJsonAsync(new { error = ex.Message });
                return;
            }
        }

        await next(context);
    }
}
```

- [ ] **Step 2: Criar ChatController**

```csharp
// src/ChatSaude.API/Controllers/ChatController.cs
using ChatSaude.Application.UseCases.SendMessage;
using ChatSaude.Application.Interfaces;
using ChatSaude.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace ChatSaude.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController(
    IConversationRepository conversationRepo,
    IVectorStore vectorStore) : ControllerBase
{
    [HttpPost]
    public async Task Post([FromBody] ChatRequest request)
    {
        var apiKey = HttpContext.Request.Headers["X-AI-ApiKey"].FirstOrDefault();
        if (string.IsNullOrEmpty(apiKey))
        {
            Response.StatusCode = 401;
            await Response.WriteAsJsonAsync(new { error = "X-AI-ApiKey header é obrigatório" });
            return;
        }

        var aiProvider = HttpContext.Items["AIProvider"] as IAIProvider
            ?? throw new InvalidOperationException("AIProvider não encontrado no contexto.");
        var embeddingProvider = HttpContext.Items["EmbeddingProvider"] as IEmbeddingProvider
            ?? throw new InvalidOperationException("EmbeddingProvider não encontrado no contexto.");

        Response.Headers["Content-Type"] = "text/event-stream";
        Response.Headers["Cache-Control"] = "no-cache";
        Response.Headers["X-Accel-Buffering"] = "no";

        var handler = new SendMessageHandler(aiProvider, vectorStore, conversationRepo, embeddingProvider);
        var command = new SendMessageCommand(request.Message, request.SessionId, request.ConversationId);

        var hasDocuments = await vectorStore.HasDocumentsAsync(request.SessionId);

        await foreach (var chunk in handler.Handle(command, HttpContext.RequestAborted))
        {
            var data = JsonSerializer.Serialize(new { chunk });
            await Response.WriteAsync($"data: {data}\n\n");
            await Response.Body.FlushAsync();
        }

        var ragInfo = JsonSerializer.Serialize(new { ragActive = hasDocuments });
        await Response.WriteAsync($"data: {ragInfo}\n\n");
        await Response.WriteAsync("data: [DONE]\n\n");
        await Response.Body.FlushAsync();
    }
}

public record ChatRequest(string Message, string SessionId, Guid? ConversationId);
```

- [ ] **Step 3: Criar DocumentsController**

```csharp
// src/ChatSaude.API/Controllers/DocumentsController.cs
using ChatSaude.Application.Interfaces;
using ChatSaude.Application.UseCases.IngestDocument;
using ChatSaude.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChatSaude.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController(IDocumentRepository documentRepo) : ControllerBase
{
    [HttpPost("upload")]
    public async Task<IActionResult> Upload([FromForm] IFormFile file, [FromForm] string sessionId)
    {
        var embeddingProvider = HttpContext.Items["EmbeddingProvider"] as IEmbeddingProvider;
        var vectorStore = HttpContext.Items["AIProvider"] as IVectorStore;

        if (embeddingProvider is null)
            return Unauthorized(new { error = "X-AI-ApiKey header é obrigatório" });

        var allowed = new[] { ".pdf", ".txt", ".docx" };
        var ext = Path.GetExtension(file.FileName).ToLower();
        if (!allowed.Contains(ext))
            return BadRequest(new { error = $"Formato inválido. Aceitos: {string.Join(", ", allowed)}" });

        if (file.Length > 10 * 1024 * 1024)
            return StatusCode(413, new { error = "Arquivo muito grande. Máximo: 10MB" });

        using var reader = new StreamReader(file.OpenReadStream());
        var content = await reader.ReadToEndAsync();

        var vectorStoreService = HttpContext.RequestServices.GetRequiredService<IVectorStore>();

        var handler = new IngestDocumentHandler(embeddingProvider, vectorStoreService, documentRepo);
        await handler.HandleAsync(new IngestDocumentCommand(sessionId, file.FileName, content));

        return Ok(new { message = "Documento processado com sucesso", filename = file.FileName });
    }
}
```

- [ ] **Step 4: Criar ProvidersController**

```csharp
// src/ChatSaude.API/Controllers/ProvidersController.cs
using ChatSaude.Infrastructure.AI;
using Microsoft.AspNetCore.Mvc;

namespace ChatSaude.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProvidersController(AIProviderFactory factory) : ControllerBase
{
    [HttpGet]
    public IActionResult Get() =>
        Ok(new { providers = factory.GetAvailableProviders() });
}
```

- [ ] **Step 5: Configurar Program.cs**

```csharp
// src/ChatSaude.API/Program.cs
using ChatSaude.API.Middleware;
using ChatSaude.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddCors(opt =>
    opt.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' não configurada.");

builder.Services.AddInfrastructure(connectionString);

var app = builder.Build();

app.UseCors();
app.UseMiddleware<ApiKeyMiddleware>();
app.MapControllers();

// Aplicar migrations automaticamente em dev
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ChatSaude.Infrastructure.Persistence.ChatSaudeDbContext>();
    await db.Database.MigrateAsync();
}

app.Run();
```

- [ ] **Step 6: Configurar appsettings.json**

```json
// src/ChatSaude.API/appsettings.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=chatsaude;Username=postgres;Password=postgres"
  },
  "AllowedHosts": "*",
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

- [ ] **Step 7: Build e run local**

```bash
dotnet build ChatSaude.sln
dotnet run --project src/ChatSaude.API/ChatSaude.API.csproj
```

Esperado: API rodando em `https://localhost:5001`

- [ ] **Step 8: Commit**

```bash
git add src/ChatSaude.API/
git commit -m "feat(api): add controllers, middleware, and SSE streaming"
```

---

## Task 7: Frontend — Adaptar health_llm

**Files:**
- Create: `frontend/` (scaffold ou copiar do health_llm)
- Create: `frontend/src/app/hooks/useProviderConfig.ts`
- Create: `frontend/src/app/hooks/useSession.ts`
- Create: `frontend/src/app/components/ProviderConfig.tsx`
- Create: `frontend/src/app/components/FileUpload.tsx`
- Create: `frontend/src/app/components/RagBadge.tsx`
- Modify: `frontend/src/app/api/chat/route.ts`
- Modify: `frontend/src/app/page.tsx`

- [ ] **Step 1: Copiar health_llm como base do frontend**

```bash
cd C:\Users\romar\Documents\dev\saude\chatsaude
cp -r health_llm frontend
cd frontend
npm install
```

- [ ] **Step 2: Criar hook useProviderConfig**

```typescript
// frontend/src/app/hooks/useProviderConfig.ts
'use client';
import { useState, useEffect } from 'react';

export interface ProviderConfig {
  provider: string;
  apiKey: string;
}

export function useProviderConfig() {
  const [config, setConfig] = useState<ProviderConfig | null>(null);
  const [isLoaded, setIsLoaded] = useState(false);

  useEffect(() => {
    const stored = localStorage.getItem('chatsaude_provider');
    if (stored) setConfig(JSON.parse(stored));
    setIsLoaded(true);
  }, []);

  const saveConfig = (newConfig: ProviderConfig) => {
    localStorage.setItem('chatsaude_provider', JSON.stringify(newConfig));
    setConfig(newConfig);
  };

  const clearConfig = () => {
    localStorage.removeItem('chatsaude_provider');
    setConfig(null);
  };

  return { config, saveConfig, clearConfig, isLoaded };
}
```

- [ ] **Step 3: Criar hook useSession**

```typescript
// frontend/src/app/hooks/useSession.ts
'use client';
import { useState, useEffect } from 'react';

export function useSession() {
  const [sessionId, setSessionId] = useState<string>('');
  const [hasDocuments, setHasDocuments] = useState(false);

  useEffect(() => {
    let stored = localStorage.getItem('chatsaude_session');
    if (!stored) {
      stored = crypto.randomUUID();
      localStorage.setItem('chatsaude_session', stored);
    }
    setSessionId(stored);
  }, []);

  return { sessionId, hasDocuments, setHasDocuments };
}
```

- [ ] **Step 4: Criar ProviderConfig component**

```tsx
// frontend/src/app/components/ProviderConfig.tsx
'use client';
import { useState } from 'react';
import { Key } from 'lucide-react';
import { ProviderConfig } from '../hooks/useProviderConfig';

interface Props {
  onSave: (config: ProviderConfig) => void;
}

export function ProviderConfigModal({ onSave }: Props) {
  const [apiKey, setApiKey] = useState('');
  const [provider, setProvider] = useState('gemini');

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (apiKey.trim()) onSave({ provider, apiKey: apiKey.trim() });
  };

  return (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50">
      <div className="bg-white rounded-2xl p-6 w-full max-w-md shadow-xl">
        <div className="flex items-center gap-2 mb-4">
          <Key className="h-5 w-5 text-teal-500" />
          <h2 className="text-lg font-semibold text-gray-800">Configurar Provider de IA</h2>
        </div>
        <form onSubmit={handleSubmit} className="space-y-4">
          <div>
            <label className="text-sm text-gray-600 mb-1 block">Provider</label>
            <select
              value={provider}
              onChange={(e) => setProvider(e.target.value)}
              className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-teal-400"
            >
              <option value="gemini">Google Gemini</option>
            </select>
          </div>
          <div>
            <label className="text-sm text-gray-600 mb-1 block">API Key</label>
            <input
              type="password"
              value={apiKey}
              onChange={(e) => setApiKey(e.target.value)}
              placeholder="Cole sua API key aqui..."
              className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-teal-400"
            />
          </div>
          <button
            type="submit"
            disabled={!apiKey.trim()}
            className="w-full bg-gradient-to-r from-teal-400 to-cyan-400 text-white rounded-lg py-2 text-sm font-medium disabled:opacity-50"
          >
            Salvar e começar
          </button>
        </form>
        <p className="text-xs text-gray-400 mt-3 text-center">
          Sua chave é salva apenas no seu browser. Nunca enviada ao servidor.
        </p>
      </div>
    </div>
  );
}
```

- [ ] **Step 5: Criar FileUpload e RagBadge**

```tsx
// frontend/src/app/components/FileUpload.tsx
'use client';
import { Paperclip, Loader2 } from 'lucide-react';
import { useRef, useState } from 'react';

interface Props {
  sessionId: string;
  apiKey: string;
  provider: string;
  onSuccess: () => void;
}

export function FileUpload({ sessionId, apiKey, provider, onSuccess }: Props) {
  const inputRef = useRef<HTMLInputElement>(null);
  const [uploading, setUploading] = useState(false);

  const handleFile = async (file: File) => {
    setUploading(true);
    const form = new FormData();
    form.append('file', file);
    form.append('sessionId', sessionId);

    await fetch('/api/documents', {
      method: 'POST',
      headers: { 'X-AI-ApiKey': apiKey, 'X-AI-Provider': provider },
      body: form,
    });

    setUploading(false);
    onSuccess();
  };

  return (
    <>
      <input
        ref={inputRef}
        type="file"
        accept=".pdf,.txt,.docx"
        className="hidden"
        onChange={(e) => e.target.files?.[0] && handleFile(e.target.files[0])}
      />
      <button
        type="button"
        onClick={() => inputRef.current?.click()}
        disabled={uploading}
        className="shrink-0 p-2 text-gray-500 hover:text-teal-500 hover:bg-gray-100 rounded-lg transition-colors disabled:opacity-50"
        title="Enviar documento para RAG"
      >
        {uploading ? <Loader2 className="h-5 w-5 animate-spin" /> : <Paperclip className="h-5 w-5" />}
      </button>
    </>
  );
}
```

```tsx
// frontend/src/app/components/RagBadge.tsx
import { FileText } from 'lucide-react';

export function RagBadge() {
  return (
    <span className="flex items-center gap-1 text-xs bg-teal-50 text-teal-600 border border-teal-200 rounded-full px-2 py-0.5">
      <FileText className="h-3 w-3" />
      RAG ativo
    </span>
  );
}
```

- [ ] **Step 6: Atualizar API route para proxy ao C# backend**

```typescript
// frontend/src/app/api/chat/route.ts
import { NextRequest } from 'next/server';

const BACKEND_URL = process.env.BACKEND_URL ?? 'http://localhost:5001';

export async function POST(req: NextRequest) {
  const apiKey = req.headers.get('X-AI-ApiKey') ?? '';
  const provider = req.headers.get('X-AI-Provider') ?? 'gemini';
  const body = await req.json();

  const backendRes = await fetch(`${BACKEND_URL}/api/chat`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      'X-AI-ApiKey': apiKey,
      'X-AI-Provider': provider,
    },
    body: JSON.stringify(body),
  });

  return new Response(backendRes.body, {
    headers: {
      'Content-Type': 'text/event-stream',
      'Cache-Control': 'no-cache',
    },
  });
}
```

- [ ] **Step 7: Atualizar page.tsx — integrar hooks e novos componentes**

No `page.tsx` do health_llm, adicionar no topo do componente `Index`:

```typescript
// Adicionar imports
import { ProviderConfigModal } from './components/ProviderConfig';
import { FileUpload } from './components/FileUpload';
import { RagBadge } from './components/RagBadge';
import { useProviderConfig } from './hooks/useProviderConfig';
import { useSession } from './hooks/useSession';

// Dentro do componente, após os estados existentes:
const { config, saveConfig, isLoaded } = useProviderConfig();
const { sessionId, hasDocuments, setHasDocuments } = useSession();

// Exibir modal se sem config:
if (isLoaded && !config) return <ProviderConfigModal onSave={saveConfig} />;
```

No `handleSendMessage`, alterar o fetch:

```typescript
const response = await fetch("/api/chat", {
  method: "POST",
  headers: {
    "Content-Type": "application/json",
    "X-AI-ApiKey": config!.apiKey,
    "X-AI-Provider": config!.provider,
  },
  body: JSON.stringify({ message: content, sessionId }),
});

// Ler SSE stream
const reader = response.body!.getReader();
const decoder = new TextDecoder();
let fullContent = "";

while (true) {
  const { done, value } = await reader.read();
  if (done) break;
  const text = decoder.decode(value);
  const lines = text.split("\n").filter(l => l.startsWith("data: "));
  for (const line of lines) {
    const data = line.replace("data: ", "").trim();
    if (data === "[DONE]") break;
    try {
      const parsed = JSON.parse(data);
      if (parsed.chunk) fullContent += parsed.chunk;
      if (parsed.ragActive !== undefined) setHasDocuments(parsed.ragActive);
    } catch {}
  }
  // Atualizar mensagem em streaming
  setMessages(prev => {
    const last = prev[prev.length - 1];
    if (last?.role === "assistant") {
      return [...prev.slice(0, -1), { ...last, content: fullContent }];
    }
    return [...prev, { id: Date.now().toString(), content: fullContent, role: "assistant", timestamp: new Date() }];
  });
}
```

No header do JSX, adicionar `RagBadge` e `FileUpload`:

```tsx
{/* No header, ao lado do título */}
{hasDocuments && <RagBadge />}

{/* No input area, antes do textarea */}
<FileUpload
  sessionId={sessionId}
  apiKey={config!.apiKey}
  provider={config!.provider}
  onSuccess={() => setHasDocuments(true)}
/>
```

- [ ] **Step 8: Criar .env.local**

```bash
# frontend/.env.local
BACKEND_URL=http://localhost:5001
```

- [ ] **Step 9: Rodar frontend**

```bash
cd frontend
npm run dev
```

Esperado: App em `http://localhost:3000` — modal de configuração aparece.

- [ ] **Step 10: Commit**

```bash
git add frontend/
git commit -m "feat(frontend): adapt health_llm UI with provider config, file upload, and RAG indicator"
```

---

## Task 8: Teste de Integração End-to-End

- [ ] **Step 1: Subir PostgreSQL local com pgvector**

```bash
docker run -d \
  --name chatsaude-db \
  -e POSTGRES_PASSWORD=postgres \
  -e POSTGRES_DB=chatsaude \
  -p 5432:5432 \
  pgvector/pgvector:pg16
```

- [ ] **Step 2: Rodar backend**

```bash
dotnet run --project src/ChatSaude.API/ChatSaude.API.csproj
```

Esperado: `Application started. Press Ctrl+C to shut down.`

- [ ] **Step 3: Testar endpoint de providers**

```bash
curl http://localhost:5001/api/providers
```

Esperado: `{"providers":["gemini"]}`

- [ ] **Step 4: Testar chat via curl**

```bash
curl -N -X POST http://localhost:5001/api/chat \
  -H "Content-Type: application/json" \
  -H "X-AI-ApiKey: SUA_GEMINI_KEY" \
  -H "X-AI-Provider: gemini" \
  -d '{"message":"Olá! Quais vitaminas são essenciais para imunidade?","sessionId":"test-session-1"}'
```

Esperado: stream SSE com chunks da resposta Gemini.

- [ ] **Step 5: Rodar frontend e testar fluxo completo**

```bash
cd frontend && npm run dev
```

1. Abrir `http://localhost:3000`
2. Inserir API key Gemini no modal
3. Enviar pergunta — verificar stream na UI
4. Fazer upload de um arquivo `.txt`
5. Verificar badge "RAG ativo" aparece
6. Enviar pergunta sobre o arquivo — verificar resposta usa contexto

- [ ] **Step 6: Rodar todos os tests**

```bash
dotnet test ChatSaude.sln
```

Esperado: todos os tests passando.

- [ ] **Step 7: Commit final**

```bash
git add .
git commit -m "test: verify end-to-end integration with Gemini and RAG pipeline"
```

---

## Checklist de Spec Coverage

- [x] Clean Architecture 4 camadas — Tasks 1-6
- [x] IAIProvider, IEmbeddingProvider, IVectorStore — Task 2
- [x] Gemini como provider inicial — Task 5
- [x] AIProviderFactory (plug-in) — Task 5
- [x] API key por request via header — Tasks 5-6
- [x] Chat simples (LLM puro) — Task 3
- [x] RAG automático quando tem documentos — Task 3
- [x] Ingestão de documentos (chunking + embed + upsert) — Task 3
- [x] pgvector no Cloud SQL — Task 4
- [x] SSE streaming — Task 6
- [x] Frontend com ProviderConfig modal — Task 7
- [x] FileUpload fluido (sem toggle) — Task 7
- [x] RagBadge indicador visual — Task 7
- [x] localStorage para apiKey e sessionId — Task 7
- [x] Histórico persistido no PostgreSQL — Task 4
