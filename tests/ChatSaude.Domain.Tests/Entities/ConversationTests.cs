using ChatSaude.Domain.Entities;
using ChatSaude.Domain.ValueObjects;
using FluentAssertions;

namespace ChatSaude.Domain.Tests.Entities;

public class ConversationTests
{
    [Fact]
    public void AddMessage_ShouldAppendToMessages()
    {
        var conversation = new Conversation("session-123");
        conversation.AddMessage(MessageRole.User, "Olá");

        conversation.Messages.Should().HaveCount(1);
        conversation.Messages[0].Content.Should().Be("Olá");
        conversation.Messages[0].Role.Should().Be(MessageRole.User);
    }

    [Fact]
    public void NewConversation_ShouldHaveEmptyMessages()
    {
        var conversation = new Conversation("session-123");

        conversation.Messages.Should().BeEmpty();
        conversation.Id.Should().NotBe(Guid.Empty);
    }
}
