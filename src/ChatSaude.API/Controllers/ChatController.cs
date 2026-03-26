using ChatSaude.Application.Interfaces;
using ChatSaude.Application.UseCases.SendMessage;
using ChatSaude.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace ChatSaude.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController(
    IConversationRepository conversationRepo,
    IVectorStore vectorStore) : ControllerBase
{
    [HttpPost]
    public async Task Post([FromBody] ChatRequest request)
    {
        var apiKey = Request.Headers["X-AI-ApiKey"].FirstOrDefault();
        if (string.IsNullOrEmpty(apiKey))
        {
            Response.StatusCode = 401;
            await Response.WriteAsJsonAsync(new { error = "X-AI-ApiKey header é obrigatório" });
            return;
        }

        var aiProvider = HttpContext.Items["AIProvider"] as IAIProvider;
        var embeddingProvider = HttpContext.Items["EmbeddingProvider"] as IEmbeddingProvider;

        if (aiProvider is null || embeddingProvider is null)
        {
            Response.StatusCode = 401;
            await Response.WriteAsJsonAsync(new { error = "Provider não configurado. Verifique X-AI-ApiKey." });
            return;
        }

        Response.Headers["Content-Type"] = "text/event-stream";
        Response.Headers["Cache-Control"] = "no-cache";
        Response.Headers["X-Accel-Buffering"] = "no";

        var hasDocuments = await vectorStore.HasDocumentsAsync(request.SessionId);
        var handler = new SendMessageHandler(aiProvider, vectorStore, conversationRepo, embeddingProvider);
        var command = new SendMessageCommand(request.Message, request.SessionId, request.ConversationId);

        await foreach (var chunk in handler.Handle(command, HttpContext.RequestAborted))
        {
            var data = JsonSerializer.Serialize(new { chunk });
            await Response.WriteAsync($"data: {data}\n\n");
            await Response.Body.FlushAsync();
        }

        var ragInfo = JsonSerializer.Serialize(new { ragActive = hasDocuments });
        await Response.WriteAsync($"data: {ragInfo}\n\n");
        await Response.WriteAsync("data: [DONE]\n\n");
        await Response.Body.FlushAsync();
    }
}

public record ChatRequest(string Message, string SessionId, Guid? ConversationId);
