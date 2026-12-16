namespace ChemLens.Shared;

public sealed record CacheInvalidationPayload(
    string CacheKey,
    IReadOnlyCollection<string>? Tags,
    DateTimeOffset OccurredAt);

public sealed record QuizAttemptSubmittedEvent(
    long AttemptId,
    long? UserId,
    long? LessonId,
    AssessmentStage AssessmentStage,
    decimal? Score,
    DateTimeOffset SubmittedAt);

public sealed record ContentPublishedEvent(
    string EntityType,
    long EntityId,
    long? AuthorUserId,
    DateTimeOffset PublishedAt);

public sealed record StudentProvisionedEvent(
    long StudentUserId,
    long ProvisionedByUserId,
    DateTimeOffset ProvisionedAt);

public sealed record HangfireJobPayload(
    string JobType,
    IReadOnlyDictionary<string, string> Parameters,
    DateTimeOffset ScheduledAt);
