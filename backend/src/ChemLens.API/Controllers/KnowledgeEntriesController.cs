using ChemLens.BLL.Services;
using ChemLens.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChemLens.API.Controllers;

[ApiController]
[Route("api/entries")]
public sealed class KnowledgeEntriesController : ControllerBase
{
    private readonly KnowledgeEntryService _knowledgeEntryService;

    public KnowledgeEntriesController(KnowledgeEntryService knowledgeEntryService) =>
        _knowledgeEntryService = knowledgeEntryService;

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? type,
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var includeDrafts = User.HasClaim("permission", Permissions.ContentReadDrafts);
        var entries = await _knowledgeEntryService.SearchAsync(
            type,
            search,
            includeDrafts,
            cancellationToken);
        return Ok(ApiResponse.Ok(entries));
    }

    [AllowAnonymous]
    [HttpGet("{slug}")]
    public async Task<IActionResult> GetBySlug(
        [FromRoute] string slug,
        CancellationToken cancellationToken)
    {
        var includeDrafts = User.HasClaim("permission", Permissions.ContentReadDrafts);
        var entry = await _knowledgeEntryService.GetBySlugAsync(
            slug,
            includeDrafts,
            cancellationToken);
        return entry is null
            ? NotFound(ApiResponse.Fail<object>("Knowledge entry not found."))
            : Ok(ApiResponse.Ok(entry));
    }
}
