using System.Security.Claims;
using ChemLens.BLL.Dtos;
using ChemLens.BLL.Services;
using ChemLens.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChemLens.API.Controllers;

[ApiController]
[Route("api/quizzes")]
public sealed class QuizzesController : ControllerBase
{
    private readonly QuizService _quizService;

    public QuizzesController(QuizService quizService) =>
        _quizService = quizService;

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] long? topicId,
        [FromQuery] long? lessonId,
        [FromQuery] string? difficulty,
        CancellationToken cancellationToken)
    {
        var questions = await _quizService.GetPublishedAsync(
            topicId,
            lessonId,
            difficulty,
            cancellationToken);
        return Ok(ApiResponse.Ok(questions));
    }

    [AllowAnonymous]
    [HttpPost("submit")]
    public async Task<IActionResult> Submit(
        [FromBody] QuizSubmissionRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _quizService.SubmitAsync(request, GetUserId(), cancellationToken);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    private long? GetUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");
        return long.TryParse(value, out var userId) ? userId : null;
    }
}
