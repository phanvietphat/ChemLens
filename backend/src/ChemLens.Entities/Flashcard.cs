using System;
using System.Collections.Generic;

namespace ChemLens.Entities;

public partial class Flashcard
{
    public long Id { get; set; }

    public long? LessonId { get; set; }

    public long? KnowledgeEntryId { get; set; }

    public string FrontVi { get; set; } = null!;

    public string? FrontEn { get; set; }

    public string BackVi { get; set; } = null!;

    public string? BackEn { get; set; }

    public string? MediaJson { get; set; }

    public bool IsPublished { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual KnowledgeEntry? KnowledgeEntry { get; set; }

    public virtual Lesson? Lesson { get; set; }
}
