using System.Text;
using ChemLens.DAL;
using ChemLens.Entities;
using ChemLens.Shared;
using Microsoft.EntityFrameworkCore;

namespace ChemLens.BLL.Services;

public sealed class AnalyticsService
{
    private readonly ChemLensDbContext _context;

    public AnalyticsService(ChemLensDbContext context) => _context = context;

    public Task<IReadOnlyList<AssessmentAggregate>> GetPrePostSummaryAsync(
        long? topicId,
        long? lessonId,
        CancellationToken cancellationToken = default) =>
        GetPrePostSummaryAsync(topicId, lessonId, null, null, cancellationToken);

    public async Task<IReadOnlyList<AssessmentAggregate>> GetPrePostSummaryAsync(
        long? topicId,
        long? lessonId,
        long? batchId,
        long? provisionedByUserId,
        CancellationToken cancellationToken)
    {
        var query = _context.QuizAttempts.AsNoTracking()
            .Where(a => a.AssessmentStage == "pre_test" || a.AssessmentStage == "post_test");
        if (topicId.HasValue)
            query = query.Where(a => a.TopicId == topicId);
        if (lessonId.HasValue)
            query = query.Where(a => a.LessonId == lessonId);
        if (batchId.HasValue)
            query = query.Where(a => a.BatchId == batchId);
        if (provisionedByUserId.HasValue)
            query = query.Where(a =>
                a.User != null &&
                a.User.CreatedByUserId == provisionedByUserId);

        var rows = await query
            .GroupBy(a => a.AssessmentStage)
            .Select(g => new
            {
                Stage = g.Key,
                Count = g.Count(),
                AverageScore = g.Average(a => a.Score) ?? 0m,
                AverageCorrectRate = g.Average(a =>
                    a.TotalQuestions == 0
                        ? 0m
                        : (decimal)a.CorrectCount / a.TotalQuestions)
            })
            .ToListAsync(cancellationToken);

        return rows.Select(row => new AssessmentAggregate(
            row.Stage == "pre_test" ? AssessmentStage.PreTest : AssessmentStage.PostTest,
            row.Count,
            Math.Round(row.AverageScore, 2),
            Math.Round(row.AverageCorrectRate, 4))).ToList();
    }

    public async Task<byte[]> ExportAttemptsCsvAsync(
        CancellationToken cancellationToken = default)
    {
        var rows = await _context.QuizAttempts.AsNoTracking()
            .Include(a => a.Lesson)
            .Include(a => a.Topic)
            .OrderBy(a => a.SubmittedAt)
            .Select(a => new
            {
                StudentCode = a.User != null ? a.User.StudentCode : null,
                FullName = a.User != null ? a.User.FullName : null,
                ProvisionedBy = a.User != null && a.User.CreatedByUser != null
                    ? a.User.CreatedByUser.FullName
                    : null,
                a.AssessmentStage,
                TopicTitle = a.Topic != null ? a.Topic.TitleVi : null,
                LessonTitle = a.Lesson != null ? a.Lesson.TitleVi : null,
                a.Score,
                a.CorrectCount,
                a.TotalQuestions,
                a.DurationSeconds,
                a.SubmittedAt
            })
            .ToListAsync(cancellationToken);

        var headers = new[]
        {
            "StudentCode", "FullName", "ProvisionedBy", "AssessmentStage",
            "TopicTitle", "LessonTitle", "Score", "CorrectCount",
            "TotalQuestions", "DurationSeconds", "SubmittedAt"
        };
        var csv = new StringBuilder();
        csv.AppendLine(string.Join(",", headers));

        foreach (var row in rows)
        {
            var cells = new[]
            {
                row.StudentCode,
                row.FullName,
                row.ProvisionedBy,
                row.AssessmentStage,
                row.TopicTitle,
                row.LessonTitle,
                row.Score?.ToString("0.00"),
                row.CorrectCount.ToString(),
                row.TotalQuestions.ToString(),
                row.DurationSeconds?.ToString(),
                row.SubmittedAt.ToString("O")
            };
            csv.AppendLine(string.Join(",", cells.Select(EscapeCsvCell)));
        }

        var bom = new byte[] { 0xEF, 0xBB, 0xBF };
        return bom.Concat(new UTF8Encoding(false).GetBytes(csv.ToString())).ToArray();
    }

    public async Task<byte[]> ExportSurveysCsvAsync(
        CancellationToken cancellationToken = default)
    {
        var rows = await _context.FeedbackSurveys.AsNoTracking()
            .Include(s => s.ProvisionedByUser)
            .OrderBy(s => s.SubmittedAt)
            .Select(s => new
            {
                ProvisionedBy = s.ProvisionedByUser != null ? s.ProvisionedByUser.FullName : null,
                s.VisualHelpfulRating,
                s.BilingualClarityRating,
                s.EngagementRating,
                s.Comment,
                s.SubmittedAt
            })
            .ToListAsync(cancellationToken);

        var csv = new StringBuilder();
        csv.AppendLine("ProvisionedBy,VisualHelpfulRating,BilingualClarityRating,EngagementRating,Comment,SubmittedAt");
        foreach (var row in rows)
        {
            var cells = new[]
            {
                row.ProvisionedBy,
                row.VisualHelpfulRating?.ToString(),
                row.BilingualClarityRating?.ToString(),
                row.EngagementRating?.ToString(),
                row.Comment,
                row.SubmittedAt.ToString("O")
            };
            csv.AppendLine(string.Join(",", cells.Select(EscapeCsvCell)));
        }

        var bom = new byte[] { 0xEF, 0xBB, 0xBF };
        return bom.Concat(new UTF8Encoding(false).GetBytes(csv.ToString())).ToArray();
    }

    private static string EscapeCsvCell(string? value)
    {
        var escaped = value ?? string.Empty;
        if (escaped.Length > 0 && "=+-@".Contains(escaped[0]))
            escaped = "'" + escaped;

        if (escaped.Contains(',') || escaped.Contains('"') || escaped.Contains('\n') || escaped.Contains('\r'))
            escaped = "\"" + escaped.Replace("\"", "\"\"") + "\"";

        return escaped;
    }
}
