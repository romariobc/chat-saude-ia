namespace ChatSaude.Domain.ValueObjects;

public record VectorMatch(string Id, string Content, double Score, Dictionary<string, string> Metadata);
