using ChatSaude.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChatSaude.Infrastructure.Persistence;

public class ChatSaudeDbContext(DbContextOptions<ChatSaudeDbContext> options) : DbContext(options)
{
    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<Document> Documents => Set<Document>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("vector");

        modelBuilder.Entity<Conversation>(e =>
        {
            e.HasKey(c => c.Id);
            e.Property(c => c.SessionId).IsRequired();
            e.HasMany(c => c.Messages).WithOne().HasForeignKey(m => m.ConversationId);
            e.Navigation(c => c.Messages).HasField("_messages");
        });

        modelBuilder.Entity<Message>(e =>
        {
            e.HasKey(m => m.Id);
            e.Property(m => m.Content).IsRequired();
            e.Property(m => m.Role).HasConversion<string>();
        });

        modelBuilder.Entity<Document>(e =>
        {
            e.HasKey(d => d.Id);
            e.Property(d => d.SessionId).IsRequired();
            e.Property(d => d.Title).IsRequired();
            e.Property(d => d.Content).IsRequired();
        });
    }
}
