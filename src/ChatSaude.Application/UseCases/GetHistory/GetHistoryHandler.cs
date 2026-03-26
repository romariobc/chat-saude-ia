using ChatSaude.Application.DTOs;
using ChatSaude.Application.Interfaces;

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
