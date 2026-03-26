using ChatSaude.Domain.Interfaces;

namespace ChatSaude.Infrastructure.AI;

public class AIProviderFactory
{
    public IAIProvider Create(string providerName, string apiKey) => providerName.ToLower() switch
    {
        "gemini" => new GeminiProvider(apiKey),
        _ => throw new NotSupportedException($"Provider '{providerName}' não é suportado. Disponíveis: gemini")
    };

    public IEmbeddingProvider CreateEmbedding(string providerName, string apiKey) => providerName.ToLower() switch
    {
        "gemini" => new GeminiProvider(apiKey),
        _ => throw new NotSupportedException($"Embedding provider '{providerName}' não é suportado.")
    };

    public IEnumerable<string> GetAvailableProviders() => ["gemini"];
}
