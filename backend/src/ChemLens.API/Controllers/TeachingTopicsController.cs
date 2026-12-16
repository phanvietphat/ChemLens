using ChemLens.BLL.Dtos;
using ChemLens.BLL.Services;
using ChemLens.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChemLens.API.Controllers;

[ApiController]
[Route("api/teaching/topics")]
public sealed class TeachingTopicsController : ControllerBase
{
    private readonly TopicService _topicService;

    public TeachingTopicsController(TopicService topicService) =>
        _topicService = topicService;

    [Authorize(Policy = Permissions.ContentWrite)]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] TopicCreateRequest request,
        CancellationToken cancellationToken)
    {
        var topic = await _topicService.CreateAsync(request, cancellationToken);
        return Ok(ApiResponse.Ok(topic));
    }

    [Authorize(Policy = Permissions.ContentWrite)]
    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(
        [FromRoute] long id,
        [FromBody] TopicCreateRequest request,
        CancellationToken cancellationToken)
    {
        var topic = await _topicService.UpdateAsync(id, request, cancellationToken);
        return topic is null
            ? NotFound(ApiResponse.Fail<object>("Topic not found."))
            : Ok(ApiResponse.Ok(topic));
    }
}
