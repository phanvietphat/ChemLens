using System;
using System.Collections.Generic;

namespace ChemLens.Entities;

public partial class Permission
{
    public long Id { get; set; }

    public string Key { get; set; } = null!;

    public string? DescriptionVi { get; set; }

    public string? DescriptionEn { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();

    public virtual ICollection<UserPermission> UserPermissions { get; set; } = new List<UserPermission>();
}
