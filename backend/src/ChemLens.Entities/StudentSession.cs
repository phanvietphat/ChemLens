using System;
using System.Collections.Generic;

namespace ChemLens.Entities;

public partial class StudentSession
{
    public long Id { get; set; }

    public long? UserId { get; set; }

    public bool IsGuest { get; set; }

    public string LanguageCode { get; set; } = null!;

    public short? Grade { get; set; }

    public DateTime StartedAt { get; set; }

    public DateTime? EndedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<FeedbackSurvey> FeedbackSurveys { get; set; } = new List<FeedbackSurvey>();

    public virtual ICollection<LearningLog> LearningLogs { get; set; } = new List<LearningLog>();

    public virtual ICollection<QuizAttempt> QuizAttempts { get; set; } = new List<QuizAttempt>();

    public virtual User? User { get; set; }
}
