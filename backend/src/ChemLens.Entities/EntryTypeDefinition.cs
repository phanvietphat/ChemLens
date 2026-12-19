using System;

namespace ChemLens.Entities;

public partial class EntryTypeDefinition
{
    public long Id { get; set; }
    public string Key { get; set; } = null!;
    public string LabelVi { get; set; } = null!;
    public string LabelEn { get; set; } = null!;
    public string? Icon { get; set; }
    public string? Color { get; set; }
    public string? SchemaTemplateJson { get; set; }
    public bool IsActive { get; set; }
    public bool IsPublished { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
