using ChemLens.BLL.Services;
using ChemLens.BLL.Dtos;
using ChemLens.Shared;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChemLens.API.Controllers;

[ApiController]
[Route("api/lessons")]
public sealed class LessonsController : ControllerBase
{
    private readonly LessonService _lessonService;
    private readonly TypeAdapterConfig _mapsterConfig;

    public LessonsController(LessonService lessonService, TypeAdapterConfig mapsterConfig)
    {
        _lessonService = lessonService;
        _mapsterConfig = mapsterConfig;
    }

    [AllowAnonymous]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(
        [FromRoute] long id,
        CancellationToken cancellationToken)
    {
        var includeDrafts = User.HasClaim("permission", Permissions.ContentReadDrafts);
        var lesson = await _lessonService.GetAsync(id, includeDrafts, cancellationToken);
        return lesson is null
            ? NotFound(ApiResponse.Fail<object>("Lesson not found."))
            : Ok(ApiResponse.Ok(lesson.Adapt<LessonResponseDto>(_mapsterConfig)));
    }
}
