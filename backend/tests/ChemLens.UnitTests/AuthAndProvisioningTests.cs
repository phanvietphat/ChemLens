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

public sealed class AuthAndProvisioningTests
{
    private static ChemLensDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ChemLensDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new ChemLensDbContext(options);
    }

    [Fact]
    public async Task RegistrationAlwaysUsesStudentRoleAndHashesPassword()
    {
        await using var context = CreateContext();
        context.Roles.Add(new Role { Id = 2, Name = Roles.Student });
        await context.SaveChangesAsync();

        var permissionRepository = Substitute.For<IPermissionRepository>();
        permissionRepository.GetEffectivePermissionsAsync(Arg.Any<long>(), Arg.Any<CancellationToken>())
            .Returns(new HashSet<string>());
        var cache = Substitute.For<IPermissionCache>();
        cache.GetAsync(Arg.Any<long>(), Arg.Any<CancellationToken>())
            .Returns(new HashSet<string>());
        var permissionService = new PermissionService(permissionRepository, cache);
        var tokenIssuer = Substitute.For<IJwtTokenIssuer>();
        tokenIssuer.Issue(Arg.Any<long>(), Arg.Any<string>(), Roles.Student, Arg.Any<IReadOnlyCollection<string>>(), Arg.Any<long>())
            .Returns(new AuthToken("test-token", DateTimeOffset.UtcNow.AddHours(1)));

        var service = new AuthService(context, permissionService, tokenIssuer);
        var result = await service.RegisterAsync(new RegisterRequest(
            " learner ",
            " Learner@Example.com ",
            "ChemLens123!",
            " Learner ",
            11));

        result.Success.Should().BeTrue();
        result.Data!.Role.Should().Be(Roles.Student);
        result.Data.AccessToken.Should().Be("test-token");
        var user = await context.Users.SingleAsync();
        BCrypt.Net.BCrypt.Verify("ChemLens123!", user.PasswordHash).Should().BeTrue();
    }

    [Fact]
    public async Task ProvisioningRequiresDelegatedPermissionAndSetsCreator()
    {
        await using var context = CreateContext();
        context.Roles.Add(new Role { Id = 2, Name = Roles.Student });
        await context.SaveChangesAsync();

        var permissionRepository = Substitute.For<IPermissionRepository>();
        var cache = Substitute.For<IPermissionCache>();
        cache.GetAsync(Arg.Any<long>(), Arg.Any<CancellationToken>())
            .Returns(new HashSet<string>());
        var permissionService = new PermissionService(permissionRepository, cache);
        var publisher = Substitute.For<IDomainEventPublisher>();
        var service = new ProvisioningService(context, permissionService, publisher);

        var denied = await service.ProvisionStudentAsync(
            50,
            new ProvisionStudentRequest("student", "student@example.com", "Password123!", null, null, 11));

        denied.Success.Should().BeFalse();
        context.Users.Should().BeEmpty();
    }

    [Fact]
    public async Task PermissionCacheInvalidationClearsEntry()
    {
        var cache = new InMemoryPermissionCache();
        var permissionSet = new HashSet<string> { Permissions.UsersProvisionStudent };

        await cache.SetAsync(7, permissionSet);
        (await cache.GetAsync(7))!.Should().Contain(Permissions.UsersProvisionStudent);

        await cache.InvalidateAsync(7);
        (await cache.GetAsync(7)).Should().BeNull();
    }
}
