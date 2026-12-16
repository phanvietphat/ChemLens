using System.Text.Json.Serialization;

namespace ChemLens.BLL.Dtos;

public sealed class McqConfigDto
{
    [JsonPropertyName("options")] public List<QuizOptionDto>? Options { get; set; }
}

public sealed class QuizOptionDto
{
    [JsonPropertyName("key")] public string? Key { get; set; }
    [JsonPropertyName("textVi")] public string? TextVi { get; set; }
    [JsonPropertyName("textEn")] public string? TextEn { get; set; }
}

public sealed class MatchingConfigDto
{
    [JsonPropertyName("leftItems")] public List<MatchingItemDto>? LeftItems { get; set; }
    [JsonPropertyName("rightItems")] public List<MatchingItemDto>? RightItems { get; set; }
}

public sealed class MatchingItemDto
{
    [JsonPropertyName("id")] public string? Id { get; set; }
    [JsonPropertyName("text")] public string? Text { get; set; }
}

public sealed class FillBlankConfigDto
{
    [JsonPropertyName("template")] public string? Template { get; set; }
    [JsonPropertyName("choices")] public List<string>? Choices { get; set; }
}

public sealed class MiniLabReagentDto
{
    [JsonPropertyName("id")] public string? Id { get; set; }
    [JsonPropertyName("labelVi")] public string? LabelVi { get; set; }
    [JsonPropertyName("resultColor")] public string? ResultColor { get; set; }
    [JsonPropertyName("observationVi")] public string? ObservationVi { get; set; }
}

public sealed class MiniLabConfigDto
{
    [JsonPropertyName("reagents")] public List<MiniLabReagentDto>? Reagents { get; set; }
}
