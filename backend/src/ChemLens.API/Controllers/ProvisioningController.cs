using System.Security.Claims;
using ChemLens.BLL.Dtos;
using ChemLens.BLL.Services;
using ChemLens.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChemLens.API.Controllers;

[ApiController]
[Route("api/provisioning/students")]
public sealed class ProvisioningController : ControllerBase
{
    private readonly ProvisioningService _provisioningService;

    public ProvisioningController(ProvisioningService provisioningService) =>
        _provisioningService = provisioningService;

    [Authorize(Policy = Permissions.UsersProvisionStudent)]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] ProvisionStudentRequest request,
        CancellationToken cancellationToken)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");
        if (!long.TryParse(value, out var provisionedByUserId))
            return Unauthorized(ApiResponse.Fail<object>("Authenticated user identity is unavailable."));

        var response = await _provisioningService.ProvisionStudentAsync(
            provisionedByUserId,
            request,
            cancellationToken);
        return response.Success ? Ok(response) : BadRequest(response);
    }
}
