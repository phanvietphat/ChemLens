using System.Text.Json.Serialization;

namespace ChemLens.BLL.Dtos;

public sealed class AnalogyDto
{
    [JsonPropertyName("analogyVi")] public string? AnalogyVi { get; set; }
    [JsonPropertyName("analogyEn")] public string? AnalogyEn { get; set; }
    [JsonPropertyName("everydayTagVi")] public string? EverydayTagVi { get; set; }
    [JsonPropertyName("everydayTagEn")] public string? EverydayTagEn { get; set; }
}

public sealed class LessonStepDto
{
    [JsonPropertyName("step")] public int Step { get; set; }
    [JsonPropertyName("labelVi")] public string? LabelVi { get; set; }
    [JsonPropertyName("labelEn")] public string? LabelEn { get; set; }
    [JsonPropertyName("contentVi")] public string? ContentVi { get; set; }
    [JsonPropertyName("contentEn")] public string? ContentEn { get; set; }
    [JsonPropertyName("memoryTipVi")] public string? MemoryTipVi { get; set; }
}

public sealed class VisualSceneStateDto
{
    [JsonPropertyName("id")] public string? Id { get; set; }
    [JsonPropertyName("titleVi")] public string? TitleVi { get; set; }
    [JsonPropertyName("titleEn")] public string? TitleEn { get; set; }
    [JsonPropertyName("descriptionVi")] public string? DescriptionVi { get; set; }
    [JsonPropertyName("solutionColor")] public string? SolutionColor { get; set; }
}

public sealed class VisualSceneDto
{
    [JsonPropertyName("sceneType")] public string? SceneType { get; set; }
    [JsonPropertyName("moleculeFormula")] public string? MoleculeFormula { get; set; }
    [JsonPropertyName("highlightBond")] public string? HighlightBond { get; set; }
    [JsonPropertyName("highlightColor")] public string? HighlightColor { get; set; }
    [JsonPropertyName("states")] public List<VisualSceneStateDto>? States { get; set; }
}

public sealed class MediaTimestampDto
{
    [JsonPropertyName("seconds")] public int Seconds { get; set; }
    [JsonPropertyName("labelVi")] public string? LabelVi { get; set; }
    [JsonPropertyName("labelEn")] public string? LabelEn { get; set; }
}

public sealed class MediaDto
{
    [JsonPropertyName("imageUrl")] public string? ImageUrl { get; set; }
    [JsonPropertyName("imageAltVi")] public string? ImageAltVi { get; set; }
    [JsonPropertyName("imageAltEn")] public string? ImageAltEn { get; set; }
    [JsonPropertyName("videoEmbedUrl")] public string? VideoEmbedUrl { get; set; }
    [JsonPropertyName("videoTitleVi")] public string? VideoTitleVi { get; set; }
    [JsonPropertyName("videoTitleEn")] public string? VideoTitleEn { get; set; }
    [JsonPropertyName("keyTimestamps")] public List<MediaTimestampDto>? KeyTimestamps { get; set; }
}

public sealed class ExtraDataDto
{
    [JsonPropertyName("atomicNumber")] public int? AtomicNumber { get; set; }
    [JsonPropertyName("symbol")] public string? Symbol { get; set; }
    [JsonPropertyName("equation")] public string? Equation { get; set; }
    [JsonPropertyName("bondType")] public string? BondType { get; set; }
    [JsonPropertyName("molarMassGPerMol")] public double? MolarMassGPerMol { get; set; }
    [JsonPropertyName("stateAtRoomTemperature")] public string? StateAtRoomTemperature { get; set; }
    [JsonPropertyName("hazard")] public string? Hazard { get; set; }
    [JsonPropertyName("observationVi")] public string? ObservationVi { get; set; }
    [JsonPropertyName("observationEn")] public string? ObservationEn { get; set; }
    [JsonPropertyName("statementVi")] public string? StatementVi { get; set; }
    [JsonPropertyName("statementEn")] public string? StatementEn { get; set; }
    [JsonPropertyName("safetyNoteVi")] public string? SafetyNoteVi { get; set; }
    [JsonPropertyName("colorToken")] public string? ColorToken { get; set; }
}

public sealed class ContentBlockDto
{
    [JsonPropertyName("id")] public string? Id { get; set; }
    [JsonPropertyName("type")] public string Type { get; set; } = "paragraph";
    [JsonPropertyName("textVi")] public string? TextVi { get; set; }
    [JsonPropertyName("textEn")] public string? TextEn { get; set; }
    [JsonPropertyName("imageUrl")] public string? ImageUrl { get; set; }
    [JsonPropertyName("imageAltVi")] public string? ImageAltVi { get; set; }
    [JsonPropertyName("imageAltEn")] public string? ImageAltEn { get; set; }
    [JsonPropertyName("videoEmbedUrl")] public string? VideoEmbedUrl { get; set; }
    [JsonPropertyName("videoTitleVi")] public string? VideoTitleVi { get; set; }
    [JsonPropertyName("videoTitleEn")] public string? VideoTitleEn { get; set; }
    [JsonPropertyName("keyTimestamps")] public List<MediaTimestampDto>? KeyTimestamps { get; set; }
    [JsonPropertyName("scene")] public VisualSceneDto? Scene { get; set; }
    [JsonPropertyName("interactionType")] public string? InteractionType { get; set; }
    [JsonPropertyName("quizQuestionId")] public long? QuizQuestionId { get; set; }
    [JsonPropertyName("config")] public Dictionary<string, object?>? Config { get; set; }
}
