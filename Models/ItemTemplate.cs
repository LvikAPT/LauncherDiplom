using System;
using System.Collections.Generic;

namespace Launcher.Models;

public partial class ItemTemplate
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int? SlotId { get; set; }

    public bool? IsEquippable { get; set; }

    public string? Stats { get; set; }

    public string? IconPath { get; set; }

    public virtual ICollection<ItemInstance> ItemInstances { get; set; } = new List<ItemInstance>();

    public virtual EquipmentSlot? Slot { get; set; }
}
