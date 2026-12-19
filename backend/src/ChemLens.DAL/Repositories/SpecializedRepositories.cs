using ChemLens.Entities;
using ChemLens.Shared;
using Microsoft.EntityFrameworkCore;

namespace ChemLens.DAL.Repositories;

public interface ILessonRepository
{
    Task<Lesson?> GetPublishedDetailAsync(long id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Lesson>> GetByTopicAsync(long topicId, bool includeDrafts, CancellationToken cancellationToken = default);
}

public sealed class LessonRepository : ILessonRepository
{
    private readonly ChemLensDbContext _context;

    public LessonRepository(ChemLensDbContext context) => _context = context;

    public Task<Lesson?> GetPublishedDetailAsync(long id, CancellationToken cancellationToken = default) =>
        _context.Lessons.AsNoTracking()
            .Include(l => l.Topic)
            .Include(l => l.LessonEntries)
                .ThenInclude(le => le.KnowledgeEntry)
            .Include(l => l.QuizQuestions)
            .FirstOrDefaultAsync(l => l.Id == id && l.IsPublished, cancellationToken);

    public async Task<IReadOnlyList<Lesson>> GetByTopicAsync(
        long topicId,
        bool includeDrafts,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Lessons.AsNoTracking()
            .Where(l => l.TopicId == topicId);

        if (!includeDrafts)
            query = query.Where(l => l.IsPublished);

        return await query.OrderBy(l => l.Id).ToListAsync(cancellationToken);
    }
}

public interface IKnowledgeEntryRepository
{
    Task<KnowledgeEntry?> GetBySlugAsync(string slug, bool includeDrafts, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<KnowledgeEntry>> SearchAsync(string? entryType, string? search, CancellationToken cancellationToken = default);
}

public sealed class KnowledgeEntryRepository : IKnowledgeEntryRepository
{
    private readonly ChemLensDbContext _context;

    public KnowledgeEntryRepository(ChemLensDbContext context) => _context = context;

    public Task<KnowledgeEntry?> GetBySlugAsync(
        string slug,
        bool includeDrafts,
        CancellationToken cancellationToken = default)
    {
        var query = _context.KnowledgeEntries.AsNoTracking().Where(e => e.Slug == slug);
        if (!includeDrafts)
            query = query.Where(e => e.IsPublished);
        return query.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<KnowledgeEntry>> SearchAsync(
        string? entryType,
        string? search,
        CancellationToken cancellationToken = default)
    {
        var query = _context.KnowledgeEntries.AsNoTracking().Where(e => e.IsPublished);

        if (!string.IsNullOrWhiteSpace(entryType))
            query = query.Where(e => e.EntryType == entryType);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(e =>
                EF.Functions.ILike(e.TitleVi, $"%{search}%") ||
                EF.Functions.ILike(e.TitleEn ?? string.Empty, $"%{search}%") ||
                EF.Functions.ILike(e.Formula ?? string.Empty, $"%{search}%"));

        return await query.OrderBy(e => e.TitleVi).ToListAsync(cancellationToken);
    }
}

public interface IQuizRepository
{
    Task<IReadOnlyList<QuizQuestion>> GetPublishedAsync(
        long? topicId,
        long? lessonId,
        DifficultyLevel? difficulty,
        CancellationToken cancellationToken = default);
}

public sealed class QuizRepository : IQuizRepository
{
    private readonly ChemLensDbContext _context;

    public QuizRepository(ChemLensDbContext context) => _context = context;

    public async Task<IReadOnlyList<QuizQuestion>> GetPublishedAsync(
        long? topicId,
        long? lessonId,
        DifficultyLevel? difficulty,
        CancellationToken cancellationToken = default)
    {
        var query = _context.QuizQuestions.AsNoTracking().Where(q => q.IsPublished);

        if (topicId.HasValue)
            query = query.Where(q => q.TopicId == topicId);
        if (lessonId.HasValue)
            query = query.Where(q => q.LessonId == lessonId);
        if (difficulty.HasValue)
            query = query.Where(q => q.Difficulty == difficulty.Value.ToString().ToLowerInvariant());

        return await query.OrderBy(q => q.Id).ToListAsync(cancellationToken);
    }
}

public interface IAnalyticsRepository
{
    Task<SkknSummary> GetSkknSummaryAsync(
        long? topicId,
        long? lessonId,
        long? provisionedByUserId,
        CancellationToken cancellationToken = default);
}

public sealed class AnalyticsRepository : IAnalyticsRepository
{
    private readonly ChemLensDbContext _context;

    public AnalyticsRepository(ChemLensDbContext context) => _context = context;

    public async Task<SkknSummary> GetSkknSummaryAsync(
        long? topicId,
        long? lessonId,
        long? provisionedByUserId,
        CancellationToken cancellationToken = default)
    {
        var attempts = _context.QuizAttempts.AsNoTracking()
            .Where(a => !topicId.HasValue || a.TopicId == topicId)
            .Where(a => !lessonId.HasValue || a.LessonId == lessonId)
            .Where(a => !provisionedByUserId.HasValue ||
                        (a.User != null && a.User.CreatedByUserId == provisionedByUserId));

        var aggregates = await attempts
            .GroupBy(a => a.AssessmentStage)
            .Select(g => new
            {
                Stage = g.Key,
                AttemptCount = g.Count(),
                AverageScore = g.Average(a => a.Score) ?? 0m,
                AverageCorrectRate = g.Average(a =>
                    a.TotalQuestions == 0
                        ? 0m
                        : ((decimal)a.CorrectCount / a.TotalQuestions))
            })
            .ToListAsync(cancellationToken);

        var assessmentAggregates = aggregates
            .Select(a => new AssessmentAggregate(
                ParseStage(a.Stage),
                a.AttemptCount,
                Math.Round(a.AverageScore, 2),
                Math.Round(a.AverageCorrectRate, 4)))
            .ToList();

        var interactionCount = await _context.LearningLogs.AsNoTracking()
            .CountAsync(cancellationToken);

        return new SkknSummary(topicId, lessonId, assessmentAggregates, interactionCount);
    }

    private static AssessmentStage ParseStage(string stage) =>
        stage switch
        {
            "pre_test" => AssessmentStage.PreTest,
            "post_test" => AssessmentStage.PostTest,
            _ => AssessmentStage.Practice
        };
}

public interface IPermissionRepository
{
    Task<IReadOnlySet<string>> GetEffectivePermissionsAsync(long userId, CancellationToken cancellationToken = default);
}

public sealed class PermissionRepository : IPermissionRepository
{
    private readonly ChemLensDbContext _context;

    public PermissionRepository(ChemLensDbContext context) => _context = context;

    public async Task<IReadOnlySet<string>> GetEffectivePermissionsAsync(
        long userId,
        CancellationToken cancellationToken = default)
    {
        var rolePermissions = await _context.Users.AsNoTracking()
            .Where(u => u.Id == userId)
            .SelectMany(u => u.Role.RolePermissions.Select(rp => rp.Permission.Key))
            .ToListAsync(cancellationToken);

        var userPermissionStates = await _context.UserPermissions.AsNoTracking()
            .Where(up => up.UserId == userId)
            .Select(up => new { up.Permission.Key, up.IsGranted })
            .ToListAsync(cancellationToken);

        var permissions = rolePermissions
            .Where(permission => userPermissionStates.All(state =>
                state.Key != permission || state.IsGranted))
            .Concat(userPermissionStates
                .Where(state => state.IsGranted)
                .Select(state => state.Key))
            .ToHashSet(StringComparer.Ordinal);

        return permissions;
    }
}

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<User?> GetByIdWithRoleAsync(long id, CancellationToken cancellationToken = default);
}

public sealed class UserRepository : IUserRepository
{
    private readonly ChemLensDbContext _context;

    public UserRepository(ChemLensDbContext context) => _context = context;

    public Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default) =>
        _context.Users.AsNoTracking()
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Username == username, cancellationToken);

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        _context.Users.AsNoTracking()
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

    public Task<User?> GetByIdWithRoleAsync(long id, CancellationToken cancellationToken = default) =>
        _context.Users.AsNoTracking()
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
}

public interface IBatchRepository
{
    Task<int> EndInactiveGuestSessionsAsync(DateTime cutoff, CancellationToken cancellationToken = default);
}

public sealed class BatchRepository : IBatchRepository
{
    private readonly ChemLensDbContext _context;

    public BatchRepository(ChemLensDbContext context) => _context = context;

    public Task<int> EndInactiveGuestSessionsAsync(
        DateTime cutoff,
        CancellationToken cancellationToken = default) =>
        _context.StudentSessions
            .Where(s => s.IsGuest && s.EndedAt == null && s.StartedAt < cutoff)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(s => s.EndedAt, cutoff),
                cancellationToken);
}
