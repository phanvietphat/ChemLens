using ChemLens.BLL.Services;
using ChemLens.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChemLens.API.Controllers;

[ApiController]
[Route("api/teaching")]
public sealed class TeachingManagementController : ControllerBase
{
    private readonly TeachingManagementService _managementService;

    public TeachingManagementController(TeachingManagementService managementService) =>
        _managementService = managementService;

    [Authorize(Policy = Permissions.ContentPublish)]
    [HttpPatch("{entity}/{id:long}/publish")]
    public async Task<IActionResult> Publish(
        [FromRoute] string entity,
        [FromRoute] long id,
        [FromQuery] bool isPublished,
        CancellationToken cancellationToken)
    {
        var response = await _managementService.PublishAsync(entity, id, isPublished, cancellationToken);
        return response.Success ? Ok(response) : NotFound(response);
    }

    [Authorize(Policy = Permissions.ContentDelete)]
    [HttpDelete("{entity}/{id:long}")]
    public async Task<IActionResult> Delete(
        [FromRoute] string entity,
        [FromRoute] long id,
        CancellationToken cancellationToken)
    {
        var response = await _managementService.DeleteAsync(entity, id, cancellationToken);
        return response.Success ? Ok(response) : NotFound(response);
    }
}
