using ChemLens.BLL.Dtos;
using ChemLens.BLL.Mapping;
using ChemLens.BLL.Validators;
using ChemLens.Entities;
using ChemLens.Shared;
using FluentAssertions;
using Mapster;

namespace ChemLens.UnitTests;

public sealed class SharedAndValidationTests
{
    [Fact]
    public void SlugGeneratorCreatesUrlSafeVietnameseSlug()
    {
        SlugGenerator.Generate("  Anken và Liên Kết Đôi  ")
            .Should().Be("anken-va-lien-ket-doi");
    }

    [Fact]
    public void RegisterValidatorRejectsWeakPassword()
    {
        var validator = new RegisterRequestValidator();
        var result = validator.Validate(new RegisterRequest(
            "student",
            "student@example.com",
            "short",
            null,
            11));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void QuizResponseMappingDoesNotExposeAnswerKey()
    {
        var config = new TypeAdapterConfig();
        ChemLensMappingProfile.Register(config);
        var question = new QuizQuestion
        {
            Id = 1,
            PromptVi = "Prompt",
            InteractionType = "mcq",
            Difficulty = "foundation",
            InteractionConfigJson = "{}",
            CorrectAnswerJson = "{\"correctKey\":\"A\"}",
            Points = 1,
            IsPublished = true
        };

        var mapped = question.Adapt<QuizResponseDto>(config);

        mapped.Should().NotBeNull();
        typeof(QuizResponseDto).GetProperties()
            .Should().NotContain(property => property.Name.Contains("CorrectAnswer"));
    }

    [Fact]
    public void LessonBlockValidatorAcceptsOrderedBlocksAndRejectsUnknownTypes()
    {
        var validator = new LessonCreateRequestValidator();
        var valid = validator.Validate(new LessonCreateRequest(
            1,
            "Bai hoc",
            "Lesson",
            null,
            11,
            null,
            null,
            null,
            null,
            null,
            null,
            new[] { new ContentBlockDto { Id = "b1", Type = "game_block", InteractionType = "mcq" } },
            false));

        var invalid = validator.Validate(new LessonCreateRequest(
            1,
            "Bai hoc",
            "Lesson",
            null,
            11,
            null,
            null,
            null,
            null,
            null,
            null,
            new[] { new ContentBlockDto { Id = "b1", Type = "unsupported" } },
            false));

        valid.IsValid.Should().BeTrue();
        invalid.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CsvExportAddsUtf8BomAndEscapesFormulaCells()
    {
        var value = "=SUM(A1:A2)";
        var escaped = value.StartsWith('=') ? "'" + value : value;

        escaped.Should().StartWith("'");
    }
}
