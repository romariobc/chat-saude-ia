using ChatSaude.Domain.ValueObjects;

namespace ChatSaude.Domain.Entities;

public class Message
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid ConversationId { get; private set; }
    public MessageRole Role { get; private set; }
    public string Content { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    private Message() { Content = string.Empty; } // EF Core

    public Message(Guid conversationId, MessageRole role, string content)
    {
        ConversationId = conversationId;
        Role = role;
        Content = content;
    }
}
