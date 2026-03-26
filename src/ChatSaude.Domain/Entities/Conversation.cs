using ChatSaude.Domain.ValueObjects;

namespace ChatSaude.Domain.Entities;

public class Conversation
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string SessionId { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    private readonly List<Message> _messages = [];
    public IReadOnlyList<Message> Messages => _messages.AsReadOnly();

    private Conversation() { SessionId = string.Empty; } // EF Core

    public Conversation(string sessionId)
    {
        SessionId = sessionId;
    }

    public Message AddMessage(MessageRole role, string content)
    {
        var message = new Message(Id, role, content);
        _messages.Add(message);
        return message;
    }
}
