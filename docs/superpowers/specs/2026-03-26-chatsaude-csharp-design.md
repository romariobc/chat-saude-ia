# ChatSaude — C# Clean Architecture Design Spec

**Data:** 2026-03-26
**Contexto:** Projeto final de curso de IA Generativa
**Baseado em:** health_llm (Next.js + Gemini)
**Stack:** ASP.NET Core Web API + Next.js + GCP Cloud SQL (pgvector)

---

## Objetivo

Construir um assistente de saúde conversacional que demonstre progressivamente três abordagens de IA generativa:

1. **LLM puro** — prompt direto ao modelo
2. **RAG** — retrieval-augmented generation com documentos do usuário
3. **Provider swap** — troca de provider de IA sem alterar Application ou Domain

O sistema é agnóstico a provider: usuários configuram sua própria API key no browser (localStorage). A chave nunca é persistida no servidor.

---

## Arquitetura

### Padrão: Clean Architecture — 4 Camadas

```
ChatSaude.Domain          → Entities, interfaces puras (sem deps externas)
ChatSaude.Application     → Use Cases, Commands, Queries, DTOs
ChatSaude.Infrastructure  → Implementações: Gemini, EF Core, pgvector, GCP
ChatSaude.API             → Controllers, Middleware, DI, Program.cs
frontend/                 → Next.js (UI baseada no health_llm)
```

**Regra de dependência:** Domain ← Application ← Infrastructure ← API

---

## Estrutura de Pastas

```
chatsaude/
├── health_llm/                          ← referência original (não modificar)
├── ChatSaude.sln
├── src/
│   ├── ChatSaude.Domain/
│   │   ├── Entities/
│   │   │   ├── Conversation.cs
│   │   │   ├── Message.cs
│   │   │   └── Document.cs
│   │   ├── Interfaces/
│   │   │   ├── IAIProvider.cs
│   │   │   ├── IEmbeddingProvider.cs
│   │   │   └── IVectorStore.cs
│   │   └── ValueObjects/
│   │       ├── MessageRole.cs           (user | assistant)
│   │       └── VectorMatch.cs
│   │
│   ├── ChatSaude.Application/
│   │   ├── UseCases/
│   │   │   ├── SendMessage/
│   │   │   │   ├── SendMessageCommand.cs
│   │   │   │   └── SendMessageHandler.cs
│   │   │   ├── SendMessageWithRag/
│   │   │   │   ├── SendMessageWithRagCommand.cs
│   │   │   │   └── SendMessageWithRagHandler.cs
│   │   │   ├── IngestDocument/
│   │   │   │   ├── IngestDocumentCommand.cs
│   │   │   │   └── IngestDocumentHandler.cs
│   │   │   └── GetHistory/
│   │   │       ├── GetHistoryQuery.cs
│   │   │       └── GetHistoryHandler.cs
│   │   ├── DTOs/
│   │   │   ├── MessageDto.cs
│   │   │   ├── ConversationDto.cs
│   │   │   └── DocumentDto.cs
│   │   └── Interfaces/
│   │       ├── IConversationRepository.cs
│   │       └── IDocumentRepository.cs
│   │
│   ├── ChatSaude.Infrastructure/
│   │   ├── AI/
│   │   │   ├── GeminiProvider.cs        ← IAIProvider + IEmbeddingProvider
│   │   │   └── AIProviderFactory.cs     ← resolve provider por nome + apiKey
│   │   ├── VectorStore/
│   │   │   └── PgVectorStore.cs         ← IVectorStore via pgvector
│   │   ├── Persistence/
│   │   │   ├── ChatSaudeDbContext.cs
│   │   │   ├── Migrations/
│   │   │   └── Repositories/
│   │   │       ├── ConversationRepository.cs
│   │   │       └── DocumentRepository.cs
│   │   └── DependencyInjection.cs
│   │
│   └── ChatSaude.API/
│       ├── Controllers/
│       │   ├── ChatController.cs
│       │   ├── DocumentsController.cs
│       │   └── ProvidersController.cs
│       ├── Middleware/
│       │   └── ApiKeyMiddleware.cs
│       ├── Program.cs
│       └── appsettings.json
│
├── frontend/
│   ├── src/app/
│   │   ├── page.tsx                     ← UI health_llm (tema teal, mantida)
│   │   ├── components/
│   │   │   ├── ProviderConfig.tsx        ← modal apiKey + provider
│   │   │   ├── FileUpload.tsx            ← drag-and-drop upload
│   │   │   └── RagBadge.tsx             ← indicador "RAG ativo"
│   │   ├── hooks/
│   │   │   ├── useProviderConfig.ts     ← apiKey no localStorage
│   │   │   └── useSession.ts            ← sessionId + docs ativos
│   │   └── api/
│   │       └── chat/route.ts            ← proxy SSE → C# API
│   └── package.json
│
└── docs/
    └── superpowers/
        └── specs/
            └── 2026-03-26-chatsaude-csharp-design.md
```

---

## Domain

### Interfaces

```csharp
// Provedor de LLM — plug-in principal
public interface IAIProvider
{
    string ProviderName { get; }
    Task<string> GenerateAsync(string prompt, IEnumerable<Message> history, CancellationToken ct);
    IAsyncEnumerable<string> StreamAsync(string prompt, IEnumerable<Message> history, CancellationToken ct);
}

// Provedor de Embeddings — para RAG
public interface IEmbeddingProvider
{
    Task<float[]> EmbedAsync(string text, CancellationToken ct);
    Task<IEnumerable<float[]>> EmbedBatchAsync(IEnumerable<string> texts, CancellationToken ct);
}

// Repositório vetorial — plug-in de vector store
public interface IVectorStore
{
    Task UpsertAsync(string id, float[] embedding, string content,
                     Dictionary<string, string> metadata, CancellationToken ct);
    Task<IEnumerable<VectorMatch>> SearchAsync(float[] queryEmbedding, int topK, CancellationToken ct);
    Task<bool> HasDocumentsAsync(string sessionId, CancellationToken ct);
}
```

### Entities

| Entity | Campos principais |
|--------|-----------------|
| `Conversation` | Id, SessionId, CreatedAt, Messages[] |
| `Message` | Id, Role (user\|assistant), Content, CreatedAt, ConversationId |
| `Document` | Id, SessionId, Title, ChunkIndex, EmbeddingId, CreatedAt |

---

## Application — Use Cases

### SendMessageHandler (LLM puro)

```
1. Busca histórico da conversa (IConversationRepository)
2. IAIProvider.StreamAsync(message, history)
3. Salva Message (user + assistant) no repositório
4. Retorna stream SSE
```

### SendMessageWithRagHandler (RAG automático)

```
1. IEmbeddingProvider.EmbedAsync(message)
2. IVectorStore.SearchAsync(embedding, topK: 5)
3. Monta prompt enriquecido: [contexto recuperado] + [pergunta]
4. IAIProvider.StreamAsync(promptEnriquecido, history)
5. Salva conversa
6. Retorna stream SSE
```

### Decisão automática LLM vs RAG (no Handler)

```csharp
var hasDocuments = await _vectorStore.HasDocumentsAsync(request.SessionId, ct);

return hasDocuments
    ? await _ragPipeline.ExecuteAsync(request, ct)
    : await _aiProvider.StreamAsync(request.Message, history, ct);
```

### IngestDocumentHandler

```
1. Recebe arquivo (PDF/TXT/DOCX)
2. Extrai texto
3. Chunking: ~500 tokens por chunk com overlap de 50
4. IEmbeddingProvider.EmbedBatchAsync(chunks)
5. IVectorStore.UpsertAsync(chunk, embedding, { sessionId, title })
6. Salva Document no PostgreSQL
```

---

## Infrastructure

### GeminiProvider

- Implementa `IAIProvider` e `IEmbeddingProvider`
- API key injetada por request (não armazenada no servidor)
- Suporta streaming via SSE
- Modelo LLM: `gemini-2.5-flash`
- Modelo embedding: `text-embedding-004`

### AIProviderFactory

```csharp
// Resolve provider dinamicamente por nome + apiKey do request
public IAIProvider Create(string providerName, string apiKey)
{
    return providerName switch
    {
        "gemini" => new GeminiProvider(apiKey),
        _ => throw new NotSupportedException($"Provider '{providerName}' não suportado.")
    };
}
```

### PgVectorStore

- Extensão `pgvector` no Cloud SQL PostgreSQL
- Busca por similaridade coseno (`<=>` operator)
- Índice HNSW para performance

### Banco de Dados (GCP Cloud SQL PostgreSQL)

```sql
-- Tabelas principais
conversations (id, session_id, created_at)
messages (id, conversation_id, role, content, created_at)
documents (id, session_id, title, chunk_index, content, created_at)

-- Extensão vetorial
CREATE EXTENSION vector;
ALTER TABLE documents ADD COLUMN embedding vector(768);
CREATE INDEX ON documents USING hnsw (embedding vector_cosine_ops);
```

---

## API — Contrato REST

| Método | Rota | Descrição |
|--------|------|-----------|
| `POST` | `/api/chat` | Chat fluido — backend decide LLM puro ou RAG |
| `POST` | `/api/documents/upload` | Upload → chunking → embed → pronto |
| `GET` | `/api/conversations/{id}` | Histórico da conversa |
| `GET` | `/api/providers` | Lista providers disponíveis |

### Headers obrigatórios

```
X-AI-ApiKey: <chave do localStorage>
X-AI-Provider: gemini
```

### Body POST /api/chat

```json
{
  "message": "Quais são os riscos mencionados no documento?",
  "conversationId": "uuid-opcional",
  "sessionId": "uuid"
}
```

### Resposta SSE

```
data: {"chunk": "Com base no documento..."}
data: {"chunk": " os principais riscos são"}
data: {"ragActive": true, "sourcesCount": 3}
data: [DONE]
```

---

## Frontend

### Fluxo de configuração

```
1. App abre → sem apiKey → modal ProviderConfig aparece
2. Usuário insere provider (gemini) + apiKey → localStorage
3. Cada request envia X-AI-ApiKey e X-AI-Provider nos headers
```

### Fluxo de upload (RAG fluido)

```
1. Usuário clica 📎 ou arrasta arquivo no chat
2. Spinner "Processando documento..."
3. Badge "RAG ativo 📄" aparece no header
4. Próximas mensagens usam RAG automaticamente
5. Usuário não precisa alternar modo — é transparente
```

---

## Error Handling

| Cenário | Comportamento |
|---------|--------------|
| API key inválida | 401 — frontend abre modal de reconfiguração |
| Provider fora do ar | SSE envia `{"error": "provider_unavailable", "retryable": true}` |
| Arquivo com formato inválido | 400 com lista de tipos aceitos (PDF, TXT, DOCX) |
| Arquivo muito grande | 413 — limite configurável em `appsettings.json` |
| Sem documentos para RAG | Fallback silencioso para LLM puro |

---

## Estrutura Didática para o Curso

### Módulo 1 — LLM Puro
- `ChatController` → `SendMessageCommand` → `IAIProvider` → `GeminiProvider`
- Demonstra: prompt → LLM → stream de resposta

### Módulo 2 — RAG
- `DocumentsController` → `IngestDocumentHandler` → `IVectorStore`
- `SendMessageHandler` → detecção automática → `SendMessageWithRagHandler`
- Demonstra: embedding → busca vetorial → contexto → LLM

### Módulo 3 — Provider Swap
- Alunos implementam `OpenAIProvider : IAIProvider`
- Registram no DI em `DependencyInjection.cs`
- Domain e Application não são tocados
- Demonstra: Clean Architecture e princípio de inversão de dependência

---

## Decisões Técnicas

| Decisão | Escolha | Razão |
|---------|---------|-------|
| ORM | Entity Framework Core | Ecossistema .NET, migrations, LINQ |
| Mediator | MediatR | Desacopla controllers dos handlers |
| Vector store | pgvector (Cloud SQL) | Sem infra extra, PostgreSQL já usado |
| Streaming | SSE (Server-Sent Events) | Compatível com Next.js route handlers |
| API key | Header por request | Nunca persiste no servidor |
| Chunking | ~500 tokens, overlap 50 | Balance entre contexto e precisão |
