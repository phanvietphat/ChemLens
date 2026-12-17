using ChemLens.BLL.Dtos;
using ChemLens.Entities;
using ChemLens.Shared;
using Mapster;
using System.Text.Json;

namespace ChemLens.BLL.Mapping;

public static class ChemLensMappingProfile
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Lesson, LessonResponseDto>()
            .MapWith(source => new LessonResponseDto(
                source.Id,
                source.TopicId,
                source.TitleVi,
                source.TitleEn,
                source.Slug,
                source.Grade,
                source.IsPublished,
                JsonHelper.Deserialize<AnalogyDto>(source.AnalogyJson),
                JsonHelper.Deserialize<List<LessonStepDto>>(source.StepsJson),
                JsonHelper.Deserialize<VisualSceneDto>(source.VisualSceneJson),
                JsonHelper.Deserialize<MediaDto>(source.MediaJson),
                JsonHelper.Deserialize<List<ContentBlockDto>>(source.ContentBlocksJson)));

        config.NewConfig<KnowledgeEntry, KnowledgeEntryResponseDto>()
            .MapWith(source => new KnowledgeEntryResponseDto(
                source.Id,
                source.EntryType,
                source.TitleVi,
                source.TitleEn,
                source.Slug,
                source.Formula,
                source.SummaryVi,
                source.SummaryEn,
                JsonHelper.Deserialize<ExtraDataDto>(source.ExtraDataJson),
                source.IsPublished));

        config.NewConfig<QuizQuestion, QuizResponseDto>()
            .MapWith(source => new QuizResponseDto(
                source.Id,
                source.LessonId,
                source.TopicId,
                source.PromptVi,
                source.PromptEn,
                source.InteractionType,
                source.Difficulty,
                source.InteractionConfigJson,
                source.HintVi,
                source.HintEn,
                source.FeedbackVi,
                source.FeedbackEn,
                source.Points,
                source.IsPublished));
    }
}
