using ChemLens.BLL.Infrastructure;
using ChemLens.DAL.Repositories;

namespace ChemLens.BLL.Services;

public sealed class PermissionService
{
    private readonly IPermissionRepository _permissionRepository;
    private readonly IPermissionCache _cache;

    public PermissionService(IPermissionRepository permissionRepository, IPermissionCache cache)
    {
        _permissionRepository = permissionRepository;
        _cache = cache;
    }

    public async Task<IReadOnlySet<string>> GetEffectivePermissionsAsync(
        long userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var cached = await _cache.GetAsync(userId, cancellationToken);
            if (cached is not null)
                return cached;
        }
        catch
        {
            // Cache outages degrade safely to the database.
        }

        var permissions = await _permissionRepository.GetEffectivePermissionsAsync(userId, cancellationToken);

        try
        {
            await _cache.SetAsync(userId, permissions, cancellationToken);
        }
        catch
        {
            // Cache write failures do not block authorization.
        }

        return permissions;
    }

    public async Task<bool> HasPermissionAsync(
        long userId,
        string permission,
        CancellationToken cancellationToken = default) =>
        (await GetEffectivePermissionsAsync(userId, cancellationToken)).Contains(permission);

    public async Task InvalidateAsync(long userId, CancellationToken cancellationToken = default)
    {
        try
        {
            await _cache.InvalidateAsync(userId, cancellationToken);
        }
        catch
        {
            // Cache invalidation is best-effort.
        }
    }
}
