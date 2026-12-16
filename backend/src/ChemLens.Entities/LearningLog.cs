using System;
using System.Collections.Generic;

namespace ChemLens.Entities;

public partial class LearningLog
{
    public long Id { get; set; }

    public long SessionId { get; set; }

    public long? UserId { get; set; }

    public long? LessonId { get; set; }

    public long? KnowledgeEntryId { get; set; }

    public string InteractionType { get; set; } = null!;

    public string MetadataJson { get; set; } = null!;

    public DateTime OccurredAt { get; set; }

    public virtual KnowledgeEntry? KnowledgeEntry { get; set; }

    public virtual Lesson? Lesson { get; set; }

    public virtual StudentSession Session { get; set; } = null!;

    public virtual User? User { get; set; }
}
