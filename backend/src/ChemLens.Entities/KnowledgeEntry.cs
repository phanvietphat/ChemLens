using System;
using System.Collections.Generic;

namespace ChemLens.Entities;

public partial class KnowledgeEntry
{
    public long Id { get; set; }

    public long? AuthorUserId { get; set; }

    public string EntryType { get; set; } = null!;

    public string TitleVi { get; set; } = null!;

    public string TitleEn { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public string? SummaryVi { get; set; }

    public string? SummaryEn { get; set; }

    public string? Formula { get; set; }

    public string? ImageUrl { get; set; }

    public string? VideoEmbedUrl { get; set; }

    public string? ExtraDataJson { get; set; }

    public bool IsPublished { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual User? AuthorUser { get; set; }

    public virtual ICollection<Flashcard> Flashcards { get; set; } = new List<Flashcard>();

    public virtual ICollection<LearningLog> LearningLogs { get; set; } = new List<LearningLog>();

    public virtual ICollection<LessonEntry> LessonEntries { get; set; } = new List<LessonEntry>();
}
