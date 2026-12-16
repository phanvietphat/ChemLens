using System;
using System.Collections.Generic;

namespace ChemLens.Entities;

public partial class StudyGroupMember
{
    public long StudyGroupId { get; set; }

    public long UserId { get; set; }

    public DateTime JoinedAt { get; set; }

    public virtual StudyGroup StudyGroup { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
