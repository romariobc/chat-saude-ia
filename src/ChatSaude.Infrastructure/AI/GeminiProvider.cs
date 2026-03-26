using ChatSaude.Domain.Interfaces;
using ChatSaude.Domain.ValueObjects;
using Mscc.GenerativeAI;
using Mscc.GenerativeAI.Types;
using System.Runtime.CompilerServices;
using DomainMessage = ChatSaude.Domain.Entities.Message;

namespace ChatSaude.Infrastructure.AI;

public class GeminiProvider : IAIProvider, IEmbeddingProvider
{
    private readonly string _apiKey;
    private const string ChatModel = "gemini-2.0-flash";
    private const string EmbeddingModel = "text-embedding-004";

    public GeminiProvider(string apiKey)
    {
        _apiKey = apiKey;
    }

    public string ProviderName => "gemini";

    public async Task<string> GenerateAsync(string prompt, IEnumerable<DomainMessage> history, CancellationToken ct = default)
    {
        var genAI = new GoogleAI(_apiKey);
        var model = genAI.GenerativeModel(ChatModel);
        var contents = BuildContents(history, prompt);
        var request = new GenerateContentRequest { Contents = contents };
        var response = await model.GenerateContent(request, cancellationToken: ct);
        return response.Text ?? string.Empty;
    }

    public async IAsyncEnumerable<string> StreamAsync(
        string prompt,
        IEnumerable<DomainMessage> history,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        var genAI = new GoogleAI(_apiKey);
        var model = genAI.GenerativeModel(ChatModel);
        var contents = BuildContents(history, prompt);
        var request = new GenerateContentRequest { Contents = contents };

        await foreach (var chunk in model.GenerateContentStream(request, cancellationToken: ct).WithCancellation(ct))
        {
            if (chunk?.Text is not null)
                yield return chunk.Text;
        }
    }

    public async Task<float[]> EmbedAsync(string text, CancellationToken ct = default)
    {
        var genAI = new GoogleAI(_apiKey);
        var model = genAI.GenerativeModel(EmbeddingModel);
        var response = await model.EmbedContent(text, cancellationToken: ct);
        return response.Embedding?.Values?.ToArray() ?? [];
    }

    public async Task<IEnumerable<float[]>> EmbedBatchAsync(IEnumerable<string> texts, CancellationToken ct = default)
    {
        var tasks = texts.Select(t => EmbedAsync(t, ct));
        return await Task.WhenAll(tasks);
    }

    private static List<Content> BuildContents(IEnumerable<DomainMessage> history, string? userPrompt = null)
    {
        var contents = history.Select(m => new Content
        {
            Role = m.Role == MessageRole.User ? "user" : "model",
            Parts = [new Part { Text = m.Content }]
        }).ToList();

        if (userPrompt is not null)
        {
            contents.Add(new Content
            {
                Role = "user",
                Parts = [new Part { Text = userPrompt }]
            });
        }

        return contents;
    }
}
