using System;
using System.Collections.Generic;

namespace ChemLens.Entities;

public partial class QuizAttempt
{
    public long Id { get; set; }

    public long? SessionId { get; set; }

    public long? UserId { get; set; }

    public long? BatchId { get; set; }

    public long? QuizQuestionId { get; set; }

    public long? LessonId { get; set; }

    public long? TopicId { get; set; }

    public string AssessmentStage { get; set; } = null!;

    public string? SubmittedAnswerJson { get; set; }

    public decimal? Score { get; set; }

    public int CorrectCount { get; set; }

    public int TotalQuestions { get; set; }

    public int? DurationSeconds { get; set; }

    public bool? IsCorrect { get; set; }

    public string? FeedbackText { get; set; }

    public DateTime SubmittedAt { get; set; }

    public virtual Lesson? Lesson { get; set; }

    public virtual QuizQuestion? QuizQuestion { get; set; }

    public virtual StudentSession? Session { get; set; }

    public virtual Topic? Topic { get; set; }

    public virtual User? User { get; set; }
}
