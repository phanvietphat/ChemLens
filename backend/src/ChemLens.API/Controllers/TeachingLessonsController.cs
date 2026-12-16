using System.Security.Claims;
using ChemLens.BLL.Dtos;
using ChemLens.BLL.Services;
using ChemLens.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChemLens.API.Controllers;

[ApiController]
[Route("api/teaching/lessons")]
public sealed class TeachingLessonsController : ControllerBase
{
    private readonly LessonService _lessonService;

    public TeachingLessonsController(LessonService lessonService) =>
        _lessonService = lessonService;

    [Authorize(Policy = Permissions.ContentWrite)]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] LessonCreateRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
            return Unauthorized(ApiResponse.Fail<object>("Authenticated user identity is unavailable."));
        var lesson = await _lessonService.CreateAsync(request, userId.Value, cancellationToken);
        return Ok(ApiResponse.Ok(lesson));
    }

    [Authorize(Policy = Permissions.ContentWrite)]
    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(
        [FromRoute] long id,
        [FromBody] LessonCreateRequest request,
        CancellationToken cancellationToken)
    {
        var lesson = await _lessonService.UpdateAsync(id, request, cancellationToken);
        return lesson is null
            ? NotFound(ApiResponse.Fail<object>("Lesson not found."))
            : Ok(ApiResponse.Ok(lesson));
    }

    private long? GetUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");
        return long.TryParse(value, out var userId) ? userId : null;
    }
}
