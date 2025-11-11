using System;
using System.Collections.Generic;

namespace ElectronicLibraryAdmin.Models;

public partial class Role
{
    public int IdRole { get; set; }

    public int? UserId { get; set; }

    public string? Permissions { get; set; }

    public virtual User? User { get; set; }
}
