namespace ChatSaude.Application.DTOs;

public record ConversationDto(Guid Id, string SessionId, DateTime CreatedAt, IEnumerable<MessageDto> Messages);
