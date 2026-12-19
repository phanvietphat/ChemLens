using ChemLens.BLL.Dtos;
using ChemLens.BLL.Infrastructure;
using ChemLens.DAL;
using ChemLens.Entities;
using ChemLens.Shared;
using Microsoft.EntityFrameworkCore;

namespace ChemLens.BLL.Services;

public sealed class ProvisioningService
{
    private readonly ChemLensDbContext _context;
    private readonly PermissionService _permissionService;
    private readonly IDomainEventPublisher _eventPublisher;

    public ProvisioningService(
        ChemLensDbContext context,
        PermissionService permissionService,
        IDomainEventPublisher eventPublisher)
    {
        _context = context;
        _permissionService = permissionService;
        _eventPublisher = eventPublisher;
    }

    public async Task<ApiResponse<UserSummaryDto>> ProvisionStudentAsync(
        long provisionedByUserId,
        ProvisionStudentRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!await _permissionService.HasPermissionAsync(
            provisionedByUserId,
            Permissions.UsersProvisionStudent,
            cancellationToken))
            return ApiResponse.Fail<UserSummaryDto>("Delegated student provisioning permission is required.");

        var normalizedUsername = request.Username.Trim();
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        if (await _context.Users.AnyAsync(
            u => u.Username == normalizedUsername || u.Email == normalizedEmail,
            cancellationToken))
            return ApiResponse.Fail<UserSummaryDto>("Username or email already exists.");

        var studentRole = await _context.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Name == Roles.Student, cancellationToken);
        if (studentRole is null)
            return ApiResponse.Fail<UserSummaryDto>("Student role is not configured.");

        if (request.BatchId.HasValue)
        {
            var batchExists = await _context.AssessmentBatches.AnyAsync(
                batch => batch.Id == request.BatchId.Value && batch.IsActive,
                cancellationToken);
            if (!batchExists)
                return ApiResponse.Fail<UserSummaryDto>("Assessment batch is invalid or inactive.");
        }

        var student = new User
        {
            RoleId = studentRole.Id,
            CreatedByUserId = provisionedByUserId,
            Username = normalizedUsername,
            Email = normalizedEmail,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            FullName = request.FullName?.Trim(),
            StudentCode = request.StudentCode?.Trim(),
            Grade = request.Grade is null ? null : (short)request.Grade.Value,
            BatchId = request.BatchId,
            IsActive = true
        };

        _context.Users.Add(student);
        await _context.SaveChangesAsync(cancellationToken);
        await _eventPublisher.PublishAsync(
            new StudentProvisionedEvent(
                student.Id,
                provisionedByUserId,
                DateTimeOffset.UtcNow),
            cancellationToken);

        return ApiResponse.Ok(new UserSummaryDto(
            student.Id,
            student.Username,
            student.Email,
            student.FullName,
            student.StudentCode,
            student.Grade,
            Roles.Student,
            student.IsActive));
    }
}
