using System;
using System.Collections.Generic;

namespace ChemLens.Entities;

public partial class LessonEntry
{
    public long LessonId { get; set; }

    public long KnowledgeEntryId { get; set; }

    public int DisplayOrder { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual KnowledgeEntry KnowledgeEntry { get; set; } = null!;

    public virtual Lesson Lesson { get; set; } = null!;
}
