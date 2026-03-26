using ChatSaude.Infrastructure.AI;
using Microsoft.AspNetCore.Mvc;

namespace ChatSaude.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProvidersController(AIProviderFactory factory) : ControllerBase
{
    [HttpGet]
    public IActionResult Get() =>
        Ok(new { providers = factory.GetAvailableProviders() });
}
