using System;
using System.Collections.Generic;

namespace ChemLens.Entities;

public partial class LearningModule
{
    public long Id { get; set; }

    public long? TopicId { get; set; }

    public string TitleVi { get; set; } = null!;

    public string TitleEn { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public string? SummaryVi { get; set; }

    public string? SummaryEn { get; set; }

    public bool IsPublished { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<ModuleLesson> ModuleLessons { get; set; } = new List<ModuleLesson>();

    public virtual Topic? Topic { get; set; }
}
