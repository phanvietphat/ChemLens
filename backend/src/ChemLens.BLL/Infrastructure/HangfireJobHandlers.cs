using ChemLens.DAL;
using ChemLens.DAL.Repositories;
using ChemLens.BLL.Services;

namespace ChemLens.BLL.Infrastructure;

public sealed class SkknRollupJobHandler
{
    private readonly AnalyticsService _analyticsService;

    public SkknRollupJobHandler(AnalyticsService analyticsService) =>
        _analyticsService = analyticsService;

    public async Task<int> RunAsync(
        CancellationToken cancellationToken = default)
    {
        var aggregates = await _analyticsService.GetPrePostSummaryAsync(
            null,
            null,
            cancellationToken);
        return aggregates.Sum(aggregate => aggregate.AttemptCount);
    }
}

public sealed class StaleGuestSessionCleanupJobHandler
{
    private readonly IBatchRepository _batchRepository;

    public StaleGuestSessionCleanupJobHandler(IBatchRepository batchRepository) =>
        _batchRepository = batchRepository;

    public Task<int> RunAsync(
        DateTime cutoff,
        CancellationToken cancellationToken = default) =>
        _batchRepository.EndInactiveGuestSessionsAsync(cutoff, cancellationToken);
}

public sealed class RetryableDomainEventHandler<TEvent> : IDomainEventHandler<TEvent>
    where TEvent : class
{
    public Task HandleAsync(TEvent eventPayload, CancellationToken cancellationToken = default)
    {
        _ = eventPayload;
        return Task.CompletedTask;
    }
}
