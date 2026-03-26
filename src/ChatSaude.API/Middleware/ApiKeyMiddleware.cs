using ChatSaude.Infrastructure.AI;

namespace ChatSaude.API.Middleware;

public class ApiKeyMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, AIProviderFactory factory)
    {
        var apiKey = context.Request.Headers["X-AI-ApiKey"].FirstOrDefault();
        var providerName = context.Request.Headers["X-AI-Provider"].FirstOrDefault() ?? "gemini";

        if (!string.IsNullOrEmpty(apiKey))
        {
            try
            {
                var provider = factory.Create(providerName, apiKey);
                var embedding = factory.CreateEmbedding(providerName, apiKey);
                context.Items["AIProvider"] = provider;
                context.Items["EmbeddingProvider"] = embedding;
            }
            catch (NotSupportedException ex)
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsJsonAsync(new { error = ex.Message });
                return;
            }
        }

        await next(context);
    }
}
