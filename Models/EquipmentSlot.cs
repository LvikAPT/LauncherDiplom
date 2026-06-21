using System;
using System.Collections.Generic;

namespace Launcher.Models;

public partial class EquipmentSlot
{
    public int Id { get; set; }

    public string SlotName { get; set; } = null!;

    public virtual ICollection<ItemInstance> ItemInstances { get; set; } = new List<ItemInstance>();

    public virtual ICollection<ItemTemplate> ItemTemplates { get; set; } = new List<ItemTemplate>();
}
