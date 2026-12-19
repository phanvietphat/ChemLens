using System.Text.Json;
using ChemLens.BLL.Dtos;
using ChemLens.BLL.Infrastructure;
using ChemLens.DAL;
using ChemLens.Entities;
using ChemLens.Shared;
using Microsoft.EntityFrameworkCore;

namespace ChemLens.BLL.Services;

public sealed class KnowledgeEntryService
{
    private readonly ChemLensDbContext _context;
    private readonly IDomainEventPublisher _eventPublisher;

    public KnowledgeEntryService(ChemLensDbContext context, IDomainEventPublisher eventPublisher)
    {
        _context = context;
        _eventPublisher = eventPublisher;
    }

    public async Task<KnowledgeEntry?> GetBySlugAsync(
        string slug,
        bool includeDrafts,
        CancellationToken cancellationToken = default)
    {
        var query = _context.KnowledgeEntries.AsNoTracking().Where(e => e.Slug == slug);
        if (!includeDrafts)
            query = query.Where(e => e.IsPublished);
        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<KnowledgeEntry>> SearchAsync(
        string? entryType,
        string? search,
        bool includeDrafts,
        CancellationToken cancellationToken = default)
    {
        var query = _context.KnowledgeEntries.AsNoTracking();
        if (!includeDrafts)
            query = query.Where(e => e.IsPublished);
        if (!string.IsNullOrWhiteSpace(entryType))
            query = query.Where(e => e.EntryType == entryType);
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(e =>
                EF.Functions.ILike(e.TitleVi, $"%{search}%") ||
                EF.Functions.ILike(e.TitleEn ?? string.Empty, $"%{search}%") ||
                EF.Functions.ILike(e.Formula ?? string.Empty, $"%{search}%"));
        }
        return await query.OrderBy(e => e.TitleVi).ToListAsync(cancellationToken);
    }

    public async Task<KnowledgeEntry> CreateAsync(
        KnowledgeEntryCreateRequest request,
        long authorUserId,
        CancellationToken cancellationToken = default)
    {
        var entry = new KnowledgeEntry
        {
            AuthorUserId = authorUserId,
            EntryType = request.EntryType,
            TitleVi = request.TitleVi.Trim(),
            TitleEn = request.TitleEn.Trim(),
            Slug = string.IsNullOrWhiteSpace(request.Slug)
                ? SlugGenerator.Generate(request.TitleEn)
                : SlugGenerator.Generate(request.Slug),
            SummaryVi = request.SummaryVi?.Trim(),
            SummaryEn = request.SummaryEn?.Trim(),
            Formula = request.Formula?.Trim(),
            ImageUrl = request.ImageUrl?.Trim(),
            VideoEmbedUrl = request.VideoEmbedUrl?.Trim(),
            ExtraDataJson = request.ExtraData is null
                ? null
                : JsonHelper.Serialize(request.ExtraData),
            IsPublished = request.IsPublished
        };

        _context.KnowledgeEntries.Add(entry);
        await _context.SaveChangesAsync(cancellationToken);

        if (entry.IsPublished)
        {
            await _eventPublisher.PublishAsync(
                new ContentPublishedEvent("knowledge_entry", entry.Id, authorUserId, DateTimeOffset.UtcNow),
                cancellationToken);
        }

        return entry;
    }

    public async Task<KnowledgeEntry?> UpdateAsync(
        long id,
        KnowledgeEntryCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        var entry = await _context.KnowledgeEntries.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (entry is null) return null;
        entry.EntryType = request.EntryType;
        entry.TitleVi = request.TitleVi.Trim();
        entry.TitleEn = request.TitleEn.Trim();
        entry.SummaryVi = request.SummaryVi?.Trim();
        entry.SummaryEn = request.SummaryEn?.Trim();
        entry.Formula = request.Formula?.Trim();
        entry.ImageUrl = request.ImageUrl?.Trim();
        entry.VideoEmbedUrl = request.VideoEmbedUrl?.Trim();
        entry.ExtraDataJson = request.ExtraData is null ? null : JsonHelper.Serialize(request.ExtraData);
        entry.IsPublished = request.IsPublished;
        await _context.SaveChangesAsync(cancellationToken);
        return entry;
    }
}

public sealed class SurveyService
{
    private readonly ChemLensDbContext _context;

    public SurveyService(ChemLensDbContext context) => _context = context;

    public async Task<FeedbackSurvey> SubmitAsync(
        SurveyRequest request,
        long? userId,
        CancellationToken cancellationToken = default)
    {
        var survey = new FeedbackSurvey
        {
            SessionId = request.SessionId,
            UserId = userId,
            VisualHelpfulRating = request.VisualHelpfulRating is null
                ? null
                : (short)request.VisualHelpfulRating.Value,
            BilingualClarityRating = request.BilingualClarityRating is null
                ? null
                : (short)request.BilingualClarityRating.Value,
            EngagementRating = request.EngagementRating is null
                ? null
                : (short)request.EngagementRating.Value,
            Comment = request.Comment?.Trim()
        };

        _context.FeedbackSurveys.Add(survey);
        await _context.SaveChangesAsync(cancellationToken);
        return survey;
    }
}

public sealed class QuizService
{
    private readonly ChemLensDbContext _context;
    private readonly PermissionService _permissionService;
    private readonly IDomainEventPublisher _eventPublisher;

    public QuizService(
        ChemLensDbContext context,
        PermissionService permissionService,
        IDomainEventPublisher eventPublisher)
    {
        _context = context;
        _permissionService = permissionService;
        _eventPublisher = eventPublisher;
    }

    public async Task<ApiResponse<QuizSubmissionResult>> SubmitAsync(
        QuizSubmissionRequest request,
        long? userId,
        CancellationToken cancellationToken = default)
    {
        var session = request.SessionId.HasValue
            ? await _context.StudentSessions.AsNoTracking()
                .FirstOrDefaultAsync(s =>
                    s.Id == request.SessionId.Value && s.EndedAt == null,
                    cancellationToken)
            : null;

        if (request.AssessmentStage == "practice")
        {
            if (userId is null && session is not { IsGuest: true })
                return ApiResponse.Fail<QuizSubmissionResult>("Guest practice requires a guest session.");
        }
        else
        {
            if (userId is null)
                return ApiResponse.Fail<QuizSubmissionResult>("Official assessments require a Student account.");

            var user = await _context.Users.AsNoTracking()
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId.Value, cancellationToken);
            if (user is null || user.Role.Name != Roles.Student)
                return ApiResponse.Fail<QuizSubmissionResult>("Official assessments require a Student account.");

            if (!await _permissionService.HasPermissionAsync(
                userId.Value,
                Permissions.QuizTakeOfficial,
                cancellationToken))
                return ApiResponse.Fail<QuizSubmissionResult>("quiz.take_official permission is required.");

            if (request.QuizQuestionId.HasValue &&
                await _context.QuizAttempts.AnyAsync(attempt =>
                    attempt.UserId == userId &&
                    attempt.QuizQuestionId == request.QuizQuestionId &&
                    attempt.AssessmentStage == request.AssessmentStage,
                    cancellationToken))
                return ApiResponse.Fail<QuizSubmissionResult>(
                    "Official assessment attempt limit reached.");
        }

        QuizQuestion? question = null;
        if (request.QuizQuestionId.HasValue)
        {
            question = await _context.QuizQuestions.AsNoTracking()
                .FirstOrDefaultAsync(q =>
                    q.Id == request.QuizQuestionId.Value && q.IsPublished,
                    cancellationToken);
        }

        var grading = question is null
            ? new GradeResult(true, 0, 0, 1, null)
            : Grade(question, request.SubmittedAnswerJson);

        var attempt = new QuizAttempt
        {
            SessionId = session?.Id,
            UserId = userId,
            BatchId = userId is null
                ? null
                : await _context.Users.AsNoTracking()
                    .Where(user => user.Id == userId.Value)
                    .Select(user => user.BatchId)
                    .FirstOrDefaultAsync(cancellationToken),
            QuizQuestionId = question?.Id,
            LessonId = request.LessonId,
            TopicId = request.TopicId,
            AssessmentStage = request.AssessmentStage,
            SubmittedAnswerJson = string.IsNullOrWhiteSpace(request.SubmittedAnswerJson)
                ? null
                : request.SubmittedAnswerJson,
            Score = grading.Score,
            CorrectCount = grading.CorrectCount,
            TotalQuestions = grading.TotalQuestions,
            DurationSeconds = request.DurationSeconds,
            IsCorrect = grading.IsCorrect,
            FeedbackText = grading.Feedback
        };

        _context.QuizAttempts.Add(attempt);
        await _context.SaveChangesAsync(cancellationToken);

        await _eventPublisher.PublishAsync(
            new QuizAttemptSubmittedEvent(
                attempt.Id,
                userId,
                request.LessonId,
                ParseStage(request.AssessmentStage),
                grading.Score,
                DateTimeOffset.UtcNow),
            cancellationToken);

        return ApiResponse.Ok(new QuizSubmissionResult(
            attempt.Id,
            grading.IsCorrect,
            grading.Score,
            grading.CorrectCount,
            grading.TotalQuestions,
            grading.Feedback));
    }

    public async Task<QuizQuestion> CreateAsync(
        QuizCreateRequest request,
        long authorUserId,
        CancellationToken cancellationToken = default)
    {
        if (request.LessonId is null && request.TopicId is null)
            throw new ArgumentException("A lesson or topic is required.", nameof(request));

        var question = new QuizQuestion
        {
            LessonId = request.LessonId,
            TopicId = request.TopicId,
            AuthorUserId = authorUserId,
            PromptVi = request.PromptVi.Trim(),
            PromptEn = request.PromptEn?.Trim(),
            InteractionType = request.InteractionType,
            Difficulty = request.Difficulty,
            InteractionConfigJson = request.InteractionConfigJson,
            CorrectAnswerJson = request.CorrectAnswerJson,
            HintVi = request.HintVi?.Trim(),
            HintEn = request.HintEn?.Trim(),
            FeedbackVi = request.FeedbackVi?.Trim(),
            FeedbackEn = request.FeedbackEn?.Trim(),
            Points = request.Points,
            IsPublished = request.IsPublished
        };

        _context.QuizQuestions.Add(question);
        await _context.SaveChangesAsync(cancellationToken);
        return question;
    }

    public async Task<QuizQuestion?> UpdateAsync(
        long id,
        QuizCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        var question = await _context.QuizQuestions.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (question is null) return null;
        question.LessonId = request.LessonId;
        question.TopicId = request.TopicId;
        question.PromptVi = request.PromptVi.Trim();
        question.PromptEn = request.PromptEn?.Trim();
        question.InteractionType = request.InteractionType;
        question.Difficulty = request.Difficulty;
        question.InteractionConfigJson = request.InteractionConfigJson;
        question.CorrectAnswerJson = request.CorrectAnswerJson;
        question.HintVi = request.HintVi?.Trim();
        question.HintEn = request.HintEn?.Trim();
        question.FeedbackVi = request.FeedbackVi?.Trim();
        question.FeedbackEn = request.FeedbackEn?.Trim();
        question.Points = request.Points;
        question.IsPublished = request.IsPublished;
        await _context.SaveChangesAsync(cancellationToken);
        return question;
    }

    public async Task<IReadOnlyList<GameTemplatePresetDto>> GetPublishedTemplatesAsync(
        CancellationToken cancellationToken = default)
    {
        var presets = await _context.GameTemplatePresets.AsNoTracking()
            .Where(p => p.IsPublished)
            .OrderBy(p => p.PresetKey)
            .ToListAsync(cancellationToken);

        return presets.Select(p => new GameTemplatePresetDto(
            p.Id,
            p.PresetKey,
            p.NameVi,
            p.NameEn,
            p.InteractionType,
            p.ConfigJson,
            p.AnswerJson,
            p.IsPublished)).ToList();
    }

    public async Task<IReadOnlyList<GameTemplatePresetDto>> GetTemplatesAsync(
        CancellationToken cancellationToken = default)
    {
        var presets = await _context.GameTemplatePresets.AsNoTracking()
            .OrderBy(p => p.PresetKey)
            .ToListAsync(cancellationToken);
        return presets.Select(p => new GameTemplatePresetDto(
            p.Id, p.PresetKey, p.NameVi, p.NameEn, p.InteractionType,
            p.ConfigJson, p.AnswerJson, p.IsPublished)).ToList();
    }

    public async Task<GameTemplatePresetDto?> GetTemplateAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        var preset = await _context.GameTemplatePresets.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        return preset is null ? null : new GameTemplatePresetDto(
            preset.Id, preset.PresetKey, preset.NameVi, preset.NameEn, preset.InteractionType,
            preset.ConfigJson, preset.AnswerJson, preset.IsPublished);
    }

    public async Task<GameTemplatePresetDto> CreateTemplateAsync(
        GameTemplatePresetRequest request,
        CancellationToken cancellationToken = default)
    {
        var preset = new GameTemplatePreset
        {
            PresetKey = request.PresetKey.Trim(),
            NameVi = request.NameVi.Trim(),
            NameEn = request.NameEn.Trim(),
            InteractionType = request.InteractionType.Trim(),
            ConfigJson = request.ConfigJson,
            AnswerJson = request.AnswerJson,
            IsPublished = request.IsPublished
        };
        _context.GameTemplatePresets.Add(preset);
        await _context.SaveChangesAsync(cancellationToken);
        return (await GetTemplateAsync(preset.Id, cancellationToken))!;
    }

    public async Task<GameTemplatePresetDto?> UpdateTemplateAsync(
        long id,
        GameTemplatePresetRequest request,
        CancellationToken cancellationToken = default)
    {
        var preset = await _context.GameTemplatePresets
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (preset is null) return null;
        preset.PresetKey = request.PresetKey.Trim();
        preset.NameVi = request.NameVi.Trim();
        preset.NameEn = request.NameEn.Trim();
        preset.InteractionType = request.InteractionType.Trim();
        preset.ConfigJson = request.ConfigJson;
        preset.AnswerJson = request.AnswerJson;
        preset.IsPublished = request.IsPublished;
        await _context.SaveChangesAsync(cancellationToken);
        return await GetTemplateAsync(id, cancellationToken);
    }

    public async Task<bool> DeleteTemplateAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        var preset = await _context.GameTemplatePresets
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (preset is null) return false;
        _context.GameTemplatePresets.Remove(preset);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<QuizResponseDto>> GetPublishedAsync(
        long? topicId,
        long? lessonId,
        string? difficulty,
        CancellationToken cancellationToken = default)
    {
        var query = _context.QuizQuestions.AsNoTracking().Where(q => q.IsPublished);
        if (topicId.HasValue)
            query = query.Where(q => q.TopicId == topicId);
        if (lessonId.HasValue)
            query = query.Where(q => q.LessonId == lessonId);
        if (!string.IsNullOrWhiteSpace(difficulty))
            query = query.Where(q => q.Difficulty == difficulty);

        var questions = await query.OrderBy(q => q.Id).ToListAsync(cancellationToken);
        return questions.Select(q => new QuizResponseDto(
            q.Id,
            q.LessonId,
            q.TopicId,
            q.PromptVi,
            q.PromptEn,
            q.InteractionType,
            q.Difficulty,
            q.InteractionConfigJson,
            q.HintVi,
            q.HintEn,
            q.FeedbackVi,
            q.FeedbackEn,
            q.Points,
            q.IsPublished)).ToList();
    }

    public async Task<StudentProgressDto> GetProgressAsync(
        long userId,
        CancellationToken cancellationToken = default)
    {
        var attempts = await _context.QuizAttempts
            .AsNoTracking()
            .Where(attempt => attempt.UserId == userId)
            .OrderByDescending(attempt => attempt.SubmittedAt)
            .Take(100)
            .ToListAsync(cancellationToken);

        var completedLessons = attempts
            .Where(attempt => attempt.LessonId.HasValue)
            .Select(attempt => attempt.LessonId!.Value)
            .Distinct()
            .Count();
        var completedQuizzes = attempts
            .Where(attempt => attempt.QuizQuestionId.HasValue)
            .Select(attempt => attempt.QuizQuestionId!.Value)
            .Distinct()
            .Count();
        var averageScore = attempts.Count == 0
            ? 0m
            : attempts.Average(attempt => attempt.Score ?? 0m);

        var attemptDtos = attempts.Select(attempt =>
            new StudentProgressAttemptDto(
                attempt.Id,
                attempt.AssessmentStage,
                attempt.Score,
                attempt.IsCorrect,
                attempt.LessonId,
                attempt.TopicId,
                attempt.SubmittedAt)).ToList();

        return new StudentProgressDto(
            completedLessons,
            completedQuizzes,
            decimal.Round(averageScore, 2),
            attemptDtos);
    }

    private static AssessmentStage ParseStage(string stage) =>
        stage switch
        {
            "pre_test" => AssessmentStage.PreTest,
            "post_test" => AssessmentStage.PostTest,
            _ => AssessmentStage.Practice
        };

    private static GradeResult Grade(QuizQuestion question, string? submittedJson)
    {
        using var submitted = ParseJson(submittedJson);
        using var correct = ParseJson(question.CorrectAnswerJson);
        if (submitted is null || correct is null)
            return new GradeResult(false, 0, 0, question.Points == 0 ? 1 : question.Points, "Answer could not be validated.");

        bool isCorrect = question.InteractionType switch
        {
            "mcq" => submitted.RootElement.TryGetProperty("selectedKey", out var key) &&
                     correct.RootElement.TryGetProperty("correctKey", out var correctKey) &&
                     string.Equals(key.GetString(), correctKey.GetString(), StringComparison.Ordinal),
            "matching" => MatchPairs(submitted.RootElement, correct.RootElement),
            "fill_blank" => submitted.RootElement.TryGetProperty("value", out var value) &&
                            correct.RootElement.TryGetProperty("correctValue", out var correctValue) &&
                            string.Equals(value.GetString()?.Trim(), correctValue.GetString()?.Trim(), StringComparison.OrdinalIgnoreCase),
            "mini_lab" => (submitted.RootElement.TryGetProperty("targetReagentId", out var reagent) ||
                           submitted.RootElement.TryGetProperty("selectedReagentId", out reagent)) &&
                          correct.RootElement.TryGetProperty("targetReagentId", out var target) &&
                          string.Equals(reagent.GetString(), target.GetString(), StringComparison.Ordinal),
            _ => false
        };

        var total = question.InteractionType == "matching" ? CountPairs(correct.RootElement) : 1;
        var correctCount = isCorrect ? total : 0;
        var score = total == 0 ? 0m : Math.Round((decimal)correctCount / total * question.Points, 2);
        return new GradeResult(isCorrect, score, correctCount, total, isCorrect
            ? question.FeedbackVi
            : "Answer is incorrect.");
    }

    private static JsonDocument? ParseJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;
        try
        {
            return JsonDocument.Parse(json);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static bool MatchPairs(JsonElement submitted, JsonElement correct)
    {
        if (!submitted.TryGetProperty("pairs", out var submittedPairs) ||
            !correct.TryGetProperty("pairs", out var correctPairs))
            return false;

        var submittedSet = submittedPairs.EnumerateArray()
            .Select(pair => (
                pair.TryGetProperty("leftId", out var left) ? left.GetString() : null,
                pair.TryGetProperty("rightId", out var right) ? right.GetString() : null))
            .ToHashSet();

        var correctSet = correctPairs.EnumerateArray()
            .Select(pair => (
                pair.TryGetProperty("leftId", out var left) ? left.GetString() : null,
                pair.TryGetProperty("rightId", out var right) ? right.GetString() : null))
            .ToHashSet();

        return submittedSet.SetEquals(correctSet);
    }

    private static int CountPairs(JsonElement correct) =>
        correct.TryGetProperty("pairs", out var pairs) ? pairs.GetArrayLength() : 1;

    private sealed record GradeResult(
        bool IsCorrect,
        decimal Score,
        int CorrectCount,
        int TotalQuestions,
        string? Feedback);
}
