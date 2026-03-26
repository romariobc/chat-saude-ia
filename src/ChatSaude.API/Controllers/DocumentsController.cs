using ChatSaude.Application.Interfaces;
using ChatSaude.Application.UseCases.IngestDocument;
using ChatSaude.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChatSaude.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController(
    IDocumentRepository documentRepo,
    IVectorStore vectorStore) : ControllerBase
{
    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file, [FromForm] string sessionId)
    {
        var embeddingProvider = HttpContext.Items["EmbeddingProvider"] as IEmbeddingProvider;

        if (embeddingProvider is null)
            return Unauthorized(new { error = "X-AI-ApiKey header é obrigatório" });

        var allowed = new[] { ".pdf", ".txt", ".docx" };
        var ext = Path.GetExtension(file.FileName).ToLower();
        if (!allowed.Contains(ext))
            return BadRequest(new { error = $"Formato inválido. Aceitos: {string.Join(", ", allowed)}" });

        if (file.Length > 10 * 1024 * 1024)
            return StatusCode(413, new { error = "Arquivo muito grande. Máximo: 10MB" });

        using var reader = new StreamReader(file.OpenReadStream());
        var content = await reader.ReadToEndAsync();

        var handler = new IngestDocumentHandler(embeddingProvider, vectorStore, documentRepo);
        await handler.HandleAsync(new IngestDocumentCommand(sessionId, file.FileName, content));

        return Ok(new { message = "Documento processado com sucesso", filename = file.FileName });
    }
}
