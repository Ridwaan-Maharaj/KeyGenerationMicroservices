using KeyGeneration.Contracts;
using KeyGeneration.Producer.Services;
using Microsoft.AspNetCore.Mvc;

namespace KeyGeneration.Producer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class KeysController : ControllerBase
{
    private readonly IKeyPublisher _publisher;
    private readonly ILogger<KeysController> _logger;

    public KeysController(IKeyPublisher publisher, ILogger<KeysController> logger)
    {
        _publisher = publisher;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> GenerateKey(CancellationToken ct)
    {
        var message = new KeyGeneratedMessage
        {
            Key = Guid.NewGuid().ToString(),
            GeneratedAtUtc = DateTime.UtcNow,
            RequestedBy = HttpContext.Connection.RemoteIpAddress?.ToString()
        };

        await _publisher.PublishAsync(message, ct);
        _logger.LogInformation("Published key {Key}", message.Key);

        return Ok(message);
    }
}
