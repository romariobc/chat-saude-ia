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
    public async IAsyncEnumerable<string> Handle(SendMessageCommand command, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct)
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
