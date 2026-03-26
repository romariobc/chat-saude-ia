using ChatSaude.Domain.Entities;

namespace ChatSaude.Application.Interfaces;

public interface IConversationRepository
{
    Task<Conversation?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Conversation> GetBySessionAsync(string sessionId, CancellationToken ct = default);
    Task SaveAsync(Conversation conversation, CancellationToken ct = default);
}
