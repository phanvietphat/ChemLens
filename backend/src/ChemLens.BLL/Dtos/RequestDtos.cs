namespace ChemLens.BLL.Dtos;

public sealed record RegisterRequest(
    string Username,
    string Email,
    string Password,
    string? FullName,
    int? Grade);

public sealed record LoginRequest(string Username, string Password);

public sealed record ProvisionStudentRequest(
    string Username,
    string Email,
    string Password,
    string? FullName,
    string? StudentCode,
    int? Grade,
    long? BatchId = null);

public sealed record AssessmentBatchRequest(
    string Name,
    long? TopicId,
    long? LessonId,
    int? Grade,
    bool IsActive = true);

public sealed record TopicCreateRequest(
    string TitleVi,
    string TitleEn,
    string? Slug,
    int Grade,
    string? SummaryVi,
    string? SummaryEn,
    bool IsPublished = false);

public sealed record EntryTypeDefinitionRequest(
    string Key,
    string LabelVi,
    string LabelEn,
    string? Icon,
    string? Color,
    string? SchemaTemplateJson,
    bool IsActive = true,
    bool IsPublished = false);

public sealed record LessonCreateRequest(
    long TopicId,
    string TitleVi,
    string TitleEn,
    string? Slug,
    int? Grade,
    string? SummaryVi,
    string? SummaryEn,
    AnalogyDto? Analogy,
    IReadOnlyList<LessonStepDto>? Steps,
    VisualSceneDto? VisualScene,
    MediaDto? Media,
    IReadOnlyList<ContentBlockDto>? ContentBlocks,
    bool IsPublished = false);

public sealed record KnowledgeEntryCreateRequest(
    string EntryType,
    string TitleVi,
    string TitleEn,
    string? Slug,
    string? SummaryVi,
    string? SummaryEn,
    string? Formula,
    string? ImageUrl,
    string? VideoEmbedUrl,
    ExtraDataDto? ExtraData,
    bool IsPublished = false);

public sealed record QuizSubmissionRequest(
    long? QuizQuestionId,
    long? LessonId,
    long? TopicId,
    long? SessionId,
    string AssessmentStage,
    string? SubmittedAnswerJson,
    int DurationSeconds);

public sealed record SurveyRequest(
    long? SessionId,
    int? VisualHelpfulRating,
    int? BilingualClarityRating,
    int? EngagementRating,
    string? Comment);

public sealed record LearningLogRequest(
    long SessionId,
    long? LessonId,
    long? KnowledgeEntryId,
    string InteractionType,
    string? MetadataJson);

public sealed record QuizCreateRequest(
    long? LessonId,
    long? TopicId,
    string PromptVi,
    string? PromptEn,
    string InteractionType,
    string Difficulty,
    string InteractionConfigJson,
    string CorrectAnswerJson,
    string? HintVi,
    string? HintEn,
    string? FeedbackVi,
    string? FeedbackEn,
    int Points = 1,
    bool IsPublished = false);

public sealed record GameTemplatePresetRequest(
    string PresetKey,
    string NameVi,
    string NameEn,
    string InteractionType,
    string ConfigJson,
    string AnswerJson,
    bool IsPublished = true);
