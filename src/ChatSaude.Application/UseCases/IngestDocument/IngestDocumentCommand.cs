namespace ChatSaude.Application.UseCases.IngestDocument;

public record IngestDocumentCommand(string SessionId, string Title, string RawContent);
