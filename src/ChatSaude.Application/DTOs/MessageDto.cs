using ChatSaude.Domain.ValueObjects;

namespace ChatSaude.Application.DTOs;

public record MessageDto(Guid Id, MessageRole Role, string Content, DateTime CreatedAt);
