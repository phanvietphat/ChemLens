using ChemLens.Shared;

namespace ChemLens.BLL.Infrastructure;

public interface IPermissionCache
{
    Task<IReadOnlySet<string>> GetAsync(long userId, CancellationToken cancellationToken = default);
    Task SetAsync(long userId, IReadOnlySet<string> permissions, CancellationToken cancellationToken = default);
    Task InvalidateAsync(long userId, CancellationToken cancellationToken = default);
}

public interface IDomainEventPublisher
{
    Task PublishAsync<TEvent>(TEvent eventPayload, CancellationToken cancellationToken = default) where TEvent : class;
}

public interface IDomainEventHandler<in TEvent> where TEvent : class
{
    Task HandleAsync(TEvent eventPayload, CancellationToken cancellationToken = default);
}

public interface IJwtTokenIssuer
{
    AuthToken Issue(
        long userId,
        string username,
        string role,
        IReadOnlyCollection<string> permissions,
        long tokenVersion);
}

public sealed record AuthToken(
    string AccessToken,
    DateTimeOffset ExpiresAt);
