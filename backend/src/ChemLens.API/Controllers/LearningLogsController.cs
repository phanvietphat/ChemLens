using System.Security.Claims;
using ChemLens.BLL.Dtos;
using ChemLens.BLL.Services;
using ChemLens.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChemLens.API.Controllers;

[ApiController]
[Route("api/logs")]
public sealed class LearningLogsController : ControllerBase
{
    private readonly SessionService _sessionService;

    public LearningLogsController(SessionService sessionService) =>
        _sessionService = sessionService;

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] LearningLogRequest request,
        CancellationToken cancellationToken)
    {
        await _sessionService.RecordLogAsync(request, GetUserId(), cancellationToken);
        return Ok(ApiResponse.Ok<object?>(null, "Learning activity recorded."));
    }

    private long? GetUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");
        return long.TryParse(value, out var userId) ? userId : null;
    }
}
