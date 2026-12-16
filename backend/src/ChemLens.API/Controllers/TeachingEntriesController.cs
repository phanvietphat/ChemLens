using System.Security.Claims;
using ChemLens.BLL.Dtos;
using ChemLens.BLL.Services;
using ChemLens.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChemLens.API.Controllers;

[ApiController]
[Route("api/teaching/entries")]
public sealed class TeachingEntriesController : ControllerBase
{
    private readonly KnowledgeEntryService _knowledgeEntryService;

    public TeachingEntriesController(KnowledgeEntryService knowledgeEntryService) =>
        _knowledgeEntryService = knowledgeEntryService;

    [Authorize(Policy = Permissions.ContentWrite)]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] KnowledgeEntryCreateRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
            return Unauthorized(ApiResponse.Fail<object>("Authenticated user identity is unavailable."));
        var entry = await _knowledgeEntryService.CreateAsync(
            request,
            userId.Value,
            cancellationToken);
        return Ok(ApiResponse.Ok(entry));
    }

    [Authorize(Policy = Permissions.ContentWrite)]
    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(
        [FromRoute] long id,
        [FromBody] KnowledgeEntryCreateRequest request,
        CancellationToken cancellationToken)
    {
        var entry = await _knowledgeEntryService.UpdateAsync(request: request, id: id, cancellationToken: cancellationToken);
        return entry is null
            ? NotFound(ApiResponse.Fail<object>("Knowledge entry not found."))
            : Ok(ApiResponse.Ok(entry));
    }

    private long? GetUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");
        return long.TryParse(value, out var userId) ? userId : null;
    }
}
