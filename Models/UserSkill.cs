using System;
using System.Collections.Generic;

namespace Launcher.Models;

public partial class UserSkill
{
    public int UserId { get; set; }

    public int SaveId { get; set; }

    public int SkillId { get; set; }

    public int? CurrentLevel { get; set; }

    public virtual Safe Save { get; set; } = null!;

    public virtual Skill Skill { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
