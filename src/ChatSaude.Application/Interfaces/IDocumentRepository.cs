using ChatSaude.Domain.Entities;

namespace ChatSaude.Application.Interfaces;

public interface IDocumentRepository
{
    Task SaveAsync(Document document, CancellationToken ct = default);
    Task<IEnumerable<Document>> GetBySessionAsync(string sessionId, CancellationToken ct = default);
}
