using ChemLens.DAL;
using ChemLens.Entities;
using ChemLens.Shared;
using Microsoft.EntityFrameworkCore;

namespace ChemLens.BLL.Services;

public sealed class AdminService
{
    private readonly ChemLensDbContext _context;

    public AdminService(ChemLensDbContext context) => _context = context;

    public async Task<ApiResponse<User>> CreateStaffAsync(
        string username,
        string email,
        string password,
        string roleName,
        string? fullName,
        CancellationToken cancellationToken = default)
    {
        if (roleName is not "Teacher" and not "Admin")
            return ApiResponse.Fail<User>("Staff role must be Teacher or Admin.");

        if (await _context.Users.AnyAsync(
            u => u.Username == username || u.Email == email,
            cancellationToken))
            return ApiResponse.Fail<User>("Username or email already exists.");

        var role = await _context.Roles.AsNoTracking()
            .FirstOrDefaultAsync(r => r.Name == roleName, cancellationToken);
        if (role is null)
            return ApiResponse.Fail<User>("Staff role is not configured.");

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
        return ApiResponse.Ok(user);
    }

    public async Task<IReadOnlyList<Role>> GetRolesAsync(
        CancellationToken cancellationToken = default) =>
        await _context.Roles.AsNoTracking()
            .Include(r => r.RolePermissions)
            .ThenInclude(rp => rp.Permission)
            .ToListAsync(cancellationToken);

    public async Task<ApiResponse<bool>> GrantUserPermissionAsync(
        long userId,
        long permissionId,
        long grantedByUserId,
        CancellationToken cancellationToken = default)
    {
        var exists = await _context.UserPermissions.AnyAsync(
            up => up.UserId == userId && up.PermissionId == permissionId,
            cancellationToken);
        if (!exists)
        {
            _context.UserPermissions.Add(new UserPermission
            {
                UserId = userId,
                PermissionId = permissionId,
                GrantedByUserId = grantedByUserId
            });
            await _context.SaveChangesAsync(cancellationToken);
        }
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
            _context.UserPermissions.Remove(grant);
            await _context.SaveChangesAsync(cancellationToken);
        }
        return ApiResponse.Ok(true);
    }
}
