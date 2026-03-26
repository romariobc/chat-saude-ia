# ChatSaude API — Getting Started

## Prerequisites
- .NET 9 SDK
- Docker (for PostgreSQL + pgvector)
- A Gemini API key from https://aistudio.google.com

## 1. Start the Database

```bash
docker run -d \
  --name chatsaude-db \
  -e POSTGRES_PASSWORD=postgres \
  -e POSTGRES_DB=chatsaude \
  -p 5432:5432 \
  pgvector/pgvector:pg16
```

## 2. Run the API

```bash
cd C:\Users\romar\Documents\dev\saude\chatsaude
dotnet run --project src/ChatSaude.API/ChatSaude.API.csproj
```

The API will run on http://localhost:5001 and auto-apply migrations on startup.

## 3. Test the API

```bash
# Check available providers
curl http://localhost:5001/api/providers

# Send a chat message
curl -N -X POST http://localhost:5001/api/chat \
  -H "Content-Type: application/json" \
  -H "X-AI-ApiKey: YOUR_GEMINI_KEY" \
  -H "X-AI-Provider: gemini" \
  -d "{\"message\":\"Quais vitaminas são essenciais para imunidade?\",\"sessionId\":\"test-1\"}"
```

## 4. Run the Frontend

```bash
cd C:\Users\romar\Documents\dev\saude\chatsaude\frontend
npm run dev
```

Open http://localhost:3000, insert your Gemini API key in the modal, and start chatting.

## Architecture (for the course)

This project demonstrates 3 AI approaches:

**Module 1 — LLM Direct:** Send a message → API → GeminiProvider → stream response

**Module 2 — RAG:** Upload a .txt/.pdf file → chunking → embeddings → pgvector → next messages use document context automatically

**Module 3 — Add a new provider:** Implement `IEmbeddingProvider` + `IAIProvider` in Infrastructure, register in `AIProviderFactory.cs` — no changes to Domain or Application needed.
