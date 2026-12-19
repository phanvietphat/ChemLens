using ChemLens.DAL;
using ChemLens.BLL.Dtos;
using ChemLens.Entities;
using ChemLens.Shared;
using Microsoft.EntityFrameworkCore;

namespace ChemLens.BLL.Services;

public sealed class AdminService
{
    private readonly ChemLensDbContext _context;
    private readonly PermissionService _permissionService;

    public AdminService(ChemLensDbContext context, PermissionService permissionService)
    {
        _context = context;
        _permissionService = permissionService;
    }

    public async Task<ApiResponse<UserSummaryDto>> CreateStaffAsync(
        string username,
        string email,
        string password,
        string roleName,
        string? fullName,
        CancellationToken cancellationToken = default)
    {
        if (roleName is not "Teacher" and not "Admin")
            return ApiResponse.Fail<UserSummaryDto>("Staff role must be Teacher or Admin.");

        if (await _context.Users.AnyAsync(
            u => u.Username == username || u.Email == email,
            cancellationToken))
            return ApiResponse.Fail<UserSummaryDto>("Username or email already exists.");

        var role = await _context.Roles.AsNoTracking()
            .FirstOrDefaultAsync(r => r.Name == roleName, cancellationToken);
        if (role is null)
            return ApiResponse.Fail<UserSummaryDto>("Staff role is not configured.");

        var user = new User
        {
            RoleId = role.Id,
            Username = username.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            FullName = fullName?.Trim(),
            IsActive = true
        };
        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);
        return ApiResponse.Ok(new UserSummaryDto(
            user.Id,
            user.Username,
            user.Email,
            user.FullName,
            user.StudentCode,
            user.Grade,
            roleName,
            user.IsActive));
    }

    public async Task<IReadOnlyList<RoleDto>> GetRolesAsync(
        CancellationToken cancellationToken = default)
    {
        var roles = await _context.Roles.AsNoTracking()
            .Include(r => r.RolePermissions)
            .ThenInclude(rp => rp.Permission)
            .OrderBy(r => r.Name)
            .ToListAsync(cancellationToken);

        return roles.Select(role => new RoleDto(
            role.Id,
            role.Name,
            role.DescriptionVi,
            role.DescriptionEn,
            role.RolePermissions.Select(rolePermission => new RolePermissionDto(
                rolePermission.RoleId,
                rolePermission.PermissionId,
                rolePermission.Permission is null
                    ? null
                    : new PermissionDto(
                        rolePermission.Permission.Id,
                        rolePermission.Permission.Key,
                        rolePermission.Permission.DescriptionVi,
                        rolePermission.Permission.DescriptionEn)))
            .ToList())).ToList();
    }

    public async Task<ApiResponse<bool>> GrantUserPermissionAsync(
        long userId,
        long permissionId,
        long grantedByUserId,
        CancellationToken cancellationToken = default)
    {
        var existing = await _context.UserPermissions.FirstOrDefaultAsync(
            up => up.UserId == userId && up.PermissionId == permissionId,
            cancellationToken);
        if (existing is null)
        {
            _context.UserPermissions.Add(new UserPermission
            {
                UserId = userId,
                PermissionId = permissionId,
                GrantedByUserId = grantedByUserId,
                IsGranted = true
            });
        }
        else
        {
            existing.IsGranted = true;
            existing.GrantedByUserId = grantedByUserId;
        }
        await IncrementTokenVersionAsync(userId, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        await _permissionService.InvalidateAsync(userId, cancellationToken);
        return ApiResponse.Ok(true);
    }

    public async Task<ApiResponse<bool>> RevokeUserPermissionAsync(
        long userId,
        long permissionId,
        CancellationToken cancellationToken = default)
    {
        var grant = await _context.UserPermissions
            .FirstOrDefaultAsync(up =>
                up.UserId == userId && up.PermissionId == permissionId,
                cancellationToken);
        if (grant is not null)
        {
            grant.IsGranted = false;
        }
        else
        {
            _context.UserPermissions.Add(new UserPermission
            {
                UserId = userId,
                PermissionId = permissionId,
                IsGranted = false
            });
        }
        await IncrementTokenVersionAsync(userId, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        await _permissionService.InvalidateAsync(userId, cancellationToken);
        return ApiResponse.Ok(true);
    }

    private async Task IncrementTokenVersionAsync(long userId, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(item => item.Id == userId, cancellationToken);
        if (user is not null)
            user.TokenVersion++;
    }
}
