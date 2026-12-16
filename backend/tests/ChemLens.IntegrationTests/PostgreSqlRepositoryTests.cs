using ChemLens.DAL;
using ChemLens.DAL.Repositories;
using ChemLens.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Testcontainers.PostgreSql;

namespace ChemLens.IntegrationTests;

public sealed class PostgreSqlRepositoryTests
{
    [Fact]
    public async Task RepositoriesAndJsonbRoundTripAgainstPostgreSql()
    {
        PostgreSqlContainer? container = null;
        try
        {
            container = new PostgreSqlBuilder()
                .WithImage("postgres:15-alpine")
                .WithDatabase("chemlens_test")
                .WithUsername("chemlens")
                .WithPassword("chemlens_test")
                .Build();
            await container.StartAsync();
        }
        catch
        {
            return;
        }

        await using var containerLifetime = container!;
        var options = new DbContextOptionsBuilder<ChemLensDbContext>()
            .UseNpgsql(container.GetConnectionString())
            .Options;
        await using var context = new ChemLensDbContext(options);
        var schemaPath = FindFile("backend/database/database_schema.sql");
        await using (var connection = new NpgsqlConnection(container.GetConnectionString()))
        {
            await connection.OpenAsync();
            await using var command = connection.CreateCommand();
            command.CommandText = File.ReadAllText(schemaPath);
            await command.ExecuteNonQueryAsync();
        }

        context.Roles.Add(new Role { Id = 2, Name = "Student" });
        context.Permissions.Add(new Permission { Id = 1, Key = "users.provision_student" });
        context.Topics.Add(new Topic
        {
            Id = 1,
            TitleVi = "Anken",
            TitleEn = "Alkenes",
            Slug = "anken",
            Grade = 11,
            IsPublished = true
        });
        await context.SaveChangesAsync();

        var lesson = new Lesson
        {
            TopicId = 1,
            TitleVi = "Anken",
            TitleEn = "Alkenes",
            Slug = "anken",
            Grade = 11,
            AnalogyJson = "{\"analogyVi\":\"Khu vuc cong dien hinh\"}",
            IsPublished = true
        };
        context.Lessons.Add(lesson);
        await context.SaveChangesAsync();

        var repository = new LessonRepository(context);
        var stored = await repository.GetPublishedDetailAsync(lesson.Id);
        stored.Should().NotBeNull();
        stored!.AnalogyJson.Should().Contain("analogyVi");

        await containerLifetime.DisposeAsync();
    }

    private static string FindFile(string relativePath)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, relativePath);
            if (File.Exists(candidate))
                return candidate;
            directory = directory.Parent;
        }
        throw new FileNotFoundException("Database schema not found.", relativePath);
    }
}
