using System;
using System.Collections.Generic;

namespace ChemLens.Entities;

public partial class Lesson
{
    public long Id { get; set; }

    public long TopicId { get; set; }

    public long? AuthorUserId { get; set; }

    public string TitleVi { get; set; } = null!;

    public string TitleEn { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public short? Grade { get; set; }

    public string? SummaryVi { get; set; }

    public string? SummaryEn { get; set; }

    public string? AnalogyJson { get; set; }

    public string? StepsJson { get; set; }

    public string? VisualSceneJson { get; set; }

    public string? MediaJson { get; set; }

    public string? ContentBlocksJson { get; set; }

    public bool IsPublished { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual User? AuthorUser { get; set; }

    public virtual ICollection<Flashcard> Flashcards { get; set; } = new List<Flashcard>();

    public virtual ICollection<LearningLog> LearningLogs { get; set; } = new List<LearningLog>();

    public virtual ICollection<LessonEntry> LessonEntries { get; set; } = new List<LessonEntry>();

    public virtual ICollection<ModuleLesson> ModuleLessons { get; set; } = new List<ModuleLesson>();

    public virtual ICollection<QuizAttempt> QuizAttempts { get; set; } = new List<QuizAttempt>();

    public virtual ICollection<QuizQuestion> QuizQuestions { get; set; } = new List<QuizQuestion>();

    public virtual Topic Topic { get; set; } = null!;
}
