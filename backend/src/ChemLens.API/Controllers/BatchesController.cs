using System.Security.Claims;
using ChemLens.BLL.Dtos;
using ChemLens.BLL.Services;
using ChemLens.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChemLens.API.Controllers;

[ApiController]
[Route("api/batches")]
public sealed class BatchesController : ControllerBase
{
    private readonly BatchService _batchService;

    public BatchesController(BatchService batchService) =>
        _batchService = batchService;

    [Authorize(Policy = Permissions.UsersProvisionStudent)]
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var ownerUserId = GetUserId();
        if (!ownerUserId.HasValue)
            return Unauthorized(ApiResponse.Fail<object>("Authenticated user identity is unavailable."));
        var batches = await _batchService.GetAsync(ownerUserId.Value, cancellationToken);
        return Ok(ApiResponse.Ok(batches));
    }

    [Authorize(Policy = Permissions.UsersProvisionStudent)]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] AssessmentBatchRequest request,
        CancellationToken cancellationToken)
    {
        var ownerUserId = GetUserId();
        if (!ownerUserId.HasValue)
            return Unauthorized(ApiResponse.Fail<object>("Authenticated user identity is unavailable."));
        var response = await _batchService.CreateAsync(request, ownerUserId.Value, cancellationToken);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    private long? GetUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");
        return long.TryParse(value, out var userId) ? userId : null;
    }
}
