namespace ChemLens.Shared;

public sealed record AssessmentAggregate(
    AssessmentStage Stage,
    int AttemptCount,
    decimal AverageScore,
    decimal AverageCorrectRate);

public sealed record SkknSummary(
    long? TopicId,
    long? LessonId,
    IReadOnlyCollection<AssessmentAggregate> Assessments,
    int InteractionCount);
