using System.Text.Json;
using ChemLens.BLL.Dtos;
using ChemLens.DAL;
using ChemLens.Shared;
using Microsoft.EntityFrameworkCore;

namespace ChemLens.BLL.Services;

public sealed class TeachingManagementService
{
    private readonly ChemLensDbContext _context;

    public TeachingManagementService(ChemLensDbContext context) =>
        _context = context;

    public async Task<ApiResponse<object>> PublishAsync(
        string entity,
        long id,
        bool isPublished,
        CancellationToken cancellationToken = default)
    {
        switch (entity.ToLowerInvariant())
        {
            case "lesson":
                var lesson = await _context.Lessons.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
                if (lesson is null) return ApiResponse.Fail<object>("Lesson not found.");
                lesson.IsPublished = isPublished;
                break;
            case "entry":
            case "knowledge-entry":
                var entry = await _context.KnowledgeEntries.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
                if (entry is null) return ApiResponse.Fail<object>("Knowledge entry not found.");
                entry.IsPublished = isPublished;
                break;
            case "quiz":
            case "question":
                var quiz = await _context.QuizQuestions.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
                if (quiz is null) return ApiResponse.Fail<object>("Quiz not found.");
                quiz.IsPublished = isPublished;
                break;
            case "topic":
                var topic = await _context.Topics.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
                if (topic is null) return ApiResponse.Fail<object>("Topic not found.");
                topic.IsPublished = isPublished;
                break;
            default:
                return ApiResponse.Fail<object>("Unsupported content type.");
        }
        await _context.SaveChangesAsync(cancellationToken);
        return ApiResponse.Ok<object>(new { id, isPublished });
    }

    public async Task<ApiResponse<object>> DeleteAsync(
        string entity,
        long id,
        CancellationToken cancellationToken = default)
    {
        switch (entity.ToLowerInvariant())
        {
            case "lesson":
                var lesson = await _context.Lessons.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
                if (lesson is null) return ApiResponse.Fail<object>("Lesson not found.");
                _context.Lessons.Remove(lesson);
                break;
            case "entry":
            case "knowledge-entry":
                var entry = await _context.KnowledgeEntries.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
                if (entry is null) return ApiResponse.Fail<object>("Knowledge entry not found.");
                _context.KnowledgeEntries.Remove(entry);
                break;
            case "quiz":
            case "question":
                var quiz = await _context.QuizQuestions.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
                if (quiz is null) return ApiResponse.Fail<object>("Quiz not found.");
                _context.QuizQuestions.Remove(quiz);
                break;
            case "topic":
                var topic = await _context.Topics.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
                if (topic is null) return ApiResponse.Fail<object>("Topic not found.");
                _context.Topics.Remove(topic);
                break;
            default:
                return ApiResponse.Fail<object>("Unsupported content type.");
        }
        await _context.SaveChangesAsync(cancellationToken);
        return ApiResponse.Ok<object>(new { id, deleted = true });
    }
}
