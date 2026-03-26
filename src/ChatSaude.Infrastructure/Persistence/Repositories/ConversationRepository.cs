using ChatSaude.Application.Interfaces;
using ChatSaude.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChatSaude.Infrastructure.Persistence.Repositories;

public class ConversationRepository(ChatSaudeDbContext db) : IConversationRepository
{
    public async Task<Conversation?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await db.Conversations
            .Include(c => c.Messages)
            .FirstOrDefaultAsync(c => c.Id == id, ct);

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
