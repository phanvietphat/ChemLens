using ChemLens.BLL.Dtos;
using FluentValidation;

namespace ChemLens.BLL.Validators;

public sealed class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Username).NotEmpty().MaximumLength(64);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(128);
        RuleFor(x => x.FullName).MaximumLength(256).When(x => x.FullName is not null);
        RuleFor(x => x.Grade).InclusiveBetween(1, 12).When(x => x.Grade.HasValue);
    }
}

public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Username).NotEmpty().MaximumLength(64);
        RuleFor(x => x.Password).NotEmpty().MaximumLength(128);
    }
}

public sealed class ProvisionStudentRequestValidator : AbstractValidator<ProvisionStudentRequest>
{
    public ProvisionStudentRequestValidator()
    {
        RuleFor(x => x.Username).NotEmpty().MaximumLength(64);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(128);
        RuleFor(x => x.FullName).MaximumLength(256).When(x => x.FullName is not null);
        RuleFor(x => x.StudentCode).MaximumLength(64).When(x => x.StudentCode is not null);
        RuleFor(x => x.Grade).InclusiveBetween(1, 12).When(x => x.Grade.HasValue);
    }
}

public sealed class LessonCreateRequestValidator : AbstractValidator<LessonCreateRequest>
{
    public LessonCreateRequestValidator()
    {
        RuleFor(x => x.TopicId).GreaterThan(0);
        RuleFor(x => x.TitleVi).NotEmpty().MaximumLength(256);
        RuleFor(x => x.TitleEn).NotEmpty().MaximumLength(256);
        RuleFor(x => x.Grade).InclusiveBetween(1, 12).When(x => x.Grade.HasValue);
        RuleForEach(x => x.ContentBlocks).ChildRules(block =>
        {
            block.RuleFor(x => x.Type).Must(type => type is
                "heading" or "paragraph" or "callout" or "image" or "video"
                or "interactive_scene" or "game_block");
        }).When(x => x.ContentBlocks is not null);
    }
}

public sealed class KnowledgeEntryCreateRequestValidator : AbstractValidator<KnowledgeEntryCreateRequest>
{
    private static readonly string[] EntryTypes =
    [
        "element", "term", "compound_or_substance", "reaction_or_process",
        "lab_tool_or_method", "property_or_law"
    ];

    public KnowledgeEntryCreateRequestValidator()
    {
        RuleFor(x => x.EntryType).Must(x => EntryTypes.Contains(x));
        RuleFor(x => x.TitleVi).NotEmpty().MaximumLength(256);
        RuleFor(x => x.TitleEn).NotEmpty().MaximumLength(256);
    }
}

public sealed class QuizSubmissionRequestValidator : AbstractValidator<QuizSubmissionRequest>
{
    public QuizSubmissionRequestValidator()
    {
        RuleFor(x => x.AssessmentStage)
            .Must(x => x is "practice" or "pre_test" or "post_test");
        RuleFor(x => x.DurationSeconds).GreaterThanOrEqualTo(0);
        RuleFor(x => x.SubmittedAnswerJson)
            .NotEmpty()
            .When(x => x.AssessmentStage != "practice");
    }
}

public sealed class SurveyRequestValidator : AbstractValidator<SurveyRequest>
{
    public SurveyRequestValidator()
    {
        RuleFor(x => x.VisualHelpfulRating).InclusiveBetween(1, 5).When(x => x.VisualHelpfulRating.HasValue);
        RuleFor(x => x.BilingualClarityRating).InclusiveBetween(1, 5).When(x => x.BilingualClarityRating.HasValue);
        RuleFor(x => x.EngagementRating).InclusiveBetween(1, 5).When(x => x.EngagementRating.HasValue);
        RuleFor(x => x.Comment).MaximumLength(4000).When(x => x.Comment is not null);
    }
}
