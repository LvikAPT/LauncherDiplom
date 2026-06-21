using System;
using System.Collections.Generic;

namespace Launcher.Models;

public partial class UserSession
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public DateTime? LoginTime { get; set; }

    public DateTime? LogoutTime { get; set; }

    public string? SessionToken { get; set; }

    public virtual User? User { get; set; }
}
