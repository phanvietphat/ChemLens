using ChemLens.BLL.Services;
using ChemLens.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChemLens.API.Controllers;

public sealed record StaffCreateRequest(
    string Username,
    string Email,
    string Password,
    string Role,
    string? FullName);

[ApiController]
[Route("api/admin/users/staff")]
public sealed class AdminStaffController : ControllerBase
{
    private readonly AdminService _adminService;

    public AdminStaffController(AdminService adminService) =>
        _adminService = adminService;

    [Authorize(Policy = Permissions.UsersManageStaff)]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] StaffCreateRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _adminService.CreateStaffAsync(
            request.Username,
            request.Email,
            request.Password,
            request.Role,
            request.FullName,
            cancellationToken);
        return response.Success ? Ok(response) : BadRequest(response);
    }
}
