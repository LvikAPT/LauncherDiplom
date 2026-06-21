using System;
using System.Collections.Generic;

namespace Launcher.Models;

public partial class UserSetting
{
    public int UserId { get; set; }

    public double? Volume { get; set; }

    public int? ResolutionWidth { get; set; }

    public int? ResolutionHeight { get; set; }

    public bool? Fullscreen { get; set; }

    public virtual User User { get; set; } = null!;
}
