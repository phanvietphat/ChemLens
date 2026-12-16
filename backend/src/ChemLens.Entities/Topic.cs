using System;
using System.Collections.Generic;

namespace ChemLens.Entities;

public partial class Topic
{
    public long Id { get; set; }

    public string TitleVi { get; set; } = null!;

    public string TitleEn { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public short Grade { get; set; }

    public string? SummaryVi { get; set; }

    public string? SummaryEn { get; set; }

    public bool IsPublished { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<LearningModule> LearningModules { get; set; } = new List<LearningModule>();

    public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();

    public virtual ICollection<QuizAttempt> QuizAttempts { get; set; } = new List<QuizAttempt>();

    public virtual ICollection<QuizQuestion> QuizQuestions { get; set; } = new List<QuizQuestion>();
}
