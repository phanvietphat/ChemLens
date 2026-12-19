using System;
using System.Collections.Generic;

namespace ChemLens.Entities;

public partial class UserPermission
{
    public long UserId { get; set; }

    public long PermissionId { get; set; }

    public long? GrantedByUserId { get; set; }

    public bool IsGranted { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User? GrantedByUser { get; set; }

    public virtual Permission Permission { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
