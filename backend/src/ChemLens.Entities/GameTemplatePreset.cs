using System;

namespace ChemLens.Entities;

public partial class GameTemplatePreset
{
    public long Id { get; set; }
    public string PresetKey { get; set; } = null!;
    public string NameVi { get; set; } = null!;
    public string NameEn { get; set; } = null!;
    public string InteractionType { get; set; } = null!;
    public string ConfigJson { get; set; } = null!;
    public string AnswerJson { get; set; } = null!;
    public bool IsPublished { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
