using ChemLens.Shared;

namespace ChemLens.BLL.Infrastructure;

public sealed class InMemoryPermissionCache : IPermissionCache
{
    private readonly Dictionary<long, IReadOnlySet<string>> _cache = [];

    public Task<IReadOnlySet<string>> GetAsync(long userId, CancellationToken cancellationToken = default)
    {
        _cache.TryGetValue(userId, out var permissions);
        return Task.FromResult<IReadOnlySet<string>>(permissions!);
    }

    public Task SetAsync(long userId, IReadOnlySet<string> permissions, CancellationToken cancellationToken = default)
    {
        _cache[userId] = permissions;
        return Task.CompletedTask;
    }

    public Task InvalidateAsync(long userId, CancellationToken cancellationToken = default)
    {
        _cache.Remove(userId);
        return Task.CompletedTask;
    }
}

public sealed class NullDomainEventPublisher : IDomainEventPublisher
{
    public Task PublishAsync<TEvent>(
        TEvent eventPayload,
        CancellationToken cancellationToken = default) where TEvent : class =>
        Task.CompletedTask;
}
