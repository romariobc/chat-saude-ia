namespace ChatSaude.Application.UseCases.SendMessage;

public record SendMessageCommand(string Message, string SessionId, Guid? ConversationId);
