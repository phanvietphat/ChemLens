using System;
using System.Collections.Generic;

namespace ChemLens.Entities;

public partial class User
{
    public long Id { get; set; }

    public long RoleId { get; set; }

    public long? CreatedByUserId { get; set; }

    public long? BatchId { get; set; }

    public string Username { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string? FullName { get; set; }

    public string? StudentCode { get; set; }

    public short? Grade { get; set; }

    public bool IsActive { get; set; }

    public long TokenVersion { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual User? CreatedByUser { get; set; }

    public virtual AssessmentBatch? Batch { get; set; }

    public virtual ICollection<FeedbackSurvey> FeedbackSurveyProvisionedByUsers { get; set; } = new List<FeedbackSurvey>();

    public virtual ICollection<FeedbackSurvey> FeedbackSurveyUsers { get; set; } = new List<FeedbackSurvey>();

    public virtual ICollection<User> InverseCreatedByUser { get; set; } = new List<User>();

    public virtual ICollection<KnowledgeEntry> KnowledgeEntries { get; set; } = new List<KnowledgeEntry>();

    public virtual ICollection<LearningLog> LearningLogs { get; set; } = new List<LearningLog>();

    public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();

    public virtual ICollection<QuizAttempt> QuizAttempts { get; set; } = new List<QuizAttempt>();

    public virtual ICollection<QuizQuestion> QuizQuestions { get; set; } = new List<QuizQuestion>();

    public virtual Role Role { get; set; } = null!;

    public virtual ICollection<StudentSession> StudentSessions { get; set; } = new List<StudentSession>();

    public virtual ICollection<StudyGroupMember> StudyGroupMembers { get; set; } = new List<StudyGroupMember>();

    public virtual ICollection<StudyGroup> StudyGroups { get; set; } = new List<StudyGroup>();

    public virtual ICollection<UserPermission> UserPermissionGrantedByUsers { get; set; } = new List<UserPermission>();

    public virtual ICollection<UserPermission> UserPermissionUsers { get; set; } = new List<UserPermission>();
}
