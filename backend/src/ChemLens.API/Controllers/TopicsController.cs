using ChemLens.BLL.Services;
using ChemLens.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChemLens.API.Controllers;

[ApiController]
[Route("api/topics")]
public sealed class TopicsController : ControllerBase
{
    private readonly TopicService _topicService;
    private readonly LessonService _lessonService;

    public TopicsController(TopicService topicService, LessonService lessonService)
    {
        _topicService = topicService;
        _lessonService = lessonService;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] short? grade,
        CancellationToken cancellationToken)
    {
        var topics = await _topicService.GetPublishedAsync(grade, cancellationToken);
        return Ok(ApiResponse.Ok(topics));
    }

    [AllowAnonymous]
    [HttpGet("{topicId:long}/lessons")]
    public async Task<IActionResult> GetLessons(
        [FromRoute] long topicId,
        CancellationToken cancellationToken)
    {
        var includeDrafts = User.HasClaim("permission", Permissions.ContentReadDrafts);
        var lessons = await _lessonService.GetByTopicAsync(
            topicId,
            includeDrafts,
            cancellationToken);
        return Ok(ApiResponse.Ok(lessons));
    }
}
