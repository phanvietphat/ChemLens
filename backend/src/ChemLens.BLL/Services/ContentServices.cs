using System.Text.Json;
using ChemLens.BLL.Dtos;
using ChemLens.BLL.Infrastructure;
using ChemLens.DAL;
using ChemLens.DAL.Repositories;
using ChemLens.Entities;
using ChemLens.Shared;
using Microsoft.EntityFrameworkCore;
using System.IO.Compression;
using System.Xml.Linq;

namespace ChemLens.BLL.Services;

public sealed class SessionService
{
    private readonly ChemLensDbContext _context;

    public SessionService(ChemLensDbContext context) => _context = context;

    public async Task<StudentSession> StartAsync(
        long? userId,
        string languageCode,
        short? grade,
        CancellationToken cancellationToken = default)
    {
        var session = new StudentSession
        {
            UserId = userId,
            IsGuest = userId is null,
            LanguageCode = languageCode is "vi" or "en" ? languageCode : "vi",
            Grade = grade
        };
        _context.StudentSessions.Add(session);
        await _context.SaveChangesAsync(cancellationToken);
        return session;
    }

    public async Task RecordLogAsync(
        LearningLogRequest request,
        long? userId,
        CancellationToken cancellationToken = default)
    {
        var allowed = new HashSet<string>
        {
            "open_lesson", "inspect_entry", "play_step_by_step", "view_hint",
            "watch_video_segment", "complete_matching", "run_mini_lab"
        };
        if (!allowed.Contains(request.InteractionType))
            throw new ArgumentException("Unsupported learning interaction.", nameof(request));

        _context.LearningLogs.Add(new LearningLog
        {
            SessionId = request.SessionId,
            UserId = userId,
            LessonId = request.LessonId,
            KnowledgeEntryId = request.KnowledgeEntryId,
            InteractionType = request.InteractionType,
            MetadataJson = string.IsNullOrWhiteSpace(request.MetadataJson)
                ? "{}"
                : request.MetadataJson
        });
        await _context.SaveChangesAsync(cancellationToken);
    }
}

public sealed class TopicService
{
    private readonly ChemLensDbContext _context;

    public TopicService(ChemLensDbContext context) => _context = context;

    public async Task<IReadOnlyList<Topic>> GetPublishedAsync(
        short? grade,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Topics.AsNoTracking().Where(t => t.IsPublished);
        if (grade.HasValue)
            query = query.Where(t => t.Grade == grade);
        return await query.OrderBy(t => t.Id).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Topic>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _context.Topics.AsNoTracking()
            .OrderBy(topic => topic.Grade)
            .ThenBy(topic => topic.Id)
            .ToListAsync(cancellationToken);

    public async Task<Topic> CreateAsync(
        TopicCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        var topic = new Topic
        {
            TitleVi = request.TitleVi.Trim(),
            TitleEn = request.TitleEn.Trim(),
            Slug = string.IsNullOrWhiteSpace(request.Slug)
                ? SlugGenerator.Generate(request.TitleEn)
                : SlugGenerator.Generate(request.Slug),
            Grade = (short)request.Grade,
            SummaryVi = request.SummaryVi?.Trim(),
            SummaryEn = request.SummaryEn?.Trim(),
            IsPublished = request.IsPublished
        };
        _context.Topics.Add(topic);
        await _context.SaveChangesAsync(cancellationToken);
        return topic;
    }

    public async Task<Topic?> UpdateAsync(
        long id,
        TopicCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        var topic = await _context.Topics.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (topic is null) return null;
        topic.TitleVi = request.TitleVi.Trim();
        topic.TitleEn = request.TitleEn.Trim();
        topic.Grade = (short)request.Grade;
        topic.SummaryVi = request.SummaryVi?.Trim();
        topic.SummaryEn = request.SummaryEn?.Trim();
        topic.IsPublished = request.IsPublished;
        await _context.SaveChangesAsync(cancellationToken);
        return topic;
    }

    public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var topic = await _context.Topics.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (topic is null) return false;
        _context.Topics.Remove(topic);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}

public sealed class LessonService
{
    private readonly ChemLensDbContext _context;
    private readonly ILessonRepository _repository;
    private readonly IDomainEventPublisher _eventPublisher;

    public LessonService(
        ChemLensDbContext context,
        ILessonRepository repository,
        IDomainEventPublisher eventPublisher)
    {
        _context = context;
        _repository = repository;
        _eventPublisher = eventPublisher;
    }

    public Task<Lesson?> GetAsync(
        long id,
        bool includeDrafts,
        CancellationToken cancellationToken = default) =>
        includeDrafts
            ? _context.Lessons.AsNoTracking()
                .Include(l => l.Topic)
                .Include(l => l.LessonEntries)
                .ThenInclude(le => le.KnowledgeEntry)
                .FirstOrDefaultAsync(l => l.Id == id, cancellationToken)
            : _repository.GetPublishedDetailAsync(id, cancellationToken);

    public Task<IReadOnlyList<Lesson>> GetByTopicAsync(
        long topicId,
        bool includeDrafts,
        CancellationToken cancellationToken = default) =>
        _repository.GetByTopicAsync(topicId, includeDrafts, cancellationToken);

    public async Task<Lesson> CreateAsync(
        LessonCreateRequest request,
        long authorUserId,
        CancellationToken cancellationToken = default)
    {
        var lesson = new Lesson
        {
            TopicId = request.TopicId,
            AuthorUserId = authorUserId,
            TitleVi = request.TitleVi.Trim(),
            TitleEn = request.TitleEn.Trim(),
            Slug = string.IsNullOrWhiteSpace(request.Slug)
                ? SlugGenerator.Generate(request.TitleEn)
                : SlugGenerator.Generate(request.Slug),
            Grade = request.Grade is null ? null : (short)request.Grade.Value,
            SummaryVi = request.SummaryVi?.Trim(),
            SummaryEn = request.SummaryEn?.Trim(),
            AnalogyJson = SerializeOptional(request.Analogy),
            StepsJson = SerializeOptional(request.Steps),
            VisualSceneJson = SerializeOptional(request.VisualScene),
            MediaJson = SerializeOptional(request.Media),
            ContentBlocksJson = SerializeOptional(request.ContentBlocks),
            IsPublished = request.IsPublished
        };
        _context.Lessons.Add(lesson);
        await _context.SaveChangesAsync(cancellationToken);

        if (lesson.IsPublished)
        {
            await _eventPublisher.PublishAsync(
                new ContentPublishedEvent("lesson", lesson.Id, authorUserId, DateTimeOffset.UtcNow),
                cancellationToken);
        }
        return lesson;
    }

    public async Task<Lesson?> UpdateAsync(
        long id,
        LessonCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        var lesson = await _context.Lessons.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (lesson is null) return null;
        lesson.TopicId = request.TopicId;
        lesson.TitleVi = request.TitleVi.Trim();
        lesson.TitleEn = request.TitleEn.Trim();
        lesson.Grade = request.Grade is null ? null : (short)request.Grade.Value;
        lesson.SummaryVi = request.SummaryVi?.Trim();
        lesson.SummaryEn = request.SummaryEn?.Trim();
        lesson.AnalogyJson = SerializeOptional(request.Analogy);
        lesson.StepsJson = SerializeOptional(request.Steps);
        lesson.VisualSceneJson = SerializeOptional(request.VisualScene);
        lesson.MediaJson = SerializeOptional(request.Media);
        lesson.ContentBlocksJson = SerializeOptional(request.ContentBlocks);
        lesson.IsPublished = request.IsPublished;
        await _context.SaveChangesAsync(cancellationToken);
        return lesson;
    }

    public async Task<Lesson> ImportDocxAsync(
        Stream docxStream,
        long topicId,
        string titleVi,
        string titleEn,
        int? grade,
        long authorUserId,
        CancellationToken cancellationToken = default)
    {
        using var archive = new ZipArchive(docxStream, ZipArchiveMode.Read, leaveOpen: true);
        var documentEntry = archive.GetEntry("word/document.xml")
            ?? throw new ArgumentException("The uploaded file is not a valid DOCX document.", nameof(docxStream));
        using var documentStream = documentEntry.Open();
        var document = XDocument.Load(documentStream);
        XNamespace w = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";

        var blocks = document.Descendants(w + "p")
            .Select(paragraph =>
            {
                var text = string.Concat(paragraph.Descendants(w + "t").Select(textElement => textElement.Value)).Trim();
                if (string.IsNullOrWhiteSpace(text))
                    return null;
                var style = paragraph.Descendants(w + "pStyle")
                    .Select(styleElement => styleElement.Attribute(w + "val")?.Value)
                    .FirstOrDefault();
                var isHeading = style?.Contains("Heading", StringComparison.OrdinalIgnoreCase) == true;
                return new ContentBlockDto
                {
                    Id = $"docx-{Guid.NewGuid():N}",
                    Type = text.StartsWith("[CALLOUT]", StringComparison.OrdinalIgnoreCase)
                        ? "callout"
                        : isHeading ? "heading" : "paragraph",
                    TextVi = text.StartsWith("[CALLOUT]", StringComparison.OrdinalIgnoreCase)
                        ? text["[CALLOUT]".Length..].Trim()
                        : text
                };
            })
            .Where(block => block is not null)
            .Cast<ContentBlockDto>()
            .ToList();

        var lesson = new Lesson
        {
            TopicId = topicId,
            AuthorUserId = authorUserId,
            TitleVi = titleVi.Trim(),
            TitleEn = titleEn.Trim(),
            Slug = SlugGenerator.Generate(titleEn),
            Grade = grade is null ? null : (short)grade.Value,
            ContentBlocksJson = SerializeOptional(blocks),
            IsPublished = false
        };
        _context.Lessons.Add(lesson);
        await _context.SaveChangesAsync(cancellationToken);
        return lesson;
    }

    private static string? SerializeOptional<T>(T? value) where T : class =>
        value is null ? null : JsonHelper.Serialize(value);
}
