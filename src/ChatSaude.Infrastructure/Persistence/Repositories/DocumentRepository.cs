using ChatSaude.Application.Interfaces;
using ChatSaude.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChatSaude.Infrastructure.Persistence.Repositories;

public class DocumentRepository(ChatSaudeDbContext db) : IDocumentRepository
{
    public async Task SaveAsync(Document document, CancellationToken ct = default)
    {
        db.Documents.Add(document);
        await db.SaveChangesAsync(ct);
    }

    public async Task<IEnumerable<Document>> GetBySessionAsync(string sessionId, CancellationToken ct = default) =>
        await db.Documents.Where(d => d.SessionId == sessionId).ToListAsync(ct);
}
