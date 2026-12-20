namespace ChemLens.BLL.Dtos;

public sealed record AuthResult(
    long UserId,
    string Username,
    string Role,
    IReadOnlyList<string> Permissions,
    string AccessToken,
    DateTimeOffset ExpiresAt);

public sealed record AuthProfile(
    long UserId,
    string Username,
    string Role,
    IReadOnlyList<string> Permissions);

public sealed record QuizResponseDto(
    long Id,
    long? LessonId,
    long? TopicId,
    string PromptVi,
    string? PromptEn,
    string InteractionType,
    string Difficulty,
    string InteractionConfigJson,
    string? HintVi,
    string? HintEn,
    string? FeedbackVi,
    string? FeedbackEn,
    int Points,
    bool IsPublished);

public sealed record QuizSubmissionResult(
    long AttemptId,
    bool IsCorrect,
    decimal Score,
    int CorrectCount,
    int TotalQuestions,
    string? Feedback);

public sealed record LessonResponseDto(
    long Id,
    long TopicId,
    string TitleVi,
    string TitleEn,
    string Slug,
    int? Grade,
    bool IsPublished,
    AnalogyDto? Analogy,
    IReadOnlyList<LessonStepDto>? Steps,
    VisualSceneDto? VisualScene,
    MediaDto? Media,
    IReadOnlyList<ContentBlockDto>? ContentBlocks);

public sealed record GameTemplatePresetDto(
    long Id,
    string PresetKey,
    string NameVi,
    string NameEn,
    string InteractionType,
    string ConfigJson,
    string AnswerJson,
    bool IsPublished);

public sealed record KnowledgeEntryResponseDto(
    long Id,
    string EntryType,
    string TitleVi,
    string TitleEn,
    string Slug,
    string? Formula,
    string? SummaryVi,
    string? SummaryEn,
    ExtraDataDto? ExtraData,
    bool IsPublished);

public sealed record StudentProgressAttemptDto(
    long AttemptId,
    string AssessmentStage,
    decimal? Score,
    bool? IsCorrect,
    long? LessonId,
    long? TopicId,
    DateTime SubmittedAt);

public sealed record StudentProgressDto(
    int CompletedLessons,
    int CompletedQuizzes,
    decimal AverageScore,
    IReadOnlyList<StudentProgressAttemptDto> Attempts);

public sealed record AssessmentBatchDto(
    long Id,
    string Name,
    long? TopicId,
    long? LessonId,
    int? Grade,
    long? OwnerUserId,
    bool IsActive,
    DateTime CreatedAt);

public sealed record PermissionDto(
    long Id,
    string Key,
    string? DescriptionVi,
    string? DescriptionEn);

public sealed record RolePermissionDto(
    long RoleId,
    long PermissionId,
    PermissionDto? Permission);

public sealed record RoleDto(
    long Id,
    string Name,
    string? DescriptionVi,
    string? DescriptionEn,
    IReadOnlyList<RolePermissionDto>? RolePermissions);

public sealed record UserSummaryDto(
    long Id,
    string Username,
    string Email,
    string? FullName,
    string? StudentCode,
    int? Grade,
    string Role,
    bool IsActive);
