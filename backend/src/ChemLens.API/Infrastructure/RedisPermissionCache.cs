using System.Text.Json;
using ChemLens.BLL.Infrastructure;
using StackExchange.Redis;

namespace ChemLens.API.Infrastructure;

public sealed class RedisPermissionCache : IPermissionCache
{
    private readonly IDatabase _database;
    private static readonly TimeSpan CacheLifetime = TimeSpan.FromMinutes(15);

    public RedisPermissionCache(IConnectionMultiplexer multiplexer) =>
        _database = multiplexer.GetDatabase();

    private static string Key(long userId) => $"chemlens:permissions:{userId}";

    public async Task<IReadOnlySet<string>> GetAsync(long userId, CancellationToken cancellationToken = default)
    {
        var value = await _database.StringGetAsync(Key(userId));
        if (!value.HasValue)
            return null!;

        var permissions = JsonSerializer.Deserialize<string[]>(value.ToString());
        return permissions?.ToHashSet(StringComparer.Ordinal) ?? null!;
    }

    public Task SetAsync(
        long userId,
        IReadOnlySet<string> permissions,
        CancellationToken cancellationToken = default) =>
        _database.StringSetAsync(
            Key(userId),
            JsonSerializer.Serialize(permissions.ToArray()),
            CacheLifetime);

    public Task InvalidateAsync(long userId, CancellationToken cancellationToken = default) =>
        _database.KeyDeleteAsync(Key(userId));
}
