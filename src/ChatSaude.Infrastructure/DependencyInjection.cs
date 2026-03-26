using ChatSaude.Application.Interfaces;
using ChatSaude.Domain.Interfaces;
using ChatSaude.Infrastructure.AI;
using ChatSaude.Infrastructure.Persistence;
using ChatSaude.Infrastructure.Persistence.Repositories;
using ChatSaude.Infrastructure.VectorStore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ChatSaude.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ChatSaudeDbContext>(opt =>
            opt.UseNpgsql(connectionString));

        services.AddScoped<IConversationRepository, ConversationRepository>();
        services.AddScoped<IDocumentRepository, DocumentRepository>();
        services.AddScoped<IVectorStore, PgVectorStore>();
        services.AddSingleton<AIProviderFactory>();

        return services;
    }
}
