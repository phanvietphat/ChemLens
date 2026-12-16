using System.Security.Claims;
using ChemLens.BLL.Services;
using ChemLens.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChemLens.API.Controllers;

[ApiController]
[Route("api/sessions")]
public sealed class SessionsController : ControllerBase
{
    private readonly SessionService _sessionService;

    public SessionsController(SessionService sessionService) =>
        _sessionService = sessionService;

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Start(
        [FromQuery] string language = "vi",
        [FromQuery] short? grade = null,
        CancellationToken cancellationToken = default)
    {
        var session = await _sessionService.StartAsync(
            GetUserId(),
            language,
            grade,
            cancellationToken);
        return Ok(ApiResponse.Ok(session));
    }

    private long? GetUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");
        return long.TryParse(value, out var userId) ? userId : null;
    }
}
