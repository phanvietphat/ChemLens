using System.Security.Claims;
using ChemLens.BLL.Dtos;
using ChemLens.BLL.Services;
using ChemLens.Shared;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChemLens.API.Controllers;

[ApiController]
[Route("api/teaching/lessons")]
public sealed class TeachingLessonsController : ControllerBase
{
    private readonly LessonService _lessonService;
    private readonly TypeAdapterConfig _mapsterConfig;

    public TeachingLessonsController(LessonService lessonService, TypeAdapterConfig mapsterConfig)
    {
        _lessonService = lessonService;
        _mapsterConfig = mapsterConfig;
    }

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
        return Ok(ApiResponse.Ok(lesson.Adapt<LessonResponseDto>(_mapsterConfig)));
    }

    [Authorize(Policy = Permissions.ContentWrite)]
    [HttpPost("import-docx")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> ImportDocx(
        [FromForm] long topicId,
        [FromForm] string titleVi,
        [FromForm] string titleEn,
        [FromForm] int? grade,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
            return BadRequest(ApiResponse.Fail<object>("A DOCX file is required."));
        if (!file.FileName.EndsWith(".docx", StringComparison.OrdinalIgnoreCase))
            return BadRequest(ApiResponse.Fail<object>("Only .docx files are supported."));

        var userId = GetUserId();
        if (!userId.HasValue)
            return Unauthorized(ApiResponse.Fail<object>("Authenticated user identity is unavailable."));

        await using var stream = file.OpenReadStream();
        var lesson = await _lessonService.ImportDocxAsync(
            stream,
            topicId,
            titleVi,
            titleEn,
            grade,
            userId.Value,
            cancellationToken);
        return Ok(ApiResponse.Ok(lesson.Adapt<LessonResponseDto>(_mapsterConfig)));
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
            : Ok(ApiResponse.Ok(lesson.Adapt<LessonResponseDto>(_mapsterConfig)));
    }

    private long? GetUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");
        return long.TryParse(value, out var userId) ? userId : null;
    }
}
