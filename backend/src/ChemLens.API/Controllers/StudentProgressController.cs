using System.Security.Claims;
using ChemLens.BLL.Services;
using ChemLens.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChemLens.API.Controllers;

[ApiController]
[Route("api/students/me")]
public sealed class StudentProgressController : ControllerBase
{
    private readonly QuizService _quizService;

    public StudentProgressController(QuizService quizService) =>
        _quizService = quizService;

    [Authorize(Policy = Permissions.ProgressReadOwn)]
    [HttpGet("progress")]
    public async Task<IActionResult> GetProgress(
        CancellationToken cancellationToken)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");
        if (!long.TryParse(value, out var userId))
            return Unauthorized(ApiResponse.Fail<object>("A valid Student account is required."));

        var progress = await _quizService.GetProgressAsync(userId, cancellationToken);
        return Ok(ApiResponse.Ok(progress));
    }
}
