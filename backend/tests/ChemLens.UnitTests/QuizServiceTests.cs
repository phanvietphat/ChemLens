using ChemLens.BLL.Dtos;
using ChemLens.BLL.Infrastructure;
using ChemLens.BLL.Services;
using ChemLens.DAL;
using ChemLens.DAL.Repositories;
using ChemLens.Entities;
using ChemLens.Shared;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace ChemLens.UnitTests;

public sealed class QuizServiceTests
{
    private static ChemLensDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ChemLensDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new ChemLensDbContext(options);
    }

    [Theory]
    [InlineData("mcq", "{\"selectedKey\":\"B\"}", "{\"correctKey\":\"B\"}", true)]
    [InlineData("matching", "{\"pairs\":[{\"leftId\":\"L1\",\"rightId\":\"R1\"}]}", "{\"pairs\":[{\"leftId\":\"L1\",\"rightId\":\"R1\"}]}", true)]
    [InlineData("fill_blank", "{\"value\":\"C2H4Br2\"}", "{\"correctValue\":\"C2H4Br2\"}", true)]
    [InlineData("mini_lab", "{\"selectedReagentId\":\"br2\"}", "{\"targetReagentId\":\"br2\"}", true)]
    [InlineData("mcq", "{\"selectedKey\":\"A\"}", "{\"correctKey\":\"B\"}", false)]
    public async Task SubmitGradesSupportedInteractions(
        string type,
        string submitted,
        string correct,
        bool expected)
    {
        await using var context = CreateContext();
        context.StudentSessions.Add(new StudentSession
        {
            Id = 10,
            IsGuest = true,
            LanguageCode = "vi"
        });
        context.QuizQuestions.Add(new QuizQuestion
        {
            Id = 100,
            PromptVi = "Prompt",
            InteractionType = type,
            Difficulty = "foundation",
            InteractionConfigJson = "{}",
            CorrectAnswerJson = correct,
            Points = 1,
            IsPublished = true
        });
        await context.SaveChangesAsync();

        var permissions = Substitute.For<IPermissionRepository>();
        var cache = Substitute.For<IPermissionCache>();
        cache.GetAsync(Arg.Any<long>(), Arg.Any<CancellationToken>())
            .Returns(new HashSet<string>());
        var permissionService = new PermissionService(permissions, cache);
        var publisher = Substitute.For<IDomainEventPublisher>();
        var service = new QuizService(context, permissionService, publisher);

        var result = await service.SubmitAsync(new QuizSubmissionRequest(
            100, null, null, 10, "practice", submitted, 30), null);

        result.Success.Should().BeTrue();
        result.Data!.IsCorrect.Should().Be(expected);
    }

    [Fact]
    public async Task GuestCannotSubmitOfficialAssessment()
    {
        await using var context = CreateContext();
        context.StudentSessions.Add(new StudentSession
        {
            Id = 11,
            IsGuest = true,
            LanguageCode = "vi"
        });
        await context.SaveChangesAsync();

        var permissionRepository = Substitute.For<IPermissionRepository>();
        var cache = Substitute.For<IPermissionCache>();
        var permissionService = new PermissionService(permissionRepository, cache);
        var publisher = Substitute.For<IDomainEventPublisher>();
        var service = new QuizService(context, permissionService, publisher);

        var result = await service.SubmitAsync(new QuizSubmissionRequest(
            null, null, null, 11, "pre_test", "{}", 30), null);

        result.Success.Should().BeFalse();
        result.Message.Should().Contain("Student");
    }
}
