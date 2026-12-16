using ChemLens.BLL.Dtos;
using ChemLens.DAL;
using ChemLens.Entities;
using ChemLens.Shared;
using Microsoft.EntityFrameworkCore;

namespace ChemLens.BLL.Services;

public sealed class BatchService
{
    private readonly ChemLensDbContext _context;

    public BatchService(ChemLensDbContext context) => _context = context;

    public async Task<IReadOnlyList<AssessmentBatchDto>> GetAsync(
        long ownerUserId,
        CancellationToken cancellationToken = default)
    {
        var batches = await _context.AssessmentBatches
            .AsNoTracking()
            .Where(batch => batch.OwnerUserId == ownerUserId)
            .OrderByDescending(batch => batch.CreatedAt)
            .ToListAsync(cancellationToken);

        return batches.Select(batch => new AssessmentBatchDto(
            batch.Id,
            batch.Name,
            batch.TopicId,
            batch.LessonId,
            batch.Grade,
            batch.OwnerUserId,
            batch.IsActive,
            batch.CreatedAt)).ToList();
    }

    public async Task<ApiResponse<AssessmentBatchDto>> CreateAsync(
        AssessmentBatchRequest request,
        long ownerUserId,
        CancellationToken cancellationToken = default)
    {
        var name = request.Name.Trim();
        if (string.IsNullOrWhiteSpace(name))
            return ApiResponse.Fail<AssessmentBatchDto>("Batch name is required.");

        var batch = new AssessmentBatch
        {
            Name = name,
            TopicId = request.TopicId,
            LessonId = request.LessonId,
            Grade = request.Grade is null ? null : (short)request.Grade.Value,
            OwnerUserId = ownerUserId,
            IsActive = request.IsActive
        };
        _context.AssessmentBatches.Add(batch);
        await _context.SaveChangesAsync(cancellationToken);

        return ApiResponse.Ok(new AssessmentBatchDto(
            batch.Id,
            batch.Name,
            batch.TopicId,
            batch.LessonId,
            batch.Grade,
            batch.OwnerUserId,
            batch.IsActive,
            batch.CreatedAt));
    }
}
