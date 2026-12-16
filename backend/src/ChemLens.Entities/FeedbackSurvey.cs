using System;
using System.Collections.Generic;

namespace ChemLens.Entities;

public partial class FeedbackSurvey
{
    public long Id { get; set; }

    public long? SessionId { get; set; }

    public long? UserId { get; set; }

    public long? ProvisionedByUserId { get; set; }

    public short? VisualHelpfulRating { get; set; }

    public short? BilingualClarityRating { get; set; }

    public short? EngagementRating { get; set; }

    public string? Comment { get; set; }

    public DateTime SubmittedAt { get; set; }

    public virtual User? ProvisionedByUser { get; set; }

    public virtual StudentSession? Session { get; set; }

    public virtual User? User { get; set; }
}
