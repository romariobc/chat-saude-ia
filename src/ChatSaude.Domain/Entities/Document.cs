namespace ChatSaude.Domain.Entities;

public class Document
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string SessionId { get; private set; }
    public string Title { get; private set; }
    public string Content { get; private set; }
    public int ChunkIndex { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    private Document() { SessionId = string.Empty; Title = string.Empty; Content = string.Empty; }

    public Document(string sessionId, string title, string content, int chunkIndex)
    {
        SessionId = sessionId;
        Title = title;
        Content = content;
        ChunkIndex = chunkIndex;
    }
}
