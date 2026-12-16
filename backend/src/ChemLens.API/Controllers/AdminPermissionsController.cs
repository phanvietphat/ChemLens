using System.Security.Claims;
using ChemLens.BLL.Services;
using ChemLens.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChemLens.API.Controllers;

[ApiController]
[Route("api/admin")]
public sealed class AdminPermissionsController : ControllerBase
{
    private readonly AdminService _adminService;

    public AdminPermissionsController(AdminService adminService) =>
        _adminService = adminService;

    [Authorize(Policy = Permissions.PermissionsManage)]
    [HttpGet("roles-permissions")]
    public async Task<IActionResult> GetRoles(
        CancellationToken cancellationToken)
    {
        var roles = await _adminService.GetRolesAsync(cancellationToken);
        return Ok(ApiResponse.Ok(roles));
    }

    [Authorize(Policy = Permissions.PermissionsManage)]
    [HttpPost("users/{userId:long}/permissions")]
    public async Task<IActionResult> Grant(
        [FromRoute] long userId,
        [FromQuery] long permissionId,
        CancellationToken cancellationToken)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");
        if (!long.TryParse(value, out var grantedByUserId))
            return Unauthorized(ApiResponse.Fail<object>("Authenticated user identity is unavailable."));

        var response = await _adminService.GrantUserPermissionAsync(
            userId,
            permissionId,
            grantedByUserId,
            cancellationToken);
        return Ok(response);
    }

    [Authorize(Policy = Permissions.PermissionsManage)]
    [HttpDelete("users/{userId:long}/permissions")]
    public async Task<IActionResult> Revoke(
        [FromRoute] long userId,
        [FromQuery] long permissionId,
        CancellationToken cancellationToken)
    {
        var response = await _adminService.RevokeUserPermissionAsync(
            userId,
            permissionId,
            cancellationToken);
        return Ok(response);
    }
}
