using ChatSaude.Domain.Entities;

namespace ChatSaude.Domain.Interfaces;

public interface IAIProvider
{
    string ProviderName { get; }
    Task<string> GenerateAsync(string prompt, IEnumerable<Message> history, CancellationToken ct = default);
    IAsyncEnumerable<string> StreamAsync(string prompt, IEnumerable<Message> history, CancellationToken ct = default);
}
