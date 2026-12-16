using System;
using System.Collections.Generic;

namespace ChemLens.Entities;

public partial class StudyGroup
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string? DescriptionVi { get; set; }

    public string? DescriptionEn { get; set; }

    public long OwnerUserId { get; set; }

    public short? Grade { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual User OwnerUser { get; set; } = null!;

    public virtual ICollection<StudyGroupMember> StudyGroupMembers { get; set; } = new List<StudyGroupMember>();
}
