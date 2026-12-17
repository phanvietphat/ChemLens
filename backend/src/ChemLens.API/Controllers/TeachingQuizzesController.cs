using System.Security.Claims;
using ChemLens.BLL.Dtos;
using ChemLens.BLL.Services;
using ChemLens.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChemLens.API.Controllers;

[ApiController]
[Route("api/teaching/quizzes")]
public sealed class TeachingQuizzesController : ControllerBase
{
    private readonly QuizService _quizService;

    public TeachingQuizzesController(QuizService quizService) =>
        _quizService = quizService;

    [Authorize(Policy = Permissions.ContentWrite)]
    [HttpGet("templates")]
    public async Task<IActionResult> GetTemplates(CancellationToken cancellationToken)
    {
        var presets = await _quizService.GetPublishedTemplatesAsync(cancellationToken);
        return Ok(ApiResponse.Ok(presets));
    }

    [Authorize(Policy = Permissions.ContentWrite)]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] QuizCreateRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
            return Unauthorized(ApiResponse.Fail<object>("Authenticated user identity is unavailable."));
        var quiz = await _quizService.CreateAsync(request, userId.Value, cancellationToken);
        return Ok(ApiResponse.Ok(quiz));
    }

    [Authorize(Policy = Permissions.ContentWrite)]
    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(
        [FromRoute] long id,
        [FromBody] QuizCreateRequest request,
        CancellationToken cancellationToken)
    {
        var quiz = await _quizService.UpdateAsync(id, request, cancellationToken);
        return quiz is null
            ? NotFound(ApiResponse.Fail<object>("Quiz not found."))
            : Ok(ApiResponse.Ok(quiz));
    }

    private long? GetUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");
        return long.TryParse(value, out var userId) ? userId : null;
    }
}
