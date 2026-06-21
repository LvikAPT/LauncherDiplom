using System;
using System.Collections.Generic;

namespace Launcher.Models;

public partial class Safe
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int SlotNumber { get; set; }

    public int? CharacterLevel { get; set; }

    public int? CurrentHealth { get; set; }

    public int? MaxHealth { get; set; }

    public string? Location { get; set; }

    public double? PositionX { get; set; }

    public double? PositionY { get; set; }

    public int? Experience { get; set; }

    public int? Gold { get; set; }

    public virtual ICollection<ItemInstance> ItemInstances { get; set; } = new List<ItemInstance>();

    public virtual User User { get; set; } = null!;

    public virtual ICollection<UserAchievement> UserAchievements { get; set; } = new List<UserAchievement>();

    public virtual ICollection<UserSkill> UserSkills { get; set; } = new List<UserSkill>();
}
