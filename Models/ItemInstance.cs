using System;
using System.Collections.Generic;

namespace Launcher.Models;

public partial class ItemInstance
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int SaveId { get; set; }

    public int TemplateId { get; set; }

    public bool? Equipped { get; set; }

    public int? EquippedSlotId { get; set; }

    public DateTime? AcquiredAt { get; set; }

    public virtual EquipmentSlot? EquippedSlot { get; set; }

    public virtual Safe Save { get; set; } = null!;

    public virtual ItemTemplate Template { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
