using System;
using System.Collections.Generic;

namespace Launcher.Models;

public partial class UserAchievement
{
    public int UserId { get; set; }

    public int SaveId { get; set; }

    public int AchievementId { get; set; }

    public int? CurrentProgress { get; set; }

    public bool? Unlocked { get; set; }

    public DateTime? UnlockedAt { get; set; }

    public virtual Achievement Achievement { get; set; } = null!;

    public virtual Safe Save { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
