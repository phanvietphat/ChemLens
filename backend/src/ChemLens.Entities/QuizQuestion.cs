using System;
using System.Collections.Generic;

namespace ChemLens.Entities;

public partial class QuizQuestion
{
    public long Id { get; set; }

    public long? LessonId { get; set; }

    public long? TopicId { get; set; }

    public long? AuthorUserId { get; set; }

    public string PromptVi { get; set; } = null!;

    public string? PromptEn { get; set; }

    public string InteractionType { get; set; } = null!;

    public string Difficulty { get; set; } = null!;

    public string InteractionConfigJson { get; set; } = null!;

    public string CorrectAnswerJson { get; set; } = null!;

    public string? HintVi { get; set; }

    public string? HintEn { get; set; }

    public string? FeedbackVi { get; set; }

    public string? FeedbackEn { get; set; }

    public int Points { get; set; }

    public bool IsPublished { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual User? AuthorUser { get; set; }

    public virtual Lesson? Lesson { get; set; }

    public virtual ICollection<QuizAttempt> QuizAttempts { get; set; } = new List<QuizAttempt>();

    public virtual Topic? Topic { get; set; }
}
