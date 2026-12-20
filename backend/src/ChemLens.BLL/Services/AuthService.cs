using ChemLens.BLL.Dtos;
using ChemLens.BLL.Infrastructure;
using ChemLens.DAL;
using ChemLens.Entities;
using ChemLens.Shared;
using Microsoft.EntityFrameworkCore;

namespace ChemLens.BLL.Services;

public sealed class AuthService
{
    private readonly ChemLensDbContext _context;
    private readonly PermissionService _permissionService;
    private readonly IJwtTokenIssuer _tokenIssuer;

    public AuthService(
        ChemLensDbContext context,
        PermissionService permissionService,
        IJwtTokenIssuer tokenIssuer)
    {
        _context = context;
        _permissionService = permissionService;
        _tokenIssuer = tokenIssuer;
    }

    public async Task<ApiResponse<AuthResult>> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        request = request with
        {
            Username = request.Username.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            FullName = request.FullName?.Trim()
        };

        if (await _context.Users.AnyAsync(
            u => u.Username == request.Username || u.Email == request.Email,
            cancellationToken))
            return ApiResponse.Fail<AuthResult>("Username or email already exists.");

        var studentRole = await _context.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Name == Roles.Student, cancellationToken);
        if (studentRole is null)
            return ApiResponse.Fail<AuthResult>("Student role is not configured.");

        var user = new User
        {
            RoleId = studentRole.Id,
            Username = request.Username,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            FullName = request.FullName,
            Grade = request.Grade is null ? null : (short)request.Grade.Value,
            IsActive = true
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        var permissions = await _permissionService.GetEffectivePermissionsAsync(user.Id, cancellationToken);
        var token = _tokenIssuer.Issue(user.Id, user.Username, Roles.Student, permissions, user.TokenVersion);

        return ApiResponse.Ok(new AuthResult(
            user.Id,
            user.Username,
            Roles.Student,
            permissions.ToList(),
            token.AccessToken,
            token.ExpiresAt));
    }

    public async Task<ApiResponse<AuthResult>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var normalizedUsername = request.Username.Trim();
        var user = await _context.Users
            .Include(u => u.Role)
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == normalizedUsername, cancellationToken);

        if (user is null || !user.IsActive ||
            !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return ApiResponse.Fail<AuthResult>("Invalid username or password.");

        var permissions = await _permissionService.GetEffectivePermissionsAsync(user.Id, cancellationToken);
        var token = _tokenIssuer.Issue(user.Id, user.Username, user.Role.Name, permissions, user.TokenVersion);

        return ApiResponse.Ok(new AuthResult(
            user.Id,
            user.Username,
            user.Role.Name,
            permissions.ToList(),
            token.AccessToken,
            token.ExpiresAt));
    }

    public async Task<ApiResponse<AuthProfile>> GetProfileAsync(
        long userId,
        CancellationToken cancellationToken = default)
    {
        var user = await _context.Users
            .Include(item => item.Role)
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == userId && item.IsActive, cancellationToken);
        if (user is null)
            return ApiResponse.Fail<AuthProfile>("User is unavailable.");

        var permissions = await _permissionService.GetEffectivePermissionsAsync(userId, cancellationToken);
        return ApiResponse.Ok(new AuthProfile(
            user.Id,
            user.Username,
            user.Role.Name,
            permissions.ToList()));
    }
}
